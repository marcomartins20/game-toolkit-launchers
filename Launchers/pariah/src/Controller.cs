using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Runtime.InteropServices;
partial class Ultrawide{
 const string padSection="PariahLauncher.Controller";
 static readonly string[] padLabels={"South   /   A · Cross","East   /   B · Circle","West   /   X · Square","North   /   Y · Triangle","View / Share","Guide","Menu / Options","Left stick click","Right stick click","Left bumper","Right bumper","D-pad up","D-pad down","D-pad left","D-pad right","Share / Misc","Right paddle 1","Left paddle 1","Right paddle 2","Left paddle 2","Touchpad click","Left trigger","Right trigger"};
 static readonly string[] actions={"Unbound","Jump","Crouch","Reload","Next weapon","Objectives","Pause / Back","Dash / Handbrake","Melee / Vehicle alt","Use / Enter vehicle","Previous weapon","Heal","Weapon menu","Zoom","Fire / Click","Walk","Look behind","Reset vehicle","Confirm / Enter","Arrow up","Arrow down","Arrow left","Arrow right","Move forward","Move back","Strafe left","Strafe right"};
 static readonly int[] keys={0,32,67,82,39,79,27,70,81,69,37,90,88,2,1,16,18,119,13,38,40,37,39,87,83,65,68};
 static readonly int[] defaults={1,2,3,4,5,0,6,7,8,9,10,11,12,10,4,0,0,0,0,0,0,13,14};
 static readonly string[] axesNames={"Move X","Move Y","Look X","Look Y"};
 static string PK(string k){return game+"/Pad"+k;}
 static Option PO(string k){return opts[PK(k)];}
 static string PV(string k){return PO(k).value;}
 static void Choice(string key,string label,string value,string list){
 string k="Pad"+key;
 var v=Get(game,padSection,k,value);if(!list.Split('|').Contains(v))v=value;
 Add(game+"/"+k,label,8,v,v,0,0,0,"",list,game,padSection,k);
 }
 static void PadOptions(){
 Choice("Enabled","Controller fix","False","True|False");
 Choice("Slot","Controller slot","1","1|2|3|4|5|6|7|8");
 Num(8,game,padSection,"PadMove","Movement dead zone",5,70,1,"23","%");
 Num(8,game,padSection,"PadLook","Aim dead zone",0,70,1,"14","%");
 Num(8,game,padSection,"PadSpeed","Aim speed",50,2800,25,"850"," px/s");
 Num(8,game,padSection,"PadTrigger","Trigger threshold",1,95,1,"18","%");
 Choice("Invert","Invert vertical aim","False","True|False");
 Choice("Swap","Swap sticks","False","True|False");
 for(int i=0;i<padLabels.Length;i++)Choice("Button"+i,padLabels[i],actions[defaults[i]],String.Join("|",actions));
 string raw="Unbound|"+String.Join("|",Enumerable.Range(1,32).Select(x=>"Button "+x))+"|Hat up|Hat down|Hat left|Hat right";
 string axis="Unbound|"+String.Join("|",Enumerable.Range(1,8).SelectMany(x=>new[]{"Axis "+x,"Axis "+x+" reversed"}));
 for(int i=0;i<4;i++)Choice("Axis"+i,axesNames[i],"Axis "+(i+1),axis);
 for(int i=0;i<padLabels.Length;i++)Choice("Raw"+i,padLabels[i],i>=11&&i<=14?new[]{"Hat up","Hat down","Hat left","Hat right"}[i-11]:"Button "+(i+1),raw+"|"+axis.Substring(8));
 }
 static Pad pad=new Pad();
 static TextBlock padState,padLive;
 static int slot;
 static DispatcherTimer timer;
 static Process playing;
 static DateTime nextScan;
 static bool running;
 static void PadPage(){
 Section("CONTROLLER FIX    /    SDL 3");
 padState=T("Checking devices…",14,green,true);padLive=T("Move a stick or press a button to test input.",13,muted);
 var stack=new StackPanel();stack.Children.Add(padState);stack.Children.Add(padLive);
 padLive.Margin=new Thickness(0,5,0,0);padLive.TextWrapping=TextWrapping.Wrap;
 rows.Children.Add(Box(stack,"#0C1117",7,12));
 foreach(var k in new[]{"Enabled","Slot"})Row(PO(k));
 var hint=T("Use Save & play. The fix turns off native joystick input to avoid double presses. Disable Steam Input or other remappers.",13,muted);hint.TextWrapping=TextWrapping.Wrap;hint.Margin=new Thickness(4,6,3,0);rows.Children.Add(hint);
 Section("STICKS & TRIGGERS");
 foreach(var k in new[]{"Move","Look","Speed","Trigger","Invert","Swap"})Row(PO(k));
 Section("BUTTON MAPPING    /    DEFAULT PC KEYS");
 rows.Children.Add(Btn("Reset button layout",()=>{for(int j=0;j<defaults.Length;j++)PO("Button"+j).value=actions[defaults[j]];Render(false);}));
 for(int i=0;i<padLabels.Length;i++)Row(PO("Button"+i));
 Section("UNMAPPED JOYSTICKS ONLY    /    RAW INPUT");
 for(int i=0;i<4;i++)Row(PO("Axis"+i));
 for(int i=0;i<padLabels.Length;i++)Row(PO("Raw"+i));
 nextScan=DateTime.MinValue;
 }
 static double Axis(Pad p,int n){
 if(p.mapped)return p.axes[n];
 string v=PV("Axis"+n);return v=="Unbound"?0:p.axes[v[5]-'1']*(v.EndsWith("reversed")?-1:1);
 }
 static bool Down(Pad p,int n){
 double threshold=PO("Trigger").Number/100;
 if(p.mapped)return n>=21?p.axes[n-17]>=threshold:p.buttons[n];
 string v=PV("Raw"+n);
 if(v.StartsWith("Button "))return p.buttons[int.Parse(v.Substring(7))-1];
 if(v.StartsWith("Axis "))return p.axes[v[5]-'1']*(v.EndsWith("reversed")?-1:1)>=threshold;
 return (p.hat&(v=="Hat up"?1:v=="Hat down"?4:v=="Hat left"?8:v=="Hat right"?2:0))!=0;
 }
 static string Live(Pad p){
 var b=new List<string>();
 if(p.mapped){
 for(int i=0;i<padLabels.Length;i++)if(Down(p,i))b.Add(padLabels[i].Split('/')[0].Trim());
 return String.Format(inv,"L  {0:0.00}  {1:0.00}     R  {2:0.00}  {3:0.00}     LT  {4:P0}     RT  {5:P0}     {6}",p.axes[0],p.axes[1],p.axes[2],p.axes[3],p.axes[4],p.axes[5],String.Join(" + ",b));
 }
 for(int i=0;i<32;i++)if(p.buttons[i])b.Add("Button "+(i+1));
 return "Axes 1–8    "+String.Join("   ",p.axes.Select(x=>x.ToString("0.00",inv)))+"    Hat "+p.hat+"    "+String.Join(" + ",b);
 }

