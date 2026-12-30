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

 const string exe="PsiOps.exe",prefs=@"Saves\Toolkit.json",cfg="GameConfig.ini",dg="dgVoodoo.conf",stem="PsiOpsTheMindgateConspiracy.WidescreenFix",asi=@"scripts\"+stem+".asi",ini=@"scripts\"+stem+".ini",loader="dinput8.dll",dx=@"Components\dxwrapper.dll",ds="dsound.dll",ws="https://github.com/ThirteenAG/WidescreenFixesPack/releases/tag/psiops",soundSite="https://github.com/kcat/dsoal",dgSite="https://dege.freeweb.hu/dgVoodoo2/dgVoodoo2/";
 static string root=Environment.CurrentDirectory;
 bool demo=Environment.GetEnvironmentVariable("SKYFORGER_UI_TEST")=="1";
 string[] pages={"Display","Gameplay","Controller","Audio","Graphics","Mods","Saves","Dependencies","History"};
 int page;List<List<Field>> rows=new();Dictionary<int,Action<string>> actions=new();
 bool busy;string msg="Ready";
 class Options{
 public bool SkipIntro{get;set;}=true;
 public int Spread{get;set;}=85;public bool HideBox{get;set;}=true;
 public string Sampling{get;set;}="unforced";public string Filter{get;set;}="appdriven";public string Msaa{get;set;}="appdriven";
 public string Resolution{get;set;}="Game default";public string Mode{get;set;}="Fullscreen";public string Frame{get;set;}="60 FPS";
 public bool Fallback{get;set;}=true;public int Speed{get;set;}=12;public int Dead{get;set;}=20;
 public bool Wide{get;set;}=true;public bool Sound{get;set;}=true;public int Fov{get;set;}=100;public bool Hud{get;set;}=true;
 public Dictionary<string,int> values{get;set;}=new();
 }
 Options opt=new();
 const string ash="8992487197A9CFE0E1800474BE6973CD10629616A183E061DCDB5C57413554A5",lh="7675B24A2E408349C8A59B87E3AE8724AD8A89EFF21C96A9C109650A3C1316E0",dh="2D36E04D797E7E161A11F78FAA5DB6D0583E87C5572F2399A13BDA0A79938A5A",dgHash="6F0EAE6D0FBE836490B1AA3361304D2398FDB5D815A929E126B5AE7B13B16E47";
 static bool Dg()=>File.Exists("D3D9.dll")&&File.Exists(dg)&&Hash("D3D9.dll")==dgHash;
 static bool Has(string n)=>File.Exists(n)||File.Exists(n+".off");
 static bool Known(string n,string hash)=>File.Exists(n)!=File.Exists(n+".off")&&Hash(File.Exists(n)?n:n+".off")==hash;
 static bool Other()=>File.Exists(@"scripts\PsiOpsTheMindgateConspiracy.FusionFix.asi")||File.Exists("Xidi.32.dll");
 static bool ValidDx()=>File.Exists(dx)&&Hash(dx)=="EC42E51CBB4408518D6348706557B18EF50A87485C8BFA1839C895123FA3295F";
 static string Hash(string p){using var s=File.OpenRead(p);return Convert.ToHexString(SHA256.HashData(s));}
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplaySettings(string n,int mode,IntPtr data);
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
 void Edit(Action a){a();msg="Unsaved changes";info.Text=msg;}
 void Switch(string title,string sub,bool v,Action<bool> apply,bool enabled=true){
 bool value=v;Row(title,sub,ControlFor("toggle","",_=>Edit(()=>apply(value=!value)),val:v?1:0,enabled:enabled));}
 void Choice(string name,string hint,string value,string[] items,Action<string> set,bool edit=false)=>Row(name,hint,ControlFor(edit?"edit":"drop",value,x=>Edit(()=>set(x)),items,Array.IndexOf(items,value)));
 void Range(string name,string hint,int n,int lo,int hi,Action<int> set)=>Row(name,hint,ControlFor("slider","",s=>Edit(()=>set(int.Parse(s))),val:n,lo:lo,hi:hi));
 static void Folder(string path){Directory.CreateDirectory(path);Process.Start(new ProcessStartInfo(Path.GetFullPath(path)){UseShellExecute=true});}

 static string Read(string path,string section,string key,string def){
 if(!File.Exists(path))return def;bool inside=false;
 foreach(var l in File.ReadLines(path,Encoding.Latin1)){var line=l.Trim();if(line.StartsWith("["))inside=line.Equals("["+section+"]",StringComparison.OrdinalIgnoreCase);
 var a=line.Split('=',2);if(inside&&a.Length==2&&a[0].Trim().Equals(key,StringComparison.OrdinalIgnoreCase))return a[1].Split(';')[0].Trim();}
 return def;}
 static int Num(string path,string section,string key,int fallback,int scale=1)=>double.TryParse(Read(path,section,key,""),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out double v)?(int)Math.Round(v*scale):fallback;
 static string Decimal(int n)=>((double)n/100).ToString("0.000000",System.Globalization.CultureInfo.InvariantCulture);
 static readonly (string sec,string key,int def,int scale)[] settings={("Graphics","Gamma",33,100),("Graphics","Shadows",1,1),("Graphics","VerticalSync",1,1),("Gameplay","MouseSensitivity",30,100),("Gameplay","RunMode",1,1),("Gameplay","IsInvertCameraUD",0,1),("Gameplay","IsInvertCameraLR",0,1),("Gameplay","HUD",1,1),("Gameplay","LookSpring",0,1),("Gameplay","QuickTips",1,1),("Gameplay","HitIndicator",0,1),("Audio","SoundEffectsVolume",100,100),("Audio","AmbientVolume",100,100)};
 void Toggle(string name,string key,string sub="")=>Switch(name,sub,opt.values[key]!=0,x=>opt.values[key]=x?1:0);
 void Level(string name,string key,int min=0)=>Range(name,"Percent",opt.values[key],min,100,x=>opt.values[key]=x);
 void Build(){
 rows=new();actions.Clear();
 switch(page){
 case 0:
 Choice("Resolution","Game default uses the desktop. Custom modes and 5K2K are experimental.",opt.Resolution,modes,s=>{Size(s);opt.Resolution=s;},true);
 Choice("Window mode","Applied on the next launch.",opt.Mode,new[]{"Fullscreen","Windowed","Borderless"},s=>opt.Mode=s);
 Choice("Frame rate limit","Keep 60 FPS for ladders and jumping.",opt.Frame,new[]{"Native","30 FPS","50 FPS","60 FPS"},s=>opt.Frame=s);
 Range("Field of view","Widescreen Fix multiplier / percent",opt.Fov,70,150,x=>opt.Fov=x);
 Switch("HUD correction","Keep the interface in proportion on wider screens.",opt.Hud,x=>opt.Hud=x);
 Toggle("Vertical sync","VerticalSync");Toggle("Shadows","Shadows");Level("Gamma","Gamma");
 Row("Resolution in the game","The original menu can still show a legacy mode. The widescreen patch applies the selected size at startup.");break;
 case 1:
 Level("Mouse sensitivity","MouseSensitivity",1);Toggle("Always run","RunMode");Toggle("Invert vertical camera","IsInvertCameraUD");Toggle("Invert horizontal camera","IsInvertCameraLR");Toggle("Show HUD","HUD");Toggle("Recenter camera","LookSpring");Toggle("Quick tips","QuickTips");Toggle("Hit indicator","HitIndicator");
 Row("Keyboard and mouse","Use the in-game controls menu for custom bindings. The Xbox fallback reads supported letter keys from GameConfig.ini at launch.");break;
 case 2:
 Switch("Xbox fallback","Maps the first connected XInput pad while the game is focused. Turn off when using Steam Input.",opt.Fallback,x=>opt.Fallback=x,!Other());
 Range("Camera speed","Right stick / pointer movement",opt.Speed,2,30,x=>opt.Speed=x);
 Range("Stick dead zone","Percent of stick travel",opt.Dead,5,50,x=>opt.Dead=x);
 Row("Move and aim","Left stick moves. Right stick aims. Press the sticks for crouch and sniper zoom.");
 Row("Combat","RT fires / LT uses telekinesis / X melee / Y lock on / LB mind drain / RB change weapon.");
 Row("Actions","A action or jump / B wall move / View inventory / Menu pause.");
 Row("Powers","D-pad up pyrokinesis / down mind control / left remote view / right aura view. Hold LT and use up or down to lift or lower objects.");
 Row("Menus","Use the right stick as a pointer, RT to click and Menu to go back. Native keyboard and mouse remain available.");break;
 case 3:
 Level("Sound effects","SoundEffectsVolume");Level("Ambient sound","AmbientVolume");
 Switch("DSOAL spatial audio","Reversible DirectSound replacement. Restart the game to apply changes.",opt.Sound,x=>opt.Sound=x,Known(ds,dh)&&File.Exists("dsoal-aldrv.dll"));
 Row("Playback","The optional DSOAL driver uses OpenAL Soft. Keep Windows audio output configured before launch.");
 ActionRow("DSOAL / kcat","Optional community component. Keep the 32-bit files beside PsiOps.exe.","Project",()=>Browse(soundSite));break;
 case 4: Graphics();break;
 case 5:
 Switch("Skip intro","Skip startup logos on Play. Story cinematics stay available.",opt.SkipIntro,x=>opt.SkipIntro=x);
 Switch("Widescreen Fix","ThirteenAG / resolution, aspect ratio, HUD and FOV",opt.Wide,x=>opt.Wide=x,!Other()&&(!Has(asi)||Known(asi,ash)));
 Row("Graphics backend",Dg()?"dgVoodoo 2 / Existing game-local Direct3D wrapper. The toolkit manages window mode and frame limit.":"DxWrapper / Included for installations without a Direct3D 9 wrapper.");
 ActionRow("Ultimate ASI Loader","ThirteenAG / loads the widescreen patch on launch.","Source",()=>Browse(GH+"ThirteenAG/Ultimate-ASI-Loader"));
 ActionRow("Widescreen Fix / 21 May 2026","The bundled build is installed when needed. Existing files are preserved.","Source",()=>Browse(ws));
 ActionRow("Fusion Fix / preview","Separate development build. Do not combine with the bundled widescreen plugin or Xbox fallback.","Project",()=>Browse("https://fusionfix.io/games/psiops/"));
 Row("Compatibility","Disable Widescreen Fix to use the original resolution settings. Use Native only if another limiter keeps gameplay at 60 FPS or below.");break;
 case 6:
 ActionRow("Local progress","Saves / Profiles and checkpoints","Open saves",()=>Folder("Saves"));
 ActionRow("Create snapshot","Progress is also backed up before launch.","Back up",()=>{Backup();msg="Snapshot created";});
 ActionRow("Saved snapshots","Each backup is stored separately from the active profile.","Open backups",()=>Folder("Backups"));
 ActionRow("Restore latest snapshot","A safety copy is made first. Additional files are kept.","Restore",()=>{},Latest()!=null);
 Row("Portable saves","The original save directory is migrated once. A temporary folder link serves the game during play. Reopen this toolkit after an interruption.");break;
 case 7:
 foreach(var d in Inventory().Skip(1)){
 bool ok=d.state=="Installed",bundle=d.state=="Bundled";
 ActionRow(d.name,string.Join(" / ",new[]{d.state,d.version,d.source}.Where(x=>x!="")),ok?"Installed":bundle?"Apply on Save":d.url==""?"Check files":"Download",()=>Browse(d.url),!ok&&!bundle&&d.url!="");}
 Row("Installation","Save installs missing bundled files. For optional audio, follow the original project's x86 instructions and press Refresh.");break;
 case 8:
 Row("26 December 2026 / 1.1.0","Skip intro, adjustable HUD margins, inventory edge correction, anisotropic filtering, MSAA and supersampling.");
 Row("26 December 2026 / 1.0.0","Portable progress, widescreen correction, frame pacing, Xbox fallback, game settings and in-place update checks.");
 ActionRow("Toolkit Launcher / SkyforgerPT","Release notes and setup guide.","GitHub",()=>Browse(GH+repo));
 ActionRow("Widescreen Fix / ThirteenAG","Includes Ultimate ASI Loader.","Source",()=>Browse(ws));
 ActionRow("DxWrapper / elishacloud","Bundled Direct3D 9 fallback.","Source",()=>Browse(GH+"elishacloud/dxwrapper"));
 ActionRow("dgVoodoo 2 / Dege","Optional existing graphics wrapper.","Website",()=>Browse(dgSite));
 ActionRow("Game manual","Open the original manual when available.","Open PDF",()=>Process.Start(new ProcessStartInfo(Path.GetFullPath("Manual.pdf")){UseShellExecute=true}),File.Exists("Manual.pdf"));break;
 }}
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
 static string Latest()=>Directory.Exists("Backups")?Directory.GetDirectories("Backups","Save-*").Where(x=>!x.EndsWith(".tmp")).OrderByDescending(x=>x).FirstOrDefault():null;
 static void Backup(){if(!Directory.Exists("Saves"))return;if(Link("Backups"))throw new IOException("Check Backups folder.");var dest=@"Backups\Save-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff");CopyTree("Saves",dest+".tmp");Directory.Move(dest+".tmp",dest);}

 const string marker=@"LauncherUI\session.json",doc="save";
 static string local=Path.GetFullPath("Saves");
 static bool Running()=>Process.GetProcessesByName("PsiOps").Length>0;
 static readonly string[] wrap={"d3d9.dll","d3d9.ini"};
 static void Recover(){
 if(!File.Exists(marker))return;if(Running())throw new IOException("Close the game first.");
 try{StartupMovies(false);}catch(Exception e){throw new IOException("Intro recovery / "+e.Message,e);}try{UndoHud();}catch(Exception e){throw new IOException("HUD recovery / "+e.Message,e);}if(Link(doc)){if(!string.Equals(new DirectoryInfo(doc).ResolveLinkTarget(false)?.FullName,local,StringComparison.OrdinalIgnoreCase))throw new IOException("Unrecognized save link preserved.");Directory.Delete(doc);}
 var hashes=JsonSerializer.Deserialize<string[]>(File.ReadAllText(marker));for(int i=0;i<hashes.Length;i++)if(File.Exists(wrap[i])){
 if(Hash(wrap[i])!=hashes[i])throw new IOException("Modified wrapper preserved. Check the game folder.");File.Delete(wrap[i]);}
 File.Delete(marker);}
 static void InitSaves(){
 if(!File.Exists(exe))throw new IOException("Extract the toolkit beside PsiOps.exe.");
 foreach(string p in new[]{doc,local,"scripts","Backups","LauncherUI","Components"})if(Link(p))throw new IOException("Linked directory preserved. Check "+p);
 if(Directory.Exists(doc)){if(!Directory.Exists(local))Directory.Move(doc,local);else{CopyTree(doc,local);Directory.CreateDirectory("Backups");Directory.Move(doc,@"Backups\Migrated-"+Guid.NewGuid().ToString("N"));}}
 Directory.CreateDirectory(local);}
 Dictionary<string,string> originals=new();
 void LoadOptions(){
 opt=File.Exists(prefs)?JsonSerializer.Deserialize<Options>(File.ReadAllText(prefs))??new():new();
 foreach(string n in new[]{cfg,ini,dg})originals[n]=File.Exists(n)?Hash(n):"";
 foreach(var t in settings)opt.values[t.key]=Math.Clamp(Num(cfg,t.sec,t.key,t.def,t.scale),t.key=="MouseSensitivity"?1:0,t.scale);
 if(File.Exists(ini)){int w=Num(ini,"MAIN","ResX",0),h=Num(ini,"MAIN","ResY",0);opt.Resolution=w>0&&h>0?$"{w} × {h}":"Game default";opt.Hud=Num(ini,"MAIN","FixHUD",1)!=0;opt.Fov=Math.Clamp(Num(ini,"MAIN","FOVFactor",100,100),70,150);}
 if(Dg()){opt.Sampling=Read(dg,"DirectX","Resolution","unforced");opt.Filter=Read(dg,"DirectX","Filtering","appdriven");opt.Msaa=Read(dg,"DirectX","Antialiasing","appdriven");var lim=Num(dg,"GeneralExt","FPSLimit",60);opt.Frame=lim==0?"Native":lim+" FPS";opt.Mode=Read(dg,"GeneralExt","WindowedAttributes","").Contains("borderless")?"Borderless":Read(dg,"General","FullScreenMode","true")=="false"?"Windowed":"Fullscreen";}
 opt.Wide=!Other()&&!File.Exists(asi+".off");opt.Sound=File.Exists(ds);if(Other())opt.Fallback=false;
 if(demo)opt.Resolution="3440 × 1440";
 }
 static string Set(string text,string section,string key,string value){
 var rx=new Regex(@"(?im)^\["+Regex.Escape(section)+@"\][ \t]*\r?\n(?:(?!^\[)[\s\S])*");var block=rx.Match(text);
 if(!block.Success)return text.TrimEnd()+"\r\n\r\n["+section+"]\r\n"+key+"="+value+"\r\n";
 var field=new Regex(@"(?im)^([ \t]*"+Regex.Escape(key)+@"[ \t]*=[ \t]*)[^;\r\n]*");
 var body=field.IsMatch(block.Value)?field.Replace(block.Value,m=>m.Groups[1].Value+value,1):block.Value.TrimEnd()+"\r\n"+key+"="+value+"\r\n";
 return text[..block.Index]+body+text[(block.Index+block.Length)..];}
 static string TextOf(string n)=>File.Exists(n)?File.ReadAllText(n,Encoding.Latin1):"";
 void SaveOptions(){
 if(Running())throw new IOException("Close Psi-Ops first.");
 if(Other())throw new IOException("Separate Fusion Fix or Xidi detected. Use a separate game copy to avoid duplicate input or graphics patches.");
 if(Directory.Exists(doc)||Link(doc))InitSaves();
 var size=Size(opt.Resolution);var changes=new Dictionary<string,string>();
 foreach(var kv in originals)if(kv.Value!=(File.Exists(kv.Key)?Hash(kv.Key):""))throw new IOException("Settings changed on disk. Reopen the toolkit before saving.");
 string gc=TextOf(cfg);foreach(var t in settings)gc=Set(gc,t.sec,t.key,t.scale==100?Decimal(opt.values[t.key]):opt.values[t.key].ToString());changes[cfg]=gc;
 if(opt.Wide){
 if(Has(asi)&&!Known(asi,ash)||Has(loader)&&(!Known(loader,lh)||!File.Exists(loader)))throw new IOException("Unknown widescreen plugin or loader preserved. Check Mods.");
 string patch=TextOf(ini);patch=Set(patch,"MAIN","ResX",(size?[0]??0).ToString());patch=Set(patch,"MAIN","ResY",(size?[1]??0).ToString());patch=Set(patch,"MAIN","FOVFactor",Decimal(opt.Fov));changes[ini]=Set(patch,"MAIN","FixHUD",opt.Hud?"1":"0");}
 if(Dg()){var d=TextOf(dg);
 if(af.Contains(opt.Filter))d=Set(d,"DirectX","Filtering",opt.Filter);
 if(ss.Contains(opt.Sampling))d=Set(d,"DirectX","Resolution",opt.Sampling);
 if(aa.Contains(opt.Msaa))d=Set(d,"DirectX","Antialiasing",opt.Msaa);
 d=Set(d,"General","FullScreenMode",opt.Mode=="Fullscreen"?"true":"false");d=Set(d,"DirectX","AppControlledScreenMode",opt.Mode=="Fullscreen"?"true":"false");d=Set(d,"GeneralExt","WindowedAttributes",opt.Mode=="Borderless"?"borderless, fullscreensize":"");changes[dg]=Set(d,"GeneralExt","FPSLimit",opt.Frame=="Native"?"0":opt.Frame.Split(' ')[0]);}
 changes[prefs]=JsonSerializer.Serialize(opt);
 var undo=new Stack<Action>();Directory.CreateDirectory("scripts");string backup=@"Backups\Config-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff");
 void Copy(string src,string dst,string hash){if(Hash(src)!=hash)throw new IOException("Re-extract the original toolkit package.");File.Copy(src,dst);undo.Push(()=>File.Delete(dst));}
 void SwitchFile(string path,bool enable){string src=enable?path+".off":path,dst=enable?path:path+".off";if(File.Exists(src)){File.Move(src,dst);undo.Push(()=>File.Move(dst,src));}}
 try{
 if(opt.Wide&&!Has(loader))Copy(@"Components\dinput8.dll",loader,lh);
 if(opt.Wide&&!Has(asi))Copy(@"Components\"+stem+".asi",asi,ash);
 if(Known(asi,ash))SwitchFile(asi,opt.Wide);
 if(Known(ds,dh))SwitchFile(ds,opt.Sound);
 foreach(var kv in changes){
 string n=kv.Key;if(kv.Value==TextOf(n))continue;
 if(new FileInfo(n).LinkTarget!=null)throw new IOException("Linked file preserved.");
 string tmp=n+"."+Guid.NewGuid().ToString("N");File.WriteAllText(tmp,kv.Value,Encoding.Latin1);
 if(File.Exists(n)){string old=Path.Combine(backup,n);Directory.CreateDirectory(Path.GetDirectoryName(old));File.Replace(tmp,n,old);undo.Push(()=>File.Copy(old,n,true));}
 else{File.Move(tmp,n);undo.Push(()=>File.Delete(n));}}
 foreach(string n in originals.Keys.ToArray())originals[n]=File.Exists(n)?Hash(n):"";msg="Settings saved";}
 catch{while(undo.Count>0)undo.Pop()();throw;}}
 async Task Launch(){
 SaveOptions();Backup();bool border=opt.Mode=="Borderless",use=!Dg()&&(opt.Frame!="Native"||opt.Mode!="Fullscreen");
 if(use&&(!ValidDx()||wrap.Any(x=>File.Exists(x)||new FileInfo(x).LinkTarget!=null)))throw new IOException("Another graphics wrapper is installed. Use Native and Fullscreen, or restore your original setup.");
 string iniText="[General]\r\nDisableLogging = 1\r\n[Compatibility]\r\nEnableD3d9Wrapper = 1\r\n[d3d9]\r\nEnableWindowMode = "+(opt.Mode=="Fullscreen"?0:1)+"\r\nFullscreenWindowMode = "+(border?1:0)+"\r\nWindowModeBorder = "+(border?0:1)+"\r\nLimitPerFrameFPS = "+(opt.Frame=="Native"?"0":opt.Frame.Split(' ')[0])+"\r\n";
 var expected=use?new[]{Hash(dx),Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(iniText)))}:Array.Empty<string>();
 File.WriteAllText(marker,JsonSerializer.Serialize(expected));
 try{
 var si=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /v:off /c mklink /J \"%PSI_LINK%\" \"%PSI_SAVES%\""){CreateNoWindow=true,UseShellExecute=false};
 si.Environment["PSI_LINK"]=Path.GetFullPath(doc);si.Environment["PSI_SAVES"]=local;
 using(var j=Process.Start(si)){j.WaitForExit();if(j.ExitCode!=0||!Link(doc))throw new IOException("Cannot create the temporary save junction.");}
 if(use){File.Copy(dx,wrap[0]);using var w=new FileStream(wrap[1],FileMode.CreateNew);w.Write(Encoding.ASCII.GetBytes(iniText));}
 StageHud();if(opt.SkipIntro)StartupMovies(true);LoadKeys();using var proc=Process.Start(new ProcessStartInfo(Path.GetFullPath(exe)){UseShellExecute=false,WorkingDirectory=root});gameProc=proc;busy=true;main.IsHitTestVisible=false;info.Text="Game running / Waiting for exit";
 await proc.WaitForExitAsync();msg="Game closed / Exit "+proc.ExitCode;}
 finally{ReleaseKeys();gameProc=null;busy=false;main.IsHitTestVisible=true;Recover();LoadOptions();}}
 [StructLayout(LayoutKind.Sequential)]struct Pad{public uint packet;public ushort buttons;public byte lt,rt;public short x,y,rx,ry;}
 [DllImport("xinput1_4.dll")]static extern int XInputGetState(int i,out Pad p);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr w,out int pid);
 [DllImport("user32.dll")]static extern void mouse_event(uint flags,int x,int y,int data,UIntPtr extra);
 [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
 Process gameProc;
 static int ReadPad(out Pad pad){for(int i=0;i<4;i++)if(XInputGetState(i,out pad)==0)return i;pad=default;return -1;}
 void Live(){
 if(last==null||quit||demo)return;int n=ReadPad(out var p);bool active=n>=0;
 if(active!=last.enabled[2]){last.enabled[2]=active;var b=(Button)left.Children[3];b.IsEnabled=active;b.Opacity=active?1:.5;}

 if(busy&&opt.Fallback&&active){
 GetWindowThreadProcessId(GetForegroundWindow(),out int id);if(id!=gameProc.Id){ReleaseKeys();return;}
 int Delta(short x)=>Math.Abs((int)x)<32768*opt.Dead/100?0:(int)Math.Round(x*opt.Speed/32768.0);
 int x=Delta(p.rx),y=-Delta(p.ry);if(x!=0||y!=0)mouse_event(1,x,y,0,UIntPtr.Zero);
 var next=new HashSet<int>();void Add(int k,bool state){if(state)next.Add(k);}
 Add(keys["Fore"],p.y>12000);Add(keys["Back"],p.y< -12000);Add(keys["Left"],p.x< -12000);Add(keys["Right"],p.x>12000);
 int[] map={p.lt>40?16:keys["PK"],p.lt>40?18:keys["MindControl"],keys["RemoteView"],keys["AV"],27,keys["Inventory"],keys["Crouch"],keys["SniperZoom"],keys["MD"],9,0,0,32,keys["WallMove"],keys["Melee"],17};
 for(int i=0;i<16;i++)Add(map[i],map[i]!=0&&(p.buttons&(1<<i))!=0);
 Add(256,p.rt>40);Add(257,p.lt>40);Apply(next);}
 else{ReleaseKeys();if(!busy&&!onUpdates&&page==2)info.Text=active?$"Xbox {n+1} / LT {p.lt} / RT {p.rt} / Buttons {p.buttons:X4}":"Waiting for controller";}}
 Dictionary<string,int> keys=new();HashSet<int> held=new();
 void LoadKeys(){foreach(string s in "ForeW BackS LeftA RightD PKQ MindControlX RemoteViewZ AVV InventoryR CrouchC SniperZoomG MDE WallMoveT MeleeF".Split(' ')){
 var key=s[..^1];var v=Read(cfg,"Keyboard",key,"").ToUpperInvariant();keys[key]=v.Length==1&&char.IsAsciiLetterOrDigit(v[0])?v[0]:s.Last();}}
 [DllImport("user32.dll")]static extern uint MapVirtualKey(uint k,uint type);
 static void Press(int k,bool down){if(k>=256)mouse_event((uint)(k==256?(down?2:4):(down?8:16)),0,0,0,UIntPtr.Zero);else keybd_event((byte)k,(byte)MapVirtualKey((uint)k,0),down?0u:2u,UIntPtr.Zero);}
 void Apply(HashSet<int> desired){foreach(int k in held.Except(desired))Press(k,false);foreach(int k in desired.Except(held))Press(k,true);held=desired;}
 void ReleaseKeys(){if(held.Count>0)Apply(new());}
 Button restoreButton;bool ready;
 async Task Dispatch(string cmd){
 if(waiting||painting||quit||busy||installing)return;
 if(cmd=="quit"){quit=true;Close();return;}
 waiting=true;
 try{
 if(cmd=="init"){if(Running())throw new IOException("Close Psi-Ops first.");Recover();InitSaves();Configure("");LoadOptions();ready=true;liveTimer.Interval=TimeSpan.FromMilliseconds(16);}
 if(cmd.StartsWith("set ")){
 var a=cmd.Split(' ',3);int id=int.Parse(a[1]);var f=rows.SelectMany(x=>x).First(x=>x.id==id);
 if(f.text=="Restore"){
 string latest=Latest();var answer=await new ContentDialog{Title="Restore the latest snapshot?",Content=Path.GetFileName(latest)+" / A safety copy will be made first.",PrimaryButtonText="Restore",CloseButtonText="Cancel",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark}.ShowAsync();
 if(answer!=ContentDialogResult.Primary||latest==null)return;
 Backup();CopyTree(latest,"Saves",true);LoadOptions();msg="Restored snapshot";}
 else{actions[id](Encoding.UTF8.GetString(Convert.FromBase64String(a[2])));info.Text=msg;
 if(f.text=="Back up"&&restoreButton!=null)restoreButton.IsEnabled=true;return;}}
 if(cmd=="save"){SaveOptions();info.Text=msg;return;}
 if(cmd=="play"){await Launch();info.Text=msg;refreshUpdates=onUpdates;}
 bool oldUpdates=onUpdates;int before=page;
 if(cmd.StartsWith("page "))page=int.Parse(cmd.Substring(5));
 onUpdates=refreshUpdates;refreshUpdates=false;
 if(last!=null&&before==page&&oldUpdates==onUpdates&&cmd.StartsWith("page "))return;
 painting=true;Build();bool[] enabled={true,true,demo||ReadPad(out _)>=0,true,true,true,true,true,true};
 var state=new State("Psi-Ops: The Mindgate Conspiracy",current,pages,page,enabled,msg,rows,false,null,null);
 Draw(state,before!=page||oldUpdates!=onUpdates);last=state;
 if(page==2&&!onUpdates)Live();
 }catch(Exception e){painting=false;await new ContentDialog{Title="Psi-Ops Toolkit Launcher",Content=e.Message,CloseButtonText="OK",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark}.ShowAsync();if(!ready){quit=true;Close();}return;}
 finally{painting=false;waiting=false;}
 if(demo)await Capture();}
}
public partial class Home {
 const string hudDigest="C9078E9C4437AD78B5735B5FB7FFC473334425AA811D43D4B03FA0F293263058";
 static readonly string[] levelIds={"00","01","02","03","04","05","06","25","50","60","61","97","99"};
 static string LevelFile(string id)=>Path.Combine("Data","levels","level"+id,"LEVEL"+id+"U.w32");
 static bool Supported(byte[] bytes)=>bytes.Length>=39996 && Convert.ToHexString(SHA256.HashData(bytes.AsSpan(108,39888)))==hudDigest;
 static int SupportedCount()=>levelIds.Count(id=>File.Exists(LevelFile(id))&&Supported(File.ReadAllBytes(LevelFile(id))));
 // Shift complete HUD groups in the game's 512-unit canvas. Leave the crosshair and subtitles alone.
 static byte[] Place(byte[] b,int shift,int inventory){
 if(!Supported(b)||shift<0||shift>426||inventory<0||inventory>426)throw new IOException("Unrecognized HUD layout.");
 foreach(var (offset,side) in new[]{(6124,-1),(8628,1),(14884,1),(15212,1),(15540,-1),(19056,-1),(2628,1)}){
 var value=BitConverter.ToSingle(b,offset);
 BitConverter.GetBytes(value+(offset==14884||offset==15212?inventory:shift)*side).CopyTo(b,offset);}
 return b;}
 static string Sum(byte[] b)=>Convert.ToHexString(SHA256.HashData(b));
 static void CheckLevel(string id){
 string path="Data";foreach(var part in new[]{"","levels","level"+id,"LEVEL"+id+"U.w32"}){
 if(part!="")path=Path.Combine(path,part);
 if(new FileInfo(path).LinkTarget!=null)throw new IOException("Linked level preserved.");}}

