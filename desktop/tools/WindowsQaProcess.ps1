# Shared bounded Windows QA process boundary. Start-Process -Wait in
# the owned worker retains Windows descendant wait semantics (Inno may
# relaunch its uninstaller from a temporary copy). No name-based cleanup.
function Invoke-LouderMeQaProcess {
    param(
        [Parameter(Mandatory=$true)][string]$Exe,
        [string[]]$Arguments = @(),
        [Parameter(Mandatory=$true)][ValidateRange(1,1200)][int]$TimeoutSeconds,
        [int]$ExpectedExitCode = 0,
        [Parameter(Mandatory=$true)][string]$Label
    )
    $exact = (Resolve-Path -LiteralPath $Exe -ErrorAction Stop).Path
    if (-not (Test-Path -LiteralPath $exact -PathType Leaf)) { throw "QA executable missing: $Label" }
    # Existing QA callers supply prequoted Windows command-line tokens.
    # Encode arguments as data, never interpolate them into executable code.
    $spec = @{ exe = $exact; arguments = @($Arguments) } | ConvertTo-Json -Compress
    $data = [Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($spec))
    $worker = @'
$ErrorActionPreference = 'Stop'
try {
    $spec = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('__QA_DATA__')) | ConvertFrom-Json
    $params = @{ FilePath = $spec.exe; PassThru = $true; Wait = $true }
    if (@($spec.arguments).Count -gt 0) { $params.ArgumentList = [string[]]$spec.arguments }
    $child = Start-Process @params
    try { $code = $child.ExitCode } finally { $child.Dispose() }
    if ($null -eq $code) { throw 'Owned child exit code unavailable.' }
    exit $code
} catch {
    [Console]::Error.WriteLine($_.ToString())
    exit 254
}
'@
    $worker = $worker.Replace('__QA_DATA__', $data)
    $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($worker))
    $info = [Diagnostics.ProcessStartInfo]::new()
    $info.FileName = Join-Path $PSHOME 'pwsh.exe'
    $info.UseShellExecute = $false
    $info.CreateNoWindow = $true
    $info.WorkingDirectory = (Get-Location).ProviderPath
    foreach ($arg in @('-NoLogo','-NoProfile','-NonInteractive','-EncodedCommand',$encoded)) {
        $info.ArgumentList.Add($arg)
    }
    $process = [Diagnostics.Process]::new()
    $process.StartInfo = $info
    $started = $false
    Write-Host "START_OWNED_FIXTURE: $Label (timeout=$($TimeoutSeconds)s)"
    try {
        if (-not $process.Start()) { throw "Owned QA wrapper did not start: $Label" }
        $started = $true
        if (-not $process.WaitForExit($TimeoutSeconds * 1000)) {
            throw "Owned QA timed out: $Label"
        }
        if ($process.ExitCode -ne $ExpectedExitCode) {
            throw "Owned QA failed ($($process.ExitCode), expected $ExpectedExitCode): $Label"
        }
        Write-Host "PASS_OWNED_FIXTURE: $Label"
    } finally {
        try {
            if ($started -and -not $process.HasExited) {
                # Timeout is terminal, not a claim of clean uninstall.
                try { $process.Kill($true) }
                catch [InvalidOperationException] { if (-not $process.HasExited) { throw } }
                if (-not $process.WaitForExit(10000)) {
                    throw "Owned QA wrapper termination NOT confirmed: $Label"
                }
            }
        } finally { $process.Dispose() }
    }
}
