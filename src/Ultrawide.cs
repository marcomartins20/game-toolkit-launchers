using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

partial class Ultrawide {
    static string system, root;
    static readonly Dictionary<string,byte[]> before = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
    static readonly Dictionary<string,byte[]> after = new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
    static string Hash(byte[] data) {
        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(data)).Replace("-", "");
    }
    static string FileAt(string name) { return Path.Combine(system, name); }
    static void CheckPath(string path) {
        if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("Linked path refused: " + path);
    }
    static void Plan(string name, byte[] input, byte[] output) {
        CheckPath(FileAt(name));
        if (Hash(input) == Hash(output)) return;
        before.Add(name, input);
        after.Add(name, output);
        Console.WriteLine("  Update   " + name);
    }
    static void Package(string name, string target, string[] known, int[] offsets, float[] values) {
        byte[] raw = File.ReadAllBytes(FileAt(name));
        string hash = Hash(raw);
        if (Array.IndexOf(known, hash) < 0)
            throw new IOException("Unknown package " + name + " (SHA256 " + hash + "). Use a supported v1.03 build.");
        byte[] patched = (byte[])raw.Clone();
        for (int i=0; i<offsets.Length; ++i)
            BitConverter.GetBytes(values[i]).CopyTo(patched, offsets[i]);
        if (Hash(patched) != target) throw new IOException("Target mismatch: " + name);
        Plan(name,raw,patched);
        if (hash == target) Console.WriteLine("  Current  " + name);
    }
    // Latin-1 is a byte-preserving transport for single-byte files and UTF-8.
    static void Config(string name, Action<Action<string,string,string,bool>> edit) {
        byte[] bytes = File.ReadAllBytes(FileAt(name));
        Encoding enc = Encoding.GetEncoding(28591);
        if (bytes.Length>=2 && bytes[0]==255 && bytes[1]==254) enc=Encoding.Unicode;
        if (bytes.Length>=2 && bytes[0]==254 && bytes[1]==255) enc=Encoding.BigEndianUnicode;
        string original = enc.GetString(bytes);
        if (Hash(enc.GetBytes(original))!=Hash(bytes) || original.Contains("\0"))
            throw new IOException("Unsupported encoding: " + name);
        string nl = original.Contains("\r\n") ? "\r\n" : "\n";
        var lines = new List<string>(original.Replace("\r\n","\n").Split('\n'));
        edit(delegate(string section,string key,string value,bool required) {
            bool inside=false, found=false;
            int start=-1;
            for(int i=0;i<lines.Count;i++) {
                string line=lines[i].TrimStart('\uFEFF').Trim();
                if (line.StartsWith("[")) {
                    inside=line.Equals("["+section+"]",StringComparison.OrdinalIgnoreCase);
                    if (inside) start=i;
                } else if(inside) {
                    var m=Regex.Match(lines[i],@"^(\s*"+Regex.Escape(key)+@"\s*=\s*)([^;#]*?)(\s*(?:[;#].*)?)$",RegexOptions.IgnoreCase);
                    if(m.Success) {
                        lines[i]=m.Groups[1].Value+value+m.Groups[3].Value;
                        found=true;
                    }
                }
            }
            if(required && !found) {
                if(start<0) throw new IOException("Missing ["+section+"] in "+name);
                lines.Insert(start+1,key+"="+value);
            }
        });
        Plan(name,bytes,enc.GetBytes(String.Join(nl,lines)));
    }
    static void Settings() {
        bool wrap=File.Exists(FileAt("dgVoodoo.conf")) && File.Exists(FileAt("D3D8.dll"))
            && (FileVersionInfo.GetVersionInfo(FileAt("D3D8.dll")).ProductName??"").IndexOf("dgVoodoo", StringComparison.OrdinalIgnoreCase)>=0;
        Config("Pariah.ini", set => {
            const string client="WinDrv.WindowsClient";
            foreach(string prefix in new[]{"Windowed","Fullscreen","Menu"}) {
                set(client,prefix+"ViewportX","3440",true);
                set(client,prefix+"ViewportY","1440",true);
            }
            set(client,"StartupFullscreen",wrap?"False":"True",true);
            set("Engine.HUD","HudScale","0.5",true);
            set("D3DDrv.D3DRenderDevice","HasNVidiaTexM32Tex","1",true);
            set("D3DDrv.D3DRenderDevice","UseVSync","True",true);
            set("D3DDrv.D3DRenderDevice","LevelOfAnisotropy","8",true);
        });
        if(wrap) Config("dgVoodoo.conf", set => {
            set("General","ScalingMode","stretched_ar",true);
            set("GeneralExt","WindowedAttributes","borderless, fullscreensize",true);
            set("GeneralExt","FullscreenAttributes","fake",true);
            set("DirectX","Resolution","desktop",true);
        });
        Console.WriteLine(wrap?"  Display  dgVoodoo / desktop":"  Display  3440 x 1440 fullscreen (no dgVoodoo preset detected)");
        foreach(string path in Directory.GetFiles(system,"*.ini")) {
            string name=Path.GetFileName(path);
            if(!Path.GetExtension(name).Equals(".ini",StringComparison.OrdinalIgnoreCase)) continue;
            bool def=name.Equals("DefUser.ini",StringComparison.OrdinalIgnoreCase);
            if(!def && !name.Equals("User.ini",StringComparison.OrdinalIgnoreCase) &&
                !File.ReadAllText(path).Contains("[PariahSP.SinglePlayerController]")) continue;
            Config(name,set=>{
                if(def) set("Engine.PlayerController","DefaultFOV","110.000000",false);
                set("PariahSP.SinglePlayerController","DefaultFOV","110.000000",false);
            });
        }
    }
    static void Replace(string path,byte[] bytes) {
        string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try {
            File.WriteAllBytes(tmp,bytes);
            if(Hash(File.ReadAllBytes(tmp))!=Hash(bytes)) throw new IOException("Write failed: "+path);
            File.Replace(tmp,path,null);
        } finally { if(File.Exists(tmp)) File.Delete(tmp); }
    }
    static void Apply() {
        if(after.Count==0) {Console.WriteLine("Already up to date.");return;}
        string folder=Path.Combine(root,"Pariah-backup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6),"System");
        Directory.CreateDirectory(folder);
        Console.WriteLine("  Backup   "+folder);
        foreach(var pair in before) {
            string copy=Path.Combine(folder,pair.Key);
            File.WriteAllBytes(copy,pair.Value);
            if(Hash(File.ReadAllBytes(copy))!=Hash(pair.Value)) throw new IOException("Backup failed.");
        }
        var done=new Stack<string>();
        try {
            foreach(var pair in after) {
                string path=FileAt(pair.Key);
                if(Hash(File.ReadAllBytes(path))!=Hash(before[pair.Key])) throw new IOException("File changed: "+pair.Key);
                Replace(path,pair.Value);
                done.Push(pair.Key);
                if(Hash(File.ReadAllBytes(path))!=Hash(pair.Value)) throw new IOException("Verification failed.");
            }
        } catch {
            foreach(string name in done) {
                try {Replace(FileAt(name),before[name]);}
                catch(Exception e){Console.Error.WriteLine("Restore manually from backup: "+name+" "+e.Message);}
            }
            throw;
        }
        Console.WriteLine("Installed. Launch System\\Pariah.exe as usual.");
    }
    static int Main(string[] args) {
        Console.WriteLine("PARIAH  /  ULTRAWIDE     v6.0   |   Windows 1.03");
        bool interactive=args.Length==0;
        try {
            if(!interactive && (args.Length!=2 || (args[0]!="--check" && args[0]!="--apply")))
                throw new ArgumentException("Usage: Pariah-Ultrawide.exe --check|--apply GAME_FOLDER");
            if(interactive) Console.WriteLine("Drag the game folder here or paste its path, then press Enter.");
            root=Path.GetFullPath((interactive?Console.ReadLine():args[1]).Trim().Trim('"'));
            system=Path.Combine(root,"System");
            if(!File.Exists(FileAt("Pariah.exe"))) throw new IOException("Select the folder containing System\\Pariah.exe.");
            CheckPath(system);
            Packages();
            Settings();
            Console.WriteLine("Ready. Files to update: "+after.Count);
            if(!interactive && args[0]=="--check") return 0;
            if(interactive && after.Count>0) {
                Console.Write("Close Pariah. Type YES to back up and install: ");
                if(Console.ReadLine()!="YES") return 0;
            }
            foreach(var game in Process.GetProcessesByName("Pariah"))
                if(String.Equals(game.MainModule.FileName,FileAt("Pariah.exe"),StringComparison.OrdinalIgnoreCase))
                    throw new IOException("Close Pariah before applying.");
            Apply();
            return 0;
        } catch(Exception e) {Console.Error.WriteLine("Stopped. "+e.Message);return 1;}
        finally {if(interactive){Console.WriteLine("Press Enter to close.");Console.ReadLine();}}
    }
}