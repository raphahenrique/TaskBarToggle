@echo off
echo ========================================
echo   TaskBar Toggle - Publicar Executavel
echo ========================================
echo.

echo Limpando publicacoes anteriores...
if exist bin\Release\net8.0-windows\win-x64\publish rmdir /s /q bin\Release\net8.0-windows\win-x64\publish

echo.
echo Criando executavel standalone (arquivo unico)...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false
if errorlevel 1 goto error

echo.
echo Copiando icones para o diretorio de publicacao...
copy icon_show.ico bin\Release\net8.0-windows\win-x64\publish\ > nul
copy icon_hide.ico bin\Release\net8.0-windows\win-x64\publish\ > nul

echo.
echo Criando pasta de distribuicao...
if not exist dist mkdir dist
if exist dist\TaskBarToggle rmdir /s /q dist\TaskBarToggle
mkdir dist\TaskBarToggle

echo Copiando arquivos...
copy bin\Release\net8.0-windows\win-x64\publish\TaskBarToggle.exe dist\TaskBarToggle\ > nul
copy bin\Release\net8.0-windows\win-x64\publish\icon_show.ico dist\TaskBarToggle\ > nul
copy bin\Release\net8.0-windows\win-x64\publish\icon_hide.ico dist\TaskBarToggle\ > nul
copy README.md dist\TaskBarToggle\ > nul

echo.
echo ========================================
echo Publicacao concluida com sucesso!
echo ========================================
echo.
echo Executavel standalone em:
echo   dist\TaskBarToggle\TaskBarToggle.exe
echo.
echo Tamanho aproximado: ~15-20 MB
echo Este arquivo pode ser distribuido sem instalar .NET
echo.
echo Para criar ZIP de distribuicao, execute:
echo   powershell Compress-Archive -Path dist\TaskBarToggle\* -DestinationPath dist\TaskBarToggle-v1.0.zip -Force
echo.
pause
goto end

:error
echo.
echo ========================================
echo ERRO na publicacao!
echo ========================================
pause

:end
