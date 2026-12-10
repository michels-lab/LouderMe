#requires -Version 7.0
# Device-free synthetic pwsh processes only: no physical audio or PnP calls.
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'LabProcessGuard.ps1')

$pwshPath = (Get-Command pwsh -ErrorAction Stop).Source
$root = Join-Path ([IO.Path]::GetTempPath()) "LouderMe-LabProcess-$([guid]::NewGuid().ToString('N'))"
[void][IO.Directory]::CreateDirectory($root)
function New-PwshArguments([string]$expression) {
  $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($expression))
  return @('-NoProfile', '-EncodedCommand', $encoded)
}
function Assert-Fails([string]$scenario, [scriptblock]$action) {
  $rejected = $false
  try { & $action | Out-Null } catch { $rejected = $true }
  if (-not $rejected) { throw "Unsafe LAB child accepted: $scenario" }
}
try {
  # Concurrently fill BOTH OS pipe buffers beyond nominal pipe sizes.
  $flood = '[Console]::Out.Write("O" * 70000); [Console]::Error.Write("E" * 70000)'
  $result = Invoke-LouderMeLabFiniteProcess -Executable $pwshPath -Arguments (New-PwshArguments $flood) -TimeoutMs 15000 -MaximumCharacters 131072
  if ($result.ExitCode -ne 0 -or $result.StdOut.Length -ne 70000 -or $result.StdErr.Length -ne 70000) {
    throw 'Simultaneous stdout and stderr streams were not both drained.'
  }
  Assert-Fails 'reject overlong output' {
    Invoke-LouderMeLabFiniteProcess -Executable $pwshPath -Arguments (New-PwshArguments $flood) -TimeoutMs 15000 -MaximumCharacters 65536
  }
  $failed = Invoke-LouderMeLabFiniteProcess -Executable $pwshPath -Arguments (New-PwshArguments '[Console]::Out.Write("bad status"); exit 23') -TimeoutMs 15000
  if ($failed.ExitCode -ne 23 -or $failed.StdOut -ne 'bad status') { throw 'Nonzero exit code was hidden.' }

  # Readiness must be visible despite a full stderr pipe before the marker.
  $child = $null
  try {
    $child = Start-LouderMeLabChild -Executable $pwshPath -DeferStdOutDrain -Arguments (New-PwshArguments '[Console]::Error.Write("N" * 70000); [Console]::Out.WriteLine("EXTERNAL_SOURCE_READY"); [Console]::Out.Write("tail")')
    $ready = $child.Process.StandardOutput.ReadLineAsync()
    if (-not $ready.Wait(15000) -or $ready.Result -ne 'EXTERNAL_SOURCE_READY') { throw 'A blocked stderr suppressed real bridge readiness.' }
    $child.StdOutTask = $child.Process.StandardOutput.ReadToEndAsync()
    $record = Receive-LouderMeLabChildOutput -Child $child -TimeoutMs 15000 -MaximumCharacters 131072
    if ($record.ExitCode -ne 0 -or $record.StdOut -ne 'tail' -or $record.StdErr.Length -ne 70000) { throw 'Readiness/tail output differed.' }
  } finally {
    if ($null -ne $child) { Stop-LouderMeLabChild -Child $child }
  }

  # Test a known-running child against the short execution deadline.
  # Cold pwsh startup on a busy hosted runner can exceed 1.2 seconds;
  # requiring a PID file from that unstarted fixture confounds two contracts.
  $child = $null
  try {
    $child = Start-LouderMeLabChild -Executable $pwshPath -DeferStdOutDrain -Arguments (
      New-PwshArguments '[Console]::Out.WriteLine("TIMEOUT_READY"); [Console]::Out.Flush(); Start-Sleep -Seconds 20')
    $ready = $child.Process.StandardOutput.ReadLineAsync()
    if (-not $ready.Wait(15000) -or $ready.Result -cne 'TIMEOUT_READY') {
      throw 'Timeout fixture failed its independent startup deadline.'
    }
    $deadPid = $child.Process.Id
    $child.StdOutTask = $child.Process.StandardOutput.ReadToEndAsync()
    $started = [Diagnostics.Stopwatch]::StartNew()
    $timedOut = $false
    try { Receive-LouderMeLabChildOutput -Child $child -TimeoutMs 1200 | Out-Null }
    catch { $timedOut = $_.Exception.Message -eq 'LAB child exceeded bounded execution time. Owned process will be terminated.' }
    if (-not $timedOut -or $started.Elapsed.TotalSeconds -gt 5 -or $child.Process.HasExited) {
      throw 'Known-running child did not reach its expected local timeout.'
    }
  } finally {
    if ($null -ne $child) { Stop-LouderMeLabChild -Child $child }
  }
  if (Get-Process -Id $deadPid -ErrorAction SilentlyContinue) { throw 'Timed-out child remains after owned tree cleanup.' }

  # Separately test the real end-to-end wrapper, including cold launch.
  $pidFile = Join-Path $root 'timed-out-child.pid'
  $expression = '[IO.File]::WriteAllText(' + "'$($pidFile.Replace("'","''"))'" + ', $PID.ToString()); Start-Sleep -Seconds 30'
  $started = [Diagnostics.Stopwatch]::StartNew()
  $timedOut = $false
  try { Invoke-LouderMeLabFiniteProcess -Executable $pwshPath -Arguments (New-PwshArguments $expression) -TimeoutMs 8000 | Out-Null }
  catch { $timedOut = $_.Exception.Message -eq 'LAB child exceeded bounded execution time. Owned process will be terminated.' }
  if (-not $timedOut -or $started.Elapsed.TotalSeconds -gt 15 -or -not (Test-Path -LiteralPath $pidFile)) { throw 'Whole finite child timeout or fixture startup failed.' }
  if (Get-Process -Id ([int](Get-Content -LiteralPath $pidFile -Raw)) -ErrorAction SilentlyContinue) { throw 'Finite wrapper left its timed-out child alive.' }

  # Failed launch must not produce an unrelated HasExited exception.
  $launchRejected = $false
  try {
    Start-LouderMeLabChild -Executable (Join-Path $root 'no-such-executable') -Arguments @('x')
  } catch {
    $launchRejected = $_.Exception.Message -eq 'Could not start bounded isolated lab subprocess.'
  }
  if (-not $launchRejected) { throw 'Missing executable masked the bounded launch error.' }

  # Real child script invocation: preserve arguments with spaces and shell
  # metacharacters, and enforce the parent deadline even when nested steps hang.
  $scriptPath = Join-Path $root 'isolated probe.ps1'
  $resultFile = Join-Path $root 'result with spaces.txt'
  [IO.File]::WriteAllText($scriptPath, @'
param([string]$Destination,[string]$Value)
[IO.File]::WriteAllText($Destination,$Value)
'@)
  $literalValue = 'value with spaces ; & | $()'
  Invoke-LouderMeLabProbeScript -ScriptPath $scriptPath -Arguments @('-Destination',$resultFile,'-Value',$literalValue) -TimeoutMs 15000
  if ([IO.File]::ReadAllText($resultFile) -cne $literalValue) {
    throw 'Parent subprobe invocation interpreted arguments as shell syntax.'
  }

  [IO.File]::WriteAllText($scriptPath, 'param([string]$Marker) [IO.File]::WriteAllText($Marker, $PID.ToString()); Start-Sleep -Seconds 30')
  $probePid = Join-Path $root 'nested-probe.pid'
  $timer = [Diagnostics.Stopwatch]::StartNew()
  $nestedTimedOut = $false
  try { Invoke-LouderMeLabProbeScript -ScriptPath $scriptPath -Arguments @('-Marker',$probePid) -TimeoutMs 8000 }
  catch { $nestedTimedOut = $_.Exception.Message -eq 'LAB child exceeded bounded execution time. Owned process will be terminated.' }
  if (-not $nestedTimedOut -or $timer.Elapsed.TotalSeconds -gt 15 -or -not (Test-Path -LiteralPath $probePid)) {
    throw 'Outer subprobe deadline did not execute or was unbounded.'
  }
  if (Get-Process -Id ([int][IO.File]::ReadAllText($probePid)) -ErrorAction SilentlyContinue) {
    throw 'Timed-out nested probe still exists.'
  }

  [IO.File]::WriteAllText($scriptPath, 'param([string]$Value) [Console]::Error.Write("unexpected"); exit 0')
  Assert-Fails 'child stderr cannot certify acceptance' {
    Invoke-LouderMeLabProbeScript -ScriptPath $scriptPath -Arguments @('-Value','x') -TimeoutMs 15000
  }
  [IO.File]::WriteAllText($scriptPath, 'param([string]$Value) exit 23')
  Assert-Fails 'subprobe nonzero cannot certify acceptance' {
    Invoke-LouderMeLabProbeScript -ScriptPath $scriptPath -Arguments @('-Value','x') -TimeoutMs 15000
  }

  # Ensure the REAL VM runner uses the same tested code.
  $runner = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'run_disposable_lab.ps1') -Raw
  $independent = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'probe_independent_app_route.ps1') -Raw
  foreach ($marker in @("Invoke-LouderMeLabFiniteProcess -Executable 'dotnet'", 'Invoke-LouderMeLabFiniteProcess -Executable $DevconExe', "Invoke-LouderMeLabFiniteProcess -Executable 'pnputil.exe'")) {
    if (-not $runner.Contains($marker)) { throw "Real driver VM runner has unbounded subprocess: $marker" }
  }
  foreach ($marker in @("Start-LouderMeLabChild -Executable 'dotnet' -DeferStdOutDrain", '$bridge.StdOutTask = $bridge.Process.StandardOutput.ReadToEndAsync()', 'Receive-LouderMeLabChildOutput -Child $source', 'Receive-LouderMeLabChildOutput -Child $bridge', 'Stop-LouderMeLabChild -Child $child')) {
    if (-not $independent.Contains($marker)) { throw "Independent app lacks deadline/pipe handling: $marker" }
  }
  if (-not $runner.Contains('Invoke-LouderMeLabProbeScript -ScriptPath $isolatedVirtualProof -TimeoutMs 120000') -or
      -not $runner.Contains('Invoke-LouderMeLabProbeScript -ScriptPath $separateProbe -Arguments $probeArgs -TimeoutMs 45000') -or
      $runner.Contains('pwsh -NoProfile -File $separateProbe') -or
      $runner.Contains('pwsh -NoProfile -File $isolatedVirtualProof')) {
    throw 'Real VM runner lost its complete nested-probe deadline.'
  }
  if ($runner.Contains('& dotnet $script:BridgeDll') -or $independent.Contains('Make-Process') -or $independent.Contains('StandardError.ReadToEnd()')) {
    throw 'Unbounded pipe process mode returned to physical lab.'
  }
  Write-Host 'PASS: dual 70KiB pipes, unique readiness, capped output, nonzero exit, child timeout and cleanup without audio devices.'
} finally {
  Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue
}
