using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing;


using System.Diagnostics;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Threading;
[assembly:System.Reflection.AssemblyCompany("SkyforgerPT")]
[assembly:System.Reflection.AssemblyVersion("1.1.0.0")]
partial class Program {
 const string B=@"Black & White 2 Battle of the Gods\", L=@"LauncherData\", S="Saves", Old="! Portable Save", A="white.exe", G=B+"BattleOfTheGods.exe";
 static string[] ex={A,G}, hashes={"CA745211AC9C63C439493FF14FA27507C4B99D199AF4FD2B48577BCCFD851DB2","0B6C9509A68A515BD7891D56304EEDD8283B1C8B7FF706A9393B3CADC76567A5"};
 static string Hash(byte[] a){using(var h=SHA256.Create())return BitConverter.ToString(h.ComputeHash(a)).Replace("-","");}
 static string H(string f){return Hash(File.ReadAllBytes(f));}
 static void Check(bool ok,string s){if(!ok)throw new IOException(s);}
 static void Safe(string f){if(File.Exists(f)||Directory.Exists(f))Check((File.GetAttributes(f)&FileAttributes.ReparsePoint)==0,"Linked path: "+f);}
 static void Tree(string f){Safe(f);foreach(var x in Directory.GetFileSystemEntries(f)){Safe(x);if(Directory.Exists(x))Tree(x);}}
 static void Put(string f,byte[] a){var t=f+"."+Guid.NewGuid()+".tmp";File.WriteAllBytes(t,a);Check(H(t)==Hash(a),"Write failed");if(File.Exists(f))File.Replace(t,f,null);else File.Move(t,f);}
 static string Stamp(){return DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss-fff");}
 const string Back=L+@"Backups\";
 static string Backup(string folder,string why){Tree(folder);Directory.CreateDirectory(Back);var z=Back+Stamp()+" "+why+".zip";ZipFile.CreateFromDirectory(folder,z+".tmp",CompressionLevel.Fastest,false);
 using(var zip=ZipFile.OpenRead(z+".tmp")){foreach(var e in zip.Entries)if(e.Name!="")using(var st=e.Open())using(var sha=SHA256.Create())Check(BitConverter.ToString(sha.ComputeHash(st)).Replace("-","")==H(Path.Combine(folder,e.FullName)),"Backup verification failed");}
 File.Move(z+".tmp",z);return z;}
 static void Restore(string z){var tmp=L+Guid.NewGuid();ZipFile.ExtractToDirectory(z,tmp);Check(File.Exists(tmp+@"\Settings.ini"),"Invalid save set");Tree(tmp);Backup(S,"before restore");var prev=tmp+".previous";Directory.Move(S,prev);try{Directory.Move(tmp,S);}catch{Directory.Move(prev,S);throw;}Directory.Delete(prev,true);}
 static void Idle(){foreach(var f in ex)Check(Process.GetProcessesByName(Path.GetFileNameWithoutExtension(f)).Length==0,"Close the game first.");}
 static Encoding enc=Encoding.Latin1;
 static string Pattern(string k){return @"(?m)^([ \t]*"+k+@"[ \t]*=[ \t]*)([^\r\n]*)";}
 static string Read(string f,string k){return Regex.Match(File.ReadAllText(f,enc),Pattern(k)).Groups[2].Value.Trim();}
 static void Set(string f,string k,string v){Safe(f);string a=File.ReadAllText(f,enc);Check(Regex.Matches(a,Pattern(k)).Count==1,"Cannot safely edit "+k);var s=Regex.Replace(a,Pattern(k),m=>m.Groups[1].Value+v);if(a!=s)Put(f,enc.GetBytes(s));}
 [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplaySettings(string n,int i,IntPtr p);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr w,out uint id);
 [DllImport("user32.dll")]static extern void mouse_event(uint flags,int x,int y,int data,UIntPtr extra);
 [DllImport("xinput1_4.dll")]static extern uint XInputGetState(int n,out State s);
 [StructLayout(LayoutKind.Sequential)]struct State{public uint packet;public ushort buttons;public byte lt,rt;public short x,y,rx,ry;}
 static int Pad(out State s){s=new State();try{for(int j=0;j<4;j++)if(XInputGetState(j,out s)==0)return j;}catch(DllNotFoundException){}
 try{var pads=Windows.Gaming.Input.Gamepad.Gamepads;if(pads.Count>0){
 var r=pads[0].GetCurrentReading();uint b=(uint)r.Buttons;
 s.x=(short)(r.LeftThumbstickX*32767);s.y=(short)(r.LeftThumbstickY*32767);
 s.buttons=(ushort)(((b&4)!=0?4096:0)|((b&8)!=0?8192:0)|((b&1024)!=0?256:0)|((b&2048)!=0?512:0));return 4;}}
 catch(Exception){}return -1;}
 static SortedSet<long> Modes(){var m=new SortedSet<long>();IntPtr p=Marshal.AllocHGlobal(220);try{for(int j=0;j<4096;j++){Marshal.WriteInt16(p,68,220);if(!EnumDisplaySettings(null,j,p))break;m.Add(Marshal.ReadInt32(p,172)*100000L+Marshal.ReadInt32(p,176));}}finally{Marshal.FreeHGlobal(p);}return m;}
 static string SizeText(long n){return (n/100000)+" x "+(n%100000);}
 void Poll(){bool done=game.HasExited;uint pid=0;State s=new State();bool active=!done&&padOn&&GetWindowThreadProcessId(GetForegroundWindow(),out pid)!=0&&pid==game.Id&&Pad(out s)>=0;
 uint now=active?(uint)s.buttons:0;foreach(uint b in new uint[]{4096,8192})if(((now^last)&b)!=0)mouse_event((uint)(b==4096?((now&b)!=0?2:4):((now&b)!=0?8:16)),0,0,0,UIntPtr.Zero);
 if(active){int x=Math.Abs((int)s.x)>7600?s.x/2350:0,y=Math.Abs((int)s.y)>7600?-s.y/2350:0;if(x!=0||y!=0)mouse_event(1,x,y,0,UIntPtr.Zero);if((now&~last&768)!=0)mouse_event(2048,0,0,(now&256)!=0?120:-120,UIntPtr.Zero);}last=now;
}
 const string ini=@"Saves\Settings.ini",dx="dxwrapper.ini",fix=@"Scripts\BlackFixer.ini",prev=L+@"Before Beta 2\";
 static string[] beta={"B940CFCAC7EA7993DE6541BD060DA72AAF9248C55BF2A235A5116870E38E0F5C","0BABF0CE33C592003DAA68BECC1C0212F4548D22C425A7639E10D7683A638D7E"};
 static Stream Res(string n)=>typeof(Program).Assembly.GetManifestResourceStream(n);
 static string[][] Index(){using var s=new StreamReader(Res("index"));return s.ReadToEnd().Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(x=>x.Split('|')).ToArray();}
 static void SaveOld(string f){if(!File.Exists(f))return;string dst=prev+f;Directory.CreateDirectory(Path.GetDirectoryName(dst));if(!File.Exists(dst))File.Copy(f,dst);Check(H(f)==H(dst),"Backup conflict: "+f);}
 static void Validate(string f){var parent=Path.GetDirectoryName(f);while(!string.IsNullOrEmpty(parent)){Safe(parent);parent=Path.GetDirectoryName(parent);}Safe(f);}
 static bool HasScaling=>new[]{"",B}.All(p=>File.Exists(p+fix)&&File.Exists(p+@"Scripts\BlackFixer.asi"));
 static void ImportFix(){
 Idle();
 string archive="BlackFixer.7z";
 if(!File.Exists(archive))archive=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),"Downloads",archive);
 Check(File.Exists(archive),"Save BlackFixer.7z beside the launcher first.");
 string tmp=Directory.CreateTempSubdirectory("BW2-").FullName;
 try{
 var src=Path.Combine(tmp,"fix.7z");File.Copy(archive,src);
 Check(H(src)=="7BE9947CB8CEA03554F4779AE400372409154D563F9B6DB69C60EF36640FF784","Expected the original BlackFixer 2.0.0 archive.");
 var psi=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"tar.exe")){UseShellExecute=false,CreateNoWindow=true,ArgumentList={"-xf",src,"-C",tmp}};
 using var proc=Process.Start(psi);proc.WaitForExit();Check(proc.ExitCode==0,"Windows could not extract the archive.");
 var pending=new Dictionary<string,byte[]>();
 foreach(var r in Index().Where(x=>Path.GetFileName(x[2]).StartsWith("BlackFixer."))){
 string f=r[2];Validate(f);Validate(f+".off");Check(!File.Exists(f+".off"),"Enable the disabled plug-in first.");
 if(File.Exists(f)){Check(H(f)==r[0]||f.EndsWith(".ini"),"Existing plug-in protected: "+f);continue;}
 var data=File.ReadAllBytes(Path.Combine(tmp,r[3]));Check(Hash(data)==r[0],"Unexpected plug-in file.");pending.Add(f,data);}
 foreach(var pair in pending){Directory.CreateDirectory(Path.GetDirectoryName(pair.Key));Put(pair.Key,pair.Value);}
 }finally{Directory.Delete(tmp,true);}
 }
 static void Prepare(){
 Idle();foreach(var dir in new[]{S,Old,L,Back,prev,B,"Scripts",B+"Scripts"})Safe(dir);
 Check(!(Directory.Exists(Old)&&Directory.Exists(S)),"Conflicting save folders. No changes were made.");

 Directory.CreateDirectory(L);Directory.CreateDirectory(Back);if(Directory.Exists(prev))Tree(prev);
 var rows=Index().Where(r=>new[]{"dxwrapper.dll","dxwrapper.ini","version.dll"}.Contains(Path.GetFileName(r[2]))).ToArray();bool first=!File.Exists(L+"beta2.ready");
 for(int i=0;i<2;i++){var f=ex[i];Validate(f);var h=H(f);Check(h==hashes[i]||h==beta[i],"Unrecognized game build: "+f);
 if(h!=hashes[i])Check(H(L+Path.GetFileName(f)+".original")==hashes[i],"Cannot recover "+f);}
 foreach(var r in rows){string f=r[2];Validate(f);Validate(f+".off");Check(!File.Exists(f)||!File.Exists(f+".off"),"Conflicting mods: "+f);
 var src=File.Exists(f)?f:f+".off";
 if(!File.Exists(src))continue;
 var h=H(src);
 if(h==r[0]||(!first&&f.EndsWith(".ini")))continue;
 Check(h==r[1]||h=="D051130045747945C772880E9BF2BF1CDEF9602A67ABA044BD7318BF2D9A6451"||h=="15E8FB6228538FF962516A1CC809DC9DEBB7C2889FD41B72ED4F12C326F63A71","Modified file protected: "+f);
 }
 if(Directory.Exists(Old))Directory.Move(Old,S);
 Directory.CreateDirectory(S);Tree(S);Directory.CreateDirectory(Path.Combine(S,"Profiles"));
 if(!File.Exists(ini))File.WriteAllText(ini,"// Black & White II Main Settings File\r\nScreenW = 1920\r\nScreenH = 1080\r\n",Encoding.ASCII);
 Tree(S);Check(File.Exists(ini),"Settings.ini missing.");
 for(int i=0;i<2;i++){var f=ex[i];if(H(f)==beta[i]){Put(f,File.ReadAllBytes(L+Path.GetFileName(f)+".original"));}Check(H(f)==hashes[i],"Game integrity error");}
 using var z=new ZipArchive(Res("mods"),ZipArchiveMode.Read);
 foreach(var r in rows){string f=r[2];if(File.Exists(f+".off"))f+=".off";
 if(File.Exists(f)&&(H(f)==r[0]||(!first&&f.EndsWith(".ini"))))continue;
 using var stream=z.GetEntry(r[3].Replace('\\','/')).Open();using var mem=new MemoryStream();stream.CopyTo(mem);var data=mem.ToArray();Check(Hash(data)==r[0],"Bad embedded resource: "+f);
 Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(f)));Put(f,data);}
 if(first){

 File.WriteAllText(L+"beta2.ready",Stamp());}
 }
 static void Toggle(string f){Idle();var row=Index().Single(x=>x[2]==f);string other=f+".off";Validate(f);Validate(other);if(!File.Exists(f))(f,other)=(other,f);Check(H(f)==row[0]&&!File.Exists(other),"Unrecognized component");File.Move(f,other);}
 static string docs=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
 static string[] paths={"Black & White 2","Black & White 2 - Battle of the Gods"};
 static bool Own(string f){var t=new DirectoryInfo(f).LinkTarget;return t!=null&&string.Equals(Path.GetFullPath(t),Path.GetFullPath(S),StringComparison.OrdinalIgnoreCase);}
 static void Release(){foreach(string name in paths){var f=Path.Combine(docs,name);var marker=L+name+".junction";if(File.Exists(marker)&&File.ReadAllText(marker)==f&&Own(f)){Directory.Delete(f,false);File.Delete(marker);}}}
 static void Link(int n){
 Check(!string.IsNullOrEmpty(docs)&&Directory.Exists(docs),"Documents folder not available.");Release();
 try{foreach(string name in paths.Take(n+1)){
 var f=Path.Combine(docs,name);Check(!File.Exists(f)&&!Directory.Exists(f)&&new DirectoryInfo(f).LinkTarget==null,"Existing Documents folder protected: "+name);
 var info=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /v:off /c mklink /J \"%BW2_LINK%\" \"%BW2_LOCAL%\""){CreateNoWindow=true,UseShellExecute=false};
 info.Environment["BW2_LINK"]=f;info.Environment["BW2_LOCAL"]=Path.GetFullPath(S);using var q=Process.Start(info);q.WaitForExit();Check(q.ExitCode==0&&Own(f),"Cannot link "+name+" to local Saves.");File.WriteAllText(L+name+".junction",f);
 }}catch{Release();throw;}}
 static void Probe(){foreach(var path in Directory.GetDirectories(S,"*",SearchOption.AllDirectories).Prepend(S)){string f=Path.Combine(path,Guid.NewGuid()+".tmp");using var fs=new FileStream(f,FileMode.CreateNew,FileAccess.Write,FileShare.None,128,FileOptions.DeleteOnClose);fs.WriteByte(1);}}
 Process game;bool padOn;uint last;
 static void Config(int width,int height,string fps,bool border,string scale,string font){
 Idle();Set(ini,"ScreenW",width.ToString());Set(ini,"ScreenH",height.ToString());
 foreach(var path in new[]{"",B}){Set(path+dx,"LimitPerFrameFPS",fps=="Native"?"0":fps);Set(path+dx,"EnableWindowMode",border?"1":"0");Set(path+dx,"FullscreenWindowMode",border?"1":"0");if(HasScaling){Set(path+fix,"UIScale",scale);Set(path+fix,"FontScale",font);}}
 }
}

