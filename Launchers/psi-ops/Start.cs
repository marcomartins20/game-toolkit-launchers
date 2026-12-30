using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
namespace Hub;
class Start:Application,IXamlMetadataProvider{
 Microsoft.UI.Xaml.XamlTypeInfo.XamlControlsXamlMetaDataProvider provider=new();
 public IXamlType GetXamlType(Type type)=>provider.GetXamlType(type);
 public IXamlType GetXamlType(string name)=>provider.GetXamlType(name);
 public XmlnsDefinition[] GetXmlnsDefinitions()=>provider.GetXmlnsDefinitions();
 Window w;
 [STAThread] static void Main(){
 WinRT.ComWrappersSupport.InitializeComWrappers();
 Application.Start(_=>{System.Threading.SynchronizationContext.SetSynchronizationContext(new Microsoft.UI.Dispatching.DispatcherQueueSynchronizationContext(Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread()));new Start();});}
 protected override void OnLaunched(LaunchActivatedEventArgs args){
 try{Resources.MergedDictionaries.Add(new Microsoft.UI.Xaml.Controls.XamlControlsResources());w=new Home();w.Activate();}
 catch(Exception e){System.IO.File.WriteAllText("LauncherUI/error.log",e.ToString());Exit();}}
}