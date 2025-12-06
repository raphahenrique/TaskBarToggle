@echo off
echo ========================================
echo   TaskBar Toggle - Build Release
echo ========================================
echo.

echo Limpando builds anteriores...
if exist bin\Release rmdir /s /q bin\Release
if exist obj\Release rmdir /s /q obj\Release

echo.
echo Compilando versao Release...
dotnet build -c Release
if errorlevel 1 goto error

echo.
echo Copiando icones para o diretorio de saida...
copy icon_show.ico bin\Release\net8.0-windows\ > nul
copy icon_hide.ico bin\Release\net8.0-windows\ > nul

echo.
echo ========================================
echo Compilacao concluida com sucesso!
echo ========================================
echo.
echo Executavel em: bin\Release\net8.0-windows\TaskBarToggle.exe
echo.
echo Para testar, execute:
echo   .\bin\Release\net8.0-windows\TaskBarToggle.exe
echo.
pause
goto end

:error
echo.
echo ========================================
echo ERRO na compilacao!
echo ========================================
pause

:end
