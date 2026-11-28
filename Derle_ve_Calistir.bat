@echo off
chcp 65001 >nul
echo ============================================================================
echo   EV ve HEV Ileri Seviye Egitim ve Tamir-Tadilat Merkezi Derleniyor...
echo ============================================================================
"C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:"%~dp0EV_HEV_Tamir_ve_Egitim_Merkezi.exe" /win32manifest:"%~dp0src\app.manifest" /codepage:65001 /r:System.dll /r:System.Core.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll "%~dp0src\*.cs"
if %ERRORLEVEL% EQU 0 (
    echo [BASARILI] EV_HEV_Tamir_ve_Egitim_Merkezi.exe olusturuldu ve baslatiliyor...
    start "" "%~dp0EV_HEV_Tamir_ve_Egitim_Merkezi.exe"
) else (
    echo [HATA] Derleme sirasinda bir hata olustu!
    pause
)
