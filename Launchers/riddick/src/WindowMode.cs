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
 [StructLayout(LayoutKind.Sequential)]struct Point32{public int x,y;}
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr w,out Rect32 rect);
 [DllImport("user32.dll")]static extern bool ClientToScreen(IntPtr w,ref Point32 point);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetWindowText(IntPtr w,System.Text.StringBuilder text,int count);
 static int fitCount;
 static string lastGeometry="";
 static void RecordGeometry(string value){
   if(lastGeometry==value)return;
   lastGeometry=value;
   try{Write(System.IO.Path.Combine(data,"Display.log"),System.Text.Encoding.UTF8.GetBytes(DateTime.Now.ToString("s")+" "+value));}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
 }
 static void FitWindow(Process proc){
   if(options.Get("Window")=="1"||proc.HasExited||DateTime.UtcNow<retryFit)return;
   IntPtr w=GetForegroundWindow();int owner;
   if(w==IntPtr.Zero||IsIconic(w)||GetWindowThreadProcessId(w,out owner)==0||owner!=proc.Id)return;
   var caption=new System.Text.StringBuilder(256);
   if(GetWindowText(w,caption,caption.Capacity)==0||caption.ToString().IndexOf("Riddick",StringComparison.OrdinalIgnoreCase)<0)return;
   FitGameWindow(w);
 }
 static void FitGameWindow(IntPtr w){
   if(lastWindow!=w){lastWindow=w;fitCount=0;lastGeometry="";}
   var previous=SetThreadDpiAwarenessContext(new IntPtr(-4));
   if(previous==IntPtr.Zero)return;
   try{
   var m=Screen(-1);Rect32 r;if(m==null||!GetWindowRect(w,out r)||r.right-r.left<600)return;
   int style=GetWindowLong(w,-16);
   int ext=GetWindowLong(w,-20);
   bool framed=(style&0x00CF0000)!=0;
   Rect32 c;var pt=new Point32();
   if(!GetClientRect(w,out c)||!ClientToScreen(w,ref pt))return;
   var detail="client "+c.right+"x"+c.bottom+" at "+pt.x+","+pt.y+" style "+style.ToString("X")+" target "+m[0]+"x"+m[1];
   if(!Desktop){
     if(framed||options.Get("KeepMode","1")!="1")return;
     var a=Mode();
     if(m[0]!=int.Parse(a[0])||m[1]!=int.Parse(a[1]))return;
   }
   const int edges=0x20301;
   if(!framed&&pt.x==0&&pt.y==0&&c.right==m[0]&&c.bottom==m[1]){
     fitCount=0;RecordGeometry("Matched "+detail);return;
   }
   if(cubeSession&&framed){RecordGeometry("Waiting for CUbe "+detail);return;}
   if(fitCount>=(cubeSession?1:4)){WindowStateInfo="Window size mismatch: "+c.right+" x "+c.bottom;RecordGeometry("Unresolved "+detail);return;}
   fitCount++;
   retryFit=DateTime.UtcNow.AddMilliseconds(1200);
   if(Desktop){
     SetWindowLong(w,-16,(style&~0x01CF0000)|unchecked((int)0x80000000));
     if((ext&edges)!=0)SetWindowLong(w,-20,ext&~edges);
   }
   // Ignore the game's suggested work area while applying the full monitor rectangle.
   if(!SetWindowPos(w,IntPtr.Zero,0,0,m[0],m[1],Desktop?0x434u:0x14u)){
     if(Desktop){SetWindowLong(w,-16,style);SetWindowLong(w,-20,ext);}
     RecordGeometry("Failed "+detail);return;
   }
   WindowStateInfo="Adjusted to "+m[0]+" x "+m[1];
   RecordGeometry("Attempt "+fitCount+" "+detail);
   }finally{SetThreadDpiAwarenessContext(previous);}
 }
}
