@echo off
chcp 65001 >nul
setlocal enabledelayedexpansion
echo 0
:: ============== 配置检查 ==============
set "SOURCE_ROOT=C:\Users\admin\Desktop\工作代码\Common_tool0804\CommonTools"
set "TARGET_ROOT=%~dp0" 

:: 验证目录存在性
if not exist "%SOURCE_ROOT%" (
    echo [错误] 源目录不存在: %SOURCE_ROOT%
    pause
    exit /b 1
)

if not exist "%TARGET_ROOT%" (
    mkdir "%TARGET_ROOT%"
    echo [创建] 目标目录: %TARGET_ROOT%
)

:: ============== 源文件相对路径 ==============
set "FILE_100=Common\bin\Debug\Common.dll"
set "FILE_101=Common\bin\Debug\Common.pdb"
set "file_102=common\bin\Debug\nlog.dll"
set "file_103=common\bin\Debug\nlog.config"
set "file_104=common\bin\Debug\epplus.dll"
set "file_105=common\bin\Debug\epplus.interfaces.dll"
set "file_106=common\bin\Debug\pplus.system.drawing.dll"
        
::set "FILE_200=MyCanFD\bin\Debug\net9.0\MyCanFD.dll"
::set "FILE_201=MyCanFD\bin\Debug\net9.0\MyCanFD.xml"

set "FILE_300=NewDevice\bin\Debug\NewDevice.dll"
set "FILE_303=NewDevice\bin\Debug\NewDevice.pdb"
::set "FILE_301=NewDevice\bin\Debug\net9.0\Ivi.Visa.dll"
::set "FILE_302=NewDevice\bin\Debug\net9.0\JX1000API.dll"

set "FILE_400=WpfControlLibrary\bin\Debug\WpfControlLibrary.dll"

for /f "tokens=2 delims==" %%F in ('set FILE_') do (
    set "src=%SOURCE_ROOT%\%%F"
    set "dst=%TARGET_ROOT%\%%~nxF"
    echo [源路径] !src!
    echo [目标路径] !dst!
	copy /Y "!src!" "!dst!"
    echo.
)

pause