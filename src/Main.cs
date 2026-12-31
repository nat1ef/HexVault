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
[assembly:System.Reflection.AssemblyVersion("1.0.17.0")]
[assembly:System.Reflection.AssemblyProduct("HexVault")]
namespace HexVault {
partial class Shelf:Form {
 const string Version="1.0.17";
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
 tray=new NotifyIcon{Icon=logo,Text="HexVault 1.0.17",Visible=true};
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
 if(cards.Top!=top)cards.Top=top;
 rail.Visible=Limit>0;rail.Invalidate();
 }
 void SetupViewport(){
 Disposed+=(o,e)=>{foreach(var image in cardImages.Values)image.Dispose();cardImages.Clear();};
 viewport.SetBounds(184,136,ClientSize.Width-184,ClientSize.Height-136);viewport.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;
 Controls.Add(viewport);viewport.Controls.Add(cards);viewport.Controls.Add(rail);rail.BringToFront();
 Action fit=()=>{rail.SetBounds(viewport.Width-14,4,12,Math.Max(1,viewport.Height-8));cards.Width=Math.Max(1,viewport.Width-14);ScrollCards(-cards.Top);};
 viewport.Resize+=(o,e)=>fit();fit();
 rail.Paint+=(o,e)=>{if(Limit==0)return;var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;g.TranslateTransform(3,ThumbTop);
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
 Label status,connection,summary;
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
 TextBox search; ComboBox sort,group,queue; CheckBox favorite,compact;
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
 Text="HexVault 1.0.17   /   Profiles";BackColor=bg;ForeColor=ink;Icon=logo;Font=Face(10);AutoScaleMode=AutoScaleMode.None;
 ClientSize=new Size(1210,790);MinimumSize=new Size(910,560);StartPosition=FormStartPosition.CenterScreen;
 Navigation();
 var top=new Tile{Left=184,Width=ClientSize.Width-184,Height=136,Anchor=AnchorStyles.Left|AnchorStyles.Right|AnchorStyles.Top,BackColor=bg};Controls.Add(top);
 top.Controls.Add(L("Accounts",22,11,245,46,ink,19,true));
 var add=B("+  Add Account",top.Width-178,18,154,()=>Edit(null),true);
 syncNow=B("Sync Data",top.Width-289,18,101,()=>Sync(null,true));
 add.Height=syncNow.Height=39;add.Anchor=syncNow.Anchor=AnchorStyles.Right|AnchorStyles.Top;
 playNow=B("Play League",top.Width-414,18,114,TryPlay);playNow.Anchor=syncNow.Anchor;playNow.Height=39;playNow.Visible=false;
 top.Controls.AddRange(new Control[]{add,syncNow,playNow});

 summary=L("",0,0,400,28,ink,10,true);
 var bar=new Panel{Left=25,Top=78,Width=376,Height=38,BackColor=C("202C38")};Round(bar,FieldRadius);top.Controls.Add(bar);
 bar.Paint+=(o,e)=>{var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var pen=new Pen(C("69B9FF"),2)){g.DrawEllipse(pen,15,10,12,12);g.DrawLine(pen,25,20,31,26);}};
 search=Box("",42,9,315);search.BackColor=bar.BackColor;search.BorderStyle=BorderStyle.None;bar.Controls.Add(search);Hint(search,"Search accounts...");
 var filters=new Panel{Left=ClientSize.Width-442,Top=121,Width=418,Height=224,BackColor=C("1B2635"),Anchor=AnchorStyles.Top|AnchorStyles.Right,Visible=false};Round(filters,CardRadius);Controls.Add(filters);filters.BringToFront();
 var filter=B("⇅  Sort && Filter",top.Width-266,76,145,()=>{filters.Visible=!filters.Visible;filters.BringToFront();});filter.Height=42;Round(filter,FieldRadius);filter.Anchor=AnchorStyles.Top|AnchorStyles.Right;top.Controls.Add(filter);
 Button editList=null;editList=B("Edit List",top.Width-111,76,87,()=>{editing=!editing;editList.Text=editing?"Done":"Edit List";filters.Hide();DrawCards();});editList.Height=42;Round(editList,FieldRadius);editList.Anchor=filter.Anchor;top.Controls.Add(editList);
 group=Pick(new[]{"All groups"},"All groups",17,98,185);queue=Pick(new[]{"Solo / Duo","Flex"},"Solo / Duo",217,98,180);
 sort=Pick(new[]{"Highest Rank First","Lowest Rank First","Highest Winrate First","Highest Level First","Last played","A to Z","Lowest Winrate First","Lowest Level First"},"Highest Rank First",17,53,380);
 favorite=Check("★ Favorites",false,17,139,145);compact=Check("Compact",Data.Pref.B("compact"),217,139,141);
 summary.Location=new Point(16,12);
 filters.Controls.AddRange(new Control[]{summary,group,queue,sort,favorite,compact,B("Done",296,176,102,()=>filters.Hide(),true)});
 SetupViewport();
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
 resizeDelay.Tick+=(o,e)=>{resizeDelay.Stop();DrawCards();};
 SizeChanged+=(o,e)=>{resizeDelay.Stop();if(WindowState!=FormWindowState.Minimized)resizeDelay.Start();};
 Disposed+=(o,e)=>resizeDelay.Dispose();
 tray.DoubleClick+=(o,e)=>Restore();tray.BalloonTipClicked+=(o,e)=>Restore();
 var menu=new ContextMenuStrip();menu.Items.Add("Open HexVault",null,(o,e)=>Restore());menu.Items.Add("Sync active account",null,(o,e)=>Sync(null,true));menu.Items.Add("Exit",null,(o,e)=>{exiting=true;Close();});tray.ContextMenuStrip=menu;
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
 group.SelectedIndex=Math.Max(0,group.Items.IndexOf(old));refreshing=false;DrawCards();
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
 void DrawCards(){
 if(alternate!=null){alternate.Dispose();alternate=null;}
 if(refreshing||cards.Width<200||status==null||IsDisposed)return;
 string k=Key;int scroll=-cards.Top;
 var list=Data.Accounts.Where(a=>(!favorite.Checked||a.B("favorite"))&&(group.SelectedIndex<1||a.S("category")==group.Text)&&(a.Title()+" "+a.S("category")+" "+a.S("login_id")).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0);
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
 var rows=list.ToArray();long w=rows.Sum(a=>Math.Max(0,a.Obj(k).N("wins"))),l=rows.Sum(a=>Math.Max(0,a.Obj(k).N("losses")));
 summary.Text=rows.Length+" profiles     /     "+queue.Text+"      "+w+"W  "+l+"L     "+Stats.Rate(w,w+l)+" WR";
 var next=new List<Control>();
 int room=cards.Width-32,cols=Math.Max(1,room/(compact.Checked?250:278)),width=room/cols-14;
 foreach(var a in rows)next.Add(Card(a,width,k));
 if(rows.Length==0)next.Add(L(Data.Accounts.Count==0?"Add an account or import your previous profiles from Settings.":"No profiles match these filters.",0,0,720,92,muted,13));
 var old=cards.Controls.Cast<Control>().ToArray();
 cards.SuspendLayout();cards.Height=Math.Max(130,16+((rows.Length+cols-1)/cols)*(compact.Checked?216:296));cards.Controls.Clear();cards.Controls.AddRange(next.ToArray());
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
 var q=a.Obj(key);bool small=compact.Checked,live=League.Same(active,a.S("riot_id"));int h=small?202:282;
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
 p.Controls.Add(L(a.Title(),69,10,w-112,25,ink,12,true));
 p.Controls.Add(L("Lvl "+a.N("level"),70,35,69,20,gold,9,true));
 p.Controls.Add(L(a.S("server")+(live?"   LIVE":""),138,35,w-145,20,live?mint:muted,9));
 var star=B(a.B("favorite")?"★":"☆",w-38,10,28,()=>{a["favorite"]=!a.B("favorite");Data.Save();DrawCards();});star.ForeColor=gold;star.BackColor=Color.Transparent;p.Controls.Add(star);
 string tier=q.Tier()<1?(q==null?"Awaiting sync":"UNRANKED"):(q.S("rank_tier")+" "+q.S("rank_div")).Trim();
 p.Controls.Add(L(tier,15,58,w-28,28,accent,14,true));
 var lp=L(q.N("lp")+" LP",17,89,61,21,ink,9,true);lp.BackColor=C("263244");lp.TextAlign=ContentAlignment.MiddleCenter;Round(lp,5);p.Controls.Add(lp);
 string record=q.N("wins",-1)<0?"":q.S("winrate")+" WR · "+q.N("wins")+"W "+q.N("losses")+"L";
 p.Controls.Add(L(record,85,87,w-94,24,mint,9,true));
 string warning=Stats.Badge(a.Obj("penalty"));


 var tip=new ToolTip();var hint=(a.S("category")+"  "+a.S("note")).Trim();if(hint.Length>0)tip.SetToolTip(p,hint);p.Disposed+=(o,e)=>tip.Dispose();
 if(!small){
 p.Controls.Add(L(Stats.Delta(a,key).Length<=1?"":Stats.Delta(a,key)+" today",15,112,w-25,20,muted,9));
 int y=133;
 foreach(string k in new[]{"solo","flex"}){var v=a.Obj(k);int days=Stats.Days(v,Data.Now);
 if(days>=0){p.Controls.Add(L((k=="solo"?"Solo":"Flex")+" decay · ~"+days+"d · "+Data.When(v.N("at")),15,y,w-32,20,days<=1?red:days<=7?gold:mint,9,true));y+=20;}}
 p.Controls.Add(L((key=="solo"?"Flex   ":"Solo   ")+a.Obj(key=="solo"?"flex":"solo").Rank(),15,y,w-32,20,ink,9));
 p.Controls.Add(L(warning!=""?warning:"Last game · "+Data.When(a.A("recent").FirstOrDefault().N("time")),15,y+20,w-32,21,warning!=""?red:ink,9,true));
 }else p.Controls.Add(L(warning!=""?warning:Stats.Delta(a,key).Length<=1?"":Stats.Delta(a,key)+" today",15,115,w-80,20,warning!=""?red:ink,9));
 EventHandler show=(o,e)=>{if(editing)Edit(a);else Details(a);};p.Click+=show;
 // Flatten static text once. Only interactive buttons need window handles.
 p.AccessibleName=a.Title()+" "+tier+" "+record+" "+warning;
 using(var surface=Graphics.FromImage(art)){
 foreach(var lab in p.Controls.OfType<Label>().ToArray()){
 var bounds=lab.Bounds;
 var flags=TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis;
 if(lab==lp){
 surface.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 surface.TranslateTransform(bounds.X,bounds.Y);
 using(var badgePath=Curve(bounds.Width,bounds.Height,5))
 using(var fill=new SolidBrush(lab.BackColor))surface.FillPath(fill,badgePath);
 surface.ResetTransform();flags|=TextFormatFlags.HorizontalCenter;
 }
 TextRenderer.DrawText(surface,lab.Text,lab.Font,bounds,lab.ForeColor,flags);
 lab.Dispose();
 }
 }
 if(editing){p.Controls.Add(B("EDIT",15,h-56,w/2-20,()=>Edit(a),true));var del=B("DELETE",w/2+5,h-56,w/2-20,()=>{if(Confirm("Remove "+a.Title()+" from HexVault?")){if(pending==a){pending=null;attempt++;}Data.Accounts.Remove(a);Data.Save();RefreshGroups();}});del.BackColor=C("93364A");p.Controls.Add(del);return p;}
 var login=B(waitingForLogout==a?"Cancel switch":live?"Sync Data":"LOGIN",16,h-58,w-32,()=>{if(waitingForLogout==a)Login(a);else if(live)Sync(a,true);else Login(a);},true);
 if(live){login.Name="liveSync";PaintSync(login,true);}login.Height=42;Round(login,FieldRadius); p.Controls.Add(login);return p;
 }
}
}
