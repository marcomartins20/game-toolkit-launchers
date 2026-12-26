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
        CheckPath(FileAt(name)); Guard(name,input);
        if (Hash(input) == Hash(output)) return;
        before.Add(name, input);
        after.Add(name, output);
        Console.WriteLine("  Update   " + name);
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
                if(start<0 && section==padSection){lines.Add("");start=lines.Count;lines.Add("["+section+"]");}
                if(start<0) throw new IOException("Missing ["+section+"] in "+name);
                lines.Insert(start+1,key+"="+value);
            }
        });
        Plan(name,bytes,enc.GetBytes(String.Join(nl,lines)));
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
        string folder=Path.Combine(root,"PariahData","Backups","Pariah-backup-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6),"System");
        Directory.CreateDirectory(folder); lastBackup=folder;
        Console.WriteLine("  Backup   "+folder);
        foreach(var pair in before) {
            string copy=Path.Combine(folder,pair.Key);
            File.WriteAllBytes(copy,pair.Value);
            if(Hash(File.ReadAllBytes(copy))!=Hash(pair.Value)) throw new IOException("Backup failed.");
        }
        Seal(folder); var done=new Stack<string>();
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
}
