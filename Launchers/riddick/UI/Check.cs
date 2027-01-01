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
 var version=(await net.GetStringAsync("https://raw.githubusercontent.com/marcomartins20/game-toolkit-launchers/main/Launchers/riddick/version.txt")).Trim();
 if(!Regex.IsMatch(version,@"^[0-9]+\.[0-9]+\.[0-9]+$"))throw new System.FormatException("Invalid launcher version");
 return "riddick-v"+version;
 }
 string current,repo,prefix,host;int game;
 bool onUpdates,refreshUpdates,checking,installing;
 List<List<Field>> dependencies;
 static string Clean(string s)=>Regex.Replace(Regex.Replace(s??"","[ ]+/[ ]+"," / "),"[ ]{2,}"," ").Trim();
 bool partialInstall;
 void Configure(string name,string adapter){
 game=name.Contains("Parallel")?0:name.Contains("Francisco")?1:name=="Pariah"?2:3;
 current=new[]{"1.3","1.4","1.3","1.2.2"}[game];
 // The 1.1 updater could replace the interface but left the original game adapter in place.
 partialInstall=game==3&&Parse(adapter)<Parse(current);
 repo="marcomartins20/game-toolkit-launchers";
 prefix=new[]{"DPL","DSF","Pariah","Riddick"}[game]+"-Toolkit-Launcher-";
 host=new[]{"Driver PL","Driver SF","Pariah","Riddick"}[game]+" Toolkit Launcher.exe";
 }
 void OpenUpdates(){if(waiting||installing)return;refreshUpdates=true;Send("page "+Array.IndexOf(last.pages,"Dependencies"));}
 const string GH="https://github.com/",DX="https://www.microsoft.com/en-us/download/details.aspx?id=35",VC="https://aka.ms/vs/17/release/vc_redist.x86.exe";
 record Item(string name,string state,string version,string source,string url="",string feed="",bool mod=false);
 static string Ver(string file){
 try{var v=FileVersionInfo.GetVersionInfo(Path.GetFullPath(file));return v.FileMajorPart+v.FileMinorPart+v.FileBuildPart+v.FilePrivatePart==0?"Version unknown":$"{v.FileMajorPart}.{v.FileMinorPart}.{v.FileBuildPart}.{v.FilePrivatePart}";}catch{return "Version unknown";}}
 static string SystemFile(string n)=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),n);
 Item Files(string name,string list,string url="",string feed="",bool mod=false){
 var files=list.Split(' ');var hits=new List<string>();var src=new HashSet<string>();
 foreach(var file in files){
 var path=game==2?@"System\"+file:game==3?@"System\Win32_x86\"+file:file;
 if(File.Exists(path))src.Add("Game");
 else if(File.Exists(path+".off")){path+=".off";src.Add("Game / disabled");}
 else if(!mod&&File.Exists(SystemFile(file))){path=SystemFile(file);src.Add("Windows x86");}
 else continue;
 hits.Add(Ver(path));}
 string state=hits.Count==0?"Missing":hits.Count<files.Length?"Partially installed":"Installed";
 return new(name,state,hits.Count==0?"":hits.OrderBy(x=>Parse(x)??new Version(0,0)).First(),string.Join(" + ",src),url,feed,mod);
 }
 static Version Parse(string v){var m=Regex.Match(v??"",@"\d+\.\d+(?:\.\d+){0,2}");return Version.TryParse(m.Value,out var x)?new Version(x.Major,x.Minor,Math.Max(0,x.Build),Math.Max(0,x.Revision)):null;}
 List<Item> Inventory(){
 var l=new List<Item>{new("Toolkit Launcher",partialInstall?"Incomplete":"Installed",partialInstall?"Earlier build":current,"Portable",GH+repo+"/releases",repo)};
 if(game==0){
 l.Add(Files("Widescreen Fix",@"scripts\DriverParallelLines.WidescreenFix.asi",GH+"ThirteenAG/WidescreenFixesPack/releases/tag/driverpl","ThirteenAG/WidescreenFixesPack/tags/driverpl",true));
 l.Add(Files("ASI Loader","dinput8.dll",GH+"ThirteenAG/Ultimate-ASI-Loader/releases","ThirteenAG/Ultimate-ASI-Loader",true));
 l.Add(Files("DxWrapper",@"scripts\dxwrapper.asi",GH+"elishacloud/dxwrapper/releases","elishacloud/dxwrapper",true));
 l.Add(Files("DSOAL","dsound.dll",GH+"kcat/dsoal","kcat/dsoal",true));
 l.Add(Files("OpenAL Soft","dsoal-aldrv.dll",GH+"kcat/openal-soft","kcat/openal-soft",true));}
 if(game==1){
 string[] names={"Ultrawide fix","Shiny Roads","Uplay & Deluxe events","Post Process Re-Enabled","Character skin and cloth"};
 string[] urls={"https://community.pcgamingwiki.com/files/file/1987-driver-san-francisco-ultrawide-fix/","https://www.nexusmods.com/driversanfrancisco/mods/14","https://community.pcgamingwiki.com/files/file/3323-driver-san-francisco-uplay-deluxe-events/","https://www.nexusmods.com/driversanfrancisco/mods/6","https://www.nexusmods.com/driversanfrancisco/mods/13"};
 for(int i=0;i<5;i++){
 var row=dependencies?.FirstOrDefault(r=>r.FirstOrDefault()?.text==names[i]);var v=row?.ElementAtOrDefault(1)?.text??"";
 string state=v=="Active"||v=="Included"||v.StartsWith("Available")?"Installed":v.StartsWith("Optional")?"Missing":"Unverified";
 l.Add(new(names[i],state,state=="Missing"?"":"Version unknown",v=="Active"?"Active":v=="Included"?"Bundled":v.StartsWith("Available")?"Stored / disabled":"Optional",urls[i],"web",true));}
 l.Add(new("DxWrapper","Installed","Version unknown","Bundled",GH+"elishacloud/dxwrapper/releases","elishacloud/dxwrapper",true));}
 if(game==2){
 var wrapper=Files("dgVoodoo 2","D3D8.dll",GH+"dege-diosg/dgVoodoo2/releases","dege-diosg/dgVoodoo2",true);
 l.Add(wrapper.state=="Installed"&&File.Exists(@"System\dgVoodoo.conf")?wrapper with{version=FileVersionInfo.GetVersionInfo(Path.GetFullPath(@"System\D3D8.dll")).ProductVersion??wrapper.version,source="Game"}:wrapper with{state="Missing",version="",source="Optional"});
 var al=Files("Creative ALchemy","dsound.dll","https://support.creative.com/downloads/download.aspx?nDownloadId=13175","",true);l.Add(al);}
 if(game==3){
 var dir=@"System\Win32_x86";bool cube=File.Exists(@"RiddickData\CubeUW.files")||new[]{dir,dir+@"\scripts",dir+@"\plugins"}.Where(Directory.Exists).Any(d=>Directory.EnumerateFiles(d).Any(f=>Regex.IsMatch(Path.GetFileName(f),@"(?i)cube.*uw.*\.(asi|ini|toml|cfg|json)$")));
 l.Add(new("CUbe UW",cube?"Installed":"Missing",cube?"Version unknown":"","Optional","https://www.nexusmods.com/chroniclesofriddickassaultondarkathena/mods/7","web",true));}
 if(game>=2)l.Add(new("SDL","Installed","3.4.22","Bundled",GH+"libsdl-org/SDL/releases","libsdl-org/SDL",true));
 string files=new[]{"d3dx9_30.dll d3dx9_43.dll xinput1_2.dll","d3dx9_36.dll xinput1_3.dll d3dx9_43.dll","d3d8.dll dsound.dll dinput8.dll","xinput1_3.dll"}[game];
 l.Add(Files(game==2?"Graphics and input":"Legacy DirectX",files,DX));
 if(game==0)l.Add(Files("Visual C++ x86","vcruntime140.dll msvcp140.dll msvcp140_atomic_wait.dll",VC,"vc"));
 if(game==3)l.Add(Files("OpenGL and audio","opengl32.dll dsound.dll dinput.dll"));
 var framework=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),@"Microsoft.NET\Framework\v4.0.30319\clr.dll");
 l.Add(new(".NET Framework",File.Exists(framework)?"Installed":"Missing",Ver(framework),"Windows","https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48"));
 return l;
 }
 static readonly HttpClient net=new(){Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=350000000};
 static Home(){net.DefaultRequestHeaders.UserAgent.ParseAdd("SkyforgerPT-Toolkit/1.0");}
 string asset,digest,checkedAt="Check publisher versions online. Local detection works offline.";
 readonly Dictionary<string,string> results=new();
 static string Name(string name)=>name.Split(" / ")[0];
 bool RenderDependency(List<Field> fields){
 var name=Clean(fields.FirstOrDefault()?.text);if(name=="Windows App SDK"||name=="System check")return true;
 var row=Inventory().FirstOrDefault(d=>name.StartsWith(d.name,StringComparison.OrdinalIgnoreCase)||name=="Visual C++ v14 / x86"&&d.feed=="vc"||name=="Graphics, sound and input"&&d.name=="Graphics and input"||name=="OpenGL, sound and input"&&d.name=="OpenGL and audio"||name=="dgVoodoo 2.87.8"&&d.name=="dgVoodoo 2"||name=="DriverParallelLines.WidescreenFix.asi"&&d.name=="Widescreen Fix"||name=="dinput8.dll"&&d.name=="ASI Loader"||name=="dsound.dll"&&d.name=="DSOAL"||name=="dsoal-aldrv.dll"&&d.name=="OpenAL Soft");
 if(row==null){
 if(name=="Game executable"||name=="Pariah"){var path=new[]{"DriverParallelLines.exe","Driver.exe",@"System\Pariah.exe",@"System\Win32_x86\DarkAthena.exe"}[game];row=new("Game executable",File.Exists(path)?"Installed":"Missing",Ver(path),path);}
 else if(name=="Bundled mods"&&!fields.Any(f=>f.kind=="button"&&f.enabled))return true;
 else return false;}
 var actions=fields.Where(f=>f.kind=="button").ToArray();
 bool installed=row.state=="Installed";
 var actionBar=new StackPanel{Spacing=6,Orientation=Orientation.Horizontal};
 if(installed||actions.Length==0){
 var b=Btn(installed?"Installed":row.url==""?"Check files":"Download",()=>Browse(row.url));b.Width=156;b.IsEnabled=!installed&&row.url!="";actionBar.Children.Add(b);}
 else foreach(var f in actions){var c=Make(f with{text=f.text.TrimEnd('.')});c.Width=156;c.IsEnabled=f.enabled;actionBar.Children.Add(c);}
 var grid=GridOf(0,-1);
 var detail=string.Join(" / ",new[]{row.state,row.version,row.source}.Where(x=>x!=""));
 Put(grid,Pair(row.name,detail));Put(grid,actionBar,1);Tile(grid);return true;
 }
 static void Browse(string url){if(url.StartsWith("https://"))Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
 StackPanel Pair(string a,string b)=>new(){Spacing=1,VerticalAlignment=VerticalAlignment.Center,Children={T(a,14,null,true),T(b,12,muted)}};
 void Tile(Grid grid)=>content.Children.Add(new Border{Background=Brush(19,250,250,255),CornerRadius=new CornerRadius(8),Padding=new Thickness(13,5,12,5),Child=grid});
 void Updates(){
 if(partialInstall)content.Children.Add(T("Check for updates and select Finish update to replace the older executable. You can also extract the full Riddick ZIP with the launcher closed.",13,accent));
 var head=GridOf(0,-1);Put(head,T(checkedAt,12,muted));var check=Btn(checking?"Checking...":"Check for updates",RunCheck);check.Width=156;check.IsEnabled=!checking;Put(head,check,1);content.Children.Add(head);
 string group="";
 foreach(var d in Inventory()){
 string next=d.name=="Toolkit Launcher"?"TOOLKIT LAUNCHER":d.mod?"MODS & PATCHES":"DEPENDENCIES";
 if(next!=group){content.Children.Add(T(next,12,accent,true));group=next;}
 var line=GridOf(0,142,154,156);line.ColumnSpacing=7;
 var remote=results.GetValueOrDefault(d.name,d.feed==""?"Local check only":"Not checked");
 bool self=d.feed==repo,missing=!self&&d.state!="Installed",update=remote.StartsWith("Update ");
 var act=Btn(d.state=="Unverified"?"Check files":missing?(game==1&&d.mod?"View download":"Download"):update?(self&&asset!=null?(partialInstall?"Finish update":"Install update"):"View update"):self&&partialInstall?"Incomplete":"Installed",()=>{if(self&&asset!=null)Install();else if(missing&&(d.name=="dgVoodoo 2"||d.name=="Creative ALchemy"||d.name=="CUbe UW"))Send("page "+(d.name=="CUbe UW"?3:d.name=="dgVoodoo 2"?6:4));else Browse(d.url);});
 act.Width=156;act.IsEnabled=d.state!="Unverified"&&!checking&&(missing||update)&&d.url!="";
 Put(line,Pair(d.name,d.source));Put(line,Pair(d.state,d.version),1);
 Put(line,T(checking&&d.feed!=""?"Checking...":remote,12,update?accent:muted),2);Put(line,act,3);Tile(line);
 }
 content.Children.Add(T("Use Dependencies for setup. Newer mods may require compatibility testing. See the project guide for sources.",12,muted));
 }
 async void RunCheck(){
 if(checking)return;checking=true;asset=null;results.Clear();
 try{
 var list=Inventory();if(onUpdates){content.Children.Clear();Updates();}
 var all=await Task.WhenAll(list.Where(d=>d.feed!="").Select(async d=>(d.name,status:await Remote(d))));
 foreach(var x in all)results[x.name]=x.status;
 checkedAt="Last check "+DateTime.Now.ToString("dd MMM yyyy, HH:mm",System.Globalization.CultureInfo.InvariantCulture)+" / "+all.Count(x=>x.status=="Unavailable")+" unavailable";
 }finally{checking=false;if(onUpdates&&!quit){content.Children.Clear();Updates();}}
 }
 async Task<string> Remote(Item d){try{
 string remote;
 if(d.feed=="vc"){
 var tmp=Path.GetTempFileName();try{using var response=await net.GetAsync(VC);response.EnsureSuccessStatusCode();await File.WriteAllBytesAsync(tmp,await response.Content.ReadAsByteArrayAsync());remote=Ver(tmp);if(!remote.StartsWith("14."))return "Unavailable";}finally{File.Delete(tmp);}
 }else if(d.feed=="web"){
 var html=await net.GetStringAsync(d.url);var m=Regex.Match(html,@"(?i)""(?:softwareVersion|version)""\s*:\s*""v?(\d+(?:\.\d+){1,3})""");if(!m.Success)return "Unavailable";remote=m.Groups[1].Value;
 }else{
 string feed=d.feed.Replace("/tags/","/releases/tags/");if(feed==d.feed)feed+="/releases/latest";
 string channel=d.feed==repo?await ChannelTag():null;
 if(channel!=null)feed=repo+"/releases/tags/"+channel;
 using var j=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/"+feed));
 var root=j.RootElement;remote=root.GetProperty("tag_name").GetString();
 if(channel!=null){if(remote!=channel||root.GetProperty("draft").GetBoolean()||root.GetProperty("prerelease").GetBoolean())return "Unavailable";remote=channel.Substring("riddick-".Length);}
 if(d.feed==repo&&(Parse(remote)>Parse(current)||partialInstall&&Parse(remote)==Parse(current))){
 foreach(var a in root.GetProperty("assets").EnumerateArray()){
 string url=a.GetProperty("browser_download_url").GetString(),hash=a.GetProperty("digest").GetString()??"";
 if(url.StartsWith(GH+repo+"/releases/download/"+channel+"/"+prefix,StringComparison.Ordinal)&&url.EndsWith(".zip")&&Regex.IsMatch(hash,"^sha256:[a-f0-9]{64}$")){asset=url;digest=hash.Substring(7);break;}}}
 }
 var v=Parse(remote);if(v==null)return "Unavailable";
 if(d.feed==repo&&partialInstall)return asset!=null?"Update "+v.ToString(3):"Full ZIP required";
 var old=Parse(d.version);return (old==null?"Published ":v>old?"Update ":v==old?"Current / ":"Local newer / ")+Regex.Match(remote,@"\d+\.\d+(?:\.\d+){0,2}").Value;
 }catch{return "Unavailable";}}
 async void Install(){
 if(installing||last.busy||waiting||asset==null)return;
 installing=true;main.IsHitTestVisible=false;
 try{
 info.Text="Downloading and verifying toolkit...";
 using var packageClient=new HttpClient{Timeout=TimeSpan.FromMinutes(5),MaxResponseContentBufferSize=350000000};
 packageClient.DefaultRequestHeaders.UserAgent.ParseAdd("SkyforgerPT-Toolkit/1.2.2");
 var data=await packageClient.GetByteArrayAsync(asset);
 if(!Convert.ToHexString(SHA256.HashData(data)).Equals(digest,StringComparison.OrdinalIgnoreCase))throw new IOException("Package integrity check failed.");
 var stage=Path.GetFullPath(Path.Combine("LauncherUpdates",Guid.NewGuid().ToString("N")));Directory.CreateDirectory(stage);
 using(var z=new System.IO.Compression.ZipArchive(new MemoryStream(data))){
 foreach(string file in new[]{"Hub.dll","ToolkitUpdate.exe",host}){
 var entry=z.GetEntry(file==host?file:"LauncherUI/"+file)??throw new IOException("Manual update required.");
 if(entry.Length==0||entry.Length>40000000)throw new IOException("Unexpected file size.");using var source=entry.Open();using var target=File.Create(Path.Combine(stage,file));await source.CopyToAsync(target);}}
 File.Copy(@"LauncherUI\ToolkitUpdate.exe",Path.Combine(stage,"Apply.exe"));
 var start=new ProcessStartInfo(Path.Combine(stage,"Apply.exe")){UseShellExecute=false,WorkingDirectory=stage};
 start.ArgumentList.Add(Environment.ProcessId.ToString());start.ArgumentList.Add(host);
 Process.Start(start);installing=false;Send("quit");
 }catch(Exception e){info.Text=e.Message;installing=false;main.IsHitTestVisible=true;}
 }
}
