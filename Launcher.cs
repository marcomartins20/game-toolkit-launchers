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
 static string root=AppDomain.CurrentDomain.BaseDirectory, save=root+"Save", backups=root+"Backups", exe=root+"Driver.exe", ini=save+@"\graphics.ini", lang=root+"gameconfig.txt";
 static string docs=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), link=Path.Combine(docs,@"Ubisoft\Driver San Francisco");
 static string held=link+".DSF-Launcher.original";
 static string[] configs={ini,lang};
 static void Check(bool ok,string msg){if(!ok)throw new IOException(msg);}
 static bool Running(){return Process.GetProcessesByName("Driver").Length>0;}
 static void Idle(){Check(!Running(),"Close Driver: San Francisco first.");}
 static void Prepare(){
 Idle();Check(File.Exists(exe)&&File.Exists(lang),"Place Launcher.exe next to Driver.exe and gameconfig.txt.");
 Check(docs.Length>0,"Documents is unavailable.");
 if(Directory.Exists(root+"! Portable Save")&&!Directory.Exists(save))Directory.Move(root+"! Portable Save",save);
 Directory.CreateDirectory(save);Check((File.GetAttributes(save)&FileAttributes.ReparsePoint)==0,"Save must be a local folder.");
 if(!File.Exists(ini))File.WriteAllText(ini,"Fullscreen = 1\r\nVSync = 0\r\nPreciseVSync = 0\r\nWidth = 3440\r\nHeight = 1440\r\nRenderQuality = 2\r\nAntiAliasing = 1\r\nRadialBlur = 0\r\n");
 }
 static string Hash(string path){using(var s=File.OpenRead(path))using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 static int State(int i){
 var a=assets[i];string f=root+a[0];
 if(!File.Exists(f))return i>=4?0:-1;
 string h=Hash(f);return h==a[1]?1:h==a[2]?0:-1;}
 static void SetMod(int i,bool on){
 int state=State(i);var a=assets[i];string f=root+a[0];
 Check(state>=0,"Missing or unrecognized file. No changes made to "+a[0]);
 if(state==(on?1:0))return;
 if(i>=4&&!on){File.Delete(f);return;}
 Directory.CreateDirectory(Path.GetDirectoryName(f));
 string tmp=f+"."+Guid.NewGuid()+".tmp";
 try{
 using(var src=typeof(Launcher).Assembly.GetManifestResourceStream("asset"+i))
 using(var z=new System.IO.Compression.GZipStream(src,System.IO.Compression.CompressionMode.Decompress))
 using(var input=i<4?File.OpenRead(f):Stream.Null)
 using(var output=File.Create(tmp)){
 int left=int.Parse(a[on?3:4]);byte[] b=new byte[65536],x=new byte[b.Length];
 while(left>0){int n=z.Read(b,0,Math.Min(left,b.Length));Check(n>0,"Incomplete embedded patch.");
 int count=input.Read(x,0,n);for(int j=0;j<count;j++)b[j]^=x[j];output.Write(b,0,n);left-=n;}}
 Check(Hash(tmp)==a[on?1:2],"Verification failed for "+f);
 if(i<4)File.Replace(tmp,f,null);else File.Move(tmp,f);
 }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 static string English(string data){
 foreach(string key in new[]{"LANGUAGE","SUBTITLE","AUDIO","VIDEOVOCALID"})
 data=Regex.Replace(data,"(?im)^"+key+@"=(?!ENG(?:[:\s]|$))[^\r\n]*\r?\n?","");
 foreach(string k in new[]{"DEFAULTLANGUAGE","DEFAULTSUBTITLE","DEFAULTAUDIO"})data=Edit(data,k,"ENG");
 return data;}
 static string[] names={"Ultrawide fix   /   3440 × 1440","Shiny Roads","Uplay & Deluxe Events","Post Process Re-Enabled","Character Skin and Cloth Fix"};
 CheckBox[] mods=new CheckBox[5];
 static bool HasSave(){return Directory.GetFiles(save,"autosave.dat",SearchOption.AllDirectories).Length>0;}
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
 var p=new ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /v:off /c mklink /J \"%DSF_LINK%\" \"%DSF_SAVE%\""){UseShellExecute=false,CreateNoWindow=true};
 p.EnvironmentVariables["DSF_LINK"]=link;p.EnvironmentVariables["DSF_SAVE"]=save;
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
 foreach(string f in new[]{lang})File.Copy(f,Path.Combine(dir,Path.GetFileName(f)));
 return dir;
 }
 static void Restore(string source){
 Idle(); Check(Directory.GetFiles(source,"autosave.dat",SearchOption.AllDirectories).Length>0,"This folder contains no autosave.dat.");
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
 Label status,profiles;bool playing;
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
 data[lang]=English(data[lang]);
 var changed=new Dictionary<int,bool>();
 for(int i=0;i<assets.Length;i++){
 if(i>4&&!mods[4].Checked)continue;
 int st=State(i);Check(st>=0,"Unknown file or missing game data. Check "+assets[i][0]);
 if(mods[Math.Min(i,4)].Checked!=(st==1))changed[i]=st==1;}
 var files=configs.Where(f=>data[f]!=originals[f]).ToList();
 foreach(string f in files)Check(File.ReadAllText(f,enc)==originals[f],"A settings file changed outside the launcher. Reload before saving.");
 if(files.Count>0)Backup("settings");
 var written=new List<string>();
 try{
 foreach(string f in files){Write(f,data[f]);written.Add(f);}
 foreach(var kv in changed)SetMod(kv.Key,!kv.Value);

 }catch{foreach(var f in written)Write(f,originals[f]);foreach(var kv in changed)SetMod(kv.Key,kv.Value);throw;}
 foreach(var commit in commits)commit();
 foreach(var f in files)originals[f]=data[f];
 status.Text="Settings and mods saved";
 }
 void UpdateProfiles(){profiles.Text=HasSave()?"Autosave found   /   "+new FileInfo(Directory.GetFiles(save,"autosave.dat",SearchOption.AllDirectories)[0]).LastWriteTime.ToString("yyyy-MM-dd HH:mm"):"No autosave yet";}
 void Play(){
 Apply();if(HasSave()){
 Backup("auto");
 }
 try{
 Mount();var p=Process.Start(new ProcessStartInfo(exe){WorkingDirectory=root,UseShellExecute=false});
 playing=true;Hide();
 var timer=new System.Windows.Forms.Timer{Interval=800};
 timer.Tick+=(o,e)=>{if(!p.HasExited||Running())return;timer.Stop();timer.Dispose();p.Dispose();playing=false;Show();Activate();
 try{Recover();reload=true;Close();status.Text="Game closed";}catch(Exception err){MessageBox.Show(err.Message);}};
 timer.Start();
 }catch{if(!Running())Recover();throw;}
 }
 Launcher(){
 Text="Driver: San Francisco   /   Portable";BackColor=ink;ForeColor=Color.White;Font=Face(10);ClientSize=new Size(835,632);StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 LabelAt(this,"DRIVER",23,9,167,54,29,gold,true);LabelAt(this,"SAN FRANCISCO",27,59,170,24,11,Color.White,true);
 LabelAt(this,"PORTABLE    /    1.0",230,25,200,28,10,muted,true);
 LabelAt(this,"VERSION 1.04    /    ENGLISH",230,51,360,26,10,gold,true);
 Btn(this,"▶     PLAY",632,24,182,56,Play,true);
 Page("Display","Graphics settings","Use 3440 × 1440 with the ultrawide fix. For a standard 16:9 screen, turn it off under Mods and set the matching resolution here.");
 Field(ini,"Width","Width","3440",null,640,16384);
 Field(ini,"Height","Height","1440",null,480,8640);
 Toggle(ini,"Fullscreen","Fullscreen");Toggle(ini,"VSync","Vertical sync");Toggle(ini,"PreciseVSync","Precise vertical sync");
 Field(ini,"RenderQuality","Render quality","2","0|1|2");Field(ini,"AntiAliasing","Anti-aliasing","1","0|1|2|3");
 Toggle(ini,"RadialBlur","Radial blur");
 Page("Mods","Embedded mods","Save applies the selected patches. Clear a checkbox and save to restore the original version. Unknown files are protected.");
 for(int i=0;i<5;i++){
 int st=State(i);
 mods[i]=Add(area,new CheckBox{Checked=st==1||(i==4&&st==0&&!File.Exists(root+"DX9Settings.ini")),ForeColor=Color.White},26,97+i*47,545,40,names[i]);
 if(st<0)mods[i].Text+="    /    Check files";}
 Btn(area,"Select all five mods",24,355,257,43,()=>{foreach(var box in mods)box.Checked=true;});
 Page("Language","English language","Save or Play applies the English settings to gameconfig.txt. Your original language files stay in place.");
 int n=0;foreach(string label in new[]{"Menu text","Subtitles","Spoken dialogue","Video audio"}){
 LabelAt(area,label,24,105+n*52,260,40,11,Color.White);LabelAt(area,"English",339,105+n++*52,200,40,11,gold,true);}
 Page("Profiles","Portable saves","Save holds your profiles and game settings. Backups contains private copies. Keep both folders out of shared packages.");
 profiles=LabelAt(area,"",24,97,550,42,12,gold,true);UpdateProfiles();
 Btn(area,"Open Save folder",24,153,257,42,()=>Process.Start(save));Btn(area,"Open Backups folder",298,153,257,42,()=>{Directory.CreateDirectory(backups);Process.Start(backups);});
 Btn(area,"Create backup",24,207,257,42,()=>{Backup("manual");status.Text="Backup saved in Backups";});
 Btn(area,"Restore backup",298,207,257,42,()=>{using(var dlg=new FolderBrowserDialog{Description="Select the Save folder to restore",SelectedPath=backups,ShowNewFolderButton=false}){
 if(dlg.ShowDialog()==DialogResult.OK&&MessageBox.Show("Replace all profiles and game settings? The launcher will back up your current files first.","Restore saved games",MessageBoxButtons.YesNo)==DialogResult.Yes){Restore(dlg.SelectedPath);reload=true;Close();}}});
 LabelAt(area,"The launcher backs up existing profiles before each game session. Restoring replaces the entire Save folder and keeps your installed mods.",24,268,526,85,10,muted);
 status=LabelAt(this,"Ready to play",24,565,472,47,10,muted);
 Btn(this,"Reload",507,567,142,43,()=>{reload=true;Close();});
 Btn(this,"Save",662,567,152,43,Apply,true);
 SelectPage(0);FormClosing+=(o,e)=>{if(playing)e.Cancel=true;};
 }
 static bool reload;
 [STAThread] static void Main(){
 Thread.CurrentThread.CurrentUICulture=CultureInfo.GetCultureInfo("en-US");Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
 try{bool first;using(var mutex=new Mutex(true,@"Local\DriverSanFranciscoPortable_5A8D",out first)){
 Check(first,"The launcher is already running.");
 Prepare();Recover();
 do{reload=false;using(var form=new Launcher())Application.Run(form);}while(reload);
 }}catch(Exception e){MessageBox.Show(e.Message,"Driver • Launcher",MessageBoxButtons.OK,MessageBoxIcon.Error);}
 }
}





