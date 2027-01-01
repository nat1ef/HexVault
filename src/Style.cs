using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
namespace HexVault {
partial class Shelf {
 const int FieldRadius=8, CardRadius=12, DialogRadius=16;
 // Match the corners of a child image to the container beneath it.
 static void Corners(Control child, Control frame, int radius){
  child.Paint+=(o,e)=>{
   var parent=frame.Parent;
   if(parent==null||frame.Width<2||frame.Height<2)return;
   var g=e.Graphics;var state=g.Save();
   try{
    if(child!=frame)g.TranslateTransform(-child.Left,-child.Top);
    g.SmoothingMode=SmoothingMode.AntiAlias;
    int r=Math.Min(radius,Math.Min(frame.Width,frame.Height)/2);
    using(var path=Curve(frame.Width-1,frame.Height-1,r)){
     path.AddRectangle(new Rectangle(-1,-1,frame.Width+2,frame.Height+2));
     if(parent is CardGrid&&parent.Parent!=null&&parent.Parent.BackgroundImage!=null){
      g.SetClip(path,CombineMode.Intersect);
      g.DrawImageUnscaled(parent.Parent.BackgroundImage,-frame.Left,-frame.Top-parent.Top);
     }else if(parent.BackgroundImage==null){
      using(var fill=new SolidBrush(parent.BackColor))g.FillPath(fill,path);
     }else using(var texture=new TextureBrush(parent.BackgroundImage)){
      texture.TranslateTransform(-frame.Left,-frame.Top);
      if(parent.BackgroundImageLayout==ImageLayout.Stretch)
       texture.ScaleTransform((float)parent.Width/parent.BackgroundImage.Width,(float)parent.Height/parent.BackgroundImage.Height);
      g.FillPath(texture,path);
     }
     if(frame is Form){
      g.TranslateTransform(.6f,.6f);
      using(var rim=Curve(frame.Width-2,frame.Height-2,r-1))
      using(var pen=new Pen(C("465B76"),1.3f))g.DrawPath(pen,rim);
     }
    }
   }finally{g.Restore(state);}
  };
 }
 sealed class SoftCheck:CheckBox {
  public SoftCheck(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);}
  protected override void OnCheckedChanged(EventArgs e){base.OnCheckedChanged(e);Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   e.Graphics.Clear(Parent==null?panel:Parent.BackColor);if(Appearance==Appearance.Button){base.OnPaint(e);return;}
   var g=e.Graphics;var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
   g.TranslateTransform(1,(Height-17)/2);
   using(var shape=Curve(16,16,5))
   using(var fill=new SolidBrush(Checked?blue:bg))
   using(var outline=new Pen(Focused?mint:Checked?blue:C("617795"))){
    g.FillPath(fill,shape);g.DrawPath(outline,shape);
   }
   if(Checked)using(var pen=new Pen(Color.White,2))g.DrawLines(pen,new[]{new Point(4,8),new Point(7,11),new Point(13,5)});
   g.Restore(state);
   TextRenderer.DrawText(g,Text,Font,new Rectangle(23,0,Width-23,Height),Enabled?ForeColor:muted,TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis);
  }
 }
 sealed class SoftPicker:ComboBox {
  protected override void WndProc(ref Message m){
   base.WndProc(ref m);
   if(IsDisposed||!IsHandleCreated||Width<30||Height<10)return;
   bool print=m.Msg==0x317||m.Msg==0x318;
   if(m.Msg!=15&&(!print||m.WParam==IntPtr.Zero))return;
   using(var g=print?Graphics.FromHdc(m.WParam):CreateGraphics()){
    var state=g.Save();
    using(var brush=new SolidBrush(BackColor))g.FillRectangle(brush,Width-21,0,21,Height);
    using(var outline=new Pen(BackColor,3))g.DrawRectangle(outline,0,0,Width-1,Height-1);
    g.SmoothingMode=SmoothingMode.AntiAlias;
    using(var pen=new Pen(ContainsFocus?C("478CFF"):C("415572")))
    using(var path=Curve(Width-1,Height-1,FieldRadius)){
     using(var outside=new SolidBrush(Parent==null?panel:Parent.BackColor)){
      using(var mask=(GraphicsPath)path.Clone()){mask.AddRectangle(new Rectangle(-2,-2,Width+4,Height+4));if(Parent!=null&&Parent.BackgroundImage!=null){using(var pattern=new TextureBrush(Parent.BackgroundImage)){pattern.TranslateTransform(-Left,-Top);g.FillPath(pattern,mask);}}else g.FillPath(outside,mask);}}
     g.DrawPath(pen,path);
    }
    using(var line=new Pen(muted,1.6f))g.DrawLines(line,new[]{new Point(Width-15,Height/2-2),new Point(Width-11,Height/2+2),new Point(Width-7,Height/2-2)});
    g.Restore(state);
   }
  }
 }
 sealed class SoftButton:Button {
  public Action<Graphics> DrawIcon;
  public int Radius=FieldRadius;
  public string Glyph;
  bool over,down;
  public SoftButton(){SetStyle(ControlStyles.SupportsTransparentBackColor|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);}
  protected override void OnMouseEnter(EventArgs e){over=true;base.OnMouseEnter(e);Invalidate();}
  protected override void OnMouseLeave(EventArgs e){over=down=false;base.OnMouseLeave(e);Invalidate();}
  protected override void OnMouseDown(MouseEventArgs e){down=true;base.OnMouseDown(e);Invalidate();}
  protected override void OnMouseUp(MouseEventArgs e){down=false;base.OnMouseUp(e);Invalidate();}
  protected override void OnPaintBackground(PaintEventArgs e){}
  void PaintSurface(PaintEventArgs e){
   if(Parent==null)return;
   var g=e.Graphics;var state=g.Save();
   g.Clear(Parent.BackColor);
   if(Parent.BackgroundImage!=null)g.DrawImageUnscaled(Parent.BackgroundImage,-Left,-Top);
   g.Restore(state);
  }
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;PaintSurface(e);g.SmoothingMode=SmoothingMode.AntiAlias;
   var fill=BackColor;
   if(over&&Enabled&&fill!=C("0F7965")&&fill!=C("995C18")&&fill!=C("A23B55"))fill=down?C("184C99"):fill==blue?C("307EFC"):C("304663");
   if(Text=="×"){
    float x=(Width-1)*.5f,y=(Height-1)*.5f;
    using(var stroke=new Pen(over?Color.White:ForeColor,1.6f)){g.DrawLine(stroke,x-4,y-4,x+4,y+4);g.DrawLine(stroke,x-4,y+4,x+4,y-4);}
    if(over||Focused&&ShowFocusCues)using(var line=new Pen(Color.FromArgb(110,ForeColor)))g.DrawEllipse(line,x-12,y-12,24,24);
    return;
   }
   if(fill.A!=0&&(Glyph==null||over||fill!=Parent.BackColor)){
    using(var path=Curve(Width-1,Height-1,Math.Min(Radius,Math.Min(Width,Height)/2-1)))
    using(var brush=new LinearGradientBrush(ClientRectangle,fill==blue?C("085BDD"):fill,fill==blue?C("247DF7"):fill,0f))
    using(var pen=new Pen(Focused&&ShowFocusCues?mint:Color.FromArgb(26,255,255,255))){
     g.FillPath(brush,path);g.DrawPath(pen,path);
    }
   }
   var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis;
   if(DrawIcon!=null){DrawIcon(g);return;}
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
   box.BorderStyle=BorderStyle.None;box.Left+=9;box.Top+=2;box.Width-=18;box.BackColor=C("101A29");
   box.VisibleChanged+=(o,e)=>{if(!root.IsDisposed)root.Invalidate();};box.Enter+=(o,e)=>root.Invalidate();box.Leave+=(o,e)=>root.Invalidate();
   root.Paint+=(o,e)=>{
    if(!box.Visible||box.IsDisposed)return;
    var g=e.Graphics;var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
    g.TranslateTransform(box.Left-9,box.Top-7);
    using(var path=Curve(box.Width+17,box.Height+13,FieldRadius))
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
  side.Controls.Add(L("HexVault",55,13,127,46,ink,16,true));
  string[] names={"Accounts","Dashboard","Game Automation","Settings"};
  string[] icons={"\uE716","\uE9D2","\uE7FC","\uE713"};
  Action[] actions={()=>{search.Clear();ScrollCards(0);},Dashboard,GameTools,Settings};
  for(int i=0;i<4;i++){
   var b=(SoftButton)B(names[i],10,80+i*49,164,actions[i]);
   b.Height=41;b.Glyph=icons[i];b.BackColor=i==0?C("193761"):side.BackColor;b.ForeColor=i==0?C("82BCFF"):C("BBC9DF");
   side.Controls.Add(b);
  }
  connection=new ClientPanel{Left=10,Top=side.Height-106,Width=164,Height=66,BackColor=side.BackColor,Anchor=AnchorStyles.Bottom|AnchorStyles.Left};connection.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;side.Controls.Add(connection);
  var version=L("v"+Version,18,side.Height-32,144,22,C("8596AD"),8.5f);
  version.TextAlign=ContentAlignment.MiddleCenter;version.Anchor=AnchorStyles.Bottom|AnchorStyles.Left;side.Controls.Add(version);
 }
}
}