 static readonly (string name,string digest)[] logos={
("GS_logo.sfd","62F01CF0BBF6A1E271DEBA2392B3C897994CBCBCB0212ACC14BDA7E46B0B384A"),
("Havock.sfd","7D569974974E4FFDB0D3DC4B108C07C5646281992F4798DED6370AC9347FCA5F"),
("Legal.sfd","B4698D2AC8777F2D2CF68B7D430C63BD0AD1B89A14D8A1F306B4FC08906DF19D"),
("license.bik","BF6466A635B496760637FA0EB0FE270B64E3468954D7FA688E3C21481E46AA88"),
("LOGO.sfd","6B4FBBFC744A6CC65A67D16611E6182A9C5E1BFF96B4D843232E143F52BEDEE1"),
("nvidia.bik","10053456AC9AC282F80616A9BE4CDC8A659562867E030B4C63DD2E49DEB08259"),
("Opening Video.bik","159938FD8A7441B34B987877753A18C97165D65A5AC1083EE71F08BEBB4EB70E"),
("Psi_logo.sfd","9B976350E09391D9276524A37DB9FBEB5EE173D448A9AEE7946323A651073350"),
 };
 static void StartupMovies(bool skip){
 const string movies=@"Data\movies";
 if(!Directory.Exists(movies))return;
 if(Link("Data")||Link(movies))throw new IOException("Linked movie folder preserved.");
 foreach(var (name,digest) in logos){
 string path=Path.Combine(movies,name),saved=path+".toolkit-intro";
 if(new FileInfo(path).LinkTarget!=null||new FileInfo(saved).LinkTarget!=null)continue;
 if(skip){
 if(File.Exists(saved))throw new IOException("Intro file conflict: "+name);
 if(File.Exists(path)&&Hash(path)==digest)File.Move(path,saved);
 }else if(File.Exists(saved)&&Hash(saved)==digest){
 if(File.Exists(path))throw new IOException("Both intro copies preserved: "+name);
 File.Move(saved,path);
 }
 }}

