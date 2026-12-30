using System;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
namespace Hub;
public partial class Home{
 const string GH="https://github.com/",NFS="https://nfsmods.xyz/mod/",mets="Mets3D/mets_nfsmw_mods";
 record Mod(string Name,string Path,string Repo,string Match,string Note,string Others="",bool Core=false,string Guide=""){
 public bool Active=>File.Exists(Path);
 public string[] Files=>(Path+"|"+Others).Split('|',StringSplitOptions.RemoveEmptyEntries);
 public string Url=>Guide!=""?Guide:GH+Repo+"/releases"+(Match.StartsWith("@")?"/tag/nfsmw":"");
 public string Local{get{if(!Active)return File.Exists(Path+".off")?"Disabled":"Not detected";
 try{return Identified(this);}catch{return "Check file";}}}}
 static readonly Mod[] mods={
 new("Ultimate ASI Loader","dinput8.dll","ThirteenAG/Ultimate-ASI-Loader",@"^Ultimate-ASI-Loader\.zip$","Core • x86 plugin loader. File version may differ from release tag.","",true),
 new("Widescreen Fix","scripts/NFSMostWanted.WidescreenFix.asi","ThirteenAG/WidescreenFixesPack",@"@^NFSMostWanted\.WidescreenFix\.zip$","Core • portable saves, ultrawide, audio and HUD.",W+"|scripts/NFSMostWanted.WidescreenFix.tpk|scripts/buttons-playstation.tpk|scripts/buttons-xbox.tpk",true),
 new("Xtended Input","scripts/NFS_XtendedInput.asi","xan1242/NFS-XtendedInput",@"^Release-MW-Pack\.zip$","Controller • Xbox and PlayStation icons.",X+"|"+XDefault+"|GLOBAL/XtendedInputButtons.tpk|scripts/nfs_cursor.cur"),
 new("Extra Options","scripts/NFSMWExtraOptions.asi","ExOptsTeam/NFSMWExOpts",@"(MW|Most.?Wanted).*\.zip$","Fixes • Black Edition and gameplay settings.",E),
 new("HD Reflections","scripts/NFSMWHDReflections.asi","","","Graphics • original shaders and sharper reflections.",R,false,NFS+"3363"),
 new("HD Content Support","scripts/NFSMWHDContentSupport.asi","","","Interface • high resolution fonts, cursor and videos.","",false,NFS+"2151"),
 new("HUD Adapter","scripts/NFSMWHUDAdapter.asi","","","Interface • existing HUD compatibility.","",false,NFS+"638"),
 new("MWFixes","scripts/MWFixes.asi","GrimMaple/mwfixes",@"^.*\.(zip|asi)$","Stability • pure virtual call prevention.",M,false,GH+"GrimMaple/mwfixes"),
 new("MWCrashFix","scripts/MWCrashFix.asi","x0reaxeax/MWCrashFix",@"^.*\.(zip|asi)$","Optional • R6025 only. Requires the author's supported 1.3 RELOADED build. Overlaps MWFixes."),
 new("Fusion Rain Droplets","scripts/NFSMostWanted.FusionRainDroplets.asi","ThirteenAG/FusionRainDroplets",@"@.*\.zip$","Optional • rain effect. Requires compatible Fusion Fix. Remove legacy Xbox Rain Droplets first.","scripts/NFSMostWanted.FusionRainDroplets.cfg"),
 new("Custom Menus","scripts/nfsmw_custom_menus.asi",mets,@"^mets_nfsmw_mods.*\.zip$","Optional • menu framework for Camera Settings. Requires 1.3.","scripts/mets_mods/nfsmw_custom_menus.tpk|scripts/mets_mods/custom_menus.ini"),
 new("Camera Settings","scripts/nfsmw_camera_settings.asi",mets,@"^mets_nfsmw_mods.*\.zip$","Optional • in-game camera distance, FOV and height. Install Custom Menus first.","scripts/mets_mods/nfsmw_camera_settings.tpk|scripts/mets_mods/camera_settings.ini")
 };
 static readonly (string name,string note,string link)[] guides={
 ("HD Fonts","Interface • check existing LanguageTextures and HUD backups before replacing fonts.",NFS+"1195"),
 ("The Smol Fix","Geometry corrections • scripts found in this installation. Review the car backup before applying.",NFS+"1551"),
 ("1024× Recompiled Vinyls","Higher resolution original vinyls. Requires game data edits.",NFS+"629"),
 ("HD Carbon Fiber & Grill","Optional textures • avoid installing overlapping vinyl packs.",NFS+"863"),
 ("Cutscene playback repair","Troubleshooting for English or European movie playback issues. Review author instructions.",GH+"1nhp/nfsmw2005-cutscene-fixer"),
 ("Fusion Fix preview","Alternative to Widescreen Fix. Never stack both. Recheck portable saves before migrating.","https://fusionfix.io/games/nfsmw/"),
 ("Controller Support","Alternative rumble and remapping for 1.3. Do not mix with Xtended Input.",GH+mets+"/tree/main/Mods/controller_support"),
 ("Split Screen Support","Optional local play on version 1.3. Requires separate controller and menu setup.",GH+mets+"/tree/main/Mods/split_screen_support")};
 static readonly HttpClient net=new(){Timeout=TimeSpan.FromSeconds(35),MaxResponseContentBufferSize=160000000,DefaultRequestHeaders={{"User-Agent","NFSMW-Toolkit/1.1.0"}}};
 record Release(string Tag,string Url="",string Hash="",string Note="",string Details="");
 Dictionary<Mod,Release> results=new();string query="",checkedAt="Check official releases to compare versions.";
 const string XDefault="scripts/NFS_XtendedInput.default.ini";
 static Release Pinned(Mod m){
 (string tag,string file,string sha) p=m==mods[0]?("v10.1.4","Ultimate-ASI-Loader.zip","6E3AE4D15E73F0A54F40252815E8D3353CBCDBDAB942A3348A58F756B8AEBF82"):
 m==mods[2]?("1.22","Release-MW-Pack.zip","A78FBF5A2BA672557B23D7633175F391563A264C064762B2B50DF88FB1A57FD0"):
 m==mods[3]?("v10.0.1.1337","NFSMW.ExOpts.v10.0.1.1337.zip","0B128F1B8C03AEA349DDFB4C9BE1373AD1B35853881ECDA24B453F3B465A5433"):
 m==mods[7]?("1.0.1","mwfixes.zip","BFC5DD3EAAF5534C2CFD831BF12E00A8D4AE43B522BEB16814D29D8D582D0497"):("","","");
 return p.sha==""?null:new(p.tag,GH+m.Repo+"/releases/download/"+p.tag+"/"+p.file,p.sha,"Catalog copy • "+p.file);}
 static Release WithDigest(Mod m,Release r){
 var p=Pinned(m);
 if(p==null||!p.Url.Equals(r.Url,StringComparison.OrdinalIgnoreCase))return r;
 if(r.Hash!=""&&!r.Hash.Equals(p.Hash,StringComparison.OrdinalIgnoreCase))return new("Digest changed",Note:"Review the release before updating.");
 return r with {Hash=p.Hash};}
 static async Task<Release> PublicRelease(Mod m){
 string url=GH+m.Repo+"/releases/";
 try{
 string tag="nfsmw";
 if(!m.Match.StartsWith("@")){
 using var page=await net.GetAsync(url+"latest",HttpCompletionOption.ResponseHeadersRead);page.EnsureSuccessStatusCode();
 var target=page.RequestMessage.RequestUri.AbsoluteUri;
 if(!target.StartsWith(url+"tag/",StringComparison.OrdinalIgnoreCase))throw new IOException();
 tag=target[(url.Length+4)..];if(!Regex.IsMatch(tag,@"^[-a-zA-Z0-9._]+$"))throw new IOException();}
 string html=await net.GetStringAsync(url+"expanded_assets/"+tag);
 var links=Regex.Matches(html,"href=\"(/"+Regex.Escape(m.Repo)+"/releases/download/"+Regex.Escape(tag)+"/([^\"/?]+))\"",RegexOptions.IgnoreCase).Where(a=>Regex.IsMatch(a.Groups[2].Value,m.Match.TrimStart('@'),RegexOptions.IgnoreCase)).ToList();
 if(links.Count!=1)throw new IOException();
 var link=links[0];int stop=html.IndexOf("</li>",link.Index,StringComparison.OrdinalIgnoreCase);
 var part=html.Substring(link.Index,stop>link.Index?stop-link.Index:link.Length);
 var hash=Regex.Match(part,@"sha256:([a-f0-9]{64})",RegexOptions.IgnoreCase).Groups[1].Value;
 if(tag=="nfsmw"){var d=Regex.Match(part,@"datetime=""(\d{4}-\d\d-\d\d)").Groups[1].Value;if(d!="")tag=d;}
 return WithDigest(m,new(tag,"https://github.com"+link.Groups[1].Value,hash,link.Groups[2].Value));
 }catch{return Pinned(m)??new("Unavailable",Note:"No matching package available.");}}
 static readonly Dictionary<string,(DateTime when,Task<Release> task)> cache=new();
 static Task<Release> Fetch(Mod m){
 if(!cache.TryGetValue(m.Repo,out var old)||old.when<DateTime.UtcNow.AddMinutes(-4))cache[m.Repo]=(DateTime.UtcNow,FetchLive(m));
 return cache[m.Repo].task;}
 static async Task<Release> FetchLive(Mod m){
 if(m==self)return await ApiRelease(m);
 try{var r=await ApiRelease(m);if(!string.IsNullOrEmpty(r.Url))return WithDigest(m,r);if(r.Tag!="Unavailable")return r;}
 catch{}return await PublicRelease(m);}
 static bool Blocked(Mod m,Release rel)=>m==mods[1]&&(rel?.Tag=="2026-09-12"||rel?.Hash.Equals("7BE912197AC19134D5A64DFE61225E4EF85D612C4F64B96045727C3BF6735DF4",StringComparison.OrdinalIgnoreCase)==true);
 static void CheckVersion(Mod m,Release rel){
 if(Blocked(m,rel))throw new IOException("September build held after a startup crash. Keep the existing Widescreen Fix.");
 if(m.Active&&Version.TryParse(m.Local,out var local)&&Version.TryParse(rel.Tag.TrimStart('v','V'),out var target)&&target<local)throw new IOException("Local version is newer. Downgrade skipped.");}
 async Task Direct(Mod m){checkId++;
 RequireClean();info.Text="Checking "+m.Name+"…";
 Release rel=results.GetValueOrDefault(m);if(string.IsNullOrEmpty(rel?.Url)){cache.Remove(m.Repo);rel=await Fetch(m);results[m]=rel;SaveChecks();}
 if(rel.Url=="")throw new IOException(m.Name+" • "+rel.Note);
 CheckVersion(m,rel);
 info.Text="Downloading "+m.Name+" "+rel.Tag+"…";await InstallMod(m,rel);}
 Button DirectButton(Mod m,Release r){
 string label=Badge(m,r);var b=Btn(label,()=>Work(async ()=>{if(label=="Enable"){TogglePlugin(m);return;}if(label=="Check"||label=="Retry"){checkId++;info.Text="Checking "+m.Name+"…";cache.Remove(m.Repo);results[m]=await Fetch(m);SaveChecks();message=m.Name+"  /  "+Compare(m,results[m]);return;}await Direct(m);}));if(label is "Updated" or "On hold" or "Local newer"){b.Tag=label;b.IsHitTestVisible=false;b.IsTabStop=false;bool ok=label=="Updated";b.Content=T(ok?"\u2713  Updated":label,13,ok?Brush(255,133,229,178):accent,true);b.Background=ok?Brush(38,41,176,112):Brush(38,240,191,70);}return b;} static void MigrateInput(Dictionary<string,byte[]> data,ZipArchive zip){
 if(!File.Exists(X)||Get(X,"DeadzonePercentLS")==""||File.Exists(XDefault))return;
 var entry=zip.Entries.Single(e=>e.Name.Equals(Path.GetFileName(X),StringComparison.OrdinalIgnoreCase));
 var cfg=enc.GetString(Bytes(entry));var defaults=enc.GetString(data[XDefault]);
 foreach(Match a in Regex.Matches(cfg,@"(?m)^([a-zA-Z0-9_]+)\s*=")){
 string k=a.Groups[1].Value;string v=Get(X,k.StartsWith("Percent")?"Deadzone"+k:k);
 if(v!=""&&Regex.IsMatch(v,@"^[a-zA-Z0-9_.\\ -]+$"))cfg=Change(cfg,k,v);}
 foreach(var k in Regex.Matches(defaults,@"(?m)^([a-zA-Z0-9_]+)[ \t]*=").Select(a=>a.Groups[1].Value).Distinct()){
 var old=Pattern(k).Matches(Read(X));var pattern=Pattern(k);
 if(old.Count==0||old.Count!=pattern.Matches(defaults).Count)continue;
 int i=0;defaults=pattern.Replace(defaults,a=>a.Groups[1].Value+old[i++].Groups[2].Value);}
 data[X]=enc.GetBytes(cfg);data[XDefault]=enc.GetBytes(defaults);}

