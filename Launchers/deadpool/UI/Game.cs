using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace Hub;
public partial class Home{
 const string fw="https://www.flawlesswidescreen.org/",legacyDx=@"Components\dxwrapper.dll",currentDx=@"Components\dxwrapper-1.10.dll",exe=@"Binaries\DP.exe",prefs=@"Saves\Toolkit.json",legacy="! Portable Save";
 static string root=Environment.CurrentDirectory;
 bool demo=Environment.GetEnvironmentVariable("SKYFORGER_UI_TEST")=="1";
 string[] pages={"Display","Mods","Controller","Saves","Dependencies","History","Game"};
 int page;List<List<Field>> rows=new();Dictionary<int,Action<string>> actions=new();
 bool busy;string msg="Ready";
 static readonly string[] corners={"Top left","Top right","Bottom right","Bottom left"};
 static readonly string[] samples={"Native","2×","4×","8×","16×"}; static int Quality(string v,int max){int i=Array.IndexOf(samples,v);return i>0&&i<=max?1<<i:0;} string dx=>opt.LegacyWrapper?legacyDx:currentDx;
 class Options{public string WideMode{get;set;}="Automatic";public bool LegacyWrapper{get;set;}public bool Hud{get;set;}=true;public int Fov{get;set;}=0;public int AimFov{get;set;}=0;public bool FwsFov{get;set;}=true;public int FwsFine{get;set;}=100;public string VSync{get;set;}="Game default";public bool Modern{get;set;}public string Corner{get;set;}="Top left";public string Filtering{get;set;}="Native"; public string Msaa{get;set;}="Native";public string Resolution{get;set;}="Game default";public string Mode{get;set;}="Game default";public string Frame{get;set;}="60 FPS";public bool Counter{get;set;} public bool Wide{get;set;}=true;public bool Quiet{get;set;}=true;public bool Skip{get;set;}public bool Fallback{get;set;}public int Speed{get;set;}=12;public int Dead{get;set;}=20;}
 Options opt=new();
 bool ValidDx()=>File.Exists(dx)&&Hash(dx)==(opt.LegacyWrapper?"EC42E51CBB4408518D6348706557B18EF50A87485C8BFA1839C895123FA3295F":"4C095BE9002097FCF96A8E79F13963AD7C79CD24DC8C105500072E7B75C3AB04");
 static string Hash(string p){using var s=File.OpenRead(p);return Convert.ToHexString(SHA256.HashData(s));}
 static string Wide()=>new[]{Path.Combine(root,"Flawless Widescreen"),Path.Combine(root,"Tools","Flawless Widescreen"),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)+@"\Flawless Widescreen",Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)+@"\Flawless Widescreen"}.Select(p=>Path.Combine(p,"FlawlessWidescreen.exe")).FirstOrDefault(File.Exists);
 static string WideVersion()=>Ver(Wide())=="1.0.0.15"?"1.0.15":Ver(Wide());
 static bool Plugin(){
 if(Wide() is not string app)return false;
 string folder=Path.GetDirectoryName(app);
 return new[]{@"Plugins\FWS_Plugins.fws",@"PluginCache\FWS_Plugins\Modules\Deadpool\Dependencies\Scripts\Deadpool.lua",
 @"PluginCache\FWS_Plugins\GlobalDependencies\Scripts\StandardBase.lua",@"PluginCache\FWS_Plugins\GlobalDependencies\Scripts\StandardTheme.lua"}.All(p=>File.Exists(Path.Combine(folder,p)));}
 sealed class WideSession:IDisposable{
 readonly string token=Guid.NewGuid().ToString("N");
 System.Threading.EventWaitHandle stop;
 Process manager;
 public async Task Start(){
 if(Process.GetProcessesByName("FlawlessWidescreen").Length!=0)return;
 stop=new(false,System.Threading.EventResetMode.ManualReset,@"Local\DPStop"+token);
 using var ready=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.ManualReset,@"Local\DPReady"+token);
 string host=Path.GetFullPath("Deadpool Toolkit Launcher.exe");
 if(FileVersionInfo.GetVersionInfo(host).FileMinorPart<2)host=Path.GetFullPath(@"LauncherUI\ToolkitUpdate.exe");
 manager=Process.Start(new ProcessStartInfo(host,"--widescreen "+token){UseShellExecute=true,Verb="runas",WorkingDirectory=root});
 for(int i=0;i<150;i++){if(ready.WaitOne(0))return;if(manager.HasExited)break;await Task.Delay(100);}
 throw new IOException("Flawless Widescreen did not start. Check the portable files or turn off Ultrawide fix.");}
 public void Dispose(){stop?.Set();stop?.Dispose();manager?.Dispose();}
 }
 static void OpenWide(){if(Wide() is string f){if(!Process.GetProcessesByName("FlawlessWidescreen").Any())Process.Start(new ProcessStartInfo(f){UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(f)});}else Browse(fw);}
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplaySettings(string n,int mode,IntPtr data);
 static (string size,int hz) Desktop(){
 var p=Marshal.AllocHGlobal(220);
 try{Marshal.Copy(new byte[220],0,p,220);Marshal.WriteInt16(p,68,220);
 if(!EnumDisplaySettings(null,-1,p))return ("",0);
 return ($"{Marshal.ReadInt32(p,172)} × {Marshal.ReadInt32(p,176)}",Marshal.ReadInt32(p,184));}
 finally{Marshal.FreeHGlobal(p);}}
 static string LocalBuild(){
 try{var id=File.ReadAllText(@"Binaries\steam_settings\build_id.txt").Trim();
 if(File.Exists(exe)&&uint.TryParse(id,out var n)&&n>0)return n.ToString();}catch(IOException){}catch(UnauthorizedAccessException){}
 return "Unknown";}
 static string[] Modes(){
 var list=new HashSet<(int x,int y)>{(1280,720),(1366,768),(1600,900),(1920,1080),(1920,1200),(2560,1080),(2560,1440),(3440,1440),(3840,1600),(3840,2160),(5120,1440),(5120,2160),(7680,2160)};
 var p=Marshal.AllocHGlobal(220);try{Marshal.Copy(new byte[220],0,p,220);Marshal.WriteInt16(p,68,220);for(int i=0;EnumDisplaySettings(null,i,p);i++)list.Add((Marshal.ReadInt32(p,172),Marshal.ReadInt32(p,176)));}finally{Marshal.FreeHGlobal(p);}
 return list.OrderBy(x=>x.x).ThenBy(x=>x.y).Select(x=>$"{x.x} × {x.y}").Prepend("Game default").ToArray();}
 static string[] modes=Modes();
 static int[] Size(string v){if(v=="Game default")return null;var m=Regex.Match(v,@"^\s*(\d{3,5})\s*[xX×]\s*(\d{3,5})\s*$");if(!m.Success)throw new IOException("Enter width × height.");var a=new[]{int.Parse(m.Groups[1].Value),int.Parse(m.Groups[2].Value)};if(a.Any(x=>x<240||x>16384))throw new IOException("Unsupported dimensions.");return a;}
 static bool Ultra(string v)=>Size(v) is int[] a&&a[0]>a[1]*1.9;
 Field Label(string t)=>new(0,"label",t,null,true,0,0,0,0);
 Field ControlFor(string kind,string t,Action<string> fn,string[] choices=null,int val=0,int lo=0,int hi=1,bool enabled=true){int i=actions.Count+1;actions[i]=fn;return new(i,kind,t,choices,enabled,lo,hi,1,val);}
 void Row(string title,string sub,params Field[] controls)=>rows.Add(new[]{Label(title),Label(sub)}.Concat(controls).ToList());
 void ActionRow(string title,string sub,string text,Action a,bool enabled=true)=>Row(title,sub,ControlFor("button",text,_=>a(),enabled:enabled));
 const string MsaaNotice="MSAA reset to Native to prevent a black screen.";
 bool ProtectDisplay(){
  if(opt.Msaa!="8×"||opt.Mode!="Borderless")return false;
  string resolution=opt.Resolution=="Game default"?Desktop().size:opt.Resolution;
  if(string.IsNullOrEmpty(resolution)||Size(resolution) is not [5120,2160])return false;
  opt.Msaa="Native";
  if(choices.TryGetValue("MSAA",out var box))box.SelectedIndex=0;
  return true;
 }
 void Edit(Action a){a();refreshFov?.Invoke();msg=ProtectDisplay()?MsaaNotice:"Unsaved changes";info.Text=msg;}
 void Switch(string title,string sub,bool v,Action<bool> apply,bool enabled=true){
 Row(title,sub,ControlFor("toggle","",value=>Edit(()=>apply(value=="1")),val:v?1:0,enabled:enabled));}
 void Choice(string name,string hint,string value,string[] items,Action<string> set,bool edit=false)=>Row(name,hint,ControlFor(edit?"edit":"drop",value,x=>Edit(()=>set(x)),items,Array.IndexOf(items,value)));
 void Range(string name,string hint,int n,int lo,int hi,Action<int> set)=>Row(name,hint,ControlFor("slider","",s=>Edit(()=>set(int.Parse(s))),val:n,lo:lo,hi:hi));
 static void DownloadWide()=>Browse(fw+"fws/flawlesswidescreen_x64.zip");
 static void Folder(string path){Directory.CreateDirectory(path);Process.Start(new ProcessStartInfo(Path.GetFullPath(path)){UseShellExecute=true});}
 void Build(){
 rows=new();actions.Clear();
 switch(page){
 case 0:
 var display=Desktop();
 if(display.hz>0)ActionRow("Match desktop",display.size+" / "+display.hz+" Hz • Borderless, up to 60 FPS. Keeps compatible quality settings.","Use preset",()=>{
 opt.Resolution=display.size;opt.Mode="Borderless";opt.Frame=display.hz<=30?"30 FPS":display.hz==59?"57 FPS":"60 FPS";
 painting=true;
 try{foreach(var pair in choices){string value=pair.Key switch{"Resolution"=>opt.Resolution,"Window mode"=>opt.Mode,"Frame rate limit"=>opt.Frame,_=>null};
 if(value!=null){pair.Value.SelectedItem=value;if(pair.Value.IsEditable)pair.Value.Text=value;}}}
 finally{painting=false;}refreshFov?.Invoke();msg=ProtectDisplay()?MsaaNotice:"Desktop preset applied / Unsaved changes";});
 Choice("Resolution","Choose a preset or type dimensions and press Enter.",opt.Resolution,modes,s=>{Size(s);opt.Resolution=s;},true);
 Switch("Ultrawide fix","Off uses stock FOV. Auto adjusts horizontal angles for your screen. Some scenes use 75°.",opt.Wide,x=>opt.Wide=x);
 Row("Exploration FOV  ·  Stock 65°","Horizontal degrees.",ControlFor("camera","",_=>{}));
 Row("Aiming FOV  ·  Stock 40°","Horizontal degrees.",ControlFor("camera","aim",_=>{}));
 Choice("Window mode","Borderless uses the bundled Direct3D wrapper.",opt.Mode,new[]{"Game default","Fullscreen","Windowed","Borderless"},s=>opt.Mode=s);
 Choice("Frame rate limit","60 FPS recommended. Higher rates can change game speed. Native removes the toolkit limit, but the game may still cap at 59 FPS.",opt.Frame,new[]{"Native","30 FPS","57 FPS","60 FPS"},s=>opt.Frame=s);
 Choice("Anisotropic filtering","DxWrapper / sharper textures at an angle.",opt.Filtering,samples,s=>opt.Filtering=s);
 Choice("MSAA","If gameplay goes black, choose Native. At 5120 × 2160 borderless, 8× resets to Native.",opt.Msaa,samples.Take(4).ToArray(),s=>opt.Msaa=s);
 Switch("Show FPS counter","Use the DxWrapper overlay during play.",opt.Counter,x=>opt.Counter=x);
 Switch("Silent launch","Use the game's -silent option for smoother frame pacing.",opt.Quiet,x=>opt.Quiet=x);
 Row("Ultrawide and 5K2K","Custom modes and 5120 × 2160 are experimental. High resolutions can affect textures and subtitles.");
 Row("In-game settings","Use Options for graphics quality, subtitles and audio. If the game overrides your resolution, select it there as well.");break;
 case 1:
 Switch("Skip startup logos","Reversibly hide the four studio logos. Story videos are untouched.",opt.Skip,x=>opt.Skip=x,KnownLogos());
 Choice("Ultrawide method","Automatic uses the built-in camera first. If it fails to load, Flawless takes over on the next launch.",opt.WideMode,new[]{"Automatic","Built-in FOV","Flawless Widescreen"},x=>opt.WideMode=x);
 Switch("Flawless FOV fix","Apply the Flawless camera correction when using its module.",opt.FwsFov,x=>opt.FwsFov=x);
 Row("Flawless fine adjustment","Module position from 0 to 200. 100 is neutral. For degrees use Display with Built-in FOV.",ControlFor("number","",s=>Edit(()=>opt.FwsFine=Math.Clamp(int.Parse(s),0,200)),val:opt.FwsFine,lo:0,hi:200));
 Switch("Flawless HUD fix","Experimental • Only for Flawless Widescreen. Disable if the HUD moves off screen.",opt.Hud,x=>opt.Hud=x);
 Choice("DxWrapper version","Try the previous release if a graphics override causes trouble.",opt.LegacyWrapper?"1.8.8600.25":"1.10.8800.25",new[]{"1.10.8800.25","1.8.8600.25"},x=>opt.LegacyWrapper=x=="1.8.8600.25");
 Choice("VSync override","Use Force off if the game runs too fast. Keep the 60 FPS cap enabled.",opt.VSync,new[]{"Game default","Force off","Force on"},x=>opt.VSync=x);
 Switch("Direct3D 9Ex","Experimental • Try for slow Alt + Tab switching. Turn off if overlays or MSAA misbehave.",opt.Modern,x=>opt.Modern=x);
 Choice("FPS counter position","Enable Show FPS counter in Display.",opt.Corner,corners,x=>opt.Corner=x);

 Row("Flawless Widescreen / HaYDeN",Plugin()?"Included in the full ZIP. Starts minimized and closes with the game when managed by the toolkit.":"See Dependencies for setup.");
 ActionRow("Compatibility notes","Return to Native if a scripted interaction stalls. Avoid stacking multiple frame limiters.","PCGamingWiki",()=>Browse("https://www.pcgamingwiki.com/wiki/Deadpool"));
 ActionRow("Ultrawide reference","Check supported aspect ratios and known cutscene limitations.","WSGF",()=>Browse("https://www.wsgf.org/dr/deadpool/en"));break;
 case 2:
 Row("Native Xbox input","Use the in-game button layout for combat. Connect before Play. Use Steam Input for unsupported controllers and turn off duplicate mappings.");
 Switch("Menu fallback","Left stick moves the mouse. A clicks, B sends Escape. Only while the game is focused. Leave off for native input.",opt.Fallback,x=>opt.Fallback=x);
 Range("Pointer speed","Pixels per input tick",opt.Speed,2,30,x=>opt.Speed=x);
 Range("Stick dead zone","Percentage of left stick travel",opt.Dead,5,50,x=>opt.Dead=x);
 Row("Live input","Move a stick or press a button to check the controller in the footer.");break;
 case 3:
 ActionRow("Portable saves",SaveSummary("Saves"),"Open saves",()=>Folder("Saves"));
 ActionRow("Create a snapshot","Includes progress and toolkit settings. A snapshot is also made before Play.","Back up",()=>{Backup();msg="Snapshot created";});
 ActionRow("Previous snapshots","Backups are kept outside the live save folder.","Open backups",()=>Folder("Backups"));
 ActionRow("Restore a snapshot","Choose a backup by date. A safety copy is made first. New files are kept.","Restore",()=>{},Latest()!=null);
 Row("Host protection","The game uses a temporary Documents junction. Your existing Documents folder is restored after exit. Leave the launcher open during play.");break;
 case 4:
 foreach(var d in Inventory().Skip(1)){bool ok=d.state=="Installed";ActionRow(d.name,string.Join(" / ",new[]{d.state,d.version,d.source}.Where(x=>x!="")),ok?"Installed":d.url==""?"Check files":d.name=="Deadpool plugin"?"Set up":"Download",()=>{if(d.name=="Deadpool plugin")OpenWide();else if(d.name=="Flawless Widescreen")DownloadWide();else Browse(d.url);},!ok&&d.url!=""&&d.state!="Unverified");}
 Row("Flawless Widescreen / HaYDeN","The full ZIP includes the app and Deadpool module. The built-in camera runs without them. If missing, Download opens the official ZIP. Extract it into the Flawless Widescreen folder, then refresh.");
 Row("Installation","Use Microsoft’s x86 packages for this 32-bit game. Finish setup and press Refresh. Restore missing game libraries from your own installation.");break;
 case 6:
 Row("Deadpool / PC",File.Exists(exe)?"Local build ID: "+LocalBuild()+" • Reported by installation metadata.":"Missing Binaries\\DP.exe");
 ActionRow("Game updates","Compare your build with the public Steam branch in Updates. Steam manages downloads for licensed installations.","Open Steam",()=>Process.Start(new ProcessStartInfo("steam://nav/games/details/224060"){UseShellExecute=true}));
 ActionRow("Build history","Review public releases and depot information for app 224060.","SteamDB",()=>Browse("https://steamdb.info/app/224060/depots/"));
 ActionRow("Game files","Open the portable installation folder.","Open folder",()=>Folder(root));
 Row("Built-in camera / SkyforgerPT",(!File.Exists(exe)?"Requires DP.exe":CameraSupported()?"Supported executable":"Use Flawless Widescreen for this executable")+" • "+LastCamera());
 Row("Launch checks",(ValidDx()?"DxWrapper verified":"Check DxWrapper")+" • "+(wrap.Any(File.Exists)?"Wrapper conflict in Binaries":"Wrapper slot available")+" • "+(Plugin()?"Widescreen module found":"Widescreen module missing"));
 ActionRow("Compatibility preset","Use original timing and rendering, with no external widescreen app. Keeps your saves and controller settings.","Use native",()=>{
 opt.Mode=opt.Resolution="Game default";opt.Frame=opt.Msaa=opt.Filtering="Native";opt.VSync="Game default";opt.Fov=opt.AimFov=0;opt.WideMode="Automatic";opt.Counter=opt.Wide=opt.Quiet=opt.Modern=false;msg="Native preset applied / Unsaved changes";});
 break;
 case 5:
 Row("1.2.2 / Camera and display","Stock FOV labels, automatic correction buttons and a safeguard for black gameplay with 8× MSAA at 5120 × 2160 borderless.");
 Row("1.2.1 / Toolkit icon","A shared skull icon for the executable, taskbar and title bar. The Deadpool artwork stays in the sidebar.");
 Row("1.2.0 / Game hub","Built-in FOV, managed Flawless Widescreen, graphics overrides, desktop presets and build checks.");
 Row("Camera correction / SkyforgerPT","Based on HaYDeN’s Deadpool camera research. Built with SafetyHook and Zydis.");
 Row("26 December 2026 / 1.1.0","Anisotropic filtering, experimental MSAA and verified startup logos.");Row("26 December 2026 / 1.0.0","Portable profiles, frame pacing, reversible startup logos, borderless mode, controller detection and update checks.");
 Row("Play and recovery","Launch through the toolkit. Reopen it after an interrupted session before moving your game folder.");
 ActionRow("Toolkit Launcher / SkyforgerPT","Public releases, setup and troubleshooting.","GitHub",()=>Browse(GH+repo));
 ActionRow("DxWrapper / elishacloud","Direct3D 9 wrapper and frame limiter. See DxWrapper-LICENSE.txt.","Source",()=>Browse(GH+"elishacloud/dxwrapper"));
 ActionRow("Flawless Widescreen / HaYDeN","Deadpool module • FOV and experimental HUD correction.","Website",()=>Browse(fw));break;}
 }

 static bool KnownLogos(){
   string[] ids={"2D6ED92A6CF6958F84B50334CB79D27A17D921CE33A08E91BCD00BDB1F7AB70A","AFE8A078CE925F489EE6CA5F131852F1CDCFF25945DF73160651640729F9D6FE","DADDA9F98E7079317683160A59409D14EFE2D31B9ACCE3F2C83570E3C3A92585","0178A670C1C035C0F7B4DE94F53E0835E29294316A35DE662F600819F71910DD"};
   try{return !Link("TransGame")&&!Link(@"TransGame\Movies")&&Logos().Select((p,i)=>{
     string b=p+".bak";if(File.Exists(p)==File.Exists(b))return false;
     string f=File.Exists(p)?p:b;return !Link(f)&&Hash(f)==ids[i];}).All(v=>v);}
   catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
 }
 static string[] Logos()=>new[]{"Activision","HighMoon","Marvel","Mercenary"}.Select(x=>@"TransGame\Movies\Logo_"+x+".bik").ToArray();
 static bool Link(string p)=>new DirectoryInfo(p).LinkTarget!=null;
 static void CopyTree(string from,string to,bool overwrite=false){
 if(Link(from)||Link(to))throw new IOException("Linked folders cannot be copied.");
 Directory.CreateDirectory(to);
 foreach(var p in Directory.EnumerateFileSystemEntries(from)){
 if(File.GetAttributes(p).HasFlag(FileAttributes.ReparsePoint))throw new IOException("Linked files cannot be copied.");
 var dest=Path.Combine(to,Path.GetFileName(p));
 if(Directory.Exists(p))CopyTree(p,dest,overwrite);
 else{if(new FileInfo(dest).LinkTarget!=null)throw new IOException("Linked file at destination.");
 if(!overwrite&&File.Exists(dest)){if(Hash(dest)!=Hash(p))throw new IOException("Save conflict. Both versions have been preserved.");continue;}
 File.Copy(p,dest,overwrite);}}}
 static string SaveSummary(string folder){
 string path=Path.Combine(folder,"SaveData");
 if(!Directory.Exists(path))return "No profile or checkpoint found in SaveData.";
 if(Link(path))return "Linked SaveData folder. Check the original location.";
 var saves=new DirectoryInfo(path);
 int profiles=saves.GetFiles("*.profile").Length;
 var points=saves.GetFiles("*.sav").OrderByDescending(x=>x.LastWriteTime).ToArray();
 string count=$"{profiles} profile{(profiles==1?"":"s")} / {points.Length} checkpoint{(points.Length==1?"":"s")}";
 return count+(points.Length>0?" • "+points[0].LastWriteTime.ToString("dd MMM yyyy, HH:mm",System.Globalization.CultureInfo.InvariantCulture):"");
 }
 static string[] Snapshots()=>Directory.Exists("Backups")&&!Link("Backups")?Directory.GetDirectories("Backups","Save-*").Where(x=>!Link(x)&&Regex.IsMatch(Path.GetFileName(x),@"^Save-\d{8}-\d{6}(?:-\d{1,7})?$")).OrderByDescending(x=>x).ToArray():Array.Empty<string>();
 static string Latest()=>Snapshots().FirstOrDefault();
 static void Backup(){if(!Directory.Exists("Saves"))return;if(Link("Backups"))throw new IOException("Check Backups folder.");var dest=@"Backups\Save-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff");CopyTree("Saves",dest+".tmp");Directory.Move(dest+".tmp",dest);}
 static string doc=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"My Games","Deadpool"),held=doc+".Toolkit-held",local=Path.GetFullPath("Saves"),marker=@"LauncherUI\session.json";
 static string[] wrap={@"Binaries\d3d9.dll",@"Binaries\d3d9.ini"};
 static bool Running()=>Process.GetProcessesByName("DP").Length>0;
 static void Recover(){
 if(!File.Exists(marker))return;
 if(Running())throw new IOException("Close Deadpool and reopen the toolkit.");
 var hashes=JsonSerializer.Deserialize<string[]>(File.ReadAllText(marker));
 if(Link(doc)){
 if(!string.Equals(new DirectoryInfo(doc).ResolveLinkTarget(false)?.FullName,local,StringComparison.OrdinalIgnoreCase))throw new IOException("Existing Documents link needs attention.");
 Directory.Delete(doc);}
 if(Directory.Exists(held))Directory.Move(held,doc);
 for(int i=0;i<hashes.Length;i++)if(File.Exists(wrap[i])){
 if(Hash(wrap[i])!=hashes[i])throw new IOException("Modified wrapper file preserved. Check Binaries before retrying.");
 File.Delete(wrap[i]);}
 File.Delete(marker);}
 static void InitSaves(){
 if(Link(local)||Link(legacy)||Link("Backups")||Link("LauncherUI"))throw new IOException("Portable save folders must not be links.");
 if(Directory.Exists(legacy)){
 if(!Directory.Exists(local))Directory.Move(legacy,local);
 else{CopyTree(legacy,local);Directory.CreateDirectory("Backups");Directory.Move(legacy,Path.Combine("Backups","Migrated-"+Guid.NewGuid().ToString("N")));}}
 Directory.CreateDirectory(local);
 if(Environment.GetEnvironmentVariable("SKYFORGER_UI_TEST")!="1"&&!Directory.Exists(@"Saves\SaveData")&&Directory.Exists(doc)&&!Link(doc)&&Directory.Exists(Path.Combine(doc,"SaveData")))CopyTree(Path.Combine(doc,"SaveData"),@"Saves\SaveData");}
 void LoadOptions(){
 opt=File.Exists(prefs)?JsonSerializer.Deserialize<Options>(File.ReadAllText(prefs))??new():new(){Wide=Wide()!=null};
 opt.Skip=KnownLogos()&&(!File.Exists(prefs)||Logos().All(x=>File.Exists(x+".bak")&&!File.Exists(x)));
 if(opt.Fov<65||opt.Fov>130)opt.Fov=0;
 if(opt.AimFov<40||opt.AimFov>120)opt.AimFov=0;
 opt.FwsFine=Math.Clamp(opt.FwsFine,0,200);
 if(demo){opt.Wide=true;opt.Resolution="3440 × 1440";opt.Mode="Borderless";}
 if(ProtectDisplay())msg=MsaaNotice;
 }
 void SaveOptions(){
 if(Running())throw new IOException("Close Deadpool first.");
 Size(opt.Resolution);
 ProtectDisplay();
 var changes=new List<(string from,string to)>();string tmp=prefs+Guid.NewGuid().ToString("N");
 File.WriteAllText(tmp,JsonSerializer.Serialize(opt));
 try{
 if(KnownLogos())foreach(string n in Logos()){
 string src=opt.Skip?n:n+".bak",dst=opt.Skip?n+".bak":n;
 if(File.Exists(src)){File.Move(src,dst);changes.Add((src,dst));}}
 File.Move(tmp,prefs,true);msg="Settings saved";}
 catch{changes.Reverse();foreach(var m in changes)File.Move(m.to,m.from);throw;}}
 async Task Launch(){
 if(!File.Exists(exe))throw new IOException("Place this toolkit beside Binaries and TransGame.");
 if(Running()||Directory.Exists(held)||Link(held)||Link(doc))throw new IOException("Close the game and check the existing Documents save path.");
 var size=Size(opt.Resolution);
 int fps=opt.Frame switch{"30 FPS"=>30,"57 FPS"=>57,"60 FPS"=>60,_=>0};
 ProtectDisplay();
 int af=Quality(opt.Filtering,4),aa=Quality(opt.Msaa,3);bool border=opt.Mode=="Borderless",use=border||fps>0||opt.Counter||af>0||aa>0||opt.Modern||opt.VSync is "Force on" or "Force off";
 var screen=Desktop();
 bool wide=opt.Wide&&(opt.Resolution=="Game default"?screen.hz>0&&Ultra(screen.size):Ultra(opt.Resolution));
 bool native=wide&&PreferBuiltIn();
 if(wide&&opt.WideMode=="Built-in FOV"&&!native)throw new IOException("This executable is not supported by the built-in fix. Choose Automatic in Mods.");
 if(native){
 if(FwsRunning())throw new IOException("Close Flawless Widescreen first to avoid applying two camera corrections.");
 if(!NativeInstalled())throw new IOException("Restore DeadpoolFov.dll from the full toolkit ZIP.");
 EnsureLocalPath(nativeDll);EnsureLocalPath(report);
 File.WriteAllText(report,"Starting camera / 1.2.0\r\n");use=true;
 }
 if(use&&(!ValidDx()||wrap.Any(x=>File.Exists(x)||new FileInfo(x).LinkTarget!=null)))throw new IOException("DxWrapper is missing, modified or conflicts with an existing wrapper. Use the native preset in Game to disable the wrapper.");
 using var wideSession=new WideSession();
 if(wide&&!native){
 if(!Plugin()){var setup=await new ContentDialog{Title="Ultrawide setup",Content="Open Flawless Widescreen, choose Available Plugins → FWS Plugins → Deadpool and enable Fix, HUD Fix and FOV Fix. Return here and press Play again.",PrimaryButtonText="Set up",SecondaryButtonText="Play without fix",CloseButtonText="Cancel",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark}.ShowAsync();if(setup==ContentDialogResult.Primary){OpenWide();return;}if(setup!=ContentDialogResult.Secondary)return;}
 else{if(!await PrepareWide())return;info.Text="Starting Flawless Widescreen…";await wideSession.Start();}}
 SaveOptions();Backup();
 string args=(opt.Quiet?"-silent ":"")+(fps==60?"FPS=60 ":"")+(size==null?"":$"-ResX={size[0]} -ResY={size[1]} ")+(opt.Mode switch{"Windowed"=>"-windowed","Fullscreen"=>"-fullscreen",_=>""});
 int corner=Math.Max(0,Array.IndexOf(corners,opt.Corner))+1;
 string ini="[General]\r\n"+(native?"LoadCustomDllPath = ..\\Components\\DeadpoolFov.dll\r\n":"")+"DisableLogging = 1\r\n[Compatibility]\r\nEnableD3d9Wrapper = 1\r\nD3d9to9Ex = "+(opt.Modern?1:0)+"\r\n[d3d9]\r\nAnisotropicFiltering = "+af+"\r\nAntiAliasing = "+aa+"\r\nEnableWindowMode = "+(border?1:0)+"\r\nFullscreenWindowMode = "+(border?1:0)+"\r\nWindowModeBorder = 0\r\nLimitPerFrameFPS = "+fps+"\r\nShowFPSCounter = "+(opt.Counter?corner:0)+"\r\nForceVsyncMode = "+(opt.VSync is "Force on" or "Force off"?1:0)+"\r\nEnableVSync = "+(opt.VSync=="Force on"?1:0)+"\r\n";
 Directory.CreateDirectory(Path.GetDirectoryName(doc));
 using var camera=native?new CameraSession(opt.Fov,opt.AimFov):null;
 int startFov=opt.Fov,startAim=opt.AimFov;
 var expected=use?new[]{Hash(dx),Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(ini)))}:Array.Empty<string>();
 File.WriteAllText(marker,JsonSerializer.Serialize(expected));
 try{
 if(Directory.Exists(doc))Directory.Move(doc,held);
 var si=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /v:off /c mklink /J \"%DP_LINK%\" \"%DP_SAVES%\""){CreateNoWindow=true,UseShellExecute=false};
 si.Environment["DP_LINK"]=doc;si.Environment["DP_SAVES"]=local;
 using(var j=Process.Start(si)){j.WaitForExit();if(j.ExitCode!=0||!Link(doc))throw new IOException("Cannot create the temporary save junction.");}
 if(use){File.Copy(dx,wrap[0]);using var w=new FileStream(wrap[1],FileMode.CreateNew);w.Write(Encoding.ASCII.GetBytes(ini));}
 var start=new ProcessStartInfo(Path.GetFullPath(exe),args){UseShellExecute=false,WorkingDirectory=Path.GetFullPath("Binaries")};
 start.Environment["APPDATA"]=local;
 if(native){
 start.Environment["DP_TOOLKIT_CAMERA"]=camera.Name;
 start.Environment["DP_TOOLKIT_FOV"]=opt.Fov.ToString(System.Globalization.CultureInfo.InvariantCulture);
 start.Environment["DP_TOOLKIT_REPORT"]=Path.GetFullPath(report);
 }
 using var proc=Process.Start(start);var elapsed=Stopwatch.StartNew();gameProc=proc;busy=true;main.IsHitTestVisible=native;
 if(native){try{ShowCamera(camera);}catch{HideCamera();main.IsHitTestVisible=false;}}
 info.Text=native?"Game running / Built-in FOV":wide?"Game running / Check widescreen status":"Game running";
 await proc.WaitForExitAsync();if(native)RecordCameraResult(elapsed.Elapsed.TotalSeconds);if(native&&(opt.Fov!=startFov||opt.AimFov!=startAim))SaveOptions();msg="Game closed / Exit "+proc.ExitCode+(native?" / "+LastCamera():"");}
 finally{gameProc=null;busy=false;main.IsHitTestVisible=true;try{Recover();}finally{if(native)HideCamera();}}}
 [StructLayout(LayoutKind.Sequential)]struct Pad{public uint packet;public ushort buttons;public byte lt,rt;public short x,y,rx,ry;}
 [DllImport("xinput1_4.dll")]static extern int XInputGetState(int i,out Pad p);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
 [DllImport("user32.dll")]static extern void mouse_event(uint flags,int x,int y,int data,UIntPtr extra);
 [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
 Process gameProc;ushort previous;
 static int ReadPad(out Pad pad){for(int i=0;i<4;i++)if(XInputGetState(i,out pad)==0)return i;pad=default;return -1;}
 void Live(){
 if(busy&&liveCamera!=null)ReadCamera();
 if(last==null||quit||demo||waiting&&!busy)return;int n=ReadPad(out var p);bool active=n>=0;
 if(active!=last.enabled[2]){last.enabled[2]=active;var b=(Button)left.Children[3];b.IsEnabled=active;b.Opacity=active?1:.5;}
 if(busy&&opt.Fallback&&active){
 GetWindowThreadProcessId(GetForegroundWindow(),out int id);
 if(id==gameProc.Id){
 int Delta(short x)=>Math.Abs((int)x)<32768*opt.Dead/100?0:(int)Math.Round(x*opt.Speed/32768.0);
 int x=Delta(p.x),y=-Delta(p.y);if(x!=0||y!=0)mouse_event(1,x,y,0,UIntPtr.Zero);
 int pressed=p.buttons&~previous;if((pressed&4096)!=0)mouse_event(6,0,0,0,UIntPtr.Zero);
 if((pressed&8192)!=0){keybd_event(27,0,0,UIntPtr.Zero);keybd_event(27,0,2,UIntPtr.Zero);}}
 previous=p.buttons;}
 else if(!busy&&!onUpdates&&page==2)info.Text=active?$"Pad {n+1} / Stick {p.x}, {p.y} / LT {p.lt} / RT {p.rt} / Buttons {p.buttons:X4}":"Waiting for controller";}
 Button restoreButton;bool ready;
 async Task Dispatch(string cmd){
 if(waiting||painting||quit||busy||installing)return;
 if(cmd=="quit"){quit=true;Close();return;}
 waiting=true;
 try{
 if(cmd=="init"){if(Running())throw new IOException("Close Deadpool first.");Recover();InitSaves();try{EnsureSupport();}catch(Exception e){msg="Support files: "+e.Message;}LoadOptions();ready=true;liveTimer.Interval=TimeSpan.FromMilliseconds(50);}
 if(cmd.StartsWith("set ")){
 var a=cmd.Split(' ',3);int id=int.Parse(a[1]);var f=rows.SelectMany(x=>x).First(x=>x.id==id);
 if(f.text=="Restore"){
 if(Running())throw new IOException("Close Deadpool before restoring.");
 var all=Snapshots();if(all.Length==0)throw new IOException("No snapshots found.");
 var select=new ComboBox{ItemsSource=all.Select(x=>Path.GetFileName(x)).ToArray(),SelectedIndex=0,HorizontalAlignment=HorizontalAlignment.Stretch};
 var summary=T(SaveSummary(all[0]),14);
 select.SelectionChanged+=(_,_)=>{if(select.SelectedIndex>=0)summary.Text=SaveSummary(all[select.SelectedIndex]);};
 var details=new StackPanel{Spacing=12,Children={select,summary,T("A safety copy is made before restoring progress and toolkit settings.",14)}};
 var answer=await new ContentDialog{Title="Restore a snapshot?",Content=details,PrimaryButtonText="Restore",CloseButtonText="Cancel",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark}.ShowAsync();
 if(answer!=ContentDialogResult.Primary||select.SelectedIndex<0)return;
 var snapshot=all[select.SelectedIndex];if(Running()||!Snapshots().Contains(snapshot))throw new IOException("Check the selected snapshot and close Deadpool.");
 Backup();CopyTree(snapshot,"Saves",true);msg="Restored snapshot";LoadOptions();}
 else{actions[id](Encoding.UTF8.GetString(Convert.FromBase64String(a[2])));info.Text=msg;
 if(f.text=="Back up"&&restoreButton!=null)restoreButton.IsEnabled=true;return;}}
 if(cmd=="refresh"){modes=Modes();if(msg!="Unsaved changes"&&!msg.EndsWith("Unsaved changes"))msg="Local checks refreshed";}
 if(cmd=="save"){SaveOptions();info.Text=msg;return;}
 if(cmd=="play"){try{await Launch();}finally{main.IsHitTestVisible=true;}if(restoreButton!=null)restoreButton.IsEnabled=Latest()!=null;info.Text=msg;return;}
 bool oldUpdates=onUpdates;int before=page;
 if(cmd.StartsWith("page "))page=int.Parse(cmd.Substring(5));
 onUpdates=refreshUpdates;refreshUpdates=false;
 if(last!=null&&before==page&&oldUpdates==onUpdates&&cmd.StartsWith("page "))return;
 painting=true;Build();bool[] enabled={true,true,demo||ReadPad(out _)>=0,true,true,true,true};
 var state=new State("Deadpool",current,pages,page,enabled,msg,rows,false,null,null);
 Draw(state,before!=page||oldUpdates!=onUpdates);last=state;
 if(page==2&&!onUpdates)Live();
 }catch(Exception e){painting=false;await new ContentDialog{Title="Deadpool Toolkit Launcher",Content=e.Message,CloseButtonText="OK",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark}.ShowAsync();if(!ready){quit=true;Close();}return;}
 finally{painting=false;waiting=false;}
 if(demo)await Capture();}
}