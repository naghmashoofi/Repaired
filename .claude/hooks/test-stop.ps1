# Run with Windows PowerShell. Only the child hook sees the mock Git and Unity.
param([string]$PassingReport, [string]$FailureProbe, [int]$ExpectedPassCount = 33)
$ErrorActionPreference = 'Stop'
$dir = Join-Path ([IO.Path]::GetTempPath()) ("Stop checks " + [guid]::NewGuid())
New-Item -ItemType Directory $dir | Out-Null
Write-Output "Fixtures: $dir"
@'
@echo off
if "%~3"=="merge-base" exit /b %BASEEXIT%
if "%~3"=="diff" (
    type "%~dp0branch"
    exit /b %DIFFEXIT%
)
if "%~4"=="status" (
    type "%~dp0changes"
    exit /b %STATUSEXIT%
)
exit /b 92
'@ | Set-Content "$dir/git.cmd" -Encoding ASCII
@'
@echo off
echo %1>>"%~dp0calls"
if "%1"=="recompile" exit /b %CLIEXIT%
if not "%1"=="test" exit /b 90
if not "%5"=="--output" exit /b 91
if "%LOCK%"=="short" echo The project at "%~2" is already open in a running Editor ^(PID 123^). 1>&2
if "%LOCK%"=="other" echo Error: The project at "other" is already open in a running Editor ^(PID 123^). 1>&2
if "%LOCK%"=="full" echo Error: The project at "%~2" is already open in a running Editor ^(PID 123^). Close it and run the command again. 1>&2
if "%LOCK%"=="extra" echo Error: The project at "%~2" is already open in a running Editor ^(PID 123^). 1>&2
if "%LOCK%"=="extra" echo Other failure 1>&2
if "%REPORT%"=="yes" copy /b "%~dp0sample" "%~6" >nul
exit /b %CLIEXIT%
'@ | Set-Content "$dir/unity.cmd" -Encoding ASCII

$attrs = 'result="Passed" testcasecount="2" total="2" passed="2" failed="0" skipped="0" inconclusive="0"'
$pair = '<test-case id="1" fullname="One" result="Passed"/><test-case id="2" fullname="Two" result="Passed"/>'
$valid = "<test-run $attrs><test-suite $attrs>$pair</test-suite></test-run>"
$failure = $valid.Replace('fullname="Two" result="Passed"/>', 'fullname="Two" result="Failed"><failure><message><![CDATA[Expected <42>]]></message><stack-trace><![CDATA[at Two line 7]]></stack-trace></failure></test-case>')
$doc = ' M Docs/Test.md'
$commit = "A`tDocs/Past.md"
$script:checks = 0

