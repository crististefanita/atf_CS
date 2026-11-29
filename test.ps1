param(
    [ValidateSet('playwright', 'selenium')][string]$Engine = 'playwright',
    [switch]$IncludeUi
)
$ErrorActionPreference = 'Stop'
$taskPreviousEngine = $env:ATF_UI_ENGINE
$taskPreviousRoot = $env:ATF_PROJECT_ROOT
Push-Location $PSScriptRoot
try {
    $env:ATF_PROJECT_ROOT = $PSScriptRoot
    $env:ATF_UI_ENGINE = $Engine
    $taskStamp = [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmssfff') + '-' + [Guid]::NewGuid().ToString('N').Substring(0, 8)
    $taskResultRoot = Join-Path $PSScriptRoot ('artifacts/test-results/' + $Engine + '-' + $taskStamp)
    New-Item -ItemType Directory -Path $taskResultRoot | Out-Null
    $taskSelection = [ordered]@{Core=11; UI=5; Playwright=2; Selenium=2; Reporting=11; NUnit=8; Governance=19}
    if ($IncludeUi) { $taskSelection['Tests'] = 1 }
    $taskResults = [Collections.Generic.List[object]]::new()
    foreach ($taskModule in $taskSelection.Keys) {
        $taskProject = 'tests/Atf.' + $taskModule + '.Checks/Atf.' + $taskModule + '.Checks.csproj'
        $taskTrxName = $taskModule + '.trx'
        & dotnet test $taskProject --no-build --no-restore -c Release --results-directory $taskResultRoot --logger ('trx;LogFileName=' + $taskTrxName)
        $taskExit = $LASTEXITCODE
        $taskTrx = Join-Path $taskResultRoot $taskTrxName
        if (-not (Test-Path -LiteralPath $taskTrx -PathType Leaf)) { throw "No original native result for $taskModule; run ./build.ps1 first" }
        [xml]$taskXml = Get-Content -LiteralPath $taskTrx -Raw
        $taskCounters = $taskXml.TestRun.ResultSummary.Counters
        $taskRow = [pscustomobject]@{module=$taskModule; total=[int]$taskCounters.total; passed=[int]$taskCounters.passed; failed=[int]$taskCounters.failed; notExecuted=[int]$taskCounters.notExecuted; native=$taskTrxName; exit=$taskExit}
        $taskResults.Add($taskRow)
        if ($taskExit -ne 0 -or $taskRow.total -ne $taskSelection[$taskModule] -or $taskRow.passed -ne $taskRow.total -or $taskRow.failed -ne 0 -or $taskRow.notExecuted -ne 0) { throw "Native acceptance rejected $taskModule; inspect $taskTrx" }
    }
    [pscustomobject]@{status='PASSED'; engine=$Engine; includeUi=[bool]$IncludeUi; total=($taskResults | Measure-Object total -Sum).Sum; rows=@($taskResults)} |
        ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $taskResultRoot 'execution.json') -Encoding utf8
    Write-Output "PASSED: original native acceptance retained in $taskResultRoot"
} finally {
    $env:ATF_UI_ENGINE = $taskPreviousEngine
    $env:ATF_PROJECT_ROOT = $taskPreviousRoot
    Pop-Location
}
