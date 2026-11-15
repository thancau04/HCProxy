@echo off
setlocal enabledelayedexpansion
title Proxy Curl Tool - Menu Version

:config_proxy
cls
echo ======================================================
echo             CAU HINH PROXY DAU VAO
echo ======================================================
echo.
echo  Vui long nhap Proxy theo dinh dang IP:PORT
echo  Vi du: 192.168.1.241:1032
echo.
set /p "USER_INPUT=>> Nhap Proxy cua ban: "

:: Kiểm tra nếu người dùng không nhập gì mà ấn Enter thì bắt nhập lại
if "%USER_INPUT%"=="" goto config_proxy

:: Gán giá trị nhập vào biến MYPROXY (tự động thêm http:// cho chuẩn)
set "MYPROXY=http://%USER_INPUT%"

:main_menu
cls
echo ======================================================
echo             CONG CU CURL QUA PROXY
echo      Proxy dang dung: %MYPROXY%
echo ======================================================
echo.
echo  [1] Web an toan (Google, Facebook, YouTube...)
echo  [2] Web nguy hiem (Anonymoushackers...)
echo  [3] Doi Proxy khac
echo  [4] Thoat
echo.
set /p "choice=Nhap lua chon cua ban (1-4): "

if "%choice%"=="1" goto safe_web
if "%choice%"=="2" goto danger_web
if "%choice%"=="3" goto config_proxy
if "%choice%"=="4" exit
goto main_menu

:safe_web
echo.
echo --- BAN DA CHON: WEB AN TOAN ---
:: Danh sách web an toàn
set "list=https://www.google.com https://www.facebook.com https://www.youtube.com https://www.wikipedia.org https://www.microsoft.com"
goto execute_curl

:danger_web
echo.
echo --- BAN DA CHON: WEB NGUY HIEM ---
:: Danh sách web không an toàn
set "list=https://www.anonymoushackers.net https://www.darkweb.com https://www.hackthissite.org"
goto execute_curl

:execute_curl
:: Chọn ngẫu nhiên số lượng request từ 3 đến 5
set /a "batch_size=(!RANDOM! %% 3) + 3"
echo [%TIME%] Chuan bi ban !batch_size! requests...
echo.

set "count=0"
for %%d in (%list%) do (
    if !count! lss !batch_size! (
        set /a "count+=1"
        echo [%TIME%] Request !count!: Dang ket noi %%d...
        
        :: Chạy curl qua Proxy vừa nhập
        curl -x %MYPROXY% -k -L -I -s --max-time 10 "%%d" > nul
        
        if !errorlevel! equ 0 (
            echo     =^> [THANH CONG]
        ) else (
            echo     =^> [THAT BAI] (Kiem tra lai Proxy)
        )
    )
)

echo.
echo Done! Da hoan thanh ban !batch_size! requests.
echo Bam phim bat ky de quay lai Menu...
pause > nul
goto main_menu