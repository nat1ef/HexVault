using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
static class Dpm {
 internal static string Url(string id){
 var parts=id.Trim().Split('#');
 if(parts.Length!=2||parts.Any(x=>String.IsNullOrWhiteSpace(x)||x.Length>64))return "";
 return "https://dpm.lol/"+Uri.EscapeDataString(parts[0].Trim())+"-"+Uri.EscapeDataString(parts[1].Trim());
 }
}
static class PublicRanks {
 internal static readonly string[] Keys={"solo","flex"};
 internal static string Region(string server){
 int i=Array.IndexOf("EUW1 EUN1 NA1 KR TR1 BR1 JP1 LA1 LA2 OC1 RU ME1 SG2 TW2 VN2".Split(' '),server.ToUpperInvariant());
 return i<0?"":"euw eune na kr tr br jp lan las oce ru me sg tw vn".Split(' ')[i];
 }
 internal static string Url(string id,string server){
 string region=Region(server);
 if(region==""||!Regex.IsMatch(id,@"^[^#/?\\\p{C}]{1,32}#[\p{L}\d]{2,5}$")||Dpm.Url(id)=="")return "";
 return "https://op.gg/lol/summoners/"+region+"/"+Uri.EscapeDataString(id.Replace('#','-'));
 }
 internal static string[] Multi(D[] rows){
 var links=new System.Collections.Generic.List<string>();
 foreach(var group in rows.Where(a=>Url(a.S("riot_id"),a.S("server"))!="").GroupBy(a=>Region(a.S("server")))){
 var names=group.Select(a=>a.S("riot_id")).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
 for(int i=0;i<names.Length;i+=5)
 links.Add("https://op.gg/lol/multisearch/"+group.Key+"?summoners="+Uri.EscapeDataString(String.Join(", ",names.Skip(i).Take(5))));
 }
 return links.ToArray();
 }
 internal static bool Need(D a,string key){
 var q=a.Obj(key);
 return q==null||q.S("source")=="OP.GG"||q.S("source")=="DPM"||q.Tier()<0;
 }
 internal static D Parse(string html,string id){
 var ranks=new D();
 var time=TimeSpan.FromSeconds(1);
 var flags=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;
 var body=Regex.Replace(html,@"(?s)<(script|style)\b[^>]*>.*?</\1\s*>"," ",flags,time);
 body=WebUtility.HtmlDecode(Regex.Replace(body,"<[^>]+>"," ",flags,time));
 body=Regex.Replace(body,@"\s+"," ").Trim();
 var parts=id.Split('#');
 if(parts.Length!=2||!Regex.IsMatch(body,@"(?:^|\s)"+Regex.Escape(parts[0])+@"\s*#\s*"+Regex.Escape(parts[1])+@"(?=\s|$)",flags,time))return ranks;
 foreach(string key in Keys){
 var label=key=="solo"?@"Ranked Solo(?:\s*/\s*Duo)?":"Ranked Flex";
 var m=Regex.Match(body,label+@"\s+(IRON|BRONZE|SILVER|GOLD|PLATINUM|EMERALD|DIAMOND|MASTER|GRANDMASTER|CHALLENGER)\s*([1-4])?\s+([\d,]{1,6})\s*LP\s+([\d,]{1,7})\s*W\s*([\d,]{1,7})\s*L\s*Win rate\s*(\d{1,3})\s*%",flags,time);
 if(!m.Success)continue;
 string tier=m.Groups[1].Value.ToUpperInvariant(),div=m.Groups[2].Value;
 int lp,w,l,wr;
 if((Array.IndexOf(Stats.Tiers,tier)<8)!=(div!="")||!int.TryParse(m.Groups[3].Value.Replace(",",""),out lp)||lp>5000||div!=""&&lp>100)continue;
 if(!int.TryParse(m.Groups[4].Value.Replace(",",""),out w)||!int.TryParse(m.Groups[5].Value.Replace(",",""),out l)||!int.TryParse(m.Groups[6].Value,out wr)||w+l==0||Math.Abs(wr-100.0*w/(w+l))>0.51)continue;
 ranks[key]=new D{{"source","OP.GG"},{"rank_tier",tier},{"rank_div",div==""?"":new[]{"I","II","III","IV"}[int.Parse(div)-1]},{"lp",lp},{"wins",w},{"losses",l},{"winrate",wr+"%"},{"at",Data.Now}};
 }
 return ranks;
 }
 internal static D Fetch(string id,string server){
 string url=Url(id,server);if(url=="")return new D();
 var req=(HttpWebRequest)WebRequest.Create(url);
 req.UserAgent="HexVault/1.0.24";req.Timeout=12000;req.ReadWriteTimeout=8000;
 req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
 using(var response=req.GetResponse())
 using(var reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8)){
 var chars=new char[4096];var buf=new StringBuilder();int n;
 while(buf.Length<4000000&&(n=reader.Read(chars,0,chars.Length))>0)buf.Append(chars,0,n);
 return Parse(buf.ToString(),id);
 }
 }
 internal static bool Merge(D a,D ranks){
 bool changed=false;
 foreach(var key in Keys)if(Need(a,key)&&ranks.Obj(key)!=null){a[key]=ranks[key];changed=true;}
 return changed;
 }
 internal static string Note(D a){
 var queues=Keys.Where(k=>a.Obj(k).S("source")=="OP.GG").ToArray();
 return queues.Length==0?"":"    /    OP.GG: "+String.Join(", ",queues);
 }
}
partial class Shelf {
 async void BatchRanks(Button button){
 var all=Data.Accounts.Where(a=>PublicRanks.Keys.Any(k=>PublicRanks.Need(a,k))).ToList();
 var list=all.Where(a=>PublicRanks.Url(a.S("riot_id"),a.S("server"))!="").ToArray();
 int skipped=all.Count-list.Length;
 if(list.Length==0){Announce(skipped>0?"Edit profiles to add Riot ID and server.":"All ranks available from League.");return;}
 if(!Confirm("Look up missing ranks for "+list.Length+" profiles on OP.GG?\n\nOnly public Riot IDs and regions are sent. OP.GG stats may be delayed. League ranks take priority.\n\nMissing Riot ID or region: "+skipped+" (use the pencil to edit)."))return;
 button.Enabled=false;
 int done=0,updated=0,solo=0,flex=0;
 try{
 foreach(var a in list){
 if(done>0)await Task.Delay(1300);
 if(IsDisposed||exiting)return;
 button.Text=(++done)+" / "+list.Length;
 string id=a.S("riot_id"),server=a.S("server");
 D ranks;
 try{ranks=await Task.Run(()=>PublicRanks.Fetch(id,server));}
 catch(WebException e){using(var response=e.Response as HttpWebResponse){if(response!=null&&((int)response.StatusCode==429||(int)response.StatusCode==403)){Announce("OP.GG unavailable. Updated "+updated+" profiles. Try later.");return;}}continue;}
 catch{continue;}
 if(IsDisposed||exiting)return;
 if(!Data.Accounts.Contains(a)||id!=a.S("riot_id")||server!=a.S("server"))continue;
 if(PublicRanks.Need(a,"solo")&&ranks.ContainsKey("solo"))solo++;
 if(PublicRanks.Need(a,"flex")&&ranks.ContainsKey("flex"))flex++;
 if(PublicRanks.Merge(a,ranks)){Data.Save();updated++;}
 }
 Announce("OP.GG · "+updated+"/"+list.Length+" profiles · Solo "+solo+" · Flex "+flex+" · Skipped "+skipped);
 }catch{Announce("Rank sync interrupted. Check saved profiles.");}
 finally{if(!IsDisposed&&!exiting){button.Text="Sync Ranks";button.Enabled=true;if(updated>0)DrawCards();}}
 }
}
}