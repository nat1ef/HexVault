using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 readonly Stack<Form> pages=new Stack<Form>();
 void Present(Form page,bool overlay=true,bool hasClose=false){
 Bitmap shade=null;
 if(overlay && pages.Count>0 && pages.Peek().Parent.BackgroundImage!=null){
 // Reuse the original backdrop. Never photograph a second dialog.
 shade=new Bitmap(pages.Peek().Parent.BackgroundImage);
 }else if(overlay&&ClientSize.Width>0&&ClientSize.Height>0){
 shade=new Bitmap(ClientSize.Width,ClientSize.Height);
 using(var snap=new Bitmap(Width,Height)){
 DrawToBitmap(snap,new Rectangle(0,0,Width,Height));
 var inset=PointToScreen(Point.Empty);
 using(var buf=Graphics.FromImage(shade))buf.DrawImageUnscaled(snap,Left-inset.X,Top-inset.Y);
 }
 using(var g=Graphics.FromImage(shade))using(var wash=new SolidBrush(Color.FromArgb(161,3,7,16)))g.FillRectangle(wash,0,0,shade.Width,shade.Height);
 }
 var old=Controls.Cast<Control>().Where(c=>c.Visible).ToArray();
 SuspendLayout();
 var host=new Tile{Bounds=ClientRectangle,Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right,BackColor=C("090F1B")};
 var nav=new Tile{Height=57,Dock=DockStyle.Top,BackColor=C("121D2E")};
 var body=new Tile{Dock=DockStyle.Fill,AutoScroll=true,BackColor=host.BackColor};
 if(shade!=null){body.BackgroundImage=shade;body.BackgroundImageLayout=ImageLayout.Stretch;body.Disposed+=(o,e)=>shade.Dispose();}
 var back=B("‹   Back",20,11,96,()=>page.Close());
 nav.Controls.Add(back);nav.Controls.Add(L(page.Text,136,9,694,37,ink,13,true));
 host.Controls.Add(body);
 if(!overlay)host.Controls.Add(nav);else nav.Dispose();
 var wanted=page.ClientSize;page.TopLevel=false;page.FormBorderStyle=FormBorderStyle.None;page.ClientSize=wanted;page.Dock=DockStyle.None;
 body.Controls.Add(page);Round(page,DialogRadius);SmoothFields(page);
 if(!hasClose){
 var close=B("×",page.Width-52,14,34,()=>page.Close());close.Font=Face(15);page.Controls.Add(close);close.BringToFront();}
 Action center=()=>{page.Location=new Point(Math.Max(0,(body.ClientSize.Width-page.Width)/2),Math.Max(0,(body.ClientSize.Height-page.Height)/2));};
 if(overlay){
 body.Paint+=(o,e)=>{
 var g=e.Graphics;var state=g.Save();
 g.SmoothingMode=SmoothingMode.AntiAlias;
 g.TranslateTransform(page.Left,page.Top);
 for(int i=12;i>=2;i-=2){
 using(var shadow=Curve(page.Width+i*2,page.Height+i*2,DialogRadius+i))
 using(var pen=new Pen(Color.FromArgb(65-i*4,0,3,10),2)){
 g.TranslateTransform(-i,3-i);g.DrawPath(pen,shadow);g.TranslateTransform(i,i-3);}
 }
 g.TranslateTransform(-1,-1);
 using(var outline=Curve(page.Width+1,page.Height+1,DialogRadius+1))
 using(var line=new Pen(C("536B89"),1.5f))g.DrawPath(line,outline);
 g.Restore(state);
 };
 page.LocationChanged+=(o,e)=>body.Invalidate();
 }
 body.Resize+=(o,e)=>center();page.SizeChanged+=(o,e)=>center();
 Controls.Add(host);host.BringToFront();pages.Push(page);
 page.FormClosed+=(o,e)=>{if(pages.Count>0&&pages.Peek()==page)pages.Pop();if(!Disposing&&!IsDisposed){SuspendLayout();foreach(var c in old)if(!c.IsDisposed)c.Visible=true;Controls.Remove(host);ResumeLayout(true);}if(!IsDisposed&&IsHandleCreated)BeginInvoke((Action)(()=>host.Dispose()));};
 page.StartPosition=FormStartPosition.Manual;center();page.Show();center();page.Select();page.BringToFront();
 if(overlay){body.Click+=(o,e)=>page.Close();}
 foreach(var c in old)c.Visible=false;ResumeLayout(true);center();
 }
 protected override bool ProcessCmdKey(ref Message msg,Keys keys){
 if(pages.Count==0&&(keys==Keys.PageDown||keys==Keys.PageUp)){ScrollCards(-cards.Top+(keys==Keys.PageDown?1:-1)*viewport.Height);return true;}
 if(keys==Keys.Escape&&pages.Count>0&&!(ContainsFocus&&ActiveControl is ComboBox&&((ComboBox)ActiveControl).DroppedDown)){pages.Peek().Close();return true;}
 return base.ProcessCmdKey(ref msg,keys);
 }
 static readonly Dictionary<int,Bitmap> badges=new Dictionary<int,Bitmap>();
 internal static Bitmap Badge(int tier){
 if(tier<1||tier>=Stats.Tiers.Length)return null;
 Bitmap bmp;if(badges.TryGetValue(tier,out bmp))return bmp;
 try{
 using(var original=new Bitmap(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ranks",Stats.Tiers[tier].ToLowerInvariant()+".png"))){
 using(var small=new Bitmap(original,160,160)){
 int x1=160,y1=160,x2=0,y2=0;
 for(int y=0;y<160;y++)for(int x=0;x<160;x++)if(small.GetPixel(x,y).A>18){x1=Math.Min(x1,x);x2=Math.Max(x2,x);y1=Math.Min(y1,y);y2=Math.Max(y2,y);}
 if(x2<=x1||y2<=y1)return null;
 int left=Math.Max(0,(x1-1)*original.Width/160),top=Math.Max(0,(y1-1)*original.Height/160);
 int right=Math.Min(original.Width,(x2+2)*original.Width/160),bottom=Math.Min(original.Height,(y2+2)*original.Height/160);
 bmp=original.Clone(Rectangle.FromLTRB(left,top,right,bottom),System.Drawing.Imaging.PixelFormat.Format32bppArgb);badges[tier]=bmp;return bmp;
 }}
 }catch{return null;}
 }
 internal static D[] Owned(D a,bool skins){
 return a.A(skins?"skins":"champions").Where(x=>x.N("id")>0&&(skins?x.N("id")/1000>0&&x.N("id")/1000<10000&&x.N("id")%1000!=0:x.N("id")<10000)&&!x.S("alias").StartsWith("Jade_",StringComparison.OrdinalIgnoreCase))
 .GroupBy(x=>x.N("id")).Select(g=>g.First()).OrderBy(x=>x.S("name"),StringComparer.OrdinalIgnoreCase).ToArray();
 }
 static readonly SemaphoreSlim slots=new SemaphoreSlim(4);
 static byte[] Artwork(long id,bool skin,bool large){
 long c=skin?id/1000:id;
 string folder=Path.Combine(Data.Dir,"Artwork"),file=Path.Combine(folder,(skin?"s":"c")+id+(large?"-big":"-tile")+".jpg");
 try{if(File.Exists(file)&&File.GetLastWriteTimeUtc(file)>DateTime.UtcNow.AddDays(-30))return File.ReadAllBytes(file);}catch{}
 byte[] raw=null;
 try{
 var client=League.Connect();
 if(client!=null){
 if(!skin&&!large)raw=client.Call("/lol-game-data/assets/v1/champion-icons/"+c+".png");
 else{
 var champ=client.Read("/lol-game-data/assets/v1/champions/"+c+".json");
 var entry=champ.A("skins").FirstOrDefault(x=>x.N("id")== (skin?id:c*1000));
 string asset=entry.S(large?"splashPath":"tilePath");
 if(asset.StartsWith("/lol-game-data/assets/",StringComparison.OrdinalIgnoreCase))raw=client.Call(asset);
 }}
 if(raw==null||raw.Length<100){
 var req=(HttpWebRequest)WebRequest.Create("https://cdn.communitydragon.org/latest/champion/"+c+"/"+(large?"splash-art":skin?"tile":"square")+(skin?"/skin/"+(id%1000):""));
 req.Timeout=6500;req.ReadWriteTimeout=6500;
 using(var response=req.GetResponse())using(var stream=response.GetResponseStream())using(var data=new MemoryStream()){
 byte[] buf=new byte[16384];int n;while((n=stream.Read(buf,0,buf.Length))>0){if(data.Length>8000000)return null;data.Write(buf,0,n);}raw=data.ToArray();}
 }
 using(var mem=new MemoryStream(raw))using(var img=Image.FromStream(mem))using(var result=new MemoryStream()){
 img.Save(result,System.Drawing.Imaging.ImageFormat.Jpeg);raw=result.ToArray();}
 try{Directory.CreateDirectory(folder);File.WriteAllBytes(file,raw);}catch{}return raw;
 }catch{return null;}
 }
 static async void FillArt(PictureBox box,long id,bool skin,bool large){
 await slots.WaitAsync();
 try{
 if(box.IsDisposed||box.Parent==null)return;
 var bytes=await Task.Run(()=>Artwork(id,skin,large));
 if(box.IsDisposed)return;
 if(bytes==null){if(large)box.Controls.Add(L("Artwork unavailable. Open League or reconnect and try again.",90,185,660,52,muted,12,true));return;}
 using(var stream=new MemoryStream(bytes))using(var pic=Image.FromStream(stream)){
 if(large||skin){box.Image=new Bitmap(pic);return;}
 // Champion squares have a baked-in frame. Crop inside it and fill the tile without distortion.
 float scale=Math.Min((float)pic.Width/box.Width,(float)pic.Height/box.Height)*0.88f;
 float w=box.Width*scale,h=box.Height*scale;
 var thumb=new Bitmap(box.Width,box.Height);
 using(var g=Graphics.FromImage(thumb)){
 g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 g.DrawImage(pic,new Rectangle(0,0,thumb.Width,thumb.Height),(pic.Width-w)/2,(pic.Height-h)/2,w,h,GraphicsUnit.Pixel);}
 box.Image=thumb;
 }
 }catch{}finally{slots.Release();}
 }
 static PictureBox Pic(int w,int h){
 var pic=new PictureBox{Width=w,Height=h,BackColor=C("17263B"),SizeMode=PictureBoxSizeMode.Zoom};
 pic.Disposed+=(o,e)=>{if(pic.Image!=null)pic.Image.Dispose();};
 return pic;
 }
 void Gallery(Panel area,D[] rows,bool skin,Label count,TextBox find){
 int page=0,cols=skin?5:7,size=cols*(skin?2:3);
 int total=Math.Max(1,(rows.Length+size-1)/size);
 count.Text=rows.Length+" owned";
 Action draw=null;draw=()=>{
 area.SuspendLayout();
 while(area.Controls.Count>0)area.Controls[0].Dispose();
 if(rows.Length==0)area.Controls.Add(L(find.Text!=""?"No matching items.":"Sync LCU to load your inventory.",240,168,470,60,muted,12,true));
 int index=0;
 foreach(var entry in rows.Skip(page*size).Take(size)){
 var item=entry;int w=skin?153:108,h=skin?190:124;
 var tile=new Tile{Left=10+(index%cols)*(skin?161:115),Top=8+index/cols*(skin?197:131),Width=w,Height=h,BackColor=C("23334A"),Cursor=Cursors.Hand};
 area.Controls.Add(tile);Round(tile,CardRadius);index++;
 var pic=Pic(w,skin?153:96);tile.Controls.Add(pic);Corners(pic,tile,CardRadius);
 var name=L(item.S("name"),2,pic.Height,w-4,h-pic.Height,ink,skin?8.5f:9,true);name.TextAlign=ContentAlignment.MiddleCenter;tile.Controls.Add(name);
 pic.Paint+=(o,e)=>{if(pic.Image==null)using(var initial=Face(18,true))TextRenderer.DrawText(e.Graphics,item.S("name").Substring(0,Math.Min(1,item.S("name").Length)),initial,pic.ClientRectangle,muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);};
 EventHandler preview=(o,e)=>{
 var detail=Dialog(item.S("name"),826,523);var wide=Pic(794,447);wide.Location=new Point(16,60);detail.Controls.Add(wide);Round(wide,10);detail.Controls.Add(L(item.S("name"),17,10,660,40,ink,14,true));detail.Controls.Add(B("‹   Back",704,13,106,()=>detail.Close()));Present(detail,true,true);FillArt(wide,item.N("id"),skin,true);};
 name.Click+=preview;pic.Click+=preview;tile.Click+=preview;
 FillArt(pic,item.N("id"),skin,false);
 }
 if(total<=1){area.ResumeLayout(true);return;}
 var prev=B("‹  Prev",10,406,98,()=>{page--;draw();});prev.Enabled=page>0;
 var next=B("Next  ›",719,406,98,()=>{page++;draw();});next.Enabled=page+1<total;
 var pos=L((page+1)+"  /  "+total,315,404,198,36,muted,10,true);pos.TextAlign=ContentAlignment.MiddleCenter;
 area.Controls.AddRange(new Control[]{prev,pos,next});area.ResumeLayout(true);
 };draw();
 }
}
}

