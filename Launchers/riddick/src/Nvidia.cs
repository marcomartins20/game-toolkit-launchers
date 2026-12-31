using System;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
partial class R{
 // NVIDIA driver settings API. Profile handles are resolved from the game executable only.
 sealed class Nv : IDisposable {
   [DllImport("nvapi64.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="nvapi_QueryInterface")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   static extern IntPtr Query(uint id);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Begin();
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Create(out IntPtr s);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Session(IntPtr s);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl,CharSet=CharSet.Unicode)]delegate int Find(IntPtr s,string name,out IntPtr profile,IntPtr app);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int SettingName(uint key,IntPtr name);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Read(IntPtr s,IntPtr p,uint key,IntPtr value);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Set(IntPtr s,IntPtr p,IntPtr value);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Profile(IntPtr s,IntPtr value,out IntPtr p);
   [UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int Reset(IntPtr s,IntPtr p,uint key);
   static T Api<T>(uint id)where T:class{
     IntPtr ptr=Query(id);if(ptr==IntPtr.Zero)throw new IOException("NVIDIA API unavailable.");
     return Marshal.GetDelegateForFunctionPointer(ptr,typeof(T)) as T;
   }
   static void Ok(int r){if(r!=0)throw new IOException("NVIDIA driver returned "+r+". No global settings were requested.");}
   IntPtr session,profile,buffer;
   public const uint Fps=0x10835002,Threaded=0x20C1221E,PresentMethod=0x20D690F8;
   // NVAPI values for the game profile. -1 removes the override, while 0 explicitly requests native.
   public const int NativePresent=0,LayeredPresent=1,AutoPresent=2;
   public string Name="DarkAthena.exe";
   void Blank(int len){
     Marshal.Copy(new byte[len],0,buffer,len);
     Marshal.WriteInt32(buffer,len|0x10000);
   }
   void NameAt(int offset,string name){var b=Encoding.Unicode.GetBytes(name);Marshal.Copy(b,0,IntPtr.Add(buffer,offset),b.Length);}
   public void Open(){
     Ok(Api<Begin>(0x0150e828)());Ok(Api<Create>(0x0694d52e)(out session));
     Ok(Api<Session>(0x375dbd6b)(session));buffer=Marshal.AllocHGlobal(20000);
     Blank(12296);int r=Api<Find>(0xeee566b2)(session,"darkathena.exe",out profile,buffer);
     if(r==-166){profile=IntPtr.Zero;return;}
     Ok(r);Check(profile!=IntPtr.Zero,"No game profile.");
     Blank(4116);Ok(Api<Set>(0x61cd6fd6)(session,profile,buffer));
     Name=Marshal.PtrToStringUni(IntPtr.Add(buffer,4));
     Check(!String.IsNullOrWhiteSpace(Name)&&Name.IndexOf("global",StringComparison.OrdinalIgnoreCase)<0,"Global profile refused.");
   }
   public bool HasPresentMethod(){
     // NVAPI_DRS_GetSettingNameFromId checks support even without a game override.
     Blank(4096);
     return Api<SettingName>(0xd61cbe6e)(PresentMethod,buffer)==0;
   }
   public int Value(uint key){
     if(profile==IntPtr.Zero)return -1;
     Blank(12320);int r=Api<Read>(0x73bf8338)(session,profile,key,buffer);
     if(r==-160)return -1;Ok(r);
     if(Marshal.ReadInt32(buffer,4108)!=0||Marshal.ReadInt32(buffer,4112)==1)return -1;
     return Marshal.ReadInt32(buffer,8220);
   }
   void SetValue(uint key,int value){
     Closed();
     if(key==PresentMethod){
       Check(HasPresentMethod(),"This NVIDIA driver does not expose a present method. Refresh Display.");
       Check(value==-1||value==NativePresent||value==AutoPresent||value==LayeredPresent,"Unsupported NVIDIA present method.");
     }
     if(profile==IntPtr.Zero){
       if(value<0)return;
       Blank(4116);NameAt(4,"Riddick Launcher - DarkAthena.exe");
       Ok(Api<Profile>(0xcc176068)(session,buffer,out profile));Check(profile!=IntPtr.Zero,"No game profile.");
       Blank(12296);NameAt(8,"darkathena.exe");Ok(Api<Set>(0x4347a9de)(session,profile,buffer));
     }
     if(value<0)Ok(Api<Reset>(0x53f0381e)(session,profile,key));
     else{
       Blank(12320);Marshal.WriteInt32(buffer,4100,(int)key);Marshal.WriteInt32(buffer,8220,value);
       Ok(Api<Set>(0x577dd202)(session,profile,buffer));
     }
   }
   public void Apply(Dictionary<uint,int> changes){
     foreach(var item in changes)SetValue(item.Key,item.Value);
     Ok(Api<Session>(0xfcbc7e14)(session));
   }
   public void Dispose(){if(buffer!=IntPtr.Zero)Marshal.FreeHGlobal(buffer);if(session!=IntPtr.Zero)Api<Session>(0xdad9cff8)(session);}
 }
 // Stage driver edits until Save or Play, like the video settings.
 static readonly Dictionary<uint,int> driverBefore=new Dictionary<uint,int>();
 static readonly Dictionary<uint,int> driverEdits=new Dictionary<uint,int>();
 static void ClearDriverEdits(){driverBefore.Clear();driverEdits.Clear();}
 static int DriverValue(uint key,int current){
   int pending;return driverEdits.TryGetValue(key,out pending)?pending:current;
 }
 static void StageDriver(uint key,int current,int value){
   if(current==value){driverEdits.Remove(key);driverBefore.Remove(key);return;}
   driverBefore[key]=current;driverEdits[key]=value;
 }
 static bool ReadDriver(out int fps,out int threaded,out int? present){
   fps=threaded=-1;present=null;
   try{using(var n=new Nv()){
     n.Open();fps=n.Value(Nv.Fps);threaded=n.Value(Nv.Threaded);
     try{if(n.HasPresentMethod())present=n.Value(Nv.PresentMethod);}
     catch(IOException){present=null;} // Keep independent profile controls usable on older drivers.
     return true;
   }}catch(Exception){return false;}
 }
 static void WriteDriver(Dictionary<uint,int> expected,Dictionary<uint,int> changes){
   if(changes.Count==0)return;
   using(var n=new Nv()){
     n.Open();
     foreach(var old in expected)Check(n.Value(old.Key)==old.Value,"NVIDIA settings changed. Refresh Display and select the settings again.");
     n.Apply(changes);
   }
   using(var check=new Nv()){
     check.Open();
     foreach(var item in changes)Check(check.Value(item.Key)==item.Value,"Cannot verify NVIDIA changes. Check the Riddick profile before playing.");
   }
 }
 static void DriverPick(uint key,string title,string hint,int[] values,string[] labels,int current){
   int value=DriverValue(key,current),i=Array.IndexOf(values,value);
   string label=i<0?"Custom ("+value+")":labels[i];
   if(value!=current){
     int old=Array.IndexOf(values,current);
     hint="Pending / Saved value is "+(old<0?current.ToString():labels[old])+". "+hint;
   }
   RiskRow(title,hint,Drop(label,labels,j=>StageDriver(key,current,values[j])));
 }
 static void DriverPanel(int fps,int threaded,int? present){
   Section("NVIDIA GAME PROFILE");
   const string title="Vulkan / OpenGL present method";
   if(present.HasValue){
     DriverPick(Nv.PresentMethod,title,"The general preset uses Driver default. Layered DXGI may cause stutter.",
       new[]{-1,Nv.AutoPresent,Nv.NativePresent,Nv.LayeredPresent},new[]{"Driver default","Auto","Prefer native","Layered DXGI"},present.Value);
   }else{
     var unavailable=Btn("Unavailable",()=>{});unavailable.IsEnabled=false;
     Row(title,"This NVIDIA driver did not report a supported presentation setting.",unavailable);
   }
   var rates=new[]{-1,0,30,40,45,50,60,72,75,90,100,120,144,162,165,175,180,200,240,330,360}
     .Concat(new[]{fps,DriverValue(Nv.Fps,fps)}.Where(v=>v>0&&v<=1023)).Distinct().OrderBy(v=>v).ToArray();
   DriverPick(Nv.Fps,"Frame rate limit","Try 60 FPS for audio dropouts. Higher rates can affect gravity in the Gravity Generator section.",
     rates,rates.Select(x=>x==-1?"Driver default":x==0?"Off / no cap":x+" FPS").ToArray(),fps);
   DriverPick(Nv.Threaded,"Threaded optimization","Keep Driver default. Off had more long frames in the 5K2K test.",
     new[]{-1,0,1,2},new[]{"Driver default","Auto","On","Off"},threaded);
   Note("Save or Play applies changes to Riddick only. Driver default removes a game override. Driver settings stay on this PC and are outside save backups. Use one FPS limiter.");
   if(driverEdits.Count!=0)Row("Pending NVIDIA changes","Keep the settings currently stored in the driver.",Btn("Discard changes",()=>{ClearDriverEdits();Render(false);}));
 }
}
