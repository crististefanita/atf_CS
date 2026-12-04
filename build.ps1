param([switch]$Locked)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $reporting = (Get-Content -LiteralPath 'lib/library-provenance.json' -Raw | ConvertFrom-Json).libraries[0]
    if ($reporting.coordinate -notmatch '^atf\.api:atf-reporting:([A-Za-z0-9._-]+)$') {
        throw 'Invalid Reporting publication coordinate'
    }
    $reportingVersion = $Matches[1]
    foreach ($extension in 'jar', 'pom') {
        $relative = "lib/atf-reporting-$reportingVersion.$extension"
        $expectedHash = $reporting.($extension + 'Sha256')
        if ($reporting.$extension -ne $relative -or (Get-FileHash -LiteralPath $relative).Hash -ne $expectedHash) {
            throw "Reporting publication verification failed for $relative"
        }
    }

    $reportingJar = Join-Path $PSScriptRoot $reporting.jar
    $reportingPom = Join-Path $PSScriptRoot $reporting.pom
    & mvn -B -ntp org.apache.maven.plugins:maven-install-plugin:3.1.3:install-file "-Dfile=$reportingJar" "-DpomFile=$reportingPom" '-DgeneratePom=false'
    if ($LASTEXITCODE -ne 0) { throw 'Reporting publication bootstrap failed' }

    & mvn -B -ntp -f atf-reporting/bridge/pom.xml package
    if ($LASTEXITCODE -ne 0) { throw 'Java reporting bridge build failed' }
    & mvn -B -ntp -f atf-governance/bridge/pom.xml clean package
    if ($LASTEXITCODE -ne 0) { throw 'Shared governance bridge build failed' }
    $taskRestore = @('restore', 'Atf.slnx')
    if ($Locked) { $taskRestore += '--locked-mode' }
    & dotnet @taskRestore
    if ($LASTEXITCODE -ne 0) { throw '.NET restore failed' }
    & dotnet build Atf.slnx --no-restore -c Release
    if ($LASTEXITCODE -ne 0) { throw '.NET build failed' }
} finally { Pop-Location }
