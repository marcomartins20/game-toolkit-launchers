using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
partial class R {
 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int id,ref int v,int len);
 static DispatcherTimer timer;
 static bool solid;
 static void StartGame(){
   Check(File.Exists(exe)&&known.Keys.All(n=>File.Exists(Path.Combine(bin,n))),"Engine files are missing. Review System check.");
   Check(Directory.Exists(At("Content"))&&Directory.Exists(At("Content_Eng")),"English game content is missing.");
   Closed();Recover();Save(true);
   try{
     Attach();BeginCubeDesktop();
     var path=options.Get("Short","1")=="1"?Path.Combine(shortPath.link,@"System\Win32_x86\DarkAthena.exe"):exe;
     var info=new ProcessStartInfo(path){WorkingDirectory=Path.GetDirectoryName(path),UseShellExecute=false};
     string mode=(options.Get("XP")=="1"?"WINXPSP3 ":"")+(options.Get("DPI","1")=="1"?"HIGHDPIAWARE":"");
     if(mode.Length>0)info.EnvironmentVariables["__COMPAT_LAYER"]=mode.Trim();
     solid=false;lastWindow=IntPtr.Zero;retryFit=nextFit=DateTime.MinValue;WindowStateInfo="";
     running=Process.Start(info);
     win.IsEnabled=false;win.WindowState=WindowState.Minimized;
   }catch{if(running==null)Recover();throw;}
 }
 static void EndGame(){
   Release();int code=running.ExitCode;running.Dispose();running=null;
   win.IsEnabled=true;win.WindowState=WindowState.Normal;
   Recover();Load();Render();
   status.Text=solid?"Solidshield stopped startup. See System check.":code==0?"Session ended   •   Local saves retained":"Game exit "+code+"   •   See System check";
 }
 static void Build(){
   Styles();
   win=new Window{Title="The Chronicles of Riddick Toolkit Launcher by SkyforgerPT",Width=Math.Min(1136,SystemParameters.WorkArea.Width),Height=Math.Min(818,SystemParameters.WorkArea.Height),MinWidth=860,MinHeight=590,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=B(bg),FontFamily=new FontFamily("Segoe UI Variable Text, Segoe UI"),UseLayoutRounding=true};
   win.SourceInitialized+=(s,e)=>{int darkMode=1,round=2;IntPtr h=new WindowInteropHelper(win).Handle;DwmSetWindowAttribute(h,20,ref darkMode,4);DwmSetWindowAttribute(h,33,ref round,4);};
   try{using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location)){win.Icon=Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,BitmapSizeOptions.FromEmptyOptions());}}catch{}
   shell=GridOf(226,0);shell.Background=B(bg);win.Content=shell;
   var rail=new DockPanel{Margin=new Thickness(13,0,13,16)};
   Put(shell,Box(rail,"#17181D",0),0);
   var brand=new StackPanel{Margin=new Thickness(13,25,0,24)};
   var brandRow=GridOf(38,0);
   var shape=new System.Windows.Shapes.Path{Data=Geometry.Parse("M1,29 L12,3 18,3 7,29 Z M11,29 L22,3 28,3 17,29 Z M21,29 L28,13 31,20 27,29 Z"),Fill=B(amber)};
   Put(brandRow,shape,0);Put(brandRow,T("R I D D I C K",20,text,true),1);brand.Children.Add(brandRow);
   var version=T("TOOLKIT LAUNCHER "+releaseName,10.5,dim,true);version.Margin=new Thickness(1,8,0,0);brand.Children.Add(version);
   DockPanel.SetDock(brand,Dock.Top);rail.Children.Add(brand);
   var bottom=new StackPanel{Margin=new Thickness(12,10,5,0)};
   foot=T("",12,dim);bottom.Children.Add(foot);var author=T("By SkyforgerPT",13,amber,true);author.Margin=new Thickness(0,7,0,0);bottom.Children.Add(author);
   DockPanel.SetDock(bottom,Dock.Bottom);rail.Children.Add(bottom);
   nav=new StackPanel();rail.Children.Add(new ScrollViewer{Content=nav,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
   var body=new DockPanel();Put(shell,body,1);
   var bar=GridOf(0,-1,-1,-1);bar.Margin=new Thickness(23,12,22,12);
   status=T("",12.5,dim,true);Put(bar,status,0);
   Put(bar,Btn("Reload",()=>{if(!Dirty||Ask("Discard unsaved settings?")){Load();Scan();Render();}},"Transparent",dim),1);
   apply=Btn("Save",()=>{Save(false);Render(false);status.Text="Settings saved   •   Backup created";});apply.Width=83;Put(bar,apply,2);
   play=Btn("▶   Play game",StartGame,amber,dark);play.Width=152;play.FontSize=15;play.Height=42;Put(bar,play,3);
   var dock=Box(bar,panel,0);DockPanel.SetDock(dock,Dock.Bottom);body.Children.Add(dock);
   rows=new StackPanel{Margin=new Thickness(28,24,28,25)};
   scroll=new ScrollViewer{Content=rows,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};body.Children.Add(scroll);
   win.Closing+=(s,e)=>{if(running!=null||Dirty&&!Ask("Discard unsaved settings?"))e.Cancel=true;};
   win.Closed+=(s,e)=>{if(timer!=null)timer.Stop();Release();pad.Close();Pad.Quit();};
   Scan();Render();
 }
 static string RefreshTitle(){try{running.Refresh();return running.MainWindowTitle;}catch{return "";}}
 static DateTime nextFit;
 static void Tick(){
   if(running!=null){
     if(running.HasExited){
       if(Process.GetProcessesByName("DarkAthena").Length==0)Try(()=>{try{EndGame();}finally{ResumeUI();}});
       return;
     }
     if(DateTime.UtcNow>=nextFit){nextFit=DateTime.UtcNow.AddMilliseconds(600);
       try{FitWindow(running);}catch{}
       if(lastWindow==IntPtr.Zero&&!solid&&RefreshTitle().StartsWith("Solidshield",StringComparison.OrdinalIgnoreCase))solid=true;
     }
   }
   bool bridge=running!=null&&options.Get("Bridge")=="1";
   if(running==null||bridge)Poll();
   int speed=bridge?12:running==null&&page==5?50:450;
   if(timer.Interval.TotalMilliseconds!=speed)timer.Interval=TimeSpan.FromMilliseconds(speed);
 }
 [STAThread]static void Main(){
   bool first;
   using(var guard=new Mutex(true,@"Local\SkyforgerPT.Riddick.Launcher",out first)){
     if(!first){MessageBox.Show("Riddick Launcher is already open.");return;}
     try{
       var app=new Application();
       root=root.TrimEnd('\\');Check(File.Exists(exe),"Place Riddick Toolkit Launcher.exe next to the System and Content folders of the 2009 game.");
       InitPaths();Load();Build();
       if(!File.Exists(env)&&(Directory.Exists(roam.link)||Directory.Exists(local.link))&&Ask("Import missing Windows saves and settings into this portable copy? Existing portable files take priority.")){ImportHost();Render();}
       timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(400)};timer.Tick+=(s,e)=>Tick();timer.Start();NativeStart();win.Closed+=(sender,args2)=>ExitUI();app.Run(win);
     }catch(Exception e){if(Environment.GetEnvironmentVariable("SKYFORGER_UI_TEST")=="1")File.WriteAllText("lab.log",e.ToString());else MessageBox.Show(e.Message,"Riddick Launcher");}
   }
 }
}

