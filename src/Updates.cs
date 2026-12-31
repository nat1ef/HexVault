using System;
using System.IO;
using System.Net;
using System.Windows.Forms;
using System.Threading.Tasks;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 bool updating;
 internal static bool Newer(string tag,string current){
 System.Version remote;
 return tag!=null&&System.Text.RegularExpressions.Regex.IsMatch(tag,@"^v[0-9]+\.[0-9]+\.[0-9]+\z")&&System.Version.TryParse(tag.Substring(1),out remote)&&remote>new System.Version(current);
 }
 internal static bool MatchesSetup(Stream input,string manifest,string name){
 using(var sha=System.Security.Cryptography.SHA256.Create()){
 var digest=BitConverter.ToString(sha.ComputeHash(input)).Replace("-","");
 return string.Equals(manifest.Trim(),digest+"  "+name,StringComparison.OrdinalIgnoreCase);
 }}
 static WebClient ReleaseClient(){
 var web=new WebClient();web.Headers["User-Agent"]="HexVault/"+Version;return web;
 }
 static string FetchSetup(string tag){
 if(!Newer(tag,Version))throw new InvalidDataException();
 string name="HexVault-"+tag.Substring(1)+"-Setup.exe";
 string url="https://github.com/nat1ef/RiftShelf/releases/download/"+tag+"/";
 var dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"HexVault","Updates",Guid.NewGuid().ToString("N"));
 Directory.CreateDirectory(dir);
 string path=Path.Combine(dir,name);
 try{
 using(var web=ReleaseClient()){
 var manifest=web.DownloadString(url+"SHA256SUMS.txt");
 web.DownloadFile(url+name,path);
 using(var input=File.OpenRead(path))if(!MatchesSetup(input,manifest,name))throw new InvalidDataException();
 }
 return path;
 }catch{if(File.Exists(path))File.Delete(path);throw;}
 }
 void UpdateMessage(string msg){
 if(pages.Count>0)MessageBox.Show(this,msg,"HexVault");else Announce(msg);
 }
 async void Updates(bool explicitCheck){
 if(updating){if(explicitCheck)UpdateMessage("An update check is already in progress.");return;}
 updating=true;bool approved=false;
 try{
 var tag=await Task.Run(()=>{using(var web=ReleaseClient()){var r=(D)Data.Parse(web.DownloadString("https://api.github.com/repos/nat1ef/RiftShelf/releases/latest"));if(r==null||r.B("draft")||r.B("prerelease")||r.S("tag_name")=="")throw new InvalidDataException();return r.S("tag_name");}});
 if(IsDisposed||exiting)return;
 if(!Newer(tag,Version)){if(explicitCheck)UpdateMessage("Up to date · "+Version);return;}
 if(!explicitCheck&&(!Visible||WindowState==FormWindowState.Minimized||logging||pending!=null||phase=="InProgress"||pages.Count>0)){
 Announce("HexVault "+tag+" available · Settings → Check updates");return;}
 if(!Confirm("Update HexVault to "+tag+" from GitHub?\n\nDownload and verify the unsigned installer, then close HexVault and open Setup. Your profiles will be kept."))return;
 approved=true;
 Announce("Downloading HexVault "+tag+"…");
 var setup=await Task.Run(()=>FetchSetup(tag));
 if(IsDisposed||exiting)return;
 if(logging||pending!=null||syncing||phase=="InProgress"||pages.Count>0&&!explicitCheck){
 File.Delete(setup);UpdateMessage("Finish the current activity, then check for updates again.");return;}
 System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(setup){UseShellExecute=true});
 exiting=true;Close();
 }catch(InvalidDataException){if(!IsDisposed)UpdateMessage("Update verification failed · installation stopped.");}
 catch{if(!IsDisposed&&(explicitCheck||approved))UpdateMessage("Update unavailable · try again later.");}
 finally{updating=false;}
 }
}
}
