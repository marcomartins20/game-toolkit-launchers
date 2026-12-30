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
 [DllImport("user32.dll")]static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
 static IntPtr lastWindow;
 static DateTime retryFit;
 static int fitCount;
 static void FitWindow(Process proc){
   if(options.Get("Window")=="1"||proc.HasExited||DateTime.UtcNow<retryFit)return;
   proc.Refresh();IntPtr w=proc.MainWindowHandle;int owner;
   if(w==IntPtr.Zero||w!=GetForegroundWindow()||IsIconic(w)||GetWindowThreadProcessId(w,out owner)==0||owner!=proc.Id||proc.MainWindowTitle.IndexOf("Riddick",StringComparison.OrdinalIgnoreCase)<0)return;
   if(lastWindow!=w){lastWindow=w;fitCount=0;}
   var previous=SetThreadDpiAwarenessContext(new IntPtr(-4));
   if(previous==IntPtr.Zero)return;
   try{
   var m=Screen(-1);Rect32 r;if(m==null||!GetWindowRect(w,out r)||r.right-r.left<600)return;
   int style=GetWindowLong(w,-16);
   bool framed=(style&0x00C00000)!=0;
   if(!Desktop){
     if(framed||options.Get("KeepMode","1")!="1")return;
     var a=Mode();
     if(m[0]!=int.Parse(a[0])||m[1]!=int.Parse(a[1]))return;
   }
   if(!framed&&r.left==0&&r.top==0&&r.right==m[0]&&r.bottom==m[1]){
     fitCount=0;return;
   }
   if(fitCount++>=3)return;
   retryFit=DateTime.UtcNow.AddSeconds(2);
   if(framed)SetWindowLong(w,-16,(style&~0x00CF0000)|unchecked((int)0x80000000));
   if(!SetWindowPos(w,IntPtr.Zero,0,0,m[0],m[1],framed?0x34u:0x14u)){
     if(framed)SetWindowLong(w,-16,style);
     return;
   }
   WindowStateInfo="Adjusted to "+m[0]+" x "+m[1];
   }finally{SetThreadDpiAwarenessContext(previous);}
 }
}
