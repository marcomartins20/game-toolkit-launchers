using System;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Linq;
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
   public const uint Fps=0x10835002,Threaded=0x20C1221E;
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
   public int Value(uint key){
     if(profile==IntPtr.Zero)return -1;
     Blank(12320);int r=Api<Read>(0x73bf8338)(session,profile,key,buffer);
     if(r==-160)return -1;Ok(r);
     if(Marshal.ReadInt32(buffer,4108)!=0||Marshal.ReadInt32(buffer,4112)==1)return -1;
     return Marshal.ReadInt32(buffer,8220);
   }
   public void Apply(uint key,int value){
     Closed();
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
     Ok(Api<Session>(0xfcbc7e14)(session));
   }
   public void Dispose(){if(buffer!=IntPtr.Zero)Marshal.FreeHGlobal(buffer);if(session!=IntPtr.Zero)Api<Session>(0xdad9cff8)(session);}
 }
 static void DriverPick(uint key,string title,int[] values,string[] labels,int current){
   int i=Array.IndexOf(values,current);
   Row(title,key==Nv.Fps?"Saved immediately in the NVIDIA game profile across presets. If audio crackles, try 60 FPS. Driver default removes the override.":"NVIDIA game profile   •   applies immediately",Drop(i<0?"Custom ("+current+")":labels[i],labels,j=>{
     if(values[j]==current)return;
     using(var n=new Nv()){
       n.Open();Check(n.Value(key)==current,"Driver settings changed. Reload first.");
       if(Ask("Set "+title+" to "+labels[j]+" for the NVIDIA profile "+n.Name+"?\nThis driver setting stays on this PC."))n.Apply(key,values[j]);
     }
   }));
 }
 static void DriverPanel(){
   try{
     using(var n=new Nv()){
       n.Open();var rates=new[]{-1,0,30,40,45,50,60,72,75,90,100,120,144,162,165,175,180,200,240,330,360};
       DriverPick(Nv.Fps,"Frame rate limit",rates,rates.Select(x=>x==-1?"Driver default":x==0?"Native / uncapped":x+" FPS").ToArray(),n.Value(Nv.Fps));
       DriverPick(Nv.Threaded,"Threaded optimization",new[]{-1,0,1,2},new[]{"Driver default","Auto","On","Off"},n.Value(Nv.Threaded));
     }
   }catch(Exception){Note("NVIDIA profile controls unavailable. Use VSync or a per-game cap in your GPU control panel.");}
 }
}