 static void UndoHud(){
 foreach(var id in levelIds){
 string file=LevelFile(id),bak=file+".toolkit-original",record=file+".toolkit-state";
 if(!File.Exists(record))continue;
 CheckLevel(id);
 if(new FileInfo(record).LinkTarget!=null||new FileInfo(bak).LinkTarget!=null)throw new IOException("Linked HUD files preserved.");
 var parts=File.ReadAllLines(record);if(parts.Length!=3||!int.TryParse(parts[2],out int inv)||!int.TryParse(parts[1],out var delta))throw new IOException("Invalid HUD recovery record.");
 if(File.Exists(bak)){
 var orig=File.ReadAllBytes(bak);
 if(Sum(orig)!=parts[0]||Sum(Place(orig,delta,inv))!=Hash(file))throw new IOException("Level changed during play. Both copies preserved: "+file);
 try{File.Move(bak,file,true);}
 catch(IOException e){throw new IOException("Cannot restore "+file+" / "+e.Message,e);}
 catch(UnauthorizedAccessException e){throw new IOException("Close any program using "+file+" and reopen the toolkit. "+e.Message,e);}
 }
 if(Hash(file)!=parts[0])throw new IOException("Check the original level: "+file);
 string tmp=file+".toolkit-new";
 if(File.Exists(tmp)&&new FileInfo(tmp).LinkTarget==null&&Hash(tmp)==Sum(Place(File.ReadAllBytes(file),delta,inv)))File.Delete(tmp);
 File.Delete(record);
 }}
 [DllImport("user32.dll")]static extern int GetSystemMetrics(int index);
 void StageHud(){
 if(!opt.Wide||!opt.Hud||(!opt.HideBox&&opt.Spread==0))return;
 var size=Size(opt.Resolution);
 double aspect=(size?[0]??GetSystemMetrics(0))/(double)Math.Max(1,size?[1]??GetSystemMetrics(1));
 int max=(int)Math.Clamp(Math.Floor(192*aspect-256),0,426);
 if(max==0)return;
 int shift=(int)Math.Round(max*Math.Clamp(opt.Spread,0,100)/100d);
 int inventory=opt.HideBox?max:shift;
 foreach(string id in levelIds){
 string file=LevelFile(id);if(!File.Exists(file))continue;
 CheckLevel(id);
 var bytes=File.ReadAllBytes(file);if(!Supported(bytes))continue;
 string bak=file+".toolkit-original",record=file+".toolkit-state",tmp=file+".toolkit-new";
 if(new[]{bak,record,tmp}.Any(p=>File.Exists(p)||new FileInfo(p).LinkTarget!=null))throw new IOException("Check HUD recovery files: "+file);
 string digest=Sum(bytes);
 var edited=Place(bytes,shift,inventory);
 using(var writer=new StreamWriter(new FileStream(record,FileMode.CreateNew))) {writer.WriteLine(digest);writer.WriteLine(shift);writer.WriteLine(inventory);}
 using(var output=new FileStream(tmp,FileMode.CreateNew)){output.Write(edited);output.Flush(true);}
 if(Hash(file)!=digest)throw new IOException("Level changed during setup.");
 File.Replace(tmp,file,bak);
 }}
 static readonly string[] aa={"appdriven","off","2x","4x","8x"},af={"appdriven","trilinear","4","8","16"},ss={"unforced","2x"};
 void Graphics(){
 Range("HUD width","Move health and ammo towards the edges / percent of extra space",opt.Spread,0,100,x=>opt.Spread=x);
 Switch("Inventory edge fix","Keep hidden inventory icons outside the visible area. Requires HUD correction.",opt.HideBox,x=>opt.HideBox=x);
 var count=SupportedCount();
 Row("HUD compatibility",count==0?"No matching level files. Original data will be preserved.":count+" compatible levels / Changes apply during Play and revert on exit.");
 if(!Dg()){Row("Image quality","The optional filtering and sampling controls require a supported local dgVoodoo 2 installation.");return;}
 void Quality(string title,string hint,string key,string[] config,string[] labels,Action<string> apply){
 var n=Array.FindIndex(config,x=>string.Equals(x,key,StringComparison.OrdinalIgnoreCase));
 if(n<0){Row(title,"External setting preserved / "+key);return;}
 Choice(title,hint,labels[n],labels,x=>apply(config[Array.IndexOf(labels,x)]));}
 Quality("Texture filtering","Sharpen floors and surfaces viewed at an angle.",opt.Filter,af,new[]{"Game default","Trilinear","4× anisotropic","8× anisotropic","16× anisotropic"},x=>opt.Filter=x);
 Quality("Anti-aliasing","Smooth geometry edges. Higher levels use more GPU memory.",opt.Msaa,aa,new[]{"Game default","Off","2× MSAA","4× MSAA","8× MSAA"},x=>opt.Msaa=x);
 Quality("Supersampling","Experimental / 2× per axis renders four times as many pixels.",opt.Sampling,ss,new[]{"Native","2× per axis"},x=>opt.Sampling=x);
 Row("Performance","Keep the 60 FPS limit. Switch supersampling back to Native if shadows or effects break.");
 }
}

