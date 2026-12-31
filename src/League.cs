using System;
using System.IO;
using System.Net;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
class League {
 internal static string Riot="",Game="";
 internal static Dictionary<long,string> Names=new Dictionary<long,string>();
 internal const string Who="/lol-summoner/v1/current-summoner";
 string port,auth;
 internal static void Locate(){
 D map=null;
 try{map=Data.Parse(File.ReadAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),"Riot Games","RiotClientInstalls.json"))) as D;}catch{}
 var dirs=DriveInfo.GetDrives().Where(x=>x.DriveType==DriveType.Fixed).Select(x=>Path.Combine(x.Name,"Riot Games")).ToList();
 Riot=new[]{Data.Pref.S("riotPath"),map.S("rc_live"),map.S("rc_default")}.Concat(dirs.Select(x=>Path.Combine(x,"Riot Client","RiotClientServices.exe"))).FirstOrDefault(p=>File.Exists(p)&&String.Equals(Path.GetFileName(p),"RiotClientServices.exe",StringComparison.OrdinalIgnoreCase))??"";
 if(Riot!="")Riot=Path.GetFullPath(Riot);
 var locations=(map.Obj("associated_client")??new D()).Keys.Where(x=>x.TrimEnd('/','\\').EndsWith("League of Legends",StringComparison.OrdinalIgnoreCase));
 Game=new[]{Data.Pref.S("lolPath")}.Concat(locations.Concat(dirs.Select(x=>Path.Combine(x,"League of Legends"))).Select(x=>Path.Combine(x,"LeagueClient.exe"))).FirstOrDefault(p=>File.Exists(p)&&Path.GetFileName(p).Equals("LeagueClient.exe",StringComparison.OrdinalIgnoreCase))??"";
 if(Game!="")Game=Path.GetFullPath(Game);
 }
 internal static bool Running(string name){var all=Process.GetProcessesByName(name);foreach(var p in all)p.Dispose();return all.Length>0;}
 internal static League Connect(){
 try{
 if(Game=="")return null;
 var file=Path.Combine(Path.GetDirectoryName(Game),"lockfile");
 using(var fs=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete))
 using(var rd=new StreamReader(fs)){
 var fields=rd.ReadLine().Split(':');ushort n;
 if(fields.Length!=5||!ushort.TryParse(fields[2],out n)||n==0||fields[4]!="https")return null;
 return new League{port=n.ToString(),auth=Convert.ToBase64String(Encoding.UTF8.GetBytes("riot:"+fields[3]))};
 }}catch{return null;}
 }
 internal byte[] Call(string route,string method="GET",D payload=null){
 if(!route.StartsWith("/")||route.StartsWith("//"))return null;
 try{
 var req=(HttpWebRequest)WebRequest.Create("https://127.0.0.1:"+port+route);
 req.Proxy=null;req.AllowAutoRedirect=false;req.Timeout=3800;req.ReadWriteTimeout=3800;req.Method=method;
 req.ServerCertificateValidationCallback=delegate{return true;};
 req.Headers["Authorization"]="Basic "+auth;
 if(method!="GET"){
 var body=Encoding.UTF8.GetBytes(payload==null?"":Data.Dump(payload));req.ContentType="application/json";req.ContentLength=body.Length;
 if(body.Length>0)using(var output=req.GetRequestStream())output.Write(body,0,body.Length);
 }
 using(var res=(HttpWebResponse)req.GetResponse())using(var stream=res.GetResponseStream())using(var buf=new MemoryStream()){
 if((int)res.StatusCode>=300)return null;
 var block=new byte[16384];int count;
 while((count=stream.Read(block,0,block.Length))>0){if(buf.Length+count>32000000)return null;buf.Write(block,0,count);}
 return buf.ToArray();
 }
 }catch{return null;}
 }
 internal object Get(string route){var b=Call(route);if(b==null)return null;try{return Data.Parse(Encoding.UTF8.GetString(b));}catch{return null;}}
 internal static long Balance(object value,string currency){
 var row=value as D;
 if(row!=null){
 foreach(var key in new[]{currency,"balance","amount","quantity","value"}){
 var pair=row.FirstOrDefault(p=>string.Equals(p.Key,key,StringComparison.OrdinalIgnoreCase));
 if(pair.Value!=null){long result=Balance(pair.Value,currency);if(result>=0)return result;}
 }
 return -1;
 }
 long n;return long.TryParse(Convert.ToString(value),out n)&&n>=0?n:-1;
 }
 internal D Read(string route){return Get(route) as D;}
 internal static string Identity(D s){return s.S("gameName")==""||s.S("tagLine")==""?"":s.S("gameName")+"#"+s.S("tagLine");}
 internal static bool Same(string a,string b){return !String.IsNullOrWhiteSpace(a)&&String.Equals(a.Trim(),b.Trim(),StringComparison.OrdinalIgnoreCase);}
 internal static string[] ChoiceNames(){return Names.Values.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x=>x).ToArray();}
 internal static long Resolve(string name){long id;if(long.TryParse(name,out id))return Names.ContainsKey(id)?id:0;return Names.Where(x=>Same(x.Value,name)).Select(x=>x.Key).DefaultIfEmpty(0L).Min();}
 internal static string Champion(long id){string n;return Names.TryGetValue(id,out n)?n:"#"+id;}
 internal static Dictionary<long,string> Champions(League client){
 var list=client==null?null:client.Get("/lol-game-data/assets/v1/champion-summary.json");
 var map=new Dictionary<long,string>();
 foreach(var c in Data.Rows(list))if(c.N("id")>0)map[c.N("id")]=c.S("name");
 if(map.Count>0)return map;
 try{
 using(var web=new WebClient()){
 var ver=((object[])Data.Parse(web.DownloadString("https://ddragon.leagueoflegends.com/api/versions.json")))[0].ToString();
 var info=(D)Data.Parse(Encoding.UTF8.GetString(web.DownloadData("https://ddragon.leagueoflegends.com/cdn/"+ver+"/data/en_US/champion.json")));
 foreach(D c in info.Obj("data").Values)map[c.N("key")]=c.S("name");
 }}catch{}
 return map;
 }
 internal static string ImageData(byte[] bytes,int width){
 if(bytes==null)return "";
 try{using(var input=new MemoryStream(bytes))using(var source=Image.FromStream(input))using(var image=new Bitmap(source,new Size(width,Math.Max(1,source.Height*width/source.Width))))using(var output=new MemoryStream()){
 image.Save(output,ImageFormat.Jpeg);return "data:image/jpeg;base64,"+Convert.ToBase64String(output.ToArray());
 }}catch{return "";}
 }
 internal D Art(D s,D old){
 if(s.S("puuid")=="")return null;
 string query="?puuid="+Uri.EscapeDataString(s.S("puuid"));
 var profile=Read("/lol-summoner/v1/summoner-profile"+query)??Read("/lol-summoner/v1/summoner-profile/"+query);
 var id=profile.N("backgroundSkinId",-1);
 if(id<0||profile.S("puuid")!=""&&profile.S("puuid")!=s.S("puuid"))return null;
 if(id==0)return new D{{"id",0}};
 if(old.N("id")==id&&old.S("image")!="")return old;
 var info=Read("/lol-game-data/assets/v1/champions/"+(id/1000)+".json");
 var skin=info.A("skins").FirstOrDefault(x=>x.N("id")==id||x.A("chromas").Any(y=>y.N("id")==id));
 string asset=skin.S("splashPath");if(asset=="")asset=skin.S("uncenteredSplashPath");
 if(!asset.StartsWith("/lol-game-data/assets/",StringComparison.OrdinalIgnoreCase)||asset.Contains(".."))return null;
 string img=ImageData(Call(asset),840);
 return img==""?null:new D{{"id",id},{"image",img}};
 }
 // Runs only in the worker that reads the snapshot. The final identity check
 // still applies when a session changes during startup.
 internal object Collection(string route){
 object result=Get(route);
 foreach(int delay in new[]{1200,3000}){
 if(result is object[])break;
 System.Threading.Thread.Sleep(delay);
 result=Get(route);
 }
 return result;
 }
 internal static string Platform(string value){
 var aliases="EUW EUNE KR NA JP TR BR OCE LAN LAS RU ME SG TW VN".Split(' ');
 var codes="EUW1 EUN1 KR NA1 JP1 TR1 BR1 OC1 LA1 LA2 RU ME1 SG2 TW2 VN2".Split(' ');
 var v=(value??"").Trim().ToUpperInvariant();int i=Array.IndexOf(aliases,v);
 return i>=0?codes[i]:codes.Contains(v)?v:"";
 }
 internal D Snapshot(D who,D prior,bool full){
 var changes=new D();var missing=new List<string>();
 var server=Platform(Read("/lol-login/v1/session").S("platformId"));
 if(server=="")server=Platform(Read("/riotclient/region-locale").S("region"));
 if(server!="")changes["server"]=server;
 var rank=Read("/lol-ranked/v1/current-ranked-stats");
 foreach(var key in new[]{"solo","flex"}){
 var q=Stats.Read(rank,key=="solo"?"RANKED_SOLO_5x5":"RANKED_FLEX_SR");
 if(q==null&&full&&key=="flex"){
 var refreshed=Read("/lol-ranked/v1/current-ranked-stats");
 q=Stats.Read(refreshed,"RANKED_FLEX_SR");
 if(q==null&&who.S("puuid")!="")q=Stats.Read(Read("/lol-ranked/v1/ranked-stats/"+Uri.EscapeDataString(who.S("puuid"))),"RANKED_FLEX_SR");
 }
 if(q==null)missing.Add(key);else changes[key]=q;}
 var history=Read("/lol-match-history/v1/products/lol/current-summoner/matches?begIndex=0&endIndex=19");
 if(history==null&&who.S("puuid")!="")history=Read("/lol-match-history/v1/products/lol/"+Uri.EscapeDataString(who.S("puuid"))+"/matches?begIndex=0&endIndex=19");
 if(history==null)missing.Add("history");else changes["recent"]=Stats.Games(history,who);
 if(who.N("summonerLevel")>0)changes["level"]=who.N("summonerLevel");else missing.Add("level");
 if(full){
 long be=-1,rp=-1;
 foreach(var route in new[]{"/lol-store/v1/wallet","/lol-inventory/v1/wallet?currencyTypes=%5B%22lol_blue_essence%22%2C%22RP%22%5D"}){
 var wallet=Read(route);
 if(be<0)be=wallet.N("ip",wallet.N("blueEssence",Balance(wallet,"lol_blue_essence")));
 if(rp<0)rp=wallet.N("rp",wallet.N("RP",wallet.N("LOL_RIOT_POINTS",-1)));
 if(be>=0&&rp>=0)break;
 }
 if(be<0)be=Balance(Get("/lol-inventory/v1/wallet/lol_blue_essence"),"lol_blue_essence");
 if(rp<0)rp=Balance(Get("/lol-inventory/v1/wallet/RP"),"RP");
 if(be>=0)changes["blue_essence"]=be;
 if(rp>=0)changes["rp"]=rp;
 if(be<0||rp<0)missing.Add("wallet");
 var art=Art(who,prior);if(art!=null)changes["profileArt"]=art;else missing.Add("background");
 foreach(string key in new[]{"champions","skins"}){
 var inv=Collection("/lol-champions/v1/inventories/"+who.N("summonerId")+"/"+key+"-minimal");
 if(!(inv is object[])){missing.Add(key);continue;}
 changes[key]=Data.Rows(inv).Where(x=>x.Obj("ownership").B("owned")).Select(x=>new D{{"id",x.N("id")},{"name",x.S("name")},{"championId",x.N("championId")},{"alias",x.S("alias")}}).ToArray();
 }
 }
 var end=Read(Who);
 if(!Same(Identity(end),Identity(who))||end.S("puuid")!=who.S("puuid"))return null;
 changes["missing"]=String.Join(", ",missing);return changes;
 }
 internal static void Apply(D a,D changes){
 foreach(var item in changes){
 if(item.Key=="solo"||item.Key=="flex"){Stats.Record(a,item.Key,item.Value as D);a.Remove("penalty");}
 else if(item.Key=="recent")a["recent"]=changes.A("recent").Concat(a.A("recent")).GroupBy(x=>x.S("id")).Select(x=>x.First()).OrderByDescending(x=>x.N("time")).Take(200).ToList();
 else a[item.Key]=item.Value;
 }
 a["checkedAt"]=Data.Now;
 }
 internal static long Choice(D session,D cfg,D action){
 var cell=session.N("localPlayerCellId",-1);
 if(cell<0||action.N("actorCellId",-2)!=cell||action.B("completed")||!action.B("isInProgress"))return 0;
 var team=session.A("myTeam");var me=team.FirstOrDefault(x=>x.N("cellId")==cell);
 if(me==null)return 0;
 var taken=new HashSet<long>(team.Concat(session.A("theirTeam")).Select(x=>x.N("championId")));
 foreach(var k in new[]{"myTeamBans","theirTeamBans"})foreach(var val in session.Obj("bans").V(k) as object[]??new object[0])taken.Add(Convert.ToInt64(val));
 if(action.S("type")=="ban"&&cfg.B("autoBan")){
 var role=me.S("assignedPosition").ToLowerInvariant();
 string name=cfg.Obj("roleBans").S(role);if(name=="")name=cfg.S("banChamp");
 long id=Resolve(name);return id==0||taken.Contains(id)||team.Any(x=>x.N("cellId")!=cell&&x.N("championPickIntent")==id)?0:id;
 }
 if(action.S("type")=="pick"&&cfg.B("autoPick"))return new[]{Resolve(cfg.S("pickChamp")),Resolve(cfg.S("pickChamp2"))}.FirstOrDefault(x=>x>0&&!taken.Contains(x));
 return 0;
 }
 internal void Tools(string phase,D cfg){
 if(phase=="ReadyCheck"&&cfg.B("autoAccept"))Call("/lol-matchmaking/v1/ready-check/accept","POST");
 if(phase!="ChampSelect"||!cfg.B("autoBan")&&!cfg.B("autoPick"))return;
 var session=Read("/lol-champ-select/v1/session");
 foreach(var row in session.V("actions") as object[]??new object[0])foreach(var action in Data.Rows(row)){
 long id=Choice(session,cfg,action);
 if(id>0&&action.V("id")!=null){Call("/lol-champ-select/v1/session/actions/"+action.N("id"),"PATCH",new D{{"championId",id},{"completed",true}});return;}
 }
 }
}
}
