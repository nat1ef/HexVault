using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Collections.Generic;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {
partial class Shelf {
 void Dashboard(){
 int index=0,mode=queue.SelectedIndex==1?1:0;
 int count=Data.Accounts.Count();
 var f=Dialog("Dashboard",868,264+Math.Max(1,Math.Min(5,count))*58);
 f.Controls.Add(L("Dashboard",23,10,345,43,ink,17,true));
 var content=new Tile{Left=22,Top=73,Width=824,Height=f.ClientSize.Height-86,BackColor=panel};
 f.Controls.Add(content);
 Action draw=null;
 var solo=B("Solo / Duo",608,15,111,()=>{mode=0;index=0;draw();});
 var flex=B("Flex",727,15,72,()=>{mode=1;index=0;draw();});
 f.Controls.AddRange(new Control[]{solo,flex});
 draw=()=>{
 content.SuspendLayout();
 while(content.Controls.Count>0)content.Controls[0].Dispose();
 solo.BackColor=mode==0?blue:edge;flex.BackColor=mode==1?blue:edge;
 string k=mode==0?"solo":"flex";
 var data=Data.Accounts.OrderByDescending(x=>x.Obj(k).Tier()).ThenByDescending(x=>x.Obj(k).Score()).ToArray();
 long wins=data.Sum(x=>Math.Max(0,x.Obj(k).N("wins"))),loss=data.Sum(x=>Math.Max(0,x.Obj(k).N("losses")));
 string[] values={count.ToString(),(wins+loss).ToString(),wins+"W   "+loss+"L",Stats.Rate(wins,wins+loss)};
 for(int i=0;i<4;i++){
 var tile=new Tile{Left=209*i,Width=197,Height=77,BackColor=C("20314A")};Round(tile,CardRadius);
 tile.Controls.Add(L(new[]{"Profiles","Games","Record","Win rate"}[i],15,7,168,22,muted,9,true));
 tile.Controls.Add(L(values[i],14,28,178,38,i==3?mint:ink,15,true));content.Controls.Add(tile);}
 int[] pos={10,195,373,445,534,684,823};
 for(int i=0;i<6;i++)content.Controls.Add(L(new[]{"Profile","Rank","WR","Today","Observed peak","Last match"}[i],pos[i],89,pos[i+1]-pos[i],25,muted,9,true));
 int j=0;
 foreach(var a in data.Skip(index).Take(5)){
 var q=a.Obj(k);var peak=a.A(k+"History").OrderByDescending(x=>x.Score()).FirstOrDefault();
 var row=new Tile{Top=120+58*j++,Width=823,Height=52,BackColor=C("111D2E"),Cursor=Cursors.Hand};Round(row,FieldRadius);
 string[] columns={a.Title(),q.Rank(),q.S("winrate"),Stats.Delta(a,k),peak.Rank(),Data.When(a.A("recent").FirstOrDefault().N("time"))};
 for(int i=0;i<6;i++){
 int left=pos[i]+(i==1?39:0);
 row.Controls.Add(L(columns[i],left,0,pos[i+1]-left-3,52,i==1?Hue(q):i>3?muted:ink,9,i<2));}
 row.Controls.Add(new PictureBox{Left=194,Top=7,Width=37,Height=37,Image=Badge(q.Tier()),SizeMode=PictureBoxSizeMode.Zoom});
 foreach(Control c in row.Controls)c.Click+=(o,e)=>Details(a);
 row.Click+=(o,e)=>Details(a);content.Controls.Add(row);}
 if(count==0)content.Controls.Add(L("Add an account to see ranked progress.",10,120,700,44,muted));
 int y=content.Height-40;
 content.Controls.Add(L(count>0?"Select a profile to view champion stats and match history.":"No profiles yet",8,y,520,34,muted,9));
 if(count>5){
 var prev=B("Previous",635,y,94,()=>{index-=5;draw();});prev.Enabled=index>0;
 var next=B("Next",739,y,84,()=>{index+=5;draw();});next.Enabled=index+5<count;
 content.Controls.AddRange(new Control[]{prev,next});}
 content.ResumeLayout(true);
 };
 draw();Present(f);
 }
 void Details(D a){
 {var f=Dialog(a.Title(),878,635);
 var header=L("",103,12,395,36,ink,16,true);
 var info=L("",103,66,402,23,muted,9);var result=L("",103,90,747,23,mint,9,true);
 var graphs=B("DPM.LOL ↗",650,39,110,()=>{});
 graphs.Enabled=Dpm.Url(a.S("riot_id"))!="";
 var tip=new ToolTip();f.Disposed+=(o,e)=>tip.Dispose();
 tip.SetToolTip(graphs,"Open DPM.LOL and check missing ranks using your public Riot ID");
 var sync=B("Sync Data",515,39,123,()=>{},true);
 var mode=Pick(new[]{"Solo / Duo","Flex","Champions","Skins"},"Champions",22,126,180);
 var find=Box("",610,130,243);var count=L("",482,124,125,31,muted);
 var area=new Tile{Left=23,Top=170,Width=827,Height=447,BackColor=bg};
 var head=new Tile{BackColor=C("1D2938"),Width=878,Height=118};
 var avatar=L(a.Title().Length>0?a.Title().Substring(0,1).ToUpper():"?",22,24,64,64,ink,18,true);avatar.TextAlign=ContentAlignment.MiddleCenter;avatar.BackColor=C("7056ED");Round(avatar,32);
 head.Controls.AddRange(new Control[]{avatar,header,L(a.S("server")+(a.S("category")==""?"":"    ·    "+a.S("category")),103,44,380,22,muted),info,result,sync,graphs,B("Close",771,39,82,()=>f.Close())});
 f.Controls.AddRange(new Control[]{head,find,count,area});Corners(head,f,DialogRadius);sync.BackColor=C("5144E8");
 var tabs=new Button[4];int left=22;
 foreach(int n in new[]{2,3,0,1}){int i=n;string title=new[]{"Solo / Duo","Flex","Champions ("+Owned(a,false).Length+")","Skins ("+Owned(a,true).Length+")"}[i];
 int width=new[]{105,65,155,113}[i];tabs[i]=B(title,left,125,width,()=>{find.Clear();mode.SelectedIndex=i;});left+=width+4;f.Controls.Add(tabs[i]);}
 f.Disposed+=(o,e)=>mode.Dispose();
 Action update=null;update=()=>{
 if(f.IsDisposed)return;
 tabs[2].Text="Champions ("+Owned(a,false).Length+")";tabs[3].Text="Skins ("+Owned(a,true).Length+")";for(int i=0;i<4;i++)tabs[i].BackColor=i==mode.SelectedIndex?blue:edge;header.Text=a.Title();info.Text="Level "+a.N("level")+"      BE "+a.N("blue_essence")+"      RP "+a.N("rp")+"      "+Stats.Badge(a.Obj("penalty"));
 result.ForeColor=a.S("missing")==""?mint:gold;
 result.Text=a.N("checkedAt")==0?"Awaiting sync":(a.S("missing")==""?"Synced":"Partial · "+a.S("missing"))+"    /    "+Data.When(a.N("checkedAt"));
 result.Text+=Dpm.Note(a);
 area.SuspendLayout();
 try{
 while(area.Controls.Count>0)area.Controls[0].Dispose();
 bool inventory=mode.SelectedIndex>=2;find.Visible=inventory;f.Invalidate(new Rectangle(605,120,255,48));count.Text="";
 if(inventory){area.BackColor=panel;
 bool skins=mode.SelectedIndex==3;Hint(find,skins?"Search skins...":"Search champions...");
 var rows=Owned(a,skins).Where(x=>x.S("name").IndexOf(find.Text.Trim(),StringComparison.OrdinalIgnoreCase)>=0).ToArray();
 Gallery(area,rows,skins,count,find);return;
  }
 string key=mode.SelectedIndex==0?"solo":"flex";var q=a.Obj(key);
 var hist=a.A(key+"History").Where(x=>x.Score()>=0).ToArray();
 var best=hist.OrderByDescending(x=>x.Score()).FirstOrDefault();
 var goal=a.Obj(key+"Goal");
 var games=a.A("recent").Where(x=>!x.B("remake")&&x.N("queue")== (key=="solo"?420:440)).Take(20).ToList();
 int wins=games.Count(x=>x.B("win"));
 var rank=new Tile{Left=0,Top=0,Width=386,Height=136,BackColor=C("19273A")};
 var plot=new Tile{Left=0,Top=146,Width=386,Height=182,BackColor=C("111D2D")};
 var target=new Tile{Left=0,Top=338,Width=386,Height=109,BackColor=C("142235")};
 var recent=new Tile{Left=397,Top=0,Width=430,Height=447,BackColor=C("111D2D")};
 area.BackColor=panel;area.Controls.AddRange(new Control[]{rank,plot,target,recent});
 foreach(var card in new[]{rank,plot,target,recent})Round(card,CardRadius);
 var badge=Badge(q.Tier());
 rank.Paint+=(o,e)=>{
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var wash=new System.Drawing.Drawing2D.LinearGradientBrush(rank.ClientRectangle,Color.FromArgb(49,Hue(q)),Color.FromArgb(0,Hue(q)),0f))using(var shape=Curve(rank.Width-1,rank.Height-1,CardRadius))g.FillPath(wash,shape);
 if(badge!=null){float scale=Math.Min(99f/badge.Width,91f/badge.Height);
 g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(badge,62-badge.Width*scale/2,67-badge.Height*scale/2,scale*badge.Width,scale*badge.Height);}
 };
 string division=q.Tier()<1?(q==null?"Awaiting sync":"Unranked"):System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(q.S("rank_tier").ToLowerInvariant())+" "+q.S("rank_div");
 rank.Controls.Add(L(key=="solo"?"RANKED SOLO / DUO":"RANKED FLEX",121,12,249,21,muted,8,true));
 rank.Controls.Add(L(division.Trim(),120,31,255,36,Hue(q),17,true));
 rank.Controls.Add(L(q.Tier()>0?q.N("lp")+" LP":"—",121,66,100,26,ink,12,true));
 rank.Controls.Add(L(Stats.Delta(a,key).Length<=1?"":Stats.Delta(a,key)+" today",221,67,156,24,mint,9,true));
 rank.Controls.Add(L(q.N("wins",-1)<0?"No season record":(q.N("wins")+q.N("losses"))+" games · "+q.N("wins")+"W "+q.N("losses")+"L · "+q.S("winrate")+" WR",121,98,253,23,ink,9));
 plot.Controls.Add(L("LP history",17,10,109,26,ink,11,true));
 var peak=L(best==null?"":"Peak   "+best.Rank(),127,12,241,24,muted,9);peak.TextAlign=ContentAlignment.MiddleRight;plot.Controls.Add(peak);
 var samples=hist.Skip(Math.Max(0,hist.Length-60)).ToArray();
 if(samples.Length<2){
 plot.Controls.Add(L(q.Tier()>0?"First rank recorded":"No ranked history yet",18,64,345,31,ink,13,true));
 plot.Controls.Add(L(q.Tier()>0?"Sync again after playing to see how your LP changed.":"Play a ranked match and sync this account.",18,99,356,42,muted,9));
 }else{
 var scores=samples.Select(v=>v.Score()).ToArray();
 int low=scores.Min(),span=Math.Max(1,scores.Max()-low),delta=scores.Last()-scores.First();
 Color trend=delta>=0?mint:red;
 plot.Controls.Add(L((delta>0?"+":"")+delta+" LP",18,145,100,26,trend,10,true));
 var caption=L("Last "+samples.Length+" snapshots",136,145,231,26,muted,9);caption.TextAlign=ContentAlignment.MiddleRight;plot.Controls.Add(caption);
 plot.Paint+=(o,e)=>{
 var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 var pts=scores.Select((v,i)=>new Point(19+i*346/(scores.Length-1),scores.Max()==low?94:132-(v-low)*77/span)).ToArray();
 using(var lines=new Pen(C("23354B")))foreach(int y in new[]{55,94,133})g.DrawLine(lines,18,y,368,y);
 using(var fill=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(18,47,350,94),Color.FromArgb(85,trend),Color.FromArgb(0,trend),90f))g.FillPolygon(fill,pts.Concat(new[]{new Point(365,141),new Point(19,141)}).ToArray());
 using(var pen=new Pen(trend,2.4f))g.DrawLines(pen,pts);
 using(var dot=new SolidBrush(trend))g.FillEllipse(dot,pts.Last().X-4,pts.Last().Y-4,8,8);
 };
 }
 target.Controls.Add(L("Season goal",17,10,205,27,ink,11,true));
 target.Controls.Add(L(goal==null?"Choose a target rank":goal.Rank(),17,39,249,28,goal==null?muted:Hue(goal),11,true));
 target.Controls.Add(L(goal!=null&&q.Score()>=0?(goal.Score()<=q.Score()?"Goal reached":(goal.Score()-q.Score())+" LP to go"):"Tracked separately for each queue",17,70,335,23,muted,9));
 target.Controls.Add(B(goal==null?"Set goal":"Edit goal",265,34,101,()=>{
 var editor=Dialog("Season goal",476,221);editor.Controls.Add(L("Season goal",20,8,350,28,ink,14,true));
 var tier=Pick(Stats.Tiers,goal==null?"GOLD":goal.S("rank_tier"),20,74,196);
 var div=Pick(new[]{"I","II","III","IV"},goal.S("rank_div"),228,74,95);
 var lp=Box(goal.N("lp").ToString(),335,74,116);
 Action adjust=()=>{div.Enabled=tier.SelectedIndex>0&&tier.SelectedIndex<8;lp.Enabled=tier.SelectedIndex>0;};tier.SelectedIndexChanged+=(o,e)=>adjust();adjust();
 var note=L("Choose Unranked to clear the goal.",20,111,439,25,muted,9);
 editor.Controls.AddRange(new Control[]{L("Tier",20,38,195,30,ink),L("Division",228,38,90,30,ink),L("LP",335,38,110,30,ink),tier,div,lp,note,
 B("Save goal",315,162,136,()=>{int n=0;if(tier.SelectedIndex!=0&&(!int.TryParse(lp.Text,out n)||n<0||n>(tier.SelectedIndex>=8?9999:99))){note.Text="Check LP for this tier.";note.ForeColor=red;return;}
 if(tier.SelectedIndex==0)a.Remove(key+"Goal");else a[key+"Goal"]=new D{{"rank_tier",tier.Text},{"rank_div",tier.SelectedIndex>=8?"":div.Text},{"lp",n}};
 Data.Save();editor.Close();update();},true)});Present(editor,true);
 }));
 recent.Controls.Add(L("Recent form",17,11,190,29,ink,12,true));
 var record=L(games.Count==0?"No games":wins+"W   "+(games.Count-wins)+"L     "+Stats.Rate(wins,games.Count)+" WR",199,11,212,29,ink,10,true);record.TextAlign=ContentAlignment.MiddleRight;recent.Controls.Add(record);
 int slot=0;
 foreach(var game in games){
 var chip=L(game.B("win")?"W":"L",14+slot*20,50,19,23,game.B("win")?mint:red,8,true);chip.BackColor=game.B("win")?C("15413F"):C("482738");chip.AutoEllipsis=false;chip.TextAlign=ContentAlignment.MiddleCenter;Round(chip,4);recent.Controls.Add(chip);slot++;
 }
 if(slot==0){
 recent.Controls.Add(L("No recent matches",30,147,365,45,ink,16,true));
 recent.Controls.Add(L("Sync this profile after playing a ranked match in this queue to see your champion stats.",31,198,353,66,muted,11));
 return;
 }
 int[] pos={18,182,251,330};int[] widths={159,60,74,65};
 for(int i=0;i<4;i++){var label=L(new[]{"CHAMPION","GAMES","WIN RATE","KDA"}[i],pos[i],86,widths[i],26,muted,8,true);if(i>0)label.TextAlign=ContentAlignment.MiddleCenter;recent.Controls.Add(label);}
 var table=new Tile{Left=0,Top=116,Width=430,Height=321,AutoScroll=true,BackColor=recent.BackColor};recent.Controls.Add(table);
 int line=0;int pitch=games.Select(x=>x.N("champ")).Distinct().Count()>6?46:49;
 foreach(var c in games.GroupBy(x=>x.N("champ")).OrderByDescending(x=>x.Count())){
 var row=new Tile{Top=line*pitch,Left=10,Width=398,Height=pitch-3,BackColor=line%2==0?C("19283C"):C("132135")};Round(row,FieldRadius);table.Controls.Add(row);line++;
 var portrait=Pic(32,32);portrait.Location=new Point(8,(row.Height-32)/2);Round(portrait,8);row.Controls.Add(portrait);FillArt(portrait,c.Key,false,false);
 int victories=c.Count(x=>x.B("win"));
 double ratio=c.Sum(x=>x.N("k")+x.N("a"))/(double)Math.Max(1,c.Sum(x=>x.N("d")));
 string name=League.Champion(c.Key);if(name.StartsWith("#"))name=a.A("champions").FirstOrDefault(x=>x.N("id")==c.Key).S("name");if(name=="")name="#"+c.Key;
 row.Controls.Add(L(name,49,0,124,row.Height,ink,9,true));
 var values=new[]{"",c.Count().ToString(),Stats.Rate(victories,c.Count()),ratio.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)};
 for(int i=1;i<4;i++){var label=L(values[i],pos[i]-10,0,widths[i],row.Height,i==2?(victories*2>=c.Count()?mint:red):ink,10,true);label.TextAlign=ContentAlignment.MiddleCenter;row.Controls.Add(label);}
 }

 }finally{area.ResumeLayout(true);}
 };
 graphs.Click+=async(o,e)=>{
 string id=a.S("riot_id");string url=Dpm.Url(id);if(url=="")return;
 Visit(url);
 if(!Dpm.Keys.Any(k=>Dpm.Need(a,k)))return;
 graphs.Enabled=false;result.Text="Checking DPM.LOL…";
 try{
 var ranks=await Task.Run(()=>Dpm.Fetch(id));
 if(!Data.Accounts.Contains(a)||!League.Same(id,a.S("riot_id")))return;
 bool changed=Dpm.Merge(a,ranks);
 if(changed){Data.Save();DrawCards();}
 if(!f.IsDisposed){update();if(!changed&&Dpm.Keys.Any(k=>Dpm.Need(a,k)))result.Text="No new rank available from DPM.LOL. Saved data kept.";}
 }catch{if(!f.IsDisposed)result.Text="Could not save DPM.LOL data.";}
 finally{if(!f.IsDisposed)graphs.Enabled=true;}
 };
 sync.Click+=async(o,e)=>{sync.Enabled=false;sync.Text="Syncing…";long before=a.N("checkedAt");Sync(a,true);
 while(syncing&&!f.IsDisposed)await Task.Delay(150);
 if(f.IsDisposed)return;
 update();bool retry=a.N("checkedAt")==before;
 sync.Text=retry?"Retry":a.S("missing")==""?"Synced":"Partial";sync.BackColor=retry?C("A23B55"):a.S("missing")==""?C("0F7965"):C("995C18");sync.Enabled=true;if(retry)result.Text=status.Text;};
 mode.SelectedIndexChanged+=(o,e)=>update();find.TextChanged+=(o,e)=>update();update();Present(f,true,true);}
 }
}
}
