using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI;
using System.Threading;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Windows.Graphics;
using WinRT;
using Microsoft.UI.Xaml.Markup;
partial class Program:Application,IXamlMetadataProvider{
 Microsoft.UI.Xaml.XamlTypeInfo.XamlControlsXamlMetaDataProvider provider=new();
 public IXamlType GetXamlType(Type type)=>provider.GetXamlType(type);
 public IXamlType GetXamlType(string name)=>provider.GetXamlType(name);
 public XmlnsDefinition[] GetXmlnsDefinitions()=>provider.GetXmlnsDefinitions();
 Window w;Grid surface;
 static void Log(string s)=>File.AppendAllText(AppContext.BaseDirectory+"ui.log",s+"\n");
 [STAThread] static void Main(){Directory.SetCurrentDirectory(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"..")));
 try{WinRT.ComWrappersSupport.InitializeComWrappers();Application.Start(_=>{SynchronizationContext.SetSynchronizationContext(new Microsoft.UI.Dispatching.DispatcherQueueSynchronizationContext(Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread()));new Program();});}catch(Exception e){Log(e.ToString());}}

 static bool qa=Environment.GetCommandLineArgs().Contains("--qa");
 static Mutex mutex;
 Grid pages=new();StackPanel[] views=new StackPanel[8];StackPanel page;TextBlock status;ListView rail;Grid root;
 string[] tabs={"Campaigns","Display & interface","Components","Controller","Profiles & backups","Dependencies","Mod history","Updates"};
 string[] icons={"\uE768","\uE7F4","\uE74C","\uE7FC","\uE74E","\uE9D9","\uE81C","\uE895"};
 static SolidColorBrush Ink(byte r,byte g,byte b)=>new(Windows.UI.Color.FromArgb(255,r,g,b));
 static SolidColorBrush gold=>Ink(76,214,209);
 static TextBlock Txt(string s,int size=14,bool strong=false,Brush color=null)=>new(){Text=s,FontSize=size,TextWrapping=TextWrapping.Wrap,FontWeight=strong?Microsoft.UI.Text.FontWeights.SemiBold:Microsoft.UI.Text.FontWeights.Normal,Foreground=color??(strong?Ink(251,249,245):Ink(199,204,215)),VerticalAlignment=VerticalAlignment.Center};
 static StackPanel Stack(params UIElement[] elements){var s=new StackPanel{Spacing=5,VerticalAlignment=VerticalAlignment.Center};foreach(var c in elements)s.Children.Add(c);return s;}
 static Grid Row(UIElement left,UIElement right){var g=new Grid{ColumnSpacing=16};g.ColumnDefinitions.Add(new ColumnDefinition());g.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});g.Children.Add(left);Grid.SetColumn((FrameworkElement)right,1);g.Children.Add(right);return g;}
 void Add(UIElement el)=>page.Children.Add(el);
 static StackPanel Line(params UIElement[] controls){var s=new StackPanel{Spacing=8,Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};foreach(var c in controls)s.Children.Add(c);return s;}
 static Border Tile(UIElement content,bool heading=false)=>new(){Background=heading?Ink(16,23,24):Ink(26,33,34),CornerRadius=new CornerRadius(8),Padding=new Thickness(16,heading?10:9,16,heading?10:9),MinHeight=heading?43:60,Child=content};
 void Section(string title)=>Add(Tile(Txt(title.ToUpperInvariant(),14,true),true));
 void Card(string a,string b,UIElement c=null){FrameworkElement left=string.IsNullOrEmpty(b)?Txt(a,14,true):Stack(Txt(a,14,true),Txt(b,12));Add(Tile(c==null?left:Row(left,c)));}
 void Try(Action a){try{a();}catch(Exception e){Log(e.ToString());status.Text=e.Message;}}
 Button Btn(string label,Action action,bool accent=false,bool enabled=true){var b=new Button{Content=label,IsEnabled=enabled,Height=36,Width=156,VerticalAlignment=VerticalAlignment.Center,CornerRadius=new CornerRadius(6),Padding=new Thickness(8,0,8,0),FontSize=14};if(accent){b.Background=gold;b.Foreground=Ink(8,23,24);}b.Click+=(o,e)=>{if(!busy)Try(action);};return b;}
 ComboBox Box(IEnumerable<string> list,string value,bool edit=false){var b=new ComboBox{Width=244,Height=36,IsEditable=edit,VerticalAlignment=VerticalAlignment.Center};foreach(var item in list)b.Items.Add(item);b.SelectedIndex=b.Items.IndexOf(value);if(edit)b.Text=value;return b;}
 Button Reset(string name,Action a){var b=Btn("",a);b.Width=42;b.Content=new FontIcon{Glyph="\uE7A7",FontSize=14};ToolTipService.SetToolTip(b,"Reset "+name);Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(b,"Reset "+name);return b;}
 static ToggleSwitch Switch(bool value,string name){var t=new ToggleSwitch{OnContent="",OffContent="",MinWidth=0,Width=48,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,IsOn=value};Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(t,name);return t;}
 static StackPanel SwitchLabel(ToggleSwitch t){var label=Txt(t.IsOn?"On":"Off",13,true);label.Width=34;label.TextAlignment=TextAlignment.Right;t.Toggled+=(o,e)=>label.Text=t.IsOn?"On":"Off";return Line(label,t);}
 ComboBox res,win,fps,campaign;ToggleSwitch vsync;Slider scale,font;bool loading,dirty;ScrollViewer scroll;Button save;
 List<Action> sync=new();List<ToggleSwitch> switches=new();List<NumberBox> numbers=new();
 void Dirty(){if(!loading){dirty=true;status.Text="Unsaved display settings";}}
 Slider Range(string name,string hint,int hi){
 var s=new Slider{Minimum=75,Maximum=hi,StepFrequency=5,SmallChange=5,LargeChange=10,Width=161,Value=100,VerticalAlignment=VerticalAlignment.Center};
 var box=new NumberBox{Minimum=75,Maximum=hi,SmallChange=5,LargeChange=10,Value=100,Width=129,SpinButtonPlacementMode=NumberBoxSpinButtonPlacementMode.Inline,VerticalAlignment=VerticalAlignment.Center};
 numbers.Add(box);Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(s,name);Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(box,name+" percent");
 bool updating=false;
 void SetValue(double v){if(updating)return;updating=true;try{double val=double.IsNaN(v)?s.Value:Math.Clamp(Math.Round(v/5)*5,75,hi);if(s.Value!=val)s.Value=val;if(box.Value!=val)box.Value=val;Dirty();}finally{updating=false;}}
 s.ValueChanged+=(o,e)=>SetValue(e.NewValue);box.ValueChanged+=(o,e)=>SetValue(e.NewValue);
 var group=Line(Reset(name,()=>SetValue(100)),s,box);if(!HasScaling){foreach(Control control in group.Children)control.IsEnabled=false;hint="Install BlackFixer for both games";}Card(name,hint,group);return s;}
 static string Percent(Slider s)=>(s.Value/100).ToString("0.0#",System.Globalization.CultureInfo.InvariantCulture);
 void LoadDisplay(){loading=true;try{
 string dims=Read(ini,"ScreenW")+" × "+Read(ini,"ScreenH");res.SelectedIndex=res.Items.IndexOf(dims);res.Text=dims;win.SelectedIndex=Read(dx,"EnableWindowMode")=="1"?1:0;
 string cap=Read(dx,"LimitPerFrameFPS");string opt=cap=="0"?"Native":cap+" FPS";if(!fps.Items.Contains(opt))fps.Items.Add(opt);fps.SelectedItem=opt;
 LoadQuality(af,"AnisotropicFiltering");LoadQuality(ms,"AntiAliasing");vsync.IsOn=Read(dx,"EnableVSync")=="1";scale.Value=double.Parse(!HasScaling?"1":Read(fix,"UIScale"),System.Globalization.CultureInfo.InvariantCulture)*100;font.Value=double.Parse(!HasScaling?"1":Read(fix,"FontScale"),System.Globalization.CultureInfo.InvariantCulture)*100;dirty=false;
 }finally{loading=false;}}
 bool ResolutionChanged()=>res!=null&&!String.Equals(res.Text.TrimEnd(' ','*').Replace(" ","").Replace("×","x"),Read(ini,"ScreenW")+"x"+Read(ini,"ScreenH"),StringComparison.OrdinalIgnoreCase); void StoreDisplay(){if(res==null)return;var m=System.Text.RegularExpressions.Regex.Match(res.Text,@"^\s*(\d{3,5})\s*[xX×]\s*(\d{3,5})\s*\*?\s*$");Check(m.Success,"Use width × height.");int x=int.Parse(m.Groups[1].Value),y=int.Parse(m.Groups[2].Value);
 Check(Modes().Contains(x*100000L+y)||(x>=640&&y>=480&&x<=16384&&y<=8640),"Invalid dimensions.");
 Config(x,y,((string)fps.SelectedItem).Replace(" FPS",""),win.SelectedIndex==1,Percent(scale),Percent(font));foreach(var p in new[]{"",B})Set(p+dx,"EnableVSync",vsync.IsOn?"1":"0");StoreQuality(af,"AnisotropicFiltering");StoreQuality(ms,"AntiAliasing");dirty=false;status.Text="Settings saved for both campaigns";}
 ComboBox af,ms;
 static string[] samples={"Native","2×","4×","8×","16×"};
 static void LoadQuality(ComboBox c,string key){
   string a=Read(dx,key),b=Read(B+dx,key);
   var val=a==b?(a=="0"?"Native":a+"×"):"";
   if(c.Items.Contains(val))c.SelectedItem=val;
   else{if(!c.Items.Contains("Keep custom"))c.Items.Add("Keep custom");c.SelectedItem="Keep custom";}
 }
 static void StoreQuality(ComboBox c,string key){
   string s=c.SelectedItem as string;
   if(!samples.Contains(s))return;
   foreach(string p in new[]{"",B})Set(p+dx,key,s=="Native"?"0":s.TrimEnd('×'));
 }
 void Display(){
 Section("Display");var modes=Modes();var all=new SortedSet<long>(modes);foreach(var x in new long[]{128000720,192001080,256001080,256001440,344001440,384001600,384002160,512001440,512002160})all.Add(x);
 res=Box(all.Reverse().Select(x=>SizeText(x).Replace(" x "," × ")+(modes.Contains(x)?"":" *")),"",true);
 win=Box(new[]{"Fullscreen","Borderless"},"Fullscreen");fps=Box(new[]{"Native","30 FPS","60 FPS","75 FPS","90 FPS","120 FPS","144 FPS","165 FPS","240 FPS"},"60 FPS");
 vsync=Switch(false,"Vertical sync");
 Card("Internal resolution","* Untested preset",Line(Reset("resolution",()=>res.Text=NativeSize()),res));
 Card("Display mode","",Line(Reset("display mode",()=>win.SelectedIndex=0),win));
 Card("Vertical sync","",Line(Reset("vertical sync",()=>vsync.IsOn=false),SwitchLabel(vsync)));
 Card("Frame rate limit","",Line(Reset("frame limit",()=>fps.SelectedItem="60 FPS"),fps));
  af=Box(samples,"Native");ms=Box(samples.Take(4),"Native");
 Section("Image quality / DxWrapper");
 Card("Anisotropic filtering","Sharper textures at an angle",Line(Reset("filtering",()=>af.SelectedIndex=0),af));
 Card("MSAA","Experimental / select Native if artifacts appear",Line(Reset("MSAA",()=>ms.SelectedIndex=0),ms));
 Section("Interface scaling");scale=Range("Menu & HUD","Scale in percent",150);font=Range("Text size","Scale in percent",200);
 LoadDisplay();foreach(var c in new[]{res,win,fps,af,ms})c.SelectionChanged+=(o,e)=>Dirty();vsync.Toggled+=(o,e)=>Dirty();res.TextSubmitted+=(o,e)=>Dirty();
 }
 [DllImport("user32.dll")]static extern int GetSystemMetrics(int i);
 static string NativeSize()=>GetSystemMetrics(0)+" × "+GetSystemMetrics(1);
 DispatcherTimer padTimer;ToggleSwitch padSwitch;TextBlock padInfo;
 void RefreshPad(){
 if(padSwitch==null)return;
 int slot=Pad(out var state);
 var msg=slot<0?(padOn?"On / Waiting for a controller. Reconnect or pair it in Windows.":"No controller detected. You can enable this before connecting."):(slot<4?"XInput "+(slot+1):"Windows Gamepad")+" / "+(padOn?"Ready":"Connected / Turn on to use")+" / "+((state.buttons&4096)!=0?"A":(state.buttons&8192)!=0?"B":(state.buttons&256)!=0?"LB":(state.buttons&512)!=0?"RB":Math.Abs((int)state.x)>7600||Math.Abs((int)state.y)>7600?"Stick moving":"Press A to test");
 if(padInfo.Text!=msg)padInfo.Text=msg;
 }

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

 static readonly StartupLogo[] intros=new[]{"",B}.Select(p=>new StartupLogo(p+@"Data\Splash\EAlogocompressed.bik","70D18A28E051E1C6D786C4A9ACF6BF9E57E30BDE96C95C3200EB9E501668B2F4")).ToArray();
 void IntroControl(){
   bool available=intros.Any(l=>l.Available);
   var sw=Switch(available&&StartupLogo.Skip,"Skip intro");
   sw.IsEnabled=available;
   sw.Toggled+=(_,_)=>{try{StartupLogo.Choose(sw.IsOn);}catch(Exception e){status.Text=e.Message;sw.IsOn=StartupLogo.Skip;}};
   Card("Skip intro",available?"Skip the verified EA logo during play. Story scenes stay enabled.":"Original EA logo not found.",SwitchLabel(sw));
 }
 void Components(){Section("Startup");IntroControl();sync.Clear();switches.Clear();
 foreach(var path in new[]{"",B}){string title=path==""?"Original campaign":"Battle of the Gods";Section(title);
 var a=Switch(false,title+" DxWrapper");var b=Switch(false,title+" BlackFixer");switches.AddRange(new[]{a,b});
 var file=path+"version.dll";var mod=path+@"Scripts\BlackFixer.asi";bool updating=false;
 void Sync(){updating=true;try{a.IsOn=File.Exists(file);b.IsEnabled=a.IsOn&&(File.Exists(mod)||File.Exists(mod+".off"));b.IsOn=a.IsOn&&File.Exists(mod);}finally{updating=false;}}
 void Change(string f,bool on){if(updating)return;try{if(on!=File.Exists(f))Toggle(f);status.Text=title+" • Component settings saved";}catch(Exception ex){status.Text=ex.Message;}finally{Sync();}}
 a.Toggled+=(o,e)=>Change(file,a.IsOn);b.Toggled+=(o,e)=>Change(mod,b.IsOn);sync.Add(Sync);Sync();
 Card("DxWrapper","Frame limit, window mode and mouse fixes",SwitchLabel(a));Card("BlackFixer","HUD scaling, fonts and advisor aspect correction",SwitchLabel(b));}
 var detected=FixScan();
 if(detected.Complete)Card("BlackFixer",detected.Summary,Btn("Installed",()=>{},false,false));
 else Card("BlackFixer 2.0.0",detected.State+" / Save BlackFixer.7z in Downloads, then import.",Line(Btn("Download",()=>Open(FixUrl)),Btn("Import",()=>{ImportFix();Show(2,true);status.Text="BlackFixer imported. Refresh display settings."; })));}
 static void Open(string s)=>Process.Start(new ProcessStartInfo(s){UseShellExecute=true});
 static Image Picture(string f,int h){var img=new Image{Height=h,Stretch=Stretch.UniformToFill,HorizontalAlignment=HorizontalAlignment.Stretch};var bm=new Microsoft.UI.Xaml.Media.Imaging.BitmapImage();using var fs=File.OpenRead(f);bm.SetSource(System.IO.WindowsRuntimeStreamExtensions.AsRandomAccessStream(fs));img.Source=bm;return img;}
 Program(){UnhandledException+=(o,e)=>Log(e.Exception.ToString());}
 protected override void OnLaunched(LaunchActivatedEventArgs e){
 try{
 mutex=new Mutex(true,"Local\\SkyforgerPT_BW2",out bool unique);if(!unique){Exit();return;}
 w=new Window();w.Title="Black & White 2 Toolkit Launcher by SkyforgerPT";w.AppWindow.Resize(new SizeInt32(1110,814));
 root=new Grid{RequestedTheme=ElementTheme.Dark,Background=Ink(6,15,15)};var frame=new Viewbox{Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,Child=root};surface=new Grid{RequestedTheme=ElementTheme.Dark,Background=Ink(6,15,15)};
surface.RowDefinitions.Add(new RowDefinition{Height=new GridLength(40)});surface.RowDefinitions.Add(new RowDefinition());
var chrome=new Grid{Background=Ink(6,15,15)};
var caption=Txt("Black & White 2 Toolkit Launcher by SkyforgerPT",12,true,Ink(189,201,204));
caption.Margin=new Thickness(23,0,156,0);caption.TextWrapping=TextWrapping.NoWrap;caption.TextTrimming=TextTrimming.CharacterEllipsis;
chrome.Children.Add(caption);surface.Children.Add(chrome);Grid.SetRow(frame,1);surface.Children.Add(frame);
w.Content=surface;w.ExtendsContentIntoTitleBar=true;w.SetTitleBar(chrome);
var bar=w.AppWindow.TitleBar;
bar.ButtonBackgroundColor=Windows.UI.Color.FromArgb(0,0,0,0);bar.ButtonInactiveBackgroundColor=bar.ButtonBackgroundColor;
bar.ButtonForegroundColor=Ink(223,234,232).Color;bar.ButtonInactiveForegroundColor=Ink(150,162,165).Color;
bar.ButtonHoverBackgroundColor=Ink(36,48,50).Color;bar.ButtonHoverForegroundColor=Colors.White;
bar.ButtonPressedBackgroundColor=Ink(43,60,61).Color;bar.ButtonPressedForegroundColor=Colors.White;
root.Width=1094;root.Height=766;surface.SizeChanged+=(o,e)=>{double ratio=Math.Max(1,Math.Max(1000/Math.Max(1,e.NewSize.Width),710/Math.Max(1,(e.NewSize.Height-40))));root.Width=Math.Max(1000,e.NewSize.Width*ratio);root.Height=Math.Max(710,(e.NewSize.Height-40)*ratio);};
 root.Resources.MergedDictionaries.Add(new XamlControlsResources());
 root.Children.Add(Txt("   Checking game files and local saves…",20,true));w.Activate();
 w.DispatcherQueue.TryEnqueue(async ()=>{try{await System.Threading.Tasks.Task.Run(()=>{Idle();Safe(L);Safe(S);Finish();Prepare();foreach(var logo in intros)logo.Restore();});Build();if(qa)await Capture();}catch(Exception err){Log(err.ToString());root.Children.Clear();root.Children.Add(new TextBlock{Text=err.Message,Margin=new Thickness(40),TextWrapping=TextWrapping.Wrap,Foreground=gold});if(qa)w.Close();}});
 }catch(Exception err){Log(err.ToString());Exit();}}
 void Build(){
 root.Children.Clear();if(File.Exists("BW2 Toolkit Launcher.exe"))w.AppWindow.SetIcon(Path.GetFullPath("BW2 Toolkit Launcher.exe"));
 w.AppWindow.Closing+=(o,e)=>{if(game!=null||busy){e.Cancel=true;status.Text="Finish the current session first.";}};padOn=!File.Exists(L+"controller")||File.ReadAllText(L+"controller").Trim()=="True";
 root.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(248)});root.ColumnDefinitions.Add(new ColumnDefinition());
 root.RowDefinitions.Add(new RowDefinition());root.RowDefinitions.Add(new RowDefinition{Height=new GridLength(72)});
 var hero=new Grid{Height=154};if(File.Exists(@"Data\load_screen_1.bmp"))hero.Children.Add(Picture(@"Data\load_screen_1.bmp",154));
 var shade=new LinearGradientBrush{StartPoint=new Windows.Foundation.Point(0,0),EndPoint=new Windows.Foundation.Point(0,1)};
 shade.GradientStops.Add(new GradientStop{Offset=0,Color=Windows.UI.Color.FromArgb(32,0,9,10)});shade.GradientStops.Add(new GradientStop{Offset=1,Color=Windows.UI.Color.FromArgb(248,2,9,10)});hero.Children.Add(new Border{Background=shade});
 var title=Txt("Black & White 2",21,true);title.VerticalAlignment=VerticalAlignment.Bottom;title.Margin=new Thickness(14);hero.Children.Add(title);
 var side=new StackPanel{Margin=new Thickness(12,4,12,4),Spacing=3};side.Children.Add(new Border{Child=hero,CornerRadius=new CornerRadius(10),Margin=new Thickness(0,0,0,12)});
 rail=new ListView{SelectionMode=ListViewSelectionMode.Single};
 foreach(int i in new[]{1,0,2,4,3,5,7,6}){var icon=new FontIcon{Glyph=icons[i],FontSize=16,Foreground=Ink(191,204,205)};var label=Txt(tabs[i],14,true,Ink(221,230,230));var row=Line(icon,label);row.Spacing=14;var item=new ListViewItem{Content=row,Height=42,Tag=i};item.Opacity=item.IsEnabled?1:0.52;item.IsSelected=false;rail.Items.Add(item);}
 side.Children.Add(rail);root.Children.Add(new ScrollViewer{Content=side,HorizontalContentAlignment=HorizontalAlignment.Stretch});
 status=Txt("Settings loaded",13);status.MaxLines=2;status.TextTrimming=TextTrimming.CharacterEllipsis;
 scroll=new ScrollViewer{Content=pages,HorizontalContentAlignment=HorizontalAlignment.Stretch,HorizontalScrollMode=ScrollMode.Disabled};
 var content=new Border{BorderBrush=Ink(34,44,45),Background=Ink(7,13,14),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Padding=new Thickness(22,18,22,12),Child=scroll};Grid.SetColumn(content,1);root.Children.Add(content);
 var foot=Txt("TOOLKIT LAUNCHER 1.1",12,true,Ink(180,195,195));foot.Margin=new Thickness(23,0,0,0);Grid.SetRow(foot,1);root.Children.Add(foot);
 var refresh=Btn("Refresh",()=>{LoadDisplay();foreach(var a in sync)a();if(active==7)_=RunCheck();else Show(active,true);status.Text="Settings refreshed";});refresh.Width=90;
 save=Btn("Save",StoreDisplay);save.Width=72;
 var launch=Btn("▶    Play",()=>{if(dirty||ResolutionChanged())StoreDisplay();Play(campaign.SelectedIndex);},true);launch.Width=142;
 campaign=Box(new[]{"Black & White 2","Battle of the Gods"},"Black & White 2");campaign.Width=190;
 actions.AddRange(new[]{refresh,save,launch});var bar=Row(status,Line(campaign,refresh,save,launch));bar.Margin=new Thickness(22,0,22,0);Grid.SetRow(bar,1);Grid.SetColumn(bar,1);root.Children.Add(bar);
 rail.SelectionChanged+=(o,e)=>Try(()=>{if(rail.SelectedItem is not ListViewItem selected)return;foreach(ListViewItem item in rail.Items){var r=(StackPanel)item.Content;var col=item==selected?gold:Ink(205,217,217);((FontIcon)r.Children[0]).Foreground=col;((TextBlock)r.Children[1]).Foreground=col;}Show((int)selected.Tag);});
 rail.SelectedIndex=0;
 padTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(125)};padTimer.Tick+=(o,e)=>{if(active==3)RefreshPad();};padTimer.Start();w.Closed+=(o,e)=>padTimer.Stop();
 }
 int active=-1;
 void Show(int i,bool force=false){
 if(i<0||i>=tabs.Length)return;if(i!=active&&!busy)status.Text=dirty?"Unsaved display settings":"Settings loaded";
 if(active!=i)scroll.ChangeView(null,0,null,true);active=i;
 foreach(var v in views)if(v!=null)v.Visibility=Visibility.Collapsed;
 if(views[i]!=null){if(i==1||(!force&&i==0)){page=views[i];page.Visibility=Visibility.Visible;return;}pages.Children.Remove(views[i]);}
 page=views[i]=new StackPanel{Spacing=6};pages.Children.Add(page);var heading=Txt(tabs[i],27,true);heading.Margin=new Thickness(2,0,0,12);Add(heading);
 switch(i){
 case 0:
 Section("Campaign selection");foreach(int k in new[]{0,1}){Card(k==0?"Black & White 2":"Battle of the Gods",k==0?"Original campaign  •  Unofficial patch 1.42":"Expansion  •  Fan patch 1.1",Btn("Play",()=>{campaign.SelectedIndex=k;if(dirty||ResolutionChanged())StoreDisplay();Play(k);},true));}
 Add(Txt("Both campaigns use local saves. Select a campaign in the footer to start it from any page.",13));break;
 case 1:Display();break;
 case 2:Components();break;
 case 3:
 padSwitch=Switch(padOn,"XInput mouse control");padInfo=Txt("",13);RefreshPad();
 padSwitch.Toggled+=(o,e)=>Try(()=>{padOn=padSwitch.IsOn;RefreshPad();File.WriteAllText(L+"controller",padOn.ToString());});
 Add(Tile(Row(Stack(Txt("XInput mouse control",14,true),padInfo),SwitchLabel(padSwitch))));
 Section("Getting started");
 Card("1. Connect your controller","Pair in Windows or use a USB data cable. An Xbox adapter alone is not a connected controller.");
 Card("2. Turn on the switch above and press Play","Keep the game focused and the launcher open. Disable duplicate mouse mappings in Steam Input.");
 Section("Controller layout");
 Card("Left stick","Move the hand.");
 Card("A / B","A sends a left click. B sends a right click. Hold either button while moving the stick to drag.");
 Card("LB / RB","Tap LB to zoom out or RB to zoom in.");
 Add(Txt("This is mouse emulation. Keep a keyboard and mouse nearby for shortcuts, text entry and precise gestures.",13));break;
 case 4:Card("Local profiles",Directory.GetFiles(S,"Game.sav",SearchOption.AllDirectories).Length+" save slots / Shared across both games",Btn("Open Saves",()=>Open(Path.GetFullPath(S))));
 Card("Manual backups","Create a restore point when you want one.",Btn("Back up now",()=>{Backup(S,"manual");Show(4);status.Text="Manual backup created";},true));
 var files=Directory.GetFiles(Back,"*.zip").OrderByDescending(x=>x).ToArray();var picker=Box(files.Select(f=>Path.GetFileNameWithoutExtension(f)),"");picker.Width=315;picker.IsEnabled=files.Length>0;picker.PlaceholderText="No restore points yet";
 Card("Restore point","A safety copy is created first.",picker);
 Add(Row(Btn("Open backups",()=>Open(Path.GetFullPath(Back))),Btn("Restore selected",()=>RestoreSelected(files[picker.SelectedIndex]),false,files.Length>0)));break;
 case 5:Dependencies();break;
 case 7:UpdateView();break;case 6:Card("26 December 2026 / 1.1","Anisotropic filtering, experimental MSAA and EA logo skip for both campaigns.");Card("26 December 2026 / 1.0","Installed versions, missing components and update checks.");Card("BlackFixer / zoli456",FixScan().Summary,Btn("Source",()=>Open("https://community.pcgamingwiki.com/files/file/3983-black-white-2-fixer/")));Card("DxWrapper / Elisha Riedlinger",Scan(false,"dxwrapper.dll").Summary,Btn("Source",()=>Open("https://github.com/elishacloud/dxwrapper")));Card("Supported game builds","Black & White 2 v1.42 and Battle of the Gods v1.1. See Updates for patch links.");break;}
 }
 void Block(bool on){rail.IsEnabled=!on;scroll.IsTabStop=!on;foreach(FrameworkElement c in root.Children)if(c is Control ctrl)ctrl.IsEnabled=!on;foreach(var b in actions)b.IsEnabled=!on;}List<Button> actions=new();bool busy;
 async void RestoreSelected(string f){try{var dlg=new ContentDialog{Title="Restore local saves?",Content=Path.GetFileName(f),PrimaryButtonText="Restore",CloseButtonText="Cancel",XamlRoot=root.XamlRoot,RequestedTheme=ElementTheme.Dark};if(await dlg.ShowAsync()==ContentDialogResult.Primary){Restore(f);LoadDisplay();Show(4);status.Text="Restored.";}}catch(Exception e){status.Text=e.Message;}}
 async void Play(int n){if(busy)return;busy=true;root.IsHitTestVisible=false;Block(true);status.Text="Checking local saves…";
 try{await System.Threading.Tasks.Task.Run(()=>{Idle();Check(H(ex[n])==hashes[n],"Game files changed.");Begin(n);intros[n].Hide();});
 var f=Path.GetFullPath(ex[n]);game=Process.Start(new ProcessStartInfo(f){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(f)});status.Text="Game running. Keep this window open.";var timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(16)};timer.Tick+=(o,e)=>Try(Poll);timer.Start();await game.WaitForExitAsync();timer.Stop();Poll();status.Text=game.ExitCode==0?"Session complete.":"Game exited with code 0x"+game.ExitCode.ToString("X8");Log(status.Text);}
 catch(Exception err){Log(err.ToString());status.Text=err.Message;}
 finally{if(game==null||game.HasExited){game?.Dispose();game=null;Try(intros[n].Restore);Try(Finish);}root.IsHitTestVisible=true;Block(false);busy=false;}}
 async System.Threading.Tasks.Task Capture(){try{
 await Exercise();for(int i=0;i<tabs.Length;i++){rail.SelectedIndex=i;int logical=(int)((ListViewItem)rail.Items[i]).Tag;if(logical==3)Show(3);if(logical==7&&Environment.GetCommandLineArgs().Contains("--online"))await RunCheck();await System.Threading.Tasks.Task.Delay(380);var rt=new Microsoft.UI.Xaml.Media.Imaging.RenderTargetBitmap();await rt.RenderAsync(surface);var p=await rt.GetPixelsAsync();var b=new byte[p.Length];Windows.Storage.Streams.DataReader.FromBuffer(p).ReadBytes(b);
 using var ms=new Windows.Storage.Streams.InMemoryRandomAccessStream();var enc=await Windows.Graphics.Imaging.BitmapEncoder.CreateAsync(Windows.Graphics.Imaging.BitmapEncoder.PngEncoderId,ms);enc.SetPixelData(Windows.Graphics.Imaging.BitmapPixelFormat.Bgra8,Windows.Graphics.Imaging.BitmapAlphaMode.Premultiplied,(uint)rt.PixelWidth,(uint)rt.PixelHeight,96,96,b);await enc.FlushAsync();ms.Seek(0);using var stream=ms.AsStreamForRead();using var output=File.Create("../screen"+i+".png");stream.CopyTo(output);Log("Tab "+i);}
 }catch(Exception e){Log(e.ToString());}w.Close();}
}










