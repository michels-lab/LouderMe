$ErrorActionPreference = 'Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted') {
    throw 'Owned process regression is restricted to a disposable hosted Windows runner.'
}
. (Join-Path $PSScriptRoot 'WindowsQaProcess.ps1')
$pwsh = Join-Path $PSHOME 'pwsh.exe'
function Encode([string]$Command) {
    return [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($Command))
}
function Run-Fixture([string]$Command,[int]$Seconds,[int]$Expected=0) {
    Invoke-LouderMeQaProcess -Exe $pwsh -Arguments @('-NoProfile','-NonInteractive','-EncodedCommand',(Encode $Command)) -TimeoutSeconds $Seconds -ExpectedExitCode $Expected -Label 'synthetic process'
}
Run-Fixture 'exit 0' 20
Run-Fixture 'exit 17' 20 17
$failed = $false
try { Run-Fixture 'exit 17' 20 } catch {
    if ($_.Exception.Message -notmatch 'Owned QA failed \(17, expected 0\)') { throw }
    $failed = $true
}
if (-not $failed) { throw 'Unexpected process exit accepted.' }
$root = Join-Path $env:RUNNER_TEMP ('LouderMe-QA-tree-' + [guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($root) | Out-Null
try {
    # Parent exits first, child writes marker later. Parent-only wait fails.
    $marker = Join-Path $root 'descendant-finished.txt'
    $markerData = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($marker))
    $leaf = "Start-Sleep -Seconds 2; [IO.File]::WriteAllText([Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('$markerData')), 'done')"
    $parent = 'Start-Process -FilePath (Join-Path $PSHOME "pwsh.exe") -ArgumentList @("-NoProfile","-EncodedCommand","__LEAF__"); exit 0'
    $parent = $parent.Replace('__LEAF__',(Encode $leaf))
    Run-Fixture $parent 30
    if (-not (Test-Path -LiteralPath $marker) -or [IO.File]::ReadAllText($marker) -ne 'done') {
        throw 'Parent-only exit accepted before the owned descendant completed.'
    }
    $timedOut = $false
    try { Run-Fixture 'Start-Sleep -Seconds 30; exit 0' 3 } catch {
        if ($_.Exception.Message -notmatch '^Owned QA timed out:') { throw }
        $timedOut = $true
    }
    if (-not $timedOut) { throw 'Unbounded process accepted.' }

    # A live background process (or its console window) is not LouderMe.
    # Reject and leave no success evidence; the same script gates real EXEs.
    $falseReceipt = Join-Path $root 'false-launch.txt'
    $rejected = $false
    try {
        & (Join-Path $PSScriptRoot 'windows_launch_smoke.ps1') -ExePath $pwsh -Arguments @('-NoProfile','-EncodedCommand',(Encode 'Start-Sleep -Seconds 15')) -MinimumAliveSeconds 1 -WindowTimeoutSeconds 2 -EvidencePath $falseReceipt
    } catch {
        if ($_.Exception.Message -notmatch 'did not expose the responsive LouderMe main window') { throw }
        $rejected = $true
    }
    if (-not $rejected -or (Test-Path -LiteralPath $falseReceipt)) {
        throw 'A background process forged installed main-window evidence.'
    }
} finally { Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
Write-Host 'PASS: bounded owned Windows QA process, exact exit code, descendant wait and timeout rejection.'
