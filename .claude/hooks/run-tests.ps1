$ErrorActionPreference = 'Stop'

function Test-DocumentationOnly($root) {
    # Stop has no per-turn file list. Include committed work on the branch
    # and both sides of renames. Unknown paths or an uncertain base mean run.
    try {
        $base = 'refs/remotes/origin/main'
        git -C $root merge-base --is-ancestor $base HEAD 2>$null
        if ($LASTEXITCODE -ne 0) { return $false }
        $doc = 'Docs/[a-zA-Z0-9_ ./()-]+\.md$'
        $branch = @(git -C $root diff --name-status --no-renames --ignore-submodules=none $base HEAD -- 2>$null)
        if ($LASTEXITCODE -ne 0) { return $false }
        foreach ($item in $branch) {
            if ($item -cnotmatch ('^[AMD]\t' + $doc)) { return $false }
        }

        # Only current changes can establish a skip. Explicit XY pairs exclude
        # conflicts (including AA and DD), type changes and unknown statuses.
        $changes = @(git --no-optional-locks -C $root status --porcelain=v1 --no-renames --untracked-files=all --ignore-submodules=none 2>$null)
        if ($LASTEXITCODE -ne 0) { return $false }
        $hasDocs = $false
        foreach ($item in $changes) {
            if ($item -ceq '?? .vsconfig') { continue }
            if ($item -cnotmatch ('^(?:\?\?| M| D|M |MM|MD|A |AM|AD|D ) ' + $doc)) { return $false }
            $hasDocs = $true
        }
        return $hasDocs
    } catch { return $false }
}

function Assert-PassingReport([xml]$xml) {
    # Unity NUnit XML for a full, unfiltered run. Check each suite as well
    # as the root so a partial subtree cannot hide behind plausible totals.
    if (!$xml.SelectSingleNode('/test-run/test-suite') -or
        $xml.SelectSingleNode('//test-run[parent::*] | //test-suite[not(parent::test-run or parent::test-suite)] | //test-case[not(parent::test-suite)] | //*[namespace-uri() != ""]')) {
        throw 'Invalid Unity test-run, suite or case hierarchy.'
    }
    $cases = $xml.SelectNodes('//test-case')
    if (!$cases.Count) { throw 'Unity discovered zero Edit Mode tests.' }
    # Unity emits platform properties on suites and runstate on suites/cases.
    # Missing metadata alone does not invalidate a report.
    foreach ($platform in $xml.SelectNodes('//test-suite/properties/property[@name="platform"]/@value')) {
        if ($platform.Value.Trim() -and $platform.Value.Trim() -ne 'EditMode') {
            throw "Unexpected Unity test platform '$($platform.Value)'."
        }
    }
    foreach ($state in $xml.SelectNodes('//test-suite/@runstate | //test-case/@runstate')) {
        if ($state.Value.Trim() -in 'NotRunnable','Ignored','Skipped') {
            throw "Passed result contradicts runstate '$($state.Value)'."
        }
    }
    $ids = @{}
    $names = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($case in $cases) {
        $id = $case.GetAttribute('id')
        if ([string]::IsNullOrWhiteSpace($id) -or $ids.ContainsKey($id) -or
            [string]::IsNullOrWhiteSpace($case.GetAttribute('fullname'))) {
            throw "Missing test identity or duplicate test-case id '$id'."
        }
        $ids[$id] = $true
        $fullName = $case.GetAttribute('fullname')
        if (!$names.Add($fullName)) { throw "Duplicate test-case fullname '$fullName'." }
    }
    foreach ($node in $xml.SelectNodes('/test-run | //test-suite')) {
        $count = $node.SelectNodes('.//test-case').Count
        if (!$count) { throw 'Empty test suite.' }
        foreach ($field in 'testcasecount','total','passed','failed','skipped','inconclusive') {
            $expected = if ($field -in 'testcasecount','total','passed') { $count } else { 0 }
            $value = $node.GetAttribute($field)
            if ($value -cne [string]$expected) {
                throw "$($node.LocalName) $($node.GetAttribute('fullname')) declared $field='$value', expected $expected."
            }
        }
    }
}

try {
    $eventData = [Console]::In.ReadToEnd() | ConvertFrom-Json
    # Do not create an endless Stop -> failure -> Stop cycle. Agent must report unresolved failures.
    if ($eventData.stop_hook_active -eq $true) {
        @{ continue = $true; systemMessage = 'Edit Mode hook did not rerun after Stop continuation. Use the explicit verification result or report the blocker.' } | ConvertTo-Json -Compress
        exit 0
    }
    $projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
    if (Test-DocumentationOnly $projectRoot) {
        @{ systemMessage = 'Unity Edit Mode skipped: only documentation changes detected. No tests ran.' } | ConvertTo-Json -Compress
        exit 0
    }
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
        $output.Trim() -match '^(?:Error: )?The project at "([^"]+)" is already open in a running Editor \(PID \d+\)\.(?: Close it and run the command again\.)?$' -and
        [IO.Path]::GetFullPath($Matches[1]) -eq $projectRoot) {
        @{ systemMessage = 'Unity Edit Mode unavailable: project open in the Editor. No automatic test results. Use the connected Editor for required verification.' } | ConvertTo-Json -Compress
        exit 0
    }
    if (-not (Test-Path -LiteralPath $report)) { throw "No test report produced (exit $code). Tests are NOT verified.`n$output" }
    # Disable external XML resolution for test output.
    $xml = New-Object System.Xml.XmlDocument
    $xml.XmlResolver = $null
    try {
        $xml.Load($report)
        $cases = $xml.SelectNodes('//test-case')
        $passed = $xml.SelectNodes('//test-case[@result="Passed"]').Count
        $failed = $xml.SelectNodes('//test-case[@result="Failed" or @result="Error"]').Count
        $bad = $xml.SelectNodes('//*[self::test-run or self::test-suite or self::test-case or @result][not(@result="Passed")] | //failure')
        if ($code -ne 0 -or $bad.Count) {
            $details = foreach ($failure in $xml.SelectNodes('//failure')) {
                $name = $failure.ParentNode.GetAttribute('fullname')
                $message = $failure.SelectSingleNode('message').InnerText
                $trace = $failure.SelectSingleNode('stack-trace').InnerText
                "$name : $message`n$trace"
            }
            $first = $bad[0]
            $reason = if ($first) { "$($first.LocalName) $($first.GetAttribute('fullname')) result='$($first.GetAttribute('result'))'" }
            throw "Edit Mode tests failed (exit $code). $passed of $($cases.Count) passed, $failed failed. $reason`n$($details -join "`n")`n$output"
        }
        Assert-PassingReport $xml
    } catch {
        throw "$_`nReport: $report"
    }
    @{ continue = $true; systemMessage = "Unity Edit Mode: $passed tests passed. Report: $report" } | ConvertTo-Json -Compress
    exit 0
} catch {
    [Console]::Error.WriteLine("Edit Mode verification failed or is unavailable. $_`nAddress the failure, rerun tests explicitly, or report the blocker before finishing.")
    exit 2
}
