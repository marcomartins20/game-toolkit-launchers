using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Windowing;
using Windows.UI;
using Windows.Graphics.Imaging;
using System.Runtime.InteropServices.WindowsRuntime;
namespace Hub;
public record Field(int id,string kind,string text,string[] items,bool enabled,double min,double max,double step,double val);
public record State(string game,string version,string[] pages,int page,bool[] enabled,string status,List<List<Field>> rows,bool busy,string art,string error);
public partial class Home:Window {
 Grid main=new(),bar=new();
 StackPanel left=new(){Spacing=3},content=new(){Spacing=6};
 ScrollViewer view=new(){HorizontalScrollMode=ScrollMode.Disabled,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
 TextBlock title,info,brand,version;
 Button play,save;
 Image image=new(){Stretch=Stretch.UniformToFill};
 SolidColorBrush accent,muted=Brush(255,187,193,201);
 StreamReader input=new(Console.OpenStandardInput(),Encoding.UTF8);
 StreamWriter output=new(Console.OpenStandardOutput(),new UTF8Encoding(false)){AutoFlush=true};
 DispatcherTimer liveTimer=new(){Interval=TimeSpan.FromMilliseconds(250)};bool requesting;State last;bool waiting,quit,painting;string art;int shot;
 static SolidColorBrush Brush(byte a,byte r,byte g,byte b)=>new(Color.FromArgb(a,r,g,b));
 static void Put(Grid g,FrameworkElement c,int col=0,int row=0){Grid.SetColumn(c,col);Grid.SetRow(c,row);g.Children.Add(c);}
 static Grid GridOf(params double[] sizes){var g=new Grid();foreach(var v in sizes)g.ColumnDefinitions.Add(new ColumnDefinition{Width=v<0?GridLength.Auto:v==0?new GridLength(1,GridUnitType.Star):new GridLength(v)});return g;}
 static TextBlock T(string s,double size,Brush color=null,bool bold=false){var t=new TextBlock{Text=Clean(s),FontSize=size,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center,Foreground=color??Brush(255,249,249,251)};if(bold)t.FontWeight=Microsoft.UI.Text.FontWeights.SemiBold;return t;}
 Button Btn(string label,Action action){var b=new Button{Content=Clean(label),Height=36,VerticalAlignment=VerticalAlignment.Center,CornerRadius=new CornerRadius(6),Padding=new Thickness(9,4,9,4)};b.Click+=(_,_)=>action();return b;}
 public Home(){
 Title="SkyforgerPT Launcher";SystemBackdrop=new MicaBackdrop{Kind=Microsoft.UI.Composition.SystemBackdrops.MicaKind.BaseAlt};
 main=GridOf(248,0);main.RequestedTheme=ElementTheme.Dark;
 foreach(int n in new[]{40,0,72})main.RowDefinitions.Add(new RowDefinition{Height=n==0?new GridLength(1,GridUnitType.Star):new GridLength(n)});
 Content=main;ExtendsContentIntoTitleBar=true;
 var header=GridOf(0,-1);header.Background=Brush(1,0,0,0);Grid.SetColumnSpan(header,2);Put(main,header);SetTitleBar(header);
 brand=T("SkyforgerPT",12,muted,true);brand.Margin=new Thickness(23,0,0,0);Put(header,brand);
 var side=new ScrollViewer{Content=left,Margin=new Thickness(12,2,12,4),VerticalScrollBarVisibility=ScrollBarVisibility.Hidden};Put(main,side,0,1);
 var panel=new Grid{CornerRadius=new CornerRadius(12,0,0,12),Background=Brush(94,8,10,14),BorderBrush=Brush(22,255,255,255),BorderThickness=new Thickness(1)};
 panel.RowDefinitions.Add(new RowDefinition{Height=new GridLength(74)});panel.RowDefinitions.Add(new RowDefinition());
 title=T("",27,null,true);title.Margin=new Thickness(25,0,0,0);Put(panel,title);
 view.Content=content;content.Margin=new Thickness(23,0,23,20);Put(panel,view,0,1);Put(main,panel,1,1);
 version=T("",12,muted);version.Margin=new Thickness(24,0,0,0);Put(main,version,0,2);
 bar=GridOf(0,-1,-1,-1);bar.ColumnSpacing=10;bar.Margin=new Thickness(24,0,24,0);
 info=T("Starting…",13,muted);Put(bar,info);Put(bar,Btn("Refresh",()=>{refreshUpdates=onUpdates;Send("refresh");}),1);save=Btn("Save",()=>Send("save"));Put(bar,save,2);
 play=Btn("▶ Play",()=>Send("play"));play.Width=144;play.FontWeight=Microsoft.UI.Text.FontWeights.SemiBold;Put(bar,play,3);Put(main,bar,1,2);
 var area=DisplayArea.GetFromWindowId(AppWindow.Id,DisplayAreaFallback.Primary).WorkArea;
 double scale=GetDpiForWindow(WinRT.Interop.WindowNative.GetWindowHandle(this))/96.0;
 int w=Math.Min(area.Width,(int)(1110*scale)),h=Math.Min(area.Height,(int)(805*scale));
 AppWindow.MoveAndResize(new Windows.Graphics.RectInt32(area.X+(area.Width-w)/2,area.Y+(area.Height-h)/2,w,h));
 AppWindow.TitleBar.ButtonForegroundColor=Color.FromArgb(255,245,245,245);AppWindow.TitleBar.ButtonBackgroundColor=Color.FromArgb(0,0,0,0);
 AppWindow.Changed+=(_,ev)=>{if(ev.DidSizeChange&&AppWindow.Presenter is OverlappedPresenter p&&p.State==OverlappedPresenterState.Restored){var sz=AppWindow.Size;int minW=Math.Min(area.Width,(int)(1030*scale)),minH=Math.Min(area.Height,(int)(660*scale));if(sz.Width<minW||sz.Height<minH)AppWindow.Resize(new Windows.Graphics.SizeInt32(Math.Max(sz.Width,minW),Math.Max(sz.Height,minH)));}};
 AppWindow.Closing+=(_,e)=>{if(!quit){e.Cancel=true;if(!installing&&!waiting&&last?.busy!=true)Send("quit");}};
 liveTimer.Tick+=(_,_)=>{if(last!=null&&!last.busy&&!quit&&!waiting&&!requesting){requesting=true;try{output.WriteLine("live");}catch{liveTimer.Stop();}}};liveTimer.Start();
 main.Loaded+=async(_,_)=>{await Listen();};
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern uint GetDpiForWindow(IntPtr hwnd);

 sealed class StartupLogo(string file,string sha){
   string Held=>file+".toolkit-intro";
   const string setting=@"LauncherUI\ShowStartupLogo.txt";
   static bool Plain(string p){
     for(string s=p;!string.IsNullOrEmpty(s);s=Path.GetDirectoryName(s))
       if((File.GetAttributes(s)&FileAttributes.ReparsePoint)!=0)return false;
     return true;
   }
   bool Match(string f){
     try{if(!File.Exists(f)||!Plain(f))return false;
       using var stream=File.OpenRead(f);
       return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream))==sha;
     }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
   }
   public bool Available=>!File.Exists(Held)&&Match(file);
   public static bool Skip=>!File.Exists(setting);
   public static void Choose(bool skip){
     if(skip==Skip)return;
     if(!Plain("LauncherUI"))throw new IOException("Check LauncherUI folder.");
     if(skip){
       if(!Plain(setting)||File.ReadAllText(setting)!="Show startup logo")throw new IOException("Custom intro settings preserved.");
       File.Delete(setting);
     }else{
       using var writer=new StreamWriter(new FileStream(setting,FileMode.CreateNew,FileAccess.Write));
       writer.Write("Show startup logo");
     }
   }
   public void Hide(){if(Skip&&Available)File.Move(file,Held);}
   public void Restore(){
     if(!File.Exists(Held))return;
     if(File.Exists(file)||!Match(Held))throw new IOException("Check startup logo files. No files replaced.");
     File.Move(Held,file);
   }
 }

