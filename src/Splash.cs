using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net;
using System.Text;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Threading.Tasks;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
static class Splash {
 const string Root="/lol-game-data/assets/";
 internal static IEnumerable<D> Skins(D champion){
 return champion.A("skins").SelectMany(s=>new[]{s}.Concat(s.Obj("questSkinInfo").A("tiers")).Concat(s.A("forms"))).Where(x=>x.N("id")>0).GroupBy(x=>x.N("id")).Select(g=>g.First());
 }
 internal static D Find(D info,long id){
 var all=Skins(info).ToArray();
 return all.FirstOrDefault(x=>x.N("id")==id)??all.FirstOrDefault(x=>x.A("chromas").Any(y=>y.N("id")==id));
 }
 internal static bool Valid(string path){
 return path.StartsWith(Root,StringComparison.OrdinalIgnoreCase)&&!path.Contains("..")&&path.IndexOfAny(new[]{'?','#','\\',':'})<0;
 }
 static byte[] Remote(string path){
 if(!Valid(path))return null;
 try{
 var req=(HttpWebRequest)WebRequest.Create("https://raw.communitydragon.org/latest/plugins/rcp-be-lol-game-data/global/default/"+path.Substring(Root.Length).ToLowerInvariant());
 req.Timeout=8000;req.ReadWriteTimeout=8000;req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
 using(var response=req.GetResponse())using(var stream=response.GetResponseStream())using(var output=new MemoryStream()){
 byte[] b=new byte[32768];int n;while((n=stream.Read(b,0,b.Length))>0){if(output.Length+n>12000000)return null;output.Write(b,0,n);}return output.ToArray();}
 }catch{return null;}
 }
 internal static object Catalog(League api,long id){
 string path=Root+"v1/"+(id==0?"champion-summary":"champions/"+id)+".json";
 var folder=Path.Combine(Data.Dir,"Splash");var file=Path.Combine(folder,id+".json");
 object cached=null;
 try{cached=Data.Parse(File.ReadAllText(file));if(File.GetLastWriteTimeUtc(file)>DateTime.UtcNow.AddDays(-1))return cached;}catch{}
 object result=api==null?null:api.Get(path);
 if(result==null)try{var bytes=Remote(path);if(bytes!=null)result=Data.Parse(Encoding.UTF8.GetString(bytes).TrimStart('\uFEFF'));}catch{}
 if(result==null)return cached;
 try{Directory.CreateDirectory(folder);File.WriteAllText(file,Data.Dump(result));}catch{}
 return result;
 }
 internal static Bitmap Decode(byte[] b){
 if(b==null)return null;
 try{using(var ms=new MemoryStream(b))using(var img=Image.FromStream(ms))return new Bitmap(img);}catch{return null;}
 }
 internal static byte[] Picture(League api,D skin,bool tile=false){
 var paths=(tile?new[]{"tilePath","splashPath"}:new[]{"uncenteredSplashPath","splashPath"}).Select(k=>skin.S(k)).Where(Valid).Distinct().ToArray();
 foreach(bool remote in new[]{false,true})foreach(string path in paths){
 if(!remote&&api==null)continue;
 var bytes=remote?Remote(path):api.Call(path);
 using(var test=Decode(bytes))if(test!=null)return bytes;
 }
 return null;
 }
 internal static bool Minimize{get{return !Data.Pref.ContainsKey("minimizeTray")||Data.Pref.B("minimizeTray");}}
}
partial class Shelf {
 Bitmap wallpaper;
 static void Cover(Graphics g,Image pic,Rectangle r,int shade){
 if(r.Width<1||r.Height<1)return;
 float scale=Math.Max((float)r.Width/pic.Width,(float)r.Height/pic.Height);
 float w=r.Width/scale,h=r.Height/scale;
 g.DrawImage(pic,r,(pic.Width-w)*.5f,(pic.Height-h)*.35f,w,h,GraphicsUnit.Pixel);
 using(var veil=new SolidBrush(Color.FromArgb(shade,5,11,21)))g.FillRectangle(veil,r);
 }
 Tile accountHeader;
 void PaintWallpaper(){
 int w=viewport.Width,h=viewport.Height,top=accountHeader.Height;
 if(w<=0||h<=0)return;
 var old=viewport.BackgroundImage;var oldTop=accountHeader.BackgroundImage;
 Bitmap frame=null,header=null;
 if(wallpaper!=null){
 using(var full=new Bitmap(w,h+top)){
 using(var g=Graphics.FromImage(full)){
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 Cover(g,wallpaper,new Rectangle(0,0,w,h+top),(int)Math.Max(30,Math.Min(210,Data.Pref.N("wallShade",100))));
 using(var tint=new LinearGradientBrush(new Rectangle(0,0,w,top+1),Color.FromArgb(95,5,11,21),Color.FromArgb(0,5,11,21),90f))g.FillRectangle(tint,0,0,w,top);
 }
 header=full.Clone(new Rectangle(0,0,w,top),full.PixelFormat);
 frame=full.Clone(new Rectangle(0,top,w,h),full.PixelFormat);
 }
 }
 accountHeader.BackgroundImageLayout=viewport.BackgroundImageLayout=ImageLayout.None;
 accountHeader.BackgroundImage=header;viewport.BackgroundImage=frame;
 if(old!=null)old.Dispose();if(oldTop!=null)oldTop.Dispose();
 accountHeader.Invalidate(true);rail.Invalidate();cards.Invalidate(true);if(alternate!=null)alternate.Invalidate(true);
 } string WallPath(long id){return Path.Combine(Data.Dir,"Splash","wall-"+id+".jpg");}
 void LoadWallpaper(){
 var old=wallpaper;wallpaper=null;
 long id=Data.Pref.N("wallSkin");
 if(id>0)try{wallpaper=Splash.Decode(File.ReadAllBytes(WallPath(id)));}catch{}
 if(old!=null)old.Dispose();PaintWallpaper();
 }
 void StoreWall(long id,string name,int shade,Image art){
 if(id>0){
 if(art==null)return;
 string file=WallPath(id);Directory.CreateDirectory(Path.GetDirectoryName(file));
 string tmp=file+".tmp";art.Save(tmp,System.Drawing.Imaging.ImageFormat.Jpeg);
 if(File.Exists(file))File.Replace(tmp,file,null);else File.Move(tmp,file);
 }
 Data.Pref["wallSkin"]=id;Data.Pref["wallName"]=name;Data.Pref["wallShade"]=shade;
 Data.Save();LoadWallpaper();
 }
}
}