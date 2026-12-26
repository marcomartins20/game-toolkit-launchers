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
 static string root=AppDomain.CurrentDomain.BaseDirectory, save=root+"Saves", backups=root+"Backups", exe=root+"Driver.exe", ini=save+@"\graphics.ini", lang=root+"gameconfig.txt";
 static string docs=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), link=Path.Combine(docs,@"Ubisoft\Driver San Francisco");
 static string held=link+".DSF-Launcher.original";
 static string[] wheels=Directory.Exists(root+"Input")?Directory.GetFiles(root+"Input","ForceFeedback.ini",SearchOption.AllDirectories).OrderBy(f=>f).ToArray():new string[0];
 static string prefs=save+@"\Launcher.ini";
 const string defaults="[Display]\r\nFPS=0\r\nCounter=0\r\n[Controller]\r\nLeftDeadzone=0\r\nRightDeadzone=0\r\nTriggerDeadzone=0\r\nVibration=100\r\nInvertRightY=0\r\nSwapTriggers=0\r\n";
 static string d3d=root+"d3d9.dll", dxini=root+"d3d9.ini", shader=root+"DSFShader.dll", pad=root+"xinput1_3.dll", marker=save+@"\DSF.active";
 static byte[] Resource(string name){
 using(var s=typeof(Launcher).Assembly.GetManifestResourceStream(name))using(var m=new MemoryStream()){s.CopyTo(m);return m.ToArray();}}
 static void InstallPart(string path,string name){
 byte[] bytes=Resource(name);using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write))stream.Write(bytes,0,bytes.Length);}
 static void RemovePart(string file,string id){
 if(!File.Exists(file))return;
 Check(Hash(file)==Digest(Resource(id)),"A runtime file changed. Check "+file);
 File.Delete(file);}
 static void Unload(){
 if(!File.Exists(marker))return;
 string[] record=File.ReadAllLines(marker);
 Check(record.Length==4&&record[0]=="Driver SF Launcher 1.2","Check the launcher session file.");
 if(record[1]=="1")RemovePart(pad,"pad");
 if(record[2]!="off"){
 if(File.Exists(d3d)&&Hash(d3d)!=assets[4][1])RemovePart(d3d,"dx");
 if(File.Exists(dxini)){
 Check(Hash(dxini)==record[2],"The Direct3D configuration changed during play.");
 File.Delete(dxini);}
 if(record[3]=="1"&&File.Exists(shader)){
 Check(!File.Exists(d3d)&&Hash(shader)==assets[4][1],"Unable to restore the shader mod.");File.Move(shader,d3d);}
 }
 File.Delete(marker);}
 static void LoadRuntime(){
 string data=File.ReadAllText(prefs);
 string fps=Read(data,"FPS","0"),counter=Read(data,"Counter","0");
 Check(new[]{"0","30","60","75","90","100","120"}.Contains(fps)&&(counter=="0"||counter=="1"),"Invalid FPS settings.");
 bool border=Read(data,"Borderless","0")=="1";bool useDX=border||fps!="0"||counter=="1", usePad=new[]{"LeftDeadzone","RightDeadzone","TriggerDeadzone","Vibration","InvertRightY","SwapTriggers"}.Any(k=>Read(data,k,"")!=Read(defaults,k,""));
 if(!useDX&&!usePad)return;
 bool hasShader=File.Exists(d3d);
 Check(!File.Exists(marker),"Another session is active.");
 if(useDX)Check(!File.Exists(dxini)&&!File.Exists(shader)&&(!hasShader||Hash(d3d)==assets[4][1]),"Conflicting Direct3D files. Disable the FPS limit and counter or check d3d9.ini and DSFShader.dll.");
 if(usePad)Check(!File.Exists(pad),"An XInput override is already installed. Reset controller settings to use it.");
 string config="[General]\r\nDisableLogging = 1\r\n"+(hasShader?"RealDllPath = DSFShader.dll\r\n":"")+"[Compatibility]\r\nEnableD3d9Wrapper = 1\r\n[d3d9]\r\nEnableWindowMode = "+(border?"1":"0")+"\r\nFullscreenWindowMode = "+(border?"1":"0")+"\r\nWindowModeBorder = 0\r\nLimitPerFrameFPS = "+fps+"\r\nShowFPSCounter = "+counter+"\r\n";
 using(var w=new StreamWriter(new FileStream(marker,FileMode.CreateNew,FileAccess.Write))){
 w.WriteLine("Driver SF Launcher 1.2");w.WriteLine(usePad?"1":"0");w.WriteLine(useDX?Digest(Encoding.ASCII.GetBytes(config)):"off");w.WriteLine(hasShader?"1":"0");}
 try{
 if(useDX){
 if(hasShader)File.Move(d3d,shader);
 using(var w=new StreamWriter(new FileStream(dxini,FileMode.CreateNew,FileAccess.Write),Encoding.ASCII))w.Write(config);
 InstallPart(d3d,"dx");}
 if(usePad)InstallPart(pad,"pad");
 }catch{Unload();throw;}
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
 ids.Add(String.Format(@"0x{0:x4}\0x{1:x4}",info[2],info[3]));}
 return ids;}
 static int Gamepad(){
 try{for(uint slot=0;slot<4;slot++){
 byte[] caps=new byte[20];if(XInputGetCapabilities(slot,0,caps)==0&&caps[1]!=2)return (int)slot;}}
 catch(DllNotFoundException){}return -1;}
 ComboBox wheelChoice;List<Panel> wheelPanels=new List<Panel>();
 Label devicesLabel,padStatus,liveStatus;int activePage,padSlot=-1;Label[] modNames=new Label[5];
 List<int> connected=new List<int>();string lastDevices="?";
 void Detect(){
 var ids=Devices();padSlot=Gamepad();
 string signature=padSlot+"/"+String.Join(",",ids.OrderBy(x=>x));
 if(signature==lastDevices)return;lastDevices=signature;
 connected.Clear();
 for(int i=0;i<wheels.Length;i++)if(ids.Contains(Path.GetDirectoryName(wheels[i].Substring((root+"Input\\").Length))))connected.Add(i);
 nav[2].Enabled=padSlot>=0;nav[3].Enabled=connected.Count>0;
 devicesLabel.Text=(padSlot>=0?"Controller "+(padSlot+1):"Keyboard")+(connected.Count>0?"   +   Wheel":"")+"    /    Local saves";
 padStatus.Text=padSlot<0?"No XInput controller":"XInput controller "+(padSlot+1)+" connected";
 if(wheelChoice!=null){
 wheelChoice.Items.Clear();
 foreach(int i in connected)wheelChoice.Items.Add(wheels[i].Substring((root+"Input\\").Length).Replace("\\ForceFeedback.ini","").Replace("\\","  /  "));
 if(connected.Count>0)wheelChoice.SelectedIndex=0;}
 if(!nav[activePage].Enabled)SelectPage(0);
 }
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
 foreach(Control c in pages[2].Controls){
 var num=c as NumericUpDown;if(num!=null)num.Value=num.Maximum==100?100:0;
 var cb=c as CheckBox;if(cb!=null)cb.Checked=false;}});
 }
 void DevicesTimer(){
 Detect();var poll=new System.Windows.Forms.Timer{Interval=150};int ticks=0;
 poll.Tick+=(o,e)=>{
 if(playing)return;
 if(++ticks%8==0)Detect();
 if(activePage==2&&padSlot>=0){
 var state=new byte[16];
 if(XInputGetState((uint)padSlot,state)==0)
 liveStatus.Text=String.Format("Live input      LT  {0,3}%      RT  {1,3}%      Steering  {2,4}%      Camera  {3,4}%",state[6]*100/255,state[7]*100/255,BitConverter.ToInt16(state,8)*100/32768,BitConverter.ToInt16(state,12)*100/32768);
 }};
 FormClosed+=(o,e)=>poll.Dispose();poll.Start();
 }
 static string[] configs=new[]{ini,lang,prefs}.Concat(wheels).ToArray();
 static void Check(bool ok,string msg){if(!ok)throw new IOException(msg);}
 static bool Running(){return Process.GetProcessesByName("Driver").Length>0;}
 static void Idle(){Check(!Running(),"Close Driver: San Francisco first.");}
 static void Prepare(){
 Idle();Check(File.Exists(exe)&&File.Exists(lang),"Place Driver SF Launcher.exe next to Driver.exe and gameconfig.txt.");
 if(!File.Exists(root+"DxWrapper-LICENSE.txt"))InstallPart(root+"DxWrapper-LICENSE.txt","license");
 Check(docs.Length>0,"Documents is unavailable.");
 MigrateSaves();
 Directory.CreateDirectory(save);Check((File.GetAttributes(save)&FileAttributes.ReparsePoint)==0,"Saves must be a local folder.");
 if(!File.Exists(prefs))File.WriteAllText(prefs,defaults,Encoding.ASCII);
 Unload();
 if(!File.Exists(ini))File.WriteAllText(ini,"Fullscreen = 1\r\nVSync = 0\r\nPreciseVSync = 0\r\nWidth = "+(bundled?"3440":"1280")+"\r\nHeight = "+(bundled?"1440":"720")+"\r\nRenderQuality = 2\r\nAntiAliasing = 1\r\nRadialBlur = 0\r\n");
 }
 static string Hash(string path){using(var s=File.OpenRead(path))using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(s)).Replace("-","");}
  // The 3440 x 1440 patch contains a single 43:18 aspect constant.
 // Accept other ratios only if normalizing that field reproduces the exact patch.
 const int AspectOffset=0x9E36B0;
 const float Reference=3440f/1440;
 static string Digest(byte[] bytes){
 using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
 static void PutRatio(byte[] bytes,float ratio){BitConverter.GetBytes(ratio).CopyTo(bytes,AspectOffset);}
 // A personal build contains paired deltas. The release reads optional local files instead.
 static readonly bool bundled=typeof(Launcher).Assembly.GetManifestResourceNames().Contains("asset0");
 bool[] ready=new bool[5];
 static string Local(int i,bool original=false){
 return Path.Combine(root,"Mods",original?"Original":"Enabled",assets[i][0]);}
 static bool CanToggle(int i,int state){
 if(bundled)return true;
 if(state<0)return false;
 if(i==4){
 for(int j=4;j<8;j++){
 int current=State(j);
 if(current<0||(current==0&&!File.Exists(Local(j))))return false;}
 return true;}
 return File.Exists(Local(i,state==1));}
 static void KeepCopy(int i,bool original,byte[] normalized=null){
 string path=Local(i,original),expected=assets[i][original?2:1];
 Directory.CreateDirectory(Path.GetDirectoryName(path));
 if(!File.Exists(path)){
 string tmp=path+"."+Guid.NewGuid()+".tmp";
 try{
 if(normalized!=null)File.WriteAllBytes(tmp,normalized);else File.Copy(root+assets[i][0],tmp);
 Check(Hash(tmp)==expected,"File changed while backing up "+assets[i][0]);
 File.Move(tmp,path);
 }finally{if(File.Exists(tmp))File.Delete(tmp);}}
 Check(Hash(path)==expected,"Check your existing backup: "+path);}
 static void LocalChange(int i,bool on){
 string dest=root+assets[i][0];
 if(i>=4&&!on){KeepCopy(i,false);File.Delete(dest);return;}
 string input=Local(i,!on),tmp=dest+"."+Guid.NewGuid()+".tmp";
 Check(File.Exists(input),"Missing local file: "+input);
 try{
 Directory.CreateDirectory(Path.GetDirectoryName(dest));
 File.Copy(input,tmp);
 Check(Hash(tmp)==assets[i][on?1:2],"This version does not match the supported mod: "+input);
 if(i<4){KeepCopy(i,on);File.Replace(tmp,dest,null);}else File.Move(tmp,dest);
 }finally{if(File.Exists(tmp))File.Delete(tmp);}}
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
 if(!bundled){
 KeepCopy(0,state==0,bytes);
 bytes=File.ReadAllBytes(Local(0,!wide));
 }else{
 using(var stream=typeof(Launcher).Assembly.GetManifestResourceStream("asset0"))
 using(var patch=new System.IO.Compression.GZipStream(stream,System.IO.Compression.CompressionMode.Decompress)){
 var chunk=new byte[65536];int count,pos=0;
 while((count=patch.Read(chunk,0,chunk.Length))>0)
 for(int n=0;n<count;n++)bytes[pos++]^=chunk[n];}
 }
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
 if(auto&&ready[0])mods[0].Checked=r>1.8f;
 mods[0].Enabled=ready[0]&&r>1.8f;
 string tag=Math.Abs(r-16f/9)<0.01?"16:9":Math.Abs(r-32f/9)<0.01?"32:9":r>2.3&&r<2.5?"21:9":r.ToString("0.00",CultureInfo.InvariantCulture)+":1";
 summary.Text=size.Width+" × "+size.Height+"    /    "+tag;
 modNames[0].Text=!ready[0]?"Ultrawide fix":mods[0].Enabled?"Ultrawide fix   /   "+summary.Text:"Ultrawide fix   /   Native aspect selected";
 }
 void Display(){
 Page("Display","Graphics","VSync can lower the FPS limit. Select a resolution or type your own. Ultrawide correction needs the optional fix. 5K2K and 32:9 are experimental.");
 LabelAt(area,"Resolution",24,row,255,31,10,Color.White);
 resolution=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDown,MaxDropDownItems=16,IntegralHeight=false,DropDownHeight=330,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=gold,Font=Face(11,true)},310,row+2,259,30,"");
 resolution.Items.AddRange(AllModes(modes));
 string current=Read(originals[ini],"Width","3440")+" × "+Read(originals[ini],"Height","1440");
 resolution.Text=modes.FirstOrDefault(x=>x.Split('•')[0].Trim()==current)??current;
 row+=42;
 changes.Add(data=>{
 var size=ParseMode(resolution.Text);Check(!size.IsEmpty,"Enter a resolution such as 5120 x 2160.");
 data[ini]=Edit(Edit(data[ini],"Width",size.Width.ToString()),"Height",size.Height.ToString());});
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
 Color fill=!Enabled?Color.FromArgb(48,58,68):Checked?(hot?Color.FromArgb(255,209,87):gold):(hot?Color.FromArgb(87,105,123):Color.FromArgb(65,79,93));
 using(var shape=new System.Drawing.Drawing2D.GraphicsPath()){
 shape.AddArc(2,4,22,22,90,180);shape.AddArc(22,4,22,22,270,180);shape.CloseFigure();
 using(var b=new SolidBrush(fill))g.FillPath(b,shape);
 if(Enabled&&Focused&&ShowFocusCues)using(var pen=new Pen(Color.White,1.5f))g.DrawPath(pen,shape);
 }
 using(var b=new SolidBrush(!Enabled?Color.FromArgb(111,123,136):Checked?ink:Color.White))
 g.FillEllipse(b,Checked?25:5,7,16,16);
 }
 }
 class TabButton:Button{
 public TabButton(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Font=Face(10,true);Cursor=Cursors.Hand;UseVisualStyleBackColor=false;}
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;g.Clear(ink);
 Color c=Enabled?ForeColor:Color.FromArgb(87,99,111);
 TextRenderer.DrawText(g,Text,Font,ClientRectangle,c,TextFormatFlags.VerticalCenter|TextFormatFlags.HorizontalCenter);
 using(var b=new SolidBrush(c==gold?gold:card))g.FillRectangle(b,0,Height-3,Width,3);}
 }
 void Sidebar(){
 DoubleBuffered=true;
 var art=Add(this,new Panel{BackColor=ink},0,0,390,407,"");
 string bg=root+@"media\background.jpg",logo=root+@"media\logo.png";
 art.Paint+=(sender,e)=>{
 var g=e.Graphics;g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
 if(File.Exists(bg))using(var img=Image.FromFile(bg))g.DrawImage(img,-100,0,604,408);
 using(var fade=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,272,390,136),Color.Transparent,ink,90f))g.FillRectangle(fade,0,273,390,134);
 if(File.Exists(logo))using(var img=Image.FromFile(logo))g.DrawImage(img,-36,23,218,78);
 else g.DrawString("DRIVER",Font,Brushes.Goldenrod,20,24);
 };
 LabelAt(this,"DRIVER    /    SAN FRANCISCO",27,401,355,32,14,Color.White,true);
 summary=LabelAt(this,"",29,437,342,32,12,gold,true);
 devicesLabel=LabelAt(this,"",30,473,332,30,10,muted);
 var play=Btn(this,"▶     PLAY",28,527,334,62,Play,true);play.Font=Face(15,true);
 LabelAt(this,"Launcher 1.3    /    SkyforgerPT",29,603,340,32,10,muted,true);
 }
 void FrameRate(){
 LabelAt(area,"Frame rate limit",24,row,267,32,10,Color.White);
 var fps=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=Color.White},310,row+2,259,30,"");
 int[] caps={0,30,60,75,90,100,120};
 foreach(int cap in caps)fps.Items.Add(cap==0?"Native   /   up to 120 FPS":cap+" FPS");
 fps.SelectedIndex=Math.Max(0,Array.IndexOf(caps,int.Parse(Read(originals[prefs],"FPS","0"))));
 changes.Add(data=>data[prefs]=Edit(data[prefs],"FPS",caps[fps.SelectedIndex].ToString()));
 row+=38;Toggle(prefs,"Counter","Show FPS counter");
 }
 void Wheels(){
 Page("Wheel","Steering wheels","Select the hardware ID matching your wheel. Scroll for advanced effects. Save applies edits to each profile you changed.");
 if(wheels.Length==0){LabelAt(area,"No wheel profiles found in Input.",24,100,540,36,11,gold);return;}
 var pick=wheelChoice=Add(area,new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,FlatStyle=FlatStyle.Flat,BackColor=ink,ForeColor=gold},24,94,550,30,"");
 var host=Add(area,new Panel(),0,136,600,302,"");
 var sections=wheelPanels;var outer=area;
 foreach(string file in wheels){
 area=Add(host,new Panel{AutoScroll=true,Visible=false},0,0,600,302,"");sections.Add(area);row=0;
 var keys=Regex.Matches(originals[file],@"(?m)^(\w+)\s*=\s*\d+").Cast<Match>().Select(m=>m.Groups[1].Value).ToList();
 foreach(string k in new[]{"GlobalEnable","SteeringSensitivity","SteeringDeadzone","PedalsSensitivity","PedalsDeadzone","SelfCentering_Strength","Effect_Strength"}.Where(keys.Contains).Concat(keys).Distinct()){
 string label=Regex.Replace(k.Replace("_","  /  "),"([a-z])([A-Z])","$1 $2");
 if(k=="GlobalEnable")Toggle(file,k,"Force feedback");
 else Field(file,k,label,"0",null,0,k.EndsWith("Strength")||k.EndsWith("Deadzone")||k.EndsWith("Sensitivity")?100:10000);
 }}
 area=outer;
 pick.SelectedIndexChanged+=(sender,e)=>{for(int j=0;j<sections.Count;j++)sections[j].Visible=pick.SelectedIndex>=0&&connected[pick.SelectedIndex]==j;};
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
 if(!bundled){LocalChange(i,on);return;}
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
 CopyTree(save,dir+@"\Saves");
 foreach(string f in wheels){string dest=Path.Combine(dir,f.Substring(root.Length));Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(f,dest);}
 foreach(string f in new[]{lang})File.Copy(f,Path.Combine(dir,Path.GetFileName(f)));
 return dir;
 }
 static void Restore(string source){
 Idle(); Check(Directory.GetFiles(source,"autosave.dat",SearchOption.AllDirectories).Length>0,"This folder contains no autosave.dat.");
 Check(!backups.StartsWith(Path.GetFullPath(source).TrimEnd((char)92)+(char)92,StringComparison.OrdinalIgnoreCase),"Select the Saves folder inside the backup.");string dir=Backup("before-restore"), stage=dir+@"\temp";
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
 static Color ink=Color.FromArgb(13,20,28),card=Color.FromArgb(25,34,44),gold=Color.FromArgb(255,192,42),muted=Color.FromArgb(177,190,204);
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
 var b=Add(p,new Button{BackColor=hot?gold:(p==this?card:Color.FromArgb(56,65,77)),ForeColor=hot?ink:Color.White,Font=Face(10,true),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand},x,y,w,h,text);
 b.FlatAppearance.BorderSize=0;b.Click+=(o,e)=>{try{action();}catch(Exception err){MessageBox.Show(this,err.Message,"Driver • Launcher",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};return b;}
 void SelectPage(int n){activePage=n;for(int i=0;i<pages.Count;i++){pages[i].Visible=i==n;nav[i].ForeColor=i==n?gold:muted;nav[i].BackColor=i==n?card:ink;}}
 void Page(string name,string title,string hint){
 int i=pages.Count;var tab=Add(this,new TabButton(),410+i*121,16,121,49,name);nav.Add(tab);tab.Click+=(o,e)=>SelectPage(i);
 area=Add(this,new Panel{BackColor=card,AutoScroll=true},410,82,607,474,"");pages.Add(area);
 LabelAt(area,title,22,10,558,36,15,Color.White,true);LabelAt(area,hint,23,47,554,41,9,muted);
 row=88;}
 void Field(string file,string k,string name,string def="0",string items=null,decimal min=0,decimal max=1000,int digits=0){
 string old=Read(originals[file],k,def); Func<string> val;
 int y=row;row+=38;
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
 data[lang]=English(data[lang]);if(Read(data[prefs],"Borderless","0")=="1")data[ini]=Edit(data[ini],"Fullscreen","0");
 var changed=new Dictionary<int,bool>();
 if(ready[0])Check(State(0)>=0,"Unrecognized Driver.exe. Check the game version.");
 var size=ParseMode(resolution.Text);
 float ratio=mods[0].Checked?(float)size.Width/size.Height:0;
 for(int i=1;i<assets.Length;i++){
 if(!ready[Math.Min(i,4)]||(i>4&&!mods[4].Checked))continue;
 int st=State(i);Check(st>=0,"Unknown file or missing game data. Check "+assets[i][0]);
 if(mods[Math.Min(i,4)].Checked!=(st==1))changed[i]=st==1;}
 var files=configs.Where(f=>data[f]!=originals[f]).ToList();
 foreach(string f in files)Check(File.ReadAllText(f,enc)==originals[f],"A settings file changed outside the launcher. Reload before saving.");
 if(files.Count>0)Backup("settings");
 var written=new List<string>();
 try{
 foreach(string f in files){Write(f,data[f]);written.Add(f);}
 foreach(var kv in changed)SetMod(kv.Key,!kv.Value);
 if(ready[0])SetDisplay(ratio);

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
 Mount();LoadRuntime();var p=Process.Start(new ProcessStartInfo(exe){WorkingDirectory=root,UseShellExecute=false});
 playing=true;WatchPad(p);Hide();
 var timer=new System.Windows.Forms.Timer{Interval=800};
 timer.Tick+=(o,e)=>{if(!p.HasExited||Running())return;timer.Stop();timer.Dispose();p.Dispose();playing=false;if(client==null){Show();Activate();}
 try{try{Recover();}finally{Unload();}if(client==null){reload=true;Close();}status.Text="Game closed";}catch(Exception err){MessageBox.Show(err.Message);}};
 timer.Start();
 }catch{if(!Running()){try{Recover();}finally{Unload();}}throw;}
 }
 Launcher(){
 Text="Driver: San Francisco   /   Launcher 1.3   by SkyforgerPT";BackColor=ink;ForeColor=Color.White;Font=Face(10);ClientSize=new Size(1038,658);StartPosition=FormStartPosition.CenterScreen;
 FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;AutoScaleMode=AutoScaleMode.None;
 Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Sidebar();Display();
 FrameRate();Toggle(prefs,"Borderless","Borderless (overrides fullscreen)");Toggle(ini,"Fullscreen","Fullscreen");Toggle(ini,"VSync","Vertical sync");Toggle(ini,"PreciseVSync","Precise vertical sync");
 Field(ini,"RenderQuality","Render quality","2","0|1|2");Field(ini,"AntiAliasing","Anti-aliasing","1","0|1|2|3");
 Toggle(ini,"RadialBlur","Radial blur");

 Page("Mods",bundled?"Embedded mods":"Local mods",bundled?"Save applies selected patches. Clear a switch and save to restore the original version.":"Use Dependencies to download and install optional mods. The launcher backs up recognized originals before applying changes.");
 for(int i=0;i<5;i++){
 int st=State(i);
 ready[i]=CanToggle(i,st);
 int y=93+i*57;
 modNames[i]=LabelAt(area,names[i].Replace("&","&&"),24,y,485,26,10,Color.White,true);
 string[] notes={"Matches the selected aspect ratio.","Adds reflective road surfaces.","Restores additional single-player events.","Restores post-processing effects.","Corrects character skin and clothing shaders."};
 LabelAt(area,st<0?"Unrecognized file • left unchanged":!ready[i]?(st==1?"Installed • original files required to revert":"Optional • add local files to enable"):notes[i],24,y+24,480,22,9,muted);
 mods[i]=Add(area,new Switch{Enabled=ready[i],Checked=st==1||(bundled&&i==4&&st==0&&!File.Exists(root+"DX9Settings.ini"))},524,y+9,46,30,"");}
 Btn(area,"Enable compatible mods",24,398,257,43,()=>{foreach(var box in mods)if(box.Enabled)box.Checked=true;});
 Btn(area,"Credits",302,398,267,43,()=>MessageBox.Show(this,"Driver SF Launcher   /   SkyforgerPT\n\nUltrawide Fix   /   alrayes_brn\nShiny Roads and Character Fix   /   mlleemiles\nUplay and Deluxe Events   /   Patrxgt\nPost Process   /   mlleemiles and Soapy\nFPS control   /   DxWrapper by elishacloud\n\nDxWrapper license details are available in the game folder.","Credits"));
 ShowMode(false);if(ready[0]&&!mods[0].Enabled)mods[0].Checked=false;resolution.TextChanged+=(sender,e)=>ShowMode(true);
 ControllerPage();Wheels();
 Page("Saves","Local portable saves","Saves holds your profiles and game settings. Backups contains private copies. Keep both folders out of shared packages.");
 profiles=LabelAt(area,"",24,97,550,42,12,gold,true);UpdateProfiles();
 Btn(area,"Open Saves folder",24,153,257,42,()=>Process.Start(save));Btn(area,"Open Backups folder",298,153,257,42,()=>{Directory.CreateDirectory(backups);Process.Start(backups);});
 Btn(area,"Create backup",24,207,257,42,()=>{Backup("manual");status.Text="Backup saved in Backups";});
 Btn(area,"Restore backup",298,207,257,42,()=>{using(var dlg=new FolderBrowserDialog{Description="Select the Saves folder to restore",SelectedPath=backups,ShowNewFolderButton=false}){
 if(dlg.ShowDialog()==DialogResult.OK&&MessageBox.Show("Replace all profiles and game settings? The launcher will back up your current files first.","Restore saved games",MessageBoxButtons.YesNo)==DialogResult.Yes){Restore(dlg.SelectedPath);Prepare();reload=true;Close();}}});
 LabelAt(area,"The launcher backs up existing profiles before each game session. Restoring replaces the entire Saves folder and keeps your installed mods.",24,268,526,85,10,muted);
 status=LabelAt(this,"v1.04    /    English",412,580,302,47,10,muted);
 Btn(this,"Reload",720,580,135,46,()=>{reload=true;Close();});
 Btn(this,"Save",868,580,149,46,Apply,true);
 SelectPage(0);DevicesTimer();NativeStart();FormClosing+=(o,e)=>{if(playing)e.Cancel=true;};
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