partial class Program{
 async System.Threading.Tasks.Task Exercise(){
 Check(active==1,"Display initial tab");w.AppWindow.Resize(new SizeInt32(905,675));await System.Threading.Tasks.Task.Delay(300);Check(root.ActualWidth>=999,"Bad compact width");w.AppWindow.Resize(new SizeInt32(1110,814));await System.Threading.Tasks.Task.Delay(300);
 double oldScale=scale.Value,oldFont=font.Value;
 for(int k=0;k<8;k++){scale.Value=80+k*5;Check(numbers[0].Value==scale.Value,"Slider mismatch");numbers[1].Value=100+k*5;Check(font.Value==numbers[1].Value,"Stepper mismatch");}
 LoadDisplay();Check(oldScale==scale.Value&&oldFont==font.Value,"Reload mismatch");
 rail.SelectedIndex=2;await System.Threading.Tasks.Task.Delay(100);
 if(Path.GetFileName(Directory.GetCurrentDirectory())=="portable-test"&&File.Exists("../allow-component-tests")){
 foreach(var t in switches){if(!t.IsEnabled)continue;bool old=t.IsOn;t.IsOn=!old;Check(t.IsOn!=old,"Switch failed");t.IsOn=old;Check(t.IsOn==old,"Switch rollback failed");}
 bool before=vsync.IsOn;vsync.IsOn=!before;Check(vsync.IsOn!=before,"VSync");vsync.IsOn=before;LoadDisplay();Show(3);Check(padSwitch.IsEnabled,"Controller locked");bool was=padSwitch.IsOn;padSwitch.IsOn=!was;Check(padOn!=was,"Controller toggle");padSwitch.IsOn=was;Check(padOn==was,"Controller restore");Log("Controller and switches OK");}
 for(int r=0;r<3;r++)foreach(int j in new[]{6,2,0,1,7,5,3,0}){rail.SelectedIndex=j;await System.Threading.Tasks.Task.Delay(50);}
 if(Environment.GetCommandLineArgs().Contains("--online"))await RunCheck();Check(!checking,"Update check stuck");Log("Navigation and slider QA passed");status.Text="Settings loaded";
 }}




