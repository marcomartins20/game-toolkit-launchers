using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace Hub;
public partial class Home{
 static async System.Threading.Tasks.Task<string> ChannelTag(){
 var version=(await net.GetStringAsync("https://raw.githubusercontent.com/marcomartins20/game-toolkit-launchers/main/Launchers/deadpool/version.txt")).Trim();
 if(!Regex.IsMatch(version,@"^[0-9]+\.[0-9]+\.[0-9]+$"))throw new System.FormatException("Invalid launcher version");
 return "deadpool-v"+version;
 }
 string current,repo,prefix,host;
 bool onUpdates,refreshUpdates,checking,installing;

 static string Clean(string s)=>Regex.Replace(Regex.Replace(s??"","[ ]+/[ ]+"," / "),"[ ]{2,}"," ").Trim();
 void Configure(string name){
 current="1.2.0";repo="marcomartins20/game-toolkit-launchers";prefix="Deadpool-Toolkit-Launcher-";host="Deadpool Toolkit Launcher.exe";
 }
 void OpenUpdates(){if(waiting||installing)return;refreshUpdates=true;Send("page "+Array.IndexOf(last.pages,"Dependencies"));}
 const string GH="https://github.com/",DX="https://www.microsoft.com/en-us/download/details.aspx?id=35",VC="https://www.microsoft.com/en-us/download/details.aspx?id=26999";
 record Item(string name,string state,string version,string source,string url="",string feed="",bool mod=false);
 static string Ver(string file){
 try{var v=FileVersionInfo.GetVersionInfo(Path.GetFullPath(file));return v.FileMajorPart+v.FileMinorPart+v.FileBuildPart+v.FilePrivatePart==0?"Version unknown":$"{v.FileMajorPart}.{v.FileMinorPart}.{v.FileBuildPart}.{v.FilePrivatePart}";}catch{return "Version unknown";}}
 static string SystemFile(string n)=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),n);
 Item Files(string name,string list,string url="",string feed="",bool mod=false){
 var files=list.Split(' ');var hits=new List<string>();var src=new HashSet<string>();
 foreach(var file in files){
 var path=Path.Combine("Binaries",file);
 if(File.Exists(path))src.Add("Game");

 else if(!mod&&File.Exists(SystemFile(file))){path=SystemFile(file);src.Add("Windows x86");}
 else continue;
 hits.Add(Ver(path));}
 string state=hits.Count==0?"Missing":hits.Count<files.Length?"Partially installed":"Installed";
 return new(name,state,hits.Count==0?"":hits.OrderBy(x=>Parse(x)??new Version(0,0)).First(),string.Join(" + ",src),url,feed,mod);
 }
 static Version Parse(string v){var m=Regex.Match(v??"",@"\d+\.\d+(?:\.\d+){0,2}");return Version.TryParse(m.Value,out var x)?new Version(x.Major,x.Minor,Math.Max(0,x.Build),Math.Max(0,x.Revision)):null;}
 List<Item> Inventory(){
 var l=new List<Item>{new("Toolkit Launcher","Installed",current,"Portable",GH+repo+"/releases",repo)};
 l.Add(new("Built-in FOV",NativeInstalled()?"Installed":File.Exists(nativeDll)?"Unverified":"Missing",NativeInstalled()?"1.2.0":"Check ZIP","SkyforgerPT",GH+repo+"/tree/main/Launchers/deadpool","",true));
 l.Add(new("DxWrapper",ValidDx()?"Installed":File.Exists(dx)?"Unverified":"Missing",Ver(dx),"Bundled / x86",GH+"elishacloud/dxwrapper/releases","elishacloud/dxwrapper",true));
 var f=Wide();l.Add(new("Flawless Widescreen",f==null?"Missing":"Installed",f==null?"Optional":WideVersion(),f==null?"Optional / HUD and FOV":f.StartsWith(root)?"Game":"Windows",fw,"web",true));
 l.Add(new("Deadpool plugin",Plugin()?"Installed":"Missing",Plugin()?PluginVersion():"Optional","Flawless Widescreen",fw,"module",true));
 l.Add(Files("DirectX / x86","d3dx9_43.dll XINPUT1_3.dll",DX));
 l.Add(Files("Visual C++ 2010 / x86","MSVCP100.dll MSVCR100.dll",VC));
 l.Add(Files("PhysX / local","PhysXCore.dll PhysXLoader.dll PhysXExtensions.dll"));
 return l;}
 static readonly HttpClient net=new(){Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=350000000};
 static Home(){net.DefaultRequestHeaders.UserAgent.ParseAdd("SkyforgerPT-Toolkit/1.2");}
 string asset,digest,checkedAt="Check publisher versions online. Local detection works offline.";
 readonly Dictionary<string,string> results=new();
 static void Browse(string url){if(url.StartsWith("https://"))Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 StackPanel Pair(string a,string b)=>new(){Spacing=1,VerticalAlignment=VerticalAlignment.Center,Children={T(a,14,null,true),T(b,12,muted)}};
 void Tile(Grid grid)=>content.Children.Add(new Border{Background=Brush(19,250,250,255),CornerRadius=new CornerRadius(8),Padding=new Thickness(13,5,12,5),Child=grid});
 readonly List<Action> updateFields=new();
 void UpdateValues(){if(onUpdates&&!quit)foreach(var fn in updateFields)fn();}
 List<Item> UpdateList(){
 var list=Inventory();list.Insert(0,new Item("Deadpool",File.Exists(exe)?"Detected":"Missing",LocalBuild(),"Steam build ID","https://steamdb.info/app/224060/depots/","steam"));return list;}
 void Updates(){
 updateFields.Clear();
 var head=GridOf(0,-1);var stamp=T(checkedAt,12,muted);Put(head,stamp);var check=Btn(checking?"Checking...":"Check for updates",RunCheck);check.Width=156;check.IsEnabled=!checking;Put(head,check,1);content.Children.Add(head);
 updateFields.Add(()=>{stamp.Text=checkedAt;check.IsEnabled=!checking;check.Content=checking?"Checking...":"Check for updates";});
 string group="";
 foreach(var d in UpdateList()){
 string next=d.feed=="steam"?"GAME":d.name=="Toolkit Launcher"?"TOOLKIT LAUNCHER":d.mod?"MODS & PATCHES":"DEPENDENCIES";
 if(next!=group){content.Children.Add(T(next,12,accent,true));group=next;}
 var line=GridOf(0,142,154,156);line.ColumnSpacing=7;
 var remote=results.GetValueOrDefault(d.name,d.feed==""?"Local check only":"Not checked");
 bool missing=d.state!="Installed",update=remote.StartsWith("Update "),self=d.feed==repo;
 if(d.feed=="steam"){
 var build=T(remote,12,muted);Put(line,Pair(d.name,d.source));Put(line,Pair(d.state,d.version),1);Put(line,build,2);
 var details=Btn("Game details",()=>Send("page 6"));details.Width=156;Put(line,details,3);Tile(line);
 updateFields.Add(()=>{build.Text=checking?"Checking...":results.GetValueOrDefault(d.name,"Not checked");build.Foreground=build.Text.StartsWith("Update")?accent:muted;});continue;}
 var act=Btn(missing?(d.url==""?"Check files":d.name=="Deadpool plugin"?"Set up":"Download"):update?(self&&asset!=null?"Install update":"View update"):"Installed",()=>{if(self&&asset!=null)Install();else if(d.name=="Deadpool plugin")Send("page 4");else if(d.name=="Flawless Widescreen"&&missing)DownloadWide();else Browse(d.url);});
 act.Width=156;act.IsEnabled=d.state!="Unverified"&&!checking&&(missing||update)&&d.url!="";
 Put(line,Pair(d.name,d.source));Put(line,Pair(d.state,d.version),1);
 var status=T(remote,12,muted);Put(line,status,2);updateFields.Add(()=>{remote=results.GetValueOrDefault(d.name,d.feed==""?"Local check only":"Not checked");update=remote.StartsWith("Update ");status.Text=checking&&d.feed!=""?"Checking...":remote;status.Foreground=update?accent:muted;act.IsEnabled=d.state!="Unverified"&&!checking&&(missing||update)&&d.url!="";if(!missing)act.Content=update?(self&&asset!=null?"Install update":"View update"):"Installed";});Put(line,act,3);Tile(line);
 }
 UpdateValues();content.Children.Add(T("Use Dependencies for setup. Newer mods may require compatibility testing. See the project guide for sources.",12,muted));
 }
 async void RunCheck(){
 if(checking||waiting||installing||busy)return;checking=true;asset=null;results.Clear();
 try{
 var list=UpdateList();if(onUpdates){UpdateValues();}
 var all=await Task.WhenAll(list.Where(d=>d.feed!="").Select(async d=>(d.name,status:await Remote(d))));
 foreach(var x in all)results[x.name]=x.status;
 checkedAt="Last check "+DateTime.Now.ToString("dd MMM yyyy, HH:mm",System.Globalization.CultureInfo.InvariantCulture)+" / "+all.Count(x=>x.status=="Unavailable")+" unavailable";
 }catch{checkedAt="Check failed. Local files may be in use.";}finally{checking=false;if(onUpdates&&!quit){UpdateValues();}}
 }
 async Task<string> Remote(Item d){try{
 if(d.feed=="steam"){
 using var data=JsonDocument.Parse(await net.GetStringAsync("https://api.steamcmd.net/v1/info/224060"));
 var id=data.RootElement.GetProperty("data").GetProperty("224060").GetProperty("depots").GetProperty("branches").GetProperty("public").GetProperty("buildid").ToString();
 if(!uint.TryParse(id,out var live)||live==0)return "Unavailable";
 return !uint.TryParse(d.version,out var installed)?"Public "+id:live==installed?"Current / "+id:live>installed?"Update "+id:"Public "+id;}
 string remote;
 if(d.feed=="module"){var v2=ModuleVersion(System.Xml.Linq.XDocument.Parse(await net.GetStringAsync(catalog)));return v2=="Version unknown"?"Unavailable":v2==d.version?"Current / "+v2:"Published / "+v2;}
 if(d.feed=="web"){var html=await net.GetStringAsync(d.url);var m=Regex.Match(html,@"(?i)Current Version is\s*([\d.]+)");if(!m.Success)return "Unavailable";remote=m.Groups[1].Value;
 }else{
 string feed=d.feed.Replace("/tags/","/releases/tags/");if(feed==d.feed)feed+="/releases/latest";
 string channel=d.feed==repo?await ChannelTag():null;
 if(channel!=null)feed=repo+"/releases/tags/"+channel;
 using var j=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/"+feed));
 var root=j.RootElement;remote=root.GetProperty("tag_name").GetString();
 if(channel!=null){if(remote!=channel||root.GetProperty("draft").GetBoolean()||root.GetProperty("prerelease").GetBoolean())return "Unavailable";remote=channel.Substring("deadpool-".Length);}
 if(d.feed==repo&&Parse(remote)>Parse(current)){
 foreach(var a in root.GetProperty("assets").EnumerateArray()){
 string url=a.GetProperty("browser_download_url").GetString(),hash=a.GetProperty("digest").GetString()??"";
 if(url==GH+repo+"/releases/download/"+channel+"/"+prefix+channel.Substring("deadpool-v".Length)+".zip"&&Regex.IsMatch(hash,"^sha256:[a-f0-9]{64}$")){asset=url;digest=hash.Substring(7);break;}}}
 }
 var v=Parse(remote);if(v==null)return "Unavailable";
 var old=Parse(d.version);return (old==null?"Published ":v>old?"Update ":v==old?"Current / ":"Local newer / ")+Regex.Match(remote,@"\d+\.\d+(?:\.\d+){0,2}").Value;
 }catch{return "Unavailable";}}
 async void Install(){
 if(installing||busy||last.busy||waiting||asset==null)return;
 installing=true;main.IsHitTestVisible=false;
 try{
 info.Text="Downloading and verifying toolkit...";
 var data=await net.GetByteArrayAsync(asset);
 if(!Convert.ToHexString(SHA256.HashData(data)).Equals(digest,StringComparison.OrdinalIgnoreCase))throw new IOException("Package integrity check failed.");
 var stage=Path.GetFullPath(Path.Combine("LauncherUpdates",Guid.NewGuid().ToString("N")));Directory.CreateDirectory(stage);
 using(var z=new System.IO.Compression.ZipArchive(new MemoryStream(data))){
 foreach(string file in new[]{"Hub.dll","ToolkitUpdate.exe",host}){
 var entry=z.GetEntry(file==host?file:"LauncherUI/"+file)??throw new IOException("Manual update required.");
 if(entry.Length>40000000)throw new IOException("Unexpected file size.");using var source=entry.Open();using var target=File.Create(Path.Combine(stage,file));await source.CopyToAsync(target);}}
 File.Copy(@"LauncherUI\ToolkitUpdate.exe",Path.Combine(stage,"Apply.exe"));
 var start=new ProcessStartInfo(Path.Combine(stage,"Apply.exe")){UseShellExecute=false,WorkingDirectory=stage};
 start.ArgumentList.Add(Environment.ProcessId.ToString());start.ArgumentList.Add(host);
 Process.Start(start);installing=false;Send("quit");
 }catch(Exception e){info.Text=e.Message;installing=false;main.IsHitTestVisible=true;}
 }
}
