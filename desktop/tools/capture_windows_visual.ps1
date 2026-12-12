param(
    [Parameter(Mandatory=$true)][string]$ExePath,
    [Parameter(Mandatory=$true)][string]$SourceSha,
    [Parameter(Mandatory=$true)][string]$OutDir
)
$ErrorActionPreference = "Stop"
. (Join-Path $PSScriptRoot 'WindowsQaProcess.ps1')
$exe = (Resolve-Path $ExePath).Path
New-Item -ItemType Directory -Path $OutDir -Force | Out-Null
$dir = (Resolve-Path $OutDir).Path
if (@(Get-ChildItem -LiteralPath $dir -Force).Count -ne 0) {
    throw 'Visual evidence directory must be empty; refusing stale capture files.'
}
try {
    Invoke-LouderMeQaProcess -Exe $exe -Arguments @('--visual-evidence', ('"' + $dir + '"')) -TimeoutSeconds 180 -Label 'installed visual evidence'
} catch {
    $crashLog = Join-Path $env:LOCALAPPDATA "Michel's Lab\LouderMe\startup-crash.log"
    if (Test-Path $crashLog) { Get-Content $crashLog }
    throw
}
python tools/build_windows_visual_manifest.py --exe $exe --source-sha $SourceSha --output $dir
if ($LASTEXITCODE -ne 0) { throw "Windows screenshot manifest rejected" }
Write-Host "LouderMe Windows built runtime Home/About evidence validated; human review remains post-release."
