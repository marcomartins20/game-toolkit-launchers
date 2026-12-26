using System.Windows.Forms;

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
partial class Launcher {

 const string gameTitle="Driver: San Francisco", releaseName="1.3";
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
[StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct TrustFile {public uint size; public string path; public IntPtr handle,subject;}
    [StructLayout(LayoutKind.Sequential)]
    struct TrustData {
        public uint size;public IntPtr policy,sip;public uint ui,revoke,choice;
        public IntPtr file;public uint action;public IntPtr state,url;public uint flags,context;public IntPtr settings;
    }
    [DllImport("wintrust.dll",ExactSpelling=true)] static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref TrustData data);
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
   return new[]{homeDir,system}.Any(dir=>File.Exists(Path.Combine(dir,file))&&new FileInfo(Path.Combine(dir,file)).Length>0);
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
   Report("Game executable",File.Exists(exe),Path.GetFileName(exe));Dependency("Legacy DirectX   /   x86","d3dx9_36.dll xinput1_3.dll d3dx9_43.dll","https://www.microsoft.com/en-us/download/details.aspx?id=35","dxwebsetup");Report("DxWrapper and XInput",bundled||typeof(Launcher).Assembly.GetManifestResourceNames().Contains("dx"),"Included   /   per-session");ModSources();
 }
 static Process client;
 static int selected;
 static string artFile="";
 static bool exiting;
 static void StartUI(Action<Action> post,Action<string> handle,Func<bool> busy,Action fallback){
   if(client!=null)return;
   try{
   client=Process.Start(new ProcessStartInfo(NativeApp){WorkingDirectory=homeDir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8});
   client.OutputDataReceived+=(o,e)=>post(()=>{
     if(exiting)return;if(e.Data=="live"){LiveStatus(instance.nav[2].Enabled||Joystick()>=0,instance.nav[3].Enabled,instance.liveStatus==null?"":instance.liveStatus.Text);return;}
     if(e.Data==null){client=null;fallback();return;}
     if(busy()&&e.Data!="poll"){Publish("Wait for the game to close.");return;}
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
   string[] p=cmd.Split(' ');commands[int.Parse(p[1])](Encoding.UTF8.GetString(Convert.FromBase64String(p[2])));
 }
 static void WriteState(string[] pages,bool[] enabled,string status,bool busy,string error){
   if(client==null||client.HasExited)return;
   var state=new{game=gameTitle,version=releaseName,pages,page=selected,enabled,status,rows=panelRows,busy,art=artFile,error};
   client.StandardInput.WriteLine(String.Concat(new JavaScriptSerializer().Serialize(state).Select(c=>c>127?"\u005Cu"+((int)c).ToString("x4"):c.ToString())));client.StandardInput.Flush();
 }
 
 static Launcher instance;
 static string[] menu={"Display","Mods","Controller","Wheel","Saves","Dependencies"};
 void NativeStart(){
   instance=this;
   if(!File.Exists(NativeApp))return;
   ShowInTaskbar=false;Opacity=0;
   Shown+=(o,e)=>{
     Hide();
     try{artFile=root+@"media\background.jpg";}catch{}
     StartUI(a=>{if(!IsDisposed)BeginInvoke(a);},HandleUI,()=>playing,()=>{Opacity=1;ShowInTaskbar=true;Show();Activate();});
   };
 }
 void HandleUI(string cmd){
   if(cmd=="quit"){ExitUI();Close();return;}
   if(cmd=="play"){Play();return;}
   if(cmd=="save"){Apply();return;}if(cmd=="refresh")Detect();
   if(cmd.StartsWith("page "))selected=int.Parse(cmd.Substring(5));
   if(cmd.StartsWith("set ")){DoSet(cmd);if(selected<pages.Count)selected=activePage;}
 }
 static void Publish(string err){instance.SendPanel(err);}
 void SendPanel(string err){
   panelRows.Clear();commands.Clear();
   var enabledPages=menu.Select(n=>n=="Wheel"?nav[3].Enabled:n=="Controller"?nav[2].Enabled||Joystick()>=0:true).ToArray();
   if(selected==pages.Count)HealthPanel();
   else{
     SelectPage(selected);
     if(menu[selected]=="Controller"||selected==0)FallbackControl();
     if(menu[selected]!="Controller"||nav[2].Enabled){
     var controls=pages[selected].Controls.Cast<Control>().OrderBy(c=>c.Top).ThenBy(c=>c.Left).ToList();
     List<object> row=null;int y=-100;bool hasControl=false;
     foreach(var c in controls){
       if(c.Top<42)continue;
       if(c is Label&&String.IsNullOrWhiteSpace(c.Text))continue;
       if(row==null||c.Top-y>16&&!(c is Label&&hasControl&&c.Top-y<=25&&c.Left<50)){
         row=Line();y=c.Top;hasControl=false;
       }
       string text=c.Text.Replace("&&","&");
       if(c is Label){Field(row,"label",text,null);continue;}
       hasControl=true;
       var check=c as CheckBox;var box=c as ComboBox;var num=c as NumericUpDown;var b=c as Button;var key=c as TextBox;
       if(check!=null)Field(row,"toggle",text,v=>check.Checked=!check.Checked,c.Enabled,check.Checked?1:0);
       if(box!=null)Field(row,box.DropDownStyle==ComboBoxStyle.DropDownList?"drop":"edit",text,v=>{int i=box.Items.IndexOf(v);if(i>=0)box.SelectedIndex=i;else box.Text=v;},c.Enabled,box.SelectedIndex,box.Items.Cast<object>().Select(x=>x.ToString()).ToArray());
       if(num!=null)Field(row,"number",text,v=>num.Value=decimal.Parse(v,CultureInfo.InvariantCulture),c.Enabled,(double)num.Value,null,(double)num.Minimum,(double)num.Maximum,(double)num.Increment);
       if(b!=null)Act(row,text,()=>typeof(Button).GetMethod("OnClick",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(b,new object[]{EventArgs.Empty}),c.Enabled);
       if(key!=null)Field(row,"key",text,v=>typeof(Control).GetMethod("OnKeyDown",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(key,new object[]{new KeyEventArgs((Keys)int.Parse(v))}),c.Enabled);
     }}
   }
   WriteState(menu,enabledPages,status.Text,playing,err);
 }
 [DllImport("winmm.dll")]static extern int joyGetPosEx(int id,[In,Out]uint[] state);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern int GetWindowThreadProcessId(IntPtr hwnd,out int pid);
 [DllImport("user32.dll")]static extern void keybd_event(byte key,byte scan,int flags,IntPtr extra);
 static uint[] joystickData=new uint[13];
 static int Joystick(){
   if(Gamepad()>=0)return -1;
   for(int i=0;i<16;i++){joystickData[0]=52;joystickData[1]=255;if(joyGetPosEx(i,joystickData)==0)return i;}
   return -1;
 }
 void FallbackControl(){
   bool present=Joystick()>=0;
   if(selected==0)return;
   var file=Path.Combine(save,"ControllerFallback.on");
   var line=Line("Legacy gamepad fallback",present?"Use only if native input fails. Left stick sends arrow keys, buttons 1 and 2 send Enter and Escape.":"Available for legacy controllers when XInput is absent.");
   Field(line,"toggle","Controller fallback",v=>{if(File.Exists(file))File.Delete(file);else File.WriteAllText(file,"1");},present,File.Exists(file)?1:0);
 }
 static void WatchPad(Process game){
   int id=Joystick();if(id<0||!File.Exists(Path.Combine(save,"ControllerFallback.on")))return;
   var timer=new System.Windows.Forms.Timer{Interval=18};byte[] keys={37,39,38,40,13,27};bool[] held=new bool[6];
   timer.Tick+=(o,e)=>{
     int pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
     bool end;try{end=game.HasExited;}catch{end=true;}
     bool active=!end&&pid==game.Id&&Gamepad()<0&&joyGetPosEx(id,joystickData)==0;
     uint x=joystickData[2],y=joystickData[3],b=joystickData[8];
     bool[] want={x<16000,x>49000,y<16000,y>49000,(b&1)!=0,(b&2)!=0};
     for(int i=0;i<6;i++)if(held[i]!=(active&&want[i])){held[i]=!held[i];keybd_event(keys[i],0,(held[i]?0:2)|(i<4?1:0),IntPtr.Zero);}
     if(end){timer.Stop();timer.Dispose();}
   };timer.Start();
 }

 static string[] modLinks={"https://community.pcgamingwiki.com/files/file/1987-driver-san-francisco-ultrawide-fix/","https://www.nexusmods.com/driversanfrancisco/mods/14","https://community.pcgamingwiki.com/files/file/3323-driver-san-francisco-uplay-deluxe-events/","https://www.nexusmods.com/driversanfrancisco/mods/6","https://www.nexusmods.com/driversanfrancisco/mods/13"};
 static void ImportMod(int i){
   Idle();
   using(var picker=new FolderBrowserDialog{Description="Choose the extracted mod folder. Only verified files are imported.",ShowNewFolderButton=false}){
     if(picker.ShowDialog()!=DialogResult.OK)return;
     var pending=new Dictionary<string,string>();
     try{
       foreach(int j in Enumerable.Range(i,i==4?4:1)){
         string target=Local(j);
         for(var path=new DirectoryInfo(Path.GetDirectoryName(target));path!=null&&path.FullName.Length>=homeDir.Length;path=path.Parent)
           if(path.Exists)Check((path.Attributes&FileAttributes.ReparsePoint)==0,"Linked mod folder.");
         if(File.Exists(target)){Check(Hash(target)==assets[j][1],"Existing mod file differs. Move it to a backup first.");continue;}
         string source=FindPart(picker.SelectedPath,j,6);
         Check(source!=null,"Missing or unsupported version of "+assets[j][0]+". Check the selected download.");
         Directory.CreateDirectory(Path.GetDirectoryName(target));var stage=target+"."+Guid.NewGuid()+".tmp";
         pending.Add(stage,target);File.Copy(source,stage);Check(Hash(stage)==assets[j][1],"Incorrect file version.");
       }
       foreach(var pair in pending)File.Move(pair.Key,pair.Value);
     }finally{foreach(string temp in pending.Keys)if(File.Exists(temp))File.Delete(temp);}
     instance.ready[i]=CanToggle(i,State(i));instance.mods[i].Enabled=instance.ready[i];instance.ShowMode(false);
     instance.status.Text="Imported. Choose Mods and Save to apply.";
   }
 }
 static string FindPart(string path,int index,int depth){
   if(depth<0||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)return null;
   string file=Path.Combine(path,Path.GetFileName(assets[index][0]));
   if(File.Exists(file)&&(File.GetAttributes(file)&FileAttributes.ReparsePoint)==0&&new FileInfo(file).Length.ToString()==assets[index][3]&&Hash(file)==assets[index][1])return file;
   foreach(string dir in Directory.GetDirectories(path)){var f=FindPart(dir,index,depth-1);if(f!=null)return f;}return null;
 }
 static void ModSources(){
   string[] titles={"Ultrawide fix","Shiny Roads","Uplay & Deluxe events","Post Process Re-Enabled","Character skin and cloth"};
   Line("Optional community mods","Download from the author, extract the archive and select its folder. Only known versions can be installed.");
   for(int j=0;j<5;j++){
     int i=j;int state=State(i);
     bool ok=bundled||Enumerable.Range(i,i==4?4:1).All(k=>File.Exists(Local(k))&&Hash(Local(k))==assets[k][1]);
     bool allow=!ok&&state==0;
     var line=Line(titles[i],state<0?"Unknown game file • protected":state==1?"Active":ok?(bundled?"Included":"Available in Mods"):"Optional   /   not installed");
     Act(line,"Download",()=>Website(modLinks[i]),allow);Act(line,"Install…",()=>ImportMod(i),allow);
   }
 }

}