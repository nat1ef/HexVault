using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace RiftShelf {
partial class Shelf {
 void Dashboard(){
 using(var f=Dialog("Compare accounts",895,540)){
 var queueBox=Pick(new[]{"Solo / Duo","Flex"},queue.Text,20,20,162);
 var grid=new ListView{Left=20,Top=80,Width=855,Height=375,BackColor=bg,ForeColor=ink,BorderStyle=BorderStyle.None,FullRowSelect=true,View=View.Details,MultiSelect=false,HideSelection=false};
 string[] heads={"Profile","Rank","WR","Today","Peak observed","Last match"};
 int[] widths={175,160,63,82,160,180};for(int i=0;i<heads.Length;i++)grid.Columns.Add(heads[i],widths[i]);
 var totals=L("",208,14,663,40,mint,11,true);
 Action update=null;update=()=>{
 string k=queueBox.SelectedIndex==0?"solo":"flex";
 grid.Items.Clear();long w=0,l=0;
 foreach(var a in Data.Accounts.OrderByDescending(x=>x.Obj(k).Tier()).ThenByDescending(x=>x.Obj(k).Score())){
 var q=a.Obj(k);var peak=a.A(k+"History").OrderByDescending(x=>x.Score()).FirstOrDefault();
 w+=Math.Max(0,q.N("wins"));l+=Math.Max(0,q.N("losses"));
 var row=new ListViewItem(new[]{a.Title(),q.Rank(),q.S("winrate"),Stats.Delta(a,k),peak.Rank(),Data.When(a.A("recent").FirstOrDefault().N("time"))});
 row.Tag=a;row.ForeColor=q==null?muted:Hue(q);grid.Items.Add(row);
 }
 totals.Text=grid.Items.Count+" profiles    ·    "+w+"W  "+l+"L    ·    "+Stats.Rate(w,w+l)+" WR";
 };
 Action open=()=>{if(grid.SelectedItems.Count>0)Details((D)grid.SelectedItems[0].Tag);};
 grid.DoubleClick+=(o,e)=>open();queueBox.SelectedIndexChanged+=(o,e)=>update();update();
 f.Controls.AddRange(new Control[]{grid,queueBox,totals,L("Today uses the last known rank before midnight or the first observation today.",20,468,641,49,muted,9),B("View profile",703,476,171,open,true)});
 f.ShowDialog(this);}
 }
 static string RegionCode(string server){
 var keys="EUW1 EUN1 KR NA1 JP1 TR1 BR1 OC1 LA1 LA2 RU ME1 SG2 TW2 VN2".Split(' ');
 int i=Array.IndexOf(keys,server);return i<0?"":"euw eune kr na jp tr br oce lan las ru me sg tw vn".Split(' ')[i];}
 void Details(D a){
 using(var f=Dialog(a.Title(),878,635)){
 var header=L("",103,12,395,36,ink,16,true);
 var info=L("",103,66,735,24,muted,9);var result=L("",103,89,735,24,mint,9,true);
 var sync=B("Sync LCU",515,39,123,()=>{},true);
 var graphs=B("Graphs ↗",650,39,110,()=>Visit("https://www.leagueofgraphs.com/summoner/"+RegionCode(a.S("server"))+"/"+Uri.EscapeDataString(a.S("riot_id").Replace("#","-"))));
 graphs.Enabled=a.S("riot_id")!=""&&RegionCode(a.S("server"))!="";
 var mode=Pick(new[]{"Solo / Duo","Flex","Champions","Skins"},"Champions",22,126,180);
 var find=Box("",610,130,243);var count=L("",482,124,125,31,muted);
 var area=new Panel{Left=23,Top=170,Width=827,Height=447,BackColor=bg};
 var head=new Panel{BackColor=C("1D2938"),Width=878,Height=118};
 var avatar=L(a.Title().Length>0?a.Title().Substring(0,1).ToUpper():"?",22,24,64,64,ink,18,true);avatar.TextAlign=ContentAlignment.MiddleCenter;avatar.BackColor=C("7056ED");Round(avatar,32);
 head.Controls.AddRange(new Control[]{avatar,header,L(a.S("login_id"),103,44,380,22,muted),info,result,sync,graphs,B("Close",771,39,82,()=>f.Close())});
 f.Controls.AddRange(new Control[]{head,find,count,area});sync.BackColor=C("5144E8");
 var tabs=new Button[4];int left=22;
 foreach(int n in new[]{2,3,0,1}){int i=n;string title=new[]{"Solo / Duo","Flex","Champions ("+a.A("champions").Count()+")","Skins ("+a.A("skins").Count()+")"}[i];
 int width=new[]{105,65,155,113}[i];tabs[i]=B(title,left,125,width,()=>{find.Clear();mode.SelectedIndex=i;});left+=width+4;f.Controls.Add(tabs[i]);}
 f.Disposed+=(o,e)=>mode.Dispose();
 Action update=null;update=()=>{
 if(f.IsDisposed)return;
 tabs[2].Text="Champions ("+a.A("champions").Count()+")";tabs[3].Text="Skins ("+a.A("skins").Count()+")";for(int i=0;i<4;i++)tabs[i].BackColor=i==mode.SelectedIndex?blue:edge;header.Text=a.Title();info.Text="Level "+a.N("level")+"      BE "+a.N("blue_essence")+"      RP "+a.N("rp")+"      "+Stats.Badge(a.Obj("penalty"));
 result.Text=a.N("checkedAt")==0?"Awaiting sync":(a.S("missing")==""?"Synced":"Partial · "+a.S("missing"))+"    /    "+Data.When(a.N("checkedAt"));
 while(area.Controls.Count>0)area.Controls[0].Dispose();
 bool inventory=mode.SelectedIndex>=2;find.Visible=inventory;count.Text="";
 if(inventory){
 var list=new ListBox{Left=8,Top=8,Width=342,Height=430,BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.None,Font=Face(11)};
 var picture=new PictureBox{Left=364,Top=9,Width=451,Height=423,SizeMode=PictureBoxSizeMode.Zoom};
 picture.Disposed+=(o,e)=>{if(picture.Image!=null)picture.Image.Dispose();};
 bool skins=mode.SelectedIndex==3;Hint(find,skins?"Search skins...":"Search champions...");
 var rows=a.A(skins?"skins":"champions").Where(x=>x.S("name").IndexOf(find.Text,StringComparison.OrdinalIgnoreCase)>=0).OrderBy(x=>x.S("name")).ToList();
 if(rows.Count==0)area.Controls.Add(L(find.Text!=""?"No matching items.":"Sync LCU to load your inventory.",378,170,410,58,muted,12,true));list.Items.AddRange(rows.Select(x=>x.S("name")).ToArray());count.Text=rows.Count+" owned";
 list.SelectedIndexChanged+=async(o,e)=>{
 int i=list.SelectedIndex;if(i<0)return;
 var row=rows[i];long id=row.N("id"),c=skins?id/1000:id;
 var bytes=await Task.Run(()=>{var client=League.Connect();if(client==null)return null;
 var champ=client.Read("/lol-game-data/assets/v1/champions/"+c+".json");
 var skin=champ.A("skins").FirstOrDefault(x=>x.N("id")== (skins?id:c*1000));
 string asset=skin.S("splashPath");return asset.StartsWith("/lol-game-data/assets/",StringComparison.OrdinalIgnoreCase)?client.Call(asset):null;});
 if(picture.IsDisposed||list.SelectedIndex!=i)return;
 if(picture.Image!=null){picture.Image.Dispose();picture.Image=null;}
 try{using(var stream=new MemoryStream(bytes))using(var img=Image.FromStream(stream))picture.Image=new Bitmap(img);count.Text=rows.Count+" owned";}
 catch{count.Text="Preview unavailable · open League";}
 };
 area.Controls.AddRange(new Control[]{list,picture});return;
 }
 string key=mode.SelectedIndex==0?"solo":"flex";var q=a.Obj(key);
 var hist=a.A(key+"History").Where(x=>x.Score()>=0).ToArray();
 var best=hist.OrderByDescending(x=>x.Score()).FirstOrDefault();
 var chart=new Panel{Left=15,Top=89,Width=418,Height=149,BackColor=panel};
 chart.Paint+=(o,e)=>{
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 if(hist.Length<2){g.DrawString("Two ranked observations unlock the chart.",Font,Brushes.LightSteelBlue,13,60);return;}
 var scores=hist.Skip(Math.Max(0,hist.Length-80)).Select(x=>x.Score()).ToArray();
 int low=scores.Min(),span=Math.Max(1,scores.Max()-low);
 using(var pen=new Pen(mint,2)){
 var pts=scores.Select((v,i)=>new Point(12+i*392/(scores.Length-1),119-(v-low)*100/span)).ToArray();
 g.DrawLines(pen,pts);foreach(var pt in pts)g.FillEllipse(Brushes.Aquamarine,pt.X-2,pt.Y-2,4,4);}
 };
 area.Controls.AddRange(new Control[]{L(q.Rank(),16,8,407,38,Hue(q),15,true),L("Observed peak    "+best.Rank(),16,46,417,34,muted),chart});
 var goal=a.Obj(key+"Goal");
 var tier=Pick(Stats.Tiers,""+(goal==null?"UNRANKED":goal.S("rank_tier")),15,300,169);
 var div=Pick(new[]{"I","II","III","IV"},goal.S("rank_div"),192,300,76);
 var lp=Box(goal.N("lp").ToString(),280,300,80);
 area.Controls.AddRange(new Control[]{L("Season goal   ·   "+(goal==null?"None":goal.Rank()),15,253,425,35,ink,10,true),tier,div,lp,
 B("Save goal",15,354,128,()=>{int n;if(!int.TryParse(lp.Text,out n)||n<0||n>9999)return;
 if(tier.SelectedIndex==0)a.Remove(key+"Goal");else a[key+"Goal"]=new D{{"rank_tier",tier.Text},{"rank_div",tier.SelectedIndex>=8?"":div.Text},{"lp",n}};
 Data.Save();update();},true),
 L(goal!=null&&q.Score()>=0?Math.Max(0,goal.Score()-q.Score())+" LP to goal":"Unranked clears the goal",156,354,256,32,mint)});
 var games=a.A("recent").Where(x=>!x.B("remake")&&x.N("queue")== (key=="solo"?420:440)).Take(20).ToList();
 var wins=games.Count(x=>x.B("win"));var streak=games.TakeWhile(x=>x.B("win")==games[0].B("win")).Count();
 area.Controls.Add(L("Last "+games.Count+"   ·   "+Stats.Rate(wins,games.Count)+" WR   ·   "+(streak==0?"—":streak+(games[0].B("win")?"W":"L")),453,12,363,33,ink,12,true));
 area.Controls.Add(L("Champion      /      Games      /      WR      /      KDA",453,46,369,32,muted,9));
 var byChamp=new ListBox{Left=451,Top=89,Width=360,Height=328,Font=Face(10),BackColor=panel,ForeColor=ink,BorderStyle=BorderStyle.None};
 foreach(var c in games.GroupBy(x=>x.N("champ")).OrderByDescending(x=>x.Count()))byChamp.Items.Add(League.Champion(c.Key)+"     "+c.Count()+"     "+Stats.Rate(c.Count(x=>x.B("win")),c.Count())+"     "+(c.Sum(x=>x.N("k")+x.N("a"))/(double)Math.Max(1,c.Sum(x=>x.N("d")))).ToString("0.00"));
 area.Controls.Add(byChamp);
 };
 sync.Click+=async(o,e)=>{sync.Enabled=false;sync.Text="Syncing…";long before=a.N("checkedAt");Sync(a,true);
 while(syncing&&!f.IsDisposed)await Task.Delay(150);
 if(f.IsDisposed)return;
 update();bool retry=a.N("checkedAt")==before;
 sync.Text=retry?"Retry":a.S("missing")==""?"Synced":"Partial";sync.BackColor=retry?C("A23B55"):a.S("missing")==""?C("0F7965"):C("995C18");sync.Enabled=true;if(retry)result.Text=status.Text;};
 mode.SelectedIndexChanged+=(o,e)=>update();find.TextChanged+=(o,e)=>update();update();f.ShowDialog(this);}
 }
}
}


