using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
partial class R {
 [StructLayout(LayoutKind.Sequential)]struct Rect32{public int left,top,right,bottom;}
 [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr w,int n);
 [DllImport("user32.dll")]static extern int SetWindowLong(IntPtr w,int n,int value);
 [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr w,IntPtr after,int x,int y,int width,int height,uint flags);
 [DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr w,out Rect32 rect);
 [DllImport("user32.dll")]static extern bool IsIconic(IntPtr w);
 static bool Desktop{get{return options.Get("Window","0")!="0";}}
 static string WindowStateInfo="";
 static IntPtr lastWindow;
 static void FitWindow(Process proc){
   if(!Desktop||proc.HasExited)return;
   proc.Refresh();IntPtr w=proc.MainWindowHandle;int owner;
   if(w==IntPtr.Zero||w==lastWindow||IsIconic(w)||GetWindowThreadProcessId(w,out owner)==0||owner!=proc.Id||proc.MainWindowTitle.IndexOf("Riddick",StringComparison.OrdinalIgnoreCase)<0)return;
   var m=Screen(-1);Rect32 r;if(m==null||!GetWindowRect(w,out r)||r.right-r.left<600)return;
   int style=GetWindowLong(w,-16);
   if((style&0x00C00000)==0){WindowStateInfo="No window frame detected";return;}
   if(options.Get("Window")=="2"){
     SetWindowLong(w,-16,(style&~0x00CF0000)|unchecked((int)0x80000000));
     if(!SetWindowPos(w,IntPtr.Zero,0,0,m[0],m[1],0x34)){SetWindowLong(w,-16,style);return;}
   }
   GetWindowRect(w,out r);
   WindowStateInfo=(options.Get("Window")=="2"?"Borderless":"Windowed")+" "+(r.right-r.left)+" x "+(r.bottom-r.top);
   lastWindow=w;
 }
}