partial class Program{
 static void CopyTree(string from,string to){Tree(from);Directory.CreateDirectory(to);foreach(var sub in Directory.GetDirectories(from,"*",SearchOption.AllDirectories))Directory.CreateDirectory(Path.Combine(to,Path.GetRelativePath(from,sub)));foreach(var f in Directory.GetFiles(from,"*",SearchOption.AllDirectories)){var dest=Path.Combine(to,Path.GetRelativePath(from,f));File.Copy(f,dest);Check(H(f)==H(dest),"Copy failed");}}
 const string marker=L+"session.txt";
 static void Begin(int n){
 Check(!File.Exists(marker),"Recover the interrupted session before playing.");Probe();
 try{Link(n);return;}catch(IOException){Release();}
 Check(Directory.Exists(docs),"Documents unavailable.");
 foreach(var name in paths.Take(n+1)){string dir=Path.Combine(docs,name);Check(!Directory.Exists(dir)&&!File.Exists(dir)&&new DirectoryInfo(dir).LinkTarget==null,"Existing Documents folder protected. No saves were replaced.");}
 var id=Guid.NewGuid().ToString("N");File.WriteAllLines(marker,new[]{docs,n.ToString(),id});
 foreach(var name in paths.Take(n+1)){string dir=Path.Combine(docs,name);Directory.CreateDirectory(dir);File.WriteAllText(Path.Combine(dir,".bw2-owner"),id);CopyTree(S,dir);}
 File.AppendAllText(marker,"ready\n");}
 static void Finish(){
 Release();if(!File.Exists(marker))return;Idle();var lines=File.ReadAllLines(marker);Check(lines.Length==4&&(lines[1]=="0"||lines[1]=="1")&&Guid.TryParseExact(lines[2],"N",out _)&&lines[0]==docs&&lines[3]=="ready","Check interrupted migration in Documents. Local saves are unchanged.");
 int n=int.Parse(lines[1]);var dirs=paths.Take(n+1).Select(name=>Path.Combine(docs,name)).ToArray();
 foreach(var dir in dirs){Tree(dir);Check(File.ReadAllText(Path.Combine(dir,".bw2-owner"))==lines[2],"Document folder ownership mismatch.");}
 var stage=L+Guid.NewGuid().ToString("N");CopyTree(dirs[n],stage);File.Delete(Path.Combine(stage,".bw2-owner"));
 Check(File.Exists(Path.Combine(stage,"Settings.ini"))&&Directory.Exists(Path.Combine(stage,"Profiles")),"Incomplete session, data retained.");
 if(n==1){foreach(var f in Directory.GetFiles(dirs[0],"*",SearchOption.AllDirectories)){var rel=Path.GetRelativePath(dirs[0],f);if(rel==".bw2-owner")continue;var src=Path.Combine(S,rel);if(File.Exists(src)&&H(src)==H(f))continue;var to=Path.Combine(stage,rel);if(File.Exists(to)&&(!File.Exists(src)||H(to)!=H(src))&&H(to)!=H(f)){Backup(dirs[0],"alternate base session");continue;}Directory.CreateDirectory(Path.GetDirectoryName(to));Put(to,File.ReadAllBytes(f));}}
 var previous=stage+".old";Tree(S);Directory.Move(S,previous);try{Directory.Move(stage,S);}catch{Directory.Move(previous,S);throw;}
 foreach(var dir in dirs){Tree(dir);Check(File.ReadAllText(Path.Combine(dir,".bw2-owner"))==lines[2],"Folder changed");Directory.Delete(dir,true);}File.Delete(marker);Directory.Delete(previous,true);}
}




