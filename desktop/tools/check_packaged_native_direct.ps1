param([Parameter(Mandatory)][string]$InstalledExe, [Parameter(Mandatory)][string]$PortableExe)
$ErrorActionPreference = 'Stop'
$root = Join-Path ([IO.Path]::GetTempPath()) ('LouderMe-native-direct-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($root)
try {
    $isolated = Join-Path $root 'LouderMe.exe'
    Copy-Item -LiteralPath $PortableExe -Destination $isolated
    function Invoke-ExactPackagedContract([string]$Exe, [string[]]$Arguments, [int]$ExpectedCode) {
        $info = [Diagnostics.ProcessStartInfo]::new()
        $info.FileName = $Exe
        $info.WorkingDirectory = $root
        $info.UseShellExecute = $false
        $info.CreateNoWindow = $true
        $info.RedirectStandardOutput = $true
        $info.RedirectStandardError = $true
        foreach ($argument in $Arguments) { $info.ArgumentList.Add($argument) }
        $app = [Diagnostics.Process]::new()
        $app.StartInfo = $info
        try {
            if (-not $app.Start()) { throw 'Exact packaged native contract failed to launch.' }
            $stdout = $app.StandardOutput.ReadToEndAsync()
            $stderr = $app.StandardError.ReadToEndAsync()
            if (-not $app.WaitForExit(120000)) { throw 'Packaged native DSP/bridge check timed out.' }
            if (-not $stdout.Wait(3000) -or -not $stderr.Wait(3000)) {
                throw 'Packaged native contract output did not close.'
            }
            if ($app.ExitCode -ne $ExpectedCode -or $stderr.Result.Trim().Length -ne 0) {
                throw "Packaged native contract failed: $($Arguments -join ' ') exit=$($app.ExitCode); $($stderr.Result)"
            }
            return $stdout.Result
        } finally {
            try {
                if (-not $app.HasExited) { $app.Kill($true); [void]$app.WaitForExit(3000) }
            } finally { $app.Dispose() }
        }
    }

    foreach ($exe in @((Resolve-Path -LiteralPath $InstalledExe).Path, $isolated)) {
        [void](Invoke-ExactPackagedContract $exe @('--check-native-direct-contract') 0)
        # Execute the same actual bridge core compiled into the ordinary app.
        # No lab EXE, external DLL, PnP operation or device activation required.
        foreach ($flag in @('--check-native','--check-pipeline','--check-controls',
            '--check-formats','--check-route-preflight','--check-recovery','--check-direct-eq')) {
            $output = Invoke-ExactPackagedContract $exe @('--native-bridge-child',$flag) 0
            if ($output -notmatch '(?im)^.*PASS') {
                throw "Packaged embedded bridge returned no successful contract evidence: $flag"
            }
        }
        foreach ($denied in @(
            @('--native-bridge-child','--probe-app-route'),
            @('--native-bridge-child','--probe-direct-dsp'),
            @('--native-bridge-child','--source-id','fake','--output-id','fake-other','--boost','300','--confirm-experimental'),
            @('--native-bridge-child','--check-native','--interactive-controls'))) {
            $out = Invoke-ExactPackagedContract $exe $denied 2
            if ($out.Trim().Length -ne 0) { throw 'Denied embedded child executed a command.' }
        }
    }
    if (@(Get-ChildItem -LiteralPath $root -Force).Count -ne 1) { throw 'Portable native DSP requires sidecar or wrote unexpected test data.' }
    Write-Host 'PASS: real installed and isolated single-file portable execute actual C++ gain and seven-band EQ; no hardware opened.'
    Write-Host 'PASS: both final product executables run the embedded WASAPI bridge contracts and reject live route commands without an approved driver'
} finally { Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue }
