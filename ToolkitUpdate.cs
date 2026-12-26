using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
class ToolkitUpdate{
 [STAThread] static int Main(string[] args){
 try{
 var stage=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);Guid id;
 if(args.Length!=2||!Guid.TryParseExact(stage.Name,"N",out id)||stage.Parent.Name!="LauncherUpdates"||Path.GetFileName(args[1])!=args[1]||!args[1].EndsWith(" Toolkit Launcher.exe"))throw new IOException("Invalid update folder.");
 string root=stage.Parent.Parent.FullName,ui=Path.Combine(root,"LauncherUI"),host=Path.Combine(root,args[1]),previous=Path.Combine(stage.FullName,"previous");
 if(!File.Exists(host)||Directory.Exists(previous))throw new IOException("Close the game and retry.");
 try{using(var child=Process.GetProcessById(int.Parse(args[0])))if(!child.WaitForExit(30000))throw new IOException("Close the toolkit and retry.");}catch(ArgumentException){}
 Thread.Sleep(1500);
 string[] files={"Hub.dll","ToolkitUpdate.exe"};
 Directory.CreateDirectory(previous);
 foreach(string n in files)File.Copy(Path.Combine(ui,n),Path.Combine(previous,n));
 try{
 foreach(string n in files)File.Replace(Path.Combine(stage.FullName,n),Path.Combine(ui,n),null);
 using(var next=Process.Start(new ProcessStartInfo(host){WorkingDirectory=root,UseShellExecute=false})){
 if(next.WaitForExit(5500)&&next.ExitCode!=0)throw new IOException("The new launcher failed to start.");}
 }catch{foreach(string n in files)File.Copy(Path.Combine(previous,n),Path.Combine(ui,n),true);throw;}
 return 0;
 }catch(Exception e){MessageBox.Show(e.Message,"Toolkit update");return 1;}
 }
}