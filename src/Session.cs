using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 internal static string ClientStatus(bool riot,string account,string phase){
 string state;
 switch(phase){
 case "None":state="Idle";break;
 case "ChampSelect":state="Draft";break;
 case "InProgress":state="In game";break;
 case "Matchmaking":state="In queue";break;
 case "ReadyCheck":state="Ready check";break;
 case "EndOfGame":case "PreEndOfGame":case "WaitingForStats":state="Post-game";break;
 case "GameStart":state="Starting";break;
 case "Lobby":state="Lobby";break;
 case "Reconnect":state="Reconnect";break;
 default:state=String.IsNullOrEmpty(phase)?"Connected":"Active";break;
 }
 return "Riot       "+(riot?"Online":"Offline")+"\nLeague   "+(String.IsNullOrEmpty(account)?"Offline":state);
 }
 internal static bool CanSwitch(string flow){return flow=="None"||flow=="Lobby";}
 string welcomeSync="";
 internal static bool VerifiedLogin(string id,string expected){return !String.IsNullOrEmpty(id)&&League.Same(id,expected);}
 void Announce(string message){
 Say(message);
 if((!Visible||WindowState==FormWindowState.Minimized||pages.Count>0)&&tray!=null)tray.ShowBalloonTip(3500,"HexVault",message,ToolTipIcon.Info);
 }
 D waitingForLogout;
 internal static bool ReadyAfterLogout(bool windowOpen,bool clientOpen,bool cancelled){return !windowOpen&&!clientOpen&&!cancelled;}
 bool logging;int launchStep,playTries;long nextPlay;
 internal static bool PlayDue(int count,long now,long next){return count<3&&now>=next;}
 async void TryPlay(){
 if(logging||checking||pending!=null||League.Running("LeagueClientUx")){Say("Waiting for Riot · try again shortly.");return;}
 logging=true;
 try{
 bool sent=await Task.Run(()=>{bool ok;Riot.Watch(true,out ok);return ok;});
 if(!sent){Say("Open League of Legends in Riot Client and retry.");return;}
 for(int i=0;i<30&&!League.Running("LeagueClientUx");i++)await Task.Delay(500);
 Say(League.Running("LeagueClientUx")?"League started":"League launch not confirmed · check Riot Client.");
 }finally{logging=false;}
 }
 async void Login(D a){
 if(waitingForLogout==a){attempt++;waitingForLogout=null;DrawCards();Say("Account switch cancelled.");return;}
 if(logging||syncing){Say("Wait for the current operation to finish.");return;}
 welcomeSync="";logging=true;int ticket=++attempt;pending=null;
 try{
 var current=League.Connect();bool switching=current!=null;
 if(current!=null){
 var profile=await Task.Run(()=>current.Read(League.Who));
 string oldId=League.Identity(profile);
 if(oldId==""||League.Same(oldId,a.S("riot_id"))){Say("Wait for League to finish loading or sync the active profile.");return;}
 var flow=await Task.Run(()=>Convert.ToString(current.Get("/lol-gameflow/v1/gameflow-phase")));
 if(!CanSwitch(flow)){Say("Switch accounts after leaving queue or finishing your game.");return;}
 League.Locate();
 if(!File.Exists(League.Riot)){Say("Check the Riot path in Settings.");return;}
 waitingForLogout=a;DrawCards();
 Say("Choose Sign Out in League · waiting for you");
 bool shown=await Task.Run(()=>Riot.ShowSignOut());
 if(ticket!=attempt||IsDisposed)return;
 if(!shown)Say("In League, click × then Sign Out. Login will resume automatically.");
 var deadline=DateTime.UtcNow.AddMinutes(3);
 while(true){
 if(ticket!=attempt||IsDisposed||!Data.Accounts.Contains(a))return;
 if(DateTime.UtcNow>=deadline){Say("Switch timed out · click Login to retry.");return;}
 if(ReadyAfterLogout(League.Running("LeagueClientUx"),League.Running("LeagueClient"),ticket!=attempt))break;
 await Task.Delay(500);
 }
 waitingForLogout=null;
 active="";lastIdentity="";DrawCards();
 }else if(League.Running("LeagueClientUx")){Say("Waiting for League · try again when connected.");return;}
 League.Locate();Riot.Launch();
 Say("Opening Riot · waiting for the login form");
 bool entered=await Task.Run(()=>Riot.Fill(a,()=>attempt==ticket));
 if(ticket!=attempt||!Data.Accounts.Contains(a))return;
 if(switching&&!entered&&a.S("protected")!=""){Say("Riot login form unavailable · check the client and retry.");return;}
 pending=a;lastLogin=Data.Now;playTries=0;nextPlay=0;launchStep=0;nextSync=0;
 timer.Interval=550;
 Say(entered?"Waiting for League · complete any Riot verification":"Sign in manually to "+a.Title()+" in the Riot Client.");
 }catch(Exception e){Say("Login unavailable · check the Riot path in Settings. "+e.GetType().Name);}
 finally{logging=false;if(waitingForLogout!=null){waitingForLogout=null;if(!IsDisposed)DrawCards();}}
 }
 async void Poll(){
 if(checking||logging||IsDisposed)return;checking=true;
 int tick=pending!=null&&Data.Now-lastLogin<12000?550:2300;
 if(timer.Interval!=tick)timer.Interval=tick;
 try{
 if(Data.Now>=nextAlert){nextAlert=Data.Now+60000;CheckDays();DrawCards();}
 var cfg=new D(Data.Pref);
 var api=await Task.Run(()=>League.Connect());
 var who=api==null?null:await Task.Run(()=>api.Read(League.Who));
 active=League.Identity(who);
 bool riot=League.Running("RiotClientServices")||League.Running("Riot Client");
 var previous=phase;
 phase=api==null?"":Convert.ToString(await Task.Run(()=>api.Get("/lol-gameflow/v1/gameflow-phase")));
 if(playNow!=null)playNow.Visible=riot&&active==""&&pending==null&&!League.Running("LeagueClientUx")&&!League.Running("LeagueClient");
 connection.Text=ClientStatus(riot,active,phase);
 if(api!=null&&phase!="")await Task.Run(()=>api.Tools(phase,cfg));
 if(active!=lastIdentity){welcomeSync="";lastIdentity=active;SyncFeedback("Sync Data",Color.Empty);nextSync=Data.Now+9500;cachedID="";DrawCards();}
 if(pending!=null&&!logging){
 var a=pending;int ticket=attempt;
 if(!Data.Accounts.Contains(a)||Data.Now-lastLogin>150000){pending=null;Say("Login not confirmed. Check Riot and retry.");}
 else if(active!=""){
 pending=null;
 if(a.S("riot_id")==""){
 if(Data.Accounts.Any(x=>League.Same(x.S("riot_id"),active)))Say("This Riot ID already has a card.");
 else if(Confirm("Link "+active+" to "+a.Title()+"?")){a["riot_id"]=active;Data.Save();DrawCards();}
 }else if(!League.Same(active,a.S("riot_id")))Say("Account mismatch. No link changed.");
 if(VerifiedLogin(active,a.S("riot_id"))){welcomeSync=active;nextSync=Data.Now+2000;Announce("Login successful · "+active);}
 }
 else{
 bool allow=PlayDue(playTries,Data.Now,nextPlay)&&phase=="";
 if(allow&&api==null&&launchStep==0&&Data.Now-lastLogin>=1200&&!League.Running("LeagueClient")&&!League.Running("LeagueClientUx")){
 launchStep=1;Riot.Launch();
 }
 var result=await Task.Run(()=>{bool ok;var penalty=Riot.Watch(allow,out ok);if(api!=null&&penalty==null)penalty=Stats.Penalty(api.Read("/lol-login/v1/session").Obj("error").S("message"));return Tuple.Create(ok,penalty);});
 if(ticket!=attempt||pending!=a)return;
 if(result.Item2!=null){
 var pen=result.Item2;if(pen.B("estimated")&&a.Obj("penalty").N("until")>Data.Now)pen["until"]=Math.Min(pen.N("until"),a.Obj("penalty").N("until"));
 a["penalty"]=pen;pending=null;Data.Save();Say(Stats.Badge(pen));DrawCards();
 }else if(result.Item1){playTries++;nextPlay=Data.Now+8000;Say("Starting League · waiting for client");}
 else if(allow&&api==null&&!League.Running("LeagueClient")&&launchStep<3&&Data.Now-lastLogin>new[]{1200,12000,32000}[launchStep]){launchStep++;Riot.Launch();}
 }}
 if(!namesBusy&&League.Names.Count==0&&Data.Now>=nextNames)LoadNames(api);
 if(previous=="InProgress"&&phase!="InProgress"||phase=="EndOfGame"&&previous!=phase)nextSync=Data.Now+3500;
 if(active!=""&&phase!="InProgress"&&Data.Now>=nextSync&&!syncing&&!logging)Sync(null,welcomeSync==active);
 }catch(Exception e){Say("Client check failed · "+e.GetType().Name);}
 finally{checking=false;}
 }
 async void LoadNames(League api){
 namesBusy=true;nextNames=Data.Now+60000;
 try{var names=await Task.Run(()=>League.Champions(api));if(names.Count>0)League.Names=names;}finally{namesBusy=false;}
 }
 async void Sync(D requested,bool full){
 if(logging||syncing){Say("A sync is already running.");return;}
 bool welcome=full&&welcomeSync!=""&&welcomeSync==active;
 string expected=welcomeSync;
 welcomeSync="";
 syncing=true;manual=full;
 if(full)SyncFeedback("Syncing…",C("4942BC"));nextSync=Data.Now+20000;
 try{
 var api=League.Connect();
 var who=api==null?null:await Task.Run(()=>api.Read(League.Who));
 string id=League.Identity(who);
 if(welcome&&!VerifiedLogin(id,expected)){Say("Retry · signed-in account changed.");return;}
 if(id==""){Say("Retry · open League and sign in.");return;}
 var matching=Data.Accounts.Where(a=>League.Same(id,a.S("riot_id"))).ToArray();
 if(matching.Length!=1||requested!=null&&requested!=matching[0]){Say("Retry · check the card for "+id+" and remove duplicate IDs.");return;}
 D target=matching[0];bool inventory=full||cachedID!=id;
 if(full)Announce("Syncing data · "+id+"…");var old=target.Obj("profileArt");
 var snapshot=Task.Run(()=>api.Snapshot(who,old,inventory));
 if(welcome)await Task.WhenAll(snapshot,Task.Delay(1400));
 D diff=await snapshot;
 if(diff==null||!Data.Accounts.Contains(target)||!League.Same(target.S("riot_id"),id)){Say("Retry · profile changed during sync.");return;}
 D fallback=null;
 if((full||cachedID!=id&&target.N("dpmAttempt")+900000<Data.Now)&&Dpm.Keys.Any(k=>diff.Obj(k)==null&&Dpm.Need(target,k))){
 target["dpmAttempt"]=Data.Now;
 fallback=await Task.Run(()=>Dpm.Fetch(id));
 if(!Data.Accounts.Contains(target)||!League.Same(target.S("riot_id"),id))return;
 }
 League.Apply(target,diff);
 if(fallback!=null)Dpm.Merge(target,fallback);
 Data.Save();
 string missing=diff.S("missing");bool ok=missing=="";
 if(inventory)cachedID=ok?id:"";
 nextSync=Data.Now+(ok?90000:35000);
 if(full||!ok||inventory)Announce((ok?"Synced":missing=="flex"?"Client missing Flex":missing=="wallet"?"Partial sync · balance unavailable":"Partial sync · missing "+missing)+Dpm.Note(target)+"  ·  "+id);
 SyncFeedback(ok?"Synced":"Partial",ok?C("0F7965"):C("995C18"));
 status.ForeColor=ok?mint:gold;CheckDays();DrawCards();
 }catch(Exception e){Say("Retry · sync failed ("+e.GetType().Name+")");}
 finally{if(syncCaption=="Syncing…")SyncFeedback("Retry",C("A23B55"));syncing=false;manual=false;}
 }
}
}