 static async System.Threading.Tasks.Task<string> ChannelTag(){
 var version=(await net.GetStringAsync("https://raw.githubusercontent.com/marcomartins20/game-toolkit-launchers/main/Launchers/nfsmw/version.txt")).Trim();
 if(!Regex.IsMatch(version,@"^[0-9]+\.[0-9]+\.[0-9]+$"))throw new System.FormatException("Invalid launcher version");
 return "nfsmw-v"+version;
 }
 static async Task<Release> ApiRelease(Mod m){
 try{
 string channel=m==self?await ChannelTag():null;
 using var doc=JsonDocument.Parse(await net.GetStringAsync("https://api.github.com/repos/"+m.Repo+"/releases/"+(channel!=null?"tags/"+channel:m.Match.StartsWith("@")?"tags/nfsmw":"latest")));
 var root=doc.RootElement;var tag=root.GetProperty("tag_name").GetString();
 if(channel!=null){if(tag!=channel||root.GetProperty("draft").GetBoolean()||root.GetProperty("prerelease").GetBoolean())throw new IOException();tag=channel.Substring("nfsmw-".Length);}
 var assets=root.GetProperty("assets").EnumerateArray().Where(a=>Regex.IsMatch(a.GetProperty("name").GetString(),m.Match.TrimStart('@'),RegexOptions.IgnoreCase)).ToArray();
 if(assets.Length!=1)return new(tag,Note:"Choose package at source");
 var asset=assets[0];var url=asset.GetProperty("browser_download_url").GetString();
 if(!url.StartsWith(GH+m.Repo+"/releases/download/"+(channel==null?"":channel+"/"),StringComparison.OrdinalIgnoreCase))throw new IOException();
 var hash=asset.TryGetProperty("digest",out var h)?h.GetString()??"":"";
 if(m.Match.StartsWith("@"))tag=asset.GetProperty("updated_at").GetDateTime().ToString("yyyy-MM-dd");
 return new(tag,url,Regex.IsMatch(hash,"^sha256:[0-9a-f]{64}$")?hash[7..]:"",asset.GetProperty("name").GetString(),root.TryGetProperty("body",out var body)?body.GetString()??"":"");
 }catch{return new("Unavailable",Note:"Try source or local import");}}
 static byte[] Bytes(ZipArchiveEntry entry){
 if(entry.Length>48000000)throw new IOException("Unexpected file size.");
 using var mem=new MemoryStream();using var stream=entry.Open();stream.CopyTo(mem);return mem.ToArray();}
 static void ValidatePlugin(byte[] b){
 using var pe=new System.Reflection.PortableExecutable.PEReader(new MemoryStream(b));
 if(pe.PEHeaders.CoffHeader.Machine!=System.Reflection.PortableExecutable.Machine.I386||!pe.PEHeaders.IsDll)throw new IOException("Expected an x86 plugin.");}
 static Dictionary<string,byte[]> Package(Mod m,byte[] raw){
 var data=new Dictionary<string,byte[]>();
 if(raw.Length>1&&raw[0]=='M'&&raw[1]=='Z'){if(m!=mods[8]&&m!=mods[7]&&m!=mods[6])throw new IOException("Select the original ZIP.");data[m.Path]=raw;}
 else{
 using var z=new ZipArchive(new MemoryStream(raw));if(z.Entries.Count>2000)throw new IOException("Unexpected archive.");
 foreach(var p in m.Files){
 if(File.Exists(p)&&(p.EndsWith(".ini")||p.EndsWith(".cfg")))continue;
 var entries=z.Entries.Where(e=>e.Name.Equals(Path.GetFileName(p),StringComparison.OrdinalIgnoreCase)).ToList();
 if(entries.Count>1)throw new IOException("Multiple matching files. Choose a Most Wanted only archive.");
 if(entries.Count==1)data[p]=Bytes(entries[0]);}if(m==mods[2])MigrateInput(data,z);}
 if(!data.TryGetValue(m.Path,out var plugin))throw new IOException("This package does not contain "+m.Path+". Check game and version.");
 ValidatePlugin(plugin);if(m==mods[6]&&raw.Length==plugin.Length&&Known(Convert.ToHexString(SHA256.HashData(plugin)))!="1.0.0.800")throw new IOException("Unknown standalone HUD file. Select the original ZIP.");
 foreach(var p in m.Files.Where(p=>p.EndsWith(".ini")||p.EndsWith(".tpk")&&m.Repo==mets))if(!File.Exists(p)&&!data.ContainsKey(p))throw new IOException("Missing "+p);
 if(m==mods[1]&&!File.Exists(W))throw new IOException("Existing portable configuration required.");
 return data;}
 async Task InstallMod(Mod m,Release rel){
 RequireClean();
 if(m==mods[11]&&!mods[10].Active)throw new IOException("Install Custom Menus first.");
 if(m==mods[9]&&(File.Exists("scripts/NFSMostWanted.XboxRainDroplets.asi")||!File.Exists("scripts/NFSMostWanted.FusionFix.asi")))throw new IOException("Requires Fusion Fix without legacy rain. Keep the existing rain settings on Widescreen Fix.");
 byte[] raw;
 if(rel==null){
 var picker=new Windows.Storage.Pickers.FileOpenPicker();WinRT.Interop.InitializeWithWindow.Initialize(picker,WinRT.Interop.WindowNative.GetWindowHandle(this));
 picker.FileTypeFilter.Add(".zip");if(m==mods[8]||m==mods[7]||m==mods[6])picker.FileTypeFilter.Add(".asi");
 var f=await picker.PickSingleFileAsync();if(f==null)return;
 if(new FileInfo(f.Path).Length>160000000)throw new IOException("Archive too large.");
 raw=await File.ReadAllBytesAsync(f.Path);
 }else raw=await net.GetByteArrayAsync(rel.Url);
 string sha=Convert.ToHexString(SHA256.HashData(raw));
 if(rel!=null&&rel.Hash!=""&&!sha.Equals(rel.Hash,StringComparison.OrdinalIgnoreCase))throw new IOException("SHA-256 mismatch.");
 if(Blocked(m,new("",Hash:sha)))throw new IOException("September Widescreen Fix held after a startup crash.");var data=Package(m,raw);EnableFixes(m,data);if(m==mods[3]&&rel?.Tag=="v10.0.1.1337"&&sha!="0B128F1B8C03AEA349DDFB4C9BE1373AD1B35853881ECDA24B453F3B465A5433")throw new IOException("Extra Options archive differs from the tested release.");
 if(data.All(x=>x.Value!=null&&File.Exists(x.Key)&&File.ReadAllBytes(x.Key).SequenceEqual(x.Value))||(rel!=null&&rel.Hash!=""&&m!=mods[8]&&m!=mods[9])){CommitMod(m,data,rel,sha);return;} string note=m.Note+"\n\n"+(rel==null?"Local import • verify the source yourself":m.Repo+" • "+rel.Tag)+(rel?.Hash.Length>0?" • GitHub SHA-256 verified":"\nNo published checksum verified. Only continue if you trust this file.")+"\nSHA-256 "+sha+"\n\n"+string.Join("\n",data.Keys)+"\n\nThe selected plugin will be enabled. A rollback ZIP will be created.";
 message="No files changed";if(await Confirm(m.Name,note,m.Active?"Replace":"Install")){CommitMod(m,data,rel,sha);}}
 async void Work(Func<Task> fn){
 if(waiting)return;waiting=true;main.IsHitTestVisible=false;info.Text="Working…";
 try{await fn();}catch(Exception e){message=e.Message;}finally{waiting=false;main.IsHitTestVisible=true;if(!quit)Render(false);}}
  int checkId;
 async void CheckOnLaunch(){
 if(!File.Exists("speed.exe")||File.Exists(Checks)&&File.GetLastWriteTimeUtc(Checks)>DateTime.UtcNow.AddHours(-6))return;
 int round=checkId;
 try{
 var list=mods.Where(x=>x.Repo!="").Append(self).ToArray();
 var found=await Task.WhenAll(list.Select(Fetch));
 if(quit||waiting||round!=checkId)return;
 results=list.Zip(found).ToDictionary(x=>x.First,x=>x.Second);
 checkedAt=DateTime.Now.ToString("HH:mm")+"   /   "+found.Count(x=>x.Tag!="Unavailable")+" of "+list.Length+" sources available";
 SaveChecks();
 if(!quit&&!waiting&&!painting&&(page==0||page==7||onUpdates||page==8&&query==""))Render(false);
 }catch{ /* Local play and manual updates remain available offline. */ }}

