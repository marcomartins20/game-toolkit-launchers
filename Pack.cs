using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
class Pack {
 static string Hash(string f){using(var s=File.OpenRead(f))return BitConverter.ToString(SHA256.Create().ComputeHash(s)).Replace("-","");}
 static void Main(){
 int i=0;
 using(var m=new StreamWriter("assets.cs")){
 m.WriteLine("partial class Launcher { static string[][] assets={");
 foreach(string f in new[]{@"Driver.exe",@"Install\san_francisco.dngc",@"media\ScriptsLuaScripts.fchunk",@"media\SfxMisc.fchunk","d3d9.dll","DX9Settings.ini",@"shaderoverride\PixelShaders\CBD12B2F.txt",@"shaderoverride\PixelShaders\CCDC84BE.txt"}){
 string p=@"inputs\"+f;bool diff=i<4;
 m.WriteLine("new[]{@\""+f+"\",\""+Hash(p)+"\",\""+(diff?Hash(p+".bak"):"")+"\",\""+new FileInfo(p).Length+"\",\""+(diff?new FileInfo(p+".bak").Length:0)+"\"},");
 using(var a=File.OpenRead(p))using(var b=diff?File.OpenRead(p+".bak"):Stream.Null)
 using(var z=new GZipStream(File.Create("asset"+i),CompressionMode.Compress)){
 byte[] x=new byte[65536],y=new byte[x.Length];int u,v;
 while(true){Array.Clear(x,0,x.Length);Array.Clear(y,0,y.Length);u=a.Read(x,0,x.Length);v=b.Read(y,0,y.Length);if(u+v==0)break;
 for(int k=0;k<v;k++)x[k]^=y[k];z.Write(x,0,Math.Max(u,v));}}
 Console.WriteLine(f+" "+new FileInfo("asset"+i).Length);i++;}
 m.WriteLine("};}");}}
}