 [StructLayout(LayoutKind.Explicit,Size=40)]struct Input{
 [FieldOffset(0)]public uint type;
 [FieldOffset(8)]public int x;
 [FieldOffset(12)]public int y;
 [FieldOffset(10)]public ushort scan;
 [FieldOffset(12)]public uint keyFlags;
 [FieldOffset(20)]public uint mouseFlags;
 }
 [DllImport("user32.dll")]static extern uint SendInput(uint count,ref Input input,int size);
 [DllImport("user32.dll")]static extern uint MapVirtualKey(uint key,uint mode);
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr handle,out int pid);
 static bool Focused(){
 int pid;return playing!=null&&!playing.HasExited&&GetWindowThreadProcessId(GetForegroundWindow(),out pid)!=0&&pid==playing.Id;
 }
 static HashSet<int> held=new HashSet<int>();
 static double fx,fy;
 static bool Key(int k,bool down){
 Input e=new Input();
 if(k==1||k==2)e.mouseFlags=(uint)(k==1?(down?2:4):(down?8:16));
 else{e.type=1;e.scan=(ushort)MapVirtualKey((uint)k,0);e.keyFlags=8u|(down?0u:2u)|(k>=37&&k<=40?1u:0u);}
 return SendInput(1,ref e,40)==1;
 }
 static void Release(){
 foreach(int k in held.ToArray())if(Key(k,false))held.Remove(k);
 fx=fy=0;
 }
 static HashSet<int> Translate(Pad p,double dt,out int dx,out int dy){
 var result=new HashSet<int>();
 for(int i=0;i<padLabels.Length;i++)if(Down(p,i)){
 int a=Array.IndexOf(actions,PV("Button"+i));if(a>0)result.Add(keys[a]);
 }
 int m=PV("Swap")=="True"?2:0,r=2-m;
 double x=Axis(p,m),y=Axis(p,m+1),d=PO("Move").Number/100;
 if(Math.Abs(x)>d)result.Add(x>0?68:65);
 if(Math.Abs(y)>d)result.Add(y>0?83:87);
 x=Axis(p,r);y=Axis(p,r+1);d=PO("Look").Number/100;
 double length=Math.Sqrt(x*x+y*y);
 if(length>d){
 double amount=Math.Pow((Math.Min(1,length)-d)/(1-d),1.6)*PO("Speed").Number*dt/length;
 fx+=amount*x;fy+=amount*y*(PV("Invert")=="True"?-1:1);
 }
 dx=(int)fx;dy=(int)fy;fx-=dx;fy-=dy;
 return result;
 }
 static Stopwatch elapsed=Stopwatch.StartNew();
 static void Tick(){
 double dt=Math.Min(.04,elapsed.Elapsed.TotalSeconds);elapsed.Restart();
 try{
 if(running&&playing.HasExited){Release();running=false;playing.Dispose();playing=null;win.IsEnabled=true;win.WindowState=WindowState.Normal;}
 bool view=ready&&page==8&&!running;
 if(!view&&!running){Release();pad.Close();return;}
 if(running&&!Focused()){Release();return;}
 Pad.Init();
 int selected=int.Parse(PV("Slot"));
 if(slot!=selected){Release();pad.Close();slot=selected;nextScan=DateTime.MinValue;}
 if(!pad.connected){
 Release();
 if(DateTime.UtcNow<nextScan)return;
 nextScan=DateTime.UtcNow.AddSeconds(1);
 var ids=Pad.List();
 if(ids.Length<selected){if(view){padState.Text="Waiting for controller "+selected+"   /   "+ids.Length+" detected";padLive.Text="Connect a controller or select another slot.";}return;}
 pad.Open(ids[selected-1]);
 }
 pad.Poll();
 if(view){
 padState.Text=pad.name+(pad.mapped?"    /    Mapped    /    "+pad.paddles+" independent paddles":"    /    Raw joystick");
 padLive.Text=Live(pad);return;
 }
 int dx,dy;var wanted=Translate(pad,dt,out dx,out dy);
 foreach(int k in held.Except(wanted).ToArray())if(Key(k,false))held.Remove(k);
 if(!Focused()){Release();return;}
 foreach(int k in wanted.Except(held).ToArray())if(Key(k,true))held.Add(k);
 if(dx!=0||dy!=0){Input e=new Input{x=dx,y=dy,mouseFlags=1};SendInput(1,ref e,40);}
 }catch(Exception e){Release();pad.Close();if(padState!=null)padState.Text=e.Message;}
 }
 static void StartTimer(){
 timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(10)};
 timer.Tick+=(s,e)=>{ScanDevices();AudioCheck();Tick();int interval=running?10:page==8?45:250;if(timer.Interval.TotalMilliseconds!=interval)timer.Interval=TimeSpan.FromMilliseconds(interval);};
 win.Closed+=(s,e)=>{timer.Stop();Release();pad.Close();Pad.Quit();};timer.Start();
 }
}
