using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
[assembly:System.Reflection.AssemblyVersion("1.2.2.0")]
class Host{
 // A separate lifetime for the elevated FWS instance keeps the game at its normal privilege level.
 internal static int WideSession(string token){
 Guid id;
 if(!Guid.TryParseExact(token,"N",out id))return 2;
 string root=AppDomain.CurrentDomain.BaseDirectory;
 if(Path.GetFileName(Application.ExecutablePath)=="ToolkitUpdate.exe")root=Directory.GetParent(root.TrimEnd(Path.DirectorySeparatorChar)).FullName;
 string dir=Path.Combine(root,"Flawless Widescreen");
 string path=Path.Combine(dir,"FlawlessWidescreen.exe");
 try{
 using(var ready=EventWaitHandle.OpenExisting(@"Local\DPReady"+token))
 using(var stop=EventWaitHandle.OpenExisting(@"Local\DPStop"+token)){
 using(var sha=System.Security.Cryptography.SHA256.Create())
 using(var file=File.OpenRead(path)){
 if(BitConverter.ToString(sha.ComputeHash(file)).Replace("-","")!="FE6911AB62FC221068C97BBAFE9870DC3E1F403D2255EEDB72AE9E5E0E856977")return 3;}
 if(Process.GetProcessesByName("FlawlessWidescreen").Length!=0)return 4;
 using(var child=Process.Start(new ProcessStartInfo(path){WorkingDirectory=dir,UseShellExecute=false,WindowStyle=ProcessWindowStyle.Minimized})){
 try{
 if(child.WaitForExit(1500))return 5;
 ready.Set();
 while(!stop.WaitOne(500)&&!child.HasExited){
 if(Process.GetProcessesByName("Hub").Length==0&&Process.GetProcessesByName("DP").Length==0)break;}
 }finally{
 if(!child.HasExited){child.CloseMainWindow();if(!child.WaitForExit(4000))child.Kill();}}
 }}
 return 0;
 }catch{return 6;}}
 [STAThread] static int Main(string[] args){
 if(args.Length==2&&args[0]=="--widescreen")return WideSession(args[1]);
 bool owner;
 using(var m=new Mutex(true,@"Local\SkyforgerPT.Deadpool.Toolkit",out owner)){
 if(!owner)return 1;
 try{var dir=AppDomain.CurrentDomain.BaseDirectory;using(var p=Process.Start(new ProcessStartInfo(Path.Combine(dir,@"LauncherUI\Hub.exe"),args.Length==1&&args[0]=="--play"?"--play":""){UseShellExecute=false,WorkingDirectory=dir})){p.WaitForExit();return p.ExitCode;}}
 catch(Exception e){MessageBox.Show(e.Message,"Deadpool Toolkit Launcher");return 2;}}}}
