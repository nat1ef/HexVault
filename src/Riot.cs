using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Forms;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
static class Riot {
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")]static extern bool ShowWindowAsync(IntPtr h,int cmd);
 internal static void Launch(){
 if(!File.Exists(League.Riot))throw new FileNotFoundException("Set RiotClientServices.exe in Settings.");
 using(var p=Process.Start(new ProcessStartInfo(League.Riot,"--launch-product=league_of_legends --launch-patchline=live"){UseShellExecute=false})){}
 }
 static IntPtr Handle(bool league){
 var paths=league?new[]{Path.Combine(Path.GetDirectoryName(League.Game),"LeagueClientUx.exe")}:new[]{@"RiotClientElectron\Riot Client.exe","RiotClientUx.exe",@"UX\RiotClientUx.exe"}.Select(x=>Path.Combine(Path.GetDirectoryName(League.Riot),x)).ToArray();
 foreach(var name in league?new[]{"LeagueClientUx"}:new[]{"Riot Client","RiotClientUx"})
 foreach(var p in Process.GetProcessesByName(name))using(p){
 try{if(p.MainWindowHandle!=IntPtr.Zero&&paths.Contains(p.MainModule.FileName,StringComparer.OrdinalIgnoreCase))return p.MainWindowHandle;}catch{}
 }
 return IntPtr.Zero;
 }
 static AutomationElement[] Items(AutomationElement root,ControlType type){
 return root.FindAll(TreeScope.Descendants,new PropertyCondition(AutomationElement.ControlTypeProperty,type)).Cast<AutomationElement>().Where(x=>!x.Current.IsOffscreen).ToArray();
 }
 [DllImport("user32.dll")]static extern IntPtr WindowFromPoint(System.Drawing.Point point);
 [DllImport("user32.dll")]static extern IntPtr GetAncestor(IntPtr h,uint flags);
 [DllImport("user32.dll")]static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
 static bool OpenLeagueMenu(IntPtr h,System.Windows.Rect bounds){
 if(bounds.Width<900||bounds.Height<500||GetForegroundWindow()!=h)return false;
 double scale=bounds.Width/1600;
 var center=new System.Drawing.Point((int)Math.Round(bounds.Right-25*scale),(int)Math.Round(bounds.Top+19*scale));
 if(GetAncestor(WindowFromPoint(center),2)!=h)return false;
 int r=Math.Max(2,(int)Math.Round(4*scale));
 int pad=r+3;bool found=false;
 using(var sample=new System.Drawing.Bitmap(2*pad+1,2*pad+1)){
 using(var g=System.Drawing.Graphics.FromImage(sample))g.CopyFromScreen(center.X-pad,center.Y-pad,0,0,sample.Size);
 for(int cx=r;cx<=r+6&&!found;cx++)for(int cy=r;cy<=r+6&&!found;cy++){
 if(sample.GetPixel(cx,cy).GetBrightness()<.32)continue;
 int dark=0,light=0;
 for(int i=0;i<4;i++){
 int x=(i&1)==0?-1:1,y=(i&2)==0?-1:1;
 for(int j=r-1;j<=r;j++)if(sample.GetPixel(cx+x*j,cy+y*j).GetBrightness()>.31)light++;
 if(sample.GetPixel(cx+(i<2?x*r:0),cy+(i<2?0:y*r)).GetBrightness()<.31)dark++;
 }
 found=light>=6&&dark==4;
 }}
 if(!found||GetForegroundWindow()!=h)return false;
 Cursor.Position=center;
 if(Cursor.Position!=center||GetAncestor(WindowFromPoint(center),2)!=h||GetForegroundWindow()!=h)return false;
 mouse_event(2,0,0,0,UIntPtr.Zero);mouse_event(4,0,0,0,UIntPtr.Zero);return true;
 }
 internal static bool ShowSignOut(){
 try{
 var h=Handle(true);if(h==IntPtr.Zero)return false;
 if(IsIconic(h))ShowWindowAsync(h,9);
 SetForegroundWindow(h);Thread.Sleep(250);
 if(GetForegroundWindow()!=h)return false;
 var root=AutomationElement.FromHandle(h);var bounds=root.Current.BoundingRectangle;
 return OpenLeagueMenu(h,bounds);
 }catch{return false;}
 }
 internal static bool Fill(D a,Func<bool> valid){
 if(a.S("protected")==""||a.S("login_id")=="")return false;
 var until=DateTime.UtcNow.AddSeconds(45);
 while(valid()&&DateTime.UtcNow<until){
 Thread.Sleep(650);var h=Handle(false);if(h==IntPtr.Zero)continue;
 try{
 var inputs=Items(AutomationElement.FromHandle(h),ControlType.Edit).Where(x=>x.Current.IsEnabled&&x.Current.IsKeyboardFocusable).ToArray();
 if(inputs.Length!=2||inputs.Count(x=>x.Current.IsPassword)!=1)continue;
 var user=inputs.First(x=>!x.Current.IsPassword);var pass=inputs.First(x=>x.Current.IsPassword);
 if(IsIconic(h))ShowWindowAsync(h,9);
 SetForegroundWindow(h);Thread.Sleep(160);
 if(!valid()||GetForegroundWindow()!=h)return false;
 user.SetFocus();Thread.Sleep(120);
 if(!user.Current.HasKeyboardFocus||GetForegroundWindow()!=h)return false;
 ((ValuePattern)user.GetCurrentPattern(ValuePattern.Pattern)).SetValue(a.S("login_id"));
 pass.SetFocus();Thread.Sleep(180);
 if(!valid()||GetForegroundWindow()!=h||!pass.Current.HasKeyboardFocus||!pass.Current.IsPassword)return false;
 ((ValuePattern)pass.GetCurrentPattern(ValuePattern.Pattern)).SetValue(Data.Open(a.S("protected")));
 Thread.Sleep(250);
 if(!valid()||GetForegroundWindow()!=h||!pass.Current.HasKeyboardFocus)return false;
 SendKeys.SendWait("{ENTER}");return true;
 }catch(ElementNotAvailableException){continue;}catch{return false;}
 }return false;
 }
 internal static bool LeaguePage(string[] names){
 if(names.Any(x=>new[]{"VALORANT","Teamfight Tactics","Legends of Runeterra","League of Legends PBE","playvalorant.com","teamfighttactics.leagueoflegends.com"}.Contains(x,StringComparer.OrdinalIgnoreCase)))return false;
 return names.Any(x=>string.Equals(x,"leagueoflegends.com",StringComparison.OrdinalIgnoreCase)||x=="League of Legends"||x.StartsWith("League of Legends:",StringComparison.OrdinalIgnoreCase)||x.StartsWith("What is League of Legends?",StringComparison.OrdinalIgnoreCase));
 }
 internal static D Watch(bool allowPlay,out bool played){
 played=false;
 foreach(bool league in new[]{true,false}){
 if(league&&League.Game=="")continue;
 try{
 var h=Handle(league);if(h==IntPtr.Zero)continue;
 var root=AutomationElement.FromHandle(h);
 var labels=Items(root,ControlType.Text);
 var text=labels.Select(x=>x.Current.Name).Where(x=>x!=null&&x.Length<900).ToArray();
 for(int i=0;i<text.Length;i++){
 var ban=Stats.Penalty(String.Join(" ",text.Skip(i).Take(3)));
 if(ban!=null)return ban;
 }
 if(league||!allowPlay||League.Running("LeagueClient")||League.Running("LeagueClientUx"))continue;
 // Only the product pane counts. The social sidebar may list other games.
 var bounds=root.Current.BoundingRectangle;
 if(bounds.Width<400||bounds.Height<300)continue;
 var all=root.FindAll(TreeScope.Descendants,new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Hyperlink),new PropertyCondition(AutomationElement.ControlTypeProperty,ControlType.Button))).Cast<AutomationElement>().ToArray();
 var main=all.Select(x=>x.Current.Name??"").Concat(labels.Where(x=>x.Current.BoundingRectangle.Left<bounds.Left+0.70*bounds.Width).Select(x=>x.Current.Name??"")).ToArray();
 bool onlyLeague=LeaguePage(main);
 var play=all.Where(x=>x.Current.ControlType==ControlType.Button&&x.Current.IsEnabled&&!x.Current.IsOffscreen&&
 (new[]{"Play League of Legends","Launch League of Legends","Παίξε League of Legends"}.Contains(x.Current.Name,StringComparer.OrdinalIgnoreCase)||
 onlyLeague&&new[]{"Play","Παίξε","Παιξε"}.Contains(x.Current.Name,StringComparer.OrdinalIgnoreCase)))
 .Where(x=>{var b=x.Current.BoundingRectangle;return b.Width>0&&b.Height>0&&bounds.Contains(b.Left+b.Width/2,b.Top+b.Height/2)&&b.Left<bounds.Left+.72*bounds.Width;})
 .OrderBy(x=>x.Current.BoundingRectangle.Left).ThenBy(x=>x.Current.BoundingRectangle.Top).FirstOrDefault();
 if(play!=null&&!League.Running("LeagueClient")&&!League.Running("LeagueClientUx")){
 ((InvokePattern)play.GetCurrentPattern(InvokePattern.Pattern)).Invoke();played=true;return null;
 }
 }catch{}
 }
 return null;
 }
}
}
