using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 static TextBox Field(Form f,string title,string val,int y,bool pw=false){
 var input=Box(val,191,y,341,pw);f.Controls.Add(L(title,20,y-2,168,30,muted));f.Controls.Add(input);return input;}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern uint GetClipboardSequenceNumber();
 static void ExpireClipboard(){
 uint seq=GetClipboardSequenceNumber();
 var expiry=new System.Windows.Forms.Timer{Interval=20000};
 expiry.Tick+=(o,e)=>{expiry.Stop();expiry.Dispose();try{if(seq!=0&&GetClipboardSequenceNumber()==seq)Clipboard.Clear();}catch{}};
 expiry.Start();
 }
 void Edit(D existing){
 bool fresh=existing==null;
 var a=existing??new D{{"id",Guid.NewGuid().ToString("N")},{"server",""}};
 {var d=Dialog(fresh?"Add account":"Edit account",464,fresh?332:430);
 d.Controls.Add(L(fresh?"Add account":"Edit account",22,12,322,37,ink,16,true));
 var cancel=B("Cancel",22,0,94,()=>d.Close());
 var save=B("Save account",287,0,154,()=>{},true);
 var user=Box(a.S("login_id"),23,79,337);
 var pass=Box("",23,145,250,true);
 var region=fresh?null:Pick(new[]{"EUW1","EUN1","NA1","KR","TR1","BR1","JP1","LA1","LA2","OC1","RU","ME1","SG2","TW2","VN2","OTHER"},a.S("server"),23,212,150);
 var forget=Check("Remove saved password",false,202,210,239);
 bool stored=!fresh&&a.S("protected")!="";
 var note=Box(a.S("note"),155,0,286);var groups=Pick(new[]{"Main","Smurf","Practice","Competitive","Other"},a.S("category"),155,0,286,true);
 var favoriteChamp=Box(a.S("champion_name"),155,0,286);
 var skin=Box(a.N("skin_num").ToString(),155,0,286);
 TextBox identity=fresh?null:Box(a.S("riot_id"),155,257,286);
 var notice=L("",22,0,418,21,red,9);
 Action<string,bool> copy=(value,secret)=>{
 if(String.IsNullOrEmpty(value)){notice.Text="Nothing to copy.";return;}
 try{Clipboard.SetText(value);notice.ForeColor=mint;notice.Text=secret?"Copied. Clipboard history may retain this password.":"Username copied.";
 if(secret)ExpireClipboard();}catch{notice.ForeColor=red;notice.Text="Clipboard busy. Try again.";}
 };
 Func<string> secretValue=()=>{if(pass.Text!=""||!stored||forget.Checked)return pass.Text;
 try{return Data.Open(a.S("protected"));}catch{notice.Text="Re-enter the saved password.";return "";}};
 var show=B("View",281,140,75,()=>{});
 var copyPass=B("Copy",364,140,77,()=>copy(secretValue(),true));
 var copyUser=B("Copy",364,74,77,()=>copy(user.Text,false));
 var revealTimer=new System.Windows.Forms.Timer{Interval=10000};
 bool showingStored=false;
 Action hide=()=>{revealTimer.Stop();pass.UseSystemPasswordChar=true;show.Text="View";if(showingStored){pass.Clear();showingStored=false;pass.ReadOnly=false;}};
 show.Click+=(o,e)=>{
 if(!pass.UseSystemPasswordChar){hide();return;}
 if(pass.Text==""&&stored&&!forget.Checked){var val=secretValue();if(val=="")return;showingStored=true;pass.ReadOnly=true;pass.Text=val;}
 pass.UseSystemPasswordChar=false;show.Text="Hide";revealTimer.Start();
 };
 revealTimer.Tick+=(o,e)=>hide();EventHandler conceal=(o,e)=>hide();Deactivate+=conceal;
 d.FormClosed+=(o,e)=>{Deactivate-=conceal;revealTimer.Dispose();pass.Clear();};
 forget.CheckedChanged+=(o,e)=>{hide();pass.Enabled=show.Enabled=copyPass.Enabled=!forget.Checked;};
 d.Controls.AddRange(new Control[]{L("Riot username",23,51,290,24,muted,9,true),user,copyUser,
 L(stored?"Password   ·   saved":"Password",23,116,350,24,muted,9,true),pass,show,copyPass,
 cancel,save,notice});
 if(fresh){
 foreach(Control item in d.Controls)if(item.Top>48)item.Top+=38;
 d.Controls.Add(L("League detects your Riot ID and server after login.",23,49,417,24,muted,10));
 
 d.Controls.Add(L("Leave blank for manual login. Saved passwords use Windows DPAPI.",23,217,420,24,muted,9));
 save.Left=205;save.Width=236;cancel.Width=164;cancel.Height=save.Height=39;
 }
 if(stored){
 d.Controls.Add(forget);
 // The indicator is never part of the editable value or the clipboard.
 var dots=L(new string('\u25CF',8),1,0,210,20,ink,9);
 dots.BackColor=C("101A29");dots.Click+=(o,e)=>pass.Focus();pass.Controls.Add(dots);
 Action refreshDots=()=>dots.Visible=!pass.Focused&&pass.TextLength==0&&!forget.Checked&&pass.UseSystemPasswordChar;
 pass.GotFocus+=(o,e)=>refreshDots();pass.LostFocus+=(o,e)=>refreshDots();
 pass.TextChanged+=(o,e)=>refreshDots();forget.CheckedChanged+=(o,e)=>refreshDots();
 show.Click+=(o,e)=>refreshDots();refreshDots();
 }
 if(!fresh){
 d.Controls.AddRange(new Control[]{L("Server",23,184,122,24,muted,9,true),region,L("Riot ID",23,254,125,28,muted,9),identity});
 var extra=new Panel{Left=2,Top=346,Width=460,Height=169,BackColor=panel,Visible=false};
 int idx=0;foreach(var field in new Control[]{groups,note,favoriteChamp,skin}){
 field.Left-=2;field.Top=7+idx*43;extra.Controls.Add(field);extra.Controls.Add(L(new[]{"Group","Notes","Champion","Skin number"}[idx],20,field.Top,126,25,muted,9));idx++;}
 d.Controls.Add(extra);
 Button toggle=null;toggle=B("More options",22,299,138,()=>{extra.Visible=!extra.Visible;toggle.Text=extra.Visible?"Fewer options":"More options";d.ClientSize=new Size(464,extra.Visible?596:418);cancel.Top=save.Top=d.ClientSize.Height-53;notice.Top=save.Top-22;});
 d.Controls.Add(toggle);
 d.Controls.Add(B("Delete",351,299,90,()=>{if(Confirm("Remove "+a.Title()+" from this PC?")){if(pending==a){pending=null;attempt++;}Data.Accounts.Remove(a);Data.Save();RefreshGroups();d.Close();}}));
 d.ClientSize=new Size(464,418);
 }
 cancel.Top=save.Top=d.ClientSize.Height-53;notice.Top=save.Top-22;
 d.CancelButton=cancel;
 
 save.Click+=async(o,e)=>{
 hide();string uid=user.Text.Trim(),rid=identity==null?"":identity.Text.Trim();int num;
 if(uid==""||!int.TryParse(skin.Text,out num)||num<0||num>999||rid!=""&&(!rid.Contains("#")||rid.EndsWith("#"))){MessageBox.Show("Check username, tag and skin number.");return;}
 if(Data.Accounts.Any(x=>x!=a&&(League.Same(x.S("login_id"),uid)||League.Same(x.S("riot_id"),rid)))){MessageBox.Show("This username or Riot ID already has a card.");return;}
 if(!fresh&&a.S("riot_id")!=""&&!League.Same(rid,a.S("riot_id"))){
 if(!Confirm("Changing the Riot ID clears the previous profile stats on this card. Continue?"))return;
 foreach(var k in new[]{"solo","flex","soloHistory","flexHistory","recent","profileArt","penalty","champions","skins","level","blue_essence","rp","checkedAt"})a.Remove(k);
 }
 string champion=favoriteChamp.Text.Trim();
 if(champion.Length>0&&!System.Text.RegularExpressions.Regex.IsMatch(champion,"^[a-zA-Z0-9]+$")){MessageBox.Show("Use the champion asset name, e.g. Jinx or LeeSin.");return;}
 if(forget.Checked)a.Remove("protected");else if(pass.Text!="")a["protected"]=Data.Seal(pass.Text);
 a["login_id"]=uid;a["riot_id"]=rid;if(!fresh)a["server"]=region.Text.Trim().ToUpperInvariant();a["category"]=groups.Text.Trim();a["note"]=note.Text;
 a["champion_name"]=champion;a["skin_num"]=num;
 if(fresh)Data.Accounts.Add(a);
 if(champion=="")a.Remove("fallbackImage");
 Data.Save();RefreshGroups();d.Close();
 if(champion!=""){
 try{var pic=await Task.Run(()=>{using(var wc=new WebClient())return League.ImageData(wc.DownloadData("https://ddragon.leagueoflegends.com/cdn/img/champion/splash/"+champion+"_"+num+".jpg"),840);});
 if(pic!=""&&a.S("champion_name")==champion){a["fallbackImage"]=pic;Data.Save();DrawCards();}}catch{Say("Fallback image unavailable. The account was saved.");}
 }
 };
 d.AcceptButton=save;Present(d,true);user.Focus();}
 }
 void GameTools(){
 {var d=Dialog("Game Automation",802,574);
 var p=Data.Pref;
 d.BackColor=panel;d.Controls.Add(L("Game Automation",22,12,550,40,ink,18,true));
 d.Controls.Add(L("Optional actions run in the League client. Check Riot rules before use.",23,52,750,28,gold,9));
 var panels=new Panel[3];var toggles=new CheckBox[3];
 for(int j=0;j<3;j++){
 int n=j;var box=new Tile{Left=j==2?409:20,Top=j==1?227:88,Width=373,Height=j==0?123:j==1?268:407,BackColor=C("111D2E")};panels[j]=box;Round(box,CardRadius);d.Controls.Add(box);
 var color=new[]{mint,C("88ADFF"),red}[j];
 box.Paint+=(o,e)=>{e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var path=Curve(box.Width-1,box.Height-1,CardRadius))using(var pen=new Pen(Color.FromArgb(110,color),2))e.Graphics.DrawPath(pen,path);};
 box.Controls.Add(L(new[]{"✓   Auto Accept","◆   Auto Pick","⊘   Auto Ban"}[j],16,16,175,40,color,13,true));
 var sw=Check("",p.B(new[]{"autoAccept","autoPick","autoBan"}[j]),304,22,50);sw.Appearance=Appearance.Button;sw.FlatStyle=FlatStyle.Flat;sw.FlatAppearance.BorderSize=0;sw.Cursor=Cursors.Hand;Round(sw,14);
 sw.Paint+=(o,e)=>{e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;e.Graphics.Clear(box.BackColor);using(var track=Curve(49,27,13))using(var brush=new SolidBrush(sw.Checked?color:C("465365")))e.Graphics.FillPath(brush,track);e.Graphics.FillEllipse(Brushes.White,sw.Checked?25:3,3,22,22);};
 toggles[n]=sw;box.Controls.Add(sw);}
 var accept=toggles[0];var pick=toggles[1];var ban=toggles[2];
 panels[0].Controls.Add(L("Automatically accept the queue.",16,62,337,40,muted));
 panels[1].Controls.Add(L("The secondary pick is used if the first is unavailable.",16,191,337,56,muted,9));
 string[] fields={"Primary pick","Backup pick","Default ban","Top","Jungle","Mid","Bot / ADC","Support"};
 var boxes=new ComboBox[8];
 var champions=League.ChoiceNames();
 var choices=new[]{""}.Concat(champions).ToArray();
 var bans=new[]{"Default","Off"}.Concat(champions).ToArray();
 for(int i=0;i<8;i++){
 string val=i<3?p.S(new[]{"pickChamp","pickChamp2","banChamp"}[i]):p.Obj("roleBans").S(Stats.Roles[i-3]);
 if(i>=3)val=val=="__off__"?"Off":val==""?"Default":val;
 var options=i>=3?bans:choices;
 var holder=panels[i<2?1:2];int y=64+(i<2?i:i-2)*55;
 holder.Controls.Add(L(i==2?"PERMABAN":fields[i].ToUpperInvariant(),17,y,231,20,muted,8,true));
 var picker=Pick(new string[0],val,17,y+21,338,true);
 bool role=i>=3;
 EventHandler populate=null;
 populate=(sender,args)=>{
 if(picker.Items.Count!=0)return;
 var items=options;
 if(champions.Length==0){
 if(League.Names.Count==0)return;
 items=(role?new[]{"Default","Off"}:new[]{""}).Concat(League.ChoiceNames()).ToArray();
 }
 picker.BeginUpdate();try{picker.Items.AddRange(items);}finally{picker.EndUpdate();}
 picker.Enter-=populate;picker.DropDown-=populate;
 };
 picker.Enter+=populate;picker.DropDown+=populate;
 boxes[i]=picker;holder.Controls.Add(picker);
 }
 d.Controls.Add(L("Default follows the global ban. Off skips the role. Teammate hovers are skipped.",22,505,562,53,muted,9));
 d.Controls.Add(B("Save preferences",611,515,171,()=>{
 var roles=new D();
 for(int i=0;i<8;i++){
 string val=boxes[i].Text.Trim();
 if(val!=""&&val!="Off"&&val!="Default"&&League.Resolve(val)==0){MessageBox.Show("Choose an available champion for "+fields[i]+".");return;}
 if(i>=3)roles[Stats.Roles[i-3]]=val=="Default"?"":val=="Off"?"__off__":val;}
 p["autoAccept"]=accept.Checked;p["autoPick"]=pick.Checked;p["autoBan"]=ban.Checked;p["roleBans"]=roles;
 p["pickChamp"]=boxes[0].Text.Trim();p["pickChamp2"]=boxes[1].Text.Trim();p["banChamp"]=boxes[2].Text.Trim();Data.Save();d.Close();},true));
 Present(d);}
 }
 void Backup(bool export){
 {var prompt=Dialog(export?"Export":"Import",560,237);
 prompt.Controls.Add(L(export?"Export accounts":"Import accounts",20,10,430,38,ink,16,true));var pass=Field(prompt,"Backup password","",64,true);
 prompt.Controls.Add(L(export?"This encrypted file contains your saved logins. Use a unique password of at least ten characters.":"Existing profiles are kept. Duplicate usernames and IDs are skipped.",20,105,513,50,muted));
 prompt.Controls.Add(B("Choose file",369,177,160,()=>{
 using(FileDialog f=export?(FileDialog)new SaveFileDialog():new OpenFileDialog()){
 f.Filter="HexVault backup|*.rift";if(f.ShowDialog()!=DialogResult.OK)return;
 try{Data.Transfer(f.FileName,export,pass.Text);Say(export?"Encrypted backup created.":"Backup imported.");RefreshGroups();prompt.Close();}
 catch{MessageBox.Show("Check file permissions, format and password (10+ characters).");}
 }},true));Present(prompt);}
 }
 void GameConfig(bool restore){
 if(League.Game==""){MessageBox.Show("Set LeagueClient.exe first.");return;}
 var dest=Path.Combine(Path.GetDirectoryName(League.Game),"Config","PersistedSettings.json");string copy=Path.Combine(Data.Dir,"Main_PersistedSettings.json");
 if(restore&&League.Running("LeagueClient")){MessageBox.Show("Close League before restoring settings.");return;}
 if(restore&&!Confirm("Replace your current League settings with the saved copy?"))return;
 try{if(restore&&File.Exists(dest))File.Copy(dest,copy+".previous",true);File.Copy(restore?copy:dest,restore?dest:copy,true);MessageBox.Show("Settings "+(restore?"restored":"backed up")+".");}catch{MessageBox.Show("Could not copy settings. Check the game path and file permissions.");}
 }
 const string RunKey=@"Software\Microsoft\Windows\CurrentVersion\Run";
 static string TrayCommand(){return "\""+Application.ExecutablePath+"\" --tray";}
 static bool TrayStartup(){
 try{using(var key=Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKey))return key!=null&&String.Equals(key.GetValue("HexVault") as string,TrayCommand(),StringComparison.OrdinalIgnoreCase);}catch{return false;}
 }
 static bool SetTrayStartup(bool on){
 try{
 using(var key=Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKey)){
 if(on)key.SetValue("HexVault",TrayCommand());else key.DeleteValue("HexVault",false);}
 return true;
 }catch(Exception){MessageBox.Show("Windows could not change startup for this user.");return false;}
 }
 void PrivacyPanel(){
 var d=Dialog("Security & Privacy",610,496);
 d.Controls.Add(L("Security & Privacy",22,13,515,35,ink,16,true));
 var sections=new[]{
 new[]{"Sign in manually","Leave Password blank for a new account and sign in through Riot Client. To switch an existing profile, select Remove saved password and save."},
 new[]{"Saved passwords","Windows DPAPI protects saved passwords. Apps running as you may decrypt them. View, Copy and auto-login use the password in memory."},
 new[]{"Your local files","Usernames, Riot IDs and notes are readable in profile files. Older backups can retain saved passwords. Keep exports and clipboard history private."},
 new[]{"Network access","Sync Ranks sends public IDs and regions to OP.GG. Profile links open in your browser. Artwork uses Riot or CommunityDragon. Updates use GitHub."}};
 int y=61;
 foreach(var section in sections){
 d.Controls.Add(L(section[0],24,y,550,25,mint,11,true));
 d.Controls.Add(L(section[1],24,y+25,558,47,ink,10));y+=86;
 }
 d.Controls.Add(B("Privacy details ↗",24,433,167,()=>Visit("https://github.com/nat1ef/HexVault/blob/main/PRIVACY.md")));
 d.Controls.Add(B("Verify installer ↗",203,433,171,()=>Visit("https://github.com/nat1ef/HexVault/blob/main/SECURITY.md")));
 d.Controls.Add(B("Done",456,433,128,()=>d.Close(),true));Present(d);
 }
 void Settings(){
 {var d=Dialog("Settings",570,452);
 var title=L("Settings",20,10,480,38,ink,16,true);d.Controls.Add(title);
 var riot=Field(d,"Riot Client",League.Riot,118);
 var game=Field(d,"League Client",League.Game,162);
 var minimize=Check("Close to tray",Data.Pref.B("tray"),20,204,195);
 var updates=Check("Check for updates at launch",!Data.Pref.B("noUpdates"),234,204,314);
 var startup=Check("Start in tray with Windows",TrayStartup(),234,237,314);
 var toTray=Check("Minimize to tray",Splash.Minimize,20,237,206);
 d.Controls.AddRange(new Control[]{minimize,updates,startup,toTray});
 var artButton=B(Data.Pref.N("wallSkin")>0?"Change splash art":"Choose splash art",20,284,174,()=>Gallery(d));
 artButton.AccessibleName="Splash art";d.Controls.Add(artButton);
 d.Controls.Add(B("Check updates",206,284,166,()=>Updates(true)));
 d.Controls.Add(B("Test alert",384,284,148,()=>Alert("Test notification only.")));
 d.Controls.Add(L("To change hourly reminders, run Setup again.",20,327,515,25,muted,9));
 var general=d.Controls.Cast<Control>().Where(x=>x!=title).ToArray();
 d.Controls.Add(L("Accounts",20,104,510,26,ink,11,true));
 d.Controls.Add(B("Export accounts",20,140,166,()=>Backup(true)));
 d.Controls.Add(B("Import backup",197,140,164,()=>Backup(false)));
 d.Controls.Add(B("Open data folder",372,140,160,()=>Visit(Data.Dir)));
 d.Controls.Add(L("Keep your local profiles and exported files private.",20,178,515,25,muted,9));
 d.Controls.Add(L("League settings",20,215,510,26,ink,11,true));
 d.Controls.Add(B("Backup LoL settings",20,249,250,()=>GameConfig(false)));
 d.Controls.Add(B("Restore LoL settings",282,249,250,()=>GameConfig(true)));
 d.Controls.Add(B("Import old profiles",20,309,166,()=>{
 var dir=Data.Legacy();if(dir==null||Data.Accounts.Count!=0){MessageBox.Show("Requires an empty desktop profile and a previous installation.");return;}
 if(Confirm("Copy profiles from "+dir+"?")){Data.Migrate(dir);foreach(var k in new[]{"autoAccept","autoPick","autoBan"})Data.Pref[k]=false;Data.Save();League.Locate();RefreshGroups();d.Close();}}));
 d.Controls.Add(L("Requires an empty profile list.",200,309,330,34,muted,9));
 var backups=d.Controls.Cast<Control>().Where(x=>x!=title&&!general.Contains(x)).ToArray();
 Button mainTab=null,dataTab=null;
 Action<bool> switchTab=data=>{
 foreach(var control in general)control.Visible=!data;
 foreach(var control in backups)control.Visible=data;
 mainTab.BackColor=data?edge:blue;dataTab.BackColor=data?blue:edge;
 d.Invalidate();
 };
 mainTab=B("General",20,56,250,()=>switchTab(false));
 dataTab=B("Data and backups",282,56,250,()=>switchTab(true));
 d.Controls.AddRange(new Control[]{mainTab,dataTab});switchTab(false);
 d.Controls.Add(L("HexVault is independent and is not endorsed by Riot Games. League of Legends is a trademark of Riot Games, Inc.",20,351,515,40,muted,9));
 d.Controls.Add(B("Security && Privacy",20,399,174,PrivacyPanel));
 d.Controls.Add(B("Save settings",358,399,174,()=>{if(startup.Checked!=TrayStartup()&&!SetTrayStartup(startup.Checked))return;Data.Pref["minimizeTray"]=toTray.Checked;Data.Pref["tray"]=minimize.Checked;Data.Pref["noUpdates"]=!updates.Checked;Data.Pref["riotPath"]=riot.Text.Trim();Data.Pref["lolPath"]=game.Text.Trim();Data.Save();League.Locate();d.Close();},true));Present(d);}
 }
}
}
