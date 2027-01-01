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
 DispatcherTimer liveTimer=new(){Interval=TimeSpan.FromMilliseconds(250)};State last;bool waiting,quit,painting;string art;int shot;
 static SolidColorBrush Brush(byte a,byte r,byte g,byte b)=>new(Color.FromArgb(a,r,g,b));
 static void Put(Grid g,FrameworkElement c,int col=0,int row=0){Grid.SetColumn(c,col);Grid.SetRow(c,row);g.Children.Add(c);}
 static Grid GridOf(params double[] sizes){var g=new Grid();foreach(var v in sizes)g.ColumnDefinitions.Add(new ColumnDefinition{Width=v<0?GridLength.Auto:v==0?new GridLength(1,GridUnitType.Star):new GridLength(v)});return g;}
 static TextBlock T(string s,double size,Brush color=null,bool bold=false){var t=new TextBlock{Text=Clean(s),FontSize=size,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center,Foreground=color??Brush(255,249,249,251)};if(bold)t.FontWeight=Microsoft.UI.Text.FontWeights.SemiBold;return t;}
 Button Btn(string label,Action action){var b=new Button{Content=Clean(label),Height=36,VerticalAlignment=VerticalAlignment.Center,CornerRadius=new CornerRadius(6),Padding=new Thickness(9,4,9,4)};b.Click+=(_,_)=>action();return b;}
 void SetToolkitIcon(){
  try{
   using var resource=typeof(Home).Assembly.GetManifestResourceStream("ToolkitIcon");
   using var data=new MemoryStream();resource.CopyTo(data);
   byte[] icon=data.ToArray();
   string path="Toolkit.ico";
   bool Match(string file)=>File.Exists(file)&&new FileInfo(file).Length==icon.Length&&File.ReadAllBytes(file).SequenceEqual(icon);
   // The previous in-app updater replaces the host and interface but leaves old project assets intact.
   if(!Match(path)){
    path=Path.Combine("LauncherUI","Toolkit-"+current+".ico");
    EnsureLocalPath(path);
    if(!File.Exists(path)){
     using var output=new FileStream(path,FileMode.CreateNew,FileAccess.Write);
     output.Write(icon);
    }
    if(!Match(path))return;
   }
   AppWindow.SetIcon(Path.GetFullPath(path));
  }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Runtime.InteropServices.COMException){}
 }
 public Home(){
 Title="SkyforgerPT Launcher";SystemBackdrop=new MicaBackdrop{Kind=Microsoft.UI.Composition.SystemBackdrops.MicaKind.BaseAlt};
 main=GridOf(248,0);main.RequestedTheme=ElementTheme.Dark;
 foreach(int n in new[]{40,0,72})main.RowDefinitions.Add(new RowDefinition{Height=n==0?new GridLength(1,GridUnitType.Star):new GridLength(n)});
 Content=main;ExtendsContentIntoTitleBar=true;
 var header=GridOf(0,-1);header.Background=Brush(1,0,0,0);Grid.SetColumnSpan(header,2);Put(main,header);SetTitleBar(header);
 var markImage=new BitmapImage();
 using(var stream=typeof(Home).Assembly.GetManifestResourceStream("AppMark")){
  using var png=new MemoryStream();stream.CopyTo(png);png.Position=0;markImage.SetSource(png.AsRandomAccessStream());
 }
 Put(header,new Image{Source=markImage,Width=22,Height=22,Margin=new Thickness(14,0,0,0),HorizontalAlignment=HorizontalAlignment.Left});
 brand=T("SkyforgerPT",12,muted,true);brand.Margin=new Thickness(45,0,0,0);Put(header,brand);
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
 liveTimer.Tick+=(_,_)=>Live();liveTimer.Start();
 main.Loaded+=async(_,_)=>{await Dispatch("init");if(ready&&!demo&&Environment.GetCommandLineArgs().Contains("--play"))await Dispatch("play");};
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern uint GetDpiForWindow(IntPtr hwnd);
 async void Send(string cmd){await Dispatch(cmd);}
 async Task Capture(){
 await Task.Delay(730);var b=new RenderTargetBitmap();await b.RenderAsync(main);
 var pixels=await b.GetPixelsAsync();
 using(var stream=File.Create("LauncherUI/page"+(onUpdates?last.pages.Length:last.page)+".png")){
 var enc=await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId,stream.AsRandomAccessStream());
 enc.SetPixelData(BitmapPixelFormat.Bgra8,BitmapAlphaMode.Straight,(uint)b.PixelWidth,(uint)b.PixelHeight,96,96,pixels.ToArray());await enc.FlushAsync();}
 shot++;if(shot==last.pages.Length)OpenUpdates();else Send(shot>last.pages.Length?"quit":"page "+shot);
 }
 readonly Dictionary<string,ComboBox> choices=new();
 int generation;
 void Draw(State s,bool top){
 generation++;
 double y=view.VerticalOffset;bool init=last==null;
 if(init){
 accent=Brush(255,255,86,98);
 var c=accent.Color;
 main.Background=Brush(138,(byte)(c.R/8),(byte)(c.G/8),(byte)(c.B/8));
 foreach(string k in new[]{"AccentFillColorDefaultBrush","AccentFillColorSecondaryBrush","AccentFillColorTertiaryBrush","AccentTextFillColorPrimaryBrush","SliderTrackValueFill","ToggleSwitchFillOn"})main.Resources[k]=accent;
 play.Background=accent;play.Foreground=Brush(255,12,14,17);
 Configure(s.game);Title=s.game+" Toolkit Launcher by SkyforgerPT";SetToolkitIcon();brand.Text=Title;version.Text="TOOLKIT LAUNCHER "+current;
 }
 if(art!=s.art){art=s.art;if(!string.IsNullOrEmpty(art)&&File.Exists(art))image.Source=new BitmapImage(new Uri(art));}
 if(init){var hero=new Grid{Height=152,CornerRadius=new CornerRadius(10),Margin=new Thickness(0,0,0,12),Background=Brush(90,50,53,60)};
 hero.Background=new LinearGradientBrush{StartPoint=new Windows.Foundation.Point(0,0),EndPoint=new Windows.Foundation.Point(1,1),GradientStops={new GradientStop{Color=Color.FromArgb(255,214,21,49)},new GradientStop{Offset=1,Color=Color.FromArgb(255,55,5,21)}}};
 for(int i=0;i<8;i++){var stripe=new Border{Width=i==3?35:4,Background=Brush(45,255,161,142),RenderTransform=new CompositeTransform{SkewX=-28,TranslateX=i*17+5}};hero.Children.Add(stripe);}
 var mark=T("DP",93,Brush(242,255,239,217),true);mark.FontFamily=new FontFamily("Impact");mark.RenderTransform=new CompositeTransform{SkewX=-10,TranslateX=25,TranslateY=-18};hero.Children.Add(mark);
 var poster=Path.GetFullPath(@"Flawless Widescreen\PluginCache\FWS_Plugins\Modules\Deadpool\Dependencies\Images\Background.jpg");
 if(File.Exists(poster)){image.Source=new BitmapImage(new Uri(poster));hero.Children.Add(image);}
 hero.Children.Add(new Border{Background=new LinearGradientBrush{StartPoint=new Windows.Foundation.Point(0,0),EndPoint=new Windows.Foundation.Point(0,1),GradientStops={new GradientStop{Color=Color.FromArgb(0,0,0,0)},new GradientStop{Offset=1,Color=Color.FromArgb(248,8,10,15)}}}});
 var logo=T(s.game.Replace("Driver: ","DRIVER\n").Replace("The Chronicles of ",""),23,null,true);logo.VerticalAlignment=VerticalAlignment.Bottom;logo.Margin=new Thickness(14,0,8,13);hero.Children.Add(logo);left.Children.Add(hero);
 for(int i=0;i<s.pages.Length;i++){
 int n=i;bool a=!onUpdates&&i==s.page;
 var b=Btn("",()=>Send("page "+n));b.HorizontalAlignment=HorizontalAlignment.Stretch;b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Padding=new Thickness(0);b.Height=s.pages.Length>9?34:39;b.IsEnabled=s.enabled[i];if(!b.IsEnabled)b.Opacity=.6;b.BorderThickness=new Thickness(0);
 b.Background=a?Brush(27,255,255,255):Brush(0,0,0,0);
 var row=GridOf(4,44,0);
 Put(row,new Border{CornerRadius=new CornerRadius(2),Background=accent,Height=19});
 Put(row,new FontIcon{Glyph=Icon(s.pages[i]),FontSize=16,Foreground=a?accent:muted},1);
 Put(row,T(s.pages[i],14,a?accent:null,a),2);b.Content=row;left.Children.Add(b);
 }
 var update=Btn("",OpenUpdates);update.HorizontalAlignment=HorizontalAlignment.Stretch;update.HorizontalContentAlignment=HorizontalAlignment.Stretch;update.Padding=new Thickness(0);update.Height=s.pages.Length>9?35:39;update.Background=onUpdates?Brush(27,255,255,255):Brush(0,0,0,0);update.BorderThickness=new Thickness(0);
 var nav=GridOf(4,44,0);Put(nav,new Border{Background=accent,Height=19,CornerRadius=new CornerRadius(2)});Put(nav,new FontIcon{Glyph="\uE895",FontSize=16,Foreground=onUpdates?accent:muted},1);Put(nav,T("Updates",14,onUpdates?accent:null,onUpdates),2);update.Content=nav;left.Children.Add(update);}
 for(int i=0;i<=s.pages.Length;i++){
 var button=(Button)left.Children[i+1];bool selected=onUpdates?i==s.pages.Length:i==s.page;
 button.Background=Brush(selected?(byte)27:(byte)0,255,255,255);
 var grid=(Grid)button.Content;grid.Children[0].Opacity=selected?1:0;
 ((FontIcon)grid.Children[1]).Foreground=selected?accent:muted;
 ((TextBlock)grid.Children[2]).FontWeight=selected?Microsoft.UI.Text.FontWeights.SemiBold:Microsoft.UI.Text.FontWeights.Normal;
 ((TextBlock)grid.Children[2]).Foreground=selected?accent:Brush(255,244,244,244);
 button.IsEnabled=i==s.pages.Length||s.enabled[i];button.Opacity=button.IsEnabled?1:.5;}
 choices.Clear();restoreButton=null;refreshFov=null;
 title.Text=onUpdates?"Updates":s.pages[s.page];info.Text=s.busy?"Game running / Waiting for exit":Clean(s.status);
 left.IsHitTestVisible=view.IsHitTestVisible=bar.IsHitTestVisible=!s.busy;
 play.IsEnabled=save.IsEnabled=view.IsEnabled=!s.busy;
 content.Children.Clear();if(onUpdates)Updates();else {
 if(title.Text=="Controller"){
 var tip="Connect your Xbox controller before Play. Use one input mapper at a time.";
 content.Children.Add(T(tip,13,muted));}
 foreach(var row in s.rows)AddRow(row);}
 main.UpdateLayout();view.ChangeView(null,top?0:y,null,true);
 }
 static string Icon(string s)=>s.Split(' ')[0] switch{"Game"=>"\uE8B7","Controller"=>"\uE7FC","System" or "Dependencies"=>"\uE9D9","Overview"=>"\uE80F","Saves" or "Profiles"=>"\uE74E","Mods" or "Components"=>"\uE945","Audio"=>"\uE767","Display" or "Resolutions"=>"\uE7F4","Mouse" or "Wheel" or "Driving"=>"\uE765","Weapons"=>"\uE71E",_=>"\uE790"};
 void AddRow(List<Field> fields){
 

 var labels=fields.Where(f=>f.kind=="label"&&!string.IsNullOrWhiteSpace(f.text)).ToArray();
 var inputs=fields.Where(f=>f.kind!="label").ToArray();
 if(labels.Length+inputs.Length==0||inputs.Length==0&&labels.Length==1&&labels[0].text==title.Text)return;
 var row=GridOf(0,-1);row.ColumnSpacing=10;
 var words=new StackPanel{Spacing=3,VerticalAlignment=VerticalAlignment.Center};
 foreach(var f in labels)words.Children.Add(T(f.text,words.Children.Count==0?14:12,words.Children.Count==0?null:muted,words.Children.Count==0));Put(row,words);
 var buttons=new StackPanel{Spacing=7,Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
 foreach(var f in inputs){
 if(f.kind=="camera"){buttons.Children.Add(CameraControls((TextBlock)words.Children[1],false,f.text=="aim"));continue;}
 var c=Make(f);if(c is ComboBox choice)choices[labels[0].text]=choice;c.IsEnabled=f.enabled;
 Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(c,labels.FirstOrDefault()?.text??f.text);
 if(c is Button btn){if(f.text=="Restore")restoreButton=btn;btn.Width=inputs.Length>=4?119:156;
 if(f.text.Length==1){btn.Width=42;ToolTipService.SetToolTip(btn,"Reset");}
 else if(f.text.Length>18)btn.Width=210;}
 if(c is ToggleSwitch toggle){var status=T(toggle.IsOn?"On":"Off",13,muted,true);status.Width=30;toggle.Toggled+=(_,_)=>status.Text=toggle.IsOn?"On":"Off";buttons.Children.Add(status);}
 if(f.kind=="number"||f.kind=="slider"||f.kind=="drop"||f.kind=="edit"){
 var reset=Btn("↶",()=>{
 if(c is ComboBox cb){int index=f.items.Length-1;if(!f.items[index].EndsWith("FPS"))index=0;cb.SelectedIndex=index;if(cb.IsEditable)cb.Text=f.items[index];}
 else if(c is NumberBox direct)direct.Value=100;
 else if(c is ContentControl ctl&&ctl.Content is StackPanel sp&&sp.Children[1] is NumberBox n)n.Value=f.min==2?12:f.min==5?20:0;
 });reset.Width=42;ToolTipService.SetToolTip(reset,"Reset");buttons.Children.Add(reset);}
 buttons.Children.Add(c);}
 Put(row,buttons,1);
 content.Children.Add(new Border{Child=row,CornerRadius=new CornerRadius(8),Padding=new Thickness(14,8,14,8),Background=Brush(inputs.Length==0?(byte)9:(byte)19,250,250,255),BorderBrush=Brush(13,255,255,255),BorderThickness=new Thickness(1)});
 }
 Control Make(Field f){
 int owner=generation;
 void Set(string value=""){
 if(owner!=generation||painting||waiting||onUpdates||value==null)return;
 Send("set "+f.id+" "+Convert.ToBase64String(Encoding.UTF8.GetBytes(value)));}
 string N(double v)=>v.ToString(System.Globalization.CultureInfo.InvariantCulture);
 switch(f.kind){
 case "toggle":var sw=new ToggleSwitch{OnContent="",OffContent="",MinWidth=0,Width=48,IsOn=f.val!=0};sw.Toggled+=(_,_)=>Set(sw.IsOn?"1":"0");return sw;
 case "drop":case "edit":
 string selected=Clean(f.text);var cb=new ComboBox{Width=244,ItemsSource=f.items?.Select(Clean).ToArray(),IsEditable=f.kind=="edit",SelectedIndex=(int)f.val,PlaceholderText=f.text};
 if(cb.IsEditable){cb.Text=Clean(f.text);cb.TextSubmitted+=(_,e)=>{e.Handled=true;if(cb.IsLoaded&&!string.IsNullOrWhiteSpace(e.Text)){var text=Clean(e.Text);if(selected!=text){try{Size(text);selected=text;Set(text);}catch(Exception err){info.Text=err.Message;}}cb.Text=selected;}};}
 cb.SelectionChanged+=(_,_)=>{if(cb.IsLoaded&&cb.SelectedIndex>=0&&cb.SelectedIndex<(f.items?.Length??0)&&selected!=Clean(f.items[cb.SelectedIndex])){selected=Clean(f.items[cb.SelectedIndex]);Set(f.items[cb.SelectedIndex]);}};return cb;
 case "key":var key=Btn(f.text,()=>{});key.Width=160;key.KeyDown+=(_,e)=>{if(e.Key!=Windows.System.VirtualKey.Tab){e.Handled=true;Set(((int)e.Key).ToString());}};return key;
 case "number":case "slider":
 var nb=new NumberBox{Width=128,Minimum=f.min,Maximum=f.max,SmallChange=f.step,Value=f.val,SpinButtonPlacementMode=NumberBoxSpinButtonPlacementMode.Inline};
 if(f.kind=="number"){nb.ValueChanged+=(_,e)=>{if(double.IsNaN(e.NewValue))return;double x=Math.Clamp(Math.Round(e.NewValue),f.min,f.max);if(x!=e.NewValue)nb.Value=x;else Set(N(x));};return nb;}

 var slider=new Slider{Minimum=f.min,Maximum=f.max,StepFrequency=f.step,SmallChange=f.step,Value=f.val,Width=151,VerticalAlignment=VerticalAlignment.Center};
 double nbLast=f.val;bool syncing=false;
 void Pair(double value){
 if(syncing||painting||double.IsNaN(value))return;syncing=true;
 try{var v=Math.Clamp(Math.Round(f.min+Math.Round((value-f.min)/f.step)*f.step,6),f.min,f.max);
 slider.Value=v;nb.Value=v;if(v!=nbLast){nbLast=v;Set(N(v));}}finally{syncing=false;}}
 nb.ValueChanged+=(_,e)=>Pair(e.NewValue);slider.ValueChanged+=(_,e)=>Pair(e.NewValue);
  return new ContentControl{Content=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8,Children={slider,nb}}};
 default:return Btn(f.text,()=>Set());
 }}
}