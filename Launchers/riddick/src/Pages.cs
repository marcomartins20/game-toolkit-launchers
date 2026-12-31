using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Collections.Generic;
partial class R {
 static string[] Mode(){var a=((video.Get("VID_MODE")=="desktop"||options.Get("KeepMode","1")=="1"&&options.Get("Exclusive")!="")?options.Get("Exclusive","1920 1080 32 60"):video.Get("VID_MODE","1920 1080 32 60")).Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);return a.Length==4&&a.All(x=>Int(x,0)>0)?a:new[]{"1920","1080","32","60"};}
 static string ModeText(){if(Desktop)return options.Get("Window")=="2"?"Borderless desktop":"Windowed desktop";var a=Mode();return a[0]+" × "+a[1]+"  /  "+a[3]+" Hz";}
 static void ModeSet(int w,int h,int hz){
   options.Put("Window","0");options.Put("Exclusive",w+" "+h+" 32 "+hz);video.Put("VID_MODE",w+" "+h+" 32 "+hz);
   video.Put("VID_DWIDTH",w.ToString());video.Put("VID_DHEIGHT",h.ToString());
 }
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplaySettings(string name,int i,IntPtr data);
 static int[] Screen(int index){
   var p=Marshal.AllocHGlobal(220);
   try{Marshal.Copy(new byte[220],0,p,220);Marshal.WriteInt16(p,68,220);
   if(!EnumDisplaySettings(null,index,p))return null;
   return new[]{Marshal.ReadInt32(p,172),Marshal.ReadInt32(p,176),Marshal.ReadInt32(p,184)};
   }finally{Marshal.FreeHGlobal(p);}
 }
 static IEnumerable<int[]> DisplayModes(){
   for(int index=0;;index++){
     var mode=Screen(index);
     if(mode==null)yield break;
     if(mode[0]>0&&mode[1]>0&&mode[2]>1)yield return mode;
   }
 }
 sealed class DisplayResolution {
   public readonly int width,height;
   public readonly SortedSet<int> rates;
   public DisplayResolution(int w,int h,IEnumerable<int> refresh){
     width=w;height=h;rates=new SortedSet<int>(refresh);
   }
   public string Label{
     get{
       bool tested=(width==3440&&height==1440)||(width==5120&&height==2160);
       return width+" × "+height+(tested?" / Tested":"");
     }
   }
 }
 static DisplayResolution[] Resolutions(IEnumerable<int[]> modes){
   // Group by pixel dimensions, independently of refresh, bit depth and driver order.
   return modes.GroupBy(m=>new{width=m[0],height=m[1]})
     .OrderByDescending(group=>group.Key.width).ThenByDescending(group=>group.Key.height)
     .Select(group=>new DisplayResolution(group.Key.width,group.Key.height,group.Select(m=>m[2]))).ToArray();
 }
 static SortedSet<int> Rates(int w,int h){
   return new SortedSet<int>(DisplayModes().Where(m=>m[0]==w&&m[1]==h).Select(m=>m[2]));
 }
 static void Performance(bool restore){
   string[] keys={"R_ANTIALIAS","XR_SSAO","VID_VSYNC"};
   foreach(string key in keys){
     if(!restore)options.Put("Previous_"+key,video.Get(key,"0"));
     video.Put(key,restore?options.Get("Previous_"+key,"0"):"0");
   }
   options.Put("PerformanceBackup",restore?"0":"1");
 }
 static Border Stat(string icon,string title,string hint,Action a){
   var c=new StackPanel();c.Children.Add(Icon(icon,21,amber));
   var t=T(title,15,text,true);t.Margin=new Thickness(0,12,0,3);c.Children.Add(t);c.Children.Add(T(hint,12,dim));
   var b=Box(c,tile,11,16);b.Margin=new Thickness(0,0,9,0);
   b.Cursor=System.Windows.Input.Cursors.Hand;b.MouseEnter+=(s,e)=>b.Background=B("#313138");b.MouseLeave+=(s,e)=>b.Background=B(tile);b.MouseLeftButtonUp+=(s,e)=>Try(a);
   return b;
 }
 static void Go(int n){page=n;Render();}
 static void Home(){
   var art=At(@"LauncherContent\Background.png");
   var hero=new Grid{Height=248};
   if(File.Exists(art)){
     var img=new BitmapImage();img.BeginInit();img.CacheOption=BitmapCacheOption.OnLoad;
     using(var f=File.OpenRead(art)){img.StreamSource=f;img.EndInit();}
     hero.Background=new ImageBrush(img){Stretch=Stretch.UniformToFill,AlignmentX=AlignmentX.Right};
   }
   hero.SizeChanged+=(s,e)=>hero.Clip=new RectangleGeometry(new Rect(0,0,hero.ActualWidth,hero.ActualHeight),14,14);
   var fade=new LinearGradientBrush(new GradientStopCollection{new GradientStop(Color.FromArgb(0,10,9,12),.4),new GradientStop(Color.FromArgb(245,10,9,12),1)},90);
   hero.Children.Add(new Border{Background=fade});
   var header=new StackPanel{VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(22,0,12,19)};
   header.Children.Add(T("THE CHRONICLES OF RIDDICK     /     2009",11,amber,true));
   var headline=T("Escape from Butcher Bay  +  Dark Athena",24,text,true);headline.Margin=new Thickness(0,3,0,0);header.Children.Add(headline);
   hero.Children.Add(header);rows.Children.Add(hero);
   var stats=GridOf(0,0,0);stats.Margin=new Thickness(0,14,-9,2);
   bool complete=known.Keys.All(n=>File.Exists(Path.Combine(bin,n)));
   Put(stats,Stat("\uE9D9",complete?"Engine detected":"Check game files",options.Get("Short","1")=="1"?"Short path enabled":"Full path enabled",()=>Go(8)),0);
   Put(stats,Stat("\uE7F4",ModeText(),video.Get("VID_VSYNC")=="1"?"OpenGL   •   VSync on":"OpenGL   •   VSync off",()=>Go(1)),1);
   Put(stats,Stat("\uE74E","Portable saves",Profiles().Length+(Profiles().Length==1?" profile":" profiles")+"   •   "+Sets().Length+(Sets().Length==1?" backup":" backups"),()=>Go(7)),2);
   rows.Children.Add(stats);
   Row("General preset","Match fullscreen refresh and the NVIDIA frame limit. Choose your resolution separately.",Btn("Open Display",()=>Go(1)));
   Section("CAMPAIGNS");
   foreach(string key in new[]{"EFBB","AODA"}){
     int count=profile==null?0:Directory.GetFiles(Path.GetDirectoryName(profile),key+"_*").Length;
     var tag=T(user.Get("GAME_FINISHED_"+key)=="1"?"Completed":count>0?"In progress":"New game",12,mint,true);
     Row(key=="EFBB"?"Escape from Butcher Bay":"Assault on Dark Athena",count+" chapter saves",tag,key=="EFBB"?"\uE72E":"\uE7C1");
   }
   Note("Choose your campaign in the game menu. Local progress is backed up before launch.");
   var actions=GridOf(0,0,0);actions.Margin=new Thickness(-3,6,-3,0);
   Put(actions,Btn("Run system check",()=>Go(8)),0);Put(actions,Btn("Manage fixes",()=>Go(3)),1);Put(actions,Btn("View backups",()=>Go(7)),2);rows.Children.Add(actions);
 }
 // Resolution is independent. Use desktop timing when possible and never invent a display mode.
 static int ProfileRate(SortedSet<int> rates,int desktopHz){
   if(rates.Count==0)return 0;
   if(desktopHz<=1)return rates.Max;
   int hz=rates.Where(rate=>rate<=desktopHz).LastOrDefault();
   return hz>0?hz:rates.Min;
 }
 static int ApplyProfile(int width,int height,int refresh){
   int hz=ProfileRate(Rates(width,height),refresh);
   Check(hz>0,"This display does not report that resolution.");
   ModeSet(width,height,hz);
   video.Put("VID_PIXELASPECT","-1.000000");
   options.Put("KeepMode","1");options.Put("DPI","1");
   return hz;
 }
 static Dictionary<string,string> GeneralVideo(){
   var values=new Dictionary<string,string>{
     {"VID_PIXELASPECT","-1.000000"},{"VID_VSYNC","0"},{"R_ANTIALIAS","0"},{"XR_SSAO","0"},
     {"XR_MOTIONBLUR_DOF","0"},{"XR_CHARSHADOWS","1"},{"R_ANISOTROPY","1.000000"}
   };
   for(int i=0;i<16;i++)values.Add("R_PICMIP"+i,"0");
   return values;
 }
 sealed class GeneralPreset {
   public readonly int width,height,hz,desktopHz,fps,threaded;
   public readonly int? present;
   public readonly bool nv;
   public readonly DisplayResolution[] resolutions;
   public readonly DisplayResolution current;
   public GeneralPreset(int[] screen,string[] mode,bool available,int cap,int threads,int? method,DisplayResolution[] supported=null){
     nv=available;fps=cap;threaded=threads;present=method;
     width=Desktop&&screen!=null?screen[0]:int.Parse(mode[0]);
     height=Desktop&&screen!=null?screen[1]:int.Parse(mode[1]);
     desktopHz=screen==null?0:screen[2];
     resolutions=supported??Resolutions(DisplayModes());
     current=resolutions.FirstOrDefault(c=>c.width==width&&c.height==height);
     hz=current==null?0:ProfileRate(current.rates,desktopHz);
   }
   public bool Matches(){
     if(hz==0||Desktop||options.Get("KeepMode","1")!="1"||options.Get("DPI","1")!="1")return false;
     string mode=width+" "+height+" 32 "+hz;
     if(options.Get("Exclusive")!=mode||video.Get("VID_MODE")!=mode||video.Get("VID_DWIDTH")!=width.ToString()||video.Get("VID_DHEIGHT")!=height.ToString())return false;
     if(!GeneralVideo().All(pair=>video.Get(pair.Key)==pair.Value))return false;
     return !nv||(DriverValue(Nv.Fps,fps)==hz&&DriverValue(Nv.Threaded,threaded)==-1
       &&(!present.HasValue||DriverValue(Nv.PresentMethod,present.Value)==-1));
   }
   public void Apply(){
     Closed();
     Check(hz>0&&Rates(width,height).Contains(hz),"Display modes changed. Refresh Display and choose a supported resolution.");
     ApplyProfile(width,height,hz);
     foreach(var pair in GeneralVideo())video.Put(pair.Key,pair.Value);
     if(nv){
       StageDriver(Nv.Fps,fps,hz);
       StageDriver(Nv.Threaded,threaded,-1);
       if(present.HasValue)StageDriver(Nv.PresentMethod,present.Value,-1);
     }
     advancedUnlocked=false;
   }
   public void ChangeResolution(int w,int h){
     // Recheck the device on selection in case the display changed while the menu was open.
     bool follow=Matches();
     int target=ApplyProfile(w,h,desktopHz);
     if(follow&&nv)StageDriver(Nv.Fps,fps,target);
   }
 }
 static void GeneralRow(GeneralPreset preset){
   bool matches=preset.Matches(),supported=preset.hz>0;
   string action=!supported?"Unavailable":matches?(Dirty?"Selected":preset.nv?"Active":"Video active"):preset.nv?"Use preset":"Use video only";
   var button=Btn(action,()=>{preset.Apply();Render(false);});
   button.IsEnabled=supported&&!matches;
   string hint;
   if(!supported)hint="Windows does not list this resolution. Choose a supported fullscreen resolution below.";
   else{
     hint="Fullscreen at "+preset.hz+" Hz. ";
     hint+=preset.nv?"NVIDIA limit "+preset.hz+" FPS. Driver default for threading"+(preset.present.HasValue?" and presentation. ":". "):"NVIDIA limit unavailable. ";
     hint+="Highest textures, character shadows on. VSync, AA, SSAO, blur and depth of field off.";
     if(preset.desktopHz>1&&preset.hz!=preset.desktopHz)hint+=" This resolution does not support "+preset.desktopHz+" Hz.";
   }
   Row("General preset",hint,button);
 }
 static void FullscreenRow(GeneralPreset preset){
   var choices=preset.resolutions;
   string selected=Desktop||preset.current==null?"Choose resolution":preset.current.Label;
   if(choices.Length==0){
     var unavailable=Btn("Unavailable",()=>{});unavailable.IsEnabled=false;
     Row("Fullscreen resolution","No display modes found. Check the primary display and select Refresh.",unavailable);
     return;
   }
   string hint=choices.Length+(choices.Length==1?" resolution":" resolutions")+" available on this display. “Tested” means we verified the fullscreen size in the game. Graphics settings stay the same.";
   if(!Desktop&&preset.current==null)hint="The saved resolution is unavailable on this display. Choose a listed size before playing.";
   if(Desktop)hint="Choosing a resolution switches the game to fullscreen. Windows keeps its desktop resolution.";
   Row("Fullscreen resolution",hint,Drop(selected,choices.Select(c=>c.Label).ToArray(),i=>{
     Check(i>=0&&i<choices.Length,"Refresh Display and choose a listed resolution.");
     preset.ChangeResolution(choices[i].width,choices[i].height);
   },244));
 }
 static void Display(){
   int fps,threaded;int? present;bool nv=ReadDriver(out fps,out threaded,out present);
   var m=Screen(-1);var a=Mode();
   var preset=new GeneralPreset(m,a,nv,fps,threaded,present);
   GeneralRow(preset);
   FullscreenRow(preset);
   Note("Exit before changing resolution. In-game changes can shift or crop the image. Stutters may persist. If audio breaks up or gravity feels wrong, try a 60 FPS cap and keep VSync off.");
   Protection();
   if(nv)DriverPanel(fps,threaded,present);
   else {
     Note("NVIDIA profile unavailable. Use a per-game cap in your GPU control panel.");
     if(driverEdits.Count!=0)Row("Pending NVIDIA changes","Discard before saving without the driver.",Btn("Discard changes",()=>{ClearDriverEdits();Render(false);}));
   }
   Section("DISPLAY OPTIONS");
   Pick(options,"Window","Display mode",new[]{"Fullscreen","Windowed desktop","Borderless desktop"},"Keep Fullscreen. Borderless left a 59 px gap at 5K2K. Desktop modes use the Windows resolution.",i=>{if(i!=0&&video.Get("VID_MODE")!="desktop")options.Put("Exclusive",String.Join(" ",Mode()));if(i==0)ModeSet(int.Parse(a[0]),int.Parse(a[1]),int.Parse(a[3]));},risky:true);
   var log=Path.Combine(data,"Display.log");
   try{
     if(File.Exists(log)&&new FileInfo(log).Length<512){
       var result=System.Text.RegularExpressions.Regex.Match(File.ReadAllText(log),@"^(\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d) (Matched|Unresolved|Failed) client (\d+x\d+) at (-?\d+,-?\d+) style [A-F0-9]+ target (\d+x\d+)");
       if(result.Success)Note("Last window check ("+result.Groups[1].Value.Replace('T',' ')+")   •   "+result.Groups[3].Value+" at "+result.Groups[4].Value+"  /  target "+result.Groups[5].Value+(result.Groups[2].Value=="Matched"?"   •   Matched":"   •   Check size and position. Try Fullscreen."));
     }
   }catch(IOException){}catch(UnauthorizedAccessException){}
   if(!Desktop){
   Note("Keep Auto aspect. For 16:9 on ultrawide, use aspect ratio scaling in your GPU settings. Side bars are expected. Alt+Tab may minimise the game.");
   if(m!=null)Row("Desktop",m[0]+" × "+m[1]+" • "+m[2]+" Hz",Btn("Use desktop",()=>{preset.ChangeResolution(m[0],m[1]);Render(false);}),"\uE7F4");
   var rates=preset.current==null?new SortedSet<int>():preset.current.rates;
   if(rates.Count>0&&!rates.Contains(int.Parse(a[3])))Note("Selected refresh unavailable. Choose a listed rate or use desktop.");
   Flag(options,"KeepMode","Keep launcher resolution","Keep on. Turning this off lets in-game changes override your next launch.",true,risky:true);
   string[] hz=rates.Select(x=>x+" Hz").ToArray();
   if(hz.Length>0)RiskRow("Refresh rate","The general preset follows desktop Hz when supported. Manual refresh changes leave the FPS limit alone.",Drop(a[3]+" Hz",hz,i=>ModeSet(int.Parse(a[0]),int.Parse(a[1]),rates.ElementAt(i))));
   }else Note("Borderless is experimental. At 5120 × 2160 the game can leave 59 pixels uncovered or shift the image. Use Fullscreen if this happens.");
   Flag(options,"DPI","Application DPI scaling","Keep on. Windows scaling can crop or shift the image.",true,risky:true);
   Flag(video,"VID_VSYNC","Vertical sync","Keep off. VSync can add mouse delay, especially at 60 Hz. You may see tearing with it off.",risky:true);
   bool restore=options.Get("PerformanceBackup")=="1";
   RiskRow("Frame pacing test","AA "+video.Get("R_ANTIALIAS","0")+"× / SSAO "+video.Get("XR_SSAO","0")+" / VSync "+(video.Get("VID_VSYNC")=="1"?"on":"off")+(restore?". Restoring can bring back stutter or delay.":". Turns all three off. Tearing is possible."),Btn(restore?"Restore settings":"Try lower load",()=>{Performance(restore);Render(false);}));
   Section("STARTUP PRESETS");
   RiskRow("Safe video mode","Recovery only. 1080p at 60 Hz with VSync can add mouse lag. AA and SSAO off.",Btn("Use preset",()=>{ModeSet(1920,1080,60);video.Put("VID_VSYNC","1");video.Put("XR_SSAO","0");video.Put("R_ANTIALIAS","0");Render(false);}));
 }
 static void Graphics(){
   Note("The general preset keeps AA and ambient occlusion off at every resolution. The game supports only one at a time. Neither setting guarantees smooth motion.");
   Protection();
   RiskRow("Graphics comparison","Enabling either effect can increase frame times. VSync stays unchanged.",Drop("Choose effect",new[]{"Both off","AA 2×","AA 4×","SSAO medium","SSAO high"},i=>{
     video.Put("R_ANTIALIAS",i==1?"2":i==2?"4":"0");
     video.Put("XR_SSAO",i==3?"2":i==4?"3":"0");
   }));
   Pick(video,"XR_SSAO","Ambient occlusion",new[]{"Off","Low","Medium","High"},"Keep off. SSAO adds GPU load and disables AA.",i=>{if(i>0)video.Put("R_ANTIALIAS","0");},risky:true);
   var aa=new[]{"0","2","4","8","16"};RiskRow("Anti-aliasing","Keep off. AA can slow this game and disables SSAO.",Drop(video.Get("R_ANTIALIAS","0")=="0"?"Off":video.Get("R_ANTIALIAS")+"×",new[]{"Off","2×","4×","8×","16×"},i=>{video.Put("R_ANTIALIAS",aa[i]);if(i>0)video.Put("XR_SSAO","0");}));
   Level(video,"R_ANISOTROPY","Anisotropic filtering",1);
   Pick(video,"R_PICMIP0","Texture quality",new[]{"Highest","High","Medium","Low"},"Applies to all 16 texture groups.",i=>{for(int j=1;j<16;j++)video.Put("R_PICMIP"+j,i.ToString());});
   Flag(video,"XR_MOTIONBLUR_DOF","Motion blur and depth of field","Keep off for clarity. This switch adds blur while turning and enables depth of field.",true,risky:true);
   Flag(video,"XR_CHARSHADOWS","Character shadows","",true);
   Section("CALIBRATION");Level(video,"VID_GAMMA","Gamma");Level(video,"VID_BRIGHTNESS","Brightness");Level(video,"VID_BLACKLEVEL","Black level");
 }
 static bool NeedsProfile(){
   if(profile!=null)return false;Note("Create a profile in the game first. It will appear here after you exit.");return true;
 }
 static void Sound(){
   if(NeedsProfile())return;
   Section("AUDIO");
   Note("Crackling or missing dialogue? Try a 60 FPS limit in Display and restart the game. Keep your monitor at its usual refresh rate. Volume controls do not fix dropouts.");
   Level(user,"SND_VOLUMESFX","Effects",1);Level(user,"SND_VOLUMEMUSIC","Music",1);Level(user,"SND_VOLUMEDIALOGUE","Dialogue",1);
   Level(user,"SND_LFEVOLUME","Bass channel",0);Level(user,"SND_LFECUTOFF","Bass cutoff",0);
   Section("STORY");
   Flag(user,"GAME_SHOWTUTORIALS","Tutorials","",true);Flag(user,"GAME_BLOOD","Blood","",true,true);
   if(File.Exists(At(@"Content\Waves\VO_Commentaries_1.xwc"))&&user.Get("GAME_FINISHED_EFBB")=="1")Flag(user,"GAME_COMMENTARY","Developer commentary","Escape from Butcher Bay",false,true);
   else Note("Commentary requires its audio files and a completed Butcher Bay campaign.");
   Section("SUBTITLES");
   foreach(var n in new[]{"Interactive","Cutscene","Casual","Fighting","Darkness"})Flag(user,"GAME_SUBTITLE_"+n.ToUpperInvariant(),n,"",true,true);
 }
 static void Keys(){
   if(NeedsProfile())return;
   Section("MOUSE");
   Note("For mouse delay, turn off VSync in Display and keep the higher refresh rate. A 60 FPS cap does not require 60 Hz. Sensitivity changes aiming speed.");
   Level(user,"CONTROLLER_SENSITIVTY_X","Horizontal sensitivity",.08);Level(user,"CONTROLLER_SENSITIVTY_Y","Vertical sensitivity",.08);
   Flag(user,"CONTROLLER_INVERTYAXIS","Invert vertical look");
   Section("KEY BINDINGS");
   var codes=new List<int>{1,15,28,29,42,56,57,240,241,248,249};
   var names=new List<string>{"Esc","Tab","Enter","Left Ctrl","Left Shift","Left Alt","Space","Left mouse","Right mouse","Wheel up","Wheel down"};
   foreach(string row in new[]{"2:1234567890","16:QWERTYUIOP","30:ASDFGHJKL","44:ZXCVBNM"}){
     string[] p=row.Split(':');for(int i=0;i<p[1].Length;i++){codes.Add(int.Parse(p[0])+i);names.Add(p[1][i].ToString());}
   }
   foreach(string n in new[]{"Move_forward","Move_backward","Move_left","Move_right","Jump","Crouch","Eyeshine","Weaponselect","Weaponflashlight","Leanmode","Walk","Sprint","Primaryfire","Secondaryfire","Weaponmelee","Use","Reload","Journal"}){
     string k="ACTION_"+n.ToUpperInvariant();int current=Int(user.Get(k),-1);if(current<0)continue;
     int selected=codes.IndexOf(current);
     Row(n.Replace('_',' '),"",Drop(selected<0?"Code "+current:names[selected],names.ToArray(),i=>{
       string match=user.raw.Split('\n').Where(x=>x.StartsWith("*ACTION_")).Select(x=>x.Substring(1).Split(' ')[0]).FirstOrDefault(x=>x!=k&&!x.EndsWith("2")&&user.Get(x)==codes[i].ToString());
       if(match!=null){if(!Ask("Swap with "+match.Substring(7)+"?"))return;user.Put(match,current.ToString());}
       user.Put(k,codes[i].ToString());
     }));
   }
 }
 static void Controller(){
   live=T("Reading controller…",13,mint,true);rows.Children.Add(Box(live,panel,9,13));
   string[] slots=devices.Select((x,i)=>(i+1)+"   "+Pad.Name(x)).ToArray();
   Row("Device","Connect before launching the game.",Drop(pad.name,slots,i=>{options.Put("Slot",(i+1).ToString());Scan();},255));
   Flag(options,"Bridge","Controller fallback","Translate SDL input to default PC keys and mouse only while this game has focus. Turn off other remappers to avoid double input.");
   if(options.Get("Bridge")=="1"){
     Level(options,"Dead","Stick dead zone",.2,.65,.01);Level(options,"Aim","Aim speed",17,48,1);Flag(options,"Reverse","Invert fallback aim");
     Section("FALLBACK BUTTONS");
     for(int i=0;i<labels.Length;i++){int j=i;if(i>=15&&i<=18&&pad.paddles<i-14)continue;
       int idx=Array.IndexOf(keys,Int(options.Get("Bind"+i),defaultKeys[i]));
       Row(labels[i],"",Drop(actions[Math.Max(0,idx)],actions,k=>options.Put("Bind"+j,keys[k].ToString())));}
   }else if(!NeedsProfile()){
     Section("NATIVE GAMEPAD");
     Level(user,"CONTROLLER_SENSITIVTY","Sensitivity",.333);
     Level(user,"CONTROLLER_AUTOAIM","Aim assist",.7);Level(user,"CONTROLLER_FREELOOK","Free look",.167);
     Level(user,"CONTROLLER_ACCELERATIONMOD_X","Horizontal acceleration",.667);Level(user,"CONTROLLER_ACCELERATIONMOD_Y","Vertical acceleration",.5);
     Flag(user,"CONTROLLER_INVERTYAXIS","Invert vertical look");Flag(user,"GAME_VIBRATION","Vibration preference","Requires game and hardware support.",true);
   }
 }
 static void ProfilesPage(){
   Note("Snapshots cover both campaigns, the game configuration and launcher settings. Mods have separate switches.");
   var list=Profiles();
   if(list.Length>0)Row("Active profile","Save to use this profile on the next launch.",Drop(profileName,list,i=>{if(!Dirty||Ask("Discard unsaved settings and switch profiles?")){profileName=list[i];Load();video.Put("GAME_LASTVALIDPROFILE",profileName);}}));
   Row("Portable saves","Saves / SaveGames",Btn("Open folder",()=>{Folder(saves);Visit(saves);}),"\uE8B7");
   if(Directory.Exists(roam.link)||Directory.Exists(local.link))Row("Import Windows profile","Copy missing files only. Existing portable saves take priority.",Btn("Import",()=>{if(Ask("Copy missing files from the Windows profile? Pending settings will be discarded.")){ImportHost();Render();}}));
   Row("Campaign backup","A snapshot is also created before each launch.",Btn("Back up now",()=>{Snapshot();Render();}),"\uE74E");
   var sets=Sets();Section("RESTORE  /  "+sets.Length+(sets.Length==1?" SNAPSHOT":" SNAPSHOTS"));
   if(sets.Length==0)Note("Your first backup will appear here.");
   foreach(var p in sets){string dir=p;Row(Path.GetFileName(dir),"",Btn("Restore",()=>{if(Ask("Restore matching files and discard pending edits? Current data will be backed up. Newer extra files will be kept.")){Restore(dir);Render();}}));}
 }
}

