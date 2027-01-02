using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using D=System.Collections.Generic.Dictionary<string,object>;

namespace HexVault {
static class Data {
 internal static string Home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"RiftShelf");
 internal static string Dir=Directory.Exists(Path.Combine(Home,"Desktop"))?Path.Combine(Home,"Desktop"):Path.Combine(Path.GetDirectoryName(Home),"HexVault","Desktop");
 internal static string FileName {get{return Path.Combine(Dir,"profiles.json");}}
 internal static D State=new D();
 internal static List<D> Accounts=new List<D>();
 internal static D Pref=new D();
 static JavaScriptSerializer Json(){return new JavaScriptSerializer{MaxJsonLength=128*1024*1024,RecursionLimit=100};}
 internal static object Parse(string s){return Json().DeserializeObject(s);}
 internal static string Dump(object a){return Json().Serialize(a);}
 internal static object V(this D d,string k){object o;return d!=null&&d.TryGetValue(k,out o)?o:null;}
 internal static string S(this D d,string k){return Convert.ToString(d.V(k))??"";}
 internal static long N(this D d,string k,long fallback=0){long n;return long.TryParse(d.S(k),out n)?n:fallback;}
 internal static bool B(this D d,string k){return String.Equals("true",d.S(k),StringComparison.OrdinalIgnoreCase);}
 internal static D Obj(this D d,string k){return d.V(k) as D;}
 internal static IEnumerable<D> Rows(object o){var arr=o as System.Collections.IEnumerable;return arr==null?Enumerable.Empty<D>():arr.OfType<D>();}
 internal static IEnumerable<D> A(this D d,string k){return Rows(d.V(k));}
 internal static long Now {get{return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();}}
 internal static string When(long t){return t<=0||t>253402300799999?"—":DateTimeOffset.FromUnixTimeMilliseconds(t).LocalDateTime.ToString("dd MMM yyyy  HH:mm");}
 internal static string Seal(string text){return Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(text),null,DataProtectionScope.CurrentUser));}
 internal static string Open(string s){return Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(s),null,DataProtectionScope.CurrentUser));}
 internal static string Title(this D a){return a.S("riot_id").Length>0?a.S("riot_id"):"New profile · "+a.S("id").Substring(0,4);}
 internal static void Load(){
 Directory.CreateDirectory(Dir);
 if(!File.Exists(FileName))return;
 var state=Parse(File.ReadAllText(FileName)) as D;
 if(state==null||state.N("schema")!=2||!(state.V("accounts") is object[]))throw new InvalidDataException();
 Accounts=state.A("accounts").ToList();Pref=state.Obj("preferences")??new D();State=state;
 }
 internal static void Save(){
 State["schema"]=2;State["accounts"]=Accounts;State["preferences"]=Pref;
 string tmp=FileName+"."+Guid.NewGuid().ToString("N");
 File.WriteAllText(tmp,Dump(State),new UTF8Encoding(false));
 if(File.Exists(FileName)){
 var dir=Directory.CreateDirectory(Path.Combine(Dir,"Backups"));
 string backup=Path.Combine(dir.FullName,DateTime.Today.ToString("yyyy-MM-dd")+".json");
 if(!File.Exists(backup))File.Copy(FileName,backup);
 File.Replace(tmp,FileName,null);
 foreach(var f in dir.GetFiles("????-??-??.json").OrderByDescending(x=>x.Name).Skip(14))try{f.Delete();}catch(IOException){}
 }else File.Move(tmp,FileName);
 }
 internal static string Legacy(){return new[]{Path.Combine(Home,"Classic"),Home,Path.Combine(Path.GetDirectoryName(Home),"lolhub-electron")}.FirstOrDefault(p=>File.Exists(Path.Combine(p,"accounts.json")));}
 internal static void Migrate(string dir){
 if(Accounts.Count>0)throw new InvalidOperationException();
 var list=new List<D>();
 object source=Parse(File.ReadAllText(Path.Combine(dir,"accounts.json")));
 if(!(source is object[]))throw new InvalidDataException();
 foreach(D a in Rows(source)){
 if(a.S("id").Length<4)a["id"]=Guid.NewGuid().ToString("N");
 string value=a.S("login_pw");
 if(value.Length>0){
 string[] pair=value.Split(':');
 if(pair.Length==2){
 using(var aes=Aes.Create()){
 aes.Key=File.ReadAllBytes(Path.Combine(dir,"secret.key"));aes.IV=Hex(pair[0]);
 var raw=Hex(pair[1]);using(var read=aes.CreateDecryptor())value=Encoding.UTF8.GetString(read.TransformFinalBlock(raw,0,raw.Length));
 }}
 a["protected"]=Seal(value);
 if(Open(a.S("protected"))!=value)throw new InvalidDataException();
 }
 a.Remove("login_pw");list.Add(a);
 }
 var cfg=Path.Combine(dir,"config.json");
 if(File.Exists(cfg)){var c=Parse(File.ReadAllText(cfg)) as D;
 Pref=c.Obj("gameTools")??new D();Pref["riotPath"]=c.S("riotPath");Pref["lolPath"]=c.S("lolPath");}
 Accounts=list;Save();
 }
 static byte[] Hex(string s){if(s.Length%2!=0)throw new InvalidDataException();return Enumerable.Range(0,s.Length/2).Select(i=>Convert.ToByte(s.Substring(2*i,2),16)).ToArray();}
 internal static void Transfer(string file,bool export,string phrase){
 if(phrase.Length<10)throw new ArgumentException("Use at least ten characters.");
 using(var aes=Aes.Create()){
 var salt=new byte[16];byte[] payload=null;
 if(export){using(var rng=RandomNumberGenerator.Create())rng.GetBytes(salt);}
 else {payload=File.ReadAllBytes(file);if(payload.Length<80)throw new InvalidDataException();Array.Copy(payload,salt,16);aes.IV=payload.Skip(16).Take(16).ToArray();}
 using(var derive=new Rfc2898DeriveBytes(phrase,salt,210000,HashAlgorithmName.SHA256)){
 aes.Key=derive.GetBytes(32);
 using(var mac=new HMACSHA256(derive.GetBytes(32))){
 if(export){
 var copy=Accounts.Select(a=>new D(a)).ToList();
 foreach(var a in copy){if(a.S("protected")!="")a["login_pw"]=Open(a.S("protected"));a.Remove("protected");}
 var bytes=Encoding.UTF8.GetBytes(Dump(copy));
 using(var enc=aes.CreateEncryptor())payload=salt.Concat(aes.IV).Concat(enc.TransformFinalBlock(bytes,0,bytes.Length)).ToArray();
 File.WriteAllBytes(file,payload.Concat(mac.ComputeHash(payload)).ToArray());
 }else{
 var tag=mac.ComputeHash(payload,0,payload.Length-32);int diff=0;
 for(int i=0;i<32;i++)diff|=tag[i]^payload[payload.Length-32+i];
 if(diff!=0)throw new InvalidDataException("Incorrect password or damaged backup.");
 List<D> profiles;
 using(var dec=aes.CreateDecryptor())profiles=Rows(Parse(Encoding.UTF8.GetString(dec.TransformFinalBlock(payload,32,payload.Length-64)))).ToList();
 foreach(var a in profiles){
 string password=a.S("login_pw");
 a.Remove("protected");a.Remove("login_pw");
 if(password.Length>0)a["protected"]=Seal(password);
 }
 foreach(var a in profiles)if(!Accounts.Any(x=>x.S("id")==a.S("id")||x.S("login_id")==a.S("login_id")))Accounts.Add(a);
 Save();
 }
 }}}
 }
}
}
