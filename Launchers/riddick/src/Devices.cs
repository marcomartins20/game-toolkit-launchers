using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32;

partial class R {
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
 static bool Key(int k,bool down){
 Input e=new Input();
 if(k==1||k==2)e.mouseFlags=(uint)(k==1?(down?2:4):(down?8:16));
 else{e.type=1;e.scan=(ushort)MapVirtualKey((uint)k,0);e.keyFlags=8u|(down?0u:2u)|(k>=37&&k<=40?1u:0u);}
 return SendInput(1,ref e,40)==1;
 }

 static HashSet<int> held=new HashSet<int>();
 static Pad pad=new Pad();
 static int[] devices=new int[0];
 static DateTime nextScan;
 static string padError="";
 static TextBlock live;
 static bool HasPad{get{return pad.connected&&pad.mapped;}}
 static int[] bind={0,1,2,3,4,6,7,8,9,10,11,12,13,14,15,16,17,18,19,21,22};
 static string[] labels={"A / Cross","B / Circle","X / Square","Y / Triangle","View","Menu","Left stick","Right stick","Left bumper","Right bumper","D-pad up","D-pad down","D-pad left","D-pad right","Share","Paddle 1","Paddle 2","Paddle 3","Paddle 4","Left trigger","Right trigger"};
 static int[] defaultKeys={32,67,82,69,74,27,17,70,81,90,38,40,37,39,0,0,0,0,0,2,1};
 static int[] keys={0,32,67,82,69,74,27,17,70,81,90,38,40,37,39,2,1,16,71,86,13,9,87,83,65,68};
 static string[] actions={"Unbound","Jump","Crouch","Reload","Use","Journal","Pause / Back","Sprint","Melee","Eyeshine","Weapon select","Up","Down","Left","Right","Secondary fire","Primary fire","Walk","Flashlight","Lean","Enter","Scoreboard","Forward","Back","Strafe left","Strafe right"};
 static void Release(){foreach(int k in held.ToArray())if(Key(k,false))held.Remove(k);}
 static void Scan(){
   bool was=HasPad;
   try{
     Pad.Init();devices=Pad.List();int slot=Math.Max(0,Int(options.Get("Slot","1"),1)-1);
     if(slot>=devices.Length)slot=0;
     if(devices.Length==0)pad.Close();
     else if(!pad.connected||pad.id!=devices[slot])pad.Open(devices[slot]);
     padError="";
   }catch(Exception e){padError=e.Message;pad.Close();}
   if(was!=HasPad&&running==null&&nav!=null){if(!HasPad&&page==5)page=0;Render();}
 }
 static bool Focused(){
   int pid;GetWindowThreadProcessId(GetForegroundWindow(),out pid);
   return running!=null&&!running.HasExited&&pid==running.Id;
 }
 static HashSet<int> Translate(Pad p,out int x,out int y){
   var wants=new HashSet<int>();double dead=Num(options.Get("Dead","0.20"),.2);
   if(p.axes[0]<-dead)wants.Add(65);if(p.axes[0]>dead)wants.Add(68);
   if(p.axes[1]<-dead)wants.Add(87);if(p.axes[1]>dead)wants.Add(83);
   double speed=Num(options.Get("Aim","17"),17);
   Func<double,int> axis=v=>Math.Abs(v)<dead?0:(int)Math.Round(Math.Sign(v)*speed*Math.Pow((Math.Abs(v)-dead)/(1-dead),1.5));
   x=axis(p.axes[2]);y=axis(p.axes[3])*(options.Get("Reverse")=="1"?-1:1);
   for(int i=0;i<bind.Length;i++){
     int b=bind[i];bool down=b>=21?p.axes[b-17]>.35:p.buttons[b];
     int k=Int(options.Get("Bind"+i),defaultKeys[i]);if(down&&keys.Contains(k)&&k!=0)wants.Add(k);
   }
   return wants;
 }
 static void Poll(){
   if(DateTime.UtcNow>=nextScan){nextScan=DateTime.UtcNow.AddSeconds(2);Scan();}
   try{
     if(!HasPad){Release();if(page==5&&running==null){page=0;Render();}return;}
     if(running==null&&page!=5)return;
     pad.Poll();
     if(running==null){
       if(live!=null)live.Text=pad.name+"     •     L  "+pad.axes[0].ToString("0.00")+"  "+pad.axes[1].ToString("0.00")+"     R  "+pad.axes[2].ToString("0.00")+"  "+pad.axes[3].ToString("0.00")+"     "+String.Join("  ",labels.Where((s,i)=>bind[i]<21?pad.buttons[bind[i]]:pad.axes[bind[i]-17]>.35));
       return;
     }
     if(options.Get("Bridge")!="1"||!Focused()){Release();return;}
     int x,y;var wants=Translate(pad,out x,out y);
     foreach(int k in held.Except(wants).ToArray())if(Key(k,false))held.Remove(k);
     if(!Focused()){Release();return;}
     foreach(int k in wants.Except(held).ToArray())if(Key(k,true))held.Add(k);
     if(x!=0||y!=0){var motion=new Input{x=x,y=y,mouseFlags=1};SendInput(1,ref motion,40);}
   }catch{Release();pad.Close();}
 }
 static string dxUrl="https://www.microsoft.com/en-us/download/details.aspx?id=35";
 static bool Runtime(string dll){return File.Exists(Path.Combine(bin,dll))||File.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),dll));}
 static void InstallDX(){
   Closed();
   var dialog=new OpenFileDialog{Title="Choose Microsoft DirectX Web Setup",Filter="Microsoft DirectX|dxwebsetup*.exe"};
   if(dialog.ShowDialog(win)!=true)return;
   string path=dialog.FileName;Plain(path);
   using(var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
     Check(Path.GetFileName(path).StartsWith("dxwebsetup",StringComparison.OrdinalIgnoreCase),"Choose DirectX Web Setup.");
     var publisher=VerifyMicrosoft(path);
     if(!Ask("Start DirectX setup by "+publisher+"?\n"+path))return;
     using(var p=Process.Start(new ProcessStartInfo(path){UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(path)}))p.WaitForExit();
   }
   Render(false);
 }
}
