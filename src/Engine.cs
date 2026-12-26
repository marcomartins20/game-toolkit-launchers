using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

partial class Ultrawide {
    static string lastBackup;
    static bool wrap,loading;
    static readonly CultureInfo inv=CultureInfo.InvariantCulture;
    static readonly Dictionary<string,string> hashes=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    static readonly Dictionary<string,string> ini=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    static readonly Dictionary<string,Option> opts=new Dictionary<string,Option>();
    static readonly List<string> profiles=new List<string>();
    static readonly string[] weapons={"Frag Rifle","Grenade Launcher","Rocket Launcher","Detonator","Plasma Gun","Titan’s Fist","Sniper Rifle","Bulldog","Bone Saw","Healing Tool"};
    const string game="Pariah.ini", dg="dgVoodoo.conf", client="WinDrv.WindowsClient", audio="ALAudio.ALAudioSubsystem", hud="Engine.HUD", d3d="D3DDrv.D3DRenderDevice", mouse="Engine.PlayerInput", sp="PariahSP.SinglePlayerController";
    class Option {
        public string id,label,value,original,preset,file,section,key,unit;
        public string[] choices;
        public double min,max,step;
        public int page;
        public bool Dirty {get{return original!=value;}}
        public double Number {get{return double.Parse(value,inv);}}
        public string Normalize(string v) {
            if(choices!=null) {
                foreach(string s in choices) if(s.Equals(v,StringComparison.OrdinalIgnoreCase))return s;
            } else {
                double d;
                if(double.TryParse(v,NumberStyles.Float,inv,out d) && d>=min && d<=max)
                    return d.ToString("0.########",inv);
            }
            throw new Exception("Invalid value for "+label+" ("+v+").");
        }
    }
    static string F(double d){return d.ToString("0.########",inv);}
    static void Add(string id,string label,int page,string v,string preset,double min,double max,double step,string unit,string choices,string file,string section,string key){
        Option o=new Option{id=id,label=label,page=page,preset=preset,min=min,max=max,step=step,unit=unit,choices=choices==null?null:choices.Split('|'),file=file,section=section,key=key};
        try{v=o.Normalize(v);}catch{if(o.choices!=null)o.choices=o.choices.Concat(new[]{v}).ToArray();else throw;}
        o.original=o.value=v;opts.Add(id,o);
    }
    static void Guard(string file,byte[] raw){
        if(!hashes.ContainsKey(file)||hashes[file]!=Hash(raw))throw new IOException(file+" changed on disk. Reload the installation.");
    }
    static byte[] Read(string file){
        CheckPath(FileAt(file));var bytes=File.ReadAllBytes(FileAt(file));
        if(loading)hashes[file]=Hash(bytes);else Guard(file,bytes);
        return bytes;
    }
    static string Field(string name,int i){
        if(name=="Engine.u")return "camera";
        if(name=="VehicleWeapons.u")return "w"+(i/4)+"."+(i%4);
        if(name=="XInterfaceHuds.u")return i<2?"bar":"ammo";
        if(name=="XInterfaceCommon.u")return "objectives";
        return i<2?"options":i<4?"title":i<8?"back":"messages";
    }
    static void Validate(string name,byte[] raw,string target,int[] offsets,float[] values){
        byte[] check=(byte[])raw.Clone();
        for(int i=0;i<offsets.Length;i++)BitConverter.GetBytes(values[i]).CopyTo(check,offsets[i]);
        if(Hash(check)!=target)throw new IOException("Incompatible package: "+name+". Use the supported 1.03 release.");
    }
    static void Package(string name,string target,string[] known,int[] offsets,float[] values){
        if(checking!=null){if(checking==name)Validate(name,backupBytes,target,offsets,values);return;} var raw=Read(name);Validate(name,raw,target,offsets,values);
        var output=(byte[])raw.Clone();
        for(int i=0;i<offsets.Length;i++){
            string id=Field(name,i);
            if(loading){
                if(opts.ContainsKey(id))continue;
                string label="";int page=3;double min=0.25,max=1.5,step=.01;string unit="";
                switch(id){
                    case "camera":label="Field of view";page=0;min=60;max=140;step=1;unit="°";break;
                    case "bar":label="Vehicle bar · X";min=0;max=1;step=.0001;break;
                    case "ammo":label="Ammo · X";min=0;max=1;step=.001;break;
                    case "options":label="Menu options";break;
                    case "title":label="Headings";break;
                    case "back":label="Back button";min=0;break;
                    case "messages":label="In-game messages";max=3;break;
                    case "objectives":label="Pause menu objectives";break;
                    default:page=2;label=new[]{"Weapon FOV","Depth · X","Horizontal offset · Y","Height · Z"}[i%4];min=i%4==0?40:-65;max=i%4==0?120:75;step=i%4==0?1:.1;unit=i%4==0?"°":"";break;
                }
                Add(id,label,page,BitConverter.ToSingle(raw,offsets[i]).ToString("R",inv),values[i].ToString("R",inv),min,max,step,unit,null,null,null,null);
            } else if(opts[id].Dirty)BitConverter.GetBytes(float.Parse(opts[id].value,inv)).CopyTo(output,offsets[i]);
        }
        if(!loading)Plan(name,raw,output);
    }
    static string Key(string file,string section,string k){return file+"|"+section+"|"+k;}
    static void Parse(string file){
        var data=Read(file);
        using(var reader=new StreamReader(new MemoryStream(data),Encoding.GetEncoding(28591),true)){
            string line,section="";
            while((line=reader.ReadLine())!=null){
                line=line.Trim();
                if(line.StartsWith("[")&&line.EndsWith("]"))section=line.Trim('[',']');
                else if(line.Contains("=")){
                    int pos=line.IndexOf('=');
                    ini[Key(file,section,line.Substring(0,pos).Trim())]=line.Substring(pos+1).Split(';','#')[0].Trim();
                }
            }
        }
    }
    static string Get(string file,string section,string k,string fallback){
        string v;return ini.TryGetValue(Key(file,section,k),out v)?v:fallback;
    }
    static void Num(int page,string file,string section,string key,string title,double min,double max,double step,string preset=null,string unit=""){
        string value=Get(file,section,key,preset);
        if(value!=null)Add(file+"/"+key,title,page,value,preset??value,min,max,step,unit,null,file,section,key);
    }
    static void Pick(int page,string file,string section,string key,string title,string choices="True|False",string preset=null){
        string value=Get(file,section,key,preset);
        if(value!=null)Add(file+"/"+key,title,page,value,preset??value,0,0,0,"",choices,file,section,key);
    }
    static void LoadGame(string path){
        root=Path.GetFullPath(path);system=Path.Combine(root,"System");
        if(!File.Exists(FileAt("Pariah.exe")))throw new Exception("Select Pariah.exe in the System folder.");
        CheckPath(system);CheckPath(FileAt("Pariah.exe"));
        forcePreset=false;loading=true;hashes.Clear();profiles.Clear();ini.Clear();opts.Clear();before.Clear();after.Clear();
        Packages();Parse(game);
        wrap=File.Exists(FileAt(dg))&&File.Exists(FileAt("D3D8.dll"))&&(FileVersionInfo.GetVersionInfo(FileAt("D3D8.dll")).ProductName??"").IndexOf("dgVoodoo",StringComparison.OrdinalIgnoreCase)>=0;
        if(wrap)Parse(dg);
        foreach(var pathIni in Directory.GetFiles(system,"*.ini")){
            string n=Path.GetFileName(pathIni);
            if(n.Equals(game,StringComparison.OrdinalIgnoreCase)||n.Equals("TEMP.ini",StringComparison.OrdinalIgnoreCase))continue;
            if(n.Equals("DefUser.ini",StringComparison.OrdinalIgnoreCase)||File.ReadAllText(pathIni).Contains("["+sp+"]")){
                Parse(n);
                if(Get(n,sp,"DefaultFOV",null)!=null&&!n.Equals("TEMP.ini",StringComparison.OrdinalIgnoreCase))profiles.Add(n);
            }
        }
        string res=Get(game,client,"WindowedViewportX","3440")+" × "+Get(game,client,"WindowedViewportY","1440");
        Add("res","Internal resolution",0,res,"3440 × 1440",0,0,0,"",String.Join("|",AllModes("1280 × 720|1280 × 800|1366 × 768|1600 × 900|1680 × 1050|1920 × 1080|1920 × 1200|2560 × 1080|2560 × 1440|2560 × 1600|3440 × 1440|3840 × 1080|3840 × 1600|3840 × 2160|5120 × 1440|5120 × 2160|5120 × 2880".Split('|'))),null,null,null);
        string mode=Get(game,client,"StartupFullscreen","False").ToLower()=="true"?"Fullscreen":wrap&&Get(dg,"GeneralExt","WindowedAttributes","").Contains("borderless")?"Borderless":"Windowed";
        Add("mode","Display mode",0,mode,wrap?"Borderless":"Fullscreen",0,0,0,"",wrap?"Borderless|Windowed|Fullscreen":"Windowed|Fullscreen",null,null,null);
        Num(0,game,d3d,"DesiredRefreshRate","Refresh rate",30,500,1,null," Hz");
        Pick(0,game,d3d,"UseVSync","Vertical sync","True|False","True");
        Num(1,game,client,"Brightness","Brightness",0,1,.01);
        Num(1,game,client,"Contrast","Contrast",0,1,.01);
        Num(1,game,client,"Gamma","Gamma",.5,2.5,.05);
        Pick(1,game,d3d,"LevelOfAnisotropy","Anisotropic filtering","1|2|4|8|16","8");
        Pick(1,game,d3d,"HasNVidiaTexM32Tex","Flash fix","1|0","1");
        foreach(string pair in new[]{"DetailTextures|Detail textures","HighDetailActors|High-detail models","UseHighDetailShadows|Detailed shadows","UseTrilinear|Trilinear filtering","UseTripleBuffering|Triple buffering","ReduceMouseLag|Reduce input lag","UseBumpmaps|Bump mapping","UseCubemaps|Reflections","UsePrecaching|Preloading"})
            Pick(1,game,d3d,pair.Split('|')[0],pair.Split('|')[1]);
        foreach(string pair in new[]{"EnablePostFX|Post-processing","ScreenFlashes|Screen flashes","Decals|Impact decals","Coronas|Light halos","Projectors|Projectors","DecoLayers|Vegetation"})
            Pick(1,game,client,pair.Split('|')[0],pair.Split('|')[1]);
        Num(3,game,hud,"HudScale","HUD scale",.2,1.5,.01,"0.5");
        Num(3,game,hud,"CrosshairScale","Crosshair size",.1,2,.05);
        Num(3,game,hud,"CrosshairOpacity","Crosshair opacity",0,1,.05);
        foreach(string pair in new[]{"bCrosshairShow|Show crosshair","bHideHUD|Hide HUD","bShowWeaponInfo|Weapon info","bShowPersonalInfo|Player status","bShowPoints|Score","bMessageBeep|Message sound"})
            Pick(3,game,hud,pair.Split('|')[0],pair.Split('|')[1]);
        Num(4,game,audio,"SoundVolume","Sound effects",0,1,.01);
        Num(4,game,audio,"MusicVolume","Music",0,1,.01);
        Num(4,game,audio,"VoiceVolume","Voices",0,1,.01);
        Pick(4,game,"Engine.Engine","Language","Language","int|frt|det|est|itt","int");
        Pick(4,game,audio,"UseEAX","EAX");
        Pick(4,game,audio,"Use3DSound","3D audio");
        Pick(4,game,audio,"ReverseStereo","Reverse stereo");
        Pick(4,game,audio,"Channels","Audio channels","16|32|64");
        Pick(5,game,client,"UseJoystick","Native joystick");
        Pick(5,game,client,"CaptureMouse","Capture mouse");
        foreach(string n in profiles){
            Num(5,n,mouse,"MouseSensitivity","Sensitivity",.1,30,.1);
            Num(5,n,mouse,"MouseSensitivityX","X sensitivity",.01,3,.01);
            Num(5,n,mouse,"MouseSensitivityY","Y sensitivity",.01,3,.01);
            Pick(5,n,mouse,"bInvertMouse","Invert Y axis");
            Pick(5,n,mouse,"MouseSmoothingMode","Mouse smoothing","0|1");
            Num(5,n,mouse,"MouseSmoothingStrength","Smoothing strength",0,1,.01);
        }
        if(wrap){
            Pick(6,dg,"General","OutputAPI","Graphics API","bestavailable|d3d11_fl11_0|d3d12_fl11_0");
            Pick(6,dg,"General","KeepWindowAspectRatio","Lock window aspect ratio");
            Pick(6,dg,"General","CaptureMouse","Capture pointer");
            Pick(6,dg,"DirectX","Resolution","Output resolution","desktop|unforced|max","desktop");
            Pick(6,dg,"DirectX","Antialiasing","Antialiasing","off|appdriven|2x|4x|8x|16x");
            Pick(6,dg,"DirectX","Filtering","Filtering","appdriven|bilinear|trilinear|2|4|8|16");
            Pick(6,dg,"DirectX","ForceVerticalSync","Force VSync");
            Pick(6,dg,"DirectX","dgVoodooWatermark","Watermark");
            Pick(6,dg,"General","ScalingMode","Scaling mode","stretched_ar|stretched|centered","stretched_ar");
            Pick(0,dg,"GeneralExt","FPSLimit","Frame rate limit","0|30|40|45|50|60|72|75|90|100|120|144|165|180|200|240|360");
        }
        if(opts.ContainsKey(game+"/Language"))opts[game+"/Language"].choices=new[]{"int","frt","det","est","itt"}.Where(lang=>lang=="int"||lang==opts[game+"/Language"].value||File.Exists(FileAt("Pariah."+lang))).ToArray();
        PadOptions();loading=false;
    }

}

