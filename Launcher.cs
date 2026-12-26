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
 static string[] wheels=Directory.Exists(root+"Input")?Directory.GetFiles(root+"Input","ForceFeedback.ini",SearchOption.AllDirectories).OrderBy(f=>f).ToArray():new string[0];
 static string[] configs=new[]{ini,lang}.Concat(wheels).ToArray();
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
  // The 3440 x 1440 patch contains a single 43:18 aspect constant.
 // Accept other ratios only if normalizing that field reproduces the exact patch.
 const int AspectOffset=0x9E36B0;
 const float Reference=3440f/1440;
 static string Digest(byte[] bytes){
 using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
 static void PutRatio(byte[] bytes,float ratio){BitConverter.GetBytes(ratio).CopyTo(bytes,AspectOffset);}
 static int DisplayState(byte[] bytes){
 if(bytes.Length<AspectOffset+4)return -1;
 string hash=Digest(bytes);
 if(hash==assets[0][2])return 0;
 if(hash==assets[0][1])return 1;
 float ratio=BitConverter.ToSingle(bytes,AspectOffset);
 if(!(ratio>1.8f&&ratio<=4f))return -1;
 PutRatio(bytes,Reference);
 return Digest(bytes)==assets[0][1]?1:-1;}
 static void SetDisplay(float target){
 byte[] bytes=File.ReadAllBytes(exe);
 float previous=BitConverter.ToSingle(bytes,AspectOffset);
 int state=DisplayState(bytes);
 Check(state>=0,"Unrecognized Driver.exe. Restore the matching v1.04 executable.");
 bool wide=target>1.8f;
 Check(!wide||target<=4,"The aspect ratio is outside the supported range.");
 if(wide==(state==1)&&(!wide||target==previous))return;
 if(wide!=(state==1)){
 using(var stream=typeof(Launcher).Assembly.GetManifestResourceStream("asset0"))
 using(var patch=new System.IO.Compression.GZipStream(stream,System.IO.Compression.CompressionMode.Decompress)){
 var chunk=new byte[65536];int count,pos=0;
 while((count=patch.Read(chunk,0,chunk.Length))>0)
 for(int n=0;n<count;n++)bytes[pos++]^=chunk[n];}
 Check(Digest(bytes)==assets[0][wide?1:2],"Ultrawide patch verification failed.");}
 if(wide){
 Check(BitConverter.ToSingle(bytes,AspectOffset)==Reference,"This patch is not for 3440 x 1440.");
 PutRatio(bytes,target);}
 string tmp=exe+"."+Guid.NewGuid()+".tmp";
 try{File.WriteAllBytes(tmp,bytes);Check(Hash(tmp)==Digest(bytes),"Display update failed verification.");File.Replace(tmp,exe,null);}
 finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 ComboBox resolution;
 Label summary;
 static string[] modes={"1280 × 720","1366 × 768","1600 × 900","1920 × 1080","2560 × 1440","3200 × 1800","3840 × 2160","5120 × 2880","7680 × 4320","2560 × 1080","3440 × 1440","3840 × 1600","5120 × 2160   •   5K2K","3840 × 1080","5120 × 1440","7680 × 2160"};
 static Size ParseMode(string text){
 var m=Regex.Match(text,@"^\s*(\d{3,5})\s*[xX×]\s*(\d{3,4})(?:\s*•\s*5K2K)?\s*$");
 if(!m.Success)return Size.Empty;
 int w=int.Parse(m.Groups[1].Value),h=int.Parse(m.Groups[2].Value);
 return w>=640&&w<=16384&&h>=480&&h<=8640&&w<=4*h?new Size(w,h):Size.Empty;}
 void ShowMode(bool auto){
 Size size=ParseMode(resolution.Text);
 if(size.IsEmpty){summary.Text="Enter width × height";return;}
 float r=(float)size.Width/size.Height;
 if(auto)mods[0].Checked=r>1.8f;
 mods[0].Enabled=r>1.8f;
 string tag=Math.Abs(r-16f/9)<0.01?"16:9":Math.Abs(r-32f/9)<0.01?"32:9":r>2.3&&r<2.5?"21:9":r.ToString("0.00",CultureInfo.InvariantCulture)+":1";
 summary.Text=size.Width+" × "+size.Height+"    /    "+tag;
 mods[0].Text=mods[0].Enabled?"Ultrawide fix   /   "+summary.Text:"Ultrawide fix   /   Native aspect selected";
 }
 void Display(){
 Page("Display","Graphics","Select a preset or type a resolution supported by your display. The ultrawide fix follows your selection. Other aspect ratios use the original game settings.");
 LabelAt(area,"Resolution",24,row,255,31,10,Color.White);
 resolution=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDown,MaxDropDownItems=16,IntegralHeight=false,DropDownHeight=330,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=gold,Font=Face(11,true)},310,row+2,259,30,"");
 resolution.Items.AddRange(modes);
 string current=Read(originals[ini],"Width","3440")+" × "+Read(originals[ini],"Height","1440");
 resolution.Text=modes.FirstOrDefault(x=>x.Split('•')[0].Trim()==current)??current;
 row+=42;
 changes.Add(data=>{
 var size=ParseMode(resolution.Text);Check(!size.IsEmpty,"Enter a resolution such as 5120 x 2160.");
 data[ini]=Edit(Edit(data[ini],"Width",size.Width.ToString()),"Height",size.Height.ToString());});
 }
 void Sidebar(){
 DoubleBuffered=true;
 var art=Add(this,new Panel{BackColor=ink},0,0,390,386,"");
 string bg=root+@"media\background.jpg",logo=root+@"media\logo.png";
 art.Paint+=(sender,e)=>{
 var g=e.Graphics;g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
 if(File.Exists(bg))using(var img=Image.FromFile(bg))g.DrawImage(img,-92,0,572,386);
 using(var fade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,272,390,115),Color.Transparent,ink,90f))g.FillRectangle(fade,0,273,390,113);
 if(File.Exists(logo))using(var img=Image.FromFile(logo))g.DrawImage(img,-31,22,208,74);
 else g.DrawString("DRIVER",Font,Brushes.Goldenrod,20,24);
 };
 LabelAt(this,"DRIVER    /    SAN FRANCISCO",29,388,343,32,14,Color.White,true);
 summary=LabelAt(this,"",30,423,332,30,12,gold,true);
 LabelAt(this,"V1.04     •     ENGLISH     •     LOCAL SAVES",31,458,334,28,9,muted,true);
 var play=Btn(this,"▶     PLAY",30,507,330,62,Play,true);play.Font=Face(15,true);
 LabelAt(this,"Launcher 1.1    /    SkyforgerPT",31,587,338,32,10,muted,true);
 }
 void Wheels(){
 Page("Wheel","Steering wheels","Select the hardware ID matching your wheel. Scroll for advanced effects. Save applies edits to each profile you changed.");
 if(wheels.Length==0){LabelAt(area,"No wheel profiles found in Input.",24,100,540,36,11,gold);return;}
 var pick=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=gold},24,94,550,30,"");
 var host=Add(area,new Panel(),0,136,600,302,"");
 var sections=new List<Panel>();var outer=area;
 foreach(string file in wheels){
 string id=file.Substring((root+"Input\\").Length).Replace("\\ForceFeedback.ini","").Replace("\\","  /  ");
 pick.Items.Add((id.StartsWith("0x046d")?"Logitech":"Thrustmaster")+"     "+id);
 area=Add(host,new Panel{AutoScroll=true,Visible=false},0,0,600,302,"");sections.Add(area);row=0;
 var keys=Regex.Matches(originals[file],@"(?m)^(\w+)\s*=\s*\d+").Cast<Match>().Select(m=>m.Groups[1].Value).ToList();
 foreach(string k in new[]{"GlobalEnable","SteeringSensitivity","SteeringDeadzone","PedalsSensitivity","PedalsDeadzone","SelfCentering_Strength","Effect_Strength"}.Where(keys.Contains).Concat(keys).Distinct()){
 string label=Regex.Replace(k.Replace("_","  /  "),"([a-z])([A-Z])","$1 $2");
 if(k=="GlobalEnable")Toggle(file,k,"Force feedback");
 else Field(file,k,label,"0",null,0,k.EndsWith("Strength")||k.EndsWith("Deadzone")||k.EndsWith("Sensitivity")?100:10000);
 }}
 area=outer;
 pick.SelectedIndexChanged+=(sender,e)=>{for(int j=0;j<sections.Count;j++)sections[j].Visible=j==pick.SelectedIndex;};pick.SelectedIndex=0;
 }
 static int State(int i){
 if(i==0)return File.Exists(exe)?DisplayState(File.ReadAllBytes(exe)):-1;
 var a=assets[i];string f=root+a[0];
 if(!File.Exists(f))return i>=4?0:-1;
 string h=Hash(f);return h==a[1]?1:h==a[2]?0:-1;}
 static void SetMod(int i,bool on){
 if(i==0){SetDisplay(on?Reference:0);return;}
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
 foreach(string f in wheels){string dest=Path.Combine(dir,f.Substring(root.Length));Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(f,dest);}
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
 static Color ink=Color.FromArgb(13,20,28),card=Color.FromArgb(26,36,47),gold=Color.FromArgb(255,192,42),muted=Color.FromArgb(177,190,204);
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
 int i=pages.Count;nav.Add(Btn(this,name,410+i*153,24,148,44,()=>SelectPage(i)));
 area=Add(this,new Panel{BackColor=card,AutoScroll=true},410,80,607,448,"");pages.Add(area);
 LabelAt(area,title,22,10,558,36,15,Color.White,true);LabelAt(area,hint,23,47,554,41,9,muted);
 row=94;}
 void Field(string file,string k,string name,string def="0",string items=null,decimal min=0,decimal max=1000,int digits=0){
 string old=Read(originals[file],k,def); Func<string> val;
 int y=row;row+=38;
 LabelAt(area,name,24,y,310,31,10,Color.White);
 if(items=="bool"){
 var cb=Add(area,new CheckBox{Appearance=Appearance.Button,TextAlign=ContentAlignment.MiddleCenter,FlatStyle=FlatStyle.Flat,Checked=old=="1",ForeColor=gold,BackColor=ink},339,y,100,29,"");cb.FlatAppearance.BorderSize=0;cb.FlatAppearance.CheckedBackColor=gold;Action sync=()=>{cb.Text=cb.Checked?"ON":"OFF";cb.ForeColor=cb.Checked?ink:muted;};cb.CheckedChanged+=(s,e)=>sync();sync();val=()=>cb.Checked?"1":"0";}
 else if(items=="key"){
 var t=Add(area,new TextBox{ReadOnly=true,BackColor=ink,ForeColor=gold},339,y+3,221,28,"");
 int code=Convert.ToInt32(old,16);Action show=()=>t.Text=((Keys)code).ToString()+"    •    0x"+code.ToString("X2");show();
 t.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Tab)return;code=e.KeyValue;show();e.SuppressKeyPress=true;};val=()=>"0x"+code.ToString("X2");}
 else if(items!=null){
 var c=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=Color.White},339,y+2,222,28,"");
 string[] list=items.Split('|');bool indexed=items.StartsWith("@");
 if(indexed)list[0]=list[0].Substring(1);
 c.Items.AddRange(list);if(indexed)c.SelectedIndex=int.Parse(old);else {if(!c.Items.Contains(old))c.Items.Add(old);c.SelectedItem=old;}
 val=()=>indexed?c.SelectedIndex.ToString():c.Text;}
 else{
 decimal a=decimal.Parse(old,CultureInfo.InvariantCulture);
 var num=Add(area,new NumericUpDown{BackColor=ink,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Minimum=Math.Min(min,a),Maximum=Math.Max(max,a),DecimalPlaces=digits,Increment=digits==0?1m:0.05m,Value=a},339,y+2,222,28,old);
 num.Text=a.ToString(CultureInfo.CurrentCulture);num.Value=a;val=()=>num.Value.ToString(CultureInfo.InvariantCulture);}
 string initial=val();commits.Add(()=>initial=val());changes.Add(data=>{if(val()!=initial)data[file]=Edit(data[file],k,val());});}
 void Toggle(string file,string k,string name){Field(file,k,name,"0","bool");}
 void Apply(){
 Idle();var data=new Dictionary<string,string>(originals);
 foreach(var change in changes)change(data);
 data[lang]=English(data[lang]);
 var changed=new Dictionary<int,bool>();
 Check(State(0)>=0,"Unrecognized Driver.exe. Check the game version.");
 var size=ParseMode(resolution.Text);
 float ratio=mods[0].Checked?(float)size.Width/size.Height:0;
 for(int i=1;i<assets.Length;i++){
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
 SetDisplay(ratio);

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
 Text="Driver: San Francisco   /   Launcher 1.1   by SkyforgerPT";BackColor=ink;ForeColor=Color.White;Font=Face(10);ClientSize=new Size(1038,640);StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Sidebar();Display();
 Toggle(ini,"Fullscreen","Fullscreen");Toggle(ini,"VSync","Vertical sync");Toggle(ini,"PreciseVSync","Precise vertical sync");
 Field(ini,"RenderQuality","Render quality","2","0|1|2");Field(ini,"AntiAliasing","Anti-aliasing","1","0|1|2|3");
 Toggle(ini,"RadialBlur","Radial blur");
 LabelAt(area,"5K2K and 32:9 are experimental. Use a mode supported by your monitor.",24,392,552,39,9,muted);
 Page("Mods","Embedded mods","Save applies the selected patches. Clear a checkbox and save to restore the original version. Unknown files are protected.");
 for(int i=0;i<5;i++){
 int st=State(i);
 mods[i]=Add(area,new CheckBox{UseMnemonic=false,Checked=st==1||(i==4&&st==0&&!File.Exists(root+"DX9Settings.ini")),ForeColor=Color.White},26,97+i*47,545,40,names[i]);
 if(st<0)mods[i].Text+="    /    Check files";}
 Btn(area,"Enable compatible mods",24,355,257,43,()=>{foreach(var box in mods)box.Checked=box.Enabled;});
 ShowMode(false);if(!mods[0].Enabled)mods[0].Checked=false;resolution.TextChanged+=(sender,e)=>ShowMode(true);
 Wheels();
 Page("Saves","Local portable saves","Save holds your profiles and game settings. Backups contains private copies. Keep both folders out of shared packages.");
 profiles=LabelAt(area,"",24,97,550,42,12,gold,true);UpdateProfiles();
 Btn(area,"Open Save folder",24,153,257,42,()=>Process.Start(save));Btn(area,"Open Backups folder",298,153,257,42,()=>{Directory.CreateDirectory(backups);Process.Start(backups);});
 Btn(area,"Create backup",24,207,257,42,()=>{Backup("manual");status.Text="Backup saved in Backups";});
 Btn(area,"Restore backup",298,207,257,42,()=>{using(var dlg=new FolderBrowserDialog{Description="Select the Save folder to restore",SelectedPath=backups,ShowNewFolderButton=false}){
 if(dlg.ShowDialog()==DialogResult.OK&&MessageBox.Show("Replace all profiles and game settings? The launcher will back up your current files first.","Restore saved games",MessageBoxButtons.YesNo)==DialogResult.Yes){Restore(dlg.SelectedPath);reload=true;Close();}}});
 LabelAt(area,"The launcher backs up existing profiles before each game session. Restoring replaces the entire Save folder and keeps your installed mods.",24,268,526,85,10,muted);
 status=LabelAt(this,"Ready to play",412,553,302,47,10,muted);
 Btn(this,"Reload",720,553,135,46,()=>{reload=true;Close();});
 Btn(this,"Save",868,553,149,46,Apply,true);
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





