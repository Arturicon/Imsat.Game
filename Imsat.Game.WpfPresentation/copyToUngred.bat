set "OutDir=%~1"
set "ConfigurationName=%~2"
set "ProjectName=%~3"
set "TargetName=%~4"
set "TargetPath=%~5"
set "ProjectPath=%~6"
set "ProjectFileName=%~7"
set "TargetExt=%~8"
set "TargetFileName=%~9"
SHIFT
SHIFT
SHIFT
SHIFT
SHIFT
SHIFT
SHIFT
SHIFT
SHIFT
set "DevEnvDir=%~1"
set "TargetDir=%~2"
set "ProjectDir=%~3"
set "SolutionFileName=%~4"
set "SolutionPath=%~5"
set "SolutionDir=%~6"
set "SolutionName=%~7"
set "PlatformName=%~8"
set "ProjectExt=%~9"
SHIFT 
set "SolutionExt=%~9"

set net471pattern="net471"
set netcore31pattern="netcoreapp3.1"

echo Hello!!!
echo %OutDir%

IF NOT x%OutDir:net471=%==x%OutDir% goto net471
IF NOT x%OutDir:netcoreapp3=%==x%OutDir% goto netcoreapp31
goto exit
:net471
chcp 1251
chcp 866
echo "calling net471"

xcopy "%TargetPath%" %UOutputBin%\Extensions\CZT\ /Y
xcopy "%TargetDir%*.dll"  %UOutputBin%\Extensions\CZT\ /Y
xcopy "%TargetDir%*.exe"  %UOutputBin%\Extensions\CZT\ /Y

rem xcopy "%TargetPath%" %EKPTDOutputBin%\CZT\ /Y
rem xcopy "%TargetDir%*.dll"  %EKPTDOutputBin%\CZT\ /Y
rem xcopy "%TargetDir%*.exe"  %EKPTDOutputBin%\CZT\ /Y

goto exit
:netcoreapp31
echo "calling netcoreapp31"
goto exit
rem xcopy "%TargetDir%Imsat.CSS.WpfSheall.runtimeconfig.json"  %UOutputBin%\Extensions\CSS\marks\ /Y
:exit


