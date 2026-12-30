using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Diagnostics;
using System.Windows.Media.Imaging;

partial class Ultrawide {
    static bool connected;
    static DateTime nextProbe;
    static void ScanDevices(){
        if(!ready||running||DateTime.UtcNow<nextProbe)return;
        nextProbe=DateTime.UtcNow.AddSeconds(2);
        bool found=false;
        try{Pad.Init();found=Pad.List().Length>0;}catch(Exception e){status.ToolTip=e.Message;}
        if(connected!=found){
            connected=found;
            if(!found&&page==8)page=5;
            Render(false);
        }
    }
    static byte[] Embedded(string name){
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using(var buf=new MemoryStream()){s.CopyTo(buf);return buf.ToArray();}
    }
    static string parked="D3D8.dll.pariah-disabled";
    static bool Ours(string file){
        return File.Exists(FileAt(file))&&Hash(File.ReadAllBytes(FileAt(file)))==Hash(Embedded("D3D8.dll"));
    }
    static void Wrapper(){
        ClosedGame();
        if(!Discard())return;
        CheckPath(system);
        string dll=FileAt("D3D8.dll"),off=FileAt(parked),cfg=FileAt(dg);
        if(File.Exists(dll)){
            if(!Ours("D3D8.dll")||File.Exists(off))throw new IOException("An existing wrapper is protected.");
            CheckPath(dll);
            if(!Confirm("Disable the bundled graphics wrapper? Its settings will be kept."))return;
            File.Move(dll,off);
        }else if(File.Exists(off)){
            if(!Ours(parked)||!File.Exists(cfg))throw new IOException("Check the disabled wrapper and configuration.");
            CheckPath(off);File.Move(off,dll);
        }else{
            if(File.Exists(cfg))throw new IOException("An existing dgVoodoo configuration is protected.");
            if(!Confirm("Install dgVoodoo 2.87.8 for Pariah? This adds D3D8.dll and dgVoodoo.conf to System."))return;
            using(var f=new FileStream(cfg,FileMode.CreateNew,FileAccess.Write)){var bytes=Embedded(dg);f.Write(bytes,0,bytes.Length);}
            try{using(var f=new FileStream(dll,FileMode.CreateNew,FileAccess.Write)){var bytes=Embedded("D3D8.dll");f.Write(bytes,0,bytes.Length);}}
            catch{if(Hash(File.ReadAllBytes(cfg))==Hash(Embedded(dg)))File.Delete(cfg);throw;}
        }
        Open(root);
    }
    static void WrapperControls(){
        Section("DGVOODOO 2   /   DÉGÉ");
        bool active=File.Exists(FileAt("D3D8.dll")),disabled=File.Exists(FileAt(parked));
        if((active&&!Ours("D3D8.dll"))||(disabled&&!Ours(parked))||(!active&&!disabled&&File.Exists(FileAt(dg)))||(active&&disabled))
            rows.Children.Add(T("Existing files protected. The bundled wrapper will not replace them.",13,muted));
        else rows.Children.Add(Btn(active?"Disable bundled wrapper":disabled?"Enable bundled wrapper":"Install dgVoodoo 2.87.8",Wrapper));
    }
    static readonly string[] progress={"SP_GAME_PROFILE","SP_LEVEL","User"};
    static string Campaign {get{return Path.Combine(root,"Saves","SavedGame");}}
    static string Archive {get{return Path.Combine(root,"PariahData","Campaign");}}
    static string[] CampaignCopies(){
        if(!Directory.Exists(Archive))return new string[0];
        CheckPath(Archive);
        return Directory.GetDirectories(Archive,"20*").Where(x=>File.Exists(Path.Combine(x,"manifest.txt"))).OrderByDescending(x=>x).ToArray();
    }
    static void Snapshot(){
        if(!Directory.Exists(Campaign))return;
        CheckPath(Path.Combine(root,"Saves"));CheckPath(Campaign);
        var names=progress.Where(n=>File.Exists(Path.Combine(Campaign,n))).ToArray();
        if(names.Length==0)return;
        foreach(var n in names)CheckPath(Path.Combine(Campaign,n));
        var data=names.Select(n=>File.ReadAllBytes(Path.Combine(Campaign,n))).ToArray();
        var manifest=data.Select((b,i)=>Hash(b)+" "+names[i]).ToArray();
        var previous=CampaignCopies().FirstOrDefault();
        if(previous!=null&&File.ReadAllLines(Path.Combine(previous,"manifest.txt")).SequenceEqual(manifest)
            &&names.All(n=>File.Exists(Path.Combine(previous,n))&&Hash(File.ReadAllBytes(Path.Combine(previous,n)))==manifest[Array.IndexOf(names,n)].Substring(0,64)))return;
        var copy=Path.Combine(Archive,DateTime.Now.ToString("yyyy-MM-dd HH-mm-ss-fff"));
        Directory.CreateDirectory(copy);
        for(int i=0;i<names.Length;i++){
            string file=Path.Combine(copy,names[i]);
            File.WriteAllBytes(file,data[i]);
            if(Hash(File.ReadAllBytes(file))!=Hash(data[i]))throw new IOException("Campaign backup failed.");
        }
        File.WriteAllLines(Path.Combine(copy,"manifest.txt"),manifest);
    }
    static void RestoreCampaign(string copy){
        ClosedGame();CheckPath(copy);
        var lines=File.ReadAllLines(Path.Combine(copy,"manifest.txt"));
        var data=new System.Collections.Generic.Dictionary<string,byte[]>();
        foreach(string line in lines){
            string name=line.Substring(65);
            if(!progress.Contains(name))throw new IOException("Invalid campaign file.");
            string file=Path.Combine(copy,name);CheckPath(file);
            byte[] b=File.ReadAllBytes(file);
            if(Hash(b)!=line.Substring(0,64))throw new IOException("Modified campaign backup.");
            data.Add(name,b);
        }
        if(data.Count!=progress.Length)throw new IOException("Incomplete campaign backup.");
        if(!Confirm("Restore campaign progress from "+Path.GetFileName(copy)+"? Your current progress will be backed up first."))return;
        ClosedGame();Snapshot();
        Directory.CreateDirectory(Campaign);CheckPath(Path.Combine(root,"Saves"));CheckPath(Campaign);
        foreach(var item in data){
            string dest=Path.Combine(Campaign,item.Key);
            if(File.Exists(dest)){CheckPath(dest);Replace(dest,item.Value);}
            else using(var f=new FileStream(dest,FileMode.CreateNew,FileAccess.Write))f.Write(item.Value,0,item.Value.Length);
        }
        Render();status.Text="Campaign restored.";
    }
    static void OpenSaves(){
        string folder=Path.Combine(root,"Saves");
        Directory.CreateDirectory(folder);CheckPath(folder);
        Process.Start(new ProcessStartInfo(folder){UseShellExecute=true});
    }
    static System.Windows.Media.ImageBrush banner;
    static string currentArt;
    static void Artwork(){
        string name=new[]{"defence","cover","launcher","combat","cover","combat","defence","cover","launcher"}[page]+".jpg";
        if(name==currentArt)return;
        var photo=new BitmapImage();photo.BeginInit();photo.CacheOption=BitmapCacheOption.OnLoad;
        photo.DecodePixelWidth=1600;
        using(var stream=new MemoryStream(Embedded(name))){photo.StreamSource=stream;photo.EndInit();}
        banner.ImageSource=photo;currentArt=name;
    }
}
