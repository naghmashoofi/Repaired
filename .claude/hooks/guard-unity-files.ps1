$ErrorActionPreference = 'Stop'
# Only literal, single-command PowerShell reads qualify for the exception.
$literalRead = '^Get-Content[ \t]+-LiteralPath[ \t]+(?:''[a-zA-Z0-9_ ./:\\-]+''|[a-zA-Z0-9_./:\\-]+)[ \t]*\z'
$assetExtension = '(?i)\.(unity|prefab)$'
# Windows can discard terminal dots and spaces. Treat dot runs before a
# delimiter as protected suffixes while keeping ordinary sidecar paths distinct.
$assetMention = '(?i)\.(unity|prefab)(?=\.*(?:[^a-z0-9_.]|$))'
$windowsPathPadding = [char[]]@(' ', '.')
try {
    $eventData = [Console]::In.ReadToEnd() | ConvertFrom-Json
    $tool = [string]$eventData.tool_name
    $data = $eventData.tool_input
    if (-not $tool -or $null -eq $data) { throw 'Missing tool name or input.' }
    $blocked = $false
    if ($tool -match '^(Write|Edit|MultiEdit)$') {
        if (-not $data.file_path) { throw 'Missing file_path for text edit.' }
        $blocked = ([string]$data.file_path).TrimEnd($windowsPathPadding) -match $assetExtension
    } elseif ($tool -match '(?i)patch') {
        $patch = if ($data -is [string]) { $data } elseif ($data.command) { $data.command } else { $data.patch }
        # Recognize the apply_patch envelope and inspect headers, not hunk text.
        $lines = ([string]$patch).TrimEnd([char]13, [char]10) -split '\r?\n'
        $recognized = $lines.Count -ge 3 -and $lines[0] -ceq '*** Begin Patch' -and $lines[-1] -ceq '*** End Patch'
        $hasTarget = $false
        if ($recognized) {
            foreach ($line in $lines[1..($lines.Count - 2)]) {
                if ($line -cmatch '^\*\*\* (?:Add File|Update File|Delete File|Move to): (.+)$') {
                    $hasTarget = $true
                    if ($Matches[1].TrimEnd($windowsPathPadding) -match $assetExtension) { $blocked = $true }
                } elseif ($line -cnotmatch '^(?:[ +\-].*|@@(?: .*)?|\*\*\* End of File)$') {
                    $recognized = $false
                }
            }
        }
        if (-not $recognized -or -not $hasTarget) {
            $blocked = $blocked -or (($data | ConvertTo-Json -Depth 30) -match $assetMention)
        }
    } elseif ($tool -match '^(Bash|PowerShell|exec_command)$') {
        $command = if ($data.command) { $data.command } else { $data.cmd }
        if ($command -isnot [string] -or $command -notmatch $literalRead) {
            $blocked = ($data | ConvertTo-Json -Depth 30) -match $assetMention
        }
    }
    if ($blocked) {
        [Console]::Error.WriteLine('Blocked: do not edit Unity scene or prefab files as text. Use Unity Editor operations. Use a read-only file tool for inspection.')
        exit 2
    }
    exit 0
} catch {
    [Console]::Error.WriteLine("Unity file guard could not validate input: $_")
    exit 2
}
