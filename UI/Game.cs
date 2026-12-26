using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Diagnostics;
using System.Threading.Tasks;
using System.IO.Compression;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace Hub;
public partial class Home{
 const string W="scripts/NFSMostWanted.WidescreenFix.ini",X="scripts/NFS_XtendedInput.ini",E="scripts/NFSMWExtraOptionsSettings.ini",R="scripts/NFSMWHDReflections.ini",M="scripts/MWFixes.ini",S="! Portable Save/NFS Most Wanted/",G=S+"Settings.ini",B="LauncherData/Backups";
 const string current="1.0.3";
 static readonly string[] pages={"Overview","Display","Graphics","Reflections","Camera & HUD","Controller","Gameplay","Mods","Mod Finder","Saves","Dependencies"};
 static readonly string[] configs={W,G,R,E,M,X};
 static readonly Encoding enc=Encoding.Latin1;
 static string Read(string path)=>File.Exists(path)?enc.GetString(File.ReadAllBytes(path)):"";
 static Regex Pattern(string key)=>new(@"(?im)^([ \t]*"+Regex.Escape(key)+@"[ \t]*=[ \t]*)([^;\r\n/]*?)(?=[ \t]*(?:;|//|\r?$))");
 static string Get(string path,string key)=>Pattern(key).Match(Read(path)).Groups[2].Value.Trim();
 static string Change(string src,string key,string v){
 var p=Pattern(key);if(p.Matches(src).Count!=1)throw new IOException("Missing or duplicate setting: "+key);
 return p.Replace(src,m=>m.Groups[1].Value+v);}
 static bool Running()=>Process.GetProcessesByName("speed").Length>0;
 static void Guard(){if(Running())throw new IOException("Close speed.exe before changing files.");}
 static void Safe(string name){
 var root=Path.GetFullPath(".")+Path.DirectorySeparatorChar;var p=Path.GetFullPath(name);
 if(!p.StartsWith(root,StringComparison.OrdinalIgnoreCase)||name.Contains(':')||Path.IsPathRooted(name))throw new IOException("Invalid location.");
 while(p.Length>=root.Length){if((File.Exists(p)||Directory.Exists(p))&&File.GetAttributes(p).HasFlag(FileAttributes.ReparsePoint))throw new IOException("Linked folders are not supported.");p=Path.GetDirectoryName(p);}}
 static void PutFile(string path,byte[] bytes){
 Safe(path);if(bytes==null){File.Delete(path);return;}
 Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
 string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
 try{File.WriteAllBytes(temp,bytes);File.Move(temp,path,true);}finally{File.Delete(temp);}}
 static Dictionary<string,byte[]> Snapshot(IEnumerable<string> paths)=>paths.Distinct(StringComparer.OrdinalIgnoreCase).ToDictionary(f=>f,f=>{Safe(f);return File.Exists(f)?File.ReadAllBytes(f):null;});
 static string Backup(Dictionary<string,byte[]> data,string type){
 if(data.Count==0)throw new IOException("Nothing to back up.");
 string path=B+"/"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+" "+type+".zip";Safe(path);
 using var mem=new MemoryStream();
 using(var z=new ZipArchive(mem,ZipArchiveMode.Create,true))foreach(var pair in data){
 var e=z.CreateEntry(pair.Value==null?"absent/"+pair.Key:pair.Key,CompressionLevel.Fastest);
 if(pair.Value!=null){using var dst=e.Open();dst.Write(pair.Value);}}
 PutFile(path,mem.ToArray());return path;}
 static void Apply(Dictionary<string,byte[]> data,string type){
 if(data.Count==0)return;Guard();var old=Snapshot(data.Keys);Backup(old,type);Guard();
 try{foreach(var pair in data)PutFile(pair.Key,pair.Value);}
 catch{foreach(var pair in old)PutFile(pair.Key,pair.Value);throw;}}
 static IEnumerable<string> Profiles(){
 if(Directory.Exists(S))foreach(var d in Directory.GetDirectories(S)){string p=S+Path.GetFileName(d)+"/"+Path.GetFileName(d);Safe(p);if(File.Exists(p))yield return p;}}
 static void Restore(string file){
 var allowed=configs.Concat(Profiles()).Concat(mods.SelectMany(m=>m.Files)).Concat(mods.Select(m=>m.Path+".off")).ToHashSet(StringComparer.OrdinalIgnoreCase);
 var data=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);Safe(file);
 using var z=ZipFile.OpenRead(file);
 foreach(var e in z.Entries){bool absent=e.FullName.StartsWith("absent/");var p=absent?e.FullName[7..]:e.FullName;Safe(p);
 if(!allowed.Contains(p)&&!(Regex.IsMatch(p,@"^! Portable Save/NFS Most Wanted/[^/]+/[^/]+$")&&Path.GetFileName(p)==Path.GetFileName(Path.GetDirectoryName(p))&&!p.Contains('\\')&&!absent))throw new IOException("Unknown backup entry.");
 data.Add(p,absent?null:Bytes(e));}
 Apply(data,"Before restore");}
 Dictionary<(string file,string key),string> edits=new();
 Dictionary<string,string> originals=new();
 Dictionary<int,Func<string,Task>> actions=new();
 List<List<Field>> rows=new();int page;
 string message="Ready";bool onUpdates,refreshUpdates;
 static string Clean(string s)=>s??"";
 void Configure(string name){}
 void Live(){}
 void OpenUpdates(){if(waiting)return;onUpdates=true;Render(true);}
 Field F(string kind,string name,Func<string,Task> action=null,string[] items=null,double val=0,double min=0,double max=0,double step=0){
 int id=actions.Count;actions[id]=action;return new(id,kind,name,items,action!=null,min,max,step,val);}
 Field Act(string title,Action a)=>F("button",title,_=>{a();return Task.CompletedTask;});
 void Row(string name,string hint="",params Field[] fields)=>rows.Add(new[]{F("label",name),F("label",hint)}.Concat(fields).ToList());
 string Value(string f,string key)=>edits.GetValueOrDefault((f,key),Get(f,key));
 void Set(string file,string key,string value){
 if(!originals.ContainsKey(file))originals[file]=Read(file);
 if(Get(file,key)==value)edits.Remove((file,key));else edits[(file,key)]=value;
 message=edits.Count==0?"No pending changes":edits.Count+" pending changes";info.Text=message;}
 void Option(string f,string k,string label,string opts="",string hint="",double min=0,double max=0,double step=0){
 var v=Value(f,k);if(v=="")return;
 if(step>0){if(!double.TryParse(v,NumberStyles.Float,CultureInfo.InvariantCulture,out double n))return;
 Row(label,hint,F("slider",v,x=>{Set(f,k,x);return Task.CompletedTask;},null,n,min,max,step));}
 else if(opts=="")Row(label,hint,F("toggle",label,x=>{Set(f,k,x);if(k=="DisableMotionBlur"&&Get(G,"g_MotionBlurEnable")!="")Set(G,"g_MotionBlurEnable",x=="1"?"0":"1");return Task.CompletedTask;},null,v=="1"?1:0));
 else{var a=opts.Split('|');var values=a.Select(x=>x.Split('=')[0]).ToArray();var names=a.Select(x=>x.Split('=').Last()).ToArray();
 Row(label,hint,F("drop",v,x=>{Set(f,k,values[Array.IndexOf(names,x)]);return Task.CompletedTask;},names,Array.IndexOf(values,v)));}}
 void Tog(string f,string pairs){foreach(var p in pairs.Split('|')){var a=p.Split(':');Option(f,a[0],a[1]);}}
 void Num(string f,string k,string name,double lo,double hi,double by)=>Option(f,k,name,"","",lo,hi,by);
 void SaveChanges(){
 var d=new Dictionary<string,byte[]>();
 foreach(var group in edits.GroupBy(x=>x.Key.file)){
 var s=Read(group.Key);if(s!=originals[group.Key])throw new IOException("Configuration changed externally. Discard edits and reload.");
 foreach(var pair in group)s=Change(s,pair.Key.key,pair.Value);
 d[group.Key]=enc.GetBytes(s);}
 Apply(d,"Settings");ClearEdits();message=d.Count>0?"Settings saved with backup":"No changes to save";}
 void ClearEdits(){edits.Clear();originals.Clear();}
 void RequireClean(){if(edits.Count!=0)throw new IOException("Save or discard pending settings first.");Guard();}
 void Preset(bool high){
 foreach(var item in new (string f,string k,string v)[]{(W,"FixHUD","1"),(W,"FixFOV","1"),(W,"Scaling","2"),(W,"SkipIntro","1"),(W,"WindowedMode","4"),(W,"ShadowsFix","1"),(W,"ImproveShadowLOD","1"),(W,"ShadowsRes",high?"4096":"2048"),(W,"AutoScaleShadowsRes","1"),(W,"ForceHighSpecAudio","1"),(W,"DisableMotionBlur","1"),(G,"g_MotionBlurEnable","0"),(G,"g_WorldLodLevel","3"),(G,"g_CarLodLevel","1"),(G,"g_VisualTreatment","1"),(G,"g_RainEnable","1"),(R,"HDReflections","1"),(R,"ImproveReflectionLOD","1"),(R,"VehicleScale",high?"1.5":"1.0"),(R,"RoadScale","1.0"),(R,"MirrorScale","1.0"),(W,"ImproveGamepadSupport",mods[2].Active?"0":"1")})
 if(Get(item.f,item.k)!="")Set(item.f,item.k,item.v);}
 async Task<bool> Confirm(string heading,string note,string yes){
 var dlg=new ContentDialog{Title=heading,Content=note,PrimaryButtonText=yes,CloseButtonText="Cancel",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark};
 return await dlg.ShowAsync()==ContentDialogResult.Primary;}
 static void Open(string path)=>Process.Start(new ProcessStartInfo(path){UseShellExecute=true});
 void CheckPlay(){
 if(!File.Exists("speed.exe")||!mods[0].Active||!mods[1].Active||Get(W,"CustomUserFilesDirectoryInGameDir")!="! Portable Save"||Get(W,"WriteSettingsToFile")!="1"||!File.Exists(G))throw new IOException("Portable setup incomplete. Check Dependencies.");
 if(mods[2].Active&&Get(W,"ImproveGamepadSupport")!="0")throw new IOException("Select Use Xtended Input on Overview and save first.");}
 async Task Dispatch(string cmd){
 if(waiting)return;waiting=true;
 try{
 if(cmd=="quit"){if(edits.Count==0||await Confirm("Discard unsaved changes?","Your saved settings will stay intact.","Discard")){quit=true;Close();}return;}
 if(cmd.StartsWith("set ")){var p=cmd.Split(' ');var id=int.Parse(p[1]);var x=Encoding.UTF8.GetString(Convert.FromBase64String(p[2]));
 var a=actions[id];if(a!=null)await a(x);if(x!="")return;}
 if(cmd.StartsWith("page ")){page=int.Parse(cmd[5..]);onUpdates=false;}
 if(cmd=="refresh"){if(edits.Count>0&&!await Confirm("Reload settings?","Discard your pending edits.","Reload"))return;ClearEdits();message="Reloaded";}
 if(cmd=="save"||cmd=="play"){Guard();SaveChanges();}
 if(cmd=="play"){if(mods[2].Active&&Get(W,"ImproveGamepadSupport")!="0"){if(!await Confirm("Use Xtended Input?","Turn off duplicate gamepad handling in Widescreen Fix and keep dynamic prompts. Your current INI will be backed up.","Apply and play"))return;Set(W,"ImproveGamepadSupport","0");SaveChanges();}CheckPlay();Backup(Snapshot(Profiles().Append(G)),"Before play");Render(false,true);
 using var game=Process.Start(new ProcessStartInfo(Path.GetFullPath("speed.exe")){WorkingDirectory=Environment.CurrentDirectory,UseShellExecute=false});
 await game.WaitForExitAsync();message="Game exited • "+game.ExitCode;}
 Render(cmd.StartsWith("page ")||cmd=="init");
 }catch(Exception e){message=e.Message;Render(false);info.Text=message;}
 finally{waiting=false;}}
 void Render(bool top,bool busy=false){
 actions.Clear();rows=new();BuildRows();painting=true;
 try{var s=new State("NFS Most Wanted • Black Edition",current,pages,page,pages.Select(_=>true).ToArray(),message,rows,busy,"","");Draw(s,top);last=s;}finally{painting=false;}}

 void BuildRows(){
 switch(page){
 case 0:
 Row("Black Edition   /   2005",mods.Count(m=>m.Active)+" components active    •    "+Profiles().Count()+" local profiles    •    "+(File.Exists("speed.exe")?"speed.exe detected":"Extract the launcher beside speed.exe"));
 Row("Original look","Native borderless, correct FOV, HD reflections, skip intro and high quality audio. Quality increases shadow and vehicle reflection resolution.",Act("Balanced",()=>Preset(false)),Act("Quality",()=>Preset(true)));
 if(mods[2].Active&&Value(W,"ImproveGamepadSupport")!="0")Row("Two gamepad handlers","Keep dynamic prompts and let Xtended Input handle the pad.",Act("Use Xtended Input",()=>Set(W,"ImproveGamepadSupport","0")));
 Row("Portable progress",S,Act("View saves",()=>page=9));
 Row("Community fixes","Find and compare official releases. No vehicle packs or reshades.",Act("Mod Finder",()=>page=8));
 Row("Pending changes",edits.Count==0?"Your current settings are intact.":string.Join("\n",edits.Select(x=>x.Key.key+"    "+Get(x.Key.file,x.Key.key)+" → "+x.Value)),Act("Discard edits",()=>{ClearEdits();message="Edits discarded";}));
 break;
 case 1:
 Row("Native resolution","Borderless fullscreen follows the desktop, including 2560 × 1440 and 5120 × 2160. Use Windows to choose the active display size.",Act("Display settings",()=>Open("ms-settings:display")));
 Option(W,"WindowedMode","Display mode","0=Fullscreen|1=Borderless|2=Window|3=Resizable|4=Borderless fullscreen|5=Stretched");
 Option(W,"SimRate","Simulation rate","-1=Monitor refresh|-2=Double refresh|0=Game default|60|90|120|144|165|180|240","Controls timing independently of a frame limiter.");
 Tog(G,"g_VSyncOn:Vertical sync");Tog(W,"SkipIntro:Skip startup videos|ForceHighSpecAudio:High quality audio");
 Option(W,"FMVWidescreenMode","Cutscenes","0=Original|1=Crop to 16:9|2=Stretch");Tog(W,"AutoFitFMV:Fit videos to screen");Num(W,"FMVScale","Video scale",0.5,1.5,.05);break;
 case 2:
 Option(W,"ShadowsRes","Shadow resolution","1024|2048|4096|8192");
 Tog(W,"ShadowsFix:Shadow corrections|ImproveShadowLOD:Shadow detail|AutoScaleShadowsRes:Adapt shadows to aspect ratio|ForceSharpShadows:Sharp shadows|DisableMotionBlur:Disable motion blur|LightStreaksEnable:Light streaks|ConsoleGamma:Console gamma");
 Num(W,"RainDropletsScale","Rain droplet scale",.1,2,.05);
 Tog(G,"g_RainEnable:Rain|g_ParticleSystemEnable:Particles|g_VisualTreatment:Original visual treatment|g_CarLodLevel:High vehicle detail");
 Option(G,"g_WorldLodLevel","World detail","0|1|2|3");Option(G,"g_TextureFiltering","Texture filtering","0|1|2");Option(G,"g_FSAALevel","Anti-aliasing level","0|1|2|3");break;
 case 3:
 Tog(R,"HDReflections:HD reflections|ImproveReflectionLOD:Improve reflection detail|OptimizeRenderDistance:Optimize render distance|RestoreVisualTreatment:Original colour treatment|RestoreShaders:Restore shaders|RestoreShadows:Reflect shadows|RestoreDetails:Restore details|RestoreBackfaceCulling:Backface culling|ExpandMemoryPool:Expand memory pool");
 foreach(var key in new[]{"Vehicle","Road","Mirror"})Num(R,key+"Scale",key+" resolution scale",.5,2,.25);Num(R,"VehicleReflectionBrightness","Vehicle reflection brightness",.25,2,.05);break;
 case 4:
 Tog(W,"FixFOV:Correct field of view|FixHUD:Correct HUD proportions");Option(W,"Scaling","FOV scaling","0=Original|1=Xbox 360|2=Hor+");
 Option(W,"HudAspectRatioConstraint","HUD constraint","Auto|16:9|21:9|32:9");Num(W,"FEScale","Menu scale",.5,1.5,.05);
 Tog(W,"AutoFitFE:Fit menus to display|Enable:Free camera look|InvertLook:Invert camera|OnlyAllowHorizontalStickMovement:Horizontal stick only|FixNOSTrailLength:Correct nitrous trails");
 Num(W,"CameraReturnTimeout","Camera return delay",0,10,.25);Num(W,"CameraReturnSpeed","Return speed",.5,6,.25);Num(W,"StickLookSensitivity","Stick sensitivity",.1,4,.1);Num(W,"MouseLookSensitivity","Mouse sensitivity",.1,4,.1);break;
 case 5:
 Option(W,"ImproveGamepadSupport","Widescreen Fix input","0=Off|1=Xbox|2=PlayStation|3=No icons","Set to Off while Xtended Input is active.");
 Option(X,"ControllerIconMode","Button icons","0=Xbox One|1=PlayStation 4|2=Xbox 360|3=PlayStation 3");Option(X,"FirstControlDevice","Initial input","0=Keyboard|1=Controller");
 Tog(X,"UseDynamicFEngSwitching:Switch prompts automatically|ConfineMouse:Confine cursor|UseCustomCursor:Game cursor");
 Num(X,File.Exists(XDefault)?"PercentLS":"DeadzonePercentLS","Left stick deadzone",0,.95,.01);Num(X,File.Exists(XDefault)?"PercentRS":"DeadzonePercentRS","Right stick deadzone",0,.95,.01);
 foreach(var key in new[]{"GAS","BRAKE","HANDBRAKE","NOS","GAMEBREAKER","SHIFTUP","SHIFTDOWN","RESET"}){
 var k="GAMEACTION_"+key;var hits=Pattern(k).Matches(Read(File.Exists(XDefault)?XDefault:X));if(hits.Count==2)Row(key.Replace('_',' '),hits[0].Groups[2].Value.Replace("XINPUT_GAMEPAD_","")+"    /    "+hits[1].Groups[2].Value);}
 if(File.Exists(X))Row("Advanced mappings","Save before editing. Per-profile maps are stored in scripts/XtendedInputMaps.",Act("Edit mappings",()=>{RequireClean();Backup(Snapshot(new[]{X}),"Input");Process.Start("notepad.exe","\""+Path.GetFullPath(X)+"\"");}));break;
 case 6:
 Tog(E,"ForceBlackEdition:Black Edition content|ShowSubs:Subtitles|EnableSound:Sound|EnableMusic:Music|ShowHUDOnLookBack:HUD when looking back|ReplayBlacklistRaces:Replay Blacklist races|ShowPercentOn1LapRaces:Single lap progress|AllowLongerProfileNames:Longer profile names|DisappearingWheelsFix:Disappearing wheels fix|HelicopterBountyFix:Helicopter bounty fix|ZeroBountyFix:Zero bounty fix|DDayFix:D-Day fix|BustedNISFix:Busted cinematic fix");
 Tog(M,"StabilityFixes:Stability fixes");Option(M,"PreventPurecall","R6025 prevention","","MWFixes warns this can affect police roadblocks.");break;
 case 7:
 foreach(var m in mods){
 var btn=m.Active?"Disable":"Enable";
 Row(m.Name,m.Local+"   •   "+m.Note,m.Core||(!m.Active&&!File.Exists(m.Path+".off"))?Array.Empty<Field>():new[]{Act(btn,()=>{RequireClean();string a=m.Path,b=a+".off";if(!m.Active)(a,b)=(b,a);if(m==mods[10]&&m.Active&&mods[11].Active)throw new IOException("Disable Camera Settings first.");if(m==mods[11]&&!m.Active&&!mods[10].Active)throw new IOException("Enable Custom Menus first.");if(File.Exists(b))throw new IOException("Destination exists.");Safe(a);Apply(new(){[a]=null,[b]=File.ReadAllBytes(a)},"Plugins");message=m.Name+" changed";})});}
 break;
 case 9:
 Row("Save profiles","Automatic snapshots before Play. Restore merges saved files and preserves newer profiles.",Act("Back up now",()=>{Guard();Backup(Snapshot(Profiles().Concat(configs.Where(File.Exists))),"Manual");message="Backup complete";}),Act("Open folder",()=>{if(Directory.Exists(S))Open(Path.GetFullPath(S));}));
 foreach(var f in Profiles())Row(Path.GetFileName(f),File.GetLastWriteTime(f).ToString("dd MMM yyyy   HH:mm")+"    •    "+new FileInfo(f).Length+" bytes");
 if(Directory.Exists(B)){Row("Backup history","Restoring creates a fresh rollback copy.",Act("All backups",()=>Open(Path.GetFullPath(B))));foreach(var f in Directory.GetFiles(B,"*.zip").OrderDescending().Take(50))Row(Path.GetFileNameWithoutExtension(f),"",F("button","Restore",async _=>{RequireClean();if(await Confirm("Restore this backup?",Path.GetFileName(f),"Restore")){Restore(f);message="Backup restored";}}));}break;
 case 10:
 try{CheckPlay();Row("Portable setup","Configured for local settings and saves.");}catch(Exception e){Row("Check required",e.Message);}
 foreach(var f in new[]{"speed.exe","dinput8.dll","GLOBAL/GlobalB.lzc","LANGUAGES/English.bin","GLOBAL/XtendedInputButtons.tpk"}.Concat(configs))Row(f,File.Exists(f)?new FileInfo(f).Length.ToString("N0")+" bytes":"Missing");
 foreach(var f in new[]{"d3dx9_26.dll","vcruntime140.dll","msvcp140.dll"})Row(f,File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),f))||File.Exists(f)?"Detected (x86)":"Not found");break;
 }
 if(rows.Count==0&&page!=8)Row("No matching settings","Check your installed components under Dependencies.");}
}




