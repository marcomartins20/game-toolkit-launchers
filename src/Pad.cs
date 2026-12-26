using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Linq;
using System.Reflection;
using System.Text;
class Pad {
 const string dll="SDL3.dll";
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)] static extern IntPtr LoadLibraryEx(string path,IntPtr file,uint flags);
 [DllImport(dll)] static extern byte SDL_Init(uint flags);
 [DllImport(dll)] static extern void SDL_PumpEvents();
 [DllImport(dll)] static extern void SDL_FlushEvents(uint a,uint b);
 [DllImport(dll)] static extern IntPtr SDL_GetJoysticks(out int count);
 [DllImport(dll)] static extern void SDL_free(IntPtr ptr);
 [DllImport(dll)] static extern IntPtr SDL_GetJoystickNameForID(int id);
 [DllImport(dll)] static extern ushort SDL_GetJoystickVendorForID(int id);
 [DllImport(dll)] static extern ushort SDL_GetJoystickProductForID(int id);
 [DllImport(dll)] static extern byte SDL_IsGamepad(int id);
 [DllImport(dll)] static extern IntPtr SDL_OpenGamepad(int id);
 [DllImport(dll)] static extern void SDL_CloseGamepad(IntPtr p);
 [DllImport(dll)] static extern byte SDL_GetGamepadButton(IntPtr p,int button);
 [DllImport(dll)] static extern short SDL_GetGamepadAxis(IntPtr p,int axis);
 [DllImport(dll)] static extern IntPtr SDL_OpenJoystick(int id);
 [DllImport(dll)] static extern void SDL_CloseJoystick(IntPtr p);
 [DllImport(dll)] static extern byte SDL_GetJoystickButton(IntPtr p,int button);
 [DllImport(dll)] static extern short SDL_GetJoystickAxis(IntPtr p,int axis);
 [DllImport(dll)] static extern byte SDL_GetJoystickHat(IntPtr p,int hat);
 [DllImport(dll)] static extern int SDL_GetNumJoystickButtons(IntPtr p);
 [DllImport(dll)] static extern int SDL_GetNumJoystickAxes(IntPtr p);
 [DllImport(dll)] static extern byte SDL_SetHint(string key,string val);
 [DllImport(dll)] static extern void SDL_Quit();
 static bool initialized;
 public static void Init(){
 if(initialized)return;
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Pariah-Ultrawide","SDL-3.4.22");
 Directory.CreateDirectory(folder);
 foreach(var file in new[]{dll,"SDL-LICENSE.txt"}){
 var path=Path.Combine(folder,file);
 using(var src=Assembly.GetExecutingAssembly().GetManifestResourceStream(file))
 using(var buffer=new MemoryStream()){
 src.CopyTo(buffer);var bytes=buffer.ToArray();
 if(!File.Exists(path))File.WriteAllBytes(path,bytes);
 if(!File.ReadAllBytes(path).SequenceEqual(bytes))throw new IOException("Unexpected SDL file. Remove "+path+" and try again.");
 }}
 if(LoadLibraryEx(Path.Combine(folder,dll),IntPtr.Zero,0x900)==IntPtr.Zero)throw new IOException("Unable to load SDL3.");
 
 SDL_SetHint("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS","1");
 if(SDL_Init(0x2000)==0)throw new Exception("SDL could not start the controller service.");initialized=true;
 }
 public static int[] List(){
 SDL_PumpEvents();SDL_FlushEvents(0,65535);
 int n;var p=SDL_GetJoysticks(out n);if(p==IntPtr.Zero)return new int[0];
 var ids=new int[n];Marshal.Copy(p,ids,0,n);SDL_free(p);return ids;
 }
 public static string Name(int id){
 var p=SDL_GetJoystickNameForID(id);if(p==IntPtr.Zero)return "Unknown device";
 int n=0;while(Marshal.ReadByte(p,n)!=0)n++;
 var b=new byte[n];Marshal.Copy(p,b,0,n);return Encoding.UTF8.GetString(b);
 }
 public static string Describe(int id){return Name(id)+" "+SDL_GetJoystickVendorForID(id).ToString("X4")+":"+SDL_GetJoystickProductForID(id).ToString("X4")+" mapped="+SDL_IsGamepad(id);}

 [DllImport(dll)] static extern byte SDL_GamepadHasButton(IntPtr p,int button);
 [DllImport(dll)] static extern byte SDL_GamepadConnected(IntPtr p);
 [DllImport(dll)] static extern byte SDL_JoystickConnected(IntPtr p);
 public int id;
 public bool mapped;
 IntPtr handle;
 public string name;
 public bool[] buttons=new bool[32];
 public double[] axes=new double[8];
 public int paddles;
 public int hat;
 public bool connected {get{return handle!=IntPtr.Zero&&(mapped?SDL_GamepadConnected(handle):SDL_JoystickConnected(handle))!=0;}}
 public void Open(int device){
 Close();id=device;name=Name(id);mapped=SDL_IsGamepad(id)!=0;
 handle=mapped?SDL_OpenGamepad(id):SDL_OpenJoystick(id);
 if(handle==IntPtr.Zero)throw new IOException("Cannot open "+name);
 paddles=0;if(mapped)for(int j=16;j<=19;j++)paddles+=SDL_GamepadHasButton(handle,j);
 }
 public void Close(){if(handle!=IntPtr.Zero){if(mapped)SDL_CloseGamepad(handle);else SDL_CloseJoystick(handle);}handle=IntPtr.Zero;id=0;}
 public static void Quit(){if(initialized)SDL_Quit();initialized=false;}
 public void Poll(){
 SDL_PumpEvents();SDL_FlushEvents(0,65535);
 if(!connected)throw new IOException("Controller disconnected");
 int n=mapped?26:SDL_GetNumJoystickButtons(handle),m=mapped?6:SDL_GetNumJoystickAxes(handle);
 for(int j=0;j<buttons.Length;j++)buttons[j]=j<n&&(mapped?SDL_GetGamepadButton(handle,j):SDL_GetJoystickButton(handle,j))!=0;
 for(int j=0;j<axes.Length;j++)axes[j]=j<m?(mapped?SDL_GetGamepadAxis(handle,j):SDL_GetJoystickAxis(handle,j))/32768.0:0;
 hat=mapped?0:SDL_GetJoystickHat(handle,0);
 }
}