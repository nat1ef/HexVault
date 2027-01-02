using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
static class Tests{
 static List<string> log=new List<string>();
 static void Test(bool ok,string name){if(!ok)throw new Exception(name);log.Add("PASS "+name);}
 internal static int Run(){
 string root=Path.Combine(Path.GetTempPath(),"RiftShelfQA-"+Guid.NewGuid().ToString("N"));
 string report=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"tests.txt");
 try{
 Data.Home=root;Data.Dir=Path.Combine(root,"Desktop");Data.Load();
 Test(Dpm.Url("A B#EUW")=="https://dpm.lol/A%20B-EUW","DPM profile URL");
 Test(Dpm.Url("private-login")==""&&Dpm.Url("a#b#c")=="","DPM requires public ID");
 var html="<title>A B#EUW - Summoner stats</title><b>Ranked Solo/Duo</b>Diamond 2 75 LP 423W 432L Win rate 49% Master 16 LP <div>Ranked Flex</div> Diamond 4 3 LP 51W 46L Win rate 53%";
 var ext=PublicRanks.Parse(html,"A B#EUW");
 Test(ext.Obj("solo").N("lp")==75&&ext.Obj("solo").N("wins")==423&&ext.Obj("flex").N("lp")==3&&ext.Obj("flex").S("winrate")=="53%","OP.GG split queues");
 Test(PublicRanks.Parse(html,"Other#EUW").Count==0&&PublicRanks.Url("username","EUW1")==""&&PublicRanks.Url("A B#EUW","EUW1")=="https://op.gg/lol/summoners/euw/A%20B-EUW","OP.GG identity");
 Test(PublicRanks.Parse(html.Replace("49%","90%").Replace("Ranked Flex","Peak"),"A B#EUW").Count==0,"OP.GG ignore peak and invalid record");
 var saved=new D{{"solo",new D{{"rank_tier","UNRANKED"}}}};
 bool merged=PublicRanks.Merge(saved,ext)&&saved.Obj("solo").Tier()==0&&saved.Obj("flex").S("source")=="OP.GG"&&!saved.ContainsKey("flexHistory");
 League.Apply(saved,new D{{"flex",new D{{"rank_tier","GOLD"}}}});
 Test(merged&&!PublicRanks.Merge(saved,ext)&&saved.Obj("flex").S("rank_tier")=="GOLD","OP.GG preserve client and history"); var many=Enumerable.Range(1,6).Select(i=>new D{{"server","EUW1"},{"riot_id","Player "+i+"#EUW"},{"login_id","private"}}).ToList();
 many.Add(many[0]);many.Add(new D{{"server","EUN1"},{"riot_id","Αθήνα#GR1"}});many.Add(new D{{"login_id","private"}});
 var links=PublicRanks.Multi(many.ToArray());
 Test(links.Length==3&&links[0].Contains("Player%201%23EUW%2C%20Player%202")&&links[1].EndsWith("Player%206%23EUW"),"Multi grouping by five and deduplication");
 Test(links[2]=="https://op.gg/lol/multisearch/eune?summoners="+Uri.EscapeDataString("Αθήνα#GR1")&&links.All(x=>!x.Contains("private")),"Multi region and public IDs only");
 var tier86=new D{{"id",103086},{"name","Immortalized Legend Ahri"}};
 var base85=new D{{"id",103085},{"questSkinInfo",new D{{"tiers",new[]{new D{{"id",103085}},tier86}}}}};
 var ahri=new D{{"skins",new[]{base85}}};
 Test(Splash.Find(ahri,103086)==tier86&&Splash.Find(ahri,103085)==base85&&Splash.Skins(ahri).Count()==2,"Ahri nested quest tier and deduplication");
 Test(Splash.Find(ahri,103999)==null&&!Splash.Valid("/lol-game-data/assets/../x")&&!Splash.Valid("https://example.com/"),"Unknown skin and invalid asset paths");
 Test(Splash.Minimize,"Minimize to tray by default");
 Data.Pref["minimizeTray"]=false;Test(!Splash.Minimize,"Tray opt out");Data.Pref.Remove("minimizeTray");
 Test(League.Balance(0,"RP")==0,"zero wallet");
 Test(League.Balance(new D{{"lol_blue_essence",540}},"LOL_BLUE_ESSENCE")==540,"BE currency key");
 Test(League.Balance(new D{{"balance",111}},"RP")==111,"single currency balance");
 Test(League.Balance(new D{{"errorCode","NOT_FOUND"}},"RP")==-1,"unavailable wallet");
 var a=new D{{"id","testid"},{"riot_id","Example#ABC"}};
 var q=new D{{"queueType","RANKED_SOLO_5x5"},{"tier","MASTER"},{"wins",60},{"losses",40},{"leaguePoints",171},{"warnings",new D{{"daysUntilDecay",8}}}};
 var raw=new D{{"queues",new[]{q}}};var solo=Stats.Read(raw,"RANKED_SOLO_5x5");
 Test(solo.N("lp")==171&&solo.S("winrate")=="60%","rank and win rate");
 Test(Stats.Read(raw,"RANKED_FLEX_SR")==null,"missing queue");
 var blank=new D{{"tier",""},{"queueType","RANKED_FLEX_SR"},{"leaguePoints",0}};
 var placements=new D{{"queues",new[]{blank}}};
 Test(Stats.Read(placements,"RANKED_FLEX_SR").S("rank_tier")=="UNRANKED","flex before placements");
 blank["division"]="NA";blank["provisionalGamesRemaining"]=5;blank["leaguePoints"]=0;
 Test(Stats.Read(placements,"RANKED_FLEX_SR").S("rank_tier")=="UNRANKED","Flex NA and 5 placements");
 League.Names[60266]="Aatrox";League.Names[266]="Aatrox";
 Test(League.ChoiceNames().Count(x=>x=="Aatrox")==1&&League.Resolve("Aatrox")==266,"duplicate champion IDs");
 League.Names.Clear();
 blank["tier"]="UNKNOWN";Test(Stats.Read(placements,"RANKED_FLEX_SR")==null,"unknown tier stays missing");
 Test(League.Platform("EUW")=="EUW1"&&League.Platform("EUNE")=="EUN1"&&League.Platform("NA1")=="NA1"&&League.Platform("?")=="","automatic server");
 Test(!Shelf.ReadyAfterLogout(true,true,false)&&!Shelf.ReadyAfterLogout(false,true,false)&&!Shelf.ReadyAfterLogout(true,false,false)&&!Shelf.ReadyAfterLogout(false,false,true)&&Shelf.ReadyAfterLogout(false,false,false),"manual sign-out gate");
 Test(Riot.LeaguePage(new[]{"Play","leagueoflegends.com","Play"}),"League product with two Play controls");
 Test(!Riot.LeaguePage(new[]{"VALORANT","leagueoflegends.com"})&&!Riot.LeaguePage(new[]{"Play"}),"other or unknown product");
 Test(Shelf.PlayDue(1,8000,8000)&&!Shelf.PlayDue(1,7999,8000)&&!Shelf.PlayDue(3,12000,8000),"bounded Play retry");
 Test(Shelf.VerifiedLogin("Player#EU","Player#EU")&&!Shelf.VerifiedLogin("Player#EU","Other#EU")&&!Shelf.VerifiedLogin("",""),"login notification identity");
 Test(Shelf.Newer("v1.0.17","1.0.9")&&!Shelf.Newer("v1.0.17","1.0.17")&&!Shelf.Newer("v1.0.16","1.0.17"),"upgrade only");
 Test(!Shelf.Newer("v2.0.0-beta","1.0.17")&&!Shelf.Newer("v2.0.0/../","1.0.17"),"reject unexpected tags");
 var manifest="ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad  setup.exe";
 Test(Shelf.MatchesSetup(new MemoryStream(Encoding.ASCII.GetBytes("abc")),manifest,"setup.exe"),"matching release checksum");
 Test(!Shelf.MatchesSetup(new MemoryStream(Encoding.ASCII.GetBytes("bad")),manifest,"setup.exe")&&!Shelf.MatchesSetup(new MemoryStream(Encoding.ASCII.GetBytes("abc")),manifest,"other.exe"),"reject wrong file or checksum");
 Test(Shelf.CanSwitch("None")&&!Shelf.CanSwitch("InProgress")&&!Shelf.CanSwitch("Matchmaking")&&!Shelf.CanSwitch("ChampSelect")&&!Shelf.CanSwitch(""),"account switch guard");
 Test(Shelf.ClientStatus(true,"Riot#EU","None").EndsWith("Idle"),"idle label");
 var flex=new D(q){{"division","I"}};flex["tier"]="DIAMOND";flex["leaguePoints"]=99;
 Test(Stats.Read(new D{{"queueMap",new D{{"RANKED_FLEX_SR",flex}}}},"RANKED_FLEX_SR").Score()==2799,"division boundary");
 Stats.Record(a,"solo",solo);Stats.Record(a,"solo",solo);Test(a.A("soloHistory").Count()==1,"history deduplication");
 var plus=new D(solo);plus["lp"]=187;Stats.Record(a,"solo",plus);
 Test(Stats.Delta(a,"solo")=="+16 LP","daily LP");
 foreach(int i in new[]{1,5,6,7}){
 long at=solo.N("at")+i*86400000L;
 Test(Stats.Alerts(new[]{a},at)!=""&&Stats.Alerts(new[]{a},at)=="","decay threshold "+(8-i));}
 Test(Stats.Penalty("Your account is permanently banned").S("type")=="perma","permanent");
 Test(Stats.Penalty("Your account has been suspended until 2027-09-30").N("until")>0,"temporary");
 Test(Stats.Penalty("Queue ban")==null&&Stats.Penalty("Your account is suspended").S("type")=="unknown","no inferred permanent ban");
 var game=new D{{"gameId",12},{"gameCreation",1000},{"queueId",420},{"participants",new[]{new D{{"championId",22},{"stats",new D{{"win",true},{"kills",7}}}}}}};
 var match=Stats.Games(new D{{"games",new D{{"games",new[]{game}}}}},new D());
 Test(match.Count==1&&match[0].N("k")==7,"match history");
 League.Apply(a,new D{{"recent",match}});League.Apply(a,new D{{"recent",match}});Test(a.A("recent").Count()==1,"match deduplication");
 League.Names[1]="One";League.Names[2]="Two";
 var me=new D{{"cellId",0}};var other=new D{{"cellId",1}};
 var session=new D{{"myTeam",new[]{me,other}},{"localPlayerCellId",0}};
 var act=new D{{"actorCellId",0},{"isInProgress",true},{"type","ban"}};
 var tools=new D{{"autoBan",true},{"banChamp","One"},{"roleBans",new D()}};
 foreach(string role in Stats.Roles){
 me["assignedPosition"]=role;tools.Obj("roleBans")[role]="Two";Test(League.Choice(session,tools,act)==2,role+" ban");}
 other["championPickIntent"]=2;Test(League.Choice(session,tools,act)==0,"teammate hover");
 tools.Obj("roleBans")["utility"]="__off__";other.Remove("championPickIntent");Test(League.Choice(session,tools,act)==0,"role off");
 act["type"]="pick";tools["autoPick"]=true;tools["pickChamp"]="One";tools["pickChamp2"]="Two";other["championId"]=1;Test(League.Choice(session,tools,act)==2,"backup pick");
 act["completed"]=true;Test(League.Choice(session,tools,act)==0,"ignore completed");
 Test(!League.Same("Example#ABC","Example#AB"),"strict match");
 using(var aes=Aes.Create()){
 var buf=Encoding.UTF8.GetBytes("test only");
 using(var enc=aes.CreateEncryptor())a["login_pw"]=BitConverter.ToString(aes.IV).Replace("-","")+":"+BitConverter.ToString(enc.TransformFinalBlock(buf,0,buf.Length)).Replace("-","");
 File.WriteAllBytes(Path.Combine(root,"secret.key"),aes.Key);}
 File.WriteAllText(Path.Combine(root,"accounts.json"),Data.Dump(new[]{a}));Data.Migrate(root);Data.Load();
 Test(Data.Accounts.Count==1&&Data.Open(Data.Accounts[0].S("protected"))=="test only"&&!File.ReadAllText(Data.FileName).Contains("login_pw"),"legacy profile and Windows protection");
 var file=Path.Combine(root,"saved.rift");Data.Transfer(file,true,"backup test only");
 Data.Accounts.Clear();Data.Transfer(file,false,"backup test only");Test(Data.Accounts.Count==1,"backup round trip");
 Data.Transfer(file,false,"backup test only");Test(Data.Accounts.Count==1,"duplicate import");
 bool bad=false;try{Data.Transfer(file,false,"wrong password");}catch(InvalidDataException){bad=true;}Test(bad,"wrong password rejected");
 Data.Accounts.Add(new D{{"id","fixture-manual"},{"login_id","fixture-manual"}});
 Data.Transfer(file,true,"backup test only");Data.Accounts.Clear();Data.Transfer(file,false,"backup test only");
 Test(!Data.Accounts.Single(x=>x.S("id")=="fixture-manual").ContainsKey("protected"),"manual login stays manual after backup");
 Test(Data.Open(Data.Accounts.First().S("protected"))=="test only"&&!File.ReadAllText(Data.FileName).Contains("test only"),"password restored with DPAPI");
 var inv=new D{{"champions",new[]{new D{{"id",103}},new D{{"id",60103}},new D{{"id",103}}}},{"skins",new[]{new D{{"id",103000}},new D{{"id",103001}},new D{{"id",60103301}}}}};
 Test(Shelf.Owned(inv,false).Length==1,"unique League champions");
 Test(Shelf.Owned(inv,true).Length==1,"only non-base League skins");
 if(Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ranks")))Test(Enumerable.Range(1,10).All(i=>Shelf.Badge(i)!=null),"all ten League rank emblems");
 File.WriteAllLines(report,log);return 0;
 }catch(Exception e){log.Add("FAIL "+e.GetType().Name+" "+e.Message);File.WriteAllLines(report,log);return 1;}
 finally{if(Directory.Exists(root)&&Path.GetDirectoryName(root)==Path.GetTempPath().TrimEnd('\\')&&Path.GetFileName(root).StartsWith("RiftShelfQA-"))try{Directory.Delete(root,true);}catch{}}
 }
}
}
