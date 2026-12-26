using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Win32;
using Path=System.IO.Path;
using Brush=System.Windows.Media.Brush;

partial class Ultrawide {
    const string gold="#69E3F3",ink="#07151D",card="#112733",white="#F1F4F7",muted="#A8B6C5",green="#79DDC6";
    static Window win;
    static Grid layout;
    static StackPanel rows,nav;
    static ScrollViewer scroll;
    static TextBlock status,summary,folderText,sub,heading,note;
    static int page,weapon,profile;
    static bool ready;
    static string[] titles={"Display & camera","Graphics","Weapons","HUD & text","Audio","Mouse & input","dgVoodoo 2","Profiles & backups","Controller"};
    static string[] icons={"\uE7F4","\uE790","\uE71E","\uE8D2","\uE767","\uE765","\uE7F8","\uE8B7","\uE7FC"};
    static string[] info={
        "3440 × 1440 is the tested ultrawide mode. Other ultrawide resolutions are experimental.",
        "Your graphics driver or dgVoodoo may override these settings.",
        "Increase weapon FOV to make the weapon look smaller. Offsets use game units.",
        "Some fonts may still appear too large or too small in the game.",
        "If sounds are missing, try disabling EAX and 3D audio.",
        "Mouse settings are saved to the selected player profile.",
        "Output scaling is independent of the internal resolution. Adjust the FPS limit in Display & camera.",
        "Export your settings or restore a previous backup.","Test your controller here. Input is sent only to Pariah while the game has focus."};
    static string memory=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"PariahData","folder.txt");
    static Brush B(string hex){var b=(Brush)new BrushConverter().ConvertFromString(hex);b.Freeze();return b;}
    static TextBlock T(string s,double size=14,string color=white,bool bold=false){
        return new TextBlock{Text=s,FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
    }
    static void Place(Grid g,UIElement e,int col,int row=0){Grid.SetColumn(e,col);Grid.SetRow(e,row);g.Children.Add(e);}
    static Grid Col(params double[] sizes){
        var g=new Grid();foreach(double s in sizes)g.ColumnDefinitions.Add(new ColumnDefinition{Width=s==0?new GridLength(1,GridUnitType.Star):new GridLength(s)});return g;
    }
    static Border Box(UIElement child,string color,double radius=8,double pad=0){
        return new Border{Child=child,Background=B(color),CornerRadius=new CornerRadius(radius),Padding=new Thickness(pad)};
    }
    static void Try(Action a){try{a();}catch(Exception e){MessageBox.Show(e.Message,"Pariah Launcher",MessageBoxButton.OK,MessageBoxImage.Warning);}}
    static ControlTemplate buttonTemplate,sliderTemplate;
    static ControlTemplate Template(string s){return (ControlTemplate)XamlReader.Parse("<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' "+s+"</ControlTemplate>");}
    static Button Btn(string label,Action act,string background="#213D4C",string color=white){
        var b=new Button{Content=label,Background=B(background),Foreground=B(color),FontSize=13,FontWeight=FontWeights.SemiBold,Height=36,Padding=new Thickness(12,0,12,0),Margin=new Thickness(3),Cursor=Cursors.Hand,Template=buttonTemplate};
        b.Click+=(s,e)=>Try(act);return b;
    }
    static string Show(string s){
        switch(s){case "int":return "English";case "bestavailable":return "Automatic";case "d3d11_fl11_0":return "Direct3D 11";case "d3d12_fl11_0":return "Direct3D 12";case "True":return "On";case "False":return "Off";case "desktop":return "Desktop";case "unforced":return "Game default";case "appdriven":return "Application default";case "off":return "Off";case "stretched_ar":return "Keep aspect ratio";case "centered":return "Centered";case "stretched":return "Stretch";default:return s;}
    }
    static Button Drop(string text,string[] entries,Action<int> change,bool fps=false){
        Func<string,string> caption=x=>fps?(x=="0"?"Native  /  Uncapped":x+" FPS"):x=="5120 × 2160"?x+"   ·   5K2K":Show(x);
        Button b=null;
        b=Btn(caption(text)+"     ▾",()=>{
            var m=new ContextMenu{PlacementTarget=b,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,MinWidth=b.ActualWidth,Background=B(card),Foreground=B(white),BorderBrush=B("#445264")};
            for(int i=0;i<entries.Length;i++){
                int k=i;var item=new MenuItem{Header=caption(entries[i]),IsChecked=text==entries[i],Padding=new Thickness(10,6,16,6)};
                item.MouseEnter+=(s,e)=>item.Foreground=B(ink);
                item.MouseLeave+=(s,e)=>item.Foreground=B(white);
                item.Click+=(s,e)=>Try(()=>change(k));m.Items.Add(item);
            }
            m.IsOpen=true;});b.Tag=new NativeChoice{list=entries.Select(caption).ToArray(),index=Array.IndexOf(entries,text),set=change};return b;
    }
    static void Update(){
        if(!ready)return;
        int n=opts.Values.Count(o=>o.Dirty);
        status.Text=n==1?"1 unsaved change":n>0?n+" unsaved changes":forcePreset?"Ultrawide preset selected":"Settings loaded";
        status.Foreground=B(n>0||forcePreset?gold:green);
        summary.Text=opts["res"].value+"     /     "+opts["camera"].value+"° FOV";
        if(page==0)sub.Text=opts["res"].value=="5120 × 2160"?"Native 5K2K is untested. Keep 3440 × 1440 to use display scaling.":info[0];
    }
    static void Section(string title){
        var t=T(title,11,gold,true);t.Margin=new Thickness(2,14,0,8);rows.Children.Add(t);
    }
    static void Row(Option o){
        var g=Col(0,304,35);g.Height=46;
        var label=T(o.label,14);label.ToolTip=o.key??o.label;Place(g,label,0);
        var reset=Btn("↶",()=>{o.value=o.original;Render(false);},"Transparent",muted);
        reset.ToolTip="Reset to saved value";reset.Padding=new Thickness(0);reset.FontSize=19;Place(g,reset,2);
        Action dirty=()=>{label.Foreground=B(o.Dirty?gold:white);reset.Opacity=o.Dirty?1:.35;Update();};
        if(o.id==game+"/UseJoystick"&&PV("Enabled")=="True"){g.IsEnabled=false;label.Text="Native joystick (forced off)";}if(o.choices!=null){
            Button b;
            if(o.choices.Length==2&&(o.choices[0]=="True"||o.choices[0]=="1")){
                bool on=g.IsEnabled&&o.value==o.choices[0];
                b=Btn(on?"●   On":"○   Off",()=>{o.value=o.choices[on?1:0];Render(false);},on?"#104B50":"#263E4B",on?green:muted);b.Width=93;
                var track=new Grid{Width=38,Height=20};
                track.Children.Add(new Border{CornerRadius=new CornerRadius(10),Background=B(on?gold:"#597382")});
                track.Children.Add(new Ellipse{Width=14,Height=14,Fill=B(on?ink:white),Margin=new Thickness(3),HorizontalAlignment=on?HorizontalAlignment.Right:HorizontalAlignment.Left});
                b.Background=Brushes.Transparent;b.Padding=new Thickness(0);b.Content=track;b.Tag=on;
                System.Windows.Automation.AutomationProperties.SetName(b,o.label+(on?" on":" off"));
            }else{b=Drop(o.value,o.choices,i=>{o.value=o.choices[i];Render(false);},o.key=="FPSLimit");b.Width=221;}
            b.HorizontalAlignment=HorizontalAlignment.Right;Place(g,b,1);
        }else{
            var controls=Col(0,33,78,33);
            var slider=new Slider{Minimum=o.min,Maximum=o.max,Value=o.Number,TickFrequency=o.step,SmallChange=o.step,LargeChange=o.step*5,IsSnapToTickEnabled=true,IsMoveToPointEnabled=true,VerticalAlignment=VerticalAlignment.Center,Template=sliderTemplate,Margin=new Thickness(0,0,9,0)};
            var val=T("",13,white,true);val.HorizontalAlignment=HorizontalAlignment.Center;
            Action display=()=>{val.Text=o.Number.ToString(o.step>=1?"0":o.step<.001?"0.0000":o.step<.01?"0.000":"0.##",inv)+o.unit;val.ToolTip=o.value;dirty();};
            slider.ValueChanged+=(s,e)=>{o.value=F(Math.Round(slider.Value,5));display();if(page==3)Sample();};
            var minus=Btn("−",()=>slider.Value=Math.Max(o.min,Math.Round(slider.Value-o.step,5)));
            var plus=Btn("+",()=>slider.Value=Math.Min(o.max,Math.Round(slider.Value+o.step,5)));
            minus.Padding=plus.Padding=new Thickness(0);minus.Height=plus.Height=26;
            Place(controls,slider,0);Place(controls,minus,1);Place(controls,val,2);Place(controls,plus,3);Place(g,controls,1);display();
        }
        dirty();
        var box=Box(g,card,6);box.Padding=new Thickness(15,1,7,1);box.Margin=new Thickness(0,0,0,3);rows.Children.Add(box);
    }
    static TextBlock sampleTitle,sampleOption,sampleGoal,sampleMsg,sampleBack;
    static void Sample(){
        if(sampleTitle==null)return;
        sampleTitle.FontSize=30*opts["title"].Number;
        sampleOption.FontSize=30*opts["options"].Number;
        sampleGoal.FontSize=30*opts["objectives"].Number;
        sampleMsg.FontSize=10*opts["messages"].Number;
        sampleBack.FontSize=Math.Max(8,30*opts["back"].Number);
    }
    static void Controls(int p){
        foreach(var o in opts.Values.Where(o=>o.page==p))Row(o);
    }
    static void Render(bool top=true){
        Artwork();nav.Children.Clear();
        for(int i=0;i<titles.Length;i++){
            int k=new[]{0,1,2,3,4,5,8,6,7}[i];bool active=page==k;
            var b=Btn("",()=>{if(ready){page=k;Render();}},active?"#164353":"Transparent",active?gold:muted);
            var line=Col(30,0);var ico=T(icons[k],16,active?gold:muted);ico.FontFamily=new FontFamily("Segoe MDL2 Assets");Place(line,ico,0);Place(line,T(titles[k],14,active?gold:muted,active),1);
            if(k==8&&!connected){b.IsEnabled=false;b.Opacity=.4;b.ToolTip="Connect a controller to edit its bindings.";ToolTipService.SetShowOnDisabled(b,true);}
            b.Content=line;b.Height=38;b.HorizontalContentAlignment=HorizontalAlignment.Stretch;nav.Children.Add(b);
        }
        rows.Children.Clear();if(top)scroll.ScrollToTop();
        if(!ready){
            heading.Text="Select your installation";sub.Text="Select Pariah.exe in the System folder.";
            rows.Children.Add(Btn("Browse for Pariah.exe",Browse,gold,ink));status.Text="Waiting for game folder";summary.Text="PARIAH     /     PC 1.03";return;
        }
        heading.Text=titles[page];sub.Text=info[page];folderText.Text=Path.GetFileName(root.TrimEnd(Path.DirectorySeparatorChar));folderText.ToolTip=root;
        note.Text="●   Local saves     /     "+(wrap?"dgVoodoo 2":"Direct3D 8");
        if(page==8){PadPage();}else if(page==0){
            Section("DISPLAY");
            foreach(var o in opts.Values.Where(o=>o.page==0&&o.id!="camera"))Row(o);
            Section("CAMERA  /  CAMPAIGN");Row(opts["camera"]);
        }else if(page==2){
            Section("FIRST-PERSON MODEL");
            rows.Children.Add(Drop(weapons[weapon],weapons,i=>{weapon=i;Render();}));
            for(int i=0;i<4;i++)Row(opts["w"+weapon+"."+i]);
            rows.Children.Add(Btn("Reset weapon to ultrawide preset",()=>{for(int j=0;j<4;j++){var o=opts["w"+weapon+"."+j];o.value=o.Normalize(o.preset);}Render(false);}));
        }else if(page==3){
            var s=new StackPanel();
            var a=Col(0,0);Place(a,sampleTitle=T("Paused",18,white,true),0);Place(a,sampleMsg=T("Ammo picked up",14,muted),1);
            s.Children.Add(a);s.Children.Add(sampleOption=T("Resume game"));
            var c=Col(0,110);Place(c,sampleGoal=T("Current objectives",16,gold),0);Place(c,sampleBack=T("Back"),1);s.Children.Add(c);
            Section("TEXT PREVIEW");rows.Children.Add(Box(s,"#0C1117",7,14));Sample();
            Section("MENUS & MESSAGES");
            foreach(string k in new[]{"options","title","objectives","back","messages"})Row(opts[k]);
            Section("INDICATORS");foreach(var o in opts.Values.Where(o=>o.page==3&&(o.file!=null||o.id=="bar"||o.id=="ammo")))Row(o);
        }else if(page==5){
            Section("DEVICES");foreach(var o in opts.Values.Where(o=>o.page==5&&o.file==game))Row(o);
            if(profiles.Count>0){
                Section("MOUSE  /  LOCAL PROFILE");
                rows.Children.Add(Drop(profiles[profile],profiles.ToArray(),i=>{profile=i;Render(false);}));
                foreach(var o in opts.Values.Where(o=>o.page==5&&o.file==profiles[profile]))Row(o);
            }
        }else if(page==6&&!wrap){
            WrapperControls();
            rows.Children.Add(T("Enables borderless mode, output scaling and FPS limits.",14,muted));
        }else if(page==7){
            Section("PORTABLE SAVES");
            var saveRow=Col(0,0);
            Place(saveRow,Btn("Open local saves",OpenSaves),0);
            Place(saveRow,Btn("Back up campaign",()=>{ClosedGame();Snapshot();Render();status.Text=CampaignCopies().Length>0?"Campaign backup up to date.":"No campaign saves found.";}),1);
            rows.Children.Add(saveRow);
            var history=CampaignCopies();
            if(history.Length>0)rows.Children.Add(Drop("Restore campaign…",history.Select(x=>Path.GetFileName(x)).ToArray(),i=>RestoreCampaign(history[i])));
            rows.Children.Add(T("Campaign progress stays in Saves. Profiles and settings stay in System.",12,muted));
            Section("PRESETS");
            rows.Children.Add(Btn("Apply ultrawide preset",()=>{Preset();Render();}));
            var duo=Col(0,0);Place(duo,Btn("Export profile…",Export),0);Place(duo,Btn("Import profile…",Import),1);rows.Children.Add(duo);
            rows.Children.Add(T("Exported profiles exclude player names and individual mouse settings.",12,muted));
            Section("LAUNCHER BACKUPS");
            string[] backups=Copies();
            if(backups.Length==0)rows.Children.Add(T("Your first saved change creates an automatic backup.",14,muted));
            foreach(string path in backups){
                string selected=path;
                rows.Children.Add(Btn("Restore    "+Path.GetFileName(path).Substring(14),()=>Restore(selected)));
            }
        }else {if(page==4)AudioControls();Section(page==1?"IMAGE & RENDERING":page==4?"MIX & DEVICE":"DIRECTX OUTPUT");Controls(page);if(page==6)WrapperControls();}
        Update();
    }
}

