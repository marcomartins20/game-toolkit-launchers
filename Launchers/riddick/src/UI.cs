using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Interop;
using System.Windows.Threading;
using System.Diagnostics;
using System.Reflection;
[assembly:AssemblyTitle("The Chronicles of Riddick Toolkit Launcher")]
[assembly:AssemblyCompany("SkyforgerPT")]
[assembly:AssemblyVersion("1.2.0.0")]
[assembly:AssemblyInformationalVersion("1.2.0")]
partial class R{
 static Window win;static Grid shell;static StackPanel rows,nav;static ScrollViewer scroll;
 static TextBlock status,foot;static Button play,apply;static int page;static Process running;
 static readonly string[] pages={"Overview","Display","Graphics","Mods & fixes","Mouse & keys","Controller","Audio & story","Saves & profiles","System check"};
 static readonly string[] glyph={"\uE80F","\uE7F4","\uE790","\uE945","\uE765","\uE7FC","\uE767","\uE74E","\uE9D9"};
 const string bg="#111216",panel="#1B1C21",tile="#222329",text="#FAF8F5",dim="#B8B8C2",amber="#FFB56F",mint="#87DFC3",red="#FF938E",dark="#221408",line="#33343C";
 static Brush B(string hex){var b=(Brush)new BrushConverter().ConvertFromString(hex);b.Freeze();return b;}
 static TextBlock T(string s,double size=14,string color=text,bool bold=false){
   return new TextBlock{Text=s,Foreground=B(color),FontSize=size,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
 }
 static TextBlock Icon(string s,int size=17,string color=dim){var t=T(s,size,color);t.FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");return t;}
 static Grid GridOf(params double[] sizes){
   var g=new Grid();foreach(var v in sizes)g.ColumnDefinitions.Add(new ColumnDefinition{Width=v==0?new GridLength(1,GridUnitType.Star):v<0?GridLength.Auto:new GridLength(v)});return g;
 }
 static void Put(Grid g,UIElement e,int n){Grid.SetColumn(e,n);g.Children.Add(e);}
 static Border Box(UIElement child,string color=tile,int radius=9,int pad=0){
   return new Border{Child=child,Background=B(color),CornerRadius=new CornerRadius(radius),Padding=new Thickness(pad)};
 }
 static ControlTemplate button;
 static Button Btn(string label,Action a,string color="#36373F",string fg=text){
   var b=new Button{Content=label,Template=button,Background=B(color),Foreground=B(fg),FontWeight=FontWeights.SemiBold,FontSize=13,Height=35,Margin=new Thickness(3),Padding=new Thickness(15,0,15,0),Cursor=Cursors.Hand};
   b.Click+=(s,e)=>Try(a);return b;
 }
 static void Try(Action a){try{a();}catch(Exception e){MessageBox.Show(win,e.Message,"Riddick Launcher",MessageBoxButton.OK,MessageBoxImage.Warning);}}
 static bool Ask(string s){return MessageBox.Show(win,s,"Riddick Launcher",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;}
 static void Visit(string url){Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 static void Note(string s){var t=T(s,13,dim);t.Margin=new Thickness(1,7,0,10);t.TextWrapping=TextWrapping.Wrap;rows.Children.Add(t);}
 static void Section(string s){var t=T(s,13,amber,true);t.Margin=new Thickness(1,15,0,8);rows.Children.Add(t);}
 static bool advancedUnlocked;
 static void Protection(){
   Row("Unlock risky settings",advancedUnlocked?
     "Warnings still apply. Save or Play locks these controls again. Locking keeps pending edits.":
     "Locked controls prevent accidental edits in this launcher. Unlock to experiment until Save or Play. Locking keeps your changes.",
     Toggle("Unlock risky settings",advancedUnlocked,v=>advancedUnlocked=v));
 }
 static void RiskRow(string title,string hint,FrameworkElement control){
   Row(title,hint,control,risky:true);
 }
 static void Row(string title,string hint,FrameworkElement control,string icon=null,bool risky=false){
   if(risky){
     control.IsEnabled=advancedUnlocked;
     hint=(advancedUnlocked?"⚠ Warning / ":"🔒 Locked / ⚠ ")+hint;
   }
   var row=GridOf(icon==null?1:36,0,-1);
   if(icon!=null)Put(row,Icon(icon,18),0);
   var col=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,12,0)};
   col.Children.Add(T(title,14,text,true));
   if(!String.IsNullOrEmpty(hint)){var t=T(hint,12.5,dim);t.TextWrapping=TextWrapping.Wrap;t.Margin=new Thickness(0,3,0,0);col.Children.Add(t);}
   Put(row,col,1);Put(row,control,2);
   var box=Box(row);box.Margin=new Thickness(0,0,0,4);box.Padding=new Thickness(17,9,13,9);box.MinHeight=56;rows.Children.Add(box);
 }
 static Button Toggle(string name,bool on,Action<bool> change){
   var b=Btn("",()=>{change(!on);Render(false);},"Transparent");b.Padding=new Thickness(0);b.Width=90;b.Height=28;
   var c=GridOf(43,44);Put(c,T(on?"On":"Off",12,on?amber:dim),0);
   var knob=new System.Windows.Shapes.Ellipse{Width=14,Height=14,Fill=B(on?dark:text),Margin=new Thickness(4),HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left};
   var track=Box(knob,on?amber:"#575760",12);track.Height=22;Put(c,track,1);b.Content=c;
   System.Windows.Automation.AutomationProperties.SetName(b,name+(on?" on":" off"));return b;
 }
 static void Flag(Settings s,string key,string title,string hint="",bool fallback=false,bool floating=false,bool risky=false){
   Row(title,hint,Toggle(title,Num(s.Get(key),fallback?1:0)>0,v=>s.Put(key,v?(floating?"1.000000":"1"):(floating?"0.000000":"0"))),risky:risky);
 }
 static Button Drop(string value,string[] list,Action<int> change,double width=200){
   Button b=null;b=Btn("",()=>{
     var m=new ContextMenu{PlacementTarget=b,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,MinWidth=b.ActualWidth,MaxHeight=400,Background=B(panel),Foreground=B(text),BorderBrush=B(line)};
     for(int i=0;i<list.Length;i++){
       int j=i;var item=new MenuItem{Header=list[i],IsChecked=value==list[i],Padding=new Thickness(9,6,12,6)};
       item.MouseEnter+=(s,e)=>item.Foreground=B(bg);item.MouseLeave+=(s,e)=>item.Foreground=B(text);
       item.Click+=(s,e)=>Try(()=>{change(j);Render(false);});m.Items.Add(item);
     }m.IsOpen=true;
   });
   b.Width=width;b.Padding=new Thickness(13,0,13,0);var content=GridOf(0,16);Put(content,T(value,13,text,true),0);Put(content,Icon("\uE70D",11),1);
   b.Tag=new Choice{list=list,index=Array.IndexOf(list,value),set=j=>{change(j);Render(false);}};b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Content=content;return b;
 }
 static void Pick(Settings s,string key,string title,string[] choices,string hint="",Action<int> related=null,bool risky=false){
   int v=Int(s.Get(key),0);
   Row(title,hint,Drop(v>=0&&v<choices.Length?choices[v]:"Custom ("+v+")",choices,i=>{s.Put(key,i.ToString());if(related!=null)related(i);}),risky:risky);
 }
 static int Int(string s,int fallback){int v;return int.TryParse(s,out v)?v:fallback;}
 static double Num(string s,double fallback){double v;return double.TryParse(s,NumberStyles.Float,CultureInfo.InvariantCulture,out v)&&!Double.IsNaN(v)&&!Double.IsInfinity(v)?v:fallback;}
 static void Level(Settings s,string key,string title,double initial=0.5,double max=1,double step=.01){
   var g=GridOf(0,65);g.Width=258;
   var sl=new Slider{Minimum=0,Maximum=max,TickFrequency=step,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,Value=Num(s.Get(key),initial),VerticalAlignment=VerticalAlignment.Center,Foreground=B(amber),Template=slider};
   var t=T("",13,amber,true);t.HorizontalAlignment=HorizontalAlignment.Right;
   Action display=()=>t.Text=max==1?Math.Round(sl.Value*100,1)+"%":Math.Round(sl.Value,2).ToString();
   sl.ValueChanged+=(o,e)=>{s.Put(key,sl.Value.ToString("0.000000",CultureInfo.InvariantCulture));display();Update();};
   display();Put(g,sl,0);Put(g,t,1);Row(title,null,g);
 }
 static ControlTemplate slider;
 static ControlTemplate Template(string s){return (ControlTemplate)XamlReader.Parse("<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' "+s+"</ControlTemplate>");}
 static void Styles(){
   button=Template(@"TargetType='Button'><Border x:Name='surface' CornerRadius='7' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}' BorderThickness='1' BorderBrush='Transparent'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}'/></Border>
   <ControlTemplate.Triggers>
   <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='surface' Property='BorderBrush' Value='#8BA4ADBE'/></Trigger>
   <Trigger Property='IsPressed' Value='True'><Setter Property='Opacity' Value='.67'/></Trigger>
   <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='surface' Property='BorderBrush' Value='#FFB56F'/></Trigger>
   <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='.38'/></Trigger></ControlTemplate.Triggers>");
   slider=Template(@"TargetType='Slider'><Grid Height='28' Background='Transparent'><Border CornerRadius='2' Background='#50515D' Height='4'/><Track Name='PART_Track' Height='22'>
   <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Height='4' CornerRadius='2' Background='#FFB56F'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>
   <Track.Thumb><Thumb Width='17' Height='17' Cursor='Hand'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Fill='#FFB56F' Stroke='#353037' StrokeThickness='3'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
   <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Opacity='0'/></Track.IncreaseRepeatButton></Track></Grid>");
 }
 static void Update(){
   int changes=PendingCount;
   status.Text=changes>0?changes+(driverEdits.Count>0?" pending including NVIDIA / Save to apply":" pending / Save to apply"):"Local saves   •   "+ModeText();
   status.Foreground=B(Dirty?amber:dim);apply.IsEnabled=Dirty;
   foot.Text=HasPad?pad.name:"No controller connected";
 }
 static void Render(bool top=true){
   nav.Children.Clear();
   for(int i=0;i<pages.Length;i++){
     if(i==1||i==7)nav.Children.Add(new Border{Height=1,Background=B(line),Margin=new Thickness(12,13,12,13)});
     int k=i;bool active=page==i;
     var b=Btn("",()=>{page=k;Render();},active?"#3B302A":"Transparent");
     b.Height=41;b.Margin=new Thickness(0,2,0,2);b.Padding=new Thickness(0);b.HorizontalContentAlignment=HorizontalAlignment.Stretch;
     var c=GridOf(15,32,0);if(active)Put(c,new Border{CornerRadius=new CornerRadius(2),Width=3,Height=20,Background=B(amber),HorizontalAlignment=HorizontalAlignment.Left},0);
     Put(c,Icon(glyph[i],17,active?amber:dim),1);Put(c,T(pages[i],14,active?amber:text,active),2);b.Content=c;
     if(i==5&&!HasPad){b.IsEnabled=false;ToolTipService.SetShowOnDisabled(b,true);b.ToolTip="Connect an SDL-compatible controller.";}
     nav.Children.Add(b);
   }
   rows.Children.Clear();if(top)scroll.ScrollToTop();
   if(page!=0){rows.Children.Add(T(pages[page],27,text,true));}
   switch(page){
     case 0:Home();break;case 1:Display();break;case 2:Graphics();break;case 3:Mods();break;
     case 4:Keys();break;case 5:Controller();break;case 6:Sound();break;case 7:ProfilesPage();break;case 8:Health();break;
   }
   Update();
 }
}

