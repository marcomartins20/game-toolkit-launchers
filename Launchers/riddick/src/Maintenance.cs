using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
partial class R{
 static void Repair(string title,string hint,bool active,Action<bool> set){
   Row(title,hint,Toggle(title,active,v=>{Closed();set(v);}));
 }
 static void Mods(){
   Note("File switches apply immediately while the game is closed. Original files stay local. Unknown revisions are protected.");
   Section("COMPATIBILITY");
   if(File.Exists(At(shader))){
     var gl=TextOf(shader);string h=Hash(At(shader));
     if(h==origGL||h==fixedGL)Repair("Modern OpenGL fix","Fix GLSL_LoadSRC shader errors on modern drivers.",h==fixedGL,v=>Change(shader,gl,Glsl(gl,v)));
     else Note("Custom GLSL include detected. Preserved as installed.");
   }else Note("Missing shader include. Restore it from your game installer.");
   Flag(options,"Short","Short launch path","Recommended for Solidshield module errors. Uses a temporary NTFS junction.",true);
   Row("Application DPI scaling","Keep this on to prevent cropping. Unlock advanced changes in Display.",Btn("Open Display",()=>Go(1)));
   Flag(options,"XP","XP SP3 compatibility","Optional startup fallback. Only applies to the game process.");
   Section("VISUALS");
   if(File.Exists(At(grain))){
     var s=TextOf(grain);
     if(Digest(enc.GetBytes(s.Replace(gnone,gline)))==origGrain)Repair("Remove film grain","Keep the original shader jitter and lighting.",s.Contains(gnone),v=>Change(grain,s,v?s.Replace(gline,gnone):s.Replace(gnone,gline)));
     else Note("Custom final shader detected. Preserved as installed.");
   }
   if((File.Exists(At(tint))^File.Exists(ModFile(tint)))&&Hash(File.Exists(At(tint))?At(tint):ModFile(tint))==origTint)
     Repair("Neutral color grading","Park the original color correction texture to reduce the green tint.",!File.Exists(At(tint)),Colour);
   else Note("Color correction file missing or customized.");
   Section("MENUS");
   if(!File.Exists(At(menu))){Note("CubeWnd.xrg missing. Repair the game files.");return;}
   var gui=TextOf(menu);var baseHash=Digest(enc.GetBytes(GuiBase(gui)));
   bool fast=gui.Contains("// RDK skip"),debug=gui.Contains("// RDK debug");
   if(baseHash==stockGui){
     Repair("Skip studio logos","Go directly to the main menu.",fast,v=>Change(menu,gui,Gui(gui,v,debug)));
     Repair("Developer menu","Press Space in the pause menu. Experimental, for offline use.",debug,v=>Change(menu,gui,Gui(gui,fast,v)));
   }
   else Note("External menu detected. Kept intact to prevent conflicts.");
   Section("ULTRAWIDE");
   if(File.Exists(manifest)){
     bool present=File.ReadAllLines(manifest).All(x=>x.Length>65&&File.Exists(PluginPath(x.Substring(65))));
     Row("CUbe UW   /   mvico",present?"Installed. Use the mod configuration for centered subtitles.":"Incomplete installation. Check your mod files.",Btn("Remove…",()=>{RemoveCube();Render(false);}));
   }else if(ExternalCube())Row("CUbe UW","Possible external installation. Existing files are protected.",Btn("View files",()=>Visit(bin)));
   else{
     var two=GridOf(-1,-1);
     Put(two,Btn("Download",()=>Visit("https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7?tab=files")),0);
     Put(two,Btn("Install ZIP…",()=>{ImportCube();Render(false);}),1);
     Row("CUbe UW   /   mvico","Optional resolution fix and centered subtitles. Use only one borderless mode.",two);
   }
 }
 static void State(string title,string hint,bool good,string yes="Detected",string no="Missing"){
   Row(title,hint,T(good?yes:no,12,good?mint:red,true),good?"\uE73E":"\uE7BA");
 }
 static void Health(){
   Note("Checks run locally. Use Reload to scan again. A matching file does not guarantee driver compatibility.");
   Section("STARTUP");
   State("Short path",shortPath.link.Length+@"\System\Win32_x86\DarkAthena.exe".Length+" characters with the temporary alias. The full path uses "+exe.Length+".",options.Get("Short","1")=="1","Enabled","Disabled");
   bool drive=new DriveInfo(Path.GetPathRoot(root)).DriveFormat=="NTFS";
   State("Portable storage","Game drive and temporary AppData junctions.",drive,"NTFS","Check volume");
   State("English content","Content and Content_Eng",Directory.Exists(At("Content"))&&Directory.Exists(At("Content_Eng")));
   State("Developer commentary","Butcher Bay voice packs",Enumerable.Range(1,3).All(i=>File.Exists(At(@"Content\Waves\VO_Commentaries_"+i+".xwc"))));
   State("OpenGL loader","32-bit Windows component. Install the GPU vendor driver if rendering fails.",Runtime("opengl32.dll"));
   bool dx=Runtime("xinput1_3.dll");
   if(dx)State("XInput 1.3","Legacy 32-bit gamepad runtime",true);
   else{
     var both=GridOf(-1,-1);
     Put(both,Btn("Download",()=>Visit(dxUrl)),0);Put(both,Btn("Install…",InstallDX),1);
     Row("XInput 1.3 missing","Download Microsoft's DirectX Web Setup, then choose dxwebsetup.exe.",both);
   }
   State("DirectSound and DirectInput","32-bit Windows components",Runtime("dsound.dll")&&Runtime("dinput.dll"));
   State("SDL 3.4.22",padError!=""?padError:HasPad?pad.name:"Embedded controller support. Connect a controller before launch.",padError=="","Ready","Unavailable");
   Section("ENGINE   /   GOG REFERENCE");
   foreach(var kv in known){
     string p=Path.Combine(bin,kv.Key);
     if(!File.Exists(p))State(kv.Key,"Restore from your original installation.",false);
     else State(kv.Key,"System  /  Win32_x86",Hash(p)==kv.Value,"Matches","Other build");
   }
   Note("For a Solidshield module error, enable Short launch path and check dvm.dll. If the error persists, repair the installation from your library. For a GLSL error, enable Modern OpenGL fix. For NVIDIA stutters, keep Threaded optimization at Driver default.");
   Row("Troubleshooting","Open the community guide in your browser.",Btn("PCGamingWiki",()=>Visit("https://www.pcgamingwiki.com/wiki/The_Chronicles_of_Riddick%3A_Assault_on_Dark_Athena")));
 }
}
