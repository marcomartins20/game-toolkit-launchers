using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.Security.Cryptography;

partial class R {
 const string Title="The Chronicles of Riddick - Assault on Dark Athena";
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string At(string p){return Path.Combine(root,p);}
 static string bin{get{return At(@"System\Win32_x86");}}
 static string exe{get{return Path.Combine(bin,"DarkAthena.exe");}}
 static string saves{get{return At("Saves");}}
 static string cfg{get{return Path.Combine(data,"Config");}}
 static string data{get{return At("RiddickData");}}
 static string backups{get{return Path.Combine(data,"Backups");}}
 static string profile,profileName;
 static string env{get{return Path.Combine(cfg,"Environment.cfg");}}
 static string prefs{get{return Path.Combine(data,"Launcher.ini");}}
 static void Check(bool ok,string msg){if(!ok)throw new IOException(msg);}
 static void Closed(){Check(Process.GetProcessesByName("DarkAthena").Length==0,"Close Dark Athena first.");}
 static string Hash(string p){using(var h=SHA256.Create())using(var f=File.OpenRead(p))return BitConverter.ToString(h.ComputeHash(f)).Replace("-","");}
 static void Plain(string p){Check((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Linked path refused: "+p);}
 static void Folder(string p){Directory.CreateDirectory(p);Plain(p);}
 static void Write(string p,byte[] b){
   Folder(Path.GetDirectoryName(p));var tmp=p+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{File.WriteAllBytes(tmp,b);if(File.Exists(p)){Plain(p);File.Replace(tmp,p,null);}else File.Move(tmp,p);}
   finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 static IEnumerable<string> Walk(string dir){
   Plain(dir);foreach(string p in Directory.GetFiles(dir)){Plain(p);yield return p;}
   foreach(string child in Directory.GetDirectories(dir))foreach(string p in Walk(child))yield return p;
 }
 static void CopyTree(string from,string to,bool overwrite){
   if(!Directory.Exists(from))return;
   Folder(to);
   foreach(string file in Walk(from)){
     string path=Path.Combine(to,file.Substring(from.Length+1));
     if(File.Exists(path)&&!overwrite)continue;
     string parent=Path.GetDirectoryName(path);
     for(string dir=parent;dir.Length>=to.Length;dir=Path.GetDirectoryName(dir))if(Directory.Exists(dir))Plain(dir);
     Write(path,File.ReadAllBytes(file));Check(Hash(file)==Hash(path),"Copy verification failed.");
   }
 }
 static string[] Sets(){
   if(!Directory.Exists(backups))return new string[0];Plain(backups);
   return Directory.GetDirectories(backups,"20*").Where(s=>File.Exists(Path.Combine(s,"manifest.txt"))).OrderByDescending(x=>x).ToArray();
 }
 static string Snapshot(){return Snapshot(cfg);}
 static string Snapshot(string configSource){
   Closed();Folder(data);Folder(backups);
   string dir=Path.Combine(backups,DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss-fff"));
   Folder(dir);
   CopyTree(saves,Path.Combine(dir,"Saves"),false);CopyTree(configSource,Path.Combine(dir,"Config"),false);
   if(File.Exists(prefs))File.Copy(prefs,Path.Combine(dir,"Launcher.ini"));
   File.WriteAllLines(Path.Combine(dir,"manifest.txt"),Walk(dir).Select(p=>Hash(p)+" "+p.Substring(dir.Length+1)).ToArray(),Encoding.UTF8);
   return dir;
 }
 static void Restore(string dir){
   Closed();Check(Sets().Contains(dir),"Unknown snapshot.");Plain(dir);
   var files=Walk(dir).Where(p=>p!=Path.Combine(dir,"manifest.txt")).Select(p=>Hash(p)+" "+p.Substring(dir.Length+1)).OrderBy(x=>x);
   Check(files.SequenceEqual(File.ReadAllLines(Path.Combine(dir,"manifest.txt")).OrderBy(x=>x)),"Backup was changed or is incomplete.");
   Snapshot();
   CopyTree(Path.Combine(dir,"Saves"),saves,true);CopyTree(Path.Combine(dir,"Config"),cfg,true);
   var saved=Path.Combine(dir,"Launcher.ini");if(File.Exists(saved))Write(prefs,File.ReadAllBytes(saved));
   profileName=null;Load();
 }
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
 static extern SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr security,uint mode,uint flags,IntPtr tpl);
 [DllImport("kernel32.dll",SetLastError=true)]static extern bool DeviceIoControl(SafeFileHandle h,uint code,IntPtr input,int n,byte[] buf,int size,out int count,IntPtr ov);
 class Mount {
   public string link,target,held;
   public bool alias;
   public Mount(string parent,string dest){
     link=Path.Combine(parent,"Atari",Title);target=dest;held=link+".RiddickLauncher-held";
   }
   public bool Ours(){
     using(var h=CreateFile(link,0,7,IntPtr.Zero,3,0x02200000,IntPtr.Zero)){
       int n;var b=new byte[16384];
       if(h.IsInvalid||!DeviceIoControl(h,0x900a8,IntPtr.Zero,0,b,b.Length,out n,IntPtr.Zero)||BitConverter.ToUInt32(b,0)!=0xa0000003)return false;
       return String.Equals(Encoding.Unicode.GetString(b,16+BitConverter.ToUInt16(b,8),BitConverter.ToUInt16(b,10)),@"\??\"+target,StringComparison.OrdinalIgnoreCase);
     }
   }
   public string Marker{get{return Path.Combine(data,alias?"path.session":Path.GetFileName(target)=="Saves"?"roaming.session":"local.session");}}
   public void Recover(){
     if(!File.Exists(Marker))return;
     Check(File.ReadAllText(Marker)==link+"\n"+target,"A session needs recovery at its original path.");
     if(Ours())Directory.Delete(link,false);
     if(!alias&&Directory.Exists(held)){
       Plain(held);Check(!Directory.Exists(link)&&!File.Exists(link),"Restore blocked. Original folder: "+held);
       Directory.Move(held,link);
     }
     File.Delete(Marker);
   }
   public void Attach(){
     Folder(Path.GetDirectoryName(link));Folder(target);Folder(data);Recover();
     Check(!Directory.Exists(held)&&!File.Exists(held),"Unresolved host folder: "+held);
     if(alias)Check(!Directory.Exists(link)&&!File.Exists(link),"Short path already occupied. Choose another location or turn off Short path.");
     if(Directory.Exists(link))Plain(link);
     File.WriteAllText(Marker,link+"\n"+target);
     if(Directory.Exists(link))Directory.Move(link,held);
     var psi=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /v:off /c mklink /J \"%RDK_LINK%\" \"%RDK_TARGET%\""){UseShellExecute=false,CreateNoWindow=true};
     psi.EnvironmentVariables["RDK_LINK"]=link;psi.EnvironmentVariables["RDK_TARGET"]=target;
     using(var p=Process.Start(psi)){p.WaitForExit();Check(p.ExitCode==0&&Ours(),"Cannot connect portable data. Check NTFS and folder permissions.");}
   }
 }
 static Mount roam,local,shortPath;
 static void MigrateConfig(string legacy){
   string parent=Path.GetDirectoryName(legacy);
   if(!Directory.Exists(parent))return;
   Plain(parent);
   if(Directory.Exists(legacy)){
     Plain(legacy);
     if(!Directory.EnumerateFileSystemEntries(legacy).Any()){
       Directory.Delete(legacy,false);
     }else{
       Check(!File.Exists(cfg),"A file is blocking RiddickData\\Config.");
       if(Directory.Exists(cfg)){
         Plain(cfg);
         Check(!Directory.EnumerateFileSystemEntries(cfg).Any(),"Both ! Portable Config and RiddickData\\Config contain settings. Back up and compare both folders before continuing. Nothing was replaced.");
       }
       Snapshot(legacy);
       if(Directory.Exists(cfg))Directory.Delete(cfg,false);
       Directory.Move(legacy,cfg);
     }
   }
   if(!Directory.EnumerateFileSystemEntries(parent).Any())Directory.Delete(parent,false);
 }
 static void InitPaths(){
   Plain(root);Closed();if(File.Exists(Path.Combine(data,"roaming.session"))&&Directory.Exists(At("! Portable Save")))throw new IOException("Finish recovery with the previous launcher before migrating saves.");MigrateSaves();foreach(string n in new[]{"Saves","! Portable Config","RiddickData"})if(Directory.Exists(At(n)))Plain(At(n));
   roam=new Mount(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),saves);
   string localRoot=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
   string legacy=Path.Combine(At("! Portable Config"),Title);
   if(Directory.Exists(cfg))Plain(cfg);
   local=new Mount(localRoot,cfg);
   // Finish an interrupted session at its original target before moving any settings.
   var oldLocal=new Mount(localRoot,legacy);
   bool oldSession=File.Exists(oldLocal.Marker)&&File.ReadAllText(oldLocal.Marker)==oldLocal.link+"\n"+legacy;
   if(oldSession)local=oldLocal;
   string parent=Directory.GetParent(root.TrimEnd('\\')).FullName;
   var name=Path.GetFileName(root.TrimEnd('\\'));string token;
   using(var h=SHA256.Create())token=BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(name))).Replace("-","").Substring(0,6);
   shortPath=new Mount(parent,root.TrimEnd('\\')){alias=true,link=Path.Combine(parent,".RD-"+token)};
   shortPath.held=shortPath.link+".held";
   Closed();Recover();
   if(oldSession)local=new Mount(localRoot,cfg);
   MigrateConfig(legacy);
 }
 static void ImportHost(){
   Closed();Recover();Snapshot();
   if(Directory.Exists(roam.link))CopyTree(roam.link,saves,false);
   if(Directory.Exists(local.link))CopyTree(local.link,cfg,false);
   profileName=null;Load();
 }
 static void Recover(){try{shortPath.Recover();}finally{try{local.Recover();}finally{roam.Recover();}}EndCubeDesktop();}
 static void Attach(){Closed();try{roam.Attach();local.Attach();if(options.Get("Short","1")=="1")shortPath.Attach();}catch{Recover();throw;}}
 static Encoding enc=Encoding.GetEncoding(28591);
 class Settings {
   public string path,raw,digest;
   public bool star;
   public Dictionary<string,string> edits=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
   public Settings(string file,bool profile=false){
     path=file;star=profile;raw="";
     if(path!=null&&File.Exists(path)){Plain(path);digest=Hash(path);raw=enc.GetString(File.ReadAllBytes(path));}
   }
   string Prefix(string key){return star?"*"+key+" ":key+"=";}
   public string Get(string key,string alt=""){
     string v;if(edits.TryGetValue(key,out v))return v;
     var prefix=Prefix(key);
     var line=raw.Split('\n').LastOrDefault(l=>l.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
     return line==null?alt:line.Substring(prefix.Length).Trim();
   }
   public void Put(string key,string value){edits.Remove(key);if(Get(key)!=value)edits[key]=value;}
   public void Validate(){if(path!=null&&edits.Count>0)Check((File.Exists(path)?Hash(path):null)==digest,"File changed. Reload before saving: "+Path.GetFileName(path));}
   public void Commit(){
     if(edits.Count==0||path==null)return;Validate();
     string nl=raw.Contains("\r\n")||raw.Length==0?"\r\n":"\n";
     var lines=raw.Replace("\r\n","\n").TrimEnd('\n').Split('\n').ToList();if(raw=="")lines.Clear();
     foreach(var kv in edits){
       var prefix=Prefix(kv.Key);int i=lines.FindLastIndex(l=>l.StartsWith(prefix,StringComparison.OrdinalIgnoreCase));
       if(i<0)lines.Add(prefix+kv.Value);else lines[i]=prefix+kv.Value;
     }
     Write(path,enc.GetBytes(String.Join(nl,lines)+nl));
   }
 }
 static Settings video,user,options;
 static string[] Profiles(){var p=Path.Combine(saves,"SaveGames");if(!Directory.Exists(p))return new string[0];Plain(p);return Directory.GetDirectories(p).Where(x=>File.Exists(Path.Combine(x,"_profile"))).Select(x=>Path.GetFileName(x)).OrderBy(x=>x).ToArray();}
 static void Load(){
   advancedUnlocked=false;ClearDriverEdits();
   video=new Settings(env);options=new Settings(prefs);
   var list=Profiles();if(!list.Contains(profileName))profileName=video.Get("GAME_LASTVALIDPROFILE");
   if(!list.Contains(profileName))profileName=list.FirstOrDefault();
   profile=profileName==null?null:Path.Combine(saves,"SaveGames",profileName,"_profile");
   if(profile!=null)Plain(Path.GetDirectoryName(profile));
   user=new Settings(profile,true);
 }
 static int PendingCount{get{return video.edits.Count+options.edits.Count+user.edits.Count+driverEdits.Count;}}
 static bool Dirty{get{return PendingCount>0;}}
 static void Save(bool launching){
   Closed();video.Put("DEFAULTGAMEPATH","Content;Content_Eng");video.Put("VID_RENDER","OpenGL");
   if(Desktop){var screen=Screen(-1);if(screen!=null){video.Put("VID_DWIDTH",screen[0].ToString());video.Put("VID_DHEIGHT",screen[1].ToString());}video.Put("VID_MODE","desktop");}
   else {
     var a=Mode();int w=int.Parse(a[0]),h=int.Parse(a[1]),hz=int.Parse(a[3]);
     if(launching){
       var rates=Rates(w,h);
       Check(rates.Count>0||!DisplayModes().Any(),"This resolution is unavailable. Choose a fullscreen resolution in Display.");
       Check(rates.Count==0||rates.Contains(hz),"Refresh rate unavailable. Select a current rate in Display.");
     }
     ModeSet(w,h,hz);
   }
   if(profileName!=null)video.Put("GAME_LASTVALIDPROFILE",profileName);
   if(!Dirty&&!launching){advancedUnlocked=false;return;}
   video.Validate();user.Validate();options.Validate();Snapshot();
   WriteDriver(driverBefore,driverEdits);
   try{video.Commit();user.Commit();options.Commit();}
   catch{
     WriteDriver(driverEdits,driverBefore);
     throw;
   }
   Load();
 }
}

