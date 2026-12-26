using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Reflection;
using Microsoft.Win32;

partial class Ultrawide {
    static bool Confirm(string msg){
        return MessageBox.Show(win,msg,"Pariah  /  Configurator",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;
    }
    static bool Discard(){return !ready||(!forcePreset&&!opts.Values.Any(o=>o.Dirty))||Confirm("Discard unsaved changes?");}
    static void Open(string path){
        ready=false;profile=0;
        try{
            LoadGame(path);ready=true;
            int idx=profiles.FindIndex(n=>!n.Equals("DefUser.ini",StringComparison.OrdinalIgnoreCase)&&!n.Equals("User.ini",StringComparison.OrdinalIgnoreCase));
            if(idx>=0)profile=idx;
        }finally{Render();}
    }
    static void Browse(){
        if(!Discard())return;
        var dialog=new OpenFileDialog{Title="Select System\\Pariah.exe",Filter="Pariah|Pariah.exe"};
        if(dialog.ShowDialog(win)!=true)return;
        var dir=Directory.GetParent(Path.GetDirectoryName(dialog.FileName));
        if(dir==null||!Path.GetFileName(Path.GetDirectoryName(dialog.FileName)).Equals("System",StringComparison.OrdinalIgnoreCase))throw new Exception("Select System\\Pariah.exe.");
        Open(dir.FullName);
        if(!Path.GetFullPath(dialog.FileName).Equals(FileAt("Pariah.exe"),StringComparison.OrdinalIgnoreCase))throw new Exception("Invalid file.");
        Directory.CreateDirectory(Path.GetDirectoryName(memory));File.WriteAllText(memory,root);
    }
    static void Export(){
        var d=new SaveFileDialog{Filter="Pariah profile|*.pariah",FileName="Ultrawide.pariah",AddExtension=true};
        if(d.ShowDialog(win)==true){
            if(!d.FileName.EndsWith(".pariah",StringComparison.OrdinalIgnoreCase))throw new Exception("Use the .pariah extension.");
            ExportProfile(d.FileName);
        }
    }
    static void Import(){
        var d=new OpenFileDialog{Filter="Pariah profile|*.pariah"};
        if(d.ShowDialog(win)==true){ImportProfile(d.FileName);Render();}
    }
    static void Restore(string path){
        if(!Discard())return;
        ClosedGame();RestorePlan(path);
        if(after.Count==0){status.Text="The current files already match this backup.";return;}
        if(!Confirm("Restore these files from the selected backup?\n\n"+String.Join("\n",after.Keys)+"\n\nThe current files will also be backed up."))return;
        ClosedGame();Apply();Open(root);status.Text="Backup restored.";
    }
    static void Save(bool start){
        if(!ready){Browse();return;}
        ClosedGame();Prepare();
        if(after.Count!=0){
            if(!Confirm("Save changes to "+root+"?\n\n"+String.Join("\n",after.Keys)+"\n\nA backup will be created before saving."+(start?" The game will start after saving.":"")))return;
            ClosedGame();Apply();Open(root);status.Text="Saved and backed up.";status.ToolTip=lastBackup;
        }else{Open(root);status.Text="Up to date.";}
        if(start){
            CheckPath(FileAt("Pariah.exe"));ClosedGame();
            bool fix=PV("Enabled")=="True";if(fix)Pad.Init();
            var child=Process.Start(new ProcessStartInfo(FileAt("Pariah.exe")){WorkingDirectory=system,UseShellExecute=false});
            if(fix){playing=child;running=true;win.IsEnabled=false;}else child.Dispose();
            win.WindowState=WindowState.Minimized;
        }
    }
    static void Build(){
        buttonTemplate=Template(@"TargetType='Button'>
        <Border x:Name='surface' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' CornerRadius='6' Padding='{TemplateBinding Padding}' Background='{TemplateBinding Background}'>
        <ContentPresenter VerticalAlignment='Center' HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}'/></Border>
        <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter Property='Opacity' Value='0.76'/></Trigger>
        <Trigger Property='IsKeyboardFocused' Value='True'><Setter Property='BorderBrush' Value='Orange'/><Setter TargetName='surface' Property='BorderThickness' Value='1'/><Setter TargetName='surface' Property='BorderBrush' Value='#FFB44B'/></Trigger>
        <Trigger Property='IsPressed' Value='True'><Setter Property='Opacity' Value='0.5'/></Trigger></ControlTemplate.Triggers>");
        sliderTemplate=Template(@"TargetType='Slider'><Grid Height='28' Background='Transparent'>
        <Border Background='#394756' CornerRadius='2' Height='4'/>
        <Track Name='PART_Track' VerticalAlignment='Center' Height='22'>
        <Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='#FFB44B' Height='4' CornerRadius='2'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton>
        <Track.Thumb><Thumb Width='14' Height='14' Cursor='Hand'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Fill='#FFBF60' Stroke='#FFE4B2'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
        <Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Opacity='0'/></Track.IncreaseRepeatButton></Track></Grid>");
        win=new Window{Title="Pariah Ultrawide Launcher v1.1",Width=Math.Min(1060,SystemParameters.WorkArea.Width),Height=Math.Min(770,SystemParameters.WorkArea.Height),MinWidth=860,MinHeight=590,WindowStartupLocation=WindowStartupLocation.CenterScreen,Background=B(ink),FontFamily=new FontFamily("Segoe UI")};
        win.Closing+=(s,e)=>{if(!Discard())e.Cancel=true;};
        layout=Col(216,0);layout.Background=B(ink);win.Content=layout;
        layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
        layout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(74)});
        var sidebar=new DockPanel{Margin=new Thickness(13,0,13,16)};
        var logo=new StackPanel{Margin=new Thickness(14,24,0,22)};
        logo.Children.Add(T("P A R I A H",26,white,true));logo.Children.Add(T("U L T R A W I D E     /     1 . 1",10,gold,true));
        DockPanel.SetDock(logo,Dock.Top);sidebar.Children.Add(logo);
        var foot=new StackPanel();var gamePath=T("INSTALLATION",10,muted,true);gamePath.Margin=new Thickness(7,0,0,5);foot.Children.Add(gamePath);
        folderText=T("Game folder",12,white);folderText.Margin=new Thickness(7,0,0,8);foot.Children.Add(folderText);
        foot.Children.Add(Btn("Select game…",Browse));DockPanel.SetDock(foot,Dock.Bottom);sidebar.Children.Add(foot);
        nav=new StackPanel();sidebar.Children.Add(new ScrollViewer{Content=nav,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});Place(layout,Box(sidebar,"#141B23",0),0);
        var body=new DockPanel();Place(layout,body,1);
        var hero=new Grid{Height=132,ClipToBounds=true};
        var photo=new BitmapImage();photo.BeginInit();photo.CacheOption=BitmapCacheOption.OnLoad;
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("cover.jpg")){photo.StreamSource=stream;photo.EndInit();}
        hero.Children.Add(new Image{Source=photo,Stretch=Stretch.UniformToFill});
        hero.Children.Add(new Border{Background=new LinearGradientBrush(Color.FromArgb(248,13,19,26),Color.FromArgb(55,13,19,26),0)});
        var heroText=new StackPanel{Margin=new Thickness(29,0,0,0),VerticalAlignment=VerticalAlignment.Center};
        heroText.Children.Add(T("LAUNCHER  1.1    /    PARIAH  1.03",11,gold,true));
        summary=T("PARIAH",29,white,true);summary.Margin=new Thickness(0,4,0,5);heroText.Children.Add(summary);
        note=T("Select the game folder",12,green,true);heroText.Children.Add(note);hero.Children.Add(heroText);
        DockPanel.SetDock(hero,Dock.Top);body.Children.Add(hero);
        var header=new StackPanel{Margin=new Thickness(28,16,24,6)};header.Children.Add(heading=T("",23,white,true));
        sub=T("",13,muted);sub.TextWrapping=TextWrapping.Wrap;sub.Margin=new Thickness(0,4,0,0);header.Children.Add(sub);
        DockPanel.SetDock(header,Dock.Top);body.Children.Add(header);
        rows=new StackPanel{Margin=new Thickness(28,2,24,18)};scroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=rows,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};body.Children.Add(scroll);
        var bottom=Col(0,115,118,184);bottom.Margin=new Thickness(25,0,22,0);status=T("",13,green,true);Place(bottom,status,0);
        Place(bottom,Btn("Reload",()=>{if(ready&&Discard())Open(root);},"Transparent",muted),1);
        Place(bottom,Btn("Save",()=>Save(false)),2);
        Place(bottom,Btn("▶    Save & play",()=>Save(true),gold,ink),3);
        var bottomBox=Box(bottom,"#161D26",0);Grid.SetColumnSpan(bottomBox,2);Place(layout,bottomBox,0,1);
        Render();
    }
    [STAThread] static void Main(string[] args){
        var app=new Application();
        try{
            Build();
            string dir=AppDomain.CurrentDomain.BaseDirectory;
            string candidate=args.Length>0?args[0]:File.Exists(Path.Combine(dir,"System","Pariah.exe"))?dir:File.Exists(memory)?File.ReadAllText(memory):null;
            if(candidate!=null&&Directory.Exists(candidate))Try(()=>Open(candidate));
            StartTimer();app.Run(win);
        }catch(Exception e){MessageBox.Show(e.Message,"Pariah");}
    }
}