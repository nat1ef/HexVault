using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
namespace RiftShelf {
partial class Shelf {
 sealed class SoftPicker:ComboBox {
  protected override void WndProc(ref Message m){
   base.WndProc(ref m);
   if(IsDisposed||!IsHandleCreated||Width<30||Height<10)return;
   bool print=m.Msg==0x317||m.Msg==0x318;
   if(m.Msg!=15&&(!print||m.WParam==IntPtr.Zero))return;
   using(var g=print?Graphics.FromHdc(m.WParam):CreateGraphics()){
    var state=g.Save();
    using(var brush=new SolidBrush(BackColor))g.FillRectangle(brush,Width-18,0,18,Height);
    using(var outer=new Pen(Parent==null?panel:Parent.BackColor,3))g.DrawRectangle(outer,0,0,Width-1,Height-1);
    g.SmoothingMode=SmoothingMode.AntiAlias;
    using(var pen=new Pen(ContainsFocus?C("478CFF"):C("415572")))
    using(var path=Curve(Width-1,Height-1,5))g.DrawPath(pen,path);
    using(var line=new Pen(muted,1.6f))g.DrawLines(line,new[]{new Point(Width-15,Height/2-2),new Point(Width-11,Height/2+2),new Point(Width-7,Height/2-2)});
    g.Restore(state);
   }
  }
 }
 sealed class SoftButton:Button {
  public int Radius=8;
  public string Glyph;
  bool over,down;
  public SoftButton(){SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);}
  protected override void OnMouseEnter(EventArgs e){over=true;base.OnMouseEnter(e);Invalidate();}
  protected override void OnMouseLeave(EventArgs e){over=down=false;base.OnMouseLeave(e);Invalidate();}
  protected override void OnMouseDown(MouseEventArgs e){down=true;base.OnMouseDown(e);Invalidate();}
  protected override void OnMouseUp(MouseEventArgs e){down=false;base.OnMouseUp(e);Invalidate();}
  protected override void OnPaintBackground(PaintEventArgs e){
   if(Parent==null)return;
   var g=e.Graphics;var state=g.Save();
   g.TranslateTransform(-Left,-Top);
   var args=new PaintEventArgs(g,Bounds);
   InvokePaintBackground(Parent,args);InvokePaint(Parent,args);g.Restore(state);
  }
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
   var fill=BackColor;
   if(over&&Enabled)fill=down?C("184C99"):fill==blue?C("307EFC"):C("304663");
   if(fill.A!=0){
    using(var path=Curve(Width-1,Height-1,Math.Min(Radius,Math.Min(Width,Height)/2-1)))
    using(var brush=new LinearGradientBrush(ClientRectangle,fill==blue?C("085BDD"):fill,fill==blue?C("247DF7"):fill,0f))
    using(var pen=new Pen(Focused&&ShowFocusCues?mint:Color.FromArgb(26,255,255,255))){
     g.FillPath(brush,path);g.DrawPath(pen,path);
    }
   }
   var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis;
   if(Glyph!=null)using(var icon=new Font("Segoe MDL2 Assets",15,GraphicsUnit.Pixel))
    TextRenderer.DrawText(g,Glyph,icon,new Rectangle(8,0,24,Height),ForeColor,flags|TextFormatFlags.HorizontalCenter);
   TextRenderer.DrawText(g,Text.Replace("&&","&"),Font,Glyph==null?ClientRectangle:new Rectangle(35,0,Width-35,Height),Enabled?ForeColor:muted,flags|(Glyph==null?TextFormatFlags.HorizontalCenter:TextFormatFlags.Left));
  }
 }
 static void SmoothFields(Control root){
  foreach(Control c in root.Controls){
   var box=c as TextBox;
   if(box==null){if(c.HasChildren)SmoothFields(c);continue;}
   if(box.Multiline||box.BorderStyle==BorderStyle.None)continue;
   box.BorderStyle=BorderStyle.None;box.Left+=9;box.Top+=3;box.Width-=18;box.BackColor=C("101A29");
   box.Enter+=(o,e)=>root.Invalidate();box.Leave+=(o,e)=>root.Invalidate();
   root.Paint+=(o,e)=>{
    if(!box.Visible||box.IsDisposed)return;
    var g=e.Graphics;var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
    g.TranslateTransform(box.Left-9,box.Top-6);
    using(var path=Curve(box.Width+17,box.Height+11,7))
    using(var brush=new SolidBrush(box.BackColor))
    using(var pen=new Pen(box.Focused?C("438CFF"):C("39485D"))){g.FillPath(brush,path);g.DrawPath(pen,path);}
    g.Restore(state);
   };
  }
 }
 void Navigation(){
  var side=new Tile{Width=184,Height=ClientSize.Height,Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left,BackColor=C("111927")};
  Controls.Add(side);
  side.Controls.Add(new PictureBox{Image=(logo??SystemIcons.Application).ToBitmap(),Left=17,Top=21,Width=32,Height=32,SizeMode=PictureBoxSizeMode.Zoom});
  side.Controls.Add(L("RiftShelf",55,13,127,46,ink,16,true));
  string[] names={"Accounts","Dashboard","Game Automation","Settings"};
  string[] icons={"\uE716","\uE9D2","\uE7FC","\uE713"};
  Action[] actions={()=>{search.Clear();ScrollCards(0);},Dashboard,GameTools,Settings};
  for(int i=0;i<4;i++){
   var b=(SoftButton)B(names[i],10,80+i*49,164,actions[i]);
   b.Height=41;b.Glyph=icons[i];b.BackColor=i==0?C("193761"):Color.Transparent;b.ForeColor=i==0?C("82BCFF"):C("BBC9DF");
   side.Controls.Add(b);
  }
  var version=L("RiftShelf   "+Version,23,side.Height-41,144,26,muted,9);
  version.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;side.Controls.Add(version);
 }
}
}
