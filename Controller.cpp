// Driver: San Francisco uses XInput 1.3 ordinals 2, 3 and 4.
// Forward those three calls to Windows XInput 1.4 with local gamepad preferences.
#include <windows.h>
#include <Xinput.h>
#include <cmath>
#include <algorithm>
#pragma comment(lib,"xinput.lib")
#pragma comment(linker,"/EXPORT:XInputGetState=_PadRead@8,@2")
#pragma comment(linker,"/EXPORT:XInputSetState=_PadWrite@8,@3")
#pragma comment(linker,"/EXPORT:XInputGetCapabilities=_PadCaps@12,@4")
struct Settings {
 int left,right,trigger,vibration;
 bool invertY,swap;
 Settings(){
 wchar_t path[MAX_PATH]={};
 GetModuleFileNameW(nullptr,path,MAX_PATH);
 wchar_t* sep=wcsrchr(path,L'\\');
 if(sep)sep[1]=0;
 if(wcslen(path)+20<MAX_PATH)wcscat_s(path,L"Saves\\Launcher.ini");
 auto read=[&](const wchar_t* key,int value){return (int)GetPrivateProfileIntW(L"Controller",key,value,path);};
 left=min(50,max(0,read(L"LeftDeadzone",0)));
 right=min(50,max(0,read(L"RightDeadzone",0)));
 trigger=min(50,max(0,read(L"TriggerDeadzone",0)));
 vibration=min(100,max(0,read(L"Vibration",100)));
 invertY=read(L"InvertRightY",0)==1;
 swap=read(L"SwapTriggers",0)==1;
 }
};
const Settings& prefs(){static Settings s;return s;}
void stick(SHORT& x,SHORT& y,int percent){
 if(!percent)return;
 double len=std::hypot(double(x),double(y)),dead=32767.0*percent/100;
 if(len<=dead){x=y=0;return;}
 if(len<32767){double factor=(len-dead)*32767/((32767-dead)*len);x=SHORT(x*factor);y=SHORT(y*factor);}
}
void tune(XINPUT_GAMEPAD& p,const Settings& s){
 stick(p.sThumbLX,p.sThumbLY,s.left);stick(p.sThumbRX,p.sThumbRY,s.right);
 if(s.invertY)p.sThumbRY=p.sThumbRY==-32768?32767:SHORT(-p.sThumbRY);
 if(s.swap)std::swap(p.bLeftTrigger,p.bRightTrigger);
 int t=255*s.trigger/100;
 auto trigger=[t](int v){return BYTE(v<=t?0:(v-t)*255/(255-t));};
 p.bLeftTrigger=trigger(p.bLeftTrigger);p.bRightTrigger=trigger(p.bRightTrigger);
}
extern "C" DWORD WINAPI PadRead(DWORD id,XINPUT_STATE* state){
 DWORD result=XInputGetState(id,state);
 if(result==ERROR_SUCCESS)tune(state->Gamepad,prefs());return result;
}
extern "C" DWORD WINAPI PadWrite(DWORD id,XINPUT_VIBRATION* rumble){
 if(!rumble)return ERROR_BAD_ARGUMENTS;
 auto copy=*rumble;int v=prefs().vibration;
 copy.wLeftMotorSpeed=WORD(copy.wLeftMotorSpeed*v/100);
 copy.wRightMotorSpeed=WORD(copy.wRightMotorSpeed*v/100);
 return XInputSetState(id,&copy);
}
extern "C" DWORD WINAPI PadCaps(DWORD id,DWORD flags,XINPUT_CAPABILITIES* caps){
 return XInputGetCapabilities(id,flags,caps);
}

