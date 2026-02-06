@SET EXCEL_FOLDER=.\
@SET JSON_FOLDER=.\json
@SET GO_FOLDER=.\golang
@SET CS_FOLDER=.\csharp
@SET TYPEDEF=_TypeDef
@SET EXE=..\..\bin\debug\excel2json.exe

@ECHO Converting excel files in folder %EXCEL_FOLDER% ...
for /f "delims=" %%i in ('dir /b /a-d /s %EXCEL_FOLDER%\*.xlsx') do (
    @echo   processing %%~nxi 
    @CALL %EXE% -a --excel %EXCEL_FOLDER%\%%~nxi --typedef %TYPEDEF%\%%~nxi --json %JSON_FOLDER%\%%~ni.json --golang %GO_FOLDER%\%%~ni.go --csharp %CS_FOLDER%\%%~ni.cs --header 3
)