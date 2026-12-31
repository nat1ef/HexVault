using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 bool logging,played;int launchStep;
 async void Login(D a){
 if(logging||syncing){Say("Wait for the current operation to finish.");return;}
 logging=true;int ticket=++attempt;pending=null;
 try{
 var profile=await Task.Run(()=>{var c=League.Connect();return c==null?null:c.Read(League.Who);});
 if(League.Identity(profile)!=""){Say("Sign out of the active League account before switching.");return;}
 League.Locate();Riot.Launch();
 Say("Opening Riot · waiting for the login form");
 bool entered=await Task.Run(()=>Riot.Fill(a,()=>attempt==ticket));
 if(ticket!=attempt||!Data.Accounts.Contains(a))return;
 pending=a;lastLogin=Data.Now;played=false;launchStep=0;nextSync=0;
 Say(entered?"Waiting for League · complete any Riot verification":"Sign in manually to "+a.Title()+" in the Riot Client.");
 }catch(Exception e){Say("Login unavailable · check the Riot path in Settings. "+e.GetType().Name);}
 finally{logging=false;}
 }
 async void Poll(){
 if(checking||IsDisposed)return;checking=true;
 try{
 if(Data.Now>=nextAlert){nextAlert=Data.Now+60000;CheckDays();DrawCards();}
 var cfg=new D(Data.Pref);
 var api=await Task.Run(()=>League.Connect());
 var who=api==null?null:await Task.Run(()=>api.Read(League.Who));
 active=League.Identity(who);
 bool riot=League.Running("RiotClientServices")||League.Running("Riot Client");
 var previous=phase;
 phase=api==null?"":Convert.ToString(await Task.Run(()=>api.Get("/lol-gameflow/v1/gameflow-phase")));
 connection.Text="Riot  "+(riot?"●":"○")+"      League  "+(active==""?"○":active+"   ·   "+phase);
 if(api!=null&&phase!="")await Task.Run(()=>api.Tools(phase,cfg));
 if(active!=lastIdentity){lastIdentity=active;nextSync=Data.Now+5000;cachedID="";DrawCards();}
 if(pending!=null&&!logging){
 var a=pending;int ticket=attempt;
 if(!Data.Accounts.Contains(a)||Data.Now-lastLogin>150000){pending=null;Say("Login not confirmed. Check Riot and retry.");}
 else if(active!=""){
 pending=null;
 if(a.S("riot_id")==""){
 if(Data.Accounts.Any(x=>League.Same(x.S("riot_id"),active)))Say("This Riot ID already has a card.");
 else if(Confirm("Link "+active+" to "+a.Title()+"?")){a["riot_id"]=active;Data.Save();DrawCards();}
 }else if(!League.Same(active,a.S("riot_id")))Say("Account mismatch. No link changed.");
 }
 else{
 bool allow=!played&&phase=="";
 var result=await Task.Run(()=>{bool ok;var penalty=Riot.Watch(allow,out ok);if(api!=null&&penalty==null)penalty=Stats.Penalty(api.Read("/lol-login/v1/session").Obj("error").S("message"));return Tuple.Create(ok,penalty);});
 if(ticket!=attempt||pending!=a)return;
 if(result.Item2!=null){
 var pen=result.Item2;if(pen.B("estimated")&&a.Obj("penalty").N("until")>Data.Now)pen["until"]=Math.Min(pen.N("until"),a.Obj("penalty").N("until"));
 a["penalty"]=pen;pending=null;Data.Save();Say(Stats.Badge(pen));DrawCards();
 }else if(result.Item1){played=true;Say("Play pressed · waiting for League");}
 else if(!played&&api==null&&!League.Running("LeagueClient")&&launchStep<3&&Data.Now-lastLogin>new[]{14000,36000,70000}[launchStep]){launchStep++;Riot.Launch();}
 }}
 if(!namesBusy&&League.Names.Count==0&&Data.Now>=nextNames)LoadNames(api);
 if(previous=="InProgress"&&phase!="InProgress"||phase=="EndOfGame"&&previous!=phase)nextSync=Data.Now+3500;
 if(active!=""&&phase!="InProgress"&&Data.Now>=nextSync&&!syncing&&!logging)Sync(null,false);
 }catch(Exception e){Say("Client check failed · "+e.GetType().Name);}
 finally{checking=false;}
 }
 async void LoadNames(League api){
 namesBusy=true;nextNames=Data.Now+60000;
 try{var names=await Task.Run(()=>League.Champions(api));if(names.Count>0)League.Names=names;}finally{namesBusy=false;}
 }
 async void Sync(D requested,bool full){
 if(syncing){Say("A sync is already running.");return;}
 syncing=true;manual=full;nextSync=Data.Now+20000;
 try{
 var api=League.Connect();
 var who=api==null?null:await Task.Run(()=>api.Read(League.Who));
 string id=League.Identity(who);
 if(id==""){Say("Retry · open League and sign in.");return;}
 var matching=Data.Accounts.Where(a=>League.Same(id,a.S("riot_id"))).ToArray();
 if(matching.Length!=1||requested!=null&&requested!=matching[0]){Say("Retry · check the card for "+id+" and remove duplicate IDs.");return;}
 D target=matching[0];bool inventory=full||cachedID!=id;
 Say("Syncing "+id+"…");var old=target.Obj("profileArt");
 D diff=await Task.Run(()=>api.Snapshot(who,old,inventory));
 if(diff==null||!Data.Accounts.Contains(target)||!League.Same(target.S("riot_id"),id)){Say("Retry · profile changed during sync.");return;}
 League.Apply(target,diff);Data.Save();
 string missing=diff.S("missing");bool ok=missing=="";
 if(inventory&&ok)cachedID=id;
 nextSync=Data.Now+(ok?90000:35000);
 Say((ok?"Synced":missing=="wallet"?"Partial sync · balance unavailable":"Partial sync · missing "+missing)+"    /    "+id+"    /    "+DateTime.Now.ToString("HH:mm"));
 status.ForeColor=ok?mint:gold;CheckDays();DrawCards();
 }catch(Exception e){Say("Retry · sync failed ("+e.GetType().Name+")");}
 finally{syncing=false;manual=false;}
 }
 async void Updates(bool explicitCheck){
 try{
 var tag=await Task.Run(()=>{using(var web=new WebClient()){web.Headers["User-Agent"]="HexVault/1.0";var r=(D)Data.Parse(web.DownloadString("https://api.github.com/repos/nat1ef/RiftShelf/releases/latest"));return r.S("tag_name").TrimStart('v');}});
 if(new System.Version(tag)>new System.Version(Version)){
 if(Confirm("HexVault "+tag+" is available. Open the GitHub release to download it?"))Visit("https://github.com/nat1ef/RiftShelf/releases/latest");
 }else if(explicitCheck)Say("Up to date · "+Version);
 }catch{if(explicitCheck)Say("Update check unavailable · see GitHub Releases.");}
 }
}
}
