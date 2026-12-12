param(
    [Parameter(Mandatory=$true)][ValidateSet('Prepare','Validate','Uninstall')][string]$Phase,
    [Parameter(Mandatory=$true)][ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version
)
$ErrorActionPreference = 'Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted' -or
    $env:GITHUB_SHA -notmatch '^[a-fA-F0-9]{40}$' -or -not $env:RUNNER_TEMP) {
    throw 'Installed acceptance is restricted to a disposable GitHub-hosted Windows runner.'
}
. (Join-Path $PSScriptRoot 'WindowsQaProcess.ps1')
$setup = (Resolve-Path -LiteralPath "desktop/artifacts/LouderMe-Setup-v$Version.exe").Path
$portable = (Resolve-Path -LiteralPath "desktop/artifacts/LouderMe-Portable-v$Version.exe").Path
$target = Join-Path $env:RUNNER_TEMP 'LouderMeInstallerSmoke'
$log = Join-Path $env:RUNNER_TEMP 'LouderMeInstallerSmoke.log'
$evidence = Join-Path (Resolve-Path 'desktop/artifacts').Path 'LouderMe-Installed-launch.txt'
$crashLog = Join-Path $env:LOCALAPPDATA "Michel's Lab\LouderMe\startup-crash.log"
$upgradeEvidence = Join-Path (Resolve-Path 'desktop/artifacts').Path 'windows-settings-upgrade.json'
$installedExe = Join-Path $target 'LouderMe.exe'

function Require-InstalledIdentity {
    if (-not (Test-Path -LiteralPath $installedExe -PathType Leaf)) {
        throw 'Installer completed but LouderMe.exe is absent.'
    }
    if ((Get-FileHash -LiteralPath $installedExe -Algorithm SHA256).Hash -cne
        (Get-FileHash -LiteralPath $portable -Algorithm SHA256).Hash) {
        throw 'Installed EXE is not the exact separately shipped portable.'
    }
}

