using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
class Artwork {
 [DllImport("binkw32.dll",EntryPoint="_BinkOpen@8")]static extern IntPtr Open(string path,uint flags);
 [DllImport("binkw32.dll",EntryPoint="_BinkGoto@12")]static extern void Seek(IntPtr b,int frame,uint flags);
 [DllImport("binkw32.dll",EntryPoint="_BinkDoFrame@4")]static extern int Decode(IntPtr b);
 [DllImport("binkw32.dll",EntryPoint="_BinkCopyToBuffer@28")]static extern int Copy(IntPtr b,IntPtr data,int pitch,int height,int x,int y,uint flags);
 [DllImport("binkw32.dll",EntryPoint="_BinkClose@4")]static extern void Close(IntPtr b);
 public static Bitmap Frame(string file,int frame){
 IntPtr b=Open(file,0);if(b==IntPtr.Zero)return null;
 try{int w=Marshal.ReadInt32(b),h=Marshal.ReadInt32(b,4);
 if(w!=512||h!=480||frame>Marshal.ReadInt32(b,8))return null;
 Seek(b,frame,0);Decode(b);
 var bitmap=new Bitmap(w,h,PixelFormat.Format32bppRgb);
 var data=bitmap.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,bitmap.PixelFormat);
 try{Copy(b,data.Scan0,data.Stride,h,0,0,3);}finally{bitmap.UnlockBits(data);}
 return bitmap;
 }finally{Close(b);}}
}