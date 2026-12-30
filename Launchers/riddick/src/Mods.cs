using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.IO.Compression;
using Microsoft.Win32;

partial class R {
 static Dictionary<string,string> known=new Dictionary<string,string>{
{"DarkAthena.exe","27ADAC97C5F59612C899C8FAC614F6A29FE60F4620BCB9A8FA5889EDA712556F"},
{"dvm.dll","CA8FE8D6F44F7503735D7A664E3809254BA120A8B306A6FD180A5F467F62661A"},
{"MCCDyn.dll","FA4C995CB066626E1FB3D85ADFBC965EFEA4A92E724A72C6B7AE135A1DE58AEE"},
{"MSystem.dll","8CDE669FB7B4F742565A3009920E3C2014F7A889431E636336BEF2AF8A67F770"},
{"MXR.dll","2BD57D34930279ED6DA521850FA0C381F1889651C0348D116D5BB8310D038673"},
{"RndrGL.dll","B07BAAC43CE4BBF6E0A73ACDD31AE34E8BAC76A6A4C9CA15BDD5C0DE8898EAD0"},
 };
 const string shader=@"System\GL\HLInclude_GLSL.xrg",grain=@"System\GL\HL_Shading\XREngine_Final5.fp",menu=@"Content\GUI\CubeWnd.xrg",tint=@"Content\Textures\ColorCorrection.xtc";
 const string stockGui="47204BFCE54DEF637447EEDD69913409A83668E8F35A6F99BA69525F653878D3";
 const string origGL="7DF9D100C87E554854A8AB1F11D2544AAB52270E8AA205E2EA18055B5D5705CA";
 const string fixedGL="8D83146EF36C8EA4267C6A7C1B77355028273086DB3A1A103F6236907514F509";
 const string origGrain="79F2301724A6E11F4E6F710060F6513F92D4A56027E607A9CBA925E2A22B32DB";
 const string origTint="69598114851496031F59222A655D1A0849A41380F363940ECB19F29168A7ABD1";
 const string gline="final.rgb = saturate(final.rgb + grainfull.rgb*0.05 - splat3(0.025));",gnone="final.rgb = saturate(final.rgb); // Riddick Launcher";
 const string intro="cg_rootmenu(\\\"esrbfork\\\")",skip="cg_rootmenu(\\\"main\\\") /* RDK */";
 const string dbg="cheat(\\\"cg_rootmenu('GAMEMENU2')\\\")",direct="cg_rootmenu('GAMEMENU2')";
 static string Digest(byte[] bytes){using(var h=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(h.ComputeHash(bytes)).Replace("-","");}
 static string TextOf(string file){return enc.GetString(File.ReadAllBytes(At(file)));}
 static string ModFile(string file){return Path.Combine(data,"Originals",Path.GetFileName(file));}
 static void Keep(string file){
   var p=At(file);Plain(p);Folder(data);Folder(Path.Combine(data,"Originals"));var copy=ModFile(file);
   if(!File.Exists(copy))File.Copy(p,copy);
   Plain(copy);
 }
 static void Change(string file,string old,string next){
   Closed();Check(TextOf(file)==old&&old!=next,"Unexpected or changed file. Refresh and retry.");
   Keep(file);Write(At(file),enc.GetBytes(next));
 }
 static string Glsl(string s,bool fix){
   foreach(string item in new[]{"texture2D(_tex, _st","textureCube(_tex, _str"}){
     string a=item+", _bias);",b=item+");";
     s=s.Replace(fix?a:b,fix?b:a);
   }
   Check(Digest(enc.GetBytes(s))==(fix?fixedGL:origGL),"Unsupported shader revision.");return s;
 }
 static string GuiBase(string s){return s.Replace("cg_rootmenu(\\\"main\\\")\" // RDK skip",intro+"\"").Replace(direct+"\" // RDK debug",dbg+"\"");}
 static string Gui(string s,bool fast,bool debug){
   s=GuiBase(s);
   Check(Digest(enc.GetBytes(s))==stockGui,"Custom menu detected. Restore the original first.");
   if(fast)s=s.Replace(intro+"\"","cg_rootmenu(\\\"main\\\")\" // RDK skip");
   if(debug)s=s.Replace(dbg+"\"",direct+"\" // RDK debug");
   return s;
 }
 const string OriginalCubeIni="A76F35B9D47A862817F884474104C721B768838ADBBF6BD424A163FFF27957C3";
 static string CubeIni{get{return Path.Combine(bin,"Riddick-CUbe-UW-config.ini");}}
 static string CubeHeld{get{return Path.Combine(data,"Borderless.original.ini");}}
 static byte[] CubeDesktop(byte[] bytes,string width,string height){
   string original=enc.GetString(bytes);
   return enc.GetBytes(original.Replace("width=auto","width="+width).Replace("height=auto","height="+height).Replace("borderless=false","borderless=true").Replace("resfix2=false","resfix2=true"));
 }
 static bool cubeSession;
 static void BeginCubeDesktop(){
   cubeSession=false;
   if(options.Get("Window")!="2"||!File.Exists(CubeIni)||!File.Exists(manifest))return;
   var mod=Path.Combine(bin,"Riddick CUbe UW.asi");
   if(!File.Exists(mod)||Hash(mod)!="9630C7D46CC02108E48F39538DDD46A3B1188174C1687FB464DCAD44B33CF5EA")return;
   Plain(CubeIni);
   byte[] original=File.ReadAllBytes(CubeIni);
   if(Digest(original)!=OriginalCubeIni)return;
   var display=Screen(-1);if(display==null)return;
   File.Copy(CubeIni,CubeHeld,false);
   Check(Hash(CubeHeld)==OriginalCubeIni,"CUbe settings changed during startup.");
   Write(CubeIni,CubeDesktop(original,display[0].ToString(),display[1].ToString()));cubeSession=true;
 }
 static void EndCubeDesktop(){
   cubeSession=false;
   if(!File.Exists(CubeHeld))return;
   Plain(CubeHeld);Plain(CubeIni);
   var original=File.ReadAllBytes(CubeHeld);
   Check(Digest(original)==OriginalCubeIni,"Review the CUbe backup before launching.");
   string current=Hash(CubeIni);
   var dims=System.Text.RegularExpressions.Regex.Match(enc.GetString(File.ReadAllBytes(CubeIni)),@"(?m)^width=(auto|[0-9]{3,5})\r?\nheight=(auto|[0-9]{3,5})\r?$");
   if(dims.Success){
     var expected=CubeDesktop(original,dims.Groups[1].Value,dims.Groups[2].Value);
     var prior=enc.GetBytes(enc.GetString(expected).Replace("resfix2=true","resfix2=false"));
     if(current==Digest(expected)||current==Digest(prior))Write(CubeIni,original);
   }
   Check(Hash(CubeIni)==OriginalCubeIni,"CUbe settings changed. Original retained in RiddickData.");
   File.Delete(CubeHeld);
 }
 static string manifest{get{return Path.Combine(data,"CubeUW.files");}}
 static bool LooksLikeCube(string name){
   var s=name.ToLowerInvariant().Replace(" ","").Replace("_","").Replace("-","");
   return s.Contains("riddick")||s.Contains("cubeuw")||s.Contains("darkathena");
 }
 static bool ExternalCube(){
   return Directory.Exists(bin)&&new[]{bin,Path.Combine(bin,"scripts"),Path.Combine(bin,"plugins")}.Where(Directory.Exists).Any(dir=>Directory.GetFiles(dir).Any(f=>LooksLikeCube(Path.GetFileName(f))&&new[]{".ini",".asi",".toml",".cfg",".json"}.Contains(Path.GetExtension(f).ToLowerInvariant())));
 }
 static string PluginPath(string name){
   name=name.Replace('/','\\');string[] p=name.Split('\\');string file=p.Last();
   Check(p.Length==1||p.Length==2&&new[]{"plugins","scripts"}.Contains(p[0].ToLowerInvariant()),"Unsupported mod folder.");
   Check(System.Text.RegularExpressions.Regex.IsMatch(file,@"^[A-Za-z0-9_][A-Za-z0-9_. -]{0,80}\.(ini|asi|dll|toml|json|cfg|txt|md|log)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase),"Unsupported mod file: "+file);
   Check(!known.ContainsKey(file),"The mod cannot replace engine files.");Plain(bin);
   string parent=p.Length==1?bin:Path.Combine(bin,p[0]);if(Directory.Exists(parent))Plain(parent);
   return Path.Combine(parent,file);
 }
 static void ImportCube(){
   Closed();Check(!File.Exists(manifest)&&!ExternalCube(),"Existing mod detected.");
   var d=new OpenFileDialog{Title="Select the original CUbe UW ZIP by mvico",Filter="CUbe UW archive|*.zip"};
   if(d.ShowDialog(win)!=true)return;
   Check(LooksLikeCube(Path.GetFileName(d.FileName)),"Choose the original Riddick CUbe UW archive.");
   using(var z=ZipFile.OpenRead(d.FileName)){
     Check(z.Entries.Count<=40,"Unexpected archive layout.");
     var files=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
     long total=0;
     foreach(var e in z.Entries.Where(x=>x.Name.Length!=0)){
       string name=e.FullName.Replace('/','\\');
       if(name.IndexOf('\\')>=0&&LooksLikeCube(name.Split('\\')[0]))name=name.Substring(name.IndexOf('\\')+1);
       string target=PluginPath(name);
       Check(!File.Exists(target)&&!Directory.Exists(target),"Already installed or conflicting file: "+name);
       using(var m=new MemoryStream())using(var stream=e.Open()){
         byte[] block=new byte[8192];int count;
         while((count=stream.Read(block,0,block.Length))>0){total+=count;Check(total<=32000000,"Archive too large.");m.Write(block,0,count);}
         files.Add(name,m.ToArray());
       }
     }
     Check(files.Keys.Any(n=>n.EndsWith(".dll",StringComparison.OrdinalIgnoreCase)||n.EndsWith(".asi",StringComparison.OrdinalIgnoreCase)),"No mod library found.");
     if(!Ask("Install these files beside DarkAthena.exe?\n\n"+String.Join("\n",files.Keys)+"\n\nOnly proceed with mvico's original Nexus Mods download. Mod libraries run with the game. Publisher not verified."))return;
     Folder(data);var written=new List<string>();
     try{
       foreach(var kv in files){
         string path=PluginPath(kv.Key);Folder(Path.GetDirectoryName(path));
         using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write)){written.Add(path);f.Write(kv.Value,0,kv.Value.Length);}
         Check(Hash(path)==Digest(kv.Value),"Installation verification failed.");
       }
       File.WriteAllLines(manifest,files.Select(kv=>Digest(kv.Value)+" "+kv.Key));
     }catch{foreach(string path in written)if(File.Exists(path))File.Delete(path);throw;}
   }
 }
 static void RemoveCube(){
   Closed();Plain(manifest);
   var files=File.ReadAllLines(manifest);
   Check(files.Length>0&&files.Length<=40,"Unexpected manifest.");
   foreach(var row in files){
     var path=PluginPath(row.Substring(65));Plain(path);
     Check(Hash(path)==row.Substring(0,64),"Modified mod files are protected. Review "+path);
   }
   if(!Ask("Move the installed CUbe UW files to a local backup?"))return;
   var folder=Path.Combine(data,"Cube-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Folder(folder);
   foreach(var row in files){
     string name=row.Substring(65);string dst=Path.Combine(folder,name);Folder(Path.GetDirectoryName(dst));File.Move(PluginPath(name),dst);
   }
   File.Move(manifest,Path.Combine(folder,"CubeUW.files"));
 }
 static void Colour(bool neutral){
   Closed();string src=neutral?At(tint):ModFile(tint),dst=neutral?ModFile(tint):At(tint);
   Plain(src);Check(!File.Exists(dst)&&Hash(src)==origTint,"Existing color files protected.");
   Folder(Path.GetDirectoryName(dst));File.Move(src,dst);
 }
}
