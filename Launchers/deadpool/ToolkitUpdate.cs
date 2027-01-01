using System;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
class ToolkitUpdate{
 [STAThread] static int Main(string[] args){
 if(args.Length==2&&args[0]=="--widescreen")return Host.WideSession(args[1]);
 try{
 var stage=new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);Guid id;
 if(args.Length!=2||!Guid.TryParseExact(stage.Name,"N",out id)||stage.Parent.Name!="LauncherUpdates"||args[1]!="Deadpool Toolkit Launcher.exe")throw new IOException("Invalid update folder.");
 string root=stage.Parent.Parent.FullName,ui=Path.Combine(root,"LauncherUI"),host=Path.Combine(root,args[1]),previous=Path.Combine(stage.FullName,"previous");
 if(!File.Exists(host)||Directory.Exists(previous))throw new IOException("Close the game and retry.");
 try{using(var child=Process.GetProcessById(int.Parse(args[0])))if(!child.WaitForExit(30000))throw new IOException("Close the toolkit and retry.");}catch(ArgumentException){}
 // The interface can exit before the game-specific executable releases its file.
 string[] files={args[1],"Hub.dll","ToolkitUpdate.exe"};
 string[] targets={host,Path.Combine(ui,files[1]),Path.Combine(ui,files[2])};
 Directory.CreateDirectory(previous);
 for(int i=0;i<files.Length;i++){
   if(!File.Exists(Path.Combine(stage.FullName,files[i])))throw new IOException("Incomplete update. Download the full Deadpool ZIP.");
   File.Copy(targets[i],Path.Combine(previous,files[i]));
 }
 int applied=0;
 try{
 for(;applied<files.Length;applied++){
   for(int attempt=0;;attempt++){
     try{File.Replace(Path.Combine(stage.FullName,files[applied]),targets[applied],null);break;}
     catch(IOException){if(attempt>=30)throw;Thread.Sleep(250);}
     catch(UnauthorizedAccessException){if(attempt>=30)throw;Thread.Sleep(250);}
   }
 }
 using(var next=Process.Start(new ProcessStartInfo(host){WorkingDirectory=root,UseShellExecute=false})){
 if(next.WaitForExit(5500)&&next.ExitCode!=0)throw new IOException("The new launcher failed to start.");}
 }catch{
   for(int i=applied-1;i>=0;i--)File.Copy(Path.Combine(previous,files[i]),targets[i],true);
   throw;
 }
 return 0;
 }catch(Exception e){MessageBox.Show(e.Message,"Toolkit update");return 1;}
 }
}
