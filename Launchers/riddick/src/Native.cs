using System.Windows;
using System.Windows.Controls;

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Globalization;
using System.Web.Script.Serialization;
partial class R {

 const string gameTitle="The Chronicles of Riddick", releaseName="1.2";
 static readonly string homeDir=AppDomain.CurrentDomain.BaseDirectory;
 static string uiDir=Path.Combine(homeDir,"LauncherUI");
 static string NativeApp{get{return Path.Combine(uiDir,"Hub.exe");}}
 [DllImport("user32.dll",CharSet=CharSet.Unicode,EntryPoint="EnumDisplaySettingsW")]static extern bool ReadMode(string device,int index,IntPtr mode);
 static string[] AllModes(IEnumerable<string> defaults){
   var list=defaults.ToList();var mem=Marshal.AllocHGlobal(220);
   try{for(int i=0;i<4096;i++){
     Marshal.WriteInt16(mem,68,220);Marshal.WriteInt16(mem,70,0);
     if(!ReadMode(null,i,mem))break;
     var name=Marshal.ReadInt32(mem,172)+" × "+Marshal.ReadInt32(mem,176);
     if(!list.Any(x=>x.Split('•')[0].Trim()==name))list.Add(name);
   }}finally{Marshal.FreeHGlobal(mem);}
   return list.ToArray();
 }
 static void MigrateSaves(){
   string dest=Path.Combine(homeDir,"Saves");
   foreach(string n in new[]{"Save","! Portable Save"}){
     string old=Path.Combine(homeDir,n);
     if(!Directory.Exists(old))continue;
     if((File.GetAttributes(old)&FileAttributes.ReparsePoint)!=0)throw new IOException("Review the existing save link before migrating.");
     if(Directory.Exists(dest)){
       if(Directory.EnumerateFileSystemEntries(old).Any())throw new IOException("Both "+n+" and Saves exist. Back up and reconcile these profiles first. Nothing was replaced.");
       continue;
     }
     Directory.Move(old,dest);
   }
   Directory.CreateDirectory(dest);
   if((File.GetAttributes(dest)&FileAttributes.ReparsePoint)!=0)throw new IOException("Saves must be a local folder.");
 }
 static List<List<object>> panelRows=new List<List<object>>();
 static List<Action<string>> commands=new List<Action<string>>();
 static List<object> Line(params string[] labels){
   var line=new List<object>();panelRows.Add(line);foreach(var x in labels)if(!String.IsNullOrWhiteSpace(x))Field(line,"label",x,null);
   return line;
 }
 static void Field(List<object> row,string kind,string text,Action<string> action,bool enabled=true,double val=0,string[] items=null,double min=0,double max=0,double step=1){
   int id=commands.Count;commands.Add(enabled?action:null);row.Add(new{id,kind,text,items,enabled,min,max,step,val});
 }
 static void Act(List<object> row,string name,Action a,bool enabled=true){Field(row,"button",name,v=>a(),enabled);}
 static bool Present(string file){
   var system=Environment.GetFolderPath(Environment.SpecialFolder.SystemX86);
   return new[]{bin,system}.Any(dir=>File.Exists(Path.Combine(dir,file))&&new FileInfo(Path.Combine(dir,file)).Length>0);
 }
 static void Setup(string file){
   using(var picker=new System.Windows.Forms.OpenFileDialog{Title="Select the downloaded Microsoft installer",Filter="Microsoft installer|"+file+"*.exe",RestoreDirectory=true}){
     if(picker.ShowDialog()!=System.Windows.Forms.DialogResult.OK)return;
     var path=picker.FileName;
     if(!Path.GetFileName(path).StartsWith(file,StringComparison.OrdinalIgnoreCase))throw new IOException("Select "+file+".exe.");
     using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
       var publisher=VerifyMicrosoft(path);
       if(System.Windows.Forms.MessageBox.Show("Run "+Path.GetFileName(path)+" by "+publisher+"?","Microsoft setup",System.Windows.Forms.MessageBoxButtons.YesNo)!=System.Windows.Forms.DialogResult.Yes)return;
       using(var process=Process.Start(new ProcessStartInfo(path){WorkingDirectory=Path.GetDirectoryName(path),UseShellExecute=true}))process.WaitForExit();
     }
   }
 }
 static void Website(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 static void Dependency(string title,string files,string website="",string installer=""){
   var missing=files.Split(' ').Where(x=>!Present(x)).ToArray();
   bool ok=missing.Length==0;
   var line=Line(title,ok?"Detected   •   "+files:"Missing   •   "+String.Join(", ",missing));
   if(website!=""){Act(line,"Download",()=>Website(website),!ok);Act(line,"Install…",()=>Setup(installer),!ok);}
 }
 static void Report(string name,bool ok,string note){Line(name,(ok?"Detected":"Check files")+"   •   "+note);}
 static void HealthPanel(){
   Line("System check","Refresh rescans local files. For missing runtimes, download from Microsoft, then choose Install and review the signed setup.");
   Report("Launcher runtime",File.Exists(NativeApp)&&File.Exists(Path.Combine(uiDir,"Hub.dll")),"Windows x64");
   long release=Convert.ToInt64(Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full","Release",0));
   var net=Line(".NET Framework",release>=528040?"Detected   •   4.8 or newer":"4.8 required");
   if(release<528040){Act(net,"Download",()=>Website("https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48"));Act(net,"Install…",()=>Setup("ndp48"));}
   Dependency("Legacy DirectX   /   x86","xinput1_3.dll","https://www.microsoft.com/en-us/download/details.aspx?id=35","dxwebsetup");Dependency("OpenGL, sound and input","opengl32.dll dsound.dll dinput.dll");Report("SDL 3.4.22",padError=="","Included   /   controller fallback");Act(Line("CUbe UW",File.Exists(manifest)||ExternalCube()?"Detected":"Optional   /   download and install from Mods & fixes"),"Mods & fixes",()=>{selected=3;Go(3);});Act(Line("Game files","Check the engine, NTFS and portable paths."),"System check",()=>{selected=8;Go(8);});
 }
 static Process client;
 static int selected;
 static string artFile="";
 static bool exiting,exitReplyPending;
 // The hub requests a new page after 900 ms. Hold this request until exit so it stays idle while playing.
 static void ResumeUI(){
   if(!exitReplyPending||GameBusy)return;
   exitReplyPending=false;
   if(client!=null&&!exiting)Publish("");
 }
 static void StartUI(Action<Action> post,Action<string> handle,Func<bool> busy,Action fallback){
   if(client!=null)return;
   try{
   client=Process.Start(new ProcessStartInfo(NativeApp){WorkingDirectory=homeDir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8});
   client.OutputDataReceived+=(o,e)=>post(()=>{
     if(exiting)return;if(e.Data=="live"){LiveStatus(HasPad,false,live==null?"":live.Text);return;}
     if(e.Data==null){client=null;fallback();return;}
     if(busy()){
       if(e.Data=="poll"){exitReplyPending=true;return;}
       Publish("Wait for the game to close.");return;
     }
     try{handle(e.Data);if(!exiting)Publish("");}catch(Exception err){Publish(err.GetBaseException().Message);}
   });
   client.BeginOutputReadLine();Publish("");
   }catch{client=null;fallback();}
 }
 static void LiveStatus(bool padFound,bool wheel,string state){try{client.StandardInput.WriteLine("@|"+(padFound?"1":"0")+"|"+(wheel?"1":"0")+"|"+Convert.ToBase64String(Encoding.UTF8.GetBytes(state??"")));client.StandardInput.Flush();}catch(IOException){}}
 static void ExitUI(){
   exiting=true;
   if(client!=null)try{client.StandardInput.WriteLine("exit");client.StandardInput.Flush();}catch(IOException){}
 }
 static void DoSet(string cmd){
   string[] p=cmd.Split(' ');var apply=commands[int.Parse(p[1])];
   if(apply!=null)apply(Encoding.UTF8.GetString(Convert.FromBase64String(p[2])));
 }
 static void WriteState(string[] pages,bool[] enabled,string status,bool busy,string error){
   if(client==null||client.HasExited)return;
   var state=new{game=gameTitle,version=releaseName,pages,page=selected,enabled,status,rows=panelRows,busy,art=artFile,error};
   client.StandardInput.WriteLine(String.Concat(new JavaScriptSerializer().Serialize(state).Select(c=>c>127?"\u005Cu"+((int)c).ToString("x4"):c.ToString())));client.StandardInput.Flush();
 }
 
 sealed class Choice{public string[] list;public int index;public Action<int> set;}
 static string Caption(object obj){
   if(obj==null)return "";
   var t=obj as TextBlock;if(t!=null)return t.Text.Length==1&&t.Text[0]>=0xE000?"":t.Text;
   if(obj is string)return (string)obj;
   var d=obj as Decorator;if(d!=null)return Caption(d.Child);
   var p=obj as Panel;if(p!=null)return String.Join(" ",p.Children.Cast<object>().Select(Caption).Where(x=>x!=""));
   var cc=obj as ContentControl;if(cc!=null)return Caption(cc.Content);
   return "";
 }
 static void Collect(List<object> row,object obj){
   var d=obj as Decorator;if(d!=null){Collect(row,d.Child);return;}
   var p=obj as Panel;if(p!=null){foreach(var c in p.Children)Collect(row,c);return;}
   var b=obj as Button;
   if(b!=null){
     var pick=b.Tag as Choice;string name=Caption(b).Trim();
     if(pick!=null){Field(row,"drop",name,v=>pick.set(Array.IndexOf(pick.list,v)),b.IsEnabled,pick.index,pick.list);return;}
     if(name=="−"||name=="+")return;
     bool on=name=="On"||name=="●   On";
     bool toggle=on||name=="Off"||name=="○   Off";
     Field(row,toggle?"toggle":"button",name==""?"Open":name,v=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)),b.IsEnabled,on?1:0);return;
   }
   var sl=obj as Slider;
   if(sl!=null){Field(row,"slider","Value",v=>sl.Value=Double.Parse(v,CultureInfo.InvariantCulture),sl.IsEnabled,sl.Value,null,sl.Minimum,sl.Maximum,sl.TickFrequency);return;}
   string txt=Caption(obj).Trim();if(txt!="")Field(row,"label",txt,null);
 }
 static bool GameBusy{get{return running!=null;}}
 static void NativeStart(){
   if(!File.Exists(NativeApp))return;
   win.ShowInTaskbar=false;win.Opacity=0;
   win.Loaded+=(o,e)=>{
     win.Hide();
     try{artFile=At(@"LauncherContent\Background.png");}catch{}
     StartUI(a=>win.Dispatcher.BeginInvoke(a),HandleUI,()=>GameBusy,()=>{win.ShowInTaskbar=true;win.Opacity=1;win.Show();win.Activate();});
   };
 }
 static void HandleUI(string cmd){
   if(cmd=="quit"){win.Close();return;}
   if(cmd=="play"){StartGame();return;}
   if(cmd=="save"){Save(false);Render(false);status.Text="Settings saved";return;}
   if(cmd.StartsWith("page ")){selected=int.Parse(cmd.Substring(5));if(selected<pages.Length){page=selected;Render();}}
   if(cmd.StartsWith("set ")){DoSet(cmd);if(selected<pages.Length)selected=page;}
   if(cmd=="refresh"){Scan();Render(false);}
 }
 static void Publish(string err){
   panelRows.Clear();commands.Clear();
   var menu=pages.Concat(new[]{"Dependencies"}).ToArray();
   var available=menu.Select(x=>true).ToArray();available[5]=HasPad;
   if(selected==pages.Length)HealthPanel();
   else{
     if(selected==page){foreach(var row in rows.Children)Collect(Line(),row);}
     else Line("Device disconnected","Reconnect the controller and select Refresh.");
   }
   WriteState(menu,available,status.Text,GameBusy,err);
 }

}