Write-Host "START_INSTALLED_ACCEPTANCE: $Phase (source=$env:GITHUB_SHA)"
if ($Phase -eq 'Prepare') {
    # No broad cleanup: the existing historical fixture must refuse an
    # occupied target/profile rather than deleting previous evidence.
    if (Test-Path -LiteralPath $target) { throw 'Installer fixture target already exists.' }
    Remove-Item -LiteralPath $crashLog -Force -ErrorAction SilentlyContinue
    pwsh -File desktop/tools/check_windows_settings_upgrade.ps1 -Phase Prepare -Target $target -EvidencePath $upgradeEvidence
    if ($LASTEXITCODE -ne 0) { throw 'Historical installer and profile preparation failed.' }
    $args = @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CURRENTUSER',
        ('/DIR="' + $target + '"'),('/LOG="' + $log + '"'))
    try {
        Invoke-LouderMeQaProcess -Exe $setup -Arguments $args -TimeoutSeconds 120 -Label 'candidate Setup'
        Require-InstalledIdentity
    } catch {
        if (Test-Path -LiteralPath $log) { Get-Content -LiteralPath $log -Tail 120 }
        throw
    }
} elseif ($Phase -eq 'Validate') {
    Require-InstalledIdentity
    pwsh -File desktop/tools/check_packaged_native_direct.ps1 -InstalledExe $installedExe -PortableExe $portable
    if ($LASTEXITCODE -ne 0) { throw 'Final Windows executable lacks working embedded native DSP.' }
    pwsh -File desktop/tools/check_windows_settings_upgrade.ps1 -Phase Candidate -Target $target -EvidencePath $upgradeEvidence -CandidateSetup $setup -CandidatePortable $portable
    if ($LASTEXITCODE -ne 0) { throw 'Installed historical-profile migration gate failed.' }
    Require-InstalledIdentity
    # Both ordinary build and stable release must observe the SAME live
    # primary window and process stability, not a splash or mere alive PID.
    pwsh -File desktop/tools/windows_launch_smoke.ps1 -ExePath $installedExe -Arguments '--smoke-test' -MinimumAliveSeconds 8 -WindowTimeoutSeconds 20 -EvidencePath $evidence -CrashLogPath $crashLog
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $evidence -PathType Leaf)) { throw 'Installed main window launch gate failed.' }
    pwsh -File desktop/tools/check_developer_installed.ps1 -ExePath $installedExe
    if ($LASTEXITCODE -ne 0) { throw 'Retired edition guard failed.' }
    Invoke-LouderMeQaProcess -Exe $installedExe -Arguments @('--layout-smoke-test') -TimeoutSeconds 60 -Label 'installed compact layout'
    pwsh -File desktop/tools/capture_windows_visual.ps1 -ExePath $installedExe -SourceSha $env:GITHUB_SHA -OutDir desktop/artifacts/visual-windows
    if ($LASTEXITCODE -ne 0) { throw 'Rendered Windows UI evidence capture failed.' }
    python tools/visual_release_gate.py --manifest desktop/artifacts/visual-windows/manifest.json --source-sha $env:GITHUB_SHA --platforms windows-desktop --surfaces home,about,equalizer,splash,native-direct
    if ($LASTEXITCODE -ne 0) { throw 'Rendered Windows UI evidence gate failed.' }
    python tools/verify_windows_shipping_provenance.py --installed-exe $installedExe --portable-exe $portable --installer-exe $setup --visual-manifest desktop/artifacts/visual-windows/manifest.json --source-sha $env:GITHUB_SHA --output desktop/artifacts/visual-windows/shipping-provenance.json
    if ($LASTEXITCODE -ne 0) { throw 'Final Windows Setup/Portable/capture artifact provenance failed.' }
    Write-Host 'BRAND_VISUAL_GEOMETRY_PASS: live Home header, initial wide About contacts and startup splash measured; screenshot hashes verified.'
} else {
    Require-InstalledIdentity
    # Read the exact successful previous phase before removing anything.
    $record = Get-Content -LiteralPath $upgradeEvidence -Raw | ConvertFrom-Json
    if ($record.source_sha -cne $env:GITHUB_SHA -or -not $record.candidate_verified -or
        $record.candidate_setup_sha256 -cne (Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash.ToLowerInvariant() -or
        $record.candidate_installed_exe_sha256 -cne (Get-FileHash -LiteralPath $installedExe -Algorithm SHA256).Hash.ToLowerInvariant() -or
        -not (Test-Path -LiteralPath $evidence -PathType Leaf) -or
        -not (Test-Path -LiteralPath 'desktop/artifacts/visual-windows/shipping-provenance.json' -PathType Leaf)) {
        throw 'Uninstall refused without the exact preceding installed acceptance.'
    }
    $uninstaller = Join-Path $target 'unins000.exe'
    Invoke-LouderMeQaProcess -Exe $uninstaller -Arguments @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART') -TimeoutSeconds 120 -Label 'candidate uninstall'
    if (Test-Path -LiteralPath $installedExe) { throw 'Uninstaller left the installed executable.' }
    pwsh -File desktop/tools/check_windows_settings_upgrade.ps1 -Phase AfterUninstall -Target $target -EvidencePath $upgradeEvidence -CandidateSetup $setup
    if ($LASTEXITCODE -ne 0) { throw 'Uninstall preference preservation gate failed.' }
    if (Test-Path -LiteralPath $installedExe) { throw 'Final owned uninstall left the installed executable.' }
    $final = Get-Content -LiteralPath $upgradeEvidence -Raw | ConvertFrom-Json
    if (-not $final.uninstall_preserved -or -not $final.startup_other_preserved -or
        -not $final.startup_owned_cleanup -or -not $final.startup_opt_out_preserved -or
        -not $final.startup_unsupported_preserved) { throw 'Final uninstall/startup evidence incomplete.' }
    Write-Host 'BUILD PASS + INSTALL PASS + LAUNCH PASS + UNINSTALL PASS for exact LouderMe Windows Setup.'
}
Write-Host "PASS_INSTALLED_ACCEPTANCE: $Phase"