function Test-HookCase {
    param($Name, $Changes = '', $Branch = '', $Sample = $valid, $ExitCode = 0,
          $CliExit = 0, $Lock = '', $BaseExit = 0, $DiffExit = 0, $StatusExit = 0,
          [switch]$Skip, [switch]$ContinueStop, [switch]$Compile, [string[]]$Expect)
    [IO.File]::WriteAllText("$dir/changes", $Changes)
    [IO.File]::WriteAllText("$dir/branch", $Branch)
    [IO.File]::WriteAllText("$dir/calls", '')
    [IO.File]::WriteAllText("$dir/sample", $Sample)
    $file = 'run-tests.ps1'
    $payload = '{}'
    if ($ContinueStop) { $payload = '{"stop_hook_active":true}' }
    if ($Compile) {
        $file = 'check-compile.ps1'
        $payload = '{"tool_name":"Edit","tool_input":{"file_path":"Probe.\u0063s"}}'
    }
    $start = New-Object Diagnostics.ProcessStartInfo
    $start.FileName = "$PSHOME/powershell.exe"
    $start.Arguments = "-NoProfile -ExecutionPolicy Bypass -File `"$PSScriptRoot/$file`""
    $start.UseShellExecute = $false
    $start.RedirectStandardInput = $true
    $start.RedirectStandardOutput = $true
    $start.RedirectStandardError = $true
    $envs = $start.EnvironmentVariables
    $envs['PATH'] = "$dir;$env:SystemRoot\System32"
    $envs['TEMP'] = $envs['TMP'] = $dir
    $envs['BASEEXIT'] = "$BaseExit"
    $envs['DIFFEXIT'] = "$DiffExit"
    $envs['STATUSEXIT'] = "$StatusExit"
    $envs['CLIEXIT'] = "$CliExit"
    $envs['LOCK'] = "$Lock"
    $envs['REPORT'] = if ($Sample) { 'yes' } else { 'no' }
    $proc = [Diagnostics.Process]::Start($start)
    $proc.StandardInput.WriteLine($payload)
    $proc.StandardInput.Close()
    $out = $proc.StandardOutput.ReadToEndAsync()
    $err = $proc.StandardError.ReadToEndAsync()
    if (!$proc.WaitForExit(15000)) { throw "$Name timed out" }
    $stdout = $out.Result
    $stderr = $err.Result
    $calls = [IO.File]::ReadAllText("$dir/calls").Trim()
    $expectedCall = if ($Compile) { 'recompile' } elseif ($Skip -or $ContinueStop) { '' } else { 'test' }
    $evidence = "$Name exit=$($proc.ExitCode) calls=[$calls] $stdout $stderr"
    if ($calls -ne $expectedCall -or $proc.ExitCode -ne $ExitCode -or $stderr -match 'System.Xml.XmlElement') { throw $evidence }
    if ($ExitCode) {
        if (!$stderr -or $stdout) { throw $evidence }
    } else {
        $json = $stdout | ConvertFrom-Json
        $pattern = if ($Skip) { 'skipped: only documentation' } elseif ($ContinueStop) { 'did not rerun' }
                   elseif ($Lock) { 'No automatic test results' } elseif ($Compile) { 'recompile returned exit 0' }
                   else { 'tests passed' }
        if ($stderr -or $json.decision -or $stdout -notmatch $pattern) { throw $evidence }
    }
    foreach ($text in $Expect) { if (!$evidence.Contains($text)) { throw $evidence } }
    $script:checks++
    Write-Output "PASS $Name"
}

Test-HookCase clean
Test-HookCase docs $doc -Skip
Test-HookCase unknown '?? other'
Test-HookCase mixed "$doc`n?? Assets/Test"
Test-HookCase staged 'M  Assets/Test'
Test-HookCase rename "D  Assets/Test`nA  Docs/Test.md"
Test-HookCase diffFailure $doc -DiffExit 1
Test-HookCase partialDiff $doc $commit -DiffExit 1
Test-HookCase statusFailure -StatusExit 1
Test-HookCase partialStatus $doc -StatusExit 1
Test-HookCase editor -Lock full -CliExit 7 -Sample ''
Test-HookCase short -Lock short -CliExit 7 -Sample ''
Test-HookCase continued -ContinueStop
Test-HookCase success -Expect '2 tests passed'
Test-HookCase testfail -Sample $failure -ExitCode 2 -Expect 'Expected <42>', 'at Two line 7'
Test-HookCase lockwithfailure -Lock full -CliExit 2 -Sample $failure -ExitCode 2 -Expect 'Expected <42>'
Test-HookCase zero -Sample $valid.Replace($pair, '') -ExitCode 2 -Expect 'zero Edit Mode'
Test-HookCase skip -Sample $valid.Replace($pair, $pair.Replace('Passed','Skipped')) -ExitCode 2
Test-HookCase incomplete -Sample $valid.Replace($pair, $pair.Replace('result="Passed"','')) -ExitCode 2
Test-HookCase missing -Sample '' -CliExit 3 -ExitCode 2
Test-HookCase malformed -Sample '<test-run' -ExitCode 2
Test-HookCase otherpath -Lock other -Sample '' -CliExit 7 -ExitCode 2
Test-HookCase extra -Lock extra -Sample '' -CliExit 7 -ExitCode 2
Test-HookCase compile -Compile
Test-HookCase badcompile -Compile -CliExit 6 -ExitCode 2
Test-HookCase stagedDocs 'M  Docs/Test.md' -Skip
Test-HookCase committedCode $doc "M`tAssets/Test"
Test-HookCase missingBase $doc -BaseExit 1
Test-HookCase deletion ' D Assets/Test'
Test-HookCase docsAgain "?? Docs/New.md`n?? .vsconfig" -Skip

Test-HookCase committedDocsOnly '' $commit
Test-HookCase committedDocsAndConfig '?? .vsconfig' $commit
Test-HookCase committedAndCurrentDocs $doc $commit -Skip
Test-HookCase committedType $doc "T`tDocs/Test.md"
foreach ($xy in 'AA','DD','AU','UA','DU','UD','UU',' T','T ','MT','XX','  ','DM','R ') {
    Test-HookCase "status [$xy]" "$doc`n$xy Docs/Conflict.md"
}
Test-HookCase nonzero -CliExit 8 -ExitCode 2
$platform = '<properties><property name="platform" value="EditMode"/></properties>'
$metadata = $valid.Replace($pair, $platform + $pair).Replace('<test-suite ', '<test-suite runstate="Runnable" ').Replace('<test-case ', '<test-case runstate="Runnable" ')
Test-HookCase runnableEditMode -Sample $metadata
Test-HookCase wrongPlatform -Sample $metadata.Replace('EditMode','PlayMode') -ExitCode 2 -Expect 'Unexpected Unity test platform'
Test-HookCase notRunnable -Sample $metadata.Replace('runstate="Runnable" id="1"', 'runstate="NotRunnable" id="1"') -ExitCode 2 -Expect 'contradicts runstate'
Test-HookCase ignoredSuite -Sample $metadata.Replace('<test-suite runstate="Runnable"', '<test-suite runstate="Ignored"') -ExitCode 2 -Expect 'contradicts runstate'
Test-HookCase skippedCase -Sample $metadata.Replace('runstate="Runnable" id="2"', 'runstate="Skipped" id="2"') -ExitCode 2 -Expect 'contradicts runstate'
Test-HookCase duplicateFullName -Sample $valid.Replace('fullname="Two"', 'fullname="One"') -ExitCode 2 -Expect 'Duplicate test-case fullname'
Test-HookCase caseSensitiveNames -Sample $valid.Replace('fullname="Two"', 'fullname="one"')
Test-HookCase wrongRoot -Sample $valid.Replace('test-run','other') -ExitCode 2
Test-HookCase orphan -Sample "<test-run $attrs>$pair</test-run>" -ExitCode 2
Test-HookCase duplicate -Sample $valid.Replace('id="2"', 'id="1"') -ExitCode 2
Test-HookCase partial -Sample $valid.Replace($pair, $pair.Substring(0,$pair.IndexOf('/>')+2)) -ExitCode 2
Test-HookCase suiteCounts -Sample $valid.Replace("<test-suite $attrs", '<test-suite result="Passed"') -ExitCode 2
Test-HookCase contradictory -Sample $valid.Replace($pair, '<failure/>' + $pair) -ExitCode 2
foreach ($result in 'Failed(Child)','Skipped','Inconclusive','Unknown','passed','') {
    Test-HookCase "root [$result]" -Sample $valid.Replace('<test-run result="Passed"', "<test-run result=`"$result`"") -ExitCode 2
}
Test-HookCase missingResult -Sample $valid.Replace('<test-run result="Passed"', '<test-run') -ExitCode 2
Test-HookCase suiteFailed -Sample $valid.Replace('<test-suite result="Passed"', '<test-suite result="Failed"') -ExitCode 2
foreach ($field in 'testcasecount','total','passed','failed','skipped','inconclusive') {
    $attr = [regex]::Match($attrs, "$field=.\d.").Value
    Test-HookCase "missing $field" -Sample $valid.Replace($attr, '') -ExitCode 2
    Test-HookCase "invalid $field" -Sample $valid.Replace($attr, "$field=`"9`"") -ExitCode 2
}
if ($PassingReport) {
    Test-HookCase genuinePass -Sample ([IO.File]::ReadAllText($PassingReport)) -Expect "Unity Edit Mode: $ExpectedPassCount tests passed."
}
if ($FailureProbe) {
    Test-HookCase genuineFailure -Sample ([IO.File]::ReadAllText($FailureProbe)) -CliExit 8 -ExitCode 2 -Expect '33 of 34 passed, 1 failed','SH-FAIL intentional detached checkout only','at StopHookFailureProbe.ExpectedFailure'
}
Write-Output "$script:checks checks passed"
