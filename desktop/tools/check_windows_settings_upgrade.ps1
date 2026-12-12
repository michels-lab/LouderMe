param(
    [Parameter(Mandatory=$true)]
    [ValidateSet('Prepare','Candidate','AfterUninstall')]
    [string]$Phase,
    [Parameter(Mandatory=$true)][string]$Target,
    [Parameter(Mandatory=$true)][string]$EvidencePath,
    [string]$CandidateSetup,
    [string]$CandidatePortable
)
$ErrorActionPreference = 'Stop'
if ($env:GITHUB_ACTIONS -ne 'true' -or $env:RUNNER_ENVIRONMENT -ne 'github-hosted' -or
    $env:GITHUB_SHA -notmatch '^[a-fA-F0-9]{40}$' -or -not $env:RUNNER_TEMP) {
    throw 'Historical installer fixture is permitted only on a disposable GitHub-hosted runner.'
}
$target = [IO.Path]::GetFullPath($Target)
$expectedTarget = [IO.Path]::GetFullPath((Join-Path $env:RUNNER_TEMP 'LouderMeInstallerSmoke'))
if ($target -ne $expectedTarget) { throw 'Unexpected installer fixture directory.' }
$local = [Environment]::GetFolderPath('LocalApplicationData')
if ([string]::IsNullOrWhiteSpace($local)) { throw 'Local profile unavailable.' }
$profileDir = Join-Path $local "Michel's Lab\LouderMe"
$primary = Join-Path $profileDir 'desktop-settings.json'
$marker = Join-Path $profileDir '.ci-legacy-preference-fixture'
$one = "$primary.recovery-1.json"
$two = "$primary.recovery-2.json"
$installed = Join-Path $target 'LouderMe.exe'
$oldUrl = 'https://github.com/michels-lab/LouderME-Releases/releases/download/louderme-android-v0.1.14-desktop-v0.1.19/LouderMe-Setup-v0.1.19.exe'
$oldSetupHash = 'fe58241970223b82feb71e4ebc65a320cf9d67bf9b87b982027282647a6da00f'
$oldExeHash = 'f8e750bc9ed9b661b89cf7b9ed29371ad436679f4fb2d2c679c139defbcc837e'
# This script is already guarded to a disposable GitHub-hosted runner.
$startupRun = 'Software\Microsoft\Windows\CurrentVersion\Run'
$startupName = 'LouderMe'
$otherCommand = '"' + (Join-Path $env:RUNNER_TEMP 'Other LouderMe\LouderMe-Portable.exe') + '" --startup'
$installedCommand = '"' + $installed + '" --startup'
function Read-Startup {
    $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($startupRun,$false)
    if ($null -eq $key) { return $null }
    try { return $key.GetValue($startupName,$null,[Microsoft.Win32.RegistryValueOptions]::DoNotExpandEnvironmentNames) }
    finally { $key.Dispose() }
}
function Write-StartupFixture([string]$Expected,[string]$Value) {
    $actual = Read-Startup
    if ($null -ne $actual -or $Expected -ne '') {
        if ($actual -cne $Expected) { throw 'Unexpected startup registration; refusing fixture write.' }
    }
    $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($startupRun,$true)
    try { $key.SetValue($startupName,$Value,[Microsoft.Win32.RegistryValueKind]::String) }
    finally { $key.Dispose() }
    if ((Read-Startup) -cne $Value) { throw 'Startup fixture write not verified.' }
}
function Remove-StartupFixture([string]$Expected) {
    if ((Read-Startup) -cne $Expected) { throw 'Unexpected startup registration; refusing fixture cleanup.' }
    $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($startupRun,$true)
    try { $key.DeleteValue($startupName,$true) } finally { $key.Dispose() }
    if ($null -ne (Read-Startup)) { throw 'Startup fixture removal not verified.' }
}
function Hash([string]$Path) {
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { throw 'Fixture input missing.' }
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
}
function Invoke-Owned([string]$Exe, [string[]]$Arguments, [int]$Timeout) {
    $label = (Split-Path -Leaf $Exe) + ' ' + (($Arguments | Where-Object { $_ -like '--*' -or $_ -like '/TASKS*' }) -join ' ')
    Write-Host "START_OWNED_FIXTURE: $label (timeout=${Timeout}s)"
    $process = Start-Process -FilePath $Exe -ArgumentList $Arguments -PassThru
    try {
        if (-not $process.WaitForExit($Timeout * 1000)) {
            # Kill only the exact owned QA process tree. Never wait without
            # a deadline for a stuck installer/GUI to acknowledge termination.
            if (-not $process.HasExited) {
                try { $process.Kill($true) }
                catch [InvalidOperationException] { if (-not $process.HasExited) { throw } }
            }
            if (-not $process.WaitForExit(10000)) {
                throw "Owned fixture termination NOT confirmed: $label"
            }
            throw "Owned fixture timed out and exited: $label"
        }
        if ($process.ExitCode -ne 0) { throw "Owned fixture failed ($($process.ExitCode)): $label" }
        Write-Host "PASS_OWNED_FIXTURE: $label"
    } finally { $process.Dispose() }
}
function Verify-Fixture([string]$Expected) {
    foreach ($path in @($primary,$one,$two)) {
        if ((Hash $path) -ne $Expected) { throw 'Synthetic profile or recovery generation changed.' }
    }
}
if ($Phase -eq 'Prepare') {
    if (Test-Path -LiteralPath $target) { throw 'Historical installer target is not empty.' }
    if ($null -ne (Read-Startup)) { throw 'Existing startup registration found; refusing fixture.' }
    foreach ($path in @($primary,$one,$two,$marker,"$primary.lock","$primary.unreadable")) {
        if (Test-Path -LiteralPath $path) { throw 'Existing profile data found; refusing to seed.' }
    }
    $oldSetup = Join-Path $env:RUNNER_TEMP ('LouderMe-legacy-' + [guid]::NewGuid().ToString('N') + '.exe')
    try {
        Invoke-WebRequest -Uri $oldUrl -OutFile $oldSetup -TimeoutSec 120
        if ((Hash $oldSetup) -ne $oldSetupHash) { throw 'Historical Setup SHA-256 mismatch.' }
        Invoke-Owned $oldSetup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CURRENTUSER',
            '/TASKS=""','/MERGETASKS="!startup,!desktopicon"',"/DIR=""$target""") 120
        if ((Hash $installed) -ne $oldExeHash) { throw 'Historical installed EXE identity mismatch.' }
        if ($null -ne (Read-Startup)) { throw 'Unselected historical startup task registered unexpectedly.' }
        Write-StartupFixture '' $otherCommand
        # Exact five-field schema from the released v0.1.19 source. Synthetic
        # profile only, no live audio or historical Developer Edition execution.
        [IO.Directory]::CreateDirectory($profileDir) | Out-Null
        $json = '{"BoostEnabled":false,"BoostPercent":275,"EqualizerEnabled":false,"Preset":"Custom","EqualizerGainsDb":[-8,-4,0,1,3,5,7]}'
        $bytes = [Text.Encoding]::UTF8.GetBytes($json)
        $stream = [IO.File]::Open($primary,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::None)
        try { $stream.Write($bytes,0,$bytes.Length); $stream.Flush($true) } finally { $stream.Dispose() }
        $sha = Hash $primary
        [IO.File]::WriteAllText($marker,$sha,[Text.UTF8Encoding]::new($false))
        $record = [ordered]@{
            source_sha = $env:GITHUB_SHA
            previous_version = '0.1.19'
            previous_source_sha = '09f50a02c6feff6e8173fe9b4741bef607501333'
            previous_setup_sha256 = $oldSetupHash
            previous_installed_exe_sha256 = $oldExeHash
            synthetic_primary_sha256 = $sha
            candidate_verified = $false
            uninstall_preserved = $false
            startup_other_preserved = $false
            startup_owned_cleanup = $false
            startup_opt_out_preserved = $false
            physical_audio = 'NOT TESTED'
        }
        $record | ConvertTo-Json | Set-Content -LiteralPath $EvidencePath -Encoding utf8
        Write-Host 'HISTORICAL_SETUP_AND_SYNTHETIC_PROFILE_READY'
    } finally { Remove-Item -LiteralPath $oldSetup -Force -ErrorAction SilentlyContinue }
    exit 0
}
$record = Get-Content -LiteralPath $EvidencePath -Raw | ConvertFrom-Json
$expected = [IO.File]::ReadAllText($marker)
if ($record.source_sha -ne $env:GITHUB_SHA -or $record.synthetic_primary_sha256 -ne $expected -or
    $expected -notmatch '^[a-f0-9]{64}$') { throw 'Upgrade receipt or profile marker mismatch.' }
