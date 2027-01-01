using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 static async void GalleryIcon(PictureBox box,D row,bool champion){
 await slots.WaitAsync();
 try{
 if(box.IsDisposed)return;
 var bmp=await Task.Run(()=>{
 var b=champion?Splash.Decode(Artwork(row.N("id"),false,false)):null;
 return b??(champion?null:Splash.Decode(Splash.Picture(League.Connect(),row,true)??Artwork(row.N("id"),true,false)));
 });
 if(box.IsDisposed){if(bmp!=null)bmp.Dispose();}else box.Image=bmp;
 }catch{}finally{slots.Release();}
 }
 static PictureBox Portrait(Control host,Rectangle bounds,D item,bool champion,Action click){
 var pic=new PictureBox{Bounds=bounds,BackColor=edge,SizeMode=PictureBoxSizeMode.Zoom,Cursor=Cursors.Hand};
 host.Controls.Add(pic);Round(pic,7);pic.Click+=(o,e)=>click();
 pic.Disposed+=(o,e)=>{if(pic.Image!=null)pic.Image.Dispose();};
 GalleryIcon(pic,item,champion);return pic;
 }
 async void Gallery(Form settings){
 var f=Dialog("Splash art",862,574);
 f.Controls.Add(L("Account background",22,10,530,38,ink,16,true));
 var searchHero=Box("",22,62,220);Hint(searchHero,"Search champions...");
 var list=new Tile{Left=20,Top=110,Width=226,Height=372,BackColor=panel};
 var preview=new Tile{Left=263,Top=60,Width=577,Height=290,BackColor=bg};
 var strip=new Tile{Left=263,Top=403,Width=577,Height=76,BackColor=panel};
 var name=L("Loading champions…",265,355,572,40,ink,12,true);
 var pageLabel=L("",77,511,110,38,muted,10,true);pageLabel.TextAlign=ContentAlignment.MiddleCenter;
 var apply=B("Apply background",658,510,182,()=>{},true);apply.Enabled=false;apply.Height=40;
 var reset=B("Reset",263,510,90,()=>{},false);reset.Height=40;
 var dim=Pick(new[]{"Bright","Balanced","Dark"},"Balanced",457,516,139);
 dim.SelectedIndex=Data.Pref.N("wallShade",100)<90?0:Data.Pref.N("wallShade",100)>120?2:1;
 f.Controls.AddRange(new Control[]{searchHero,list,preview,strip,name,pageLabel,apply,reset,dim,L("Shade",386,508,70,42,muted,10,true)});
 var prev=B("‹",22,513,48,()=>{});var next=B("›",194,513,48,()=>{});
 f.Controls.AddRange(new Control[]{prev,next});
 var tip=new ToolTip();
 Bitmap picture=null;D selected=null;int page=0,skinPage=0,heroToken=0,picToken=0;
 long heroId=0;D[] heroes=new D[0],skins=new D[0];
 Func<int> shade=()=>new[]{48,100,158}[dim.SelectedIndex];
 preview.Paint+=(o,e)=>{
 if(picture!=null)Cover(e.Graphics,picture,preview.ClientRectangle,shade());
 else using(var font=Face(12))TextRenderer.DrawText(e.Graphics,heroId==0?"Select a champion":"Splash art",font,preview.ClientRectangle,muted,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);
 };
 Round(preview,12);dim.SelectedIndexChanged+=(o,e)=>preview.Invalidate();
 f.Disposed+=(o,e)=>{tip.Dispose();if(picture!=null)picture.Dispose();};
 Action clear=()=>{picToken++;apply.Enabled=false;if(picture!=null)picture.Dispose();picture=null;preview.Invalidate();};
 Action render=null,tiles=null;
 Action<D> choose=async skin=>{
 clear();int token=picToken;selected=skin;
 name.Text=skin.S("name")+"   ·   Loading…";
 foreach(var tile in strip.Controls.OfType<Tile>())tile.BackColor=tile.Tag==skin?mint:edge;
 var img=await Task.Run(()=>{
 try{
 var api=League.Connect();
 var b=Splash.Picture(api,skin);
 return Splash.Decode(b??Artwork(skin.N("id"),true,true));
 }catch{return null;}
 });
 if(f.IsDisposed||token!=picToken){if(img!=null)img.Dispose();return;}
 picture=img;preview.Invalidate();apply.Enabled=img!=null;
 name.Text=skin.S("name")+(img==null?"  ·  Unavailable, click to retry":"");
 };
 tiles=()=>{
 strip.SuspendLayout();while(strip.Controls.Count>0)strip.Controls[0].Dispose();
 var left=B("‹",0,17,38,()=>{skinPage--;tiles();});left.Enabled=skinPage>0;
 var right=B("›",538,17,38,()=>{skinPage++;tiles();});right.Enabled=(skinPage+1)*6<skins.Length;
 strip.Controls.AddRange(new Control[]{left,right});
 int col=0;
 foreach(var skin in skins.Skip(6*skinPage).Take(6)){
 var slot=new Tile{Tag=skin,Left=49+81*col++,Top=0,Width=74,Height=74,BackColor=selected==skin?mint:edge};
 strip.Controls.Add(slot);Round(slot,9);
 var icon=Portrait(slot,new Rectangle(3,3,68,68),skin,false,()=>choose(skin));tip.SetToolTip(icon,skin.S("name"));
 }
 strip.ResumeLayout();
 };
 Action<D> select=async hero=>{
 int token=++heroToken;long id=heroId=hero.N("id");clear();selected=null;skinPage=0;skins=new D[0];tiles();render();
 name.Text="Loading "+hero.S("name")+"…";
 var info=await Task.Run(()=>Splash.Catalog(League.Connect(),id) as D);
 if(f.IsDisposed||token!=heroToken)return;
 skins=Splash.Skins(info).ToArray();
 if(skins.Length==0){name.Text="Skins unavailable. Select the champion to retry.";return;}
 var initial=skins.FirstOrDefault(x=>x.N("id")==Data.Pref.N("wallSkin"))??skins[0];
 skinPage=Array.IndexOf(skins,initial)/6;tiles();choose(initial);
 };
 Func<D[]> matches=()=>heroes.Where(h=>h.S("name").IndexOf(searchHero.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0||h.S("alias").IndexOf(searchHero.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).ToArray();
 render=()=>{
 list.SuspendLayout();while(list.Controls.Count>0)list.Controls[0].Dispose();
 var found=matches();int count=Math.Max(1,(found.Length+5)/6);page=Math.Max(0,Math.Min(page,count-1));prev.Enabled=page>0;next.Enabled=page+1<count;pageLabel.Text=(page+1)+" / "+count;
 int index=0;
 foreach(var hero in found.Skip(page*6).Take(6)){
 var row=new Tile{Left=2,Top=index++*62,Width=220,Height=55,BackColor=hero.N("id")==heroId?C("204269"):C("1C293B"),Cursor=Cursors.Hand};
 list.Controls.Add(row);Round(row,9);
 var label=L(hero.S("name"),61,3,151,49,ink,10,true);row.Controls.Add(label);
 row.Click+=(o,e)=>select(hero);label.Click+=(o,e)=>select(hero);
 Portrait(row,new Rectangle(7,6,43,43),hero,true,()=>select(hero));
 }
 if(found.Length==0)list.Controls.Add(L("No champions found",6,4,210,35,muted));
 list.ResumeLayout();
 };
 prev.Click+=(o,e)=>{page--;render();};next.Click+=(o,e)=>{page++;render();};
 searchHero.TextChanged+=(o,e)=>{page=0;render();};
 searchHero.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;var h=matches().FirstOrDefault();if(h!=null)select(h);}};
 Action<bool> save=use=>{
 try{StoreWall(use?selected.N("id"):0,use?selected.S("name"):"",shade(),use?picture:null);}
 catch{MessageBox.Show("Could not save this background.");return;}
 f.Close();if(!settings.IsDisposed){settings.Select();var button=settings.Controls.OfType<Button>().FirstOrDefault(x=>x.AccessibleName=="Splash art");if(button!=null)button.Text=use?"Change splash art":"Choose splash art";}
 };
 reset.Click+=(o,e)=>save(false);apply.Click+=(o,e)=>save(true);
 Present(f);searchHero.Focus();
 heroes=await Task.Run(()=>Data.Rows(Splash.Catalog(League.Connect(),0)).Where(x=>x.N("id")>0).OrderBy(x=>x.S("name")).ToArray());
 if(f.IsDisposed)return;
 if(heroes.Length==0){name.Text="Open League or reconnect, then reopen this gallery.";return;}
 if(searchHero.Text.Length>0){render();name.Text="Choose a champion";return;}
 var first=heroes.FirstOrDefault(x=>x.N("id")==Data.Pref.N("wallSkin")/1000)??heroes.FirstOrDefault(x=>x.S("alias")=="Ahri")??heroes[0];
 page=Array.IndexOf(heroes,first)/6;select(first);
 }
}
}