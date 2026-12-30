using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

partial class Ultrawide {
    static bool forcePreset;
    static void Preset(){
        foreach(var o in opts.Values.Where(o=>o.page!=8))o.value=o.Normalize(o.preset);
        forcePreset=true;
    }
    static void Prepare(){
        before.Clear();after.Clear();Packages();
        bool camera=forcePreset||opts["camera"].Dirty,mode=forcePreset||opts["mode"].Dirty,res=forcePreset||opts["res"].Dirty;
        foreach(string file in hashes.Keys.ToArray()){
            if(file.EndsWith(".u"))continue;
            var changes=opts.Values.Where(o=>o.file==file && o.Dirty).ToArray();
            if(changes.Length==0 && !(file==game&&(res||mode||PV("Enabled")=="True")) && !(file==dg&&mode) && !(camera&&file.EndsWith(".ini",StringComparison.OrdinalIgnoreCase)))continue;
            Config(file,set=>{
                foreach(var o in changes)set(o.section,o.key,o.value,true);
                if(file==game){
                    if(PV("Enabled")=="True"){
                        if(PO("Enabled").Dirty)set(padSection,"PreviousJoystick",Get(game,client,"UseJoystick","True").Equals("False",StringComparison.OrdinalIgnoreCase)?"False":"True",true);
                        set(client,"UseJoystick","False",true);
                    }else if(PO("Enabled").Dirty)set(client,"UseJoystick",Get(game,padSection,"PreviousJoystick","True")=="False"?"False":"True",true);
                    if(res){
                        string[] xy=opts["res"].value.Split('×');
                        foreach(string prefix in new[]{"Windowed","Fullscreen","Menu"}){
                            set(client,prefix+"ViewportX",xy[0].Trim(),true);
                            set(client,prefix+"ViewportY",xy[1].Trim(),true);
                        }
                    }
                    if(mode)set(client,"StartupFullscreen",opts["mode"].value=="Fullscreen"?"True":"False",true);
                }
                if(file==dg && mode){
                    set("GeneralExt","WindowedAttributes",opts["mode"].value=="Borderless"?"borderless, fullscreensize":"",true);
                    set("GeneralExt","FullscreenAttributes",opts["mode"].value=="Fullscreen"?"":"fake",true);
                }
                if(camera&&file!=game&&file!=dg){
                    string f=opts["camera"].Number.ToString("F6",inv);
                    if(file.Equals("DefUser.ini",StringComparison.OrdinalIgnoreCase))set("Engine.PlayerController","DefaultFOV",f,false);
                    set(sp,"DefaultFOV",f,false);
                }
            });
        }
    }
    static void ClosedGame(){
        if(Process.GetProcessesByName("Pariah").Length>0)throw new IOException("Close Pariah before saving or starting the game.");
    }
    static void Seal(string folder){
        File.WriteAllLines(Path.Combine(folder,"Launcher.sha256"),before.Select(p=>Hash(p.Value)+" "+p.Key),Encoding.UTF8);
    }
    static string[] Copies(){
        string local=Path.Combine(root,"PariahData","Backups");return Directory.GetDirectories(root,"Pariah-backup-*").Concat(Directory.Exists(local)?Directory.GetDirectories(local,"Pariah-backup-*"):new string[0]).Where(x=>File.Exists(Path.Combine(x,"System","Launcher.sha256"))).OrderByDescending(x=>x).ToArray();
    }
    static void RestorePlan(string folder){
        before.Clear();after.Clear();
        if(!Copies().Contains(folder))throw new IOException("Backup unavailable.");
        CheckPath(folder);folder=Path.Combine(folder,"System");CheckPath(folder);
        foreach(var line in File.ReadAllLines(Path.Combine(folder,"Launcher.sha256"))){
            string n=line.Substring(65);
            if(!hashes.ContainsKey(n)||Path.GetFileName(n)!=n)throw new IOException("Unknown file in backup.");
            string p=Path.Combine(folder,n);CheckPath(p);
            var b=File.ReadAllBytes(p);
            if(Hash(b)!=line.Substring(0,64))throw new IOException("Backup modified: "+n);
            if(n.EndsWith(".u")){
                string previous=checking;checking=n;backupBytes=b;
                try{Packages();}finally{checking=previous;backupBytes=null;}
            }
            Plan(n,Read(n),b);
        }
    }
    static string checking;
    static byte[] backupBytes;
    static void ExportProfile(string path){
        File.WriteAllLines(path,new[]{"PARIAH-1"}.Concat(opts.Values.Where(o=>o.page!=5||o.file==game).Select(o=>o.id+"="+o.value)),Encoding.UTF8);
    }
    static void ImportProfile(string path){
        if(new FileInfo(path).Length>65536)throw new IOException("Profile too large.");
        var lines=File.ReadAllLines(path);
        if(lines.Length<2||lines[0]!="PARIAH-1")throw new IOException("Invalid profile.");
        var changes=new Dictionary<Option,string>();
        foreach(string line in lines.Skip(1)){
            int p=line.IndexOf('=');
            if(p<1)throw new IOException("Incomplete profile.");
            Option op;
            if(opts.TryGetValue(line.Substring(0,p),out op)&&(op.page!=5||op.file==game))
                {
                    string val=line.Substring(p+1);
                    if(op.id=="mode")val=val=="Sem\u0020margens"?"Borderless":val=="Janel\u0061"?"Windowed":val=="Ecr\u00e3 inteiro"?"Fullscreen":val;
                    changes[op]=op.Normalize(val);
                }
        }
        foreach(var c in changes)c.Key.value=c.Value;
    }
}
