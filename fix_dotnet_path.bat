@echo off
chcp 65001 >nul
echo ======================================================================
echo   DANG SUA LOI: "The SDK 'Microsoft.NET.Sdk' specified could not be found"
echo ======================================================================
echo.

net session >nul 2>&1
if %errorlevel% neq 0 (
    echo [!] CHUA CO QUYEN ADMINISTRATOR!
    echo Vui long chuot phai vao file "fix_dotnet_path.bat" va chon:
    echo     --^> "Run as administrator" (Chay voi quyen quan tri)
    echo.
    pause
    exit /b 1
)

powershell -NoProfile -ExecutionPolicy Bypass -Command ^
    "$sysPath = [Environment]::GetEnvironmentVariable('Path', 'Machine');" ^
    "$sysPath = $sysPath -replace [regex]::Escape('C:\Program Files (x86)\dotnet\;'), '';" ^
    "$sysPath = $sysPath -replace [regex]::Escape('C:\Program Files (x86)\dotnet\'), '';" ^
    "$sysPath = 'C:\Program Files\dotnet\;$sysPath;C:\Program Files (x86)\dotnet\';" ^
    "[Environment]::SetEnvironmentVariable('Path', $sysPath, 'Machine');" ^
    "$userPath = [Environment]::GetEnvironmentVariable('Path', 'User');" ^
    "$userPath = $userPath -replace [regex]::Escape('C:\Program Files (x86)\dotnet\;'), '';" ^
    "$userPath = $userPath -replace [regex]::Escape('C:\Program Files (x86)\dotnet\'), '';" ^
    "$userPath = 'C:\Program Files\dotnet\;$userPath;C:\Program Files (x86)\dotnet\';" ^
    "[Environment]::SetEnvironmentVariable('Path', $userPath, 'User');" ^
    "[Environment]::SetEnvironmentVariable('DOTNET_ROOT', 'C:\Program Files\dotnet\', 'Machine');" ^
    "Write-Host 'Da cap nhat thanh cong bien moi truong PATH va DOTNET_ROOT!' -ForegroundColor Green;"

echo.
echo ======================================================================
echo   HOAN TAT!
echo   Hay dong han Visual Studio 2022 va nhap dup mo lai "AgvHmiApp.sln".
echo ======================================================================
echo.
pause

