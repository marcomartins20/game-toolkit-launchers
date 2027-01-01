// Deadpool (PC, 224060) camera correction by SkyforgerPT.
// Camera reference: HaYDeN's Deadpool module for Flawless Widescreen, revision 1.
// DxWrapper loads this module for the current game session only.
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <safetyhook.hpp>
#include <cmath>
#include <numbers>
#include <atomic>
#include <cstdio>
#include <algorithm>
#include <cstring>

namespace {
static_assert(sizeof(void*) == 4);
SafetyHookMid camera;
int defaultTarget = 0;
// Slots 0 and 4 are the two camera targets. Slots 1..3 report the most recent
// input, output (hundredths of a degree) and viewport ratio (times 10000).
volatile LONG* live = nullptr;
std::atomic<int> lastRatio{0};
wchar_t report[MAX_PATH]{};

void status(const char* line) {
    HANDLE out = CreateFileW(report, FILE_APPEND_DATA, FILE_SHARE_READ | FILE_SHARE_WRITE,
        nullptr, OPEN_EXISTING, FILE_FLAG_OPEN_REPARSE_POINT, nullptr);
    if(out == INVALID_HANDLE_VALUE) return;
    DWORD count = 0;
    WriteFile(out, line, static_cast<DWORD>(strlen(line)), &count, nullptr);
    CloseHandle(out);
}

float corrected(float degrees, float aspect, int target, int aim) {
    constexpr double rad = std::numbers::pi / 360.0;
    const double ratio = aspect * 9.0 / 16.0;
    auto project = [&](double fov) { return std::atan(std::tan(fov * rad) * ratio) / rad; };
    if (!target && !aim) return static_cast<float>(project(degrees));
    // The standard third-person and weapon cameras settle at 65 and 40 degrees.
    // Use the game's own zoom progression between the two measured angles.
    const double normal = target ? target : project(65.0);
    const double zoom = std::min(normal, aim ? aim : project(40.0));
    double result;
    if(degrees >= 65.0f)
        result = std::atan(std::tan(degrees*rad)*std::tan(normal*rad)/std::tan(65.0*rad))/rad;
    else if(degrees <= 40.0f)
        result = std::atan(std::tan(degrees*rad)*std::tan(zoom*rad)/std::tan(40.0*rad))/rad;
    else
        result = zoom + (normal-zoom) * (project(degrees)-project(40.0))/(project(65.0)-project(40.0));
    return static_cast<float>(std::clamp(result, 1.0, 170.0));
}

void viewport(SafetyHookContext& frame) {
    // At projection setup the game has already computed the live viewport ratio.
    auto& angle = *reinterpret_cast<float*>(frame.esp + 0x1C);
    const auto ratio = *reinterpret_cast<const float*>(frame.esp + 0x20);
    if(!(ratio > 1.9f && ratio <= 5.5f && angle > 1.f && angle < 165.f)) return;
    const float input = angle;
    int target = live ? static_cast<int>(InterlockedCompareExchange(live,0,0)) : defaultTarget;
    int aim = live ? static_cast<int>(InterlockedCompareExchange(live+4,0,0)) : 0;
    if(target < 65 || target > 130) target = 0;
    if(aim < 40 || aim > 120) aim = 0;
    angle = corrected(input, ratio, target, aim);
    if(live) {
        InterlockedExchange(live+1, static_cast<LONG>(input*100.f+.5f));
        InterlockedExchange(live+2, static_cast<LONG>(angle*100.f+.5f));
        InterlockedExchange(live+3, static_cast<LONG>(ratio*10000.f+.5f));
    }
    const int key = (static_cast<int>(ratio*1000.f+.5f)*256 + target)*128 + aim;
    if(lastRatio.load() != key && lastRatio.exchange(key) != key) {
        char msg[100];
        snprintf(msg,sizeof(msg),"Active / aspect %.4f / FOV %.2f -> %.2f\r\n",ratio,input,angle);
        status(msg);
    }
}

DWORD WINAPI start(void*) {
    wchar_t file[MAX_PATH]{}, value[16]{};
    auto len = GetModuleFileNameW(nullptr, file, MAX_PATH);
    auto n = GetEnvironmentVariableW(L"DP_TOOLKIT_FOV",value,16);
    if(!n || n>=16 || !len || len>=MAX_PATH || !wcsrchr(file,L'\\') ||
        _wcsicmp(wcsrchr(file,L'\\')+1,L"DP.exe")) return 0;
    defaultTarget = _wtoi(value);
    n = GetEnvironmentVariableW(L"DP_TOOLKIT_REPORT",report,MAX_PATH);
    if(!n || n>=MAX_PATH) return 0;
    auto image = reinterpret_cast<const unsigned char*>(GetModuleHandleW(nullptr));
    auto header = reinterpret_cast<const IMAGE_NT_HEADERS*>(image + reinterpret_cast<const IMAGE_DOS_HEADER*>(image)->e_lfanew);
    constexpr unsigned projection = 0x37191f;
    // The launcher additionally verifies the complete executable's SHA-256.
    constexpr unsigned char cameraLoad[]{0xd9,0x44,0x24,0x1c,0xd8,0x0d};
    if(header->OptionalHeader.SizeOfImage < projection + 16 ||
       memcmp(image + projection, cameraLoad, sizeof cameraLoad)) {
        status("Unsupported camera layout\r\n");
        return 0;
    }
    wchar_t name[80]{};
    n = GetEnvironmentVariableW(L"DP_TOOLKIT_CAMERA",name,80);
    if(n && n<80 && !wcsncmp(name,L"Local\\DeadpoolCamera-",21)) {
        HANDLE mapping=OpenFileMappingW(FILE_MAP_WRITE,FALSE,name);
        if(mapping){
            live=static_cast<volatile LONG*>(MapViewOfFile(mapping,FILE_MAP_WRITE,0,0,20));
            CloseHandle(mapping);
        }
    }
    try {
        camera = safetyhook::create_mid(reinterpret_cast<uintptr_t>(image)+projection, viewport);
        status(camera ? "Ready\r\n" : "Camera unavailable\r\n");
    } catch(...) {status("Camera unavailable\r\n");}
    return 0;
}
}

BOOL WINAPI DllMain(HINSTANCE, DWORD reason, LPVOID) {
    if(reason==DLL_PROCESS_ATTACH){
        HANDLE setup=CreateThread(nullptr,0,start,nullptr,0,nullptr);
        if(setup) CloseHandle(setup);
    }
    return TRUE;
}
