using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Threading;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace HexVault {partial class Shelf {
 static void Snapshot(Shelf s,string name){
 Application.DoEvents();
 using(var b=new Bitmap(s.Width,s.Height)){
 s.DrawToBitmap(b,new Rectangle(Point.Empty,s.Size));b.Save("docs/"+name+".png",System.Drawing.Imaging.ImageFormat.Png);}
 }
 static void WaitForArt(Shelf s){
 var stop=DateTime.UtcNow.AddSeconds(50);
 while(slots.CurrentCount!=4&&DateTime.UtcNow<stop){Application.DoEvents();Thread.Sleep(30);}
 Application.DoEvents();
 }
 [STAThread] public static int RunPreview(){
 Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 Directory.CreateDirectory("docs");Data.Dir=Path.GetFullPath("out/demo-cache");tray=new NotifyIcon();logo=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 int i=0;
 var champs="1 Annie,10 Kayle,103 Ahri,104 Graves,105 Fizz,11 Master Yi,113 Sejuani,114 Fiora,115 Ziggs,117 Lulu,119 Draven,12 Alistar,120 Hecarim,121 Kha’Zix,122 Darius,126 Jayce,127 Lissandra,13 Ryze,131 Diana,145 Kai’Sa,150 Gnar".Split(',');
 var skins="104002 Jailbreak Graves,120005 Elderwood Hecarim,122015 God-King Darius,131011 Diana • 011,131012 Diana • 012,164002 Coven Camille,23004 Demonblade Tryndamere,38001 Festival Kassadin,62003 Jade Dragon Wukong,75054 Nasus • 054".Split(',');
 Func<string,D> row=v=>new D{{"id",int.Parse(v.Split(' ')[0])},{"name",v.Substring(v.IndexOf(' ')+1)}};
 foreach(string n in new[]{"Sunrise#SKY","Riverbank#RVR","Bluejay#WING"}){
 Data.Accounts.Add(new D{{"id",n},{"riot_id",n},{"server","EUW1"},{"level",170-i*30},{"category",new[]{"Main","Practice","Competitive"}[i]},{"favorite",i==0},{"solo",new D{{"rank_tier",new[]{"MASTER","DIAMOND","EMERALD"}[i]},{"rank_div",i==0?"":"II"},{"lp",142-i*60},{"wins",65},{"losses",45},{"winrate","59%"},{"decay_days",10-i*7},{"at",Data.Now}}},{"checkedAt",Data.Now-i*3600000},{"flex",new D{{"at",Data.Now},{"decay_days",19},{"rank_tier",i==0?"DIAMOND":"PLATINUM"},{"rank_div","I"},{"lp",47}}},{"champions",champs.Select(row).ToArray()},{"skins",skins.Select(row).ToArray()}});i++;}
 Data.Pref["noUpdates"]=true;Data.Pref["roleBans"]=new D{{Stats.Roles[0],"Jax"},{Stats.Roles[3],"Twitch"},{Stats.Roles[1],"Off"}};Data.Pref["banChamp"]="Yasuo";
 using(var s=new Shelf()){
 System.Threading.Thread.CurrentThread.CurrentCulture=System.Globalization.CultureInfo.InvariantCulture;s.Opacity=0;s.ShowInTaskbar=false;s.FormBorderStyle=FormBorderStyle.None;s.MinimumSize=Size.Empty;s.ClientSize=new Size(1210,500);s.active="Sunrise#SKY";s.Show();s.timer.Stop();s.RefreshGroups();s.connection.Text=ClientStatus(true,s.active,"None");s.status.Text="Select a profile to view your inventory and match history.";Snapshot(s,"profiles");
 Data.Accounts[1]["server"]="EUN1";s.RefreshGroups();s.SelectServer("EUN1");
 if(s.shownRows.Length!=1||s.shownRows[0]!=Data.Accounts[1])throw new Exception("Server filtering");
 s.search.Text="Sunrise";if(s.shownRows.Length!=0)throw new Exception("Combined search");
 s.search.Clear();s.SelectServer("All servers");
 if(s.shownRows.Length!=3)throw new Exception("All servers");
 Data.Accounts[1]["server"]="EUW1";s.RefreshGroups();
 s.ClientSize=new Size(1210,735);
 Action<string> shot=key=>{if(s.pages.Count!=1||s.pages.Peek().TopLevel)throw new Exception("Navigation failed");Snapshot(s,key);s.pages.Peek().Close();Application.DoEvents();if(s.pages.Count!=0)throw new Exception("Back failed");};
 s.ClientSize=new Size(914,564);s.Settings();if(!((Panel)s.pages.Peek().Parent).AutoScroll)throw new Exception("Invalid scroll");s.pages.Peek().Close();Application.DoEvents();
 s.ClientSize=new Size(1210,735);s.DrawCards();s.Edit(null);shot("add-account");
 Data.Accounts[0]["protected"]=Data.Seal("fixture-only");
 s.refreshTray();s.refreshTray();
 var items=tray.ContextMenuStrip.Items;
 var choices=((ToolStripMenuItem)items[1]).DropDownItems;
 if(choices.Count!=Data.Accounts.Count||choices.Cast<ToolStripMenuItem>().Count(x=>x.Checked&&!x.Enabled)!=1||((ToolStripMenuItem)items[2]).DropDownItems.Count!=5)throw new Exception("Tray menu failed");
 s.cards.Controls.Cast<Control>().SelectMany(c=>c.Controls.OfType<Button>()).First(b=>b.AccessibleName=="Edit Sunrise#SKY").PerformClick();
 var edit=s.pages.Peek();
 var password=edit.Controls.OfType<TextBox>().Single(x=>x.UseSystemPasswordChar);
 if(password.TextLength!=0||!password.Controls.OfType<Label>().Any(x=>x.Visible&&x.Text.Length==8))throw new Exception("Saved password indicator");
 var view=edit.Controls.OfType<Button>().First(b=>b.Text=="View");
 view.PerformClick();
 if(!edit.Controls.OfType<TextBox>().Any(b=>b.Text=="fixture-only"&&!b.UseSystemPasswordChar))throw new Exception("View failed");
 view.PerformClick();
 if(edit.Controls.OfType<TextBox>().Any(b=>b.Text=="fixture-only"))throw new Exception("Hide failed");
 Data.Accounts[0].Remove("protected");
 var expand=edit.Controls.OfType<Button>().First(b=>b.Text=="More options");expand.PerformClick();
 var remove=edit.Controls.OfType<Button>().First(b=>b.Text=="Delete");
 if(edit.Controls.OfType<Panel>().Any(x=>x.Visible&&x.Bounds.IntersectsWith(remove.Bounds)))throw new Exception("Delete covered");
 if(edit.Height<500)throw new Exception("Options failed");expand.PerformClick();
 edit.Close();Application.DoEvents();
 var folder=Directory.CreateDirectory(Path.Combine(Data.Dir,"Splash")).FullName;
 File.WriteAllText(Path.Combine(folder,"0.json"),Data.Dump(champs.Select(row).ToArray()));
 File.WriteAllText(Path.Combine(folder,"12.json"),Data.Dump(new D{{"skins",new[]{new D{{"id",12000},{"name","Alistar"}}}}}));
 foreach(string size in new[]{"tile","big"})File.Copy(Path.Combine(Data.Dir,"Artwork","c12-"+size+".jpg"),Path.Combine(Data.Dir,"Artwork","s12000-"+size+".jpg"),true);
 Data.Pref["wallSkin"]=12000;
 s.Settings();var settings=s.pages.Peek();settings.Controls.OfType<Button>().First(x=>x.AccessibleName=="Splash art").PerformClick();
 var gallery=s.pages.Peek();var apply=gallery.Controls.OfType<Button>().First(x=>x.Text=="Apply background");
 var stopGallery=DateTime.UtcNow.AddSeconds(12);while(!apply.Enabled&&DateTime.UtcNow<stopGallery){Application.DoEvents();Thread.Sleep(20);}
 if(!apply.Enabled)throw new Exception("Gallery load");
 gallery.Controls.OfType<TextBox>().First().Text="Alistar";WaitForArt(s);Snapshot(s,"gallery");
 apply.PerformClick();Application.DoEvents();settings.Close();Application.DoEvents();s.LoadWallpaper();
 if(s.wallpaper==null||s.accountHeader.BackgroundImage==null)throw new Exception("Wallpaper persistence");
 Snapshot(s,"background");
 s.ClientSize=new Size(914,420);s.DrawCards();
 if(s.Limit<1)throw new Exception("Expected scroll range");
 s.ScrollCards(0);
 if(s.Limit<72)throw new Exception("Scroll fixture too short");
 Application.DoEvents();
 var filterBounds=s.serverFilter.Bounds;
 int invalidations=0;
 InvalidateEventHandler countInvalidations=(o,e)=>invalidations++;
 s.serverFilter.Invalidated+=countInvalidations;
 for(int cycle=0;cycle<30;cycle++){
 Application.DoEvents();
 if(!s.serverFilter.Visible||filterBounds!=s.serverFilter.Bounds)throw new Exception("Unstable server filter");
 s.WheelCards(-120);if(s.cards.Top!=-72)throw new Exception("Wheel response");
 s.WheelCards(120);if(s.cards.Top!=0)throw new Exception("Wheel reversal");
 }
 s.serverFilter.Invalidated-=countInvalidations;
 Console.WriteLine("Server filter invalidations during scroll: "+invalidations);
 for(int tick=0;tick<120;tick++)s.WheelCards(-1);
 if(s.cards.Top!=-72)throw new Exception("Precision wheel");
 s.ScrollCards(72);s.PaintWallpaper();Snapshot(s,"scroll-wall");var watch=System.Diagnostics.Stopwatch.StartNew();
 for(int flip=0;flip<10;flip++){s.compact.Checked=!s.compact.Checked;Application.DoEvents();if(s.cards.Top!=0)throw new Exception("Compact position");if(flip==0){watch.Stop();Snapshot(s,"compact");watch.Start();}}
 Console.WriteLine("Compact 10 flips ms "+watch.ElapsedMilliseconds);
 s.ScrollCards(10000);if(-s.cards.Top!=s.Limit)throw new Exception("Scroll boundary");
 s.StoreWall(0,"",100,null);if(s.wallpaper!=null||s.accountHeader.BackgroundImage!=null||s.viewport.BackgroundImage!=null)throw new Exception("Reset failed");
 s.ScrollCards(0);s.ClientSize=new Size(1210,735);s.DrawCards();
 for(int t=0;t<4;t++)Data.Accounts.Add(new D{{"id","Test"+t},{"riot_id","Test"+t+"#DEMO"}});
 s.Dashboard();
 var table=s.pages.Peek();
 Func<string,Button> pager=caption=>table.Controls.OfType<Tile>().SelectMany(tile=>tile.Controls.OfType<Button>()).First(b=>b.Text==caption);
 pager("Next").PerformClick();
 if(pager("Next").Enabled||!pager("Previous").Enabled)throw new Exception("Pagination failed");
 pager("Previous").PerformClick();table.Close();Application.DoEvents();
 while(Data.Accounts.Count>3)Data.Accounts.RemoveAt(3);
 s.DrawCards();s.GameTools();shot("game-tools");s.Settings();shot("settings");s.PrivacyPanel();shot("privacy");
 var main=Data.Accounts[0];
 main["checkedAt"]=Data.Now;main["blue_essence"]=4280;main["rp"]=350;main["soloHistory"]=new[]{41,62,47,63,82,69,85,105,90,110,128,112,127,142}.Select((lp,k)=>new D{{"rank_tier","MASTER"},{"lp",lp},{"at",Data.Now-(14-k)*3500000L}}).ToArray();
 main["recent"]=new[]{1,103,1,104,105,103,1,114,104,1,122,1}.Select((c,k)=>new D{{"time",Data.Now-(k+1)*3600000L},{"queue",420},{"champ",c},{"win",k%3!=1},{"k",4+k%6},{"a",5+k%5},{"d",2+k%4}}).ToArray();
 main["soloGoal"]=new D{{"rank_tier","MASTER"},{"lp",300}};
 s.Dashboard();
 var dash=s.pages.Peek();
 if(dash.VerticalScroll.Visible||dash.HorizontalScroll.Visible)throw new Exception("Dashboard clipped");
 dash.Controls.OfType<Button>().First(b=>b.Text=="Flex").PerformClick();
 dash.Controls.OfType<Button>().First(b=>b.Text=="Solo / Duo").PerformClick();
 shot("dashboard");
 s.Details(main);WaitForArt(s);Snapshot(s,"champions");
 var collection=s.pages.Peek();
 var thumb=collection.Controls.OfType<Panel>().SelectMany(a=>a.Controls.OfType<Tile>()).Where(t=>t.Controls.OfType<Label>().Any(l=>l.Text=="Alistar")).SelectMany(t=>t.Controls.OfType<PictureBox>()).First();
 typeof(Control).GetMethod("OnClick",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(thumb,new object[]{EventArgs.Empty});
 WaitForArt(s);Snapshot(s,"artwork");
 s.pages.Peek().Controls.OfType<Button>().First(b=>b.Text.Contains("Back")).PerformClick();
 Application.DoEvents();if(s.pages.Peek()!=collection||!collection.Visible)throw new Exception("Collection restore failed");

 s.pages.Peek().Controls.OfType<Button>().First(b=>b.Text.StartsWith("Skins")).PerformClick();WaitForArt(s);Snapshot(s,"skins");
 s.pages.Peek().Controls.OfType<Button>().First(b=>b.Text.StartsWith("Solo")).PerformClick();WaitForArt(s);Snapshot(s,"ranked");
 s.pages.Peek().Controls.OfType<Button>().First(b=>b.Text=="Flex").PerformClick();shot("empty");
 }
 tray.Dispose();return 0;
 }
 }
 class Demo{[STAThread]public static int Main(){try{return Shelf.RunPreview();}catch(Exception e){Console.WriteLine(e);return 1;}}}
}
