using System;
using System.IO;
using System.IO.MemoryMappedFiles;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Hub;
public partial class Home{
 // The camera DLL and this window share five integers for the lifetime of one game.
 sealed class CameraSession:IDisposable{
  public readonly string Name=@"Local\DeadpoolCamera-"+Guid.NewGuid().ToString("N");
  readonly MemoryMappedFile file;
  readonly MemoryMappedViewAccessor view;
  public CameraSession(int target,int aim){
   file=MemoryMappedFile.CreateNew(Name,20);
   view=file.CreateViewAccessor(0,20);
   Set(target,aim);
  }
  public void Set(int target,int aim){view.Write(0,target);view.Write(16,aim);}
  public double Input=>view.ReadInt32(4)/100.0;
  public double Output=>view.ReadInt32(8)/100.0;
  public double Aspect=>view.ReadInt32(12)/10000.0;
  public void Dispose(){view.Dispose();file.Dispose();}
 }

 CameraSession liveCamera;
 Border cameraPanel;
 TextBlock cameraSample;
 Action refreshFov,refreshLive;
 double SelectedRatio(){
  string size=opt.Resolution=="Game default"?Desktop().size:opt.Resolution;
  if(string.IsNullOrEmpty(size))return 16.0/9;
  var dimensions=Size(size);
  return (double)dimensions[0]/dimensions[1];
 }
 static double AutoFov(double aspect,int raw)=>Math.Atan(Math.Tan(raw*Math.PI/360)*aspect*9/16)*360/Math.PI;
 StackPanel CameraControls(TextBlock hint,bool live,bool aim=false){
  int low=aim?40:65,high=aim?120:130;
  var line=new StackPanel{Spacing=8,Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
  var slider=new Slider{Minimum=low,Maximum=high,StepFrequency=1,SmallChange=1,LargeChange=5,Width=live?288:158,VerticalAlignment=VerticalAlignment.Center};
  var number=new NumberBox{Minimum=low,Maximum=high,SmallChange=1,LargeChange=5,Width=122,SpinButtonPlacementMode=NumberBoxSpinButtonPlacementMode.Inline};
  foreach(var control in new Control[]{slider,number})Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(control,aim?"Aiming field of view in degrees":"Exploration field of view in degrees");
  bool syncing=false;
  void Show(){
   syncing=true;
   try{
    double actual=live?(liveCamera?.Aspect??0):0;
    double ratio=actual>0?actual:SelectedRatio();
    double standard=AutoFov(ratio,low);
    int requested=aim?opt.AimFov:opt.Fov;
    double normal=opt.Fov==0?AutoFov(ratio,65):opt.Fov;
    int target=requested==0?Math.Clamp((int)Math.Round(standard),low,high):requested;
    if(slider.Value!=target)slider.Value=target;
    if(number.Value!=target)number.Value=target;
    string mode=requested==0?$"Automatic / {standard:F1}°":$"Target {target}°";
    hint.Text=!live&&!opt.Wide?"Ultrawide fix is off. Your target is saved for later.":
     !live&&opt.WideMode=="Flawless Widescreen"?"Flawless Widescreen selected. Use its controls in Mods.":
     ratio<=1.9?"Choose an ultrawide resolution to enable camera correction.":
     aim&&target>normal+.01?$"Limited to {normal:F1}° by exploration FOV.":
     mode+(aim?" • Standard weapon zoom.":live?" • The game can widen this angle.":" • Alt + Tab to adjust live.");
   }finally{syncing=false;}
  }
  void Set(double value){
   if(syncing||double.IsNaN(value)||(!live&&(painting||busy||waiting)))return;
   int target=value==0?0:Math.Clamp((int)Math.Round(value),low,high);
   if(aim)opt.AimFov=target;else opt.Fov=target;
   if(live){liveCamera?.Set(opt.Fov,opt.AimFov);refreshLive?.Invoke();}
   else{info.Text=msg="Unsaved changes";refreshFov?.Invoke();}
  }
  var reset=Btn("↶ Auto",()=>Set(0));reset.Width=76;
  string resetHint=$"Use automatic ultrawide correction. Stock {low}° before correction.";
  ToolTipService.SetToolTip(reset,resetHint);
  Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(reset,(aim?"Aiming":"Exploration")+" FOV. "+resetHint);
  slider.ValueChanged+=(_,e)=>Set(e.NewValue);number.ValueChanged+=(_,e)=>Set(e.NewValue);
  line.Children.Add(reset);line.Children.Add(slider);line.Children.Add(number);line.Children.Add(T("°",16,muted));
  if(live)refreshLive+=Show;else refreshFov+=Show;
  Show();return line;
 }
 void ShowCamera(CameraSession session){
  liveCamera=session;
  var stack=new StackPanel{Spacing=16,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};
  stack.Children.Add(T("Live camera",28,null,true));
  stack.Children.Add(T("Exploration FOV  ·  Stock 65°",16,null,true));
  var hint=T("",14,muted);
  stack.Children.Add(CameraControls(hint,true));stack.Children.Add(hint);
  stack.Children.Add(T("Aiming FOV  ·  Stock 40°",16,null,true));
  var aimHint=T("",14,muted);
  stack.Children.Add(CameraControls(aimHint,true,true));stack.Children.Add(aimHint);
  cameraSample=T("Waiting for the first ultrawide frame…",16,accent,true);
  stack.Children.Add(cameraSample);
  stack.Children.Add(T("Return to the game to see changes. Your target is saved when the game closes.",13,muted));
  stack.Children.Add(T("Stock angles are horizontal, before correction. Other cameras can use 75° or vary by scene.",13,muted));
  cameraPanel=new Border{Child=stack,Background=Brush(255,18,11,14),CornerRadius=new CornerRadius(14),Padding=new Thickness(22)};
  left.IsHitTestVisible=view.IsEnabled=bar.IsHitTestVisible=false;
  Put(main,cameraPanel,1,1);
 }
 double lastAspect;
 void ReadCamera(){
  if(liveCamera==null||cameraSample==null)return;
  var ratio=liveCamera.Aspect;
  if(ratio<=0)return;
  if(ratio!=lastAspect){lastAspect=ratio;refreshLive?.Invoke();}
  var sample=$"Last frame / {liveCamera.Input:F2}° → {liveCamera.Output:F2}° • Aspect {ratio:F4}";
  if(cameraSample.Text!=sample)cameraSample.Text=sample;
 }
 void HideCamera(){
  if(cameraPanel!=null)main.Children.Remove(cameraPanel);
  liveCamera=null;cameraPanel=null;cameraSample=null;refreshLive=null;lastAspect=0;
  left.IsHitTestVisible=view.IsEnabled=bar.IsHitTestVisible=true;
  refreshFov?.Invoke();
 }
}
