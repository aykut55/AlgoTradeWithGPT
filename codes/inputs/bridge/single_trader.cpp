// Windows, C++17. The launcher supplies a fresh directory and the Bridge executable.
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <fstream>
#include <iostream>

int main() {
    constexpr char request[] =
        R"({"version":1,"requestId":"cpp-01","operation":"runWorkflow","scriptId":"01","args":{"ReadData":true,"SummaryOnly":true}})" "\r\n";
    HANDLE file = CreateFileW(L"request.json", GENERIC_WRITE, 0, nullptr, CREATE_NEW, 0, nullptr);
    if (file == INVALID_HANDLE_VALUE) {
        std::cerr << "Yeni bir calisma dizini gerekli.\n";
        return 2;
    }
    DWORD written = 0;
    BOOL saved = WriteFile(file, request, sizeof(request)-1, &written, nullptr);
    CloseHandle(file);
    if (!saved || written != sizeof(request)-1) {
        std::cerr << "request.json yazilamadi.\n";
        return 3;
    }

    wchar_t exe[32768];
    DWORD length = GetEnvironmentVariableW(L"ALGOTRADE_BRIDGE_EXE", exe, 32768);
    STARTUPINFOW startup{};
    startup.cb = sizeof(startup);
    PROCESS_INFORMATION process{};
    wchar_t command[] = L"AlgoTrade.Bridge.exe";
    if (!length || length >= 32768 ||
        !CreateProcessW(exe, command, nullptr, nullptr, TRUE, 0, nullptr, nullptr, &startup, &process)) {
        std::cerr << "AlgoTrade.Bridge baslatilamadi. 02_runSingleTraderCpp.bat kullanin.\n";
        return 4;
    }
    CloseHandle(process.hThread);
    DWORD code = 1;
    if (WaitForSingleObject(process.hProcess, INFINITE) == WAIT_OBJECT_0)
        GetExitCodeProcess(process.hProcess, &code);
    CloseHandle(process.hProcess);

    std::ifstream response("result.json");
    if (!response) {
        std::cerr << "result.json bulunamadi.\n";
        return 5;
    }
    std::cout << "\nC++ | SingleTrader JSON\n" << response.rdbuf();
    return static_cast<int>(code);
}
