using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
[assembly:System.Reflection.AssemblyCompany("SkyforgerPT")]
[assembly:System.Reflection.AssemblyVersion("1.0.0.0")]
class Boot{
 const string name="BW2 Toolkit Launcher.exe";
 static void Apply(int pid){
 string stage=AppDomain.CurrentDomain.BaseDirectory;var folder=new DirectoryInfo(stage);
 Guid key;if(!folder.Name.StartsWith("Update-")||!Guid.TryParseExact(folder.Name.Substring(7),"N",out key)||folder.Parent.Name!="LauncherData")throw new IOException("Invalid staging folder.");
 string dir=folder.Parent.Parent.FullName;string live=Path.Combine(dir,name),ui=Path.Combine(dir,"LauncherUI"),next=Path.Combine(stage,"new"),backup=Path.Combine(stage,"previous");
 if(!File.Exists(live)||!File.Exists(Path.Combine(next,name))||!File.Exists(Path.Combine(next,@"LauncherUI\Hub.dll"))||Directory.Exists(backup))throw new IOException("Update is not ready.");
 try{using(var p=Process.GetProcessById(pid)){if(!p.WaitForExit(30000))throw new IOException("Close the toolkit and retry.");}}catch(ArgumentException){}
 Thread.Sleep(1500);Directory.CreateDirectory(backup);var old=Path.Combine(backup,name);var prev=Path.Combine(backup,"LauncherUI");
 bool installed=false,swapped=false;
 try{File.Move(live,old);Directory.Move(ui,prev);Directory.Move(Path.Combine(next,"LauncherUI"),ui);swapped=true;File.Move(Path.Combine(next,name),live);installed=true;
 var child=Process.Start(new ProcessStartInfo(live){WorkingDirectory=dir,UseShellExecute=false});if(child.WaitForExit(6000)&&child.ExitCode!=0)throw new IOException("The new toolkit did not start.");}
 catch{if(installed)File.Move(live,Path.Combine(next,name));if(swapped)Directory.Move(ui,Path.Combine(next,"LauncherUI"));if(Directory.Exists(prev))Directory.Move(prev,ui);if(File.Exists(old))File.Move(old,live);throw;}
 }
 [STAThread]static int Main(string[] args){try{
 if(args.Length==2&&args[0]=="--apply"){Apply(int.Parse(args[1]));return 0;}
 string dir=AppDomain.CurrentDomain.BaseDirectory;
 string hub=Path.Combine(dir,@"LauncherUI\Hub.exe");
 if(!File.Exists(hub)||!File.Exists(Path.Combine(dir,"white.exe")))throw new IOException("Keep BW2 Toolkit Launcher.exe, LauncherUI and white.exe together.");
 var p=Process.Start(new ProcessStartInfo(hub,args.Length==1&&args[0]=="--qa"?"--qa":""){WorkingDirectory=dir,UseShellExecute=false});p.WaitForExit();return p.ExitCode;
 }catch(Exception e){if(args.Length==2&&args[0]=="--apply"){File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"update-error.txt"),e.Message);}else MessageBox.Show(e.Message,"Black & White 2 Toolkit Launcher by SkyforgerPT");return 1;}}}

