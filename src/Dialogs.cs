using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace RiftShelf {
partial class Shelf {
 static TextBox Field(Form f,string title,string val,int y,bool pw=false){
 var input=Box(val,191,y,341,pw);f.Controls.Add(L(title,20,y-2,168,30,muted));f.Controls.Add(input);return input;}
 void Edit(D existing){
 bool fresh=existing==null;
 var a=existing??new D{{"id",Guid.NewGuid().ToString("N")},{"server","EUW1"}};
 using(var d=Dialog(fresh?"New account":"Edit account",560,545)){
 d.Controls.Add(L(fresh?"Add account":"Edit  /  "+a.Title(),20,9,518,43,ink,16,true));
 var user=Field(d,"Riot username",a.S("login_id"),60);
 var pass=Field(d,fresh?"Password (optional)":"Replace password","",102,true);
 var forget=Check("Remove saved password",false,191,136,337);d.Controls.Add(forget);
 var region=Pick(new[]{"EUW1","EUN1","NA1","KR","TR1","BR1","JP1","LA1","LA2","OC1","RU","ME1","SG2","TW2","VN2","OTHER"},a.S("server"),191,173,341,true);
 d.Controls.Add(L("Server",20,170,165,30,muted));d.Controls.Add(region);
 TextBox identity=null;
 if(!fresh)identity=Field(d,"Riot ID",a.S("riot_id"),214);else d.Controls.Add(L("Riot ID is detected after your first League login.",20,209,512,35,mint));
 var groups=Pick(new[]{"Main","Smurf","Practice","Competitive","Other"},a.S("category"),191,253,341,true);d.Controls.Add(groups);d.Controls.Add(L("Group",20,250,165,30,muted));
 var note=Field(d,"Notes",a.S("note"),295);note.Multiline=true;note.Height=56;
 var favoriteChamp=Field(d,"Fallback champion",a.S("champion_name"),366);
 var skin=Field(d,"Fallback skin number",a.N("skin_num").ToString(),405);
 d.Controls.Add(L("Leave password blank for manual sign-in. An existing password stays unless removed.",20,439,510,45,muted,9));
 if(!fresh)d.Controls.Add(B("Delete",20,492,110,()=>{if(Confirm("Remove "+a.Title()+" from this PC?")){if(pending==a){pending=null;attempt++;}Data.Accounts.Remove(a);Data.Save();d.Close();RefreshGroups();}}));
 var save=B("Save account",370,492,160,()=>{},true);d.Controls.Add(save);
 save.Click+=async(o,e)=>{
 string uid=user.Text.Trim(),rid=identity==null?"":identity.Text.Trim();int num;
 if(uid==""||region.Text.Trim()==""||!int.TryParse(skin.Text,out num)||num<0||num>999||rid!=""&&(!rid.Contains("#")||rid.EndsWith("#"))){MessageBox.Show("Check username, region, tag and skin number.");return;}
 if(Data.Accounts.Any(x=>x!=a&&(League.Same(x.S("login_id"),uid)||League.Same(x.S("riot_id"),rid)))){MessageBox.Show("This username or Riot ID already has a card.");return;}
 if(!fresh&&a.S("riot_id")!=""&&!League.Same(rid,a.S("riot_id"))){
 if(!Confirm("Changing the Riot ID clears the previous profile stats on this card. Continue?"))return;
 foreach(var k in new[]{"solo","flex","soloHistory","flexHistory","recent","profileArt","penalty","champions","skins","level","blue_essence","rp","checkedAt"})a.Remove(k);
 }
 string champion=favoriteChamp.Text.Trim();
 if(champion.Length>0&&!System.Text.RegularExpressions.Regex.IsMatch(champion,"^[a-zA-Z0-9]+$")){MessageBox.Show("Use the champion asset name, e.g. Jinx or LeeSin.");return;}
 if(forget.Checked)a.Remove("protected");else if(pass.Text!="")a["protected"]=Data.Seal(pass.Text);
 a["login_id"]=uid;a["riot_id"]=rid;a["server"]=region.Text.Trim().ToUpperInvariant();a["category"]=groups.Text.Trim();a["note"]=note.Text;
 a["champion_name"]=champion;a["skin_num"]=num;
 if(fresh)Data.Accounts.Add(a);
 if(champion=="")a.Remove("fallbackImage");
 Data.Save();d.Close();RefreshGroups();
 if(champion!=""){
 try{var pic=await Task.Run(()=>{using(var wc=new WebClient())return League.ImageData(wc.DownloadData("https://ddragon.leagueoflegends.com/cdn/img/champion/splash/"+champion+"_"+num+".jpg"),840);});
 if(pic!=""&&a.S("champion_name")==champion){a["fallbackImage"]=pic;Data.Save();DrawCards();}}catch{Say("Fallback image unavailable. The account was saved.");}
 }
 };
 d.AcceptButton=save;d.ShowDialog(this);}
 }
 void GameTools(){
 using(var d=Dialog("Game tools",590,610)){
 var p=Data.Pref;
 d.Controls.Add(L("Champion select",22,13,440,40,ink,17,true));
 d.Controls.Add(L("Optional actions run in the League client. Check Riot rules before use.",23,52,548,30,gold,9));
 var accept=Check("Auto accept",p.B("autoAccept"),23,88,170);var pick=Check("Auto pick",p.B("autoPick"),209,88,160);var ban=Check("Auto ban",p.B("autoBan"),396,88,160);
 d.Controls.AddRange(new Control[]{accept,pick,ban});
 string[] fields={"Primary pick","Backup pick","Default ban","Top","Jungle","Mid","Bot / ADC","Support"};
 var boxes=new ComboBox[8];
 for(int i=0;i<8;i++){
 string val=i<3?p.S(new[]{"pickChamp","pickChamp2","banChamp"}[i]):p.Obj("roleBans").S(Stats.Roles[i-3]);
 if(i>=3)val=val=="__off__"?"Off":val==""?"Default":val;
 var options=(i>=3?new[]{"Default","Off"}:new[]{""}).Concat(League.Names.Values.OrderBy(x=>x)).ToArray();
 boxes[i]=Pick(options,val,204,135+i*45,350,true);d.Controls.Add(boxes[i]);d.Controls.Add(L(fields[i],25,132+i*45,165,30,muted));
 }
 d.Controls.Add(L("Default follows the global ban. Off skips the role. Teammate hovers are skipped.",22,495,540,48,muted,9));
 d.Controls.Add(B("Save game tools",383,550,171,()=>{
 var roles=new D();
 for(int i=0;i<8;i++){
 string val=boxes[i].Text.Trim();
 if(val!=""&&val!="Off"&&val!="Default"&&League.Resolve(val)==0){MessageBox.Show("Choose an available champion for "+fields[i]+".");return;}
 if(i>=3)roles[Stats.Roles[i-3]]=val=="Default"?"":val=="Off"?"__off__":val;}
 p["autoAccept"]=accept.Checked;p["autoPick"]=pick.Checked;p["autoBan"]=ban.Checked;p["roleBans"]=roles;
 p["pickChamp"]=boxes[0].Text.Trim();p["pickChamp2"]=boxes[1].Text.Trim();p["banChamp"]=boxes[2].Text.Trim();Data.Save();d.Close();},true));
 d.ShowDialog(this);}
 }
 void Backup(bool export){
 using(var prompt=Dialog(export?"Export":"Import",560,205)){
 var pass=Field(prompt,"Backup password","",32,true);
 prompt.Controls.Add(L(export?"This encrypted file contains your saved logins. Use a unique password of at least ten characters.":"Existing profiles are kept. Duplicate usernames and IDs are skipped.",20,73,513,50,muted));
 prompt.Controls.Add(B("Choose file",369,145,160,()=>{
 using(FileDialog f=export?(FileDialog)new SaveFileDialog():new OpenFileDialog()){
 f.Filter="RiftShelf backup|*.rift";if(f.ShowDialog()!=DialogResult.OK)return;
 try{Data.Transfer(f.FileName,export,pass.Text);Say(export?"Encrypted backup created.":"Backup imported.");RefreshGroups();prompt.Close();}
 catch{MessageBox.Show("Check file permissions, format and password (10+ characters).");}
 }},true));prompt.ShowDialog(this);}
 }
 void GameConfig(bool restore){
 if(League.Game==""){MessageBox.Show("Set LeagueClient.exe first.");return;}
 var dest=Path.Combine(Path.GetDirectoryName(League.Game),"Config","PersistedSettings.json");string copy=Path.Combine(Data.Dir,"Main_PersistedSettings.json");
 if(restore&&League.Running("LeagueClient")){MessageBox.Show("Close League before restoring settings.");return;}
 if(restore&&!Confirm("Replace your current League settings with the saved copy?"))return;
 try{if(restore&&File.Exists(dest))File.Copy(dest,copy+".previous",true);File.Copy(restore?copy:dest,restore?dest:copy,true);MessageBox.Show("Settings "+(restore?"restored":"backed up")+".");}catch{MessageBox.Show("Could not copy settings. Check the game path and file permissions.");}
 }
 void Settings(){
 using(var d=Dialog("Settings",570,563)){
 d.Controls.Add(L("RiftShelf   "+Version,20,10,480,38,mint,16,true));
 var riot=Field(d,"RiotClientServices.exe",League.Riot,60);
 var game=Field(d,"LeagueClient.exe",League.Game,102);
 var minimize=Check("Close to tray",Data.Pref.B("tray"),20,144,195);
 var updates=Check("Check GitHub at startup",!Data.Pref.B("noUpdates"),234,144,314);
 d.Controls.AddRange(new Control[]{minimize,updates});
 d.Controls.Add(B("Export accounts",20,193,166,()=>Backup(true)));d.Controls.Add(B("Import backup",197,193,164,()=>Backup(false)));
 d.Controls.Add(B("Open data folder",372,193,159,()=>Visit(Data.Dir)));
 d.Controls.Add(B("Backup LoL settings",20,242,242,()=>GameConfig(false)));d.Controls.Add(B("Restore LoL settings",276,242,255,()=>GameConfig(true)));
 d.Controls.Add(B("Check updates",20,291,162,()=>Updates(true)));
 d.Controls.Add(B("Test alert",195,291,148,()=>Alert("Test notification only.")));
 d.Controls.Add(B("Import v1 profiles",356,291,175,()=>{
 var dir=Data.Legacy();if(dir==null||Data.Accounts.Count!=0){MessageBox.Show("Requires an empty desktop profile and a previous installation.");return;}
 if(Confirm("Copy profiles from "+dir+"?")){Data.Migrate(dir);foreach(var k in new[]{"autoAccept","autoPick","autoBan"})Data.Pref[k]=false;Data.Save();League.Locate();RefreshGroups();d.Close();}}));
 d.Controls.Add(L("Local storage   %APPDATA%\\RiftShelf\\Desktop\nHourly reminders can be changed by rerunning Setup. Keep the Desktop folder and any exported files private.",20,344,515,74,muted,9));
 d.Controls.Add(L("RiftShelf is independent and is not endorsed by Riot Games. League of Legends is a trademark of Riot Games, Inc.",20,424,515,52,muted,9));
 d.Controls.Add(B("Save settings",358,502,174,()=>{Data.Pref["tray"]=minimize.Checked;Data.Pref["noUpdates"]=!updates.Checked;Data.Pref["riotPath"]=riot.Text.Trim();Data.Pref["lolPath"]=game.Text.Trim();Data.Save();League.Locate();d.Close();},true));d.ShowDialog(this);}
 }
}
}