 readonly StartupLogo logo=new(@"Cinematics\NTSC\UnrealLogo.bik","48ED89575B55F827B23C6874E29B4F50A59557E5D74241A80FC790653069E036");
 void RestoreLogo(){
   if(!System.Diagnostics.Process.GetProcessesByName("Pariah").Any())logo.Restore();
 }
 void IntroControl(){
   bool ok=logo.Available;
   var sw=new ToggleSwitch{OnContent="",OffContent="",MinWidth=0,Width=48,IsEnabled=ok,IsOn=ok&&StartupLogo.Skip};
   var row=GridOf(0,40,52);var state=T(sw.IsOn?"On":"Off",13,muted,true);
   Put(row,T(ok?"Skip intro / Unreal logo only":"Skip intro / original Unreal logo unavailable",14,null,true));Put(row,state,1);Put(row,sw,2);
   sw.Toggled+=(_,_)=>{try{StartupLogo.Choose(sw.IsOn);}catch(Exception e){info.Text=e.Message;sw.IsOn=StartupLogo.Skip;}state.Text=sw.IsOn?"On":"Off";};
   content.Children.Add(new Border{Child=row,CornerRadius=new CornerRadius(8),Padding=new Thickness(14,8,14,8),Background=Brush(19,250,250,255)});
 }
 void Send(string cmd){
 if(waiting||painting||quit)return;
 if(game==2&&cmd=="play"){try{RestoreLogo();if(!System.Diagnostics.Process.GetProcessesByName("Pariah").Any())logo.Hide();}catch(Exception e){info.Text=e.Message;return;}}waiting=true;output.WriteLine(cmd);bar.IsHitTestVisible=left.IsHitTestVisible=view.IsHitTestVisible=false;
 }
 async Task Listen(){
 try{
 while(true){
 string line=await input.ReadLineAsync();
 if(line==null||line=="exit"){quit=true;Close();return;}
 if(line.StartsWith("@")){
 requesting=false;var arr=line.Split('|',4);
 for(int j=0;j<last.pages.Length;j++){
 var label=last.pages[j];if(label!="Controller"&&label!="Wheel")continue;
 bool available=arr[label=="Controller"?1:2]=="1";
 if(last.enabled[j]!=available){last.enabled[j]=available;var b=(Button)left.Children[j+1];b.IsEnabled=available;b.Opacity=available?1:.43;}
 if(!onUpdates&&label=="Controller"&&last.page==j&&arr.Length>3)info.Text=Clean(arr[3].Length==0?(available?"Controller connected":"Waiting for controller"):Encoding.UTF8.GetString(Convert.FromBase64String(arr[3])));
 }continue;}
 var state=JsonSerializer.Deserialize<State>(line);
 if(state.pages[state.page]=="Dependencies")dependencies=state.rows;
 bool top=state.page!=last?.page||onUpdates!=refreshUpdates;
 onUpdates=refreshUpdates;refreshUpdates=false;
 painting=true;Draw(state,top);last=state;painting=false;waiting=false;
 if(state.error?.Length>0)await new ContentDialog{Title="Launcher",Content=state.error,CloseButtonText="OK",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark}.ShowAsync();
 if(state.busy){await Task.Delay(900);if(!waiting)Send("poll");}
 else if(Environment.GetEnvironmentVariable("SKYFORGER_UI_TEST")=="1")await Capture();
 }
 }catch(Exception e){File.WriteAllText("LauncherUI/error.log",e.ToString());quit=true;Close();}
 }
 async Task Capture(){
 await Task.Delay(730);var b=new RenderTargetBitmap();await b.RenderAsync(main);
 var pixels=await b.GetPixelsAsync();
 using(var stream=File.Create("LauncherUI/page"+(onUpdates?last.pages.Length:last.page)+".png")){
 var enc=await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId,stream.AsRandomAccessStream());
 enc.SetPixelData(BitmapPixelFormat.Bgra8,BitmapAlphaMode.Straight,(uint)b.PixelWidth,(uint)b.PixelHeight,96,96,pixels.ToArray());await enc.FlushAsync();}
 shot++;if(shot==last.pages.Length)OpenUpdates();else Send(shot>last.pages.Length?"quit":"page "+shot);
 }
 void Draw(State s,bool top){
 double y=view.VerticalOffset;bool init=last==null;
 if(init){
 accent=s.game.Contains("Francisco")?Brush(255,255,194,44):s.game.Contains("Parallel")?Brush(255,255,105,82):s.game=="Pariah"?Brush(255,77,217,213):Brush(255,246,165,83);
 var c=accent.Color;
 main.Background=Brush(138,(byte)(c.R/8),(byte)(c.G/8),(byte)(c.B/8));
 foreach(string k in new[]{"AccentFillColorDefaultBrush","AccentFillColorSecondaryBrush","AccentFillColorTertiaryBrush","AccentTextFillColorPrimaryBrush","SliderTrackValueFill","ToggleSwitchFillOn"})main.Resources[k]=accent;
 play.Background=accent;play.Foreground=Brush(255,12,14,17);
 Configure(s.game);Title=s.game+" Toolkit Launcher by SkyforgerPT";try{var exe=Directory.GetFiles(Environment.CurrentDirectory,"* Toolkit Launcher.exe").FirstOrDefault();if(exe!=null)AppWindow.SetIcon(exe);}catch{}brand.Text=Title;version.Text="TOOLKIT LAUNCHER "+current;
 }
 if(art!=s.art){art=s.art;if(!string.IsNullOrEmpty(art)&&File.Exists(art))image.Source=new BitmapImage(new Uri(art));}
 left.Children.Clear();var hero=new Grid{Height=154,CornerRadius=new CornerRadius(10),Margin=new Thickness(0,0,0,12),Background=Brush(90,50,53,60)};
 hero.Children.Add(new Image{Source=image.Source,Stretch=Stretch.UniformToFill});
 hero.Children.Add(new Border{Background=new LinearGradientBrush{StartPoint=new Windows.Foundation.Point(0,0),EndPoint=new Windows.Foundation.Point(0,1),GradientStops={new GradientStop{Color=Color.FromArgb(0,0,0,0)},new GradientStop{Offset=1,Color=Color.FromArgb(248,8,10,15)}}}});
 var logo=T(s.game.Replace("Driver: ","DRIVER\n").Replace("The Chronicles of ",""),23,null,true);logo.VerticalAlignment=VerticalAlignment.Bottom;logo.Margin=new Thickness(14,0,8,13);hero.Children.Add(logo);left.Children.Add(hero);
 for(int i=0;i<s.pages.Length;i++){
 int n=i;bool a=!onUpdates&&i==s.page;
 var b=Btn("",()=>Send("page "+n));b.HorizontalAlignment=HorizontalAlignment.Stretch;b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Padding=new Thickness(0);b.Height=s.pages.Length>9?34:39;b.IsEnabled=s.enabled[i];if(!b.IsEnabled)b.Opacity=.6;b.BorderThickness=new Thickness(0);
 b.Background=a?Brush(27,255,255,255):Brush(0,0,0,0);
 var row=GridOf(4,44,0);
 if(a)Put(row,new Border{CornerRadius=new CornerRadius(2),Background=accent,Height=19});
 Put(row,new FontIcon{Glyph=Icon(s.pages[i]),FontSize=16,Foreground=a?accent:muted},1);
 Put(row,T(s.pages[i],14,a?accent:null,a),2);b.Content=row;left.Children.Add(b);
 }
 var update=Btn("",OpenUpdates);update.HorizontalAlignment=HorizontalAlignment.Stretch;update.HorizontalContentAlignment=HorizontalAlignment.Stretch;update.Padding=new Thickness(0);update.Height=s.pages.Length>9?35:39;update.Background=onUpdates?Brush(27,255,255,255):Brush(0,0,0,0);update.BorderThickness=new Thickness(0);
 var nav=GridOf(4,44,0);if(onUpdates)Put(nav,new Border{Background=accent,Height=19,CornerRadius=new CornerRadius(2)});Put(nav,new FontIcon{Glyph="\uE895",FontSize=16,Foreground=onUpdates?accent:muted},1);Put(nav,T("Updates",14,onUpdates?accent:null,onUpdates),2);update.Content=nav;left.Children.Add(update);
 title.Text=onUpdates?"Updates":s.pages[s.page];info.Text=s.busy?"Game running / Waiting for exit":Clean(s.status);
 if(game==2&&!s.busy)try{RestoreLogo();}catch(Exception e){info.Text=e.Message;}left.IsHitTestVisible=view.IsHitTestVisible=bar.IsHitTestVisible=!s.busy;
 play.IsEnabled=save.IsEnabled=view.IsEnabled=!s.busy;
 content.Children.Clear();if(onUpdates)Updates();else {
 if(title.Text=="Controller"){
 var tip=game<2?"Connect your controller before Play. Use the live input readings to check steering and triggers. Disable duplicate mappings in Steam Input.":game==2?"Select a controller slot, enable Controller fix and press Save. Keep the launcher open during play.":"Select the device, enable Controller fallback and save. Use one remapping tool at a time.";
 content.Children.Add(T(tip,13,muted));}
 if(game==2&&s.page==0)IntroControl();foreach(var row in s.rows)AddRow(row);}
 main.UpdateLayout();view.ChangeView(null,top?0:y,null,true);
 if(top&&new Windows.UI.ViewManagement.UISettings().AnimationsEnabled){
   Move(content,0,10,190);Move(title,0,5,160);
   if(!onUpdates&&last!=null&&left.Children[s.page+1] is Button item&&item.Content is Grid g)
     Move(g.Children[0],0,Math.Sign(last.page-s.page)*19,155);
 }
 }
 static void Move(UIElement element,float x,float y,int ms){
 var v=Microsoft.UI.Xaml.Hosting.ElementCompositionPreview.GetElementVisual(element);
 var comp=v.Compositor;var duration=TimeSpan.FromMilliseconds(ms);
 var easing=comp.CreateCubicBezierEasingFunction(new System.Numerics.Vector2(.16f,1f),new System.Numerics.Vector2(.3f,1f));
 var translation=comp.CreateVector3KeyFrameAnimation();translation.Duration=duration;
 translation.InsertKeyFrame(0,new System.Numerics.Vector3(x,y,0));translation.InsertKeyFrame(1,System.Numerics.Vector3.Zero,easing);
 Microsoft.UI.Xaml.Hosting.ElementCompositionPreview.SetIsTranslationEnabled(element,true);
 v.StartAnimation("Translation",translation);
 var fade=comp.CreateScalarKeyFrameAnimation();fade.Duration=duration;fade.InsertKeyFrame(0,.35f);fade.InsertKeyFrame(1,1,easing);v.StartAnimation("Opacity",fade);
 }
 static string Icon(string s)=>s.Split(' ')[0] switch{"Controller"=>"\uE7FC","System" or "Dependencies"=>"\uE9D9","Overview"=>"\uE80F","Saves" or "Profiles"=>"\uE74E","Mods" or "Components"=>"\uE945","Audio"=>"\uE767","Display" or "Resolutions"=>"\uE7F4","Mouse" or "Wheel" or "Driving"=>"\uE765","Weapons"=>"\uE71E",_=>"\uE790"};
 void AddRow(List<Field> fields){
 if(title.Text=="Dependencies"&&RenderDependency(fields))return;
 if(title.Text=="Audio"&&fields.Any(x=>x.text.StartsWith("Download & install"))&&File.Exists(@"System\dsound.dll"))fields=fields.Select(x=>x.text.StartsWith("Download & install")?x with{text="Installed",enabled=false}:x).ToList();
 var labels=fields.Where(f=>f.kind=="label"&&!string.IsNullOrWhiteSpace(f.text)).ToArray();
 var inputs=fields.Where(f=>f.kind!="label").ToArray();
 if(labels.Length+inputs.Length==0||inputs.Length==0&&labels.Length==1&&labels[0].text==title.Text)return;
 var row=GridOf(0,-1);row.ColumnSpacing=10;
 var words=new StackPanel{Spacing=3,VerticalAlignment=VerticalAlignment.Center};
 foreach(var f in labels)words.Children.Add(T(f.text,words.Children.Count==0?14:12,words.Children.Count==0?null:muted,words.Children.Count==0));Put(row,words);
 var buttons=new StackPanel{Spacing=7,Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
 foreach(var f in inputs){
 var c=Make(f);c.IsEnabled=f.enabled;
 Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(c,labels.FirstOrDefault()?.text??f.text);
 if(c is Button btn){btn.Width=inputs.Length>=4?119:156;
 if(f.text.Length==1){btn.Width=42;ToolTipService.SetToolTip(btn,"Reset");}
 else if(f.text.Length>18)btn.Width=210;}
 if(c is ToggleSwitch toggle){var status=T(toggle.IsOn?"On":"Off",13,muted,true);status.Width=30;toggle.Toggled+=(_,_)=>status.Text=toggle.IsOn?"On":"Off";buttons.Children.Add(status);}
 buttons.Children.Add(c);}
 Put(row,buttons,1);
 content.Children.Add(new Border{Child=row,CornerRadius=new CornerRadius(8),Padding=new Thickness(14,8,14,8),Background=Brush(inputs.Length==0?(byte)9:(byte)19,250,250,255),BorderBrush=Brush(13,255,255,255),BorderThickness=new Thickness(1)});
 }
 Control Make(Field f){
 void Set(string value="")=>Send("set "+f.id+" "+Convert.ToBase64String(Encoding.UTF8.GetBytes(value)));
 string N(double v)=>v.ToString(System.Globalization.CultureInfo.InvariantCulture);
 switch(f.kind){
 case "toggle":var sw=new ToggleSwitch{OnContent="",OffContent="",MinWidth=0,Width=48,IsOn=f.val!=0};sw.Toggled+=(_,_)=>Set();return sw;
 case "drop":case "edit":
 var cb=new ComboBox{Width=244,ItemsSource=f.items?.Select(Clean).ToArray(),IsEditable=f.kind=="edit",SelectedIndex=(int)f.val,PlaceholderText=f.text};
 if(cb.IsEditable){cb.Text=f.text;cb.TextSubmitted+=(_,e)=>{e.Handled=true;Set(e.Text);};}
 cb.SelectionChanged+=(_,_)=>{if(cb.SelectedIndex>=0&&cb.SelectedIndex!=(int)f.val)Set(f.items[cb.SelectedIndex]);};return cb;
 case "key":var key=Btn(f.text,()=>{});key.Width=160;key.KeyDown+=(_,e)=>{if(e.Key!=Windows.System.VirtualKey.Tab){e.Handled=true;Set(((int)e.Key).ToString());}};return key;
 case "number":case "slider":
 var nb=new NumberBox{Width=128,Minimum=f.min,Maximum=f.max,SmallChange=f.step,Value=f.val,SpinButtonPlacementMode=NumberBoxSpinButtonPlacementMode.Inline};
 if(f.step<=0||f.min>=f.max||f.kind=="number"&&f.max>500){nb.ValueChanged+=(_,e)=>{if(!double.IsNaN(e.NewValue)&&e.NewValue!=f.val)Set(N(e.NewValue));};return nb;}
 var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(300)};
 var slider=new Slider{Minimum=f.min,Maximum=f.max,StepFrequency=f.step,SmallChange=f.step,Value=f.val,Width=151,VerticalAlignment=VerticalAlignment.Center};
 bool syncing=false;
 void Pair(double value){
 if(syncing||painting||double.IsNaN(value))return;syncing=true;
 try{var v=Math.Clamp(Math.Round(f.min+Math.Round((value-f.min)/f.step)*f.step,6),f.min,f.max);
 slider.Value=v;nb.Value=v;timer.Stop();timer.Start();}finally{syncing=false;}}
 timer.Tick+=(_,_)=>{if(Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(Windows.System.VirtualKey.LeftButton).HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down))return;
 timer.Stop();if(!double.IsNaN(nb.Value)&&nb.Value!=f.val&&nb.IsLoaded)Set(N(nb.Value));};
 nb.ValueChanged+=(_,e)=>Pair(e.NewValue);slider.ValueChanged+=(_,e)=>Pair(e.NewValue);
  return new ContentControl{Content=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8,Children={slider,nb}}};
 default:return Btn(f.text,()=>Set());
 }}
}