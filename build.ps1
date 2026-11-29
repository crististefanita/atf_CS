param([switch]$Locked)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    & mvn -B -ntp -f bridge/pom.xml package
    if ($LASTEXITCODE -ne 0) { throw 'Java reporting bridge build failed' }
    $taskRestore = @('restore', 'Atf.slnx')
    if ($Locked) { $taskRestore += '--locked-mode' }
    & dotnet @taskRestore
    if ($LASTEXITCODE -ne 0) { throw '.NET restore failed' }
    & dotnet build Atf.slnx --no-restore -c Release
    if ($LASTEXITCODE -ne 0) { throw '.NET build failed' }
} finally { Pop-Location }
