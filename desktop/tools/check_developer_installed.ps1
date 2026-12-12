param(
    [Parameter(Mandatory=$true)]
    [string]$ExePath
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'WindowsQaProcess.ps1')
$installedExe = [IO.Path]::GetFullPath($ExePath)
if (-not (Test-Path -LiteralPath $installedExe -PathType Leaf)) {
    throw 'Installed LouderMe executable not found.'
}
$directories = @(
    [Environment]::GetFolderPath('Programs'),
    [Environment]::GetFolderPath('CommonPrograms')
) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) -and (Test-Path -LiteralPath $_) } | Select-Object -Unique
$com = New-Object -ComObject WScript.Shell
foreach ($dir in $directories) {
    foreach ($shortcut in (Get-ChildItem -Path $dir -Filter 'LouderMe Developer Edition.lnk' -Recurse -File -ErrorAction SilentlyContinue)) {
        $link = $com.CreateShortcut($shortcut.FullName)
        if ([IO.Path]::GetFullPath($link.TargetPath) -eq $installedExe) {
            throw 'Installer still creates or retains the retired launcher.'
        }
    }
}
# Run only rejected entry points; never launch the retired UI or touch its data.
foreach ($flag in @('--developer', '--check-developer-contract', '--developer-smoke-test', '--DEVELOPER')) {
    Invoke-LouderMeQaProcess -Exe $installedExe -Arguments @($flag) -TimeoutSeconds 15 -ExpectedExitCode 2 -Label "retired entry point $flag"
}
Write-Host 'PASS: no retired shortcut; retired launch arguments rejected by installed product.'
