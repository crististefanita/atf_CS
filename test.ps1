[CmdletBinding(DefaultParameterSetName = 'Framework')]
param(
    [ValidateSet('playwright', 'selenium')][string]$Engine = 'playwright',
    [Parameter(ParameterSetName = 'Framework')][switch]$IncludeUi,
    [Parameter(ParameterSetName = 'Provider')][switch]$ProviderBrowser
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
    $taskSelection = [ordered]@{Core=11; Api=12; UI=16; Playwright=5; Selenium=3; Reporting=12; NUnit=9; ShopContracts=7; Shop=6; Rag=4; Governance=25}
    $taskUiSelection = 6
    $taskProviderSelection = 1
    if ($ProviderBrowser) {
        $taskProvider = if ($Engine -eq 'playwright') { 'Playwright' } else { 'Selenium' }
        $taskSelection = [ordered]@{}
        $taskSelection[$taskProvider] = $taskProviderSelection
    } elseif ($IncludeUi) {
        $taskSelection['Application'] = $taskUiSelection
    }
    $taskResults = [Collections.Generic.List[object]]::new()
    $taskReportRunId = $null
    foreach ($taskModule in $taskSelection.Keys) {
        $taskOwner = if ($taskModule -eq 'Application') { 'Shop' } else { $taskModule }
        $taskDirectory = if ($taskOwner -eq 'ShopContracts') { 'atf-shop-contracts' } else { 'atf-' + $taskOwner.ToLowerInvariant() }
        $taskProject = $taskDirectory + '/src/test/Atf.' + $taskOwner + '.Checks.csproj'
        $taskTrxName = $taskModule + '.trx'
        $taskFilter = switch ($taskModule) {
            'Shop' { @('--filter', 'TestCategory!=UI') }
            'Application' { @('--filter', 'TestCategory=UI') }
            { $_ -in 'Playwright', 'Selenium' } {
                if ($ProviderBrowser) {
                    @('--filter', "TestCategory=ProviderBrowser&FullyQualifiedName=Atf.$taskModule.Checks.BrowserComponentTests.VerifyLocalProviderContract")
                } else {
                    @('--filter', 'TestCategory!=ProviderBrowser')
                }
            }
            default { @() }
        }
        & dotnet test $taskProject --no-build --no-restore -c Release --results-directory $taskResultRoot --logger ('trx;LogFileName=' + $taskTrxName) @taskFilter
        $taskExit = $LASTEXITCODE
        $taskTrx = Join-Path $taskResultRoot $taskTrxName
        if (-not (Test-Path -LiteralPath $taskTrx -PathType Leaf)) { throw "No original native result for $taskModule; run ./build.ps1 first" }
        [xml]$taskXml = Get-Content -LiteralPath $taskTrx -Raw
        $taskCounters = $taskXml.TestRun.ResultSummary.Counters
        $taskRow = [pscustomobject]@{module=$taskModule; total=[int]$taskCounters.total; passed=[int]$taskCounters.passed; failed=[int]$taskCounters.failed; notExecuted=[int]$taskCounters.notExecuted; native=$taskTrxName; exit=$taskExit}
        $taskResults.Add($taskRow)
        if ($taskExit -ne 0 -or $taskRow.total -ne $taskSelection[$taskModule] -or $taskRow.passed -ne $taskRow.total -or $taskRow.failed -ne 0 -or $taskRow.notExecuted -ne 0) { throw "Native acceptance rejected $taskModule; inspect $taskTrx" }
        if ($taskModule -eq 'Application') {
            $taskReportRunId = & dotnet run --project atf-governance/src/main -c Release --no-build --no-restore -- --verify-selection $Engine $taskTrx
            if ($LASTEXITCODE -ne 0) { throw "Extent evidence does not reconcile with $taskTrx" }
        }
    }
    [pscustomobject]@{status='PASSED'; engine=$Engine; includeUi=[bool]$IncludeUi; providerBrowser=[bool]$ProviderBrowser; reportRunId=$taskReportRunId; total=($taskResults | Measure-Object total -Sum).Sum; rows=@($taskResults)} |
        ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $taskResultRoot 'execution.json') -Encoding utf8
    Write-Output "PASSED: original native acceptance retained in $taskResultRoot"
} finally {
    $env:ATF_UI_ENGINE = $taskPreviousEngine
    $env:ATF_PROJECT_ROOT = $taskPreviousRoot
    Pop-Location
}
