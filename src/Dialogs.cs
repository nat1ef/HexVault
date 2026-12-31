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
 using(var d=Dialog("Game Automation",870,609)){
 var p=Data.Pref;
 d.BackColor=bg;d.Controls.Add(L("Game Automation",22,12,550,40,ink,18,true));
 d.Controls.Add(L("Optional actions run in the League client. Check Riot rules before use.",23,52,800,28,gold,9));
 var panels=new Panel[3];var toggles=new CheckBox[3];
 for(int j=0;j<3;j++){
 int n=j;var box=new Tile{Left=20+280*j,Top=92,Width=269,Height=438,BackColor=C("1B202A")};panels[j]=box;Round(box,14);d.Controls.Add(box);
 var color=new[]{mint,C("88ADFF"),red}[j];
 box.Paint+=(o,e)=>{using(var path=Curve(268,437,14))using(var pen=new Pen(Color.FromArgb(110,color),2))e.Graphics.DrawPath(pen,path);};
 box.Controls.Add(L(new[]{"✓   Auto Accept","◆   Auto Pick","⊘   Auto Ban"}[j],16,16,175,40,color,13,true));
 var sw=Check("",p.B(new[]{"autoAccept","autoPick","autoBan"}[j]),201,22,50);sw.Appearance=Appearance.Button;sw.FlatStyle=FlatStyle.Flat;sw.FlatAppearance.BorderSize=0;sw.Cursor=Cursors.Hand;Round(sw,14);
 sw.Paint+=(o,e)=>{e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;e.Graphics.Clear(sw.Checked?color:C("465365"));e.Graphics.FillEllipse(Brushes.White,sw.Checked?25:3,3,22,22);};
 toggles[n]=sw;box.Controls.Add(sw);}
 var accept=toggles[0];var pick=toggles[1];var ban=toggles[2];
 panels[0].Controls.Add(L("Automatically accept the queue.",16,64,240,40,muted));
 panels[1].Controls.Add(L("The secondary pick is used if the first is unavailable.",16,216,231,58,muted,9));
 string[] fields={"Primary pick","Backup pick","Default ban","Top","Jungle","Mid","Bot / ADC","Support"};
 var boxes=new ComboBox[8];
 for(int i=0;i<8;i++){
 string val=i<3?p.S(new[]{"pickChamp","pickChamp2","banChamp"}[i]):p.Obj("roleBans").S(Stats.Roles[i-3]);
 if(i>=3)val=val=="__off__"?"Off":val==""?"Default":val;
 var options=(i>=3?new[]{"Default","Off"}:new[]{""}).Concat(League.Names.Values.OrderBy(x=>x)).ToArray();
 var holder=panels[i<2?1:2];int y=66+(i<2?i:i-2)*59;
 holder.Controls.Add(L(i==2?"PERMABAN":fields[i].ToUpperInvariant(),17,y,231,20,muted,8,true));
 boxes[i]=Pick(options,val,17,y+21,232,true);holder.Controls.Add(boxes[i]);
 }
 d.Controls.Add(L("Default follows the global ban. Off skips the role. Teammate hovers are skipped.",22,541,637,48,muted,9));
 d.Controls.Add(B("Save game tools",677,550,171,()=>{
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

