using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using System.Threading;
partial class Launcher: Form {
 static string root=AppDomain.CurrentDomain.BaseDirectory, save=root+"Save", backups=root+"Backups", exe=root+"DriverParallelLines.exe", asi=root+@"scripts\DriverParallelLines.WidescreenFix.asi", wi=Path.ChangeExtension(asi,"ini"), dx=root+@"scripts\dxwrapper.ini", audio=root+"alsoft.ini";
 static string docs=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), link=Path.Combine(docs,@"My Games\Driver Parallel Lines");
 static string held=link+".DPL-Launcher.original";
 static string[] configs={wi,dx,audio};
 static void Check(bool ok,string msg){if(!ok)throw new IOException(msg);}
 static bool Running(){return Process.GetProcessesByName("DriverParallelLines").Length>0;}
 static void Idle(){Check(!Running(),"Close Driver: Parallel Lines first.");}
 static void Extract(string dest,string id){
 if(File.Exists(dest))return;
 using(var src=typeof(Launcher).Assembly.GetManifestResourceStream(id)){
 string tmp=dest+"."+Guid.NewGuid()+".tmp";
 using(var f=File.Create(tmp))src.CopyTo(f);
 File.Move(tmp,dest);}
 }
 static void Prepare(){
 Check(File.Exists(exe),"Place Launcher.exe next to DriverParallelLines.exe.");
 Check(!String.IsNullOrEmpty(docs),"The Documents folder is unavailable.");
 Idle();
 Directory.CreateDirectory(root+"scripts");
 if(!File.Exists(asi+".off"))Extract(asi,"fix");
 Extract(root+@"scripts\dxwrapper.asi","wrapper");Extract(root+"dsound.dll","dsound");Extract(root+"dsoal-aldrv.dll","openal");Extract(root+"dinput8.dll","loader");Extract(wi,"wide");Extract(dx,"dx");Extract(audio,"sound");
 Check(!(File.Exists(asi)&&File.Exists(asi+".off")),"The scripts folder contains two copies of Widescreen Fix.");
 if(Directory.Exists(root+"! Portable Save")&&!Directory.Exists(save))Directory.Move(root+"! Portable Save",save);
 Directory.CreateDirectory(save);Check((File.GetAttributes(save)&FileAttributes.ReparsePoint)==0,"Save must be a local folder.");
 }
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
 static extern SafeFileHandle CreateFile(string path,uint access,uint share,IntPtr security,uint mode,uint flags,IntPtr tpl);
 [DllImport("kernel32.dll",SetLastError=true)]
 static extern bool DeviceIoControl(SafeFileHandle h,uint code,IntPtr input,int n,byte[] buf,int size,out int count,IntPtr ov);
 static bool Ours(){
 using(var h=CreateFile(link,0,7,IntPtr.Zero,3,0x02200000,IntPtr.Zero)){
 int n;var b=new byte[16384];
 if(h.IsInvalid||!DeviceIoControl(h,0x900a8,IntPtr.Zero,0,b,b.Length,out n,IntPtr.Zero)||BitConverter.ToUInt32(b,0)!=0xa0000003)return false;
 return String.Equals(Encoding.Unicode.GetString(b,16+BitConverter.ToUInt16(b,8),BitConverter.ToUInt16(b,10)),@"\??\"+save,StringComparison.OrdinalIgnoreCase);
 }}
 static void Recover(){
 if(Ours())Directory.Delete(link,false);
 if(Directory.Exists(held)){
 Check(!Directory.Exists(link)&&!File.Exists(link),"A folder conflict occurred in Documents. The original folder is at "+held);
 Directory.Move(held,link);}
 }
 static void Mount(){
 Directory.CreateDirectory(Path.GetDirectoryName(link));
 Recover();
 if(Directory.Exists(link)){
 Check((File.GetAttributes(link)&FileAttributes.ReparsePoint)==0,"Another link already exists at "+link);
 Directory.Move(link,held);}
 var p=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /v:off /c mklink /J \"%DPL_LINK%\" \"%DPL_SAVE%\""){UseShellExecute=false,CreateNoWindow=true};
 p.EnvironmentVariables["DPL_LINK"]=link;p.EnvironmentVariables["DPL_SAVE"]=save;
 using(var c=Process.Start(p)){c.WaitForExit();Check(c.ExitCode==0&&Ours(),"Could not link Documents to Save. Check folder permissions and junction support.");}
 }
 static void CopyTree(string from,string to){
 Directory.CreateDirectory(to);
 foreach(string item in Directory.GetFileSystemEntries(from)){
 var a=File.GetAttributes(item);Check((a&FileAttributes.ReparsePoint)==0,"Unexpected link: "+item);
 string dest=Path.Combine(to,Path.GetFileName(item));
 if((a&FileAttributes.Directory)!=0)CopyTree(item,dest);else File.Copy(item,dest);}
 }
 static string Backup(string type){
 Idle();string dir=Path.Combine(backups,DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff")+"_"+type);
 CopyTree(save,dir+@"\Save");
 foreach(string f in configs)File.Copy(f,Path.Combine(dir,Path.GetFileName(f)));
 return dir;
 }
 static void Restore(string source){
 Idle(); Check(Directory.GetFiles(source,"*.DPLSave").Length>0,"This folder contains no .DPLSave profiles.");
 Check(!backups.StartsWith(Path.GetFullPath(source).TrimEnd((char)92)+(char)92,StringComparison.OrdinalIgnoreCase),"Select the Save folder inside the backup.");string dir=Backup("before-restore"), stage=dir+@"\temp";
 CopyTree(source,stage);
 string old=dir+@"\previous";Directory.Move(save,old);
 try{Directory.Move(stage,save);}catch{Directory.Move(old,save);throw;}
 }
 static Encoding enc=Encoding.GetEncoding(28591);
 static string Pattern(string k){return @"(?im)^([ \t]*"+Regex.Escape(k)+@"[ \t]*=[ \t]*)([^;\s#]+)";}
 static string Read(string s,string k,string def){
 var m=Regex.Match(s,Pattern(k));return m.Success?m.Groups[2].Value:def;}
 static string Edit(string s,string k,string v){
 var r=new Regex(Pattern(k));
 if(v=="Automatic")return r.Replace(s,m=>"#"+m.Value,1);
 if(r.IsMatch(s))return r.Replace(s,m=>m.Groups[1].Value+v,1);
 var commented=new Regex(@"(?im)^#[ \t]*"+Regex.Escape(k)+@"[ \t]*=[^\r\n]*");
 if(commented.IsMatch(s))return commented.Replace(s,k+" = "+v,1);
 Check(s.StartsWith("[d3d9]"),"Missing setting: "+k);
 return s.Insert(s.IndexOf('\n')+1,k+" = "+v+"\r\n");
 }
 static void Write(string file,string data){
 string tmp=file+"."+Guid.NewGuid()+".tmp";
 File.WriteAllText(tmp,data,enc);File.Replace(tmp,file,null);
 }
 Dictionary<string,string> originals=configs.ToDictionary(f=>f,f=>File.ReadAllText(f,enc));
 List<Action> commits=new List<Action>(); List<Action<Dictionary<string,string>>> changes=new List<Action<Dictionary<string,string>>>();
 static Color ink=Color.FromArgb(22,25,30),card=Color.FromArgb(36,41,48),gold=Color.FromArgb(255,182,52),muted=Color.FromArgb(177,190,204);
 Panel area; List<Panel> pages=new List<Panel>();List<Button> nav=new List<Button>();int row;
 CheckBox enabled;Label status,profiles;bool playing;
 static Font Face(float size,bool bold=false){return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular);}
 static T Add<T>(Control parent,T c,int x,int y,int w,int h,string t) where T:Control{
 c.SetBounds(x,y,w,h);c.Text=t;parent.Controls.Add(c);return c;}
 Label LabelAt(Control p,string t,int x,int y,int w,int h,float size,Color color,bool bold=false){
 return Add(p,new Label{Font=Face(size,bold),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true},x,y,w,h,t);}
 Button Btn(Control p,string text,int x,int y,int w,int h,Action action,bool hot=false){
 var b=Add(p,new Button{BackColor=hot?gold:(p==this?card:Color.FromArgb(56,65,77)),ForeColor=hot?ink:Color.White,Font=Face(10,true),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,h,text);
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>{try{action();}catch(Exception err){MessageBox.Show(this,err.Message,"Driver • Launcher",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};return b;}
 void SelectPage(int n){for(int i=0;i<pages.Count;i++){pages[i].Visible=i==n;nav[i].ForeColor=i==n?gold:muted;nav[i].BackColor=i==n?card:ink;}}
 void Page(string name,string title,string hint){
 int i=pages.Count;nav.Add(Btn(this,name,18,120+i*51,173,46,()=>SelectPage(i)));
 area=Add(this,new Panel{BackColor=card,AutoScroll=true},207,103,607,448,"");pages.Add(area);
 LabelAt(area,title,22,10,558,36,15,Color.White,true);LabelAt(area,hint,23,47,554,41,9,muted);
 row=94;}
 void Field(string file,string k,string name,string def="0",string items=null,decimal min=0,decimal max=1000,int digits=0){
 string old=Read(originals[file],k,def); Func<string> val;
 int y=row;row+=38;
 LabelAt(area,name,24,y,310,31,10,Color.White);
 if(items=="bool"){
 var cb=Add(area,new CheckBox{Checked=old=="1",ForeColor=gold},339,y,222,31,"Enable");val=()=>cb.Checked?"1":"0";}
 else if(items=="key"){
 var t=Add(area,new TextBox{ReadOnly=true,BackColor=ink,ForeColor=gold},339,y+3,221,28,"");
 int code=Convert.ToInt32(old,16);Action show=()=>t.Text=((Keys)code).ToString()+"    •    0x"+code.ToString("X2");show();
 t.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Tab)return;code=e.KeyValue;show();e.SuppressKeyPress=true;};val=()=>"0x"+code.ToString("X2");}
 else if(items!=null){
 var c=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},339,y+2,222,28,"");
 string[] list=items.Split('|');bool indexed=items.StartsWith("@");
 if(indexed)list[0]=list[0].Substring(1);
 c.Items.AddRange(list);if(indexed)c.SelectedIndex=int.Parse(old);else {if(!c.Items.Contains(old))c.Items.Add(old);c.SelectedItem=old;}
 val=()=>indexed?c.SelectedIndex.ToString():c.Text;}
 else{
 decimal a=decimal.Parse(old,CultureInfo.InvariantCulture);
 var num=Add(area,new NumericUpDown{Minimum=Math.Min(min,a),Maximum=Math.Max(max,a),DecimalPlaces=digits,Increment=digits==0?1m:0.05m,Value=a},339,y+2,222,28,old);
 num.Text=a.ToString(CultureInfo.CurrentCulture);num.Value=a;val=()=>num.Value.ToString(CultureInfo.InvariantCulture);}
 string initial=val();commits.Add(()=>initial=val());changes.Add(data=>{if(val()!=initial)data[file]=Edit(data[file],k,val());});}
 void Toggle(string file,string k,string name){Field(file,k,name,"0","bool");}
 void Apply(){
 Idle();var data=new Dictionary<string,string>(originals);
 foreach(var change in changes)change(data);
  if(enabled.Checked){
 Check(Read(data[wi],"SMAA","0")!="1"||Read(data[dx],"AntiAliasing","0")=="0","Turn off MSAA before enabling SMAA.");
 foreach(string axis in new[]{"X","Y"}){
 int max=int.Parse(Read(data[wi],"MaxRes"+axis,"0"));
 Check(max==0||max>=int.Parse(Read(data[wi],"MinRes"+axis,"0")),"The maximum resolution must be at least as large as the minimum.");}
 Check(Read(data[wi],"ManualTurnIndicators","0")!="1"||Read(data[wi],"LeftIndicatorKey","")!=Read(data[wi],"RightIndicatorKey",""),"Choose different keys for the left and right turn signals.");}
 var files=configs.Where(f=>data[f]!=originals[f]).ToList();
 foreach(string f in files)Check(File.ReadAllText(f,enc)==originals[f],"A settings file changed outside the launcher. Reload before saving.");
 if(files.Count>0)Backup("settings");
 var written=new List<string>();
 try{
 foreach(string f in files){Write(f,data[f]);written.Add(f);}
 if(enabled.Checked!=File.Exists(asi))File.Move(enabled.Checked?asi+".off":asi,enabled.Checked?asi:asi+".off");
 }catch{foreach(var f in written)Write(f,originals[f]);throw;}
 foreach(var commit in commits)commit();
 foreach(var f in files)originals[f]=data[f];
 status.Text="Settings saved";
 }


 void UpdateProfiles(){
 var names=Directory.GetFiles(save,"*.DPLSave").Select(f=>Path.GetFileNameWithoutExtension(f)).ToArray();
 profiles.Text=names.Length==0?"No profiles yet. Create one in the game.":String.Join("   /   ",names);}
 void Play(){
 Apply(); if(Directory.GetFiles(save,"*.DPLSave").Length>0){
 Backup("auto");
}
 try{
 Mount();var p=Process.Start(new ProcessStartInfo(exe){WorkingDirectory=root,UseShellExecute=false});
 playing=true;Hide();
 var timer=new System.Windows.Forms.Timer{Interval=800};
 timer.Tick+=(o,e)=>{if(!p.HasExited||Running())return;timer.Stop();timer.Dispose();p.Dispose();playing=false;Show();Activate();
 try{Recover();UpdateProfiles();status.Text="Game closed";}catch(Exception err){MessageBox.Show(err.Message);}};
 timer.Start();
 }catch{if(!Running())Recover();throw;}
 }
 Launcher(){
 Text="Driver: Parallel Lines   /   Portable";BackColor=ink;ForeColor=Color.White;Font=Face(10);ClientSize=new Size(835,632);StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 LabelAt(this,"DRIVER",23,9,167,54,29,gold,true);LabelAt(this,"PARALLEL LINES",27,59,170,24,11,Color.White,true);
 LabelAt(this,"PORTABLE    /    1.0",230,25,200,28,10,muted,true);
 LabelAt(this,"WIDESCREEN FIX    •    SEP 29, 2026",230,51,360,26,10,gold,true);
 Btn(this,"▶     PLAY",632,24,182,56,Play,true);
 Page("Display","Display settings","Set the FPS limit to 0 for uncapped play or the refresh rate to 0 to use the game default. Choose your resolution in the game.");
 string[] modes={"EnableWindowMode","WindowModeBorder","FullscreenWindowMode","ForceExclusiveFullscreen"};
 Func<int,bool> on=i=>Read(originals[dx],modes[i],"0")=="1";
 var mode=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},339,row,222,30,"");
 mode.Items.AddRange(new[]{"Game default","Windowed","Windowed with borders","Borderless fullscreen","Exclusive fullscreen"});
 LabelAt(area,"Display mode",24,row,300,30,10,Color.White);row+=38;
 int last=mode.SelectedIndex=on(3)?4:on(2)?3:on(0)?(on(1)?2:1):0;
 changes.Add(data=>{int i=mode.SelectedIndex;if(i==last)return;bool[] flags={i>=1&&i<=3,i==2,i==3,i==4};for(int j=0;j<4;j++)data[dx]=Edit(data[dx],modes[j],flags[j]?"1":"0");});
 commits.Add(()=>last=mode.SelectedIndex);
 Field(dx,"LimitPerFrameFPS","FPS limit","60",null,0,1000,3);
 Field(dx,"OverrideRefreshRate","Refresh rate (Hz)");
 Field(dx,"ShowFPSCounter","FPS counter","0","@Off|Top left|Top right|Bottom right|Bottom left");
 Toggle(dx,"EnableVSync","Enable VSync");Toggle(dx,"ForceVsyncMode","Force selected VSync setting");
 Toggle(wi,"ClipCursor","Keep cursor inside the window");Toggle(wi,"SkipIntro","Skip intro");
 Page("Graphics","Graphics quality","SMAA and MSAA cannot run together. If you use SMAA, turn off MSAA both here and in the game.");
 enabled=Add(area,new CheckBox{Checked=File.Exists(asi),ForeColor=gold},24,row,530,31,"Widescreen Fix   /   Correct aspect ratio, HUD and radar");row+=38;
 Field(wi,"FOVFactor","Field of view multiplier","1",null,0.2m,3,2);
 Toggle(wi,"ConsoleGamma","Console gamma");Toggle(wi,"SMAA","SMAA anti-aliasing");
 Field(dx,"AntiAliasing","MSAA (1 = maximum)","0","0|1|2|4|8|16");
 Field(dx,"AnisotropicFiltering","Anisotropic filtering (1 = maximum)","0","0|1|2|4|8|16");
 Page("Resolutions","Available resolutions","The game lists up to 100 modes. Use 0 for no limit. To show one resolution, set matching minimum and maximum dimensions.");
 Field(wi,"MinResX","Minimum width","0",null,0,32768);Field(wi,"MinResY","Minimum height","0",null,0,32768);
 Field(wi,"MaxResX","Maximum width","0",null,0,32768);Field(wi,"MaxResY","Maximum height","0",null,0,32768);
 Toggle(wi,"ForceMaxRefreshRate","Highest refresh rate only");
 var screen=Screen.PrimaryScreen.Bounds;LabelAt(area,"Primary display    /    "+screen.Width+" × "+screen.Height,24,row+18,510,35,11,gold,true);
 Page("Driving","Camera and turn signals","Free look replaces the side and rear view controls. To change a key, click its field and press the new key.");
 Toggle(wi,"Enable","Free look with mouse");
 Field(wi,"CameraReturnTimeout","Camera return delay (s)","3",null,0,120,2);
 Field(wi,"CameraReturnSpeed","Camera return speed","2",null,0,100,2);
 Toggle(wi,"TurnIndicators","Automatic turn signals");Toggle(wi,"ManualTurnIndicators","Manual turn signals (LB / RB)");
 Field(wi,"LeftIndicatorKey","Left signal","0xDB","key");Field(wi,"RightIndicatorKey","Right signal","0xDD","key");
 Page("Audio","DSOAL   /   OpenAL Soft","For spatial audio on headphones, select stereo and hrtf. Changes take effect the next time you start the game.");
 string auto="Automatic";
 Field(audio,"channels","Channels",auto,auto+"|mono|stereo|quad|surround51|surround61|surround71|surround714");
 Field(audio,"frequency","Refresh rate (Hz)",auto,auto+"|22050|44100|48000|88200|96000|192000");
 Field(audio,"stereo-mode","Stereo output",auto,auto+"|headphones|speakers");
 Field(audio,"stereo-encoding","Stereo encoding",auto,auto+"|basic|hrtf|uhj|tsme");
 Field(audio,"resampler","Resampler",auto,auto+"|point|linear|spline|gaussian|bsinc12|bsinc24");
 Field(audio,"output-limiter","Output limiter",auto,auto+"|true|false");
 Field(audio,"enable","EAX effects",auto,auto+"|true|false");
 Page("Advanced","DxWrapper   /   Direct3D 9","Disabling the wrapper may prevent display, FPS and filtering settings from taking effect. Change these options only if needed.");
 Toggle(dx,"EnableD3d9Wrapper","Enable Direct3D 9 wrapper");Toggle(dx,"D3d9to9Ex","Convert to Direct3D 9Ex");
 Toggle(dx,"ForceMixedVertexProcessing","Mixed vertex processing");Toggle(dx,"HideWindowFocusChanges","Ignore loss of window focus");
 Toggle(dx,"SetInitialWindowPosition","Set initial window position");
 Field(dx,"InitialWindowPositionLeft","Horizontal position","0",null,-32768,32768);
 Field(dx,"InitialWindowPositionTop","Vertical position","0",null,-32768,32768);Toggle(dx,"DisableLogging","Disable diagnostic logging");
 Page("Profiles","Portable saves","Save holds your profiles and game settings. Backups contains private copies. Keep both folders out of shared packages.");
 profiles=LabelAt(area,"",24,97,550,42,12,gold,true);UpdateProfiles();
 Btn(area,"Open Save folder",24,153,257,42,()=>Process.Start(save));Btn(area,"Open Backups folder",298,153,257,42,()=>{Directory.CreateDirectory(backups);Process.Start(backups);});
 Btn(area,"Create backup",24,207,257,42,()=>{Backup("manual");status.Text="Backup saved in Backups";});
 Btn(area,"Restore backup",298,207,257,42,()=>{using(var dlg=new FolderBrowserDialog{Description="Select the Save folder to restore",SelectedPath=backups,ShowNewFolderButton=false}){
 if(dlg.ShowDialog()==DialogResult.OK&&MessageBox.Show("Replace all profiles and game settings? The launcher will back up your current files first.","Restore saved games",MessageBoxButtons.YesNo)==DialogResult.Yes){Restore(dlg.SelectedPath);UpdateProfiles();status.Text="Saved games restored";}}});
 LabelAt(area,"The launcher backs up existing profiles before each game session. Restoring replaces the entire Save folder and leaves mod settings unchanged.",24,268,526,85,10,muted);
 status=LabelAt(this,"Ready to play",24,565,472,47,10,muted);
 Btn(this,"Reload",507,567,142,43,()=>{reload=true;Close();});
 Btn(this,"Save",662,567,152,43,Apply,true);
 SelectPage(0);FormClosing+=(o,e)=>{if(playing)e.Cancel=true;};
 }
 static bool reload;
 [STAThread] static void Main(){
 Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo("en-US");Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 try{bool first;using(var mutex=new Mutex(true,@"Local\DriverParallelLinesPortable_5A8D",out first)){
 Check(first,"The launcher is already running.");
 Prepare();Recover();
 do{reload=false;using(var form=new Launcher())Application.Run(form);}while(reload);
 }}catch(Exception e){MessageBox.Show(e.Message,"Driver • Launcher",MessageBoxButtons.OK,MessageBoxIcon.Error);}
 }
}




