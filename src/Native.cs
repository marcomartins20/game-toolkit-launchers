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
partial class Ultrawide {

 const string gameTitle="Pariah", releaseName="1.2";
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
 static string VerifyMicrosoft(string path){
        var action=new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
        var file=new TrustFile{size=(uint)Marshal.SizeOf(typeof(TrustFile)),path=path};
        var data=new TrustData{size=(uint)Marshal.SizeOf(typeof(TrustData)),ui=2,choice=1,file=Marshal.AllocHGlobal((int)file.size)};
        Marshal.StructureToPtr(file,data.file,false);
        try{
            if(WinVerifyTrust(new IntPtr(-1),ref action,ref data)!=0)
                throw new IOException("Windows could not verify the installer signature. Setup was cancelled.");
            using(var cert=new X509Certificate2(X509Certificate.CreateFromSignedFile(path))){
                var publisher=cert.GetNameInfo(X509NameType.SimpleName,false);
                var simple=publisher.ToLowerInvariant().Replace(".","").Trim();
                if(simple!="microsoft corporation"&&simple!="microsoft windows")
                    throw new IOException("Unexpected publisher. Setup was cancelled.");
                return publisher;
            }
        }finally{Marshal.DestroyStructure(data.file,typeof(TrustFile));Marshal.FreeHGlobal(data.file);}
    }

