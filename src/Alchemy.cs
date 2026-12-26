using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Win32;

partial class Ultrawide {
    const string creativeUrl="https://support.creative.com/downloads/download.aspx?nDownloadId=13175";
    const string installer="ALMY_PCW8APP_LB_1_45_01";
    static DateTime downloadStarted, nextCheck;
    static string audioStatus="";
    static bool setupRunning;
    static string InstalledAlchemy(){
        foreach(string baseDir in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)}){
            if(String.IsNullOrEmpty(baseDir))continue;
            string file=Path.Combine(baseDir,"Creative","ALchemy","ALchemy.exe");
            if(File.Exists(file))return "Installed";
        }
        foreach(var hive in new[]{RegistryHive.LocalMachine,RegistryHive.CurrentUser})
        foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64}){
            try{
                using(var reg=RegistryKey.OpenBaseKey(hive,view))
                using(var list=reg.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")){
                    if(list==null)continue;
                    foreach(string name in list.GetSubKeyNames()){
                        using(var key=list.OpenSubKey(name)){
                            if(key==null)continue;
                            string title=key.GetValue("DisplayName","") as string;
                            if(title!=null&&title.StartsWith("Creative ALchemy",StringComparison.OrdinalIgnoreCase))
                                return "Installed  "+Convert.ToString(key.GetValue("DisplayVersion",""));
                        }
                    }
                }
            }catch(System.Security.SecurityException){}catch(UnauthorizedAccessException){}catch(IOException){}
        }
        return "Not detected";
    }
    static string GameAlchemy(){
        string path=FileAt("dsound.dll");
        if(!File.Exists(path))return "Not detected";
        try{
            var info=FileVersionInfo.GetVersionInfo(path);
            if((info.ProductName??"").IndexOf("Creative ALchemy",StringComparison.OrdinalIgnoreCase)>=0)
                return "Detected  "+(info.FileVersion??"").Replace(", ",".");
        }catch(IOException){}catch(UnauthorizedAccessException){}
        return "Different dsound.dll";
    }
    [DllImport("shell32.dll")] static extern int SHGetKnownFolderPath(ref Guid id,uint flags,IntPtr token,out IntPtr path);
    static string DownloadsFolder(){
        var id=new Guid("374DE290-123F-4565-9164-39C4925E467B");
        IntPtr ptr;
        if(SHGetKnownFolderPath(ref id,0,IntPtr.Zero,out ptr)!=0)return null;
        try{return Marshal.PtrToStringUni(ptr);}finally{Marshal.FreeCoTaskMem(ptr);}
    }
    static string RecentInstaller(string folder,DateTime since){
        if(!Directory.Exists(folder))return null;
        return Directory.EnumerateFiles(folder,installer+"*.exe")
            .Where(s=>System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(s),"^"+installer+@"( \(\d+\))?\.exe$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                &&(File.GetCreationTimeUtc(s)>=since||File.GetLastWriteTimeUtc(s)>=since))
            .OrderByDescending(s=>File.GetLastWriteTimeUtc(s)).FirstOrDefault();
    }
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct TrustFile {public uint size; public string path; public IntPtr handle,subject;}
    [StructLayout(LayoutKind.Sequential)]
    struct TrustData {
        public uint size;public IntPtr policy,sip;public uint ui,revoke,choice;
        public IntPtr file;public uint action;public IntPtr state,url;public uint flags,context;public IntPtr settings;
    }
    [DllImport("wintrust.dll",ExactSpelling=true)] static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref TrustData data);
    static string VerifyCreative(string path){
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
                if(simple!="creative technology ltd"&&simple!="creative labs inc"&&simple!="creative technology limited")
                    throw new IOException("Unexpected publisher. Setup was cancelled.");
                return publisher;
            }
        }finally{Marshal.DestroyStructure(data.file,typeof(TrustFile));Marshal.FreeHGlobal(data.file);}
    }
    static void RunAlchemy(string file){
        ClosedGame();
        downloadStarted=DateTime.MinValue;
        if(!System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(file),"^"+installer+@"( \(\d+\))?\.exe$",System.Text.RegularExpressions.RegexOptions.IgnoreCase))throw new IOException("Choose the official "+installer+".exe installer.");
        CheckPath(file);
        using(var locked=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read)){
            string publisher=VerifyCreative(file);
            if(!Confirm("Start Creative ALchemy setup for Windows?\n\n"+publisher+"\n"+file+"\n\nThis is a system installation. Your existing Pariah files will be kept."))return;
            ClosedGame();
            var process=new Process{StartInfo=new ProcessStartInfo(file){UseShellExecute=true,WorkingDirectory=Path.GetDirectoryName(file)},EnableRaisingEvents=true};
            process.Exited+=(s,e)=>win.Dispatcher.BeginInvoke(new Action(()=>{
                setupRunning=false;process.Dispose();if(ready&&page==4)Render(false);
            }));
            if(process.Start())setupRunning=true;
        }
    }
    static void AudioCheck(){
        if(!ready||page!=4||running||!win.IsEnabled||!win.IsActive||DateTime.UtcNow<nextCheck)return;
        nextCheck=DateTime.UtcNow.AddSeconds(3);
        if(downloadStarted==DateTime.MinValue)return;
        if(DateTime.UtcNow-downloadStarted>TimeSpan.FromMinutes(15)){downloadStarted=DateTime.MinValue;Render(false);return;}
        string path;
        try{path=RecentInstaller(DownloadsFolder(),downloadStarted);}catch(Exception){return;}
        if(path==null)return;
        try{using(File.Open(path,FileMode.Open,FileAccess.Read,FileShare.None)){}}
        catch(IOException){return;}catch(UnauthorizedAccessException){return;}
        Try(()=>RunAlchemy(path));Render(false);
    }
    static void AudioControls(){
        Section("CREATIVE ALCHEMY   /   OPTIONAL");
        audioStatus=InstalledAlchemy();
        var values=Col(0,0);
        Place(values,T("Windows    ·    "+audioStatus,13,muted,true),0);
        Place(values,T("Pariah    ·    "+GameAlchemy(),13,green,true),1);
        rows.Children.Add(Box(values,card,6,12));
        bool waiting=downloadStarted!=DateTime.MinValue;
        var hint=T(setupRunning?"Setup is running. Return here when it finishes.":waiting?"Accept Creative’s terms in your browser. Return here after download or choose the installer.":audioStatus=="Not detected"?"For compatible Creative audio devices. Setup installs ALchemy in Windows.":"Use Creative ALchemy to manage game profiles. Existing game files are preserved.",12,muted);
        hint.TextWrapping=TextWrapping.Wrap;hint.Margin=new Thickness(3,8,2,6);rows.Children.Add(hint);
        var buttons=Col(0,0,110);
        var download=Btn(waiting?"Stop watching Downloads":"Download & install",()=>{
            if(waiting)downloadStarted=DateTime.MinValue;
            else{
                ClosedGame();
                var start=DateTime.UtcNow;
                Process.Start(new ProcessStartInfo(creativeUrl){UseShellExecute=true});
                downloadStarted=start;
            }
            Render(false);
        },gold,ink);
        var select=Btn("Choose installer…",()=>{
            var dialog=new OpenFileDialog{Title="Select Creative ALchemy setup",Filter="Creative ALchemy|"+installer+"*.exe",InitialDirectory=DownloadsFolder()??""};
            if(dialog.ShowDialog(win)==true){try{RunAlchemy(dialog.FileName);}finally{Render(false);}}
        });
        if(audioStatus!="Not detected"||setupRunning){download.IsEnabled=select.IsEnabled=false;download.Opacity=select.Opacity=.4;downloadStarted=DateTime.MinValue;}
        Place(buttons,download,0);Place(buttons,select,1);Place(buttons,Btn("Refresh",()=>Render(false)),2);
        rows.Children.Add(buttons);
    }
}
