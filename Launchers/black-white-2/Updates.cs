using System;
using System.IO;
using System.IO.Compression;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
partial class Program{
 static async System.Threading.Tasks.Task<string> ChannelTag(){
 var version=(await net.GetStringAsync("https://raw.githubusercontent.com/marcomartins20/game-toolkit-launchers/main/Launchers/black-white-2/version.txt")).Trim();
 if(!Regex.IsMatch(version,@"^[0-9]+\.[0-9]+\.[0-9]+$"))throw new System.FormatException("Invalid launcher version");
 return "black-white-2-v"+version;
 }
 const string Project="https://github.com/marcomartins20/game-toolkit-launchers/releases",FixUrl="https://community.pcgamingwiki.com/files/file/3983-black-white-2-fixer/",DxUrl="https://github.com/elishacloud/dxwrapper/releases/latest",BW="https://www.bwgame.net/downloads/",VC="https://aka.ms/vs/17/release/vc_redist.x86.exe",AL="https://www.openal.org/downloads/",DX="https://www.microsoft.com/en-us/download/details.aspx?id=35";
 const string toolkit="BW2 Toolkit Launcher.exe";
 static readonly HttpClient net=new(){Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=32*1024*1024};
 static Program(){net.DefaultRequestHeaders.UserAgent.ParseAdd("BW2-Toolkit-Launcher/1.1");}
 static string CleanWeb(string s)=>Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(s,"<[^>]*>"," ")),@"\s+"," ");
 static string Extract(string s,string pattern){var m=Regex.Match(s,pattern,RegexOptions.IgnoreCase,TimeSpan.FromMilliseconds(500));if(!m.Success)throw new FormatException("No version from publisher.");return m.Groups[1].Value;}
 static Version V(string s){var v=Version.Parse(Extract(s,@"(\d+(?:\.\d+){1,3})"));return new Version(v.Major,v.Minor,Math.Max(0,v.Build),Math.Max(0,v.Revision));}
 static string CompareV(string old,string newer)=>old=="Missing"||old=="Version unknown"?"Published "+newer:V(newer)>V(old)?"Update "+newer:V(newer)==V(old)?"Up to date / "+newer:"Local newer / "+newer;
 static string Local(string f){try{var a=FileVersionInfo.GetVersionInfo(Path.GetFullPath(f));var v=$"{a.FileMajorPart}.{a.FileMinorPart}.{a.FileBuildPart}.{a.FilePrivatePart}";return v=="0.0.0.0"?"Version unknown":v;}catch{return "Version unknown";}}
 record Detection(string State,string Version,string Source){
 public bool Complete=>State=="Installed";
 public string Summary=>State+(Version=="Missing"?"":" / "+Version)+(Source==""?"":" / "+Source);
 }
 static Detection Scan(bool system,params string[] files){
 var versions=new List<string>();var sources=new List<string>();var missing=new List<string>();bool disabled=false;
 foreach(var p in new[]{"",B})foreach(var name in files){
 var file=p+name;string source=system?"Game folder":"Game";
 if(!File.Exists(file)){
 if(!system&&File.Exists(file+".off")){file+=".off";disabled=true;}
 else if(system){file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),name);source="Windows x86";}
 }
 if(!File.Exists(file)){missing.Add(p==""?"base":"expansion");continue;}
 versions.Add(Local(file));sources.Add(source);
 }
 if(versions.Count==0)return new("Missing","Missing","");
 var v=versions.Contains("Version unknown")?"Version unknown":versions.OrderBy(V).First();
 var location=missing.Count>0?"Missing in "+string.Join(" + ",missing.Distinct()):string.Join(" + ",sources.Distinct());
 if(disabled)location+=" / disabled";
 if(versions.Distinct().Count()>1)location+=" / mixed versions";
 return new(missing.Count==0?"Installed":"Partially installed",v,location);
 }
 static Detection FixScan(){
 var a=Scan(false,@"Scripts\BlackFixer.asi");
 if(a.Complete&&new[]{"",B}.Any(p=>!File.Exists(p+fix)))return new("Partially installed",a.Version,"Missing INI");
 return a;
 }
 void Dependencies(){
 Section("Windows x86 libraries");
 foreach(var n in new[]{"d3dx9_25.dll","msvcp140.dll","vcruntime140.dll","OpenAL32.dll"}){
 var d=Scan(true,n);int i=n.StartsWith("d3")?6:n.StartsWith("Open")?7:5;
 Card(n,d.Summary+(i==7?" / Optional":""),Btn(d.Complete?"Installed":"Download & install",()=>Open(links[i]),false,!d.Complete));}
 Add(Txt("Refresh after installation to scan both game folders and Windows again. Version numbers refer to the detected DLLs.",13));
 }
 string[] info={"Not checked","Not checked","Not checked","Not checked","Not checked","Not checked","Local check only","Local check only"};
 Detection[] found;
 string[] links={Project,FixUrl,DxUrl,BW+"black-white-2-unofficial-patch-v1-42.1421/",BW+"bw2-botg-v1-1-fan-patch.1422/",VC,DX,AL};
 string[] installed;bool checking;string checkedAt="Select Check for updates to compare installed versions with publisher releases.";string asset,digest,tag;
 void Inspect(){
 found=new Detection[]{new("Installed","1.1","Portable"),FixScan(),Scan(false,"dxwrapper.dll"),
 new("Installed",H(A)==hashes[0]?"1.42":"Version unknown","Game"),new("Installed",H(G)==hashes[1]?"1.1":"Version unknown","Game"),
 Scan(true,"msvcp140.dll","vcruntime140.dll"),Scan(true,"d3dx9_25.dll"),Scan(true,"OpenAL32.dll")};
 installed=found.Select(x=>x.Version).ToArray();
 }
 void UpdateView(){
 page.Spacing=5;Inspect();var title=(TextBlock)page.Children[0];page.Children.Remove(title);title.Margin=new Thickness(0);var checkButton=Btn(checking?"Checking…":"Check for updates",()=>{_=RunCheck();},true,!checking);checkButton.Margin=new Thickness(0,0,12,0);Add(Row(title,checkButton));
 Add(Txt(checkedAt,12));string[] names={"BW2 Toolkit Launcher","BlackFixer","DxWrapper","Base game patch","Battle of the Gods","Visual C++ x86","DirectX 9","OpenAL"};
 for(int i=0;i<8;i++){int j=i;if(i==0||i==1||i==5){var head=Txt(i==0?"TOOLKIT LAUNCHER":i==1?"MODS & PATCHES":"DEPENDENCIES",13,true,gold);head.Margin=new Thickness(0,5,0,2);Add(head);}
 var d=found[i];bool newer=info[i].StartsWith("Update ")||info[i].StartsWith("New release ");
 string action=!d.Complete?"Download & install":!newer?"Installed":i==0&&asset!=null?"Install update":"View update";
 var b=Btn(action,()=>{if(j==0&&asset!=null)InstallUpdate();else Open(links[j]);},false,!checking&&(!d.Complete||newer));
 var label=Stack(Txt(names[i],14,true),Txt(d.Source+(i==7?(d.Source==""?"Optional":" / Optional"):""),11));
 var local=Stack(Txt(d.State,13,true,d.Complete?null:gold),Txt(d.Version=="Missing"?"":d.Version,12));
 var result=Txt(checking&&i<6?"Checking...":info[i],13,false,newer?gold:null);var line=new Grid{ColumnSpacing=10};foreach(var width in new[]{180,142,0,156})line.ColumnDefinitions.Add(new ColumnDefinition{Width=width==0?new GridLength(1,GridUnitType.Star):new GridLength(width)});
 int column=0;foreach(FrameworkElement cell in new FrameworkElement[]{label,local,result,b}){Grid.SetColumn(cell,column++);line.Children.Add(cell);}
 Add(new Border{Background=Ink(26,33,34),CornerRadius=new CornerRadius(8),Padding=new Thickness(14,6,12,6),Child=line});}
 Add(Txt("DirectX and OpenAL show local DLL versions. A newer mod may need compatibility testing.",12));
 }

 static Version ReleaseVersion(string s){var v=V(s);var m=Regex.Match(s,@"(?i)beta[. -]*(\d+)");return new Version(v.Major,v.Minor,v.Build,m.Success?int.Parse(m.Groups[1].Value):99999);}
 async Task SelfCheck(){
 const string repo="game-toolkit-launchers";
 string channel=await ChannelTag();
 links[0]=Project+"/tag/"+channel;
 using var json=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/marcomartins20/"+repo+"/releases/tags/"+channel));
 var rel=json.RootElement;
 if(rel.GetProperty("tag_name").GetString()!=channel||rel.GetProperty("draft").GetBoolean()||rel.GetProperty("prerelease").GetBoolean())throw new System.FormatException();
 tag=channel.Substring("black-white-2-".Length);if(ReleaseVersion(tag)<=ReleaseVersion(installed[0])){info[0]="Up to date / "+tag;return;}
 info[0]="New release "+tag;
 foreach(var x in rel.GetProperty("assets").EnumerateArray()){
 string name=x.GetProperty("name").GetString();if(!Regex.IsMatch(name,@"^BW2-Toolkit-Launcher-[\w.-]+\.zip$",RegexOptions.IgnoreCase)||!x.TryGetProperty("digest",out var hash))continue;
 string url=x.GetProperty("browser_download_url").GetString();if(!url.StartsWith(Project+"/download/"+channel+"/",StringComparison.Ordinal)||!Regex.IsMatch(hash.GetString()??"","^sha256:[0-9a-f]{64}$"))continue;
 digest=hash.GetString().Substring(7).ToUpperInvariant();asset=url;break;}}
 static async Task<string> VendorVersion(){using var response=await net.GetAsync(VC);response.EnsureSuccessStatusCode();var uri=response.RequestMessage.RequestUri;Check(uri.Scheme=="https"&&(uri.Host=="aka.ms"||uri.Host.EndsWith(".microsoft.com")||uri.Host.EndsWith(".visualstudio.com")),"Unexpected Microsoft host");string tmp=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".tmp");try{await File.WriteAllBytesAsync(tmp,await response.Content.ReadAsByteArrayAsync());var version=Local(tmp);Check(version.StartsWith("14."),"Unrecognized redistributable.");return version;}finally{File.Delete(tmp);}}
 async Task CheckOne(int i,Func<Task> task){try{await task();}catch(Exception e){info[i]="Could not verify";Log("Update "+i+" "+e.GetType().Name);}}
 async Task RunCheck(){if(checking)return;checking=true;asset=null;Array.Fill(info,"Not checked",0,6);links[0]=Project;Inspect();if(active==7)w.DispatcherQueue.TryEnqueue(()=>{if(active==7&&checking)Try(()=>Show(7));});
 try{var bw=net.GetStringAsync(BW);
 await Task.WhenAll(CheckOne(0,SelfCheck),CheckOne(1,async()=>info[1]=CompareV(installed[1],Extract(CleanWeb(await net.GetStringAsync(FixUrl)),@"Black & White 2 Fixer\s+v?(\d+\.\d+(?:\.\d+)?)"))),
 CheckOne(2,async()=>{using var doc=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/elishacloud/dxwrapper/releases/latest"));info[2]=CompareV(installed[2],doc.RootElement.GetProperty("tag_name").GetString().TrimStart('v'));}),
 CheckOne(3,async()=>info[3]=CompareV(installed[3],Extract(CleanWeb(await bw),@"Black & White 2 Unofficial Patch v?(\d+\.\d+)"))),
 CheckOne(4,async()=>info[4]=CompareV(installed[4],Extract(CleanWeb(await bw),@"BoTG Fan Patch v?(\d+\.\d+)"))),
 CheckOne(5,async()=>info[5]=CompareV(installed[5],await VendorVersion())));
 checkedAt="Last check "+DateTime.Now.ToString("dd MMM yyyy, HH:mm")+" / "+info.Count(s=>s=="Could not verify")+" unavailable";
 }finally{checking=false;if(active==7)Try(()=>Show(7));}}
 async void InstallUpdate(){if(busy||checking||asset==null)return;var url=asset;var sha=digest;busy=true;
 try{var dlg=new ContentDialog{Title="Install "+tag+"?",Content="Download the GitHub release, verify SHA-256, back up the current toolkit and restart. Game files and saves stay in place.",PrimaryButtonText="Install",CloseButtonText="Cancel",XamlRoot=root.XamlRoot,RequestedTheme=ElementTheme.Dark};
 if(await dlg.ShowAsync()!=ContentDialogResult.Primary)return;Idle();root.IsHitTestVisible=false;status.Text="Downloading and verifying…";
 string stage=Path.GetFullPath(L+"Update-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);string zip=Path.Combine(stage,"package.zip");
 using var client=new HttpClient{Timeout=TimeSpan.FromMinutes(8),MaxResponseContentBufferSize=500000000};client.DefaultRequestHeaders.UserAgent.ParseAdd("BW2-Toolkit-Launcher/1.1");var bytes=await client.GetByteArrayAsync(url);Check(Hash(bytes)==sha,"Release verification failed.");File.WriteAllBytes(zip,bytes);
 using(var z=ZipFile.OpenRead(zip)){Check(z.Entries.Count<3000&&z.Entries.Sum(e=>e.Length)<1200000000&&z.Entries.All(e=>e.FullName==toolkit||e.FullName.StartsWith("LauncherUI/")),"This release requires manual installation.");z.ExtractToDirectory(Path.Combine(stage,"new"));}
 foreach(var f in new[]{toolkit,@"LauncherUI\Hub.exe",@"LauncherUI\Hub.dll"})Check(File.Exists(Path.Combine(stage,"new",f)),"Incomplete update");
 File.Copy(toolkit,Path.Combine(stage,"Apply.exe"));Process.Start(new ProcessStartInfo(Path.Combine(stage,"Apply.exe"),"--apply "+Environment.ProcessId){WorkingDirectory=stage,UseShellExecute=false});busy=false;w.Close();}
 catch(Exception err){status.Text=err.Message;}finally{busy=false;root.IsHitTestVisible=true;}}
}




