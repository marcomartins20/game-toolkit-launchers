using System;
using System.IO;
using System.Drawing.Imaging;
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
 static string Hash(string path){using(var s=File.OpenRead(path))using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
 static string prefs=save+@"\Launcher.ini",pad=root+"xinput1_2.dll",snd=root+"dsound.dll",proxy=root+@"scripts\dxwrapper.asi",padMarker=root+@"scripts\DPL-controller.active";
 const string defaults="[Controller]\r\nLeftDeadzone=0\r\nRightDeadzone=0\r\nTriggerDeadzone=0\r\nVibration=100\r\nInvertRightY=0\r\nSwapTriggers=0\r\n";
 static string PadHash(){using(var src=typeof(Launcher).Assembly.GetManifestResourceStream("pad"))using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(src)).Replace("-","");}
 static void PadStart(){
 string data=File.ReadAllText(prefs);
 if(!new[]{"LeftDeadzone","RightDeadzone","TriggerDeadzone","Vibration","InvertRightY","SwapTriggers"}.Any(k=>Read(data,k,"")!=Read(defaults,k,"")))return;
 Check(!File.Exists(pad),"An XInput override is already installed. Reset controller settings first.");
 File.WriteAllText(padMarker,PadHash());Extract(pad,"pad");Check(Hash(pad)==PadHash(),"Controller adapter verification failed.");}
 static void PadStop(){
 if(!File.Exists(padMarker))return;
 Check(File.ReadAllText(padMarker)==PadHash(),"Check the previous controller session.");
 if(File.Exists(pad)){Check(Hash(pad)==PadHash(),"Controller adapter was changed externally.");File.Delete(pad);}
 File.Delete(padMarker);}
 CheckBox enabled,audioOn,dxOn;
 Label devicesLabel,padStatus,liveStatus,summary;int activePage,padSlot=-1;
 void Sidebar(){
 DoubleBuffered=true;
 var art=Add(this,new Panel{BackColor=ink},0,0,390,407,"");
 Bitmap top=null,bottom=null,logo=null;
 var movie=root+@"FMV\ATTRACT.XMV";
 try{if(File.Exists(movie)&&File.Exists(root+"binkw32.dll")&&Hash(root+"binkw32.dll")=="DE7820F6B557C60F250146E863579C9D1A0673DC92E2110829031A5783F4245C"&&Hash(movie)=="A30F2E62DA9A4CB6162D77C88C94F32929FEB556040A49ED10BE4A90C85BC134"){
 string scene=root+@"FMV\SCENE1.XMV";
 bool hasScene=File.Exists(scene)&&Hash(scene)=="0463E1F9BF63CC75A700C0B2C85E4CDC038E1F511247594E9F368CE8CBDDF7BF";
 top=hasScene?Artwork.Frame(scene,351):Artwork.Frame(movie,306);bottom=hasScene?Artwork.Frame(scene,1315):Artwork.Frame(movie,747);logo=Artwork.Frame(movie,1300);}}
 catch(Exception){ }
 art.Disposed+=(o,e)=>{foreach(var pic in new[]{top,bottom,logo})if(pic!=null)pic.Dispose();};
 art.Paint+=(o,e)=>{
 var g=e.Graphics;g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 if(top!=null&&bottom!=null&&logo!=null){
 g.DrawImage(top,0,-25,390,293);
 var state=g.Save();
 var line=new Point[]{new Point(0,227),new Point(390,162),new Point(390,407),new Point(0,407)};
 using(var shape=new System.Drawing.Drawing2D.GraphicsPath()){shape.AddPolygon(line);g.SetClip(shape);g.DrawImage(bottom,0,132,390,293);}
 g.Restore(state);
 using(var p=new Pen(gold,5))g.DrawLine(p,line[0],line[1]);
 using(var a=new ImageAttributes()){
 a.SetColorKey(Color.Black,Color.FromArgb(44,44,44));
 g.DrawImage(logo,new Rectangle(38,77,320,178),66,64,380,278,GraphicsUnit.Pixel,a);}
 }else{
 using(var font=new Font("Segoe UI",34,FontStyle.Bold|FontStyle.Italic))g.DrawString("DRIVER",font,Brushes.White,32,144);
 using(var font=Face(18,true))using(var b=new SolidBrush(gold))g.DrawString("PARALLEL LINES",font,b,39,204);
 var icon=root+"DriverParallelLines_0.ico";
 if(File.Exists(icon))using(var i=new Icon(icon,96,96))g.DrawIcon(i,new Rectangle(38,32,96,96));}
 using(var fade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,338,390,70),Color.Transparent,ink,90f))g.FillRectangle(fade,0,339,390,68);
 };
 LabelAt(this,"DRIVER    /    PARALLEL LINES",27,401,355,32,14,Color.White,true);
 summary=LabelAt(this,"",29,437,342,32,11,gold,true);
 devicesLabel=LabelAt(this,"",30,473,332,30,10,muted);
 var play=Btn(this,"▶     PLAY",28,527,334,62,Play,true);play.Font=Face(15,true);
 LabelAt(this,"Launcher 1.1    /    SkyforgerPT",29,603,340,32,10,muted,true);
 }
 ComboBox res,fps;
 void Presets(){
 LabelAt(area,"Resolution filter",24,row,262,31,10,Color.White);
 res=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,MaxDropDownItems=16,DropDownHeight=400},310,row,259,30,"");
 res.Items.AddRange(new[]{"All supported modes","Custom range","1280 × 720","1366 × 768","1600 × 900","1920 × 1080","2560 × 1440","3840 × 2160","5120 × 2880","7680 × 4320","1280 × 800","1920 × 1200","2560 × 1600","2560 × 1080","3440 × 1440","3840 × 1600","5120 × 2160   •   5K2K","3840 × 1080","5120 × 1440","7680 × 2160"});
 row+=39;}
 void BindSizes(){
 var numbers=area.Controls.OfType<NumericUpDown>().OrderBy(c=>c.Top).ToArray();
 bool updating=false;
 Action sync=()=>{if(updating)return;updating=true;
 string name=numbers[0].Value+" × "+numbers[1].Value;
 int idx=1;
 if(numbers.All(c=>c.Value==0))idx=0;
 else if(numbers[0].Value>0&&numbers[1].Value>0&&numbers[0].Value==numbers[2].Value&&numbers[1].Value==numbers[3].Value){
 for(int i=2;i<res.Items.Count;i++)if(res.Items[i].ToString().Split('•')[0].Trim()==name)idx=i;
 if(idx==1)idx=res.Items.Add(name);}
 res.SelectedIndex=idx;updating=false;};
 sync();
 foreach(var number in numbers)number.ValueChanged+=(o,e)=>sync();
 res.SelectedIndexChanged+=(o,e)=>{
 if(updating)return;
 if(res.SelectedIndex==1){SelectPage(2);sync();return;}
 updating=true;
 var xy=res.SelectedIndex==0?new[]{"0","0"}:res.Text.Split('•')[0].Split('×');
 for(int i=0;i<4;i++)numbers[i].Value=int.Parse(xy[i%2]);
 updating=false;
 };
 }
 void FrameRate(){
 LabelAt(area,"FPS limit",24,row,267,32,10,Color.White);
 fps=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDown,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=Color.White},310,row+3,259,30,"");
 fps.Items.AddRange(new[]{"Native","30","45","60","75","90","100","120","144","165","175","180","200","240","360"});
 string initial=Read(originals[dx],"LimitPerFrameFPS","0");fps.Text=initial=="0"?"Native":initial;
 Action preview=()=>summary.Text=(fps.Text=="Native"?"Native FPS":fps.Text+" FPS")+"    /    "+(File.Exists(asi)?"Widescreen Fix":"Standard");
 preview();fps.TextChanged+=(o,e)=>preview();
 changes.Add(data=>{
 decimal value;string v=fps.Text=="Native"?"0":fps.Text.Replace(',','.');
 Check(decimal.TryParse(v,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out value)&&value>=0&&value<=1000,"Choose Native or a limit between 0 and 1000 FPS.");
 if(v!=Read(data[dx],"LimitPerFrameFPS","0"))data[dx]=Edit(data[dx],"LimitPerFrameFPS",value.ToString(CultureInfo.InvariantCulture));});row+=38;
 }
 Switch Plugin(string title,string file){
 LabelAt(area,title,24,row,467,32,10,Color.White,true);
 var cb=Add(area,new Switch{Checked=File.Exists(file)},524,row,46,30,"");row+=48;return cb;}
 void Plugins(){
 Page("Mods","Installed mods","Turn individual components on or off. The ASI loader stays installed for the game plugins. Changes take effect on the next launch.");
 enabled=Plugin("Widescreen Fix   /   aspect, HUD and camera",asi);
 dxOn=Plugin("DxWrapper   /   display, FPS and filtering",proxy);
 audioOn=Plugin("DSOAL + OpenAL Soft   /   audio and EAX",snd);
 Btn(area,"Enable all",24,251,240,41,()=>enabled.Checked=dxOn.Checked=audioOn.Checked=true);
 Btn(area,"Credits",285,251,251,41,()=>MessageBox.Show(this,"Driver PL Launcher 1.1   /   SkyforgerPT\n\nWidescreen Fix and Ultimate ASI Loader   /   ThirteenAG\nDxWrapper   /   elishacloud and contributors\nDSOAL and OpenAL Soft   /   kcat and contributors\n\nArtwork from your local Driver: Parallel Lines installation.","Credits"));
 LabelAt(area,"The resolution filter and driving adjustments require Widescreen Fix. Frame limits and display overrides require both DxWrapper and the Direct3D 9 wrapper in Advanced.",24,313,530,94,10,muted);
 }
 [StructLayout(LayoutKind.Sequential)]struct RawDevice{public IntPtr handle;public uint type;}
 [DllImport("user32.dll")]static extern uint GetRawInputDeviceList([Out] RawDevice[] devices,ref uint count,uint size);
 [DllImport("user32.dll")]static extern uint GetRawInputDeviceInfoW(IntPtr device,uint cmd,[In,Out]uint[] info,ref uint size);
 [DllImport("xinput1_4.dll")]static extern uint XInputGetCapabilities(uint slot,uint flags,[Out]byte[] caps);
 [DllImport("xinput1_4.dll")]static extern uint XInputGetState(uint slot,[Out]byte[] state);
 static HashSet<string> Devices(){
 var ids=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 uint count=0,size=(uint)Marshal.SizeOf(typeof(RawDevice));
 if(GetRawInputDeviceList(null,ref count,size)!=0||count>4096)return ids;
 var entries=new RawDevice[count];
 uint used=GetRawInputDeviceList(entries,ref count,size);
 if(used>entries.Length)return ids;
 foreach(var item in entries){
 if(item.type!=2)continue;
 uint bytes=32;var info=new uint[8];info[0]=bytes;
 if(GetRawInputDeviceInfoW(item.handle,0x2000000b,info,ref bytes)==uint.MaxValue)continue;
 if((info[5]&65535)==2&&(info[5]>>16)==2)ids.Add("wheel");
 ids.Add(String.Format(@"{0:x4}:{1:x4}",info[2],info[3]));}
 return ids;}
 static int Gamepad(){
 try{for(uint slot=0;slot<4;slot++){
 byte[] caps=new byte[20];if(XInputGetCapabilities(slot,0,caps)==0&&caps[1]!=2)return (int)slot;}}
 catch(DllNotFoundException){}return -1;}
 void Detect(){
 var ids=Devices();padSlot=Gamepad();
 bool wheel=ids.Contains("wheel")||ids.Any(x=>Regex.IsMatch(x,@"^(046d:(c29[45abcf]|c262|c266|ca03)|044f:(b65[3459a]|b66[de]|b67[7f])|0eb7:000[14567])$"));
 nav[2].Enabled=padSlot>=0;nav[3].Enabled=wheel&&File.Exists(di);
 devicesLabel.Text=(padSlot>=0?"Controller "+(padSlot+1):"Keyboard")+(wheel?"   +   Wheel":"")+"    /    Local saves";
 padStatus.Text=padSlot<0?"No XInput controller":"XInput controller "+(padSlot+1)+" connected";
 if(!nav[groups[activePage]].Enabled)SelectPage(0);
 }
 static string di=root+@"Input\Simulation_DI.txt";
 void WheelPage(){
 Page("Wheel","DirectInput wheel","Change the default driving buttons for DirectInput devices. Existing profiles may require rebinding in the game. Steering stays on the original analog axis.");
 if(!File.Exists(di))return;
 string[] actions={"Accelerate","Reverse","HandBrake","Horn","Action1","GetOut","Shoot","Holster","LockOn"};
 string[] labels={"Accelerate","Reverse","Handbrake","Horn","Action","Exit vehicle","Shoot","Holster","Lock on"};
 for(int j=0;j<actions.Length;j++){
 var r=new Regex(@"(?im)^(ACTION[ \t]+Vehicle_"+actions[j]+@"[ \t]*\r?\n\s*BUTTON\s+)(BUTTON_DI_\d\d|NULL)\b");
 var match=r.Match(originals[di]);if(!match.Success)continue;
 LabelAt(area,labels[j],24,row,270,30,10,Color.White);
 var box=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},310,row,259,30,"");
 box.Items.Add("Unassigned");for(int b=1;b<=12;b++)box.Items.Add("Button "+b);
 string token=match.Groups[2].Value;
 box.SelectedIndex=token=="NULL"?0:int.Parse(token.Substring(10));
 changes.Add(data=>data[di]=r.Replace(data[di],m=>m.Groups[1].Value+(box.SelectedIndex==0?"NULL":"BUTTON_DI_"+box.SelectedIndex.ToString("00")),1));row+=38;
 }}
 void ControllerPage(){
 Page("Controller","Controller","Adjust all XInput gamepads for this game. Dead zones are additional to the game's own settings.");
 padStatus=LabelAt(area,"",24,83,540,32,10,gold,true);row=122;
 Field(prefs,"Vibration","Vibration strength (%)","100",null,0,100);
 Field(prefs,"LeftDeadzone","Left stick dead zone (%)","0",null,0,50);
 Field(prefs,"RightDeadzone","Right stick dead zone (%)","0",null,0,50);
 Field(prefs,"TriggerDeadzone","Trigger dead zone (%)","0",null,0,50);
 Toggle(prefs,"InvertRightY","Invert right stick Y");Toggle(prefs,"SwapTriggers","Swap left and right triggers");
 liveStatus=LabelAt(area,"",24,351,550,34,10,muted);
 Btn(area,"Reset controller",24,396,230,38,()=>{
 foreach(Control c in pages[4].Controls){
 var num=c as NumericUpDown;if(num!=null)num.Value=num.Maximum==100?100:0;
 var cb=c as CheckBox;if(cb!=null)cb.Checked=false;}});
 }
 void DevicesTimer(){
 Detect();var poll=new System.Windows.Forms.Timer{Interval=150};int ticks=0;
 poll.Tick+=(o,e)=>{
 if(playing)return;
 if(++ticks%8==0)Detect();
 if(activePage==4&&padSlot>=0){
 var state=new byte[16];
 if(XInputGetState((uint)padSlot,state)==0)
 liveStatus.Text=String.Format("Live input      LT  {0,3}%      RT  {1,3}%      Steering  {2,4}%      Camera  {3,4}%",state[6]*100/255,state[7]*100/255,BitConverter.ToInt16(state,8)*100/32768,BitConverter.ToInt16(state,12)*100/32768);
 }};
 FormClosed+=(o,e)=>poll.Dispose();poll.Start();
 }
 class Switch:CheckBox{
 bool hover;
 public Switch(){
 SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint|ControlStyles.Opaque|ControlStyles.ResizeRedraw,true);
 Cursor=Cursors.Hand;AutoSize=false;UseVisualStyleBackColor=false;BackColor=card;}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnCheckedChanged(EventArgs e){base.OnCheckedChanged(e);Invalidate();}
 protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
 protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
 protected override void OnPaintBackground(PaintEventArgs e){}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;
 g.Clear(Parent==null?card:Parent.BackColor);
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 bool hot=Enabled&&hover;
 Color fill=!Enabled?Color.FromArgb(48,58,68):Checked?(hot?Color.FromArgb(255,106,82):gold):(hot?Color.FromArgb(87,105,123):Color.FromArgb(65,79,93));
 using(var shape=new System.Drawing.Drawing2D.GraphicsPath()){
 shape.AddArc(2,4,22,22,90,180);shape.AddArc(22,4,22,22,270,180);shape.CloseFigure();
 using(var b=new SolidBrush(fill))g.FillPath(b,shape);
 if(Enabled&&Focused&&ShowFocusCues)using(var pen=new Pen(Color.White,1.5f))g.DrawPath(pen,shape);
 }
 using(var b=new SolidBrush(!Enabled?Color.FromArgb(111,123,136):Checked?ink:Color.White))
 g.FillEllipse(b,Checked?25:5,7,16,16);
 }
 }
 static string[] configs=new[]{wi,dx,audio,prefs,di}.Where(x=>x!=di||File.Exists(x)).ToArray();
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
 Check(File.Exists(exe),"Place Driver PL Launcher.exe next to DriverParallelLines.exe.");
 Check(!String.IsNullOrEmpty(docs),"The Documents folder is unavailable.");
 Idle();
 Directory.CreateDirectory(root+"scripts");
 if(!File.Exists(asi+".off"))Extract(asi,"fix");
 if(!File.Exists(proxy+".off"))Extract(proxy,"wrapper");if(!File.Exists(snd+".off"))Extract(snd,"dsound");Extract(root+"dsoal-aldrv.dll","openal");Extract(root+"dinput8.dll","loader");Extract(wi,"wide");Extract(dx,"dx");Extract(audio,"sound");
 Check(!(File.Exists(asi)&&File.Exists(asi+".off")),"The scripts folder contains two copies of Widescreen Fix.");
 if(Directory.Exists(root+"! Portable Save")&&!Directory.Exists(save))Directory.Move(root+"! Portable Save",save);
 Directory.CreateDirectory(save);Check((File.GetAttributes(save)&FileAttributes.ReparsePoint)==0,"Save must be a local folder.");
 if(!File.Exists(prefs))File.WriteAllText(prefs,defaults,Encoding.ASCII);
 PadStop();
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
 static Color ink=Color.FromArgb(17,17,20),card=Color.FromArgb(33,33,38),gold=Color.FromArgb(255,76,59),muted=Color.FromArgb(191,188,190);
 Panel area; List<Panel> pages=new List<Panel>();List<Button> nav=new List<Button>();int row;
 Label status,profiles;bool playing;
 static readonly Font FaceCached=new Font("Segoe UI",10);
 static Font Face(float size,bool bold=false){return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular);}
 static T Add<T>(Control parent,T c,int x,int y,int w,int h,string t) where T:Control{
 c.SetBounds(x,y,w,h);c.Text=t;parent.Controls.Add(c);
 var box=c as ComboBox;
 if(box!=null&&box.DropDownStyle==ComboBoxStyle.DropDownList){
 box.DrawMode=DrawMode.OwnerDrawFixed;box.ItemHeight=23;
 box.DrawItem+=(o,e)=>{
 if(e.Index<0)return;
 bool hi=(e.State&DrawItemState.Selected)!=0&&(e.State&DrawItemState.ComboBoxEdit)==0;
 using(var b=new SolidBrush(hi?gold:ink))e.Graphics.FillRectangle(b,e.Bounds);
 var rect=e.Bounds;rect.X+=8;rect.Width-=8;
 TextRenderer.DrawText(e.Graphics,box.Items[e.Index].ToString(),FaceCached,rect,hi?ink:Color.White,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);};}
 return c;}
 Label LabelAt(Control p,string t,int x,int y,int w,int h,float size,Color color,bool bold=false){
 return Add(p,new Label{Font=Face(size,bold),ForeColor=color,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true},x,y,w,h,t);}
 Button Btn(Control p,string text,int x,int y,int w,int h,Action action,bool hot=false){
 var b=Add(p,new Button{BackColor=hot?gold:(p==this?card:Color.FromArgb(56,65,77)),ForeColor=Color.White,Font=Face(10,true),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,h,text);
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>{try{action();}catch(Exception err){MessageBox.Show(this,err.Message,"Driver • Launcher",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};return b;}
 class TabButton:Button{
 public TabButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Font=Face(10,true);Cursor=Cursors.Hand;UseVisualStyleBackColor=false;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(ink);
 Color c=Enabled?ForeColor:Color.FromArgb(117,116,124);
 TextRenderer.DrawText(g,Text,Font,ClientRectangle,c,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter);
 using(var b=new SolidBrush(c==gold?gold:card))g.FillRectangle(b,0,Height-3,Width,3);}
 }
 int[] groups={0,0,0,1,2,3,1,0,1,4};
 int[] first={0,8,4,5,9};
 void SelectPage(int n){
 activePage=n;
 for(int i=0;i<pages.Count;i++)pages[i].Visible=i==n;
 for(int i=0;i<nav.Count;i++){nav[i].ForeColor=groups[n]==i?gold:muted;nav[i].Invalidate();}
 }
 void Navigation(){
 string[] labels={"Display","Mods","Controller","Wheel","Saves"};
 for(int j=0;j<labels.Length;j++){
 int k=j;var tab=Add(this,new TabButton(),410+j*121,16,121,49,labels[j]);nav.Add(tab);
 tab.Click+=(o,e)=>SelectPage(first[k]);}
 }
 void Page(string name,string title,string hint){
 int i=pages.Count;
 bool sub=groups[i]<2;
 area=Add(this,new Panel{BackColor=card,AutoScroll=true},410,82,607,480,"");pages.Add(area);
 if(sub){
 var ids=groups[i]==0?new[]{0,1,2,7}:new[]{8,3,6};
 string[] labels={"Display","Graphics","Resolutions","Driving","","","Audio","Advanced","Components"};
 for(int j=0;j<ids.Length;j++){
 int k=ids[j],w=565/ids.Length;
 var b=Btn(area,labels[k],21+j*w,13,w-4,33,()=>SelectPage(k));
 b.BackColor=k==i?Color.FromArgb(65,40,41):ink;b.ForeColor=k==i?gold:muted;b.Font=Face(9,true);
 }
 LabelAt(area,hint,23,49,559,43,9,muted);
 row=98;
 }else{
 LabelAt(area,title,22,10,558,36,15,Color.White,true);LabelAt(area,hint,23,47,554,41,9,muted);row=88;}
 }
 void Field(string file,string k,string name,string def="0",string items=null,decimal min=0,decimal max=1000,int digits=0){
 string old=Read(originals[file],k,def); Func<string> val;
 int y=row;row+=39;
 LabelAt(area,name,24,y,285,31,10,Color.White);
 if(items=="bool"){
 var cb=Add(area,new Switch{Checked=old=="1"},524,y,46,30,"");val=()=>cb.Checked?"1":"0";}
 else if(items=="key"){
 var t=Add(area,new TextBox{ReadOnly=true,BackColor=ink,ForeColor=gold},339,y+3,221,28,"");
 int code=Convert.ToInt32(old,16);Action show=()=>t.Text=((Keys)code).ToString()+"    •    0x"+code.ToString("X2");show();
 t.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Tab)return;code=e.KeyValue;show();e.SuppressKeyPress=true;};val=()=>"0x"+code.ToString("X2");}
 else if(items!=null){
 var c=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=Color.White},310,y+2,259,28,"");
 string[] list=items.Split('|');bool indexed=items.StartsWith("@");
 if(indexed)list[0]=list[0].Substring(1);
 c.Items.AddRange(list);if(indexed)c.SelectedIndex=int.Parse(old);else {if(!c.Items.Contains(old))c.Items.Add(old);c.SelectedItem=old;}
 val=()=>indexed?c.SelectedIndex.ToString():c.Text;}
 else{
 decimal a=decimal.Parse(old,CultureInfo.InvariantCulture);
 var num=Add(area,new NumericUpDown{BackColor=ink,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,Minimum=Math.Min(min,a),Maximum=Math.Max(max,a),DecimalPlaces=digits,Increment=digits==0?1m:0.05m,Value=a},310,y+2,259,28,old);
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
 var pending=new Dictionary<string,bool>{{asi,enabled.Checked},{proxy,dxOn.Checked},{snd,audioOn.Checked}};
 var moved=new List<string>();
 foreach(var entry in pending)Check(File.Exists(entry.Key)!=File.Exists(entry.Key+".off"),"Check installed files for "+entry.Key);
 foreach(var entry in pending){
 if(File.Exists(entry.Key)==entry.Value)continue;
 string id=entry.Key==asi?"fix":entry.Key==proxy?"wrapper":"dsound";
 using(var src=typeof(Launcher).Assembly.GetManifestResourceStream(id))using(var h=System.Security.Cryptography.SHA256.Create()){
 string expected=BitConverter.ToString(h.ComputeHash(src)).Replace("-","");
 Check(Hash(entry.Value?entry.Key+".off":entry.Key)==expected,"External version detected. Manage this component manually: "+Path.GetFileName(entry.Key));}}
 if(files.Count>0||pending.Any(k=>File.Exists(k.Key)!=k.Value))Backup("settings");
 var written=new List<string>();
 try{
 foreach(string f in files){Write(f,data[f]);written.Add(f);}
 foreach(var entry in pending)if(entry.Value!=File.Exists(entry.Key)){
 string from=entry.Key+(entry.Value?".off":""),to=entry.Key+(entry.Value?"":".off");File.Move(from,to);moved.Add(entry.Key);}
 }catch{foreach(string file in moved){bool on=pending[file];File.Move(file+(on?"":".off"),file+(on?".off":""));}foreach(var f in written)Write(f,originals[f]);throw;}
 foreach(var commit in commits)commit();
 foreach(var f in files)originals[f]=data[f];
 summary.Text=(!dxOn.Checked||Read(data[dx],"EnableD3d9Wrapper","1")=="0"?"Game FPS":fps.Text=="Native"?"Native FPS":fps.Text+" FPS")+"    /    "+(enabled.Checked?"Widescreen Fix":"Standard");status.Text="Settings saved";
 }


 void UpdateProfiles(){
 var names=Directory.GetFiles(save,"*.DPLSave").Select(f=>Path.GetFileNameWithoutExtension(f)).ToArray();
 profiles.Text=names.Length==0?"No profiles yet. Create one in the game.":String.Join("   /   ",names);}
 void Play(){
 Apply(); if(Directory.GetFiles(save,"*.DPLSave").Length>0){
 Backup("auto");
}
 try{
 Mount();PadStart();var p=Process.Start(new ProcessStartInfo(exe){WorkingDirectory=root,UseShellExecute=false});
 playing=true;Hide();
 var timer=new System.Windows.Forms.Timer{Interval=800};
 timer.Tick+=(o,e)=>{if(!p.HasExited||Running())return;timer.Stop();timer.Dispose();p.Dispose();playing=false;Show();Activate();
 try{try{Recover();}finally{PadStop();}UpdateProfiles();status.Text="Game closed";}catch(Exception err){MessageBox.Show(err.Message);}};
 timer.Start();
 }catch{if(!Running()){try{Recover();}finally{PadStop();}}throw;}
 }
 Launcher(){
 Text="Driver: Parallel Lines   /   Launcher 1.1 by SkyforgerPT";BackColor=ink;ForeColor=Color.White;Font=Face(10);ClientSize=new Size(1038,658);StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Sidebar();
 Navigation();
 Page("Display","Display settings","The resolution filter narrows the in-game list. Confirm the mode in the game. Choose Native for no FPS cap or type a custom limit.");
 Presets();
 string[] modes={"EnableWindowMode","WindowModeBorder","FullscreenWindowMode","ForceExclusiveFullscreen"};
 Func<int,bool> on=i=>Read(originals[dx],modes[i],"0")=="1";
 var mode=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat},310,row,259,30,"");
 mode.Items.AddRange(new[]{"Game default","Windowed","Windowed with borders","Borderless fullscreen","Exclusive fullscreen"});
 LabelAt(area,"Display mode",24,row,275,30,10,Color.White);row+=38;
 int last=mode.SelectedIndex=on(3)?4:on(2)?3:on(0)?(on(1)?2:1):0;
 changes.Add(data=>{int i=mode.SelectedIndex;if(i==last)return;bool[] flags={i>=1&&i<=3,i==2,i==3,i==4};for(int j=0;j<4;j++)data[dx]=Edit(data[dx],modes[j],flags[j]?"1":"0");});
 commits.Add(()=>last=mode.SelectedIndex);
 FrameRate();
 Field(dx,"OverrideRefreshRate","Refresh rate (Hz)");
 Field(dx,"ShowFPSCounter","FPS counter","0","@Off|Top left|Top right|Bottom right|Bottom left");
 Toggle(dx,"EnableVSync","Enable VSync");Toggle(dx,"ForceVsyncMode","Force selected VSync setting");
 Toggle(wi,"ClipCursor","Keep cursor inside the window");Toggle(wi,"SkipIntro","Skip intro");
 Page("Graphics","Graphics quality","SMAA and MSAA cannot run together. If you use SMAA, turn off MSAA both here and in the game.");
 Field(wi,"FOVFactor","Field of view multiplier","1",null,0.2m,3,2);
 Toggle(wi,"ConsoleGamma","Console gamma");Toggle(wi,"SMAA","SMAA anti-aliasing");
 Field(dx,"AntiAliasing","MSAA (1 = maximum)","0","0|1|2|4|8|16");
 Field(dx,"AnisotropicFiltering","Anisotropic filtering (1 = maximum)","0","0|1|2|4|8|16");
 Page("Resolutions","Available resolutions","The game lists up to 100 modes. Use 0 for no limit. To show one resolution, set matching minimum and maximum dimensions.");
 Field(wi,"MinResX","Minimum width","0",null,0,32768);Field(wi,"MinResY","Minimum height","0",null,0,32768);
 Field(wi,"MaxResX","Maximum width","0",null,0,32768);Field(wi,"MaxResY","Maximum height","0",null,0,32768);
 Toggle(wi,"ForceMaxRefreshRate","Highest refresh rate only");
 BindSizes();string profilePath=save+@"\Config.DPLUser";
 if(File.Exists(profilePath)){
 var bytes=File.ReadAllBytes(profilePath);
 if(bytes.Length==3320){
 int width=BitConverter.ToInt32(bytes,1964),height=BitConverter.ToInt32(bytes,1968),rate=BitConverter.ToInt32(bytes,1972);
 if(width>=640&&width<=16384&&height>=480&&height<=8640&&rate>=0&&rate<=1000)
 LabelAt(area,"Saved game mode    /    "+width+" × "+height+"    "+rate+" Hz",24,row+58,525,32,10,muted,true);}}
 var screen=Screen.PrimaryScreen.Bounds;LabelAt(area,"Primary display    /    "+screen.Width+" × "+screen.Height,24,row+18,510,35,11,gold,true);
 Page("Driving","Camera and turn signals","Free look replaces the side and rear view controls. To change a key, click its field and press the new key.");
 Toggle(wi,"Enable","Free look with mouse");
 Field(wi,"CameraReturnTimeout","Camera return delay (s)","3",null,0,120,2);
 Field(wi,"CameraReturnSpeed","Camera return speed","2",null,0,100,2);
 Toggle(wi,"TurnIndicators","Automatic turn signals");Toggle(wi,"ManualTurnIndicators","Manual turn signals (LB / RB)");
 Field(wi,"LeftIndicatorKey","Left signal","0xDB","key");Field(wi,"RightIndicatorKey","Right signal","0xDD","key");
 ControllerPage();WheelPage();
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
 Plugins();Page("Saves","Portable saves","Save holds your profiles and game settings. Backups contains private copies. Keep both folders out of shared packages.");
 profiles=LabelAt(area,"",24,97,550,42,12,gold,true);UpdateProfiles();
 Btn(area,"Open Save folder",24,153,257,42,()=>Process.Start(save));Btn(area,"Open Backups folder",298,153,257,42,()=>{Directory.CreateDirectory(backups);Process.Start(backups);});
 Btn(area,"Create backup",24,207,257,42,()=>{Backup("manual");status.Text="Backup saved in Backups";});
 Btn(area,"Restore backup",298,207,257,42,()=>{using(var dlg=new FolderBrowserDialog{Description="Select the Save folder to restore",SelectedPath=backups,ShowNewFolderButton=false}){
 if(dlg.ShowDialog()==DialogResult.OK&&MessageBox.Show("Replace all profiles and game settings? The launcher will back up your current files first.","Restore saved games",MessageBoxButtons.YesNo)==DialogResult.Yes){Restore(dlg.SelectedPath);Prepare();reload=true;Close();}}});
 LabelAt(area,"The launcher backs up existing profiles before each game session. Restoring replaces the entire Save folder and leaves mod settings unchanged.",24,268,526,85,10,muted);
 status=LabelAt(this,"English    /    Portable",412,580,302,47,10,muted);
 Btn(this,"Reload",720,580,135,46,()=>{reload=true;Close();});
 Btn(this,"Save",868,580,149,46,Apply,true);
 SelectPage(0);DevicesTimer();FormClosing+=(o,e)=>{if(playing)e.Cancel=true;};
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





