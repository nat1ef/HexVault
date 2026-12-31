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
[assembly:System.Reflection.AssemblyVersion("3.0.0.0")]
[assembly:System.Reflection.AssemblyProduct("RiftShelf")]
namespace RiftShelf {
partial class Shelf:Form {
 const string Version="3.0.0";
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [System.Runtime.InteropServices.DllImport("shell32.dll")]static extern int SetCurrentProcessExplicitAppUserModelID(string app);
 static NotifyIcon tray; static Shelf window;
 static Icon logo;
 static void Alert(string msg){
 if(msg.Length==0)return;
 tray.ShowBalloonTip(9000,"RiftShelf · Decay estimate",msg.Length>235?msg.Substring(0,230)+"…":msg,ToolTipIcon.Warning);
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
 bool silent=args.Contains("--decay-check");
 bool first;
 using(var single=new Mutex(true,@"Local\RiftShelfNative2",out first)){
 if(!first){if(!silent)MessageBox.Show("RiftShelf is running. Double-click its system tray icon.");return 0;}
 try{
 SetProcessDPIAware();SetCurrentProcessExplicitAppUserModelID("RiftShelf.Desktop");
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 logo=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Data.Load();
 tray=new NotifyIcon{Icon=logo,Text="RiftShelf",Visible=true};
 if(silent){CheckDays();Thread.Sleep(4000);return 0;}
 if(!File.Exists(Data.FileName)&&Data.Legacy()!=null){
 var input=Data.Legacy();
 if(MessageBox.Show("Import your existing profiles, rank history and settings from "+input+"?\n\nPasswords will be re-protected for this Windows user. The originals will remain unchanged. Review game tools before enabling them.","RiftShelf · Import",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes){
 Data.Migrate(input);foreach(var k in new[]{"autoAccept","autoPick","autoBan"})Data.Pref[k]=false;Data.Save();
 MessageBox.Show(Data.Accounts.Count+" profiles imported. Check your accounts before removing any older software.");}
 }
 League.Locate();
 Application.ThreadException+=(sender,e)=>MessageBox.Show("Operation failed. Check your profile folder and client connection. "+e.Exception.GetType().Name);
 window=new Shelf();Application.Run(window);return 0;
 }catch(Exception e){if(!silent)MessageBox.Show("RiftShelf could not start or import. Keep your original data. "+e.GetType().Name,"RiftShelf");return 1;}
 finally{if(tray!=null)tray.Dispose();}
 }}
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 static readonly Color bg=C("0A0C10"),panel=C("141D2B"),edge=C("253750"),ink=C("EDF4FF"),muted=C("A3B4CF"),mint=C("61E4C4"),blue=C("1067EA"),red=C("FF9299"),gold=C("FAC77A");
 static Font Face(float size,bool bold=false){return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Point);}
 static Label L(string text,int x,int y,int w,int h,Color color,float size=10,bool bold=false){
 return new Label{Text=text,Left=x,Top=y,Width=w,Height=h,ForeColor=color,BackColor=Color.Transparent,Font=Face(size,bold),AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};}
 static Button B(string text,int x,int y,int w,Action run,bool primary=false){
 var b=new Button{Text=text,Left=x,Top=y,Width=w,Height=34,FlatStyle=FlatStyle.Flat,BackColor=primary?blue:edge,ForeColor=ink,Font=Face(9,true),Cursor=Cursors.Hand};
 Round(b,8);b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=primary?C("5685FF"):C("345075");b.Click+=(o,e)=>run();return b;}
 static TextBox Box(string text,int x,int y,int w,bool secret=false){return new TextBox{Text=text,Left=x,Top=y,Width=w,Font=Face(11),BorderStyle=BorderStyle.FixedSingle,ForeColor=ink,BackColor=bg,UseSystemPasswordChar=secret};}
 static ComboBox Pick(string[] items,string chosen,int x,int y,int w,bool edit=false){
 var c=new ComboBox{Left=x,Top=y,Width=w,Font=Face(10),DropDownStyle=edit?ComboBoxStyle.DropDown:ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=edge,ForeColor=ink,DropDownHeight=260};
 if(!edit){c.DrawMode=DrawMode.OwnerDrawFixed;c.ItemHeight=22;c.DrawItem+=(o,e)=>{if(e.Index<0||e.Index>=c.Items.Count)return;using(var fill=new SolidBrush((e.State&DrawItemState.Selected)!=0&&(e.State&DrawItemState.ComboBoxEdit)==0?blue:edge))e.Graphics.FillRectangle(fill,e.Bounds);TextRenderer.DrawText(e.Graphics,c.Items[e.Index].ToString(),c.Font,e.Bounds,ink,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis);};}
 c.Items.AddRange(items);if(edit){c.AutoCompleteMode=AutoCompleteMode.SuggestAppend;c.AutoCompleteSource=AutoCompleteSource.ListItems;c.Text=chosen;}
 else c.SelectedIndex=Math.Max(0,Array.IndexOf(items,chosen));return c;}
 static CheckBox Check(string text,bool val,int x,int y,int w){return new CheckBox{Left=x,Top=y,Width=w,Height=28,Checked=val,Text=text,ForeColor=ink,Font=Face(10)};}
 static Form Dialog(string title,int w,int h){
 return new Form{Text="RiftShelf   /   "+title,ClientSize=new Size(w,h),BackColor=panel,ForeColor=ink,Font=Face(10),Icon=logo,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,AutoScaleMode=AutoScaleMode.None,AutoScroll=true};}
 static bool Confirm(string msg){return MessageBox.Show(msg,"RiftShelf",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes;}
 static void Visit(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 FlowLayoutPanel cards=new FlowLayoutPanel{AutoScroll=true,BackColor=bg,Padding=new Padding(17,8,2,18)};
 Label status,connection,summary;
 TextBox search; ComboBox sort,group,queue; CheckBox favorite,compact;
 bool exiting,manual,checking,syncing,namesBusy;
 string active="",phase="",lastIdentity="",cachedID="";
 long nextSync,nextAlert,nextNames,lastLogin;int attempt;
 D pending;
 System.Windows.Forms.Timer timer=new System.Windows.Forms.Timer{Interval=2300};
 void Say(string msg){status.Text=msg;}
 void Restore(){Show();WindowState=FormWindowState.Normal;Activate();}
 Shelf(){
 Text="RiftShelf   /   Profiles";BackColor=bg;ForeColor=ink;Icon=logo;Font=Face(10);AutoScaleMode=AutoScaleMode.None;
 ClientSize=new Size(1050,800);MinimumSize=new Size(1010,600);StartPosition=FormStartPosition.CenterScreen;
 Controls.Add(L("RiftShelf",24,9,170,54,ink,20,true));
 Controls.Add(L("3.0",164,20,55,32,muted,9,true));
 var tools=new FlowLayoutPanel{Height=48,Width=605,Top=17,Left=ClientSize.Width-623,Anchor=AnchorStyles.Top|AnchorStyles.Right,WrapContents=false};
 tools.Controls.AddRange(new Control[]{B("Dashboard",0,0,110,Dashboard),B("Game tools",0,0,105,GameTools),B("Settings",0,0,94,Settings),B("Sync active",0,0,110,()=>Sync(null,true)),B("+  Add account",0,0,138,()=>Edit(null),true)});Controls.Add(tools);
 connection=L("Checking clients…",25,56,930,24,muted);Controls.Add(connection);
 summary=L("",25,78,955,26,muted,10,true);Controls.Add(summary);
 search=Box("",26,122,185);group=Pick(new[]{"All groups"},"All groups",224,122,140);queue=Pick(new[]{"Solo / Duo","Flex"},"Solo / Duo",375,122,116);
 sort=Pick(new[]{"Rank ↓","Rank ↑","Win rate","Level","Last played","A to Z"},"Rank ↓",503,122,140);
 favorite=Check("★ Favorites",false,658,121,132);compact=Check("Compact",Data.Pref.B("compact"),800,121,125);
 Controls.Add(L("Search Riot ID or group",26,101,180,22,muted,8));
 Controls.AddRange(new Control[]{search,group,queue,sort,favorite,compact});
 cards.SetBounds(0,158,ClientSize.Width,ClientSize.Height-201);cards.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;Controls.Add(cards);
 status=L("Sign in to League to refresh a profile.",24,ClientSize.Height-40,ClientSize.Width-48,36,mint);status.Anchor=AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right;Controls.Add(status);
 search.TextChanged+=(o,e)=>DrawCards();foreach(var c in new[]{group,sort,queue})c.SelectedIndexChanged+=(o,e)=>DrawCards();
 favorite.CheckedChanged+=(o,e)=>DrawCards();compact.CheckedChanged+=(o,e)=>{Data.Pref["compact"]=compact.Checked;Data.Save();DrawCards();};
 ResizeEnd+=(o,e)=>DrawCards();SizeChanged+=(o,e)=>{if(WindowState!=FormWindowState.Minimized)DrawCards();};
 tray.DoubleClick+=(o,e)=>Restore();tray.BalloonTipClicked+=(o,e)=>Restore();
 var menu=new ContextMenuStrip();menu.Items.Add("Open RiftShelf",null,(o,e)=>Restore());menu.Items.Add("Sync active account",null,(o,e)=>Sync(null,true));menu.Items.Add("Exit",null,(o,e)=>{exiting=true;Close();});tray.ContextMenuStrip=menu;
 FormClosing+=(o,e)=>{if(!exiting&&e.CloseReason==CloseReason.UserClosing&&Data.Pref.B("tray")){e.Cancel=true;Hide();}else{attempt++;timer.Stop();}};
 timer.Tick+=(o,e)=>Poll();Shown+=(o,e)=>{RefreshGroups();timer.Start();Poll();if(!Data.Pref.B("noUpdates"))Updates(false);};
 }
 void RefreshGroups(){
 string old=group.Text;group.Items.Clear();group.Items.Add("All groups");
 group.Items.AddRange(Data.Accounts.Select(a=>a.S("category")).Where(x=>x!="").Distinct().OrderBy(x=>x).ToArray());
 group.SelectedIndex=Math.Max(0,group.Items.IndexOf(old));DrawCards();
 }
 string Key{get{return queue.SelectedIndex==1?"flex":"solo";}}
 static Color Hue(D q){return C(new[]{"667890","B88D80","CF8D58","C8D6EA","F4CC77","5BD6C7","46E199","83BAFF","D399FF","FF7186","FFDE93"}[Math.Max(0,q.Tier())]);}
 void DrawCards(){
 if(cards.Width<200||status==null||IsDisposed)return;
 string k=Key;int scroll=-cards.AutoScrollPosition.Y;
 var list=Data.Accounts.Where(a=>(!favorite.Checked||a.B("favorite"))&&(group.SelectedIndex<1||a.S("category")==group.Text)&&(a.Title()+" "+a.S("category")+" "+a.S("login_id")).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)>=0);
 Func<D,double> value=a=>a.Obj(k).Score();
 switch(sort.SelectedIndex){
 case 1:list=list.OrderBy(value);break;
 case 2:list=list.OrderByDescending(a=>a.Obj(k).N("wins")*1.0/Math.Max(1,a.Obj(k).N("wins")+a.Obj(k).N("losses")));break;
 case 3:list=list.OrderByDescending(a=>a.N("level"));break;
 case 4:list=list.OrderByDescending(a=>a.A("recent").FirstOrDefault().N("time"));break;
 case 5:list=list.OrderBy(a=>a.Title());break;
 default:list=list.OrderByDescending(a=>a.Obj(k).Tier()).ThenByDescending(value);break;
 }
 var rows=list.ToArray();long w=rows.Sum(a=>Math.Max(0,a.Obj(k).N("wins"))),l=rows.Sum(a=>Math.Max(0,a.Obj(k).N("losses")));
 summary.Text=rows.Length+" profiles     /     "+queue.Text+"      "+w+"W  "+l+"L     "+Stats.Rate(w,w+l)+" WR";
 cards.SuspendLayout();cards.AutoScrollPosition=Point.Empty;
 while(cards.Controls.Count>0)cards.Controls[0].Dispose();
 int room=cards.ClientSize.Width-49,cols=Math.Max(1,room/(compact.Checked?250:298)),width=room/cols-14;
 foreach(var a in rows)cards.Controls.Add(Card(a,width,k));
 if(rows.Length==0)cards.Controls.Add(L(Data.Accounts.Count==0?"Add an account or import your previous profiles from Settings.":"No profiles match these filters.",0,0,720,92,muted,13));
 cards.ResumeLayout(true);cards.AutoScrollPosition=new Point(0,scroll);
 }
 static Image Art(D a,int w,int h){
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
 static void Round(Control c,int radius){using(var shape=Curve(c.Width,c.Height,radius))c.Region=new Region(shape);}
 sealed class Tile:Panel{public Tile(){DoubleBuffered=true;}}
 Panel Card(D a,int w,string key){
 var q=a.Obj(key);bool small=compact.Checked,live=League.Same(active,a.S("riot_id"));int h=small?202:282;
 var p=new Tile{Width=w,Height=h,BackColor=panel,Margin=new Padding(7),Cursor=Cursors.Hand};
 Round(p,12);
 var art=Art(a,w,h);p.BackgroundImage=art;p.Disposed+=(o,e)=>{if(art!=null)art.Dispose();};
 var accent=Hue(q);
 p.Paint+=(o,e)=>{
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(live?mint:C("3B475B"),2))using(var border=Curve(w-1,h-1,12))g.DrawPath(pen,border);
 using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(15,17,47,38),accent,C("242742"),90f)){
 g.FillPolygon(brush,new Point[]{new Point(15,19),new Point(31,27),new Point(38,17),new Point(45,27),new Point(61,19),new Point(54,39),new Point(38,53),new Point(22,39)});
 using(var line=new Pen(bg,2))g.DrawLines(line,new Point[]{new Point(20,25),new Point(38,44),new Point(56,25)});
 g.FillPolygon(Brushes.White,new Point[]{new Point(38,25),new Point(43,31),new Point(38,38),new Point(33,31)});}
 };
 p.Controls.Add(L(a.Title(),69,10,w-112,25,ink,12,true));
 p.Controls.Add(L("Lvl "+a.N("level"),70,35,69,20,gold,9,true));
 p.Controls.Add(L(a.S("server")+(live?"   LIVE":""),138,35,w-145,20,live?mint:muted,9));
 var star=B(a.B("favorite")?"★":"☆",w-38,10,28,()=>{a["favorite"]=!a.B("favorite");Data.Save();DrawCards();});star.ForeColor=gold;star.BackColor=Color.Transparent;p.Controls.Add(star);
 string tier=q.Tier()<1?(q==null?"Awaiting sync":"UNRANKED"):(q.S("rank_tier")+" "+q.S("rank_div")).Trim();
 p.Controls.Add(L(tier,15,58,w-28,28,accent,14,true));
 var lp=L(q.N("lp")+" LP",17,89,61,21,ink,9,true);lp.BackColor=C("263244");lp.TextAlign=ContentAlignment.MiddleCenter;p.Controls.Add(lp);
 string record=q.N("wins",-1)<0?"":q.S("winrate")+" WR · "+q.N("wins")+"W "+q.N("losses")+"L";
 p.Controls.Add(L(record,85,87,w-94,24,mint,9,true));
 string warning=Stats.Badge(a.Obj("penalty"));
 var edit=B("Edit",w-57,h-91,41,()=>Edit(a));edit.Height=25;Round(edit,6);p.Controls.Add(edit);
 if(!small){var stats=B("Stats",w-57,h-122,41,()=>Details(a));stats.Height=25;Round(stats,6);p.Controls.Add(stats);}
 var tip=new ToolTip();tip.SetToolTip(p,a.S("category")+"  "+a.S("note"));p.Disposed+=(o,e)=>tip.Dispose();
 if(!small){
 p.Controls.Add(L(Stats.Delta(a,key)+" today",15,112,w-25,20,muted,9));
 int y=133;
 foreach(string k in new[]{"solo","flex"}){var v=a.Obj(k);int days=Stats.Days(v,Data.Now);
 if(days>=0){p.Controls.Add(L((k=="solo"?"Solo":"Flex")+" decay · ~"+days+"d · "+Data.When(v.N("at")),15,y,w-79,20,days<=1?red:days<=7?gold:mint,9,true));y+=20;}}
 p.Controls.Add(L((key=="solo"?"Flex   ":"Solo   ")+a.Obj(key=="solo"?"flex":"solo").Rank(),15,y,w-80,20,ink,9));
 p.Controls.Add(L(warning!=""?warning:"Last game · "+Data.When(a.A("recent").FirstOrDefault().N("time")),15,y+20,w-79,21,warning!=""?red:ink,9,true));
 }else p.Controls.Add(L(warning!=""?warning:Stats.Delta(a,key)+" today",15,115,w-80,20,warning!=""?red:ink,9));
 EventHandler show=(o,e)=>Details(a);p.Click+=show;foreach(var lab in p.Controls.OfType<Label>()){lab.Click+=show;tip.SetToolTip(lab,(lab.Text+"  "+a.S("category")+"  "+a.S("note")).Trim());}
 var login=B(live?"Sync LCU":"LOGIN",16,h-58,w-32,()=>{if(live)Sync(a,true);else Login(a);},true);
 login.Height=42;Round(login,11);login.Paint+=(o,e)=>{
 using(var grad=new System.Drawing.Drawing2D.LinearGradientBrush(login.ClientRectangle,C("065BDC"),C("2D80F6"),0f)){
 if(!login.ClientRectangle.Contains(login.PointToClient(Cursor.Position)))e.Graphics.FillRectangle(grad,login.ClientRectangle);}
 TextRenderer.DrawText(e.Graphics,login.Text,login.Font,login.ClientRectangle,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);};
 p.Controls.Add(login);return p;
 }
}
}
