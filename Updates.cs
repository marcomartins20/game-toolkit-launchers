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
 const string Project="https://github.com/marcomartins20/black-white-2-toolkit-launcher/releases",FixUrl="https://community.pcgamingwiki.com/files/file/3983-black-white-2-fixer/",DxUrl="https://github.com/elishacloud/dxwrapper/releases/latest",BW="https://www.bwgame.net/downloads/",VC="https://aka.ms/vs/17/release/vc_redist.x86.exe",AL="https://www.openal.org/downloads/",DX="https://www.microsoft.com/en-us/download/details.aspx?id=35";
 const string toolkit="BW2 Toolkit Launcher.exe";
 static readonly HttpClient net=new(){Timeout=TimeSpan.FromSeconds(15),MaxResponseContentBufferSize=32*1024*1024};
 static Program(){net.DefaultRequestHeaders.UserAgent.ParseAdd("BW2-Toolkit-Launcher/1.0");}
 static string CleanWeb(string s)=>Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(s,"<[^>]*>"," ")),@"\s+"," ");
 static string Extract(string s,string pattern){var m=Regex.Match(s,pattern,RegexOptions.IgnoreCase,TimeSpan.FromMilliseconds(500));if(!m.Success)throw new FormatException("No version from publisher.");return m.Groups[1].Value;}
 static Version V(string s){var v=Version.Parse(Extract(s,@"(\d+(?:\.\d+){1,3})"));return new Version(v.Major,v.Minor,Math.Max(0,v.Build),Math.Max(0,v.Revision));}
 static string CompareV(string old,string newer)=>old=="Missing"?"Available   "+newer:V(newer)>V(old)?"Update available   "+newer:V(newer)==V(old)?"Up to date":"Local build is newer";
 static string Local(string f){var a=FileVersionInfo.GetVersionInfo(Path.GetFullPath(f));return $"{a.FileMajorPart}.{a.FileMinorPart}.{a.FileBuildPart}.{a.FilePrivatePart}";}
 static string Runtime(string name){string sys=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.SystemX86),name);string[] versions=new[]{"",B}.Select(f=>File.Exists(f+name)?Local(f+name):File.Exists(sys)?Local(sys):"missing").Distinct().ToArray();return versions.Contains("missing")?"Missing":versions.OrderBy(V).First();}
 static string ModV(string name){if(new[]{"",B}.Any(p=>!File.Exists(p+name)&&!File.Exists(p+name+".off")))return "Missing";string[] vs=new[]{"",B}.Select(p=>Local(File.Exists(p+name)?p+name:p+name+".off")).Distinct().ToArray();return vs.OrderBy(V).First();}
 string[] info={"Check online","2.0.0 at build time","1.10.8800.25 available","1.42 at build time","1.1 at build time","Check online","Legacy component check","Optional audio check"};
 string[] links={Project,FixUrl,DxUrl,BW+"black-white-2-unofficial-patch-v1-42.1421/",BW+"bw2-botg-v1-1-fan-patch.1422/",VC,DX,AL};
 string[] installed;bool checking;string checkedAt="Reference versions checked 26 Dec 2026";string asset,digest,tag;
 static string GetVc(){var versions=new[]{Runtime("msvcp140.dll"),Runtime("vcruntime140.dll")};return versions.Contains("Missing")?"Missing":versions.OrderBy(V).First();}
 void Inspect(){installed=new[]{"1.0 Beta 5",ModV(@"Scripts\BlackFixer.asi"),ModV("dxwrapper.dll"),H(A)==hashes[0]?"1.42":"Unknown",H(G)==hashes[1]?"1.1":"Unknown",GetVc(),Runtime("d3dx9_25.dll"),Runtime("OpenAL32.dll")};
 info[6]=installed[6]=="Missing"?"Install legacy DirectX":"Library present";info[7]=installed[7]=="Missing"?"Optional • missing":"Library present";}
 void UpdateView(){
 page.Spacing=5;Inspect();var title=(TextBlock)page.Children[0];page.Children.Remove(title);title.Margin=new Thickness(0);var checkButton=Btn(checking?"Checking…":"Check for updates",()=>{_=RunCheck();},true,!checking);checkButton.Margin=new Thickness(0,0,12,0);Add(Row(title,checkButton));
 Add(Txt(checkedAt,12));string[] names={"BW2 Toolkit Launcher","BlackFixer","DxWrapper","Base game patch","Battle of the Gods","Visual C++ x86","DirectX 9","OpenAL"};
 for(int i=0;i<8;i++){int j=i;if(i==0||i==1||i==5){var head=Txt(i==0?"TOOLKIT LAUNCHER":i==1?"MODS & PATCHES":"DEPENDENCIES",13,true,gold);head.Margin=new Thickness(0,5,0,2);Add(head);}
 var b=Btn(i==0?(asset!=null?"Install update":"View releases"):i==5?"Microsoft":i>5?"Get installer":"View download",()=>{if(j==0&&asset!=null)InstallUpdate();else Open(links[j]);},false,!checking&&(i<5||(i==5?!info[i].StartsWith("Up to date"):installed[i]=="Missing")));
 var label=Txt(names[i],14,true);label.Width=165;label.HorizontalAlignment=HorizontalAlignment.Left;var local=Txt(installed[i],13);local.Width=109;local.HorizontalAlignment=HorizontalAlignment.Left;
 var result=Txt(checking&&i<6?"Checking…":info[i],13,false,info[i].Contains("available")?gold:null);var line=new Grid{ColumnSpacing=10};foreach(var width in new[]{165,109,0,156})line.ColumnDefinitions.Add(new ColumnDefinition{Width=width==0?new GridLength(1,GridUnitType.Star):new GridLength(width)});
 int column=0;foreach(FrameworkElement cell in new FrameworkElement[]{label,local,result,b}){Grid.SetColumn(cell,column++);line.Children.Add(cell);}
 Add(new Border{Background=Ink(26,33,34),CornerRadius=new CornerRadius(8),Padding=new Thickness(14,6,12,6),Child=line});}
 Add(Txt("DirectX and OpenAL checks confirm local files. Newer mods may require compatibility testing.",12));
 }

 static Version ReleaseVersion(string s){var v=V(s);var m=Regex.Match(s,@"(?i)beta[. -]*(\d+)");return new Version(v.Major,v.Minor,v.Build,m.Success?int.Parse(m.Groups[1].Value):99999);}
 async Task SelfCheck(){
 const string repo="black-white-2-toolkit-launcher";
 links[0]="https://github.com/marcomartins20/"+repo+"/releases";using var json=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/marcomartins20/"+repo+"/releases?per_page=30"));
 var rel=json.RootElement.EnumerateArray().Where(o=>!o.GetProperty("draft").GetBoolean()&&Regex.IsMatch(o.GetProperty("tag_name").GetString(),@"(?i)^v?\d+\.\d+(\.\d+)?([. -]*beta[. -]*\d+)?$")).OrderByDescending(o=>ReleaseVersion(o.GetProperty("tag_name").GetString())).FirstOrDefault();
 if(rel.ValueKind==JsonValueKind.Undefined){info[0]="No published release";return;}
 tag=rel.GetProperty("tag_name").GetString();if(ReleaseVersion(tag)<=ReleaseVersion(installed[0])){info[0]="Up to date";return;}
 info[0]="New release   "+tag;
 foreach(var x in rel.GetProperty("assets").EnumerateArray()){
 string name=x.GetProperty("name").GetString();if(!Regex.IsMatch(name,@"^BW2-Toolkit-Launcher-[\w.-]+\.zip$",RegexOptions.IgnoreCase)||!x.TryGetProperty("digest",out var hash))continue;
 string url=x.GetProperty("browser_download_url").GetString();if(!url.StartsWith(links[0]+"/download/",StringComparison.Ordinal)||!Regex.IsMatch(hash.GetString()??"","^sha256:[0-9a-f]{64}$"))continue;
 digest=hash.GetString().Substring(7).ToUpperInvariant();asset=url;break;}}
 static async Task<string> VendorVersion(){using var response=await net.GetAsync(VC);response.EnsureSuccessStatusCode();var uri=response.RequestMessage.RequestUri;Check(uri.Scheme=="https"&&(uri.Host=="aka.ms"||uri.Host.EndsWith(".microsoft.com")||uri.Host.EndsWith(".visualstudio.com")),"Unexpected Microsoft host");string tmp=Path.Combine(Path.GetTempPath(),Guid.NewGuid()+".tmp");try{await File.WriteAllBytesAsync(tmp,await response.Content.ReadAsByteArrayAsync());var version=Local(tmp);Check(version.StartsWith("14."),"Unrecognized redistributable.");return version;}finally{File.Delete(tmp);}}
 async Task CheckOne(int i,Func<Task> task){try{await task();}catch(Exception e){info[i]="Could not verify";Log("Update "+i+" "+e.GetType().Name);}}
 async Task RunCheck(){if(checking)return;checking=true;asset=null;links[0]=Project;Inspect();if(active==7)w.DispatcherQueue.TryEnqueue(()=>{if(active==7&&checking)Try(()=>Show(7));});
 try{var bw=net.GetStringAsync(BW);
 await Task.WhenAll(CheckOne(0,SelfCheck),CheckOne(1,async()=>info[1]=CompareV(installed[1],Extract(CleanWeb(await net.GetStringAsync(FixUrl)),@"Black & White 2 Fixer\s+v?(\d+\.\d+(?:\.\d+)?)"))),
 CheckOne(2,async()=>{using var doc=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/elishacloud/dxwrapper/releases/latest"));info[2]=CompareV(installed[2],doc.RootElement.GetProperty("tag_name").GetString().TrimStart('v'));}),
 CheckOne(3,async()=>info[3]=CompareV(installed[3],Extract(CleanWeb(await bw),@"Black & White 2 Unofficial Patch v?(\d+\.\d+)"))),
 CheckOne(4,async()=>info[4]=CompareV(installed[4],Extract(CleanWeb(await bw),@"BoTG Fan Patch v?(\d+\.\d+)"))),
 CheckOne(5,async()=>info[5]=installed[5]=="Missing"?"Install required":CompareV(installed[5],await VendorVersion())));
 checkedAt="Last check   "+DateTime.Now.ToString("dd MMM yyyy, HH:mm")+"    /    "+info.Count(s=>s=="Could not verify")+" unavailable";
 }finally{checking=false;if(active==7)Try(()=>Show(7));}}
 async void InstallUpdate(){if(busy||checking||asset==null)return;var url=asset;var sha=digest;busy=true;
 try{var dlg=new ContentDialog{Title="Install "+tag+"?",Content="Download the GitHub release, verify SHA-256, back up the current toolkit and restart. Game files and saves stay in place.",PrimaryButtonText="Install",CloseButtonText="Cancel",XamlRoot=root.XamlRoot,RequestedTheme=ElementTheme.Dark};
 if(await dlg.ShowAsync()!=ContentDialogResult.Primary)return;Idle();root.IsHitTestVisible=false;status.Text="Downloading and verifying…";
 string stage=Path.GetFullPath(L+"Update-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(stage);string zip=Path.Combine(stage,"package.zip");
 using var client=new HttpClient{Timeout=TimeSpan.FromMinutes(8),MaxResponseContentBufferSize=500000000};client.DefaultRequestHeaders.UserAgent.ParseAdd("BW2-Toolkit-Launcher/1.0");var bytes=await client.GetByteArrayAsync(url);Check(Hash(bytes)==sha,"Release verification failed.");File.WriteAllBytes(zip,bytes);
 using(var z=ZipFile.OpenRead(zip)){Check(z.Entries.Count<3000&&z.Entries.Sum(e=>e.Length)<1200000000&&z.Entries.All(e=>e.FullName==toolkit||e.FullName.StartsWith("LauncherUI/")),"This release requires manual installation.");z.ExtractToDirectory(Path.Combine(stage,"new"));}
 foreach(var f in new[]{toolkit,@"LauncherUI\Hub.exe",@"LauncherUI\Hub.dll"})Check(File.Exists(Path.Combine(stage,"new",f)),"Incomplete update");
 File.Copy(toolkit,Path.Combine(stage,"Apply.exe"));Process.Start(new ProcessStartInfo(Path.Combine(stage,"Apply.exe"),"--apply "+Environment.ProcessId){WorkingDirectory=stage,UseShellExecute=false});busy=false;w.Close();}
 catch(Exception err){status.Text=err.Message;}finally{busy=false;root.IsHitTestVisible=true;}}
}