if ($Phase -eq 'Candidate') {
    if ((Hash $primary) -ne $expected) { throw 'Candidate installer changed the legacy primary.' }
    if ((Hash $installed) -ne (Hash $CandidatePortable)) { throw 'Installed candidate is not the portable binary.' }
    if ((Read-Startup) -cne $otherCommand) { throw 'Upgrade changed other startup registration.' }
    # Even an explicitly selected setup task must not take another copy's
    # existing registration. Transfer requires explicit confirmation in-app.
    Invoke-Owned $CandidateSetup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CURRENTUSER',
        '/TASKS=startup',"/DIR=""$target""") 120
    if ((Read-Startup) -cne $otherCommand) { throw 'Selected setup task replaced another copy.' }
    if ((Hash $installed) -ne (Hash $CandidatePortable)) { throw 'Reinstalled candidate identity mismatch.' }
    $env:LOUDERME_QA_LEGACY_SHA256 = $expected
    try {
        Invoke-Owned $installed @('--check-settings-contract') 120
        # Exact installed binary exercises synthetic, device-free route epoch,
        # listening consent and restoration/rollback, not the machine's APO.
        Invoke-Owned $installed @('--check-apo-contract') 120
        Write-Host 'INSTALLED_APO_LISTENING_SAFETY_CONTRACT_PASS'
        # Exercise the actual installed and separately shipped portable
        # runtime's shared updater UI/lease and strict feed. Only synthetic
        # transport and launch callbacks; no real download/installation.
        Invoke-Owned $installed @('--check-update-contract') 120
        Invoke-Owned $CandidatePortable @('--check-update-contract') 120
        Write-Host 'INSTALLED_AND_PORTABLE_UPDATE_SESSION_CONTRACT_PASS'
        # A stale sign-in invocation must exit without opening a window. The
        # normal installed UI independently renders the other-copy state.
        Invoke-Owned $installed @('--startup') 15
        if ((Read-Startup) -cne $otherCommand) { throw 'Stale startup invocation changed registration.' }
        Invoke-Owned $installed @('--layout-smoke-test') 60
        Write-Host 'INSTALLED_STARTUP_OTHER_COPY_UI_AND_STALE_LAUNCH_PASS'
    } finally { Remove-Item Env:LOUDERME_QA_LEGACY_SHA256 -ErrorAction SilentlyContinue }
    # A real non-string registry value is NOT an absent registration, even
    # when a managed GetValue API returns its default. Exercise the installed
    # UI on this disposable hosted runner and ensure the installer will not
    # overwrite the name, then restore the original other-copy fixture.
    Remove-StartupFixture $otherCommand
    $unsupported = [byte[]](0x41,0x00,0x42,0x00)
    $key = [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($startupRun,$true)
    try { $key.SetValue($startupName,$unsupported,[Microsoft.Win32.RegistryValueKind]::None) }
    finally { $key.Dispose() }
    # Query type AND raw payload, not GetValue's default for REG_NONE.
    # This independent fixture verifies that no mutation changed its bytes.
    Add-Type -TypeDefinition @'
using System;
using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;
public static class LouderMeQaRegistryBytes {
    [DllImport("advapi32.dll", CharSet=CharSet.Unicode, ExactSpelling=true)]
    public static extern int RegQueryValueExW(SafeRegistryHandle key, string name,
        IntPtr reserved, out uint type, [Out] byte[] data, ref uint size);
}
'@
    function Require-UnsupportedStartup {
        $readKey = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($startupRun,$false)
        try {
            if ($null -eq $readKey) { throw 'Unsupported startup registration disappeared.' }
            [uint32]$type = 0
            $raw = [byte[]]::new(32)
            [uint32]$size = $raw.Length
            $result = [LouderMeQaRegistryBytes]::RegQueryValueExW($readKey.Handle, $startupName,
                [IntPtr]::Zero, [ref]$type, $raw, [ref]$size)
            if ($result -ne 0 -or $type -ne 0 -or $size -ne $unsupported.Length -or
                [Convert]::ToHexString($raw,0,[int]$size) -cne [Convert]::ToHexString($unsupported)) {
                throw 'Unsupported startup registration type or exact raw payload changed.'
            }
        } finally { if ($null -ne $readKey) { $readKey.Dispose() } }
    }
    Require-UnsupportedStartup
    $env:LOUDERME_QA_STARTUP_UNAVAILABLE = '1'
    try {
        Invoke-Owned $installed @('--layout-smoke-test') 60
        Invoke-Owned $installed @('--startup') 15
        Invoke-Owned $CandidateSetup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CURRENTUSER',
            '/TASKS=startup',"/DIR=""$target""") 120
        Require-UnsupportedStartup
        if ((Hash $installed) -ne (Hash $CandidatePortable)) { throw 'Startup fixture candidate identity mismatch.' }
    } finally { Remove-Item Env:LOUDERME_QA_STARTUP_UNAVAILABLE -ErrorAction SilentlyContinue }
    # Refuse cleanup unless the fixture still has its exact unsupported type.
    Require-UnsupportedStartup
    $key = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($startupRun,$true)
    try { $key.DeleteValue($startupName,$true) } finally { $key.Dispose() }
    Write-StartupFixture '' $otherCommand
    $record | Add-Member -NotePropertyName startup_unsupported_preserved -NotePropertyValue $true
    Write-Host 'INSTALLED_STARTUP_UNSUPPORTED_REGISTRY_UI_AND_SETUP_PASS'
    Verify-Fixture $expected
    $record | Add-Member -NotePropertyName candidate_setup_sha256 -NotePropertyValue (Hash $CandidateSetup)
    $record | Add-Member -NotePropertyName candidate_installed_exe_sha256 -NotePropertyValue (Hash $installed)
    $record.candidate_verified = $true
    $record | ConvertTo-Json | Set-Content -LiteralPath $EvidencePath -Encoding utf8
    Write-Host 'INSTALLED_LEGACY_PREFERENCES_AND_UI_PASS'
    exit 0
}
if (-not $record.candidate_verified) { throw 'Candidate preference verification did not pass.' }
Verify-Fixture $expected
if ((Read-Startup) -cne $otherCommand) { throw 'Uninstall removed another copy startup registration.' }
$record.startup_other_preserved = $true
Remove-StartupFixture $otherCommand
# Fresh explicit opt-in, then simulate an owner opting out. Reinstall with no
# /TASKS: previous install task selection must not silently re-enable it.
if ((Hash $CandidateSetup) -ne $record.candidate_setup_sha256) { throw 'Candidate Setup identity mismatch.' }
Invoke-Owned $CandidateSetup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CURRENTUSER',
    '/TASKS=startup',"/DIR=""$target""") 120
if ((Read-Startup) -cne $installedCommand) { throw 'Explicit Setup startup opt-in not registered.' }
Remove-StartupFixture $installedCommand
Invoke-Owned $CandidateSetup @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/CURRENTUSER',
    "/DIR=""$target""") 120
if ($null -ne (Read-Startup)) { throw 'Upgrade replayed prior opt-in after owner disabled startup.' }
$record.startup_opt_out_preserved = $true
# Simulate a current-user registration made from the normal installed app,
# not an installer-owned registry value.
Write-StartupFixture '' $installedCommand
Invoke-Owned (Join-Path $target 'unins000.exe') @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART') 120
if ($null -ne (Read-Startup)) { throw 'Owned app startup registration survived uninstall.' }
$record.startup_owned_cleanup = $true
Verify-Fixture $expected
Write-Host 'WINDOWS_STARTUP_SETUP_PORTABLE_UPGRADE_UNINSTALL_PASS'
$record.uninstall_preserved = $true
$record | ConvertTo-Json | Set-Content -LiteralPath $EvidencePath -Encoding utf8
Write-Host 'UNINSTALL_PRESERVED_SYNTHETIC_PREFERENCES_AND_RECOVERY_PASS'
