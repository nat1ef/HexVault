using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {partial class Shelf {
 internal static string SyncStamp(long t){
 return t<=0||t>253402300799999?"Never":DateTimeOffset.FromUnixTimeMilliseconds(t).LocalDateTime.ToString("dd.MM.yyyy HH:mm:ss",System.Globalization.CultureInfo.InvariantCulture);
 }
 static void CardText(Graphics g,string value,int x,int y,int w,int h,Color color,float size,bool bold,TextFormatFlags align=TextFormatFlags.Left){
 using(var font=Face(size,bold))TextRenderer.DrawText(g,value,font,new Rectangle(x,y,w,h),color,align|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);
 }
 static void Chip(Graphics g,string value,int x,int y,int w,int h,Color fg,Color fill){
 var state=g.Save();g.TranslateTransform(x,y);
 using(var path=Curve(w-1,h-1,5))using(var brush=new SolidBrush(fill))
 using(var line=new Pen(Color.FromArgb(42,fg))){g.FillPath(brush,path);g.DrawPath(line,path);}
 g.Restore(state);CardText(g,value,x,y,w,h,fg,8.5f,true,TextFormatFlags.HorizontalCenter);
 }
 static void DecayChip(Graphics g,int days,int x,int y,int w){
 Color color=days<=1?red:days<=7?gold:mint;
 Chip(g,"",x,y,w,25,color,C("132235"));
 using(var pen=new Pen(color,1.5f)){
 g.DrawLines(pen,new[]{new Point(x+8,y+8),new Point(x+13,y+13),new Point(x+16,y+10),new Point(x+22,y+16)});
 g.DrawLines(pen,new[]{new Point(x+17,y+16),new Point(x+22,y+16),new Point(x+22,y+11)});
 }
 CardText(g,"~"+days+(w<86?"d":days==1?" day":" days"),x+24,y,w-26,25,color,8.5f,true,TextFormatFlags.HorizontalCenter);
 }
 sealed class ClientPanel:Panel {
 public ClientPanel(){DoubleBuffered=true;}
 protected override void OnTextChanged(EventArgs e){base.OnTextChanged(e);Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var b=new SolidBrush(C("192537")))using(var outline=Curve(Width-1,Height-1,10))g.FillPath(b,outline);
 var states=Text.Split('\n');
 for(int i=0;i<2;i++){
 string name=i==0?"Riot":"League";
 string value=states.Length>i&&states[i].StartsWith(name)?states[i].Substring(name.Length).Trim():"Offline";
 int y=7+i*26;Color color=value=="Offline"?muted:i==0||value=="Connected"?mint:C("90BFFF");
 using(var dot=new SolidBrush(color))g.FillEllipse(dot,11,y+9,6,6);
 CardText(g,name,21,y,54,24,ink,9,true);
 CardText(g,value,72,y,Width-80,24,color,8.5f,false,TextFormatFlags.Right);
 }
 }
 }
 sealed class TrayColors:ProfessionalColorTable {
 public override Color ToolStripDropDownBackground{get{return panel;}}
 public override Color MenuItemSelected{get{return edge;}}
 public override Color MenuItemBorder{get{return edge;}}
 public override Color MenuBorder{get{return C("354661");}}
 public override Color ImageMarginGradientBegin{get{return panel;}}
 public override Color ImageMarginGradientMiddle{get{return panel;}}
 public override Color ImageMarginGradientEnd{get{return panel;}}
 public override Color CheckBackground{get{return blue;}}
 }
 ToolStripMenuItem TrayItem(ToolStrip owner,string title,Action action){
 var item=new ToolStripMenuItem(title){ForeColor=ink,BackColor=panel,Padding=new Padding(5,6,9,6)};
 if(action!=null)item.Click+=(o,e)=>action();
 owner.Items.Add(item);return item;
 }
 Action refreshTray;
 void SetupTrayMenu(){
 var menu=new ContextMenuStrip{Renderer=new ToolStripProfessionalRenderer(new TrayColors()),BackColor=panel,ForeColor=ink};
 TrayItem(menu,"Open HexVault",Restore);
 var accounts=TrayItem(menu,"Switch account",null);
 var automation=TrayItem(menu,"Game Automation",null);
 foreach(var item in new[]{accounts,automation}){item.DropDown.Renderer=menu.Renderer;item.DropDown.BackColor=panel;}
 Action configure=()=>{Restore();if(pages.Count==0)GameTools();else Say("Close this panel first.");};
 var keys=new[]{"autoAccept","autoPick","autoBan"};
 var toggles=new ToolStripMenuItem[3];
 for(int i=0;i<3;i++){
 int index=i;string key=keys[i];
 toggles[i]=TrayItem(automation.DropDown,new[]{"Auto Accept","Auto Pick","Auto Ban"}[i],()=>{
 bool enable=!Data.Pref.B(key);
 if(enable&&((index==1&&Data.Pref.S("pickChamp")=="")||(index==2&&Data.Pref.S("banChamp")==""&&Stats.Roles.All(r=>new[]{"","Default","Off"}.Contains(Data.Pref.Obj("roleBans").S(r)))))){configure();return;}
 Data.Pref[key]=enable;
 try{Data.Save();}catch{Data.Pref[key]=!enable;throw;}
 toggles[index].Checked=enable;
 Announce(toggles[index].Text+(enable?" enabled":" disabled"));
 });
 }
 automation.DropDownItems.Add(new ToolStripSeparator());
 TrayItem(automation.DropDown,"Configure roles…",configure);
 var sync=TrayItem(menu,"Sync active account",()=>{Restore();Sync(null,true);});
 menu.Items.Add(new ToolStripSeparator());
 TrayItem(menu,"Exit",()=>{exiting=true;Close();});
 refreshTray=()=>{
 bool free=pages.Count==0&&!logging&&!syncing&&pending==null;
 sync.Enabled=free&&active!="";
 automation.Enabled=pages.Count==0;
 for(int i=0;i<3;i++)toggles[i].Checked=Data.Pref.B(keys[i]);
 while(accounts.DropDownItems.Count>0){var old=accounts.DropDownItems[0];accounts.DropDownItems.RemoveAt(0);old.Dispose();}
 foreach(var a in Data.Accounts.OrderByDescending(x=>x.B("favorite")).ThenBy(x=>x.Title())){
 var target=a;bool current=active!=""&&League.Same(active,a.S("riot_id"));
 var entry=TrayItem(accounts.DropDown,a.Title().Replace("&","&&"),()=>{
 Restore();
 if(Data.Accounts.Contains(target)&&pages.Count==0&&(waitingForLogout==target||pending==null))Login(target);
 });
 entry.Checked=current;
 entry.Enabled=!current&&(waitingForLogout==target||free&&(active==""||CanSwitch(phase)));
 if(waitingForLogout==target)entry.Text="Cancel switch · "+entry.Text;
 }
 accounts.Enabled=accounts.DropDownItems.Count>0;
 };
 menu.Opening+=(o,e)=>refreshTray();
 tray.ContextMenuStrip=menu;
 Disposed+=(o,e)=>{tray.ContextMenuStrip=null;menu.Dispose();};
 }
}}
