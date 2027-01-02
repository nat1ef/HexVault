using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using D=System.Collections.Generic.Dictionary<string,object>;
[assembly:System.Reflection.AssemblyVersion("1.0.24.0")]
[assembly:System.Reflection.AssemblyProduct("HexVault")]
namespace HexVault {
partial class Shelf:Form {
 const string Version="1.0.24";
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [System.Runtime.InteropServices.DllImport("shell32.dll")]static extern int SetCurrentProcessExplicitAppUserModelID(string app);
 static NotifyIcon tray; static Shelf window;
 static Icon logo;
 static void Alert(string msg){
 if(msg.Length==0)return;
 tray.ShowBalloonTip(9000,"HexVault · Decay estimate",msg.Length>235?msg.Substring(0,230)+"…":msg,ToolTipIcon.Warning);
 }
 static void CheckDays(){
 var old=Data.Dump(Data.Accounts.Select(a=>new[]{a.N("soloWarn"),a.N("flexWarn")}).ToArray());
 var msg=Stats.Alerts(Data.Accounts,Data.Now);
 if(old!=Data.Dump(Data.Accounts.Select(a=>new[]{a.N("soloWarn"),a.N("flexWarn")}).ToArray()))Data.Save();
 Alert(msg);
 }
 [STAThread] static int Main(string[] args){
 ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
 
 if(args.Contains("--self-test"))return Tests.Run();
 bool silent=args.Contains("--decay-check"),startHidden=args.Contains("--tray");
 bool first;
 using(var single=new Mutex(true,@"Local\RiftShelfNative2",out first)){
 if(!first){if(!silent&&!startHidden)MessageBox.Show("HexVault is running. Double-click its system tray icon.");return 0;}
 try{
 SetProcessDPIAware();SetCurrentProcessExplicitAppUserModelID("HexVault.Desktop");
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 logo=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Data.Load();
 tray=new NotifyIcon{Icon=logo,Text="HexVault 1.0.24",Visible=true};
 if(silent){CheckDays();Thread.Sleep(4000);return 0;}
 if(!File.Exists(Data.FileName)&&Data.Legacy()!=null){
 var input=Data.Legacy();
 if(MessageBox.Show("Import your existing profiles, rank history and settings from "+input+"?\n\nPasswords will be re-protected for this Windows user. The originals will remain unchanged. Review game tools before enabling them.","HexVault · Import",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes){
 Data.Migrate(input);foreach(var k in new[]{"autoAccept","autoPick","autoBan"})Data.Pref[k]=false;Data.Save();
 MessageBox.Show(Data.Accounts.Count+" profiles imported. Check your accounts before removing any older software.");}
 }
 League.Locate();
 Application.ThreadException+=(sender,e)=>MessageBox.Show("Operation failed. Check your profile folder and client connection. "+e.Exception.GetType().Name);
 window=new Shelf();if(startHidden){window.ShowInTaskbar=false;window.Opacity=0;window.Shown+=(o,e)=>{window.Hide();window.Opacity=1;};}Application.Run(window);return 0;
 }catch(Exception e){if(!silent)MessageBox.Show("HexVault could not start or import. Keep your original data. "+e.GetType().Name,"HexVault");return 1;}
 finally{if(tray!=null)tray.Dispose();}
 }}
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 static readonly Color bg=C("0A0C10"),panel=C("141D2B"),edge=C("253750"),ink=C("EDF4FF"),muted=C("A3B4CF"),mint=C("61E4C4"),blue=C("1067EA"),red=C("FF9299"),gold=C("FAC77A");
 static Font Face(float size,bool bold=false){return new Font("Segoe UI",size*96f/72f,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
 static Label L(string text,int x,int y,int w,int h,Color color,float size=10,bool bold=false){
 return new Label{Text=text,Left=x,Top=y,Width=w,Height=h,ForeColor=color,BackColor=Color.Transparent,Font=Face(size,bold),AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};}
 static Button B(string text,int x,int y,int w,Action run,bool primary=false){
 var b=new SoftButton{Text=text,Left=x,Top=y,Width=w,Height=34,FlatStyle=FlatStyle.Flat,BackColor=primary?blue:edge,ForeColor=ink,Font=Face(9,true),Cursor=Cursors.Hand};
 Round(b,8);b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=primary?C("5685FF"):C("345075");b.Click+=(o,e)=>run();return b;}
 static TextBox Box(string text,int x,int y,int w,bool secret=false){return new TextBox{Text=text,Left=x,Top=y,Width=w,Font=Face(11),BorderStyle=BorderStyle.FixedSingle,ForeColor=ink,BackColor=bg,UseSystemPasswordChar=secret};}
 static ComboBox Pick(string[] items,string chosen,int x,int y,int w,bool edit=false){
 var c=new SoftPicker{Left=x,Top=y,Width=w,Font=Face(10),DropDownStyle=edit?ComboBoxStyle.DropDown:ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=edge,ForeColor=ink,DropDownHeight=260};
 if(!edit){c.DrawMode=DrawMode.OwnerDrawFixed;c.ItemHeight=22;c.DrawItem+=(o,e)=>{if(e.Index<0||e.Index>=c.Items.Count)return;using(var fill=new SolidBrush((e.State&DrawItemState.Selected)!=0&&(e.State&DrawItemState.ComboBoxEdit)==0?blue:edge))e.Graphics.FillRectangle(fill,e.Bounds);TextRenderer.DrawText(e.Graphics,c.Items[e.Index].ToString(),c.Font,e.Bounds,ink,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis);};}
 c.Items.AddRange(items);if(edit){c.AutoCompleteMode=AutoCompleteMode.SuggestAppend;c.AutoCompleteSource=AutoCompleteSource.ListItems;c.Text=chosen;}
 else c.SelectedIndex=Math.Max(0,Array.IndexOf(items,chosen));return c;}
 static CheckBox Check(string text,bool val,int x,int y,int w){return new SoftCheck{Left=x,Top=y,Width=w,Height=28,Checked=val,Text=text,ForeColor=ink,Font=Face(10)};}
 static Form Dialog(string title,int w,int h){
 return new Form{Text="HexVault   /   "+title,ClientSize=new Size(w,h),BackColor=panel,ForeColor=ink,Font=Face(10),Icon=logo,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,AutoScaleMode=AutoScaleMode.None,AutoScroll=true};}
 static bool Confirm(string msg){return MessageBox.Show(msg,"HexVault",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;}
 static void Visit(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 [System.Runtime.InteropServices.DllImport("uxtheme.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern int SetWindowTheme(IntPtr hwnd,string app,string id);
 sealed class CardGrid:FlowLayoutPanel{
 protected override void OnPaintBackground(PaintEventArgs e){
 var image=Parent==null?null:Parent.BackgroundImage;
 if(image==null){base.OnPaintBackground(e);return;}
 e.Graphics.DrawImageUnscaled(image,0,-Top);
 }
 public CardGrid(){DoubleBuffered=true;ResizeRedraw=true;}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);SetWindowTheme(Handle,"DarkMode_Explorer",null);}
 }
 CardGrid cards=new CardGrid{AutoScroll=false,BackColor=bg,Padding=new Padding(17,8,2,8)};
 readonly Tile viewport=new Tile{BackColor=bg};
 readonly Tile rail=new Tile{Width=12,BackColor=bg,Cursor=Cursors.Hand};
 int dragStart,dragTop;
 int Limit{get{return Math.Max(0,cards.Height-viewport.Height);}}
 int Thumb{get{return Math.Max(30,rail.Height*viewport.Height/Math.Max(1,cards.Height));}}
 int ThumbTop{get{return -cards.Top*Math.Max(0,rail.Height-Thumb)/Math.Max(1,Limit);}}
 int wheelRemainder;
 void ScrollCards(int offset){
 wheelRemainder=0;MoveCards(offset);
 }
 void WheelCards(int delta){
 // Apply input immediately. Preserve fractional pixels on precision wheels.
 int units=wheelRemainder+delta*72;
 int pixels=units/120;
 wheelRemainder=units%120;
 if(pixels!=0)MoveCards(-cards.Top-pixels);
 }
 void MoveCards(int offset){
 int top=-Math.Min(Limit,Math.Max(0,offset));
 if(cards.Top!=top){cards.Top=top;if(wallpaper!=null){cards.Invalidate();foreach(Control card in cards.Controls)if(card.Bottom+top>0&&card.Top+top<viewport.Height)card.Invalidate();}}
 rail.Visible=Limit>0;rail.Invalidate();
 }
 void SetupViewport(){
 Disposed+=(o,e)=>{foreach(var image in cardImages.Values)image.Dispose();cardImages.Clear();};
 viewport.SetBounds(184,136,ClientSize.Width-184,ClientSize.Height-136);viewport.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
 Controls.Add(viewport);viewport.Controls.Add(cards);viewport.Controls.Add(rail);rail.BringToFront();
 Action fit=()=>{rail.SetBounds(viewport.Width-14,4,12,Math.Max(1,viewport.Height-8));cards.Width=Math.Max(1,viewport.Width-14);ScrollCards(-cards.Top);};
 viewport.Resize+=(o,e)=>fit();fit();
 rail.Paint+=(o,e)=>{if(viewport.BackgroundImage!=null)e.Graphics.DrawImageUnscaled(viewport.BackgroundImage,-rail.Left,-rail.Top);if(Limit==0)return;var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.TranslateTransform(3,ThumbTop);
 using(var brush=new SolidBrush(rail.Capture?mint:C("41536C")))using(var path=Curve(6,Thumb,3))g.FillPath(brush,path);};
 rail.MouseDown+=(o,e)=>{if(e.Y<ThumbTop||e.Y>ThumbTop+Thumb)ScrollCards((e.Y-Thumb/2)*Limit/Math.Max(1,rail.Height-Thumb));dragStart=e.Y;dragTop=-cards.Top;rail.Capture=true;};
 rail.MouseMove+=(o,e)=>{if(rail.Capture)ScrollCards(dragTop+(e.Y-dragStart)*Limit/Math.Max(1,rail.Height-Thumb));};
 rail.MouseUp+=(o,e)=>{rail.Capture=false;rail.Invalidate();};

 var wheel=new WheelFilter(this);Application.AddMessageFilter(wheel);Disposed+=(o,e)=>Application.RemoveMessageFilter(wheel);
 }
 sealed class WheelFilter:IMessageFilter{
 readonly Shelf owner;
 internal WheelFilter(Shelf view){owner=view;}
 public bool PreFilterMessage(ref Message msg){
 if(msg.Msg!=0x020A||!owner.Visible||owner.pages.Count>0||owner.Limit==0)return false;
 long xy=msg.LParam.ToInt64();
 var cursor=owner.PointToClient(new Point((short)xy,(short)(xy>>16)));
 if(owner.GetChildAtPoint(cursor)!=owner.viewport)return false;
 int delta=(short)(msg.WParam.ToInt64()>>16);
 owner.WheelCards(delta);return true;
 }
 }
 Label status,summary; ClientPanel connection;
 Button syncNow,playNow;
 string syncCaption="Sync Data";
 Color syncColor;
 void PaintSync(Button button,bool card){
 button.Text=syncCaption;
 button.BackColor=syncColor.IsEmpty?(card?blue:edge):syncColor;
 }
 void SyncFeedback(string caption,Color color){
 syncCaption=caption;syncColor=color;
 PaintSync(syncNow,false);
 foreach(var grid in new[]{cards,alternate})if(grid!=null)
 foreach(var tile in grid.Controls.OfType<Tile>())
 foreach(var button in tile.Controls.OfType<Button>().Where(b=>b.Name=="liveSync"))PaintSync(button,true);
 }
 TextBox search; ComboBox sort,group,queue; Button serverFilter; string[] serverNames; D[] shownRows=new D[0]; CheckBox favorite,compact;
 bool exiting,manual,checking,syncing,namesBusy;
 string active="",phase="",lastIdentity="",cachedID="";
 long nextSync,nextAlert,nextNames,lastLogin;int attempt;
 D pending;
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=2300};
 Tile notice;
 readonly System.Windows.Forms.Timer noticeTimer=new System.Windows.Forms.Timer{Interval=5200};
 void Say(string msg){
 bool warning=msg.StartsWith("Partial")||msg.StartsWith("Retry")||msg.IndexOf("failed",StringComparison.OrdinalIgnoreCase)>=0||msg.Contains("unavailable");
 status.ForeColor=warning?gold:mint;status.Text=msg;
 notice.BackColor=warning?C("49331D"):C("103B35");
 notice.Controls.OfType<Button>().First().BackColor=notice.BackColor;
 noticeTimer.Stop();
 if(pages.Count==0&&Visible){notice.Show();notice.BringToFront();noticeTimer.Start();}
 }
 void Restore(){ShowInTaskbar=true;Show();WindowState=FormWindowState.Normal;Activate();}
 bool editing;
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,string t);
 static void Hint(TextBox b,string hint){SendMessage(b.Handle,0x1501,(IntPtr)1,hint);}
 bool refreshing;
 readonly System.Windows.Forms.Timer resizeDelay=new System.Windows.Forms.Timer{Interval=130};
 protected override CreateParams CreateParams{
 get{var cp=base.CreateParams;cp.ExStyle|=0x02000000;return cp;}}
 Shelf(){
 DoubleBuffered=true;
 Text="HexVault 1.0.24   /   Profiles";BackColor=bg;ForeColor=ink;Icon=logo;Font=Face(10);AutoScaleMode=AutoScaleMode.None;
 ClientSize=new Size(1210,790);MinimumSize=new Size(910,560);StartPosition=FormStartPosition.CenterScreen;
 Navigation();
 var top=new Tile{Left=184,Width=ClientSize.Width-184,Height=136,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top,BackColor=bg};Controls.Add(top);accountHeader=top;
 top.Controls.Add(L("Accounts",22,11,150,46,ink,19,true));
 var add=B("+  Add Account",top.Width-178,18,154,()=>Edit(null),true);
 syncNow=B("Sync Data",top.Width-289,18,101,()=>Sync(null,true));
 add.Height=syncNow.Height=39;add.Anchor=syncNow.Anchor=AnchorStyles.Right|AnchorStyles.Top;
 playNow=B("Play League",top.Width-414,18,114,TryPlay);playNow.Anchor=syncNow.Anchor;playNow.Height=39;playNow.Visible=false;
 var batch=B("Sync Ranks",top.Width-414,18,114,()=>{});
 batch.Anchor=syncNow.Anchor;batch.Height=39;batch.Click+=(o,e)=>BatchRanks(batch);
 playNow.VisibleChanged+=(o,e)=>batch.Left=top.Width-(playNow.Visible?538:414);
 top.Controls.AddRange(new Control[]{add,syncNow,playNow,batch});

 summary=L("",0,0,400,28,ink,10,true);
 var bar=new Panel{Left=25,Top=78,Width=376,Height=38,BackColor=C("202C38")};Round(bar,FieldRadius);top.Controls.Add(bar);
 bar.Paint+=(o,e)=>{var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var pen=new Pen(C("69B9FF"),2)){g.DrawEllipse(pen,15,10,12,12);g.DrawLine(pen,25,20,31,26);}};
 search=Box("",42,9,315);search.BackColor=bar.BackColor;search.BorderStyle=BorderStyle.None;bar.Controls.Add(search);Hint(search,"Search accounts...");
 var filters=new Panel{Left=ClientSize.Width-442,Top=121,Width=418,Height=224,BackColor=C("1B2635"),Anchor=AnchorStyles.Top|AnchorStyles.Right,Visible=false};Round(filters,CardRadius);Controls.Add(filters);filters.BringToFront();
 var filter=B("⇅  Sort && Filter",top.Width-266,76,145,()=>{filters.Visible=!filters.Visible;filters.BringToFront();});filter.Height=42;Round(filter,FieldRadius);filter.Anchor=AnchorStyles.Top|AnchorStyles.Right;top.Controls.Add(filter);
 serverFilter=B("All servers",415,78,128,OpenServerMenu);
 serverFilter.Height=38;serverFilter.Font=Face(10);
 ((SoftButton)serverFilter).DrawIcon=g=>{
 TextRenderer.DrawText(g,serverFilter.Text,serverFilter.Font,new Rectangle(10,0,94,38),ink,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis);
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(muted,1.6f))g.DrawLines(pen,new[]{new Point(108,17),new Point(112,21),new Point(116,17)});
 };
 serverFilter.AccessibleName="Filter accounts by server";top.Controls.Add(serverFilter);
 var multi=B("Multi OP.GG ↗",top.Width-402,76,126,()=>{
 filters.Hide();
 var links=PublicRanks.Multi(shownRows);
 int missed=shownRows.Count(a=>PublicRanks.Url(a.S("riot_id"),a.S("server"))=="");
 if(links.Length==0){Announce(shownRows.Length==0?"No profiles match these filters.":"Add Riot ID and server with the pencil first.");return;}
 if((links.Length>1||missed>0)&&!Confirm("Open "+links.Length+" OP.GG tab(s) for the filtered profiles?\n\nUp to 5 public Riot IDs per tab, grouped by server.\nSkipped (missing ID or unsupported server): "+missed))return;
 try{foreach(var link in links)Visit(link);}catch{Announce("Could not open OP.GG. Check your default browser.");}
 });
 multi.Anchor=filter.Anchor;multi.Height=42;top.Controls.Add(multi);
 Action fitSearch=()=>{bar.Width=Math.Min(376,top.Width-578);search.Width=bar.Width-53;serverFilter.Left=bar.Right+11;Hint(search,bar.Width<220?"Search":"Search accounts...");};
 top.SizeChanged+=(o,e)=>fitSearch();fitSearch();

 Button editList=null;editList=B("Edit List",top.Width-111,76,87,()=>{editing=!editing;editList.Text=editing?"Done":"Edit List";filters.Hide();DrawCards();});editList.Height=42;Round(editList,FieldRadius);editList.Anchor=filter.Anchor;top.Controls.Add(editList);
 group=Pick(new[]{"All groups"},"All groups",17,98,185);queue=Pick(new[]{"Solo / Duo","Flex"},"Solo / Duo",217,98,180);
 sort=Pick(new[]{"Highest Rank First","Lowest Rank First","Highest Winrate First","Highest Level First","Last played","A to Z","Lowest Winrate First","Lowest Level First"},"Highest Rank First",17,53,380);
 favorite=Check("★ Favorites",false,17,139,145);compact=Check("Compact",Data.Pref.B("compact"),217,139,141);
 summary.Location=new Point(16,12);
 filters.Controls.AddRange(new Control[]{summary,group,queue,sort,favorite,compact,B("Done",296,176,102,()=>filters.Hide(),true)});
 SetupViewport();LoadWallpaper();
 Disposed+=(o,e)=>{if(wallpaper!=null)wallpaper.Dispose();if(accountHeader.BackgroundImage!=null)accountHeader.BackgroundImage.Dispose();if(viewport.BackgroundImage!=null)viewport.BackgroundImage.Dispose();};
 Resize+=(o,e)=>{if(WindowState==FormWindowState.Minimized&&Splash.Minimize&&Visible)Hide();};
 notice=new Tile{Width=410,Height=54,Left=ClientSize.Width-438,Top=ClientSize.Height-72,Anchor=AnchorStyles.Bottom|AnchorStyles.Right,BackColor=C("103B35"),Visible=false};
 using(var shape=Curve(notice.Width,notice.Height,12))notice.Region=new Region(shape);
 status=L("",14,3,354,48,mint,9,true);notice.Controls.Add(status);
 var hide=B("×",368,10,32,()=>notice.Hide());hide.BackColor=notice.BackColor;notice.Controls.Add(hide);
 Controls.Add(notice);
 noticeTimer.Tick+=(o,e)=>{noticeTimer.Stop();notice.Hide();};
 Disposed+=(o,e)=>noticeTimer.Dispose();
 viewport.ControlAdded+=(o,e)=>{if(e.Control is CardGrid)e.Control.Click+=(a,b)=>filters.Hide();};cards.Click+=(o,e)=>filters.Hide();search.Enter+=(o,e)=>filters.Hide();filters.BringToFront();
 search.TextChanged+=(o,e)=>DrawCards();foreach(var c in new[]{group,sort,queue})c.SelectedIndexChanged+=(o,e)=>DrawCards();
 bool layoutDirty=false;
 Action flushLayout=()=>{if(layoutDirty){Data.Save();layoutDirty=false;}};
 filters.VisibleChanged+=(o,e)=>{if(!filters.Visible)flushLayout();};
 FormClosing+=(o,e)=>flushLayout();
 favorite.CheckedChanged+=(o,e)=>DrawCards();compact.CheckedChanged+=(o,e)=>{Data.Pref["compact"]=compact.Checked;layoutDirty=true;SwitchLayout();};
 resizeDelay.Tick+=(o,e)=>{resizeDelay.Stop();if(wallpaper!=null)PaintWallpaper();DrawCards();};
 SizeChanged+=(o,e)=>{resizeDelay.Stop();if(WindowState!=FormWindowState.Minimized)resizeDelay.Start();};
 Disposed+=(o,e)=>resizeDelay.Dispose();
 tray.DoubleClick+=(o,e)=>Restore();tray.BalloonTipClicked+=(o,e)=>Restore();
 SetupTrayMenu();
 FormClosing+=(o,e)=>{if(!exiting&&e.CloseReason==CloseReason.UserClosing&&Data.Pref.B("tray")){e.Cancel=true;Hide();}else{attempt++;timer.Stop();}};
 timer.Tick+=(o,e)=>Poll();Shown+=(o,e)=>{RefreshGroups();
#if !DEMO
timer.Start();Poll();if(!Data.Pref.B("noUpdates"))Updates(false);
#endif
};
 }
 void RefreshGroups(){
 refreshing=true;string old=group.Text;group.Items.Clear();group.Items.Add("All groups");
 group.Items.AddRange(Data.Accounts.Select(a=>a.S("category")).Where(x=>x!="").Distinct().OrderBy(x=>x).ToArray());
 group.SelectedIndex=Math.Max(0,group.Items.IndexOf(old));RefreshServers();refreshing=false;DrawCards();
 }
 string Key{get{return queue.SelectedIndex==1?"flex":"solo";}}
 static Color Hue(D q){return C(new[]{"667890","B88D80","CF8D58","C8D6EA","F4CC77","5BD6C7","46E199","83BAFF","D399FF","FF7186","FFDE93"}[Math.Max(0,q.Tier())]);}
 CardGrid alternate;
 void SwitchLayout(){
 ScrollCards(0);
 var old=cards;
 viewport.SuspendLayout();
 if(alternate==null){
 cards=new CardGrid{Width=old.Width,Visible=false,AutoScroll=false,BackColor=bg,Padding=old.Padding};
 viewport.Controls.Add(cards);
 DrawCards();
 }else cards=alternate;
 alternate=old;cards.Top=0;cards.Visible=true;old.Visible=false;
 rail.BringToFront();viewport.ResumeLayout(true);ScrollCards(0);
 }
 static string ServerLabel(D a){string code=a.S("server").Trim().ToUpperInvariant();return code==""?"Unknown":code;}
 void RefreshServers(){
 serverNames=Data.Accounts.Select(ServerLabel).Distinct().OrderBy(x=>x).ToArray();
 if(!serverNames.Contains(serverFilter.Text))serverFilter.Text="All servers";
 }
 void SelectServer(string name){
 if(serverFilter.Text==name)return;
 serverFilter.Text=name;ScrollCards(0);DrawCards();
 }
 sealed class ServerMenuRenderer:ToolStripProfessionalRenderer{
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){
 using(var brush=new SolidBrush(e.Item.Selected?blue:e.Item.BackColor))e.Graphics.FillRectangle(brush,new Rectangle(Point.Empty,e.Item.Size));
 }
 }
 void OpenServerMenu(){
 var menu=new ContextMenuStrip{Renderer=new ServerMenuRenderer(),ShowImageMargin=false,BackColor=panel,ForeColor=ink,Font=serverFilter.Font};
 foreach(var label in new[]{"All servers"}.Concat(serverNames)){
 string name=label;
 var item=new ToolStripMenuItem(name){AutoSize=false,Size=new Size(128,30),BackColor=name==serverFilter.Text?blue:panel,ForeColor=ink};
 item.Click+=(o,e)=>SelectServer(name);
 menu.Items.Add(item);
 }
 menu.Closed+=(o,e)=>BeginInvoke(new Action(menu.Dispose));
 menu.Show(serverFilter,new Point(0,40));
 }
 void DrawCards(){
 if(alternate!=null){alternate.Dispose();alternate=null;}
 if(refreshing||cards.Width<200||status==null||IsDisposed)return;
 string k=Key;int scroll=-cards.Top;
 RefreshServers();
 var list=Data.Accounts.Where(a=>(serverFilter.Text=="All servers"||ServerLabel(a)==serverFilter.Text)&&(!favorite.Checked||a.B("favorite"))&&(group.SelectedIndex<1||a.S("category")==group.Text)&&(a.Title()+" "+a.S("category")+" "+a.S("login_id")).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0);
 Func<D,double> value=a=>a.Obj(k).Score();
 switch(sort.SelectedIndex){
 case 1:list=list.OrderBy(value);break;
 case 2:list=list.OrderByDescending(a=>a.Obj(k).N("wins")*1.0/Math.Max(1,a.Obj(k).N("wins")+a.Obj(k).N("losses")));break;
 case 3:list=list.OrderByDescending(a=>a.N("level"));break;
 case 4:list=list.OrderByDescending(a=>a.A("recent").FirstOrDefault().N("time"));break;
 case 6:list=list.OrderBy(a=>a.Obj(k).N("wins")*1.0/Math.Max(1,a.Obj(k).N("wins")+a.Obj(k).N("losses")));break;
 case 7:list=list.OrderBy(a=>a.N("level"));break;
 case 5:list=list.OrderBy(a=>a.Title());break;
 default:list=list.OrderByDescending(a=>a.Obj(k).Tier()).ThenByDescending(value);break;
 }
 var rows=shownRows=list.ToArray();long w=rows.Sum(a=>Math.Max(0,a.Obj(k).N("wins"))),l=rows.Sum(a=>Math.Max(0,a.Obj(k).N("losses")));
 summary.Text=rows.Length+" profiles     /     "+queue.Text+"      "+w+"W  "+l+"L     "+Stats.Rate(w,w+l)+" WR";
 var next=new List<Control>();
 int room=cards.Width-32,cols=Math.Max(1,room/(compact.Checked?250:278)),width=room/cols-14;
 foreach(var a in rows)next.Add(Card(a,width,k));
 if(rows.Length==0)next.Add(L(Data.Accounts.Count==0?"Add an account or import your previous profiles from Settings.":"No profiles match these filters.",0,0,720,92,muted,13));
 var old=cards.Controls.Cast<Control>().ToArray();
 cards.SuspendLayout();cards.Height=Math.Max(130,16+((rows.Length+cols-1)/cols)*(compact.Checked?252:296));cards.Controls.Clear();cards.Controls.AddRange(next.ToArray());
 cards.ResumeLayout(true);ScrollCards(scroll);
 foreach(var view in old)view.Dispose();
 }
 readonly Dictionary<string,Image> cardImages=new Dictionary<string,Image>();
 Image Art(D a,int w,int h){
 var source=a.Obj("profileArt").S("image");if(source=="")source=a.S("fallbackImage");
 if(!source.StartsWith("data:image/"))return null;
 var key=w+"x"+h+":"+source;
 Image hit;
 if(cardImages.TryGetValue(key,out hit))return (Image)hit.Clone();
 var result=ScaleArt(a,w,h);
 if(result!=null){
 if(cardImages.Count>=20){var oldest=cardImages.First();cardImages.Remove(oldest.Key);oldest.Value.Dispose();}
 cardImages[key]=(Image)result.Clone();
 }
 return result;
 }
 static Image ScaleArt(D a,int w,int h){
 var source=a.Obj("profileArt").S("image");if(source=="")source=a.S("fallbackImage");
 if(!source.StartsWith("data:image/"))return null;
 try{using(var input=new MemoryStream(Convert.FromBase64String(source.Substring(source.IndexOf(',')+1))))using(var img=Image.FromStream(input)){
 var canvas=new Bitmap(w,h);using(var g=Graphics.FromImage(canvas)){
 float ratio=Math.Max((float)w/img.Width,(float)h/img.Height);
 g.DrawImage(img,(w-img.Width*ratio)/2,(h-img.Height*ratio)*0.27f,img.Width*ratio,img.Height*ratio);
 using(var overlay=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,w,h),Color.FromArgb(110,6,13,22),Color.FromArgb(246,10,19,33),90f))g.FillRectangle(overlay,0,0,w,h);}
 return canvas;}}catch{return null;}
 }
 static System.Drawing.Drawing2D.GraphicsPath Curve(int w,int h,int radius){
 var path=new System.Drawing.Drawing2D.GraphicsPath();int d=radius*2;
 path.AddArc(0,0,d,d,180,90);path.AddArc(w-d,0,d,d,270,90);path.AddArc(w-d,h-d,d,d,0,90);path.AddArc(0,h-d,d,d,90,90);path.CloseFigure();return path;}
 static void Round(Control c,int radius){
 var b=c as SoftButton;if(b!=null){b.Radius=radius;return;}
 if(c is CheckBox)return;
 Corners(c,c,radius);
 }
 sealed class Tile:Panel{public Tile(){DoubleBuffered=true;}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);SetWindowTheme(Handle,"DarkMode_Explorer",null);}}
 static Image Landscape(int w,int h,Color tone,int seed){
 var image=new Bitmap(w,h);
 using(var g=Graphics.FromImage(image)){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var wash=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,w,h),Color.FromArgb(21,30,46),Color.FromArgb(12,21,34),90f))g.FillRectangle(wash,0,0,w,h);
 using(var tint=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,w,h),Color.FromArgb(0,tone),Color.FromArgb(105,tone),-34f))g.FillRectangle(tint,0,0,w,h);
 int x=w-73-(seed%3)*16;
 using(var moon=new SolidBrush(Color.FromArgb(117,tone)))g.FillEllipse(moon,x,38,38,38);
 for(int j=0;j<3;j++){
 var rand=new Random(seed*11+j);var pts=new List<Point>();pts.Add(new Point(0,h));
 for(int i=0;i<12;i++)pts.Add(new Point(i*w/11,105-i*4+j*22+rand.Next(-19,20)));
 pts.Add(new Point(w,h));
 using(var layer=new SolidBrush(Color.FromArgb(128+j*47,13,23,39)))g.FillPolygon(layer,pts.ToArray());}
 using(var shade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,w,h),Color.FromArgb(175,11,20,34),Color.Transparent,0f))g.FillRectangle(shade,0,0,w,h);
 }return image;}
 Panel Card(D a,int w,string key){
 var q=a.Obj(key);bool small=compact.Checked,live=League.Same(active,a.S("riot_id"));int h=small?238:282;
 var p=new Tile{Width=w,Height=h,BackColor=panel,Margin=new Padding(7),Cursor=Cursors.Hand};
 Round(p,CardRadius);
 var art=Art(a,w,h)??Landscape(w,h,Hue(q),a.Title().Length);p.BackgroundImage=art;p.Disposed+=(o,e)=>{if(art!=null)art.Dispose();};
 var accent=Hue(q);
 p.Paint+=(o,e)=>{
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(live?mint:C("3B475B"),2))using(var border=Curve(w-1,h-1,12))g.DrawPath(pen,border);
 var emblem=Badge(q.Tier());
 if(emblem!=null){g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
 float zoom=Math.Min(59f/emblem.Width,54f/emblem.Height);
 float bw=emblem.Width*zoom,bh=emblem.Height*zoom;
 g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;g.DrawImage(emblem,36-bw/2,33-bh/2,bw,bh);}
  };
 string tier=q.Tier()<1?(q==null?"Awaiting sync":"UNRANKED"):(q.S("rank_tier")+" "+q.S("rank_div")).Trim();
 string warning=Stats.Badge(a.Obj("penalty"));
 string other=key=="solo"?"flex":"solo",mode=key=="solo"?"Solo":"Flex",alt=key=="solo"?"Flex":"Solo";
 var secondary=a.Obj(other);long now=Data.Now;
 int days=Stats.Days(q,now),days2=Stats.Days(secondary,now);
 string record=q.N("wins",-1)<0?"":q.S("winrate")+" WR · "+q.N("wins")+"W "+q.N("losses")+"L";
 string stamp=SyncStamp(a.N("checkedAt"))+(PublicRanks.Note(a)==""?"":"   · OP.GG");
 string delta=Stats.Delta(a,key),lastGame=Data.When(a.A("recent").FirstOrDefault().N("time"));
 string hint=String.Join("\n",new[]{a.Title(),a.S("category"),a.S("note"),mode+" · "+q.Rank(),record,days<0?"":mode+" decay · ~"+days+" days",alt+" · "+secondary.Rank(),days2<0?"":alt+" decay · ~"+days2+" days","Last game · "+lastGame,"Last sync · "+stamp,a.S("missing")==""?"":"Missing · "+a.S("missing"),warning}.Where(t=>t!=""));
 var tip=new ToolTip{AutoPopDelay=12000};tip.SetToolTip(p,hint);p.Disposed+=(o,e)=>tip.Dispose();
 var edit=B("",w-45,13,30,()=>Edit(a));edit.Height=30;edit.AccessibleName="Edit "+a.Title();edit.BackColor=C("192638");
 ((SoftButton)edit).DrawIcon=g=>{g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(C("D3E1F7"),3.6f)){g.DrawLine(pen,11,19,19,11);g.DrawLine(pen,20,10,21,9);}
 using(var brush=new SolidBrush(C("D3E1F7")))g.FillPolygon(brush,new[]{new Point(8,22),new Point(9,19),new Point(11,21)});};
 tip.SetToolTip(edit,"Edit account");p.Controls.Add(edit);
 var star=B(a.B("favorite")?"★":"☆",w-76,13,28,()=>{a["favorite"]=!a.B("favorite");Data.Save();DrawCards();});star.Height=30;star.Font=Face(12);star.ForeColor=gold;star.BackColor=Color.Transparent;tip.SetToolTip(star,a.B("favorite")?"Remove favorite":"Add favorite");p.Controls.Add(star);
 using(var g=Graphics.FromImage(art)){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var shade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,w,h),Color.FromArgb(65,7,15,28),Color.FromArgb(201,12,22,38),90f))g.FillRectangle(shade,0,0,w,h);
 CardText(g,a.Title(),65,9,w-140,25,ink,small?10:11.5f,true);
 Chip(g,"Lvl "+a.N("level"),66,37,60,20,gold,C("403627"));
 CardText(g,a.S("server")+(live?"  LIVE":""),130,36,w-145,22,live?mint:muted,8.5f,true);
 int y=small?61:65;
 CardText(g,tier,14,y,w-86,28,q.Tier()<1?muted:accent,small?12:14,true);
 CardText(g,mode.ToUpperInvariant(),w-77,y,60,28,muted,8.5f,true,TextFormatFlags.Right);
 y+=small?29:34;
 int badgeW=Math.Min(76,(w-41)/3);
 Chip(g,q.Tier()<1?"— LP":q.N("lp")+" LP",16,y,badgeW,25,ink,C("27364B"));
 Chip(g,record==""?"— WR":q.S("winrate")+" WR",22+badgeW,y,badgeW,25,record==""?muted:mint,C("15393C"));
 int dx=28+badgeW*2;
 if(days>=0)DecayChip(g,days,dx,y,w-dx-16);
 else if(record!="")CardText(g,q.N("wins")+"W "+q.N("losses")+"L",dx-2,y,w-dx-11,25,muted,8.5f,true,TextFormatFlags.Right);
 y+=small?31:38;
 if(!small)using(var line=new Pen(Color.FromArgb(46,156,182,213)))g.DrawLine(line,17,y-6,w-17,y-6);
 int dw=days2<0?0:Math.Min(94,w/3);
 CardText(g,alt,14,y,37,25,muted,9,true);
 CardText(g,secondary.Rank(),50,y,w-63-dw,25,secondary.Tier()>0?Hue(secondary):muted,small?8:9,true);
 if(days2>=0)DecayChip(g,days2,w-dw-16,y,dw);
 if(!small){
 string detail=delta=="—"?"Last game · "+lastGame:delta+" today";
 CardText(g,warning!=""?warning:detail,14,167,w-28,21,warning!=""?red:muted,9,true);
 if(warning==""&&delta!="—"&&days>=0&&record!="")CardText(g,q.N("wins")+"W  "+q.N("losses")+"L",w/2,167,w/2-14,21,muted,9,false,TextFormatFlags.Right);
 }
 CardText(g,small&&warning!=""?warning:"Last sync · "+stamp,14,h-88,w-28,23,small&&warning!=""?red:a.S("missing")==""?muted:gold,8.5f,false);
 }
 EventHandler show=(o,e)=>{if(editing)Edit(a);else Details(a);};p.Click+=show;
 p.AccessibleName=hint.Replace("\n"," ");
 if(editing){p.Controls.Add(B("EDIT",15,h-56,w/2-20,()=>Edit(a),true));var del=B("DELETE",w/2+5,h-56,w/2-20,()=>{if(Confirm("Remove "+a.Title()+" from HexVault?")){if(pending==a){pending=null;attempt++;}Data.Accounts.Remove(a);Data.Save();RefreshGroups();}});del.BackColor=C("93364A");p.Controls.Add(del);return p;}
 var login=B(waitingForLogout==a?"Cancel switch":live?"Sync Data":"LOGIN",16,h-58,w-32,()=>{if(waitingForLogout==a)Login(a);else if(live)Sync(a,true);else Login(a);},true);
 if(live){login.Name="liveSync";PaintSync(login,true);}login.Height=42;Round(login,FieldRadius); p.Controls.Add(login);return p;
 }
}
}

