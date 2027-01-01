using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml.Linq;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace Hub;
public partial class Home{
 const string portable=@"Flawless Widescreen", moduleRoot=@"Flawless Widescreen\PluginCache\FWS_Plugins\Modules\Deadpool";
 const string profile=moduleRoot+@"\EnviromentState.xml", config=portable+@"\settings.xml";
 const string catalog="https://www.flawlesswidescreen.org/fws/publicrepo/FWS_Plugins/FWS_Plugins.fws";
 const string nativeDll=@"Components\DeadpoolFov.dll", report=@"LauncherUI\NativeFov.log";
 const string verifiedGame="24AD6CC666F967286209862BAAF0CD935C648A34826F8D881C5C4FEEAE562ABA";
 const string nativeHash="E6E3837C411C69D7032F227E3F9FF395849805801001AE85F4835964B8A1F9D3";
 static bool NativeInstalled()=>File.Exists(nativeDll)&&Hash(nativeDll)==nativeHash;
 static bool CameraSupported()=>File.Exists(exe)&&Hash(exe)==verifiedGame;
 static bool CameraFailed(){
  try{
   if(!File.Exists(report))return false;
   var lines=File.ReadAllLines(report);
   return !lines.Any(x=>x.StartsWith("Active /"))&&lines.Any(x=>x=="Camera unavailable"||x=="Unsupported camera layout"||x=="Camera did not load");
  }catch{return false;}
 }
 static void RecordCameraResult(double seconds){
  // A ready camera may legitimately see no ultrawide frames in a 16:9 session.
  try{
   if(seconds<20||!File.Exists(report))return;
   var lines=File.ReadAllLines(report);
   if(lines.Length==1&&lines[0]=="Starting camera / 1.2.0")File.AppendAllText(report,"Camera did not load"+Environment.NewLine);
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 bool PreferBuiltIn()=>opt.WideMode!="Flawless Widescreen"&&CameraSupported()&&
   (opt.WideMode=="Built-in FOV"||NativeInstalled()&&!CameraFailed());
 static string LastCamera(){
  if(CameraFailed())return "Camera unavailable. Automatic will use Flawless Widescreen. Select Built-in FOV to retry.";
  try{return File.ReadLines(report).LastOrDefault(l=>l.StartsWith("Active /"))??"No ultrawide sample recorded.";}
  catch{return "No ultrawide sample recorded.";}
 }
 static void SaveProfile(string path,string text){
  EnsureLocalPath(path);
  if(File.Exists(path)&&File.ReadAllText(path)==text)return;
  string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  string backup=Path.Combine("Backups","Widescreen",Path.GetFileName(path)+".original");
  EnsureLocalPath(backup);
  if(File.Exists(path)&&!File.Exists(backup)){
   Directory.CreateDirectory(Path.GetDirectoryName(backup));
   File.Copy(path,backup);
  }
  try{File.WriteAllText(temp,text);File.Move(temp,path,true);}
  finally{if(File.Exists(temp))File.Delete(temp);}
 }
 static string WithViewport(string xml){
  // FWS 1.0.15 writes an attribute starting with a number. Preserve the rest byte for byte.
  const string item="<Viewport PluginNameSpace=\"FWS_Plugins\" ModuleNameSpace=\"Deadpool\" Focus=\"true\"/>";
  if(!xml.Contains("<StartupState ")||!xml.Contains("StartMinimized=\""))throw new IOException("Unknown Flawless Widescreen settings. Back up your profile before resetting it.");
  xml=xml.Replace("StartMinimized=\"false\"","StartMinimized=\"true\"");
  if(Regex.IsMatch(xml,"<Viewport [^>]*ModuleNameSpace=\"Deadpool\""))return xml;
  if(xml.Contains("</OpenViewports>"))return xml.Replace("</OpenViewports>",item+"</OpenViewports>");
  string tabs="<OpenViewports>"+item+"</OpenViewports>";
  if(xml.Contains("</AppState>"))return xml.Replace("</AppState>",tabs+"</AppState>");
  var state=new Regex(@"<AppState([^<>]*)/>");
  if(!state.IsMatch(xml))throw new IOException("Missing Flawless Widescreen application state.");
  return state.Replace(xml,"<AppState$1>"+tabs+"</AppState>",1);
 }
 async Task<bool> PrepareWide(){
  if(FwsRunning())return true;
  if(!File.Exists(portable+@"\FlawlessWidescreen.exe"))throw new IOException("Managed sessions need the portable Flawless Widescreen folder from the release ZIP.");
  string xml=File.Exists(config)?File.ReadAllText(config):"";
  if(!xml.Contains("LicenceAgreed=\"true\"")){
   string license=File.ReadAllText(portable+@"\licences\FlawlessWidescreen.txt");
   var ask=new ContentDialog{Title="Flawless Widescreen / HaYDeN",Content=new ScrollViewer{MaxHeight=350,Content=T(license,14)},PrimaryButtonText="Accept and play",CloseButtonText="Cancel",XamlRoot=main.XamlRoot,RequestedTheme=ElementTheme.Dark};
   if(await ask.ShowAsync()!=ContentDialogResult.Primary)return false;
   if(xml=="")xml="<Configuration Schema=\"1.0\"><StartupSettings><StartupState FirstUse=\"false\" 1010_FirstUse=\"false\" LicenceAgreed=\"true\" StartMinimized=\"true\" StartWithWindows=\"false\" StartUpdateCheck=\"false\"/></StartupSettings><AppState CompactMode=\"false\"/></Configuration>";
   else xml=xml.Replace("LicenceAgreed=\"false\"","LicenceAgreed=\"true\"").Replace("FirstUse=\"true\"","FirstUse=\"false\"");
  }
  var state=File.Exists(profile)?XDocument.Load(profile):XDocument.Parse(
   "<StepState Schema=\"1.0\" NameSpace=\"Deadpool\"><StepStates><ViewportState LastStep=\"1\"/><StepState Step=\"1\"><ControlState/></StepState></StepStates></StepState>");
  var controls=state.Descendants("ControlState").FirstOrDefault()??throw new IOException("Unrecognized Deadpool control profile.");
  void Set(string id,string type,string prop,int value){
   var control=controls.Elements("Control").FirstOrDefault(x=>(string)x.Attribute("ID")==id);
   if(control==null){control=new XElement("Control",new XAttribute("ID",id),new XAttribute("Type",type));controls.Add(control);}
   var properties=control.Element(type+"Properties");
   if(properties==null){properties=new XElement(type+"Properties");control.Add(properties);}
   properties.SetAttributeValue(prop,value);
  }
  Set("CheckBox_Enable","CheckBox","CheckState",1);
  Set("CKFOVFix_Enable","CheckBox","CheckState",opt.FwsFov?1:0);
  Set("CKHUDFix_Enable","CheckBox","CheckState",opt.Hud?1:0);
  Set("VersionCombo","ComboBox","SelectedIndex",0);
  Set("FOVSlider","TrackBar","Position",opt.FwsFine);
  var next=WithViewport(xml);
  SaveProfile(profile,state.ToString());
  SaveProfile(config,next);
  return true;
 }
 static bool FwsRunning()=>Process.GetProcessesByName("FlawlessWidescreen").Length!=0;
 static string ModuleVersion(XDocument doc){
  var rev=doc.Descendants("Module").FirstOrDefault(n=>(string)n.Attribute("NameSpace")=="Deadpool")?.Element("SubVersion")?.Attribute("Release");
  return uint.TryParse(rev?.Value,out var n)?"Revision "+n:"Version unknown";
 }
 static string PluginVersion(){
  try{return ModuleVersion(XDocument.Load(Path.Combine(Path.GetDirectoryName(Wide()),@"Plugins\FWS_Plugins.fws")));}
  catch{return "Version unknown";}
 }
 // The 1.1 updater transfers just the interface and updater. Seed missing support files
 // from the verified release, never replace an existing component or follow links.
 static void EnsureLocalPath(string path){
  string parent=root;
  foreach(string part in path.Split('\\')){
   if(string.IsNullOrEmpty(part)||part=="."||part==".."||part.Contains(':')||part.Contains('/'))throw new IOException("Invalid support path.");
   parent=Path.Combine(parent,part);
   if(Link(parent)||new FileInfo(parent).LinkTarget!=null)throw new IOException("Linked component folders are unsupported.");
  }
 }
 static void EnsureSupport(){
  using var stream=typeof(Home).Assembly.GetManifestResourceStream("DeadpoolSupport");
  using var zip=new ZipArchive(stream,ZipArchiveMode.Read);
  bool running=FwsRunning();
  foreach(var entry in zip.Entries){
   string path=entry.FullName.Replace('/','\\');
   if(path!=currentDx&&path!=nativeDll&&!path.StartsWith(portable+"\\",StringComparison.Ordinal))throw new IOException("Unknown component.");
   if(path!=currentDx&&path!=nativeDll&&(running||!File.Exists(portable+@"\FlawlessWidescreen.exe")))continue;
   if(File.Exists(path))continue;
   EnsureLocalPath(path);
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{entry.ExtractToFile(temp);File.Move(temp,path);}
   finally{if(File.Exists(temp))File.Delete(temp);}
  }
 }
}
