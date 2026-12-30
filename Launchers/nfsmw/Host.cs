using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using System.Windows.Forms;
[assembly:System.Reflection.AssemblyVersion("1.1.0.0")]
class Host{
 [STAThread] static int Main(){
 bool owner;
 using(var m=new Mutex(true,@"Local\SkyforgerPT.NFSMW.Toolkit",out owner)){
 if(!owner)return 1;
 try{var dir=AppDomain.CurrentDomain.BaseDirectory;using(var p=Process.Start(new ProcessStartInfo(Path.Combine(dir,@"LauncherUI\Hub.exe")){UseShellExecute=false,WorkingDirectory=dir})){p.WaitForExit();return p.ExitCode;}}
 catch(Exception e){MessageBox.Show(e.Message,"NFSMW Toolkit Launcher");return 2;}}}}





