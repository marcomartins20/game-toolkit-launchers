using Microsoft.UI.Xaml;
namespace Hub;
public partial class App : Application {
 Window window;
 public App(){InitializeComponent();}
 protected override void OnLaunched(LaunchActivatedEventArgs args){
 try{window=new Home();window.Activate();}
 catch(System.Exception e){System.IO.File.WriteAllText("LauncherUI/error.log",e.ToString());Exit();}
 }
}