$ErrorActionPreference = 'Stop'
# Only literal, single-command PowerShell reads qualify for the exception.
$literalRead = '^Get-Content[ \t]+-LiteralPath[ \t]+(?:''[a-zA-Z0-9_ ./:\\-]+''|[a-zA-Z0-9_./:\\-]+)[ \t]*\z'
try {
    $eventData = [Console]::In.ReadToEnd() | ConvertFrom-Json
    $tool = [string]$eventData.tool_name
    $data = $eventData.tool_input
    $check = $false
    if ($tool -match '^(Write|Edit|MultiEdit)$') {
        $check = [string]$data.file_path -match '(?i)\.cs$'
    } elseif ($tool -match '(?i)patch') {
        # Codex can supply the patch as raw text or as a structured argument.
        $patch = if ($data -is [string]) { $data } elseif ($data.command) { $data.command } else { $data.patch }
        $check = $patch -match '(?im)^\*\*\* (?:Add File|Update File|Delete File|Move to): [^\r\n]+\.cs\r?$'
    } elseif ($tool -match '^(Bash|PowerShell|exec_command)$') {
        $command = if ($data.command) { $data.command } else { $data.cmd }
        # A failed shell command may already have written to disk.
        $check = $command -is [string] -and $command -notmatch $literalRead -and
            $command -match '(?i)\.cs(?![a-z0-9_.])'
    }
    if (-not $check) { exit 0 }
    $projectRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
    $unityCommand = (Get-Command unity -CommandType Application -ErrorAction Stop | Select-Object -First 1).Source
    # Read native stderr as text without formatting ErrorRecords into wrapped lines.
    $ErrorActionPreference = 'Continue'
    $output = (& $unityCommand recompile --project-path $projectRoot --timeout 120 --no-color --no-banner --non-interactive 2>&1 |
        ForEach-Object { [string]$_ }) -join [Environment]::NewLine
    $code = $LASTEXITCODE
    $ErrorActionPreference = 'Stop'
    if ($code -ne 0) {
        [Console]::Error.WriteLine("Unity compilation failed or could not run (exit $code). Fix compilation errors; do not claim success if the Editor is unavailable.`n$output")
        exit 2
    }
    @{ hookSpecificOutput = @{ hookEventName = 'PostToolUse'; additionalContext = "Unity CLI recompile returned exit 0. Inspect compiler output and the Editor Console for diagnostics.`n$output" } } | ConvertTo-Json -Depth 5 -Compress
    exit 0
} catch {
    [Console]::Error.WriteLine("Unity compilation could not be verified: $_")
    exit 2
}
