param(
    [Parameter(Mandatory=$true)]
    [string]$ExePath
)

$ErrorActionPreference = 'Stop'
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
    $process = Start-Process -FilePath $installedExe -ArgumentList $flag -PassThru
    if (-not $process.WaitForExit(10000)) {
        Stop-Process -Id $process.Id -Force
        throw "Retired entry point failed to exit: $flag"
    }
    if ($process.ExitCode -ne 2) {
        throw "Retired entry point returned unexpected status: $flag / $($process.ExitCode)"
    }
}
Write-Host 'PASS: no retired shortcut; retired launch arguments rejected by installed product.'
