$ErrorActionPreference = 'Stop'
try {
    $eventData = [Console]::In.ReadToEnd() | ConvertFrom-Json
    # Do not create an endless Stop -> failure -> Stop cycle. Agent must report unresolved failures.
    if ($eventData.stop_hook_active -eq $true) {
        @{ continue = $true; systemMessage = 'Edit Mode hook did not rerun after Stop continuation. Use the explicit verification result or report the blocker.' } | ConvertTo-Json -Compress
        exit 0
    }
    $projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
    $unityCommand = (Get-Command unity -CommandType Application -ErrorAction Stop | Select-Object -First 1).Source
    $resultDirectory = Join-Path ([IO.Path]::GetTempPath()) ('Repaired-HookTests-' + [guid]::NewGuid().ToString('N'))
    New-Item -ItemType Directory -Path $resultDirectory | Out-Null
    $report = Join-Path $resultDirectory 'editmode.xml'
    $ErrorActionPreference = 'Continue'
    # Keep the original stderr lines so the Editor-lock diagnostic can be matched.
    $output = (& $unityCommand test $projectRoot --mode EditMode --output $report --timeout 240 --no-color --no-banner --non-interactive 2>&1 |
        ForEach-Object { [string]$_ }) -join [Environment]::NewLine
    $code = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($code -ne 0 -and -not (Test-Path -LiteralPath $report) -and
        $output -match '(?im)^.*The project at "[^"]+" is already open in a running Editor \(PID \d+\)\.') {
        @{ decision = 'block'; reason = "Edit Mode tests blocked by the running Editor. Run them in its Test Runner or report them as blocked. Leave the Editor and project lock intact.`n$output" } | ConvertTo-Json -Compress
        exit 0
    }
    if (-not (Test-Path -LiteralPath $report)) { throw "No test report produced (exit $code). Tests are NOT verified.`n$output" }
    # Disable external XML resolution for test output.
    $xml = New-Object System.Xml.XmlDocument
    $xml.XmlResolver = $null
    $xml.Load($report)
    $cases = @($xml.SelectNodes('//test-case'))
    $failures = @($xml.SelectNodes('//*[@result="Failed" or @result="Error" or @result="Cancelled"]'))
    $details = ($failures | ForEach-Object { "$($_.GetAttribute('fullname')): $($_.failure.message) $($_.failure.'stack-trace')" }) -join "`n"
    if ($code -ne 0 -or $failures.Count -gt 0) { throw "Edit Mode tests failed (exit $code).`n$details`nReport: $report`n$output" }
    if ($cases.Count -eq 0) { throw "Unity discovered zero Edit Mode tests. This is not a test pass. Add relevant tests or report this coverage limitation. Report: $report" }
    $passed = @($xml.SelectNodes('//test-case[@result="Passed"]')).Count
    if ($passed -ne $cases.Count) { throw "Only $passed of $($cases.Count) tests passed; remaining cases were skipped/inconclusive. Report: $report" }
    @{ continue = $true; systemMessage = "Unity Edit Mode: $passed tests passed. Report: $report" } | ConvertTo-Json -Compress
    exit 0
} catch {
    [Console]::Error.WriteLine("Edit Mode verification failed or is unavailable. $_`nAddress the failure, rerun tests explicitly, or report the blocker before finishing.")
    exit 2
}