 static List<List<object>> panelRows=new List<List<object>>();
 static List<Action<string>> commands=new List<Action<string>>();
 static List<object> Line(params string[] labels){
   var line=new List<object>();panelRows.Add(line);foreach(var x in labels)if(!String.IsNullOrWhiteSpace(x))Field(line,"label",x,null);
   return line;
 }
 static void Field(List<object> row,string kind,string text,Action<string> action,bool enabled=true,double val=0,string[] items=null,double min=0,double max=0,double step=1){
   int id=commands.Count;commands.Add(action);row.Add(new{id,kind,text,items,enabled,min,max,step,val});
 }
 static void Act(List<object> row,string name,Action a,bool enabled=true){Field(row,"button",name,v=>a(),enabled);}
 static bool Present(string file){
   var system=Environment.GetFolderPath(Environment.SpecialFolder.SystemX86);
   return new[]{Path.Combine(homeDir,"System"),system}.Any(dir=>File.Exists(Path.Combine(dir,file))&&new FileInfo(Path.Combine(dir,file)).Length>0);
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
   Report("Windows App SDK",File.Exists(NativeApp),"WinUI 3   /   x64   /   self-contained");
   long release=Convert.ToInt64(Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full","Release",0));
   var net=Line(".NET Framework",release>=528040?"Detected   •   4.8 or newer":"4.8 required");
   if(release<528040){Act(net,"Download",()=>Website("https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48"));Act(net,"Install…",()=>Setup("ndp48"));}
   Dependency("Graphics, sound and input","d3d8.dll dsound.dll dinput8.dll");Report("Pariah",File.Exists(Path.Combine(homeDir,@"System\Pariah.exe")),"System / Pariah.exe");Report("SDL 3.4.22",typeof(Ultrawide).Assembly.GetManifestResourceNames().Contains("SDL3.dll"),"Included   /   controller fallback");Act(Line("dgVoodoo 2.87.8",wrap?"Detected   /   borderless mode available":"Optional   /   embedded installer"),"dgVoodoo 2",()=>{selected=page=6;Render();});Act(Line("Creative ALchemy",InstalledAlchemy()+"   /   "+GameAlchemy()),"Audio setup",()=>{selected=page=4;Render();});
 }
 static Process uiClient;
 static int selected;
 static string artFile="";
 static bool exiting;
 static void StartUI(Action<Action> post,Action<string> handle,Func<bool> busy,Action fallback){
   if(uiClient!=null)return;
   try{
   uiClient=Process.Start(new ProcessStartInfo(NativeApp){WorkingDirectory=homeDir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8});
   uiClient.OutputDataReceived+=(o,e)=>post(()=>{
     if(exiting)return;if(e.Data=="live"){LiveStatus(connected,false,padLive==null?"":padLive.Text);return;}
     if(e.Data==null){uiClient=null;fallback();return;}
     if(busy()&&e.Data!="poll"){Publish("Wait for the game to close.");return;}
     try{handle(e.Data);if(!exiting)Publish("");}catch(Exception err){Publish(err.GetBaseException().Message);}
   });
   uiClient.BeginOutputReadLine();Publish("");
   }catch{uiClient=null;fallback();}
 }
 static void LiveStatus(bool padFound,bool wheel,string state){try{uiClient.StandardInput.WriteLine("@|"+(padFound?"1":"0")+"|"+(wheel?"1":"0")+"|"+Convert.ToBase64String(Encoding.UTF8.GetBytes(state??"")));uiClient.StandardInput.Flush();}catch(IOException){}}
 static void ExitUI(){
   exiting=true;
   if(uiClient!=null)try{uiClient.StandardInput.WriteLine("exit");uiClient.StandardInput.Flush();}catch(IOException){}
 }
 static void DoSet(string cmd){
   string[] p=cmd.Split(' ');commands[int.Parse(p[1])](Encoding.UTF8.GetString(Convert.FromBase64String(p[2])));
 }
 static void WriteState(string[] pages,bool[] enabled,string status,bool busy,string error){
   if(uiClient==null||uiClient.HasExited)return;
   var state=new{game=gameTitle,version=releaseName,pages,page=selected,enabled,status,rows=panelRows,busy,art=artFile,error};
   uiClient.StandardInput.WriteLine(String.Concat(new JavaScriptSerializer().Serialize(state).Select(c=>c>127?"\u005Cu"+((int)c).ToString("x4"):c.ToString())));uiClient.StandardInput.Flush();
 }
 
 sealed class NativeChoice{public string[] list;public int index;public Action<int> set;}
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
     var pick=b.Tag as NativeChoice;string name=Caption(b).Trim();
     if(pick!=null){Field(row,"drop",name,v=>pick.set(Array.IndexOf(pick.list,v)),b.IsEnabled,pick.index,pick.list);return;}
     if(name=="−"||name=="+")return;
     if(b.Tag is bool)name=(bool)b.Tag?"On":"Off";bool on=name=="On"||name=="●   On";
     bool toggle=on||name=="Off"||name=="○   Off";
     Field(row,toggle?"toggle":"button",name==""?"Open":name,v=>b.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)),b.IsEnabled,on?1:0);return;
   }
   var sl=obj as Slider;
   if(sl!=null){Field(row,"slider","Value",v=>sl.Value=Double.Parse(v,CultureInfo.InvariantCulture),sl.IsEnabled,sl.Value,null,sl.Minimum,sl.Maximum,sl.TickFrequency);return;}
   string txt=Caption(obj).Trim();if(txt!="")Field(row,"label",txt,null);
 }
 static bool GameBusy{get{return running;}}
 static void NativeStart(){
   if(!File.Exists(NativeApp))return;
   win.ShowInTaskbar=false;win.Opacity=0;
   win.Loaded+=(o,e)=>{
     win.Hide();
     try{artFile=Path.Combine(homeDir,"PariahData","Combat.jpg");if(!File.Exists(artFile))using(var s=typeof(Ultrawide).Assembly.GetManifestResourceStream("combat.jpg"))using(var f=File.Open(artFile,FileMode.CreateNew,FileAccess.Write))s.CopyTo(f);}catch{}
     StartUI(a=>win.Dispatcher.BeginInvoke(a),HandleUI,()=>GameBusy,()=>{win.ShowInTaskbar=true;win.Opacity=1;win.Show();win.Activate();});
   };
 }
 static void HandleUI(string cmd){
   if(cmd=="quit"){win.Close();return;}
   if(cmd=="play"){Save(true);return;}
   if(cmd=="save"){Save(false);Render(false);return;}
   if(cmd.StartsWith("page ")){selected=int.Parse(cmd.Substring(5));if(selected<titles.Length){page=selected;Render();}}
   if(cmd.StartsWith("set ")){DoSet(cmd);if(selected<titles.Length)selected=page;}
   if(cmd=="refresh")Render(false);
 }
 static void Publish(string err){
   panelRows.Clear();commands.Clear();
   var menu=titles.Concat(new[]{"Dependencies"}).ToArray();
   var available=menu.Select(x=>true).ToArray();available[8]=connected;
   if(selected==titles.Length)HealthPanel();
   else{
     if(selected==page){foreach(var row in rows.Children)Collect(Line(),row);}
     else Line("Device disconnected","Reconnect the controller and select Refresh.");
   }
   WriteState(menu,available,status.Text,GameBusy,err);
 }

}