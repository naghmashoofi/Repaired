# Repaired Unity hooks

Codex registers these hooks in `../../.codex/hooks.json`. Claude Code registers
the same PowerShell scripts in `../settings.json`. Codex resolves the current
Git checkout root before launching a script. Claude Code uses its project
directory. Both require Windows PowerShell and the Unity CLI on PATH. Use the
Editor version pinned in `ProjectSettings/ProjectVersion.txt` (6000.3.28f1).

## Behavior

- **PreToolUse** blocks direct text edits to scene and prefab paths. It checks
  mutation headers in recognized patches and uses conservative extension
  matching for unknown patch formats and ambiguous shell input. The shell-read
  exception is a single `Get-Content -LiteralPath` call with one simple literal
  path, optionally single-quoted. Use a dedicated read tool for other reads.
- **PostToolUse** checks C# mutation headers and direct edit paths. It also
  recompiles after shell commands that mention a C# path unless they match the
  narrow literal-read rule. This conservative check can run after other reads
  or a command that failed after writing. Dynamically constructed paths can
  escape detection. Compilation requires a connected Editor with Pipeline
  ready. A successful CLI invocation does not replace Console inspection.
- **Stop** attempts Edit Mode tests on each initial Stop, including read-only
  sessions. It requires a fresh report with at least one test and all cases
  passing. A running Editor lock produces blocked feedback and directs the
  agent to the existing Test Runner. Failure or unavailable verification is
  reported separately from a pass. A continued Stop emits a no-rerun notice
  and leaves explicit verification or blocker reporting to the agent. Reports
  are written to a unique OS temp directory.

The guard is a workflow safeguard. Specialized tools, existing interactive
shell input, external editors and dynamically constructed commands are outside
its complete coverage. Use Unity Editor operations for scene and prefab
changes. The hooks do not replace the verification required by `AGENTS.md` and
`CLAUDE.md`.

## Trust and verification

1. Open a local Codex project session. Project trust lets Codex discover project
   configuration. Each current non-managed hook definition requires separate
   review and trust before it runs. Inspect the source and commands via
   `/hooks` in the CLI or the hook review UI in the desktop client when
   available. Review new or changed definitions again. Review the shared
   PowerShell scripts as well as the commands that launch them.
2. **Static validation** parses configuration JSON and PowerShell source. It
   does not execute the hook.
3. **Simulated payload testing** invokes a script or launcher directly with
   example stdin and, where appropriate, a stub Unity CLI. Capture stdout,
   stderr, exit codes and whether the stub was invoked. This does not prove
   client dispatch or genuine Unity results.
4. **Automatic live dispatch** requires a trusted definition and an observed
   event in the actual client. Use an approved disposable checkout or inert
   probe to confirm behavior without touching authored scenes or prefabs.
   Record the client, trust status, event and observed feedback separately.

## Inert guard regression checks

Run this block from the repository root in PowerShell. The command strings are
test inputs for the guard's stdin. The harness never executes those commands or
creates the named files.

```powershell
$guard = (Resolve-Path -LiteralPath '.claude/hooks/guard-unity-files.ps1').Path
$cases = @(
    @{ Name = 'ordinary scene write'; Tool = 'Bash'; Command = "Set-Content -LiteralPath 'Probe.unity' -Value inert"; Exit = 2 }
    @{ Name = 'scene write with trailing dots'; Tool = 'Bash'; Command = "Set-Content -LiteralPath 'Probe.unity..' -Value inert"; Exit = 2 }
    @{ Name = 'prefab write with trailing spaces'; Tool = 'Bash'; Command = "Set-Content -LiteralPath 'Probe.prefab  ' -Value inert"; Exit = 2 }
    @{ Name = 'mixed-case scene write'; Tool = 'Bash'; Command = "Set-Content -LiteralPath 'Probe.UnItY. ' -Value inert"; Exit = 2 }
    @{ Name = 'supported literal read'; Tool = 'Bash'; Command = "Get-Content -LiteralPath 'Probe.unity'"; Exit = 0 }
    @{ Name = 'C# write'; Tool = 'Bash'; Command = "Set-Content -LiteralPath 'Probe.cs' -Value inert"; Exit = 0 }
    @{ Name = 'prefab sidecar write'; Tool = 'Bash'; Command = "Set-Content -LiteralPath 'Probe.prefab.meta' -Value inert"; Exit = 0 }
    @{ Name = 'direct padded prefab edit'; Tool = 'Edit'; Path = 'Probe.PrEfAb. '; Exit = 2 }
    @{ Name = 'patch with padded scene target'; Tool = 'apply_patch'; Command = @('*** Begin Patch', '*** Delete File: Probe.UnItY. ', '*** End Patch') -join [Environment]::NewLine; Exit = 2 }
)
foreach ($case in $cases) {
    $toolInput = if ($case.Tool -eq 'Edit') { @{ file_path = $case.Path } } else { @{ command = $case.Command } }
    $payload = @{ tool_name = $case.Tool; tool_input = $toolInput } | ConvertTo-Json -Compress
    $payload | powershell.exe -NoProfile -ExecutionPolicy Bypass -File $guard
    $actual = $LASTEXITCODE
    "{0}: expected {1}, got {2}" -f $case.Name, $case.Exit, $actual
    if ($actual -ne $case.Exit) { throw "Guard regression failed: $($case.Name)" }
}
```

References: [Codex hooks](https://learn.chatgpt.com/docs/hooks) and
[Claude Code hooks](https://code.claude.com/docs/en/hooks).
