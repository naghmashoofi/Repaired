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
- **Stop** normally runs the Edit Mode suite. A continued Stop never repeats
  that run. Only a fresh report with at least one case, every case passed
  and a successful Unity exit can produce a pass. Each attempt uses its own
  OS temp directory.

### When Stop skips a run

Stop has no reliable per-turn file list. It checks the committed difference
from local `origin/main` to HEAD and Git status for staged, unstaged and
untracked changes, including both sides of renames. The base must be an
ancestor of HEAD. At least one staged, unstaged or untracked Markdown
change under `Docs/` must exist now. Committed differences can veto a
skip but cannot justify one. An untracked root `.vsconfig` is ignored.
All other changed paths must be recognizable Markdown under `Docs/`.
Only ordinary additions, edits and deletions qualify. Conflicts (including
both-added and both-deleted), file-type changes on either side of the
index or in the branch diff, and unexpected status pairs trigger tests.

A documentation skip explicitly reports that no tests ran. A clean tree,
unknown path, unreadable Git state, missing base or diverged branch still
triggers testing. Read-only reviews can therefore run tests, particularly
with pre-existing code changes. The check uses local Git evidence only.
It cannot identify the author of a change or see ignored files. It never
reads chat transcripts or saves session state.

### Editor locks and test failures

If Unity exits unsuccessfully with only its existing-Editor diagnostic for
this checkout and no report, Stop returns a JSON `systemMessage` warning
and exits 0. Codex can keep the completed answer without a continuation.
There is no automatic test result. Leave the Editor and its lock intact.
Use the connected Editor's Pipeline or Test Runner for required checks and
record that evidence separately. Unverified required checks remain blockers
for implementation handoff.

For this project's full Edit Mode run, Unity must exit 0 and produce fresh
NUnit XML with a `test-run` root, nonempty nested suites and cases with
distinct test-case IDs and distinct, nonempty case full names. Compare the
entire `fullname` case-sensitively, including parameter values. Cases can
share a method name. Every run, suite and case must report `Passed`.
Each run and suite must declare `testcasecount`, `total` and `passed` equal
to its actual descendant case count, with `failed`, `skipped` and `inconclusive`
all zero. Failure elements also block a pass. This checks internal consistency.
It cannot detect tests omitted from both discovery and the declared counts.

Unity 6000.3.28f1 reports for this project include suite properties named
`platform` and suite and case `runstate` attributes. Both are optional.
A nonblank suite platform other than `EditMode` contradicts this run.
A `Passed` suite or case cannot be `NotRunnable`, `Ignored` or `Skipped`.

Genuine failures, unexpected missing or malformed reports, zero tests and
partial runs retain exit 2. For reported failures, Stop reads assertion
messages and stack traces using XML `InnerText` and reports observed case
counts and the report path. Codex can continue once
to address or report the issue. For the event contract see
[Codex Stop](https://learn.chatgpt.com/docs/hooks#stop) and
[warning output](https://learn.chatgpt.com/docs/hooks#common-output-fields).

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

### Stop regression checks

From the repository root, run
`powershell.exe -NoProfile -ExecutionPolicy Bypass -File .claude/hooks/test-stop.ps1`.
The script runs 82 checks with temporary Git and Unity stubs in child
processes. It checks invocation counts, exit codes and feedback, including
the two lock formats, conflicts, incomplete reports and CDATA diagnostics.
It prints its temporary fixture directory. To replay real XML, supply
`-PassingReport` with an absolute path to a full passing report and optionally
`-FailureProbe` with the archived Session 36 SH-FAIL report (33 passed, one
intentional failure). Each adds one check. The passing replay expects exactly
33 tests in the success message. Set `-ExpectedPassCount` to the known count
for a different passing fixture. The hook itself has no fixed suite size.
Replay does not launch Unity.

After R1-R3, all 84 checks passed with each of three passing Unity reports
(two archived and one fresh) paired with SH-FAIL. The harness now checks
conflicting platform and runstate metadata, duplicate and case-sensitive
names, and separate Git diff and status failures with empty or partial output.
The disposable batch run passed 33/33 and all nine inert guard checks passed.

During the earlier Session 36 F1-F4 corrections, all 74 checks passed with each of two
fresh Unity 6000.3.28f1 reports. The live Stop script and a separate batch
run each passed 33/33. The nine inert guard checks passed. The live Desktop
lock and continuation observations in Session 36 predate these corrections.
Mandatory HA03 verification still applies even when Stop skips or warns.

Use a disposable checkout. Capture exit code, stdout, stderr and the test
invocation count. Check docs only, clean, mixed, staged, untracked, renamed
and missing-base cases. Simulate pass, failure, incomplete and invalid XML,
zero tests, lock alone, lock with a failed report and a continued Stop.
For the lock alone expect a warning without a blocking decision. For the
failed report expect failure feedback even with lock text.

In a trusted Desktop test chat compare a distinctive two-line answer under
a real Editor lock with an intentional test failure. Check both the visible
answer and the number of continuations. Remove temporary tests and confirm
the full suite independently. Keep simulated, live and manual results separate.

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
