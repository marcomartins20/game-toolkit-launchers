using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Controls;
namespace Hub;
public partial class Home{
 const string Legacy="! Portable Save",Key="CustomUserFilesDirectoryInGameDir",Standard="Saves";
 static string SaveRoot=>Get(W,Key)==Legacy?Legacy:Standard;
 static string S=>SaveRoot+"/NFS Most Wanted/";
 static string G=>S+"Settings.ini";
 static string[] configs=>new[]{W,G,R,E,M,X};
 static string Normalize(string p)=>p.StartsWith(Legacy+"/",StringComparison.OrdinalIgnoreCase)||p.StartsWith(Standard+"/",StringComparison.OrdinalIgnoreCase)?SaveRoot+p[p.IndexOf('/')..]:p;
 static string Digest(string f){using var s=File.OpenRead(f);return Convert.ToHexString(SHA256.HashData(s));}
 static void MoveSaves(){
 Guard();Safe(Legacy);Safe(Standard);Safe(W);
 if(Get(W,Key)!=Legacy||!File.Exists(G)||Get(W,"WriteSettingsToFile")!="1")throw new IOException("Check the existing portable save settings.");
 if(Directory.Exists(Standard)||File.Exists(Standard))throw new IOException("Saves already exists. Both folders were left intact.");
 var files=new List<string>{W};
 void Collect(string dir){Safe(dir);foreach(string p in Directory.EnumerateFileSystemEntries(dir)){Safe(p);if(Directory.Exists(p))Collect(p);else files.Add(p.Replace('\\','/'));}}
 Collect(Legacy);
 var copy=Snapshot(files);var cfg=enc.GetBytes(Change(enc.GetString(copy[W]),Key,Standard));
 Backup(copy,"Save migration");Guard();
 Directory.Move(Legacy,Standard);
 try{
 foreach(var pair in copy.Where(a=>a.Key!=W)){
 string dest=Standard+pair.Key[Legacy.Length..];
 if(!File.ReadAllBytes(dest).SequenceEqual(pair.Value))throw new IOException("Save verification failed.");}
 PutFile(W,cfg);if(Get(W,Key)!=Standard||!File.Exists(G))throw new IOException("Save path check failed.");
 }catch{Directory.Move(Standard,Legacy);PutFile(W,copy[W]);throw;}}
 void SaveLocation(){
 if(Get(W,Key)==Legacy)Row("Save folder  /  "+Legacy,"Move all profiles and settings into Saves. A backup is created first.",Act("Move to Saves",()=>{RequireClean();MoveSaves();message="Moved and verified "+Profiles().Count()+" profiles";}));
 else if(Get(W,Key)==Standard)Row("Save folder  /  Saves",S,Act("Open Saves",()=>Open(Path.GetFullPath(Standard))));
 else Row("Save folder","Unsupported configuration. No folders will be moved.");}
 const string History="LauncherData/Installed.json",LastRun="LauncherData/LastRun.json",Checks="LauncherData/Checks.json";
 record Receipt(string Fingerprint,string Tag,string Package);
 static Dictionary<string,Receipt> ReadLog(string path){
 try{return JsonSerializer.Deserialize<Dictionary<string,Receipt>>(File.ReadAllText(path))??new();}catch{return new();}}
 static void SaveLog(string path,Dictionary<string,Receipt> log)=>PutFile(path,JsonSerializer.SerializeToUtf8Bytes(log));
 static string Known(string sha)=>sha switch{
 "40E90B8BF6A76C71D2997690F2DF7223CB4B49B229CD41F5C484DB4C7938A8C8"=>"1.22",
 "5AE5D3104DCA0858D8EAFE2DD0C48536857CF7E0C87756615E52B5E5BB5E3739"=>"1.0.1",
 "AB9C6E4939AE7E2BCA628D795D2478C2C11D15E2A18554F93223960B94BCD137"=>"1.0.0.800",
 "32BC3AE6C3F36218AE507B666D8FB816C2263FDB7819498286BCA11537EC8FF2"=>"10.0.1.1337",
 "7212BAAB459E5BD9B648F03AFA11D29869A71D8A1578E679F7479CA0BCBD83FA"=>"10.1.4",_=>""};
 static readonly Dictionary<string,(long ticks,long size,string hash)> digests=new();
 static string Finger(Mod m){
 var f=new FileInfo(m.Path);if(!f.Exists)return "";
 if(!digests.TryGetValue(m.Path,out var d)||d.ticks!=f.LastWriteTimeUtc.Ticks||d.size!=f.Length)digests[m.Path]=(f.LastWriteTimeUtc.Ticks,f.Length,Digest(m.Path));
 return digests[m.Path].hash;}
 static string Identified(Mod m){
 string sha=Finger(m),known=Known(sha);
 if(known!="")return known;
 var previous=ReadLog(History).GetValueOrDefault(m.Path);
 if(previous?.Fingerprint==sha&&previous.Tag!="")return previous.Tag.TrimStart('v','V');
 return FileVersionInfo.GetVersionInfo(Path.GetFullPath(m.Path)).FileVersion??"Unversioned";}
 static string StateOf(Mod m){
 if(!m.Active)return File.Exists(m.Path+".off")?"Disabled":"Not installed";
 if(File.Exists(m.Path+".off"))return "Duplicate .off file";
 if(m!=mods[0]&&!mods[0].Active)return "Needs ASI Loader";
 if(m==mods[6]&&(!mods[1].Active||Get(W,"FixHUD")!="1"))return "Needs HUD fix";
 if(m==mods[4]&&Get(R,"HDReflections")=="0")return "Off in settings";
 if(m==mods[11]&&!mods[10].Active)return "Needs Custom Menus";
 var r=ReadLog(LastRun).GetValueOrDefault(m.Path);
 if(r!=null&&r.Fingerprint==Finger(m))return r.Tag=="yes"?"Loaded last run":"Not loaded last run";
 return "Enabled";}
 static async Task ObserveGame(Process game){
 try{
 for(int i=0;i<8;i++){
 await Task.Delay(1300);if(game.HasExited)return;game.Refresh();
 var loaded=game.Modules.Cast<ProcessModule>().Select(x=>x.FileName).ToHashSet(StringComparer.OrdinalIgnoreCase);
 if(!loaded.Contains(Path.GetFullPath(mods[0].Path)))continue;
 var active=mods.Where(x=>x.Active).ToArray();
 var report=active.ToDictionary(m=>m.Path,m=>new Receipt(Finger(m),loaded.Contains(Path.GetFullPath(m.Path))?"yes":"no",""));
 if(i>=2||report.Values.All(r=>r.Tag=="yes"))SaveLog(LastRun,report);
 if(report.Values.All(r=>r.Tag=="yes"))break;
 }
 }catch(Exception){/* Inspection is optional and must not interrupt gameplay. */}}
 static bool SameVersion(Mod m,Release r){
 if(!m.Active||r==null||r.Tag=="Unavailable")return false;
 string local=m.Local,remote=r.Tag.TrimStart('v','V');
 if(local==remote)return true;
 if(m==mods[1]&&DateTime.TryParseExact(local,"dd.MM.yyyy",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var date)&&date.ToString("yyyy-MM-dd")==remote)return true;
 var receipt=ReadLog(History).GetValueOrDefault(m.Path);
 if(receipt?.Fingerprint==Finger(m)&&r.Hash!=""&&receipt.Package.Equals(r.Hash,StringComparison.OrdinalIgnoreCase))return true;
 return false;}
 static string LocalState(Mod m)=>m.Active?StateOf(m)+"   /   "+m.Local:StateOf(m);
 static string Badge(Mod m,Release r){
 if(!m.Active)return File.Exists(m.Path+".off")?"Enable":"Install";
 if(Blocked(m,r))return "On hold";
 if(r==null&&Known(Finger(m))!=""&&Pinned(m)!=null)return "Updated";
 if(r==null&&m.Repo!=""&&ReadLog(History).GetValueOrDefault(m.Path)?.Fingerprint==Finger(m)&&ReadLog(History)[m.Path].Tag!="")return "Updated";
 if(r==null)return "Check";
 if(SameVersion(m,r))return "Updated";
 if(r.Tag=="Unavailable")return "Retry";if(r.Url==""&&r.Note!="Last check")return "Check";
 if(Version.TryParse(m.Local,out var local)&&Version.TryParse(r.Tag.TrimStart('v','V'),out var remote)&&remote<local)return "Local newer";
 return "Update";}
 void Remember(Mod m,Release rel,string sha){
 digests.Remove(m.Path);
 var log=ReadLog(History);string tag=rel?.Tag??Known(Finger(m));
 if(tag==""&&log.TryGetValue(m.Path,out var prev)&&prev.Fingerprint==Finger(m))tag=prev.Tag;
 log[m.Path]=new(Finger(m),tag,sha);SaveLog(History,log);}
 void SaveChecks(){
 var log=results.ToDictionary(x=>x.Key.Path,x=>new Receipt("",x.Value.Tag,x.Value.Hash));SaveLog(Checks,log);}
 void ReadChecks(){
 if(!File.Exists(Checks))return;
 var log=ReadLog(Checks);
 foreach(var m in mods.Append(self))if(log.TryGetValue(m.Path,out var entry)&&!string.IsNullOrEmpty(entry.Tag))
 results[m]=new(entry.Tag,"",entry.Package??"","Last check");
 checkedAt="Last check  "+File.GetLastWriteTime(Checks).ToString("dd MMM  HH:mm");}
 void EnableFixes(Mod m,Dictionary<string,byte[]> plan){
 if(File.Exists(m.Path+".off")){if(m.Active)throw new IOException("Resolve the duplicate .off file first.");plan[m.Path+".off"]=null;}
 if(m==mods[6]||m==mods[2]){
 if(!mods[1].Active||!File.Exists(W))throw new IOException("A configured Widescreen Fix is required.");
 string k=m==mods[6]?"FixHUD":"ImproveGamepadSupport",v=m==mods[6]?"1":"0";
 if(Get(W,k)!=v)plan[W]=enc.GetBytes(Change(Read(W),k,v));}
 if(m==mods[4]&&Get(R,"HDReflections")=="0")plan[R]=enc.GetBytes(Change(Read(R),"HDReflections","1"));}
 void CommitMod(Mod m,Dictionary<string,byte[]> data,Release rel,string sha){
 Guard();var expected=Convert.ToHexString(SHA256.HashData(data[m.Path]));
 bool same=data.All(x=>x.Value==null?!File.Exists(x.Key):File.Exists(x.Key)&&File.ReadAllBytes(x.Key).SequenceEqual(x.Value));
 if(!same)Apply(data,"Mod install");
 if(!File.Exists(m.Path)||Digest(m.Path)!=expected||File.Exists(m.Path+".off"))throw new IOException("Activation failed. Check backups.");
 Remember(m,rel,sha);
 message=m.Name+"  /  "+m.Local+"  /  "+(same?"Already installed": "Enabled • backup saved");}
 void TogglePlugin(Mod m){
 RequireClean();string a=m.Path,b=a+".off";bool enable=!m.Active;
 if(enable)(a,b)=(b,a);
 if(!enable&&m==mods[10]&&mods[11].Active)throw new IOException("Disable Camera Settings first.");
 if(enable&&m==mods[11]&&!mods[10].Active)throw new IOException("Enable Custom Menus first.");
 if(File.Exists(b))throw new IOException("Destination exists.");Safe(a);
 var plan=new Dictionary<string,byte[]>{{a,null},{b,File.ReadAllBytes(a)}};
 if(enable){ValidatePlugin(plan[b]);EnableFixes(m,plan);}
 Apply(plan,"Plugins");digests.Remove(m.Path);message=m.Name+(enable?" enabled":" disabled");}
 static readonly Microsoft.UI.Xaml.Media.SolidColorBrush Good=Brush(255,111,226,164),Warn=Brush(255,255,203,81),Bad=Brush(255,255,130,124);
 record Status(string Title,Microsoft.UI.Xaml.Media.SolidColorBrush Color,string Detail);
 Status Inspect(Mod m){
 var r=results.GetValueOrDefault(m);var state=StateOf(m);
 if(!m.Active)return new(state,muted,File.Exists(m.Path+".off")?"Ready to enable":"");
 if(state.StartsWith("Needs")||state.StartsWith("Duplicate")||state=="Not loaded last run")return new("Check setup",Bad,state);
 if(state=="Off in settings")return new("Disabled",muted,state);
 if(Blocked(m,r))return new("On hold",Bad,"Startup crash in newer build");
 if(r?.Tag=="Digest changed")return new("Blocked",Bad,"Package checksum changed");
 if(r?.Tag=="Unavailable")return new("Check failed",Bad,"Release service unavailable");
 string badge=Badge(m,r);
 if(badge=="Updated")return new("Updated",Good,state);
 if(badge=="Local newer")return new("Installed",Good,"Local version is newer");
 if(badge=="Update"&&r!=null){
 bool newer=Version.TryParse(m.Local,out var local)&&Version.TryParse(r.Tag.TrimStart('v','V'),out var remote)&&remote>local;
 if(m==mods[1]&&DateTime.TryParseExact(m.Local,"dd.MM.yyyy",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var date)&&DateTime.TryParseExact(r.Tag,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var next))newer=next>date;
 if(newer)return new("Update available",Warn,m.Local+" → "+r.Tag);}
 return new("Installed",Good,state+(m.Repo==""?"   /   Manual updates":""));}
 bool ToolkitNew=>results.TryGetValue(self,out var r)&&Version.TryParse(r.Tag.TrimStart('v','V'),out var n)&&n>Version.Parse(current);
 string[] PendingNames()=>mods.Where(m=>m.Active&&Inspect(m).Title=="Update available").Select(m=>m.Name).Concat(ToolkitNew?new[]{"Toolkit"}:Array.Empty<string>()).ToArray();
 void Notice(string[] names){
 if(names.Length==0)return;
 var g=GridOf(0,-1);g.ColumnSpacing=12;
 var stack=new StackPanel{Spacing=3};
 stack.Children.Add(T(names.Length==1?"1 update available":names.Length+" updates available",15,Warn,true));
 stack.Children.Add(T(string.Join("   /   ",names),13));Put(g,stack);
 if(!onUpdates)Put(g,Btn("View updates",OpenUpdates),1);
 content.Children.Add(new Border{Child=g,Background=Brush(26,255,195,53),BorderBrush=Brush(85,255,195,53),BorderThickness=new Microsoft.UI.Xaml.Thickness(1),CornerRadius=new Microsoft.UI.Xaml.CornerRadius(8),Padding=new Microsoft.UI.Xaml.Thickness(14,9,14,9)});}
 void Component(StackPanel list,Mod m,string detail,params Button[] actions){
 var status=Inspect(m);var grid=GridOf(0,-1);grid.ColumnSpacing=12;
 var stack=new StackPanel{Spacing=3};
 var line=new StackPanel{Orientation=Orientation.Horizontal,Spacing=10};
 line.Children.Add(T(m.Name,15,null,true));
 if(m.Active)line.Children.Add(T(m.Local,12,muted));
 stack.Children.Add(line);
 var statusLine=new StackPanel{Orientation=Orientation.Horizontal,Spacing=8};
 statusLine.Children.Add(T("●  "+status.Title,13,status.Color,true));
 if(status.Detail!="")statusLine.Children.Add(T(status.Detail,12,muted));
 stack.Children.Add(statusLine);
 if(!string.IsNullOrWhiteSpace(detail))stack.Children.Add(T(detail,12,muted));
 Put(grid,stack);
 var controls=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6,VerticalAlignment=Microsoft.UI.Xaml.VerticalAlignment.Center};
 foreach(var b in actions){
 if((string)b.Tag is "Updated" or "On hold" or "Local newer")continue;
 if(status.Title=="Update available"&&b.Content as string=="Update"){b.Background=Warn;b.Foreground=Brush(255,20,19,14);b.FontWeight=Microsoft.UI.Text.FontWeights.SemiBold;}
 controls.Children.Add(b);}
 Put(grid,controls,1);
 var c=status.Color.Color;byte alpha=(byte)(status.Color==muted?10:17);
 list.Children.Add(new Border{Child=grid,Background=Brush(alpha,c.R,c.G,c.B),BorderBrush=Brush(48,c.R,c.G,c.B),BorderThickness=new Microsoft.UI.Xaml.Thickness(1),CornerRadius=new Microsoft.UI.Xaml.CornerRadius(8),Padding=new Microsoft.UI.Xaml.Thickness(14,10,14,10)});}
 void InstalledPage(){
 content.Children.Add(T("Enabled means ready to load. After Play, the launcher checks which plugins the game actually loaded.",13,muted));
 foreach(var m in mods){
 var buttons=new List<Button>();
 if(!m.Core&&(m.Active||File.Exists(m.Path+".off")))buttons.Add(Btn(m.Active?"Disable":"Enable",()=>Work(()=>{TogglePlugin(m);return Task.CompletedTask;})));
 if(m.Repo!=""&&m!=mods[9]&&(!File.Exists(m.Path+".off")))buttons.Add(DirectButton(m,results.GetValueOrDefault(m)));
 if(m.Repo==""||!m.Active)buttons.Add(Btn("Import",()=>Work(()=>InstallMod(m,null))));
 Component(content,m,m.Note,buttons.ToArray());}}
 void ToolkitRow(){
 var r=results.GetValueOrDefault(self);
 bool ok=r?.Tag.TrimStart('v','V')==current;
 var col=ToolkitNew?Warn:ok?Good:r?.Tag=="Unavailable"?Bad:muted;
 string title=ToolkitNew?"Update available   "+r.Tag:ok?"Updated":r?.Tag=="Unavailable"?"Check failed":"Not checked";
 var g=GridOf(0,-1);var stack=new StackPanel{Spacing=4};stack.Children.Add(T("SkyforgerPT Toolkit   /   "+current,16,null,true));stack.Children.Add(T("●  "+title,13,col,true));stack.Children.Add(T(checkedAt,12,muted));Put(g,stack);
 if(ToolkitNew&&r.Hash!="")Put(g,Btn("Update toolkit",()=>Work(()=>UpdateSelf(r))),1);
 content.Children.Add(new Border{Child=g,Background=Brush(19,255,255,255),Padding=new Microsoft.UI.Xaml.Thickness(14,10,14,10),CornerRadius=new Microsoft.UI.Xaml.CornerRadius(8)});}

}

