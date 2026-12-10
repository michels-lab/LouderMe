param([Parameter(Mandatory)][string]$InstalledExe, [Parameter(Mandatory)][string]$PortableExe)
$ErrorActionPreference = 'Stop'
$root = Join-Path ([IO.Path]::GetTempPath()) ('LouderMe-native-direct-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($root)
try {
    $isolated = Join-Path $root 'LouderMe.exe'
    Copy-Item -LiteralPath $PortableExe -Destination $isolated
    foreach ($exe in @((Resolve-Path -LiteralPath $InstalledExe).Path, $isolated)) {
        $app = Start-Process -FilePath $exe -ArgumentList '--check-native-direct-contract' -WorkingDirectory $root -PassThru
        try {
            if (-not $app.WaitForExit(120000)) { throw 'Packaged native DSP check timed out.' }
            if ($app.ExitCode -ne 0) { throw "Packaged native C++ DSP check failed: $($app.ExitCode)." }
        } finally {
            if (-not $app.HasExited) { $app.Kill($true); [void]$app.WaitForExit(3000) }
            $app.Dispose()
        }
    }
    if (@(Get-ChildItem -LiteralPath $root -Force).Count -ne 1) { throw 'Portable native DSP requires sidecar or wrote unexpected test data.' }
    Write-Host 'PASS: real installed and isolated single-file portable execute actual C++ gain and seven-band EQ; no hardware opened.'
} finally { Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
