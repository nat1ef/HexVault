using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Automation;
using System.Windows.Forms;
using D=System.Collections.Generic.Dictionary<string,object>;
namespace RiftShelf {
static class Riot {
 [DllImport("user32.dll")]static extern bool SetForegroundWindow(IntPtr h);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr h);
 [DllImport("user32.dll")]static extern bool ShowWindowAsync(IntPtr h,int cmd);
 internal static void Launch(){
 if(!File.Exists(League.Riot))throw new FileNotFoundException("Set RiotClientServices.exe in Settings.");
 using(var p=Process.Start(new ProcessStartInfo(League.Riot,"--launch-product=league_of_legends --launch-patchline=live"){UseShellExecute=false})){}
 }
 static IntPtr Handle(bool league){
 var paths=league?new[]{Path.Combine(Path.GetDirectoryName(League.Game),"LeagueClientUx.exe")}:new[]{@"RiotClientElectron\Riot Client.exe","RiotClientUx.exe",@"UX\RiotClientUx.exe"}.Select(x=>Path.Combine(Path.GetDirectoryName(League.Riot),x)).ToArray();
 foreach(var name in league?new[]{"LeagueClientUx"}:new[]{"Riot Client","RiotClientUx"})
 foreach(var p in Process.GetProcessesByName(name))using(p){
 try{if(p.MainWindowHandle!=IntPtr.Zero&&paths.Contains(p.MainModule.FileName,StringComparer.OrdinalIgnoreCase))return p.MainWindowHandle;}catch{}
 }
 return IntPtr.Zero;
 }
 static AutomationElement[] Items(AutomationElement root,ControlType type){
 return root.FindAll(TreeScope.Descendants,new PropertyCondition(AutomationElement.ControlTypeProperty,type)).Cast<AutomationElement>().Where(x=>!x.Current.IsOffscreen).ToArray();
 }
 internal static bool Fill(D a,Func<bool> valid){
 if(a.S("protected")==""||a.S("login_id")=="")return false;
 var until=DateTime.UtcNow.AddSeconds(45);
 while(valid()&&DateTime.UtcNow<until){
 Thread.Sleep(650);var h=Handle(false);if(h==IntPtr.Zero)continue;
 try{
 var inputs=Items(AutomationElement.FromHandle(h),ControlType.Edit).Where(x=>x.Current.IsEnabled&&x.Current.IsKeyboardFocusable).ToArray();
 if(inputs.Length!=2||inputs.Count(x=>x.Current.IsPassword)!=1)continue;
 var user=inputs.First(x=>!x.Current.IsPassword);var pass=inputs.First(x=>x.Current.IsPassword);
 if(IsIconic(h))ShowWindowAsync(h,9);
 SetForegroundWindow(h);Thread.Sleep(160);
 if(!valid()||GetForegroundWindow()!=h)return false;
 user.SetFocus();Thread.Sleep(120);
 if(!user.Current.HasKeyboardFocus||GetForegroundWindow()!=h)return false;
 ((ValuePattern)user.GetCurrentPattern(ValuePattern.Pattern)).SetValue(a.S("login_id"));
 pass.SetFocus();Thread.Sleep(180);
 if(!valid()||GetForegroundWindow()!=h||!pass.Current.HasKeyboardFocus||!pass.Current.IsPassword)return false;
 ((ValuePattern)pass.GetCurrentPattern(ValuePattern.Pattern)).SetValue(Data.Open(a.S("protected")));
 Thread.Sleep(250);
 if(!valid()||GetForegroundWindow()!=h||!pass.Current.HasKeyboardFocus)return false;
 SendKeys.SendWait("{ENTER}");return true;
 }catch(ElementNotAvailableException){continue;}catch{return false;}
 }return false;
 }
 internal static D Watch(bool allowPlay,out bool played){
 played=false;
 foreach(bool league in new[]{true,false}){
 if(league&&League.Game=="")continue;
 try{
 var h=Handle(league);if(h==IntPtr.Zero)continue;
 var root=AutomationElement.FromHandle(h);
 var text=Items(root,ControlType.Text).Select(x=>x.Current.Name).Where(x=>x!=null&&x.Length<900).ToArray();
 for(int i=0;i<text.Length;i++){
 var ban=Stats.Penalty(String.Join(" ",text.Skip(i).Take(3)));
 if(ban!=null)return ban;
 }
 if(league||!allowPlay||League.Running("LeagueClient")||League.Running("LeagueClientUx"))continue;
 bool onlyLeague=(text.Contains("League of Legends")||root.Current.Name=="League of Legends")&&!text.Any(x=>new[]{"VALORANT","Teamfight Tactics","Legends of Runeterra","League of Legends PBE"}.Contains(x,StringComparer.OrdinalIgnoreCase));
 var buttons=Items(root,ControlType.Button).Where(x=>x.Current.IsEnabled&&(new[]{"Play League of Legends","Launch League of Legends","Παίξε League of Legends"}.Contains(x.Current.Name,StringComparer.OrdinalIgnoreCase)||onlyLeague&&new[]{"Play","Παίξε","Παιξε"}.Contains(x.Current.Name,StringComparer.OrdinalIgnoreCase))).ToArray();
 if(buttons.Length==1){((InvokePattern)buttons[0].GetCurrentPattern(InvokePattern.Pattern)).Invoke();played=true;}
 }catch{}
 }
 return null;
 }
}
}