 async Task Scan(){checkId++;info.Text="Checking updates…";cache.Clear();digests.Clear();
 var list=mods.Where(x=>x.Repo!="").Append(self).ToArray();
 var found=await Task.WhenAll(list.Select(Fetch));results=list.Zip(found).ToDictionary(x=>x.First,x=>x.Second);
 checkedAt=DateTime.Now.ToString("HH:mm")+"    •    "+found.Count(x=>x.Tag!="Unavailable")+" of "+list.Length+" feeds reached";SaveChecks();message=checkedAt;}
 void Card(StackPanel list,string name,string desc,params Button[] buttons){
 var grid=GridOf(0,-1);grid.ColumnSpacing=10;var words=new StackPanel{Spacing=4};words.Children.Add(T(name,15,null,true));words.Children.Add(T(desc,12,muted));Put(grid,words);
 var controls=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6,VerticalAlignment=VerticalAlignment.Center};foreach(var b in buttons)controls.Children.Add(b);Put(grid,controls,1);
 list.Children.Add(new Border{Child=grid,Background=Brush(20,255,255,255),CornerRadius=new CornerRadius(8),Padding=new Thickness(14,10,14,10)});}
 static string Compare(Mod m,Release rel){
 if(SameVersion(m,rel))return "Current release   /   "+rel.Tag;if(Blocked(m,rel))return "Build on hold • known startup crash";if(rel==null)return m.Repo==""?(m.Active?"Installed locally   /   Manual updates":"Manual import"):(Badge(m,rel)=="Updated"?"Matches verified package":"No release check yet");
 string s=rel.Tag;
 if(m==mods[1]&&DateTime.TryParseExact(m.Local,"dd.MM.yyyy",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var date)&&DateTime.TryParseExact(s,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var release))s+=release>date?" / newer package":release==date?" / same date":" / local newer";else if(Version.TryParse(m.Local,out var local)&&Version.TryParse(s.TrimStart('v','V'),out var remote))s+=(remote>local?" • newer tag":remote==local?" • same version":" • check build");
 return s+"   "+rel.Note;}
 static string Snippet(Release r,string q){if(r==null||q.Trim().Length<2)return "";var s=Regex.Replace(r.Details??"",@"\s+"," ");int n=s.IndexOf(q.Trim(),StringComparison.OrdinalIgnoreCase);if(n<0)return "";int start=Math.Max(n-28,0);return "\n…"+s.Substring(start,Math.Min(120,s.Length-start))+"…";} void Finder(){
 var header=GridOf(0,-1);header.ColumnSpacing=8;var search=new TextBox{PlaceholderText="Search by mod, feature or author",Text=query};Put(header,search);Put(header,Btn("Clear search",()=>search.Text=""),1);
 content.Children.Add(header);content.Children.Add(T(checkedAt+"    /    Verified updates install immediately with backup",12,muted));var list=new StackPanel{Spacing=6};content.Children.Add(list);
 void Filter(){
 list.Children.Clear();bool Has(string s)=>s.Contains(query.Trim(),StringComparison.OrdinalIgnoreCase);
 foreach(var m in mods.Where(m=>Has(m.Name+" "+m.Note+" "+m.Repo+" "+results.GetValueOrDefault(m)?.Details))){
 var rel=results.GetValueOrDefault(m);var buttons=new List<Button>{Btn("Import",()=>Work(()=>InstallMod(m,null)))};
 if(File.Exists(m.Path+".off")||m.Repo!=""&&m!=mods[9])buttons.Add(DirectButton(m,rel));else buttons.Add(Btn("Source",()=>Open(m.Url)));
 Component(list,m,m.Note+Snippet(rel,query),buttons.ToArray());}
 foreach(var g in guides.Where(g=>Has(g.name+" "+g.note)))Card(list,g.name,g.note,Btn("Author guide",()=>Open(g.link)));
 if(list.Children.Count==0)list.Children.Add(T("No matching fixes. Try HUD, rain or camera.",14));}
 Filter();search.TextChanged+=(_,_)=>{query=search.Text;Filter();};}
 static readonly Mod self=new("NFSMW Toolkit Launcher","NFSMW Toolkit Launcher.exe","marcomartins20/game-toolkit-launchers",@"^NFSMW-Toolkit-Launcher-[\d.]+\.zip$","Launcher");
 void Updates(){ToolkitRow();foreach(var m in mods.OrderByDescending(m=>Inspect(m).Title=="Update available").ThenByDescending(m=>m.Active)){var r=results.GetValueOrDefault(m);var buttons=new List<Button>();if(File.Exists(m.Path+".off")||m.Repo!=""&&m!=mods[9])buttons.Add(DirectButton(m,r));else buttons.Add(Btn("Import ZIP",()=>Work(()=>InstallMod(m,null))));Component(content,m,!m.Active?m.Note:"",buttons.ToArray());}} async Task UpdateSelf(Release r){
 RequireClean();if(!await Confirm("Update toolkit?",r.Tag+" • The toolkit will restart.","Continue"))return;
 var bytes=await net.GetByteArrayAsync(r.Url);if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals(r.Hash,StringComparison.OrdinalIgnoreCase))throw new IOException("Invalid package.");
 string dir="LauncherUpdates/"+Guid.NewGuid().ToString("N")+"/";
 using var z=new ZipArchive(new MemoryStream(bytes));
 foreach(var name in new[]{"Hub.dll","ToolkitUpdate.exe"})PutFile(dir+name,Bytes(z.GetEntry("LauncherUI/"+name)??throw new IOException("Missing launcher file.")));
 PutFile(dir+"Apply.exe",File.ReadAllBytes("LauncherUI/ToolkitUpdate.exe"));
 var ps=new ProcessStartInfo(Path.GetFullPath(dir+"Apply.exe")){UseShellExecute=false};ps.ArgumentList.Add(Environment.ProcessId.ToString());ps.ArgumentList.Add(self.Path);Process.Start(ps);quit=true;Close();}
}







