using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
static class Dpm {
 internal static string Url(string id){
 var parts=id.Trim().Split('#');
 if(parts.Length!=2||parts.Any(x=>String.IsNullOrWhiteSpace(x)||x.Length>64))return "";
 return "https://dpm.lol/"+Uri.EscapeDataString(parts[0].Trim())+"-"+Uri.EscapeDataString(parts[1].Trim());
 }
 internal static bool Need(D a,string key){
 var q=a.Obj(key);
 return q==null||q.S("source")=="DPM"||q.Tier()<0;
 }
 internal static readonly string[] Keys={"solo","flex"};
 internal static D Parse(string html,string id){
 var ranks=new D();
 var timeout=TimeSpan.FromMilliseconds(500);
 var flags=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;
 var body=Regex.Replace(html,@"(?s)<(script|style)\b[^>]*>.*?</\1\s*>"," ",flags,timeout);
 body=Regex.Replace(body,@"<img\b[^>]*?\balt\s*=\s*[""'](IRON|BRONZE|SILVER|GOLD|PLATINUM|EMERALD|DIAMOND|MASTER|GRANDMASTER|CHALLENGER)[""'][^>]*>"," $1 ",flags,timeout);
 body=WebUtility.HtmlDecode(Regex.Replace(body,"<[^>]+>"," ",flags,timeout));
 body=Regex.Replace(body,@"\s+"," ").Trim();
 if(Url(id)==""||!Regex.IsMatch(body,@"(?:^|\s)"+Regex.Escape(id).Replace(@"\#",@"\s*#\s*")+@"\s*[-–|]\s*DPM\.LOL\b",flags,timeout))return ranks;
 foreach(string key in Keys){
 var label="Ranked "+(key=="solo"?"Solo":"Flex");
 var m=Regex.Match(body,Regex.Escape(label)+@"\s+(IRON|BRONZE|SILVER|GOLD|PLATINUM|EMERALD|DIAMOND|MASTER|GRANDMASTER|CHALLENGER)\s*(?:\1\s+)?(IV|III|II|I)?\s*[-–·]?\s*([0-9,]{1,6})\s*LP\b(?:\s*([\d,]{1,7})\s*W\s*[-–]?\s*([\d,]{1,7})\s*L)?",flags,timeout);
 if(!m.Success)continue;
 string tier=m.Groups[1].Value.ToUpperInvariant(),div=m.Groups[2].Value.ToUpperInvariant();
 int lp,w=-1,l=-1;
 if((Array.IndexOf(Stats.Tiers,tier)<8)!=(div!="")||!int.TryParse(m.Groups[3].Value.Replace(",",""),out lp)||lp>5000||div!=""&&lp>100)continue;
 if(m.Groups[4].Success){w=int.Parse(m.Groups[4].Value.Replace(",",""));l=int.Parse(m.Groups[5].Value.Replace(",",""));}
 ranks[key]=new D{{"source","DPM"},{"rank_tier",tier},{"rank_div",div},{"lp",lp},{"wins",w},{"losses",l},{"winrate",w<0?"-":Stats.Rate(w,w+l)},{"at",Data.Now}};
 }
 return ranks;
 }
 internal static D Fetch(string id){
 try{
 string url=Url(id);if(url=="")return new D();
 var req=(HttpWebRequest)WebRequest.Create(url);
 req.UserAgent="HexVault/1.0.20";req.Timeout=4500;req.ReadWriteTimeout=3500;
 req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
 using(var response=req.GetResponse())
 using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8)){
 var chars=new char[4096];var buf=new StringBuilder();int n;
 while(buf.Length<3000000&&(n=reader.Read(chars,0,chars.Length))>0)buf.Append(chars,0,n);
 return Parse(buf.ToString(),id);
 }
 }catch{return new D();}
 }
 internal static bool Merge(D a,D ranks){
 bool changed=false;
 foreach(var key in Keys)if(Need(a,key)&&ranks.Obj(key)!=null&&(a.Obj(key).N("wins",-1)<0||ranks.Obj(key).N("wins",-1)>=0)){a[key]=ranks[key];changed=true;}
 return changed;
 }
 internal static string Note(D a){
 var queues=Keys.Where(k=>a.Obj(k).S("source")=="DPM").ToArray();
 return queues.Length==0?"":"    /    DPM.LOL: "+String.Join(", ",queues);
 }
}
}