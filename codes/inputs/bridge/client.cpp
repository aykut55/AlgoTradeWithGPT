// Windows, C++17. Start in a fresh directory with AlgoTrade.Bridge.exe on PATH.
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <fstream>
#include <iostream>

int main() {
    constexpr char json[] = R"({"version":1,"requestId":"cpp-01","operation":"runWorkflow","scriptId":"sample","args":{"values":[2,3,5]}})" "\r\n";
    HANDLE file = CreateFileW(L"request.json", GENERIC_WRITE, 0, nullptr, CREATE_NEW, 0, nullptr);
    if (file == INVALID_HANDLE_VALUE) return 2;
    DWORD written = 0;
    BOOL saved = WriteFile(file, json, sizeof(json)-1, &written, nullptr);
    CloseHandle(file);
    if (!saved || written != sizeof(json)-1) return 3;
    STARTUPINFOW startup{};
    startup.cb = sizeof(startup);
    PROCESS_INFORMATION process{};
    wchar_t command[] = L"AlgoTrade.Bridge.exe";
    if (!CreateProcessW(nullptr, command, nullptr, nullptr, FALSE, CREATE_NO_WINDOW,
                        nullptr, nullptr, &startup, &process)) return 4;
    CloseHandle(process.hThread);
    DWORD code = 1;
    if (WaitForSingleObject(process.hProcess, INFINITE) == WAIT_OBJECT_0)
        GetExitCodeProcess(process.hProcess, &code);
    CloseHandle(process.hProcess);
    std::ifstream response("result.json");
    if (!response) return 5;
    std::cout << response.rdbuf();
    return static_cast<int>(code);
}
