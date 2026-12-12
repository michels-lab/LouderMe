param(
    [Parameter(Mandatory = $true)]
    [string]$ExePath,

    [string[]]$Arguments = @(),

    [int]$MinimumAliveSeconds = 8,

    [int]$WindowTimeoutSeconds = 20,

    [string]$EvidencePath = "",

    [string]$CrashLogPath = ""
)

$ErrorActionPreference = 'Stop'
if ($MinimumAliveSeconds -lt 1 -or $MinimumAliveSeconds -gt 60 -or $WindowTimeoutSeconds -lt 1 -or $WindowTimeoutSeconds -gt 120) { throw 'Invalid startup QA deadlines.' }
if ($EvidencePath -and (Test-Path -LiteralPath $EvidencePath)) { throw 'Startup evidence already exists; refusing stale receipt.' }

$exe = (Resolve-Path $ExePath).Path
$exeName = [System.IO.Path]::GetFileName($exe)
$started = Get-Date
$process = $null

function Write-StartupEvidence {
    param(
        [string]$Reason,
        [System.Diagnostics.Process]$Process
    )

    Write-Host "---- Windows startup evidence ----"
    Write-Host "Executable: $exe"
    Write-Host "Reason: $Reason"
    Write-Host "Started: $($started.ToString('o'))"

    if ($null -ne $Process) {
        try {
            $Process.Refresh()
            Write-Host "HasExited: $($Process.HasExited)"
            if ($Process.HasExited) {
                Write-Host "ExitCode: $($Process.ExitCode)"
            } else {
                Write-Host "ProcessId: $($Process.Id)"
                Write-Host "MainWindowHandle: $($Process.MainWindowHandle)"
            }
        } catch {
            Write-Host "Process evidence unavailable: $($_.Exception.Message)"
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($CrashLogPath) -and (Test-Path $CrashLogPath)) {
        Write-Host "---- LouderMe startup crash log ----"
        Get-Content $CrashLogPath
    }

    try {
        $events = Get-WinEvent -FilterHashtable @{
            LogName = 'Application'
            StartTime = $started.AddSeconds(-3)
        } -MaxEvents 100 -ErrorAction SilentlyContinue |
            Where-Object {
                $_.ProviderName -in @('Application Error', '.NET Runtime', 'Windows Error Reporting') -or
                ($_.Message -and $_.Message -match [regex]::Escape($exeName))
            } |
            Select-Object -First 20

        if ($events) {
            Write-Host "---- Relevant Windows Application events ----"
            $events | Format-List TimeCreated, ProviderName, Id, LevelDisplayName, Message
        } else {
            Write-Host "No matching Windows Application/.NET crash events were found."
        }
    } catch {
        Write-Host "Windows Event Log query failed: $($_.Exception.Message)"
    }

    Write-Host "----------------------------------"
}

try {
    Write-Host "Launching installed LouderMe: $exe"

    if ($Arguments.Count -gt 0) {
        $process = Start-Process -FilePath $exe -ArgumentList $Arguments -PassThru
    } else {
        $process = Start-Process -FilePath $exe -PassThru
    }

    # A splash, hung top-level window or surviving background PID is not
    # the real Home UI. Measure the full alive interval FROM the first
    # responsive main window and require the same handle throughout.
    $clock = [Diagnostics.Stopwatch]::StartNew()
    $window = [IntPtr]::Zero
    while ($clock.Elapsed.TotalSeconds -lt $WindowTimeoutSeconds) {
        Start-Sleep -Milliseconds 250
        $process.Refresh()
        if ($process.HasExited) {
            Write-StartupEvidence -Reason 'Process exited before main window.' -Process $process
            throw "$exeName exited during startup with code $($process.ExitCode)."
        }
        if ($process.MainWindowHandle -ne [IntPtr]::Zero -and
            $process.MainWindowTitle -ceq 'LouderMe' -and $process.Responding) {
            $window = $process.MainWindowHandle
            break
        }
    }
    if ($window -eq [IntPtr]::Zero) {
        Write-StartupEvidence -Reason 'Responsive LouderMe main window never appeared.' -Process $process
        throw "$exeName did not expose the responsive LouderMe main window."
    }
    $alive = [Diagnostics.Stopwatch]::StartNew()
    do {
        Start-Sleep -Milliseconds 250
        $process.Refresh()
        if ($process.HasExited -or $process.MainWindowHandle -ne $window -or
            $process.MainWindowTitle -cne 'LouderMe' -or -not $process.Responding) {
            Write-StartupEvidence -Reason 'Main window disappeared, changed or stopped responding.' -Process $process
            throw 'Installed LouderMe main window failed its continuous stability interval.'
        }
    } while ($alive.Elapsed.TotalSeconds -lt $MinimumAliveSeconds)
    $validatedPid = $process.Id
    $message = "LAUNCH PASS: $exeName exposed the same responsive LouderMe main window for at least $MinimumAliveSeconds seconds (HWND=$window)."
}
finally {
    if ($null -ne $process) {
        try {
            $process.Refresh()
            if (-not $process.HasExited) {
                try { [void]$process.CloseMainWindow() } catch {}
                [void]$process.WaitForExit(3000)
                if (-not $process.HasExited) {
                    try { $process.Kill($true) }
                    catch [InvalidOperationException] { if (-not $process.HasExited) { throw } }
                    if (-not $process.WaitForExit(5000)) { throw 'Owned startup process exit NOT confirmed.' }
                }
            }
        } finally { $process.Dispose() }
    }
}
# Publish only after the full interval and confirmed owned process exit.
Write-Host $message
if ($EvidencePath) {
    $parent = Split-Path -Parent $EvidencePath
    if ($parent) { New-Item -ItemType Directory -Force $parent | Out-Null }
    @($message, "Executable: $exe", "ValidatedAt: $((Get-Date).ToString('o'))",
        "ProcessId: $validatedPid", "MainWindowHandle: $window") |
        Set-Content -LiteralPath $EvidencePath -Encoding utf8
}
