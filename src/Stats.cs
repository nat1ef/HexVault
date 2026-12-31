using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
static class Stats {
 internal static string[] Tiers="UNRANKED IRON BRONZE SILVER GOLD PLATINUM EMERALD DIAMOND MASTER GRANDMASTER CHALLENGER".Split(' ');
 internal static string[] Roles={"top","jungle","middle","bottom","utility"};
 internal static string[] Labels={"Top","Jungle","Mid","Bot / ADC","Support"};
 internal static string Rate(long w,long n){return n>0?Math.Round(100.0*w/n)+"%":"—";}
 internal static int Tier(this D q){return Array.IndexOf(Tiers,q.S("rank_tier"));}
 internal static int Score(this D q){int t=q.Tier();return t<1?-1:Math.Min(t-1,7)*400+Math.Max(0,Array.IndexOf(new[]{"IV","III","II","I"},q.S("rank_div")))*100+(int)q.N("lp");}
 internal static string Rank(this D q){return q==null?"Awaiting sync":q.Tier()<1?"Unranked":(q.S("rank_tier")+" "+q.S("rank_div")).Trim()+"   "+q.N("lp")+" LP";}
 internal static D Read(D raw,string code){
 var q=raw.Obj("queueMap").Obj(code)??raw.A("queues").FirstOrDefault(x=>x.S("queueType")==code);
 string t=q.S("tier").Trim().ToUpperInvariant();
 // Some queue entries have no tier before placements. A missing queue is not evidence.
 if(q!=null&&q.ContainsKey("tier")&&(t==""||t=="NONE")&&q.N("leaguePoints",0)<=0&&(q.S("division")==""||q.S("division")=="NA"&&q.N("provisionalGamesRemaining")>0)&&q.S("rank")=="")t="UNRANKED";
 int tier=Array.IndexOf(Tiers,t);
 if(tier<0)return null;
 string div=tier>0&&tier<8?q.S("division"):"";
 if(tier>0&&tier<8&&div=="")div=q.S("rank");
 long w=q.N("wins",-1),l=q.N("losses",-1),lp=tier==0?0:q.N("leaguePoints",-1);
 if(lp<0||tier>0&&tier<8&&!new[]{"I","II","III","IV"}.Contains(div))return null;
 return new D{{"rank_tier",t},{"rank_div",div},{"lp",lp},{"wins",w},{"losses",l},{"winrate",w>=0&&l>=0?Rate(w,w+l):"—"},{"at",Data.Now},{"season",q.V("seasonId")??raw.V("seasonId")},{"decay_days",q.Obj("warnings").V("daysUntilDecay")}};
 }
 internal static void Record(D a,string key,D q){
 if(q==null)return;
 var hist=a.A(key+"History").ToList();var prev=hist.LastOrDefault();
 if(prev!=null&&((prev.S("season")!=""&&q.S("season")!=""&&prev.S("season")!=q.S("season"))||(q.N("wins")>=0&&q.N("losses")>=0&&q.N("wins")+q.N("losses")<prev.N("wins")+prev.N("losses")))){
 a[key+"Previous"]=new D{{"hist",hist.ToArray()},{"goal",a.V(key+"Goal")}};hist.Clear();prev=null;a.Remove(key+"Goal");
 }
 if(prev==null||new[]{"rank_tier","rank_div","wins","losses","lp"}.Any(k=>prev.S(k)!=q.S(k)))hist.Add(q);
 a[key]=q;a[key+"History"]=hist;
 }
 internal static string Delta(D a,string key){
 var h=a.A(key+"History");var today=new DateTimeOffset(DateTime.Today).ToUnixTimeMilliseconds();
 var start=h.LastOrDefault(x=>x.N("at")<today)??h.FirstOrDefault();
 var q=a.Obj(key);
 return start.Score()<0||q.Score()<0||q.N("at")<today?"—":(q.Score()-start.Score()).ToString("+0;-0;0")+" LP";
 }
 internal static int Days(D q,long now){
 if(q.Tier()<7||q.N("decay_days",-1)<0||q.N("at")<=0)return -1;
 return (int)Math.Max(0,q.N("decay_days")-Math.Max(0,now-q.N("at"))/86400000);
 }
 internal static string Alerts(IEnumerable<D> list,long now){
 var notes=new List<string>();
 foreach(var a in list)foreach(string k in new[]{"solo","flex"}){
 int d=Days(a.Obj(k),now);if(d<0)continue;
 long last=a.N(k+"Warn",99);int threshold=d<=1?1:d<=2?2:d<=3?3:d<=7?7:99;
 if(threshold<last)notes.Add(a.Title()+" "+k+" · "+(d==0?"check now":"~"+d+"d"));
 a[k+"Warn"]=threshold;
 }return String.Join("\n",notes);
 }
 internal static List<D> Games(D result,D who){
 var records=new List<D>();
 foreach(var g in Data.Rows(result.Obj("games").V("games")??result.V("games"))){
 var ps=g.A("participants").ToList();
 var me=g.A("participantIdentities").FirstOrDefault(x=>who.S("puuid")!=""&&x.Obj("player").S("puuid")==who.S("puuid")||who.N("summonerId")>0&&x.Obj("player").N("summonerId")==who.N("summonerId"));
 var p=ps.Count==1?ps[0]:ps.FirstOrDefault(x=>me!=null&&x.N("participantId")==me.N("participantId")||who.S("puuid")!=""&&x.S("puuid")==who.S("puuid"));
 var v=p.Obj("stats")??p;
 if(p==null||v.V("win")==null||g.N("gameCreation")==0)continue;
 records.Add(new D{{"id",g.V("gameId")??g.V("gameCreation")},{"time",g.N("gameCreation")},{"champ",p.N("championId")},{"queue",g.N("queueId")},{"win",v.B("win")},{"k",v.N("kills")},{"d",v.N("deaths")},{"a",v.N("assists")},{"remake",v.B("gameEndedInEarlySurrender")}});
 }
 return records.OrderByDescending(x=>x.N("time")).ToList();
 }
 internal static D Penalty(string text){
 var t=Regex.Replace(text.ToLowerInvariant(),@"\s+"," ");
 if(Regex.IsMatch(t,"chat|queue|ranked restriction|may be|not banned|will be|could be|champion ban|if your"))return null;
 if(!Regex.IsMatch(t,@"account (?:has been |is |was |is currently )?(?:(?:permanently|temporarily) )?(banned|ban\b|suspended|suspension)|permanently (banned|suspended)|λογαριασμ.{0,65}(αποκλει|αναστολ)|μόνιμος αποκλεισμός"))return null;
 var res=new D{{"at",Data.Now},{"type","unknown"}};
 if(Regex.IsMatch(t,@"permanently (banned|suspended)|permanent (account )?(ban|suspension)|μόνιμος αποκλεισμός|αποκλειστεί μόνιμα")){res["type"]="perma";return res;}
 var match=Regex.Match(t,@"(?:until|expires(?: on)?|ends(?: on)?|έως|μέχρι|λήγει)\s*:?\s*(\d{4}-\d\d?-\d\d?|\d\d?/\d\d?/\d{4}|[a-z]+ \d\d?,? \d{4})(?:[t ](\d\d?:\d\d)(?:\:\d\d)?\s*(utc|z|am|pm)?)?");
 DateTimeOffset dt;
 if(match.Success){
 string date=match.Groups[1].Value;
 if(date.Contains("/")&&!Regex.IsMatch(t,"[α-ω]")&&Int32.Parse(date.Split('/')[0])<=12&&Int32.Parse(date.Split('/')[1])<=12)return res;
 bool shortDate=!match.Groups[2].Success;
 var culture=Regex.IsMatch(t,"[α-ω]")?new CultureInfo("el-GR"):CultureInfo.InvariantCulture;
 if(DateTimeOffset.TryParse(date+" "+(shortDate?"23:59":match.Groups[2].Value+" "+match.Groups[3].Value.Replace("utc","GMT")),culture,DateTimeStyles.AllowWhiteSpaces,out dt)){
 res["until"]=dt.ToUnixTimeMilliseconds();res["type"]="temporary";res["dateOnly"]=shortDate;}
 }else{
 var span=Regex.Match(t,@"(?:for|remaining:|για)\s+(\d{1,3})\s*(days?|hours?|ημέρες|ώρες)");
 if(span.Success){res["type"]="temporary";res["estimated"]=true;res["until"]=Data.Now+Int64.Parse(span.Groups[1].Value)*(Regex.IsMatch(span.Groups[2].Value,"hour|ώρ")?3600000L:86400000L);}
 }
 return res;
 }
 internal static string Badge(D p){
 if(p==null)return "";
 if(p.S("type")=="perma")return "BAN  ·  PERMA";
 if(p.N("until")==0)return "BAN  ·  duration unknown";
 if(p.N("until")<=Data.Now)return "Ban date passed · verify login";
 return "BAN  ·  "+(p.B("estimated")?"~":"")+Data.When(p.N("until"))+" · "+Math.Ceiling((p.N("until")-Data.Now)/86400000.0)+"d";
 }
}
}
