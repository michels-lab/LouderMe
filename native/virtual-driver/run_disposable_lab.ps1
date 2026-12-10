#requires -Version 7.0
<#
.SYNOPSIS
  EXPERIMENTAL: install a separately signed LouderME LAB virtual render driver
  inside a disposable Windows VM, check virtual and physical PCM loopback,
  and remove only the device instance created by this run.
.DESCRIPTION
  Never run on a primary PC. Optional default-route proof requires a separate
  consent flag and manual operator selection/restoration in the VM. The script
  does not set the default audio endpoint or
  alter boot signing policies. Requires a previously snapshot-backed VM,
  administrator access, a locally trusted lab-signed driver package,
  Microsoft WDK devcon.exe, a built .NET bridge + native DSP DLL and a real
  physical playback endpoint visible inside the VM.
  No private keys, recordings, account credentials or network requests.
#>
param(
  [Parameter(Mandatory)][string]$PackageDir,
  [Parameter(Mandatory)][string]$DevconExe,
  [Parameter(Mandatory)][string]$BridgeDll,
  [Parameter(Mandatory)][string]$IndependentToneDll,
  [Parameter(Mandatory)][string]$PhysicalEndpointId,
  [Parameter(Mandatory)][string]$UnsignedLabZip,
  [Parameter(Mandatory)][string]$UnsignedLabSha256,
  [Parameter(Mandatory)][string]$KitZip,
  [Parameter(Mandatory)][string]$KitRoot,
  [Parameter(Mandatory)][ValidatePattern('^[a-f0-9]{64}$')][string]$KitSha256,
  [Parameter(Mandatory)][ValidatePattern('^[a-f0-9]{40}$')][string]$KitSourceSha,
  [Parameter(Mandatory)][ValidatePattern('^[0-9]{5,20}$')][string]$KitRunId,
  [Parameter(Mandatory)][string]$SignToolExe,
  [Parameter(Mandatory)][ValidatePattern('^[A-Fa-f0-9]{40}$')][string]$SignerThumbprint,
  [Parameter(Mandatory)][ValidateSet('I_ACCEPT_DISPOSABLE_WINDOWS_VM_DRIVER_TEST')]
  [string]$LabConsent,
  [string]$EvidenceDir = (Join-Path $PWD 'louderme-physical-lab-evidence'),
  [ValidateSet('I_WILL_MANUALLY_SELECT_AND_RESTORE_VM_DEFAULT_PLAYBACK')]
  [string]$DefaultRouteConsent,
  [ValidateSet(0,60,150,400,1000,2500,6000,12000)][int]$IndependentEqBandHz = 0
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$hardwareId = 'Root\LouderMe_VirtualRender_Lab'
$driverService = 'louderme_virtualrender_lab'
$createdInstance = $null
$installAttempted = $false
$cleanupFailure = $null
$operatorRoutePending = $false
$originalRoles = ''
$approvedDefaultRoles = ''
$restoredDefaultRoles = ''
$afterCleanupRoles = ''
$defaultRouteArgs = @()
$measurementDigests = $null
$eqDigests = $null
$eqProof = $null
$eqNames = @()
. (Join-Path $PSScriptRoot 'LabProcessGuard.ps1')
. (Join-Path $PSScriptRoot 'LabInputIntegrity.ps1')

# Run only from a separately trusted source checkout. The full kit digest,
# SHA and run ID are externally approved inputs, not inferred from its manifest.
function Assert-LouderMeKitRuntime([string]$Phase) {
  $verifier = Join-Path $PSScriptRoot 'build_vm_testkit.py'
  $result = Invoke-LouderMeLabFiniteProcess -Executable 'python' -Arguments @(
    '-E', '-s', '-B', $verifier, '--verify', $KitZip, '--verify-runtime', $KitRoot,
    '--expected-kit-sha256', $KitSha256, '--source-sha', $KitSourceSha,
    '--run-id', $KitRunId, '--runner-dir', $PSScriptRoot,
    '--bridge-path', $BridgeDll, '--source-path', $IndependentToneDll,
    '--inner-zip-path', $UnsignedLabZip, '--inner-sidecar-path', $UnsignedLabSha256
  ) -TimeoutMs 60000 -MaximumCharacters 4096
  if ($result.ExitCode -ne 0 -or
      $result.StdOut.Trim() -cne 'VM_KIT_RUNTIME_PROVENANCE_PASS' -or
      -not [string]::IsNullOrWhiteSpace($result.StdErr)) {
    throw "Complete VM kit provenance rejected during $Phase. Stop and restore the VM snapshot."
  }
}
function Get-LabDevices {
  # Generated PnP instance IDs are class-based; select actual properties.
  try {
    $devices = @(Get-CimInstance -ClassName Win32_PnPEntity -ErrorAction Stop)
    $matches = @(Select-LouderMeLabDevices -Devices $devices -HardwareId $script:hardwareId -Service $script:driverService -PreviouslyConfirmedInstance $script:createdInstance)
    # CIM and PnP views can differ for a removed/nonpresent device. Never
    # accept a false cleanup when an exact previously owned instance still
    # exists in the independent Windows PnP inventory.
    if ($script:createdInstance -and
        @($matches | Where-Object { $_.InstanceId -ieq $script:createdInstance }).Count -eq 0) {
      $pnp = @(Get-PnpDevice -ErrorAction Stop | Where-Object { $_.InstanceId -ieq $script:createdInstance })
      if ($pnp.Count -gt 0) {
        $matches += [pscustomobject]@{
          InstanceId = $script:createdInstance
          Confirmed = $false
          Healthy = $false
        }
      }
    }
    return $matches
  } catch {
    throw 'Unable to enumerate LAB PnP ownership safely; restore VM snapshot if installation was attempted.'
  }
}
function Require-File([string]$file) {
  if (-not (Test-Path -LiteralPath $file -PathType Leaf)) {
    throw "Required lab-only file missing: $file"
  }
}
function Invoke-Bridge([string[]]$BridgeArgs, [string]$Label) {
  Write-Host "Running isolated lab phase: $Label"
  # Unlike synchronous '& dotnet', this launch has a local deadline.
  # A stalled native bridge cannot consume the whole workflow timeout and
  # prevent the outer finally from removing the kernel LAB device.
  $milliseconds = switch ($Label) {
    'list-devices' { 15000 }
    'direct-physical-gain-before-driver' { 40000 } # two bounded physical loops
    default { 20000 }
  }
  $result = Invoke-LouderMeLabFiniteProcess -Executable 'dotnet' `
    -Arguments (@($script:BridgeDll) + $BridgeArgs) -TimeoutMs $milliseconds
  $lines = @(($result.StdOut + [Environment]::NewLine +
    $result.StdErr).Split([Environment]::NewLine,
      [StringSplitOptions]::RemoveEmptyEntries))
  $code = $result.ExitCode
  $logPath = Join-Path $script:EvidenceDir "$Label.log"
  $ids = @($PhysicalEndpointId)
  if (Get-Variable -Name virtualId -Scope Script -ErrorAction SilentlyContinue) {
    $ids += $script:virtualId
  }
  $safeLines = @($lines | ForEach-Object {
    Protect-LouderMeLabLogLine -Line "$_" -KnownEndpointIds $ids -ListDevices:($Label -eq 'list-devices')
  })
  Write-LouderMeLabTextOnce -Path $logPath -Content (($safeLines -join [Environment]::NewLine) + [Environment]::NewLine)
  $safeLines | ForEach-Object { Write-Host $_ }
  if ($code -ne 0) { throw "$Label failed (exit $code); see $logPath" }
  return $lines
}

# Check the machine BEFORE accessing any privileged PnP operation.
$identity = [Security.Principal.WindowsIdentity]::GetCurrent()
$principal = [Security.Principal.WindowsPrincipal]::new($identity)
if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
  throw 'Admin required INSIDE an isolated disposable Windows LAB VM.'
}
$system = Get-CimInstance -ClassName Win32_ComputerSystem
$modelText = "$($system.Manufacturer) $($system.Model)"
if ($modelText -notmatch '(?i)Virtual Machine|VMware|VirtualBox|QEMU|KVM|Xen|Parallels') {
  throw 'Refusing driver install on a machine not recognized as a disposable VM.'
}
Write-Warning "Disposable lab VM detected: $modelText. A RECENT RESTORABLE SNAPSHOT IS REQUIRED."
Write-Warning 'This tool cannot verify a hypervisor snapshot or restore the Windows default output.'
Write-Warning 'Never run this on a personal/work PC; stop if there is no VM snapshot.'

# Before the first execution of any supplied bridge/tone/driver binary.
Assert-LouderMeKitRuntime 'initial provenance preflight'
$package = [IO.Path]::GetFullPath($PackageDir)
$inf = Join-Path $package 'LouderMeVirtualRenderLab.inf'
$cat = Join-Path $package 'LouderMeVirtualRenderLab.cat'
$sys = Join-Path $package 'TabletAudioSample.sys'
foreach ($file in @($inf, $cat, $sys, $DevconExe, $BridgeDll, $IndependentToneDll)) { Require-File $file }
$dspDll = Join-Path (Split-Path -Parent $BridgeDll) 'louderme_audio_c.dll'
Require-File $dspDll
if ([string]::IsNullOrWhiteSpace($PhysicalEndpointId)) {
  throw 'A manually inspected physical endpoint ID is mandatory.'
}
if ((Get-LabDevices).Count -ne 0) {
  throw 'LouderME LAB root device already exists; refuse to modify an unowned instance.'
}
# The signed catalog alone is insufficient. Prove that it signs the exact
# INF and SYS bytes from the WDK-validated unsigned Actions artifact.
. (Join-Path $PSScriptRoot 'SignedLabCatalogGuard.ps1')
$unsignedSource = Get-LouderMeUnsignedLabSource -ZipPath $UnsignedLabZip -Sha256Sidecar $UnsignedLabSha256
$signatureEvidence = Assert-LouderMeSignedLabCatalog -PackageDir $package -UnsignedSource $unsignedSource -SignToolExe $SignToolExe -SignerThumbprint $SignerThumbprint
Write-Host 'LAB package signature and original WDK INF/SYS provenance verified in this VM. No install yet.'
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
  throw 'dotnet runtime/SDK is missing; cannot execute native bridge.'
}
# Installing a new render device may cause Windows to pick it as the
# default even though the app NEVER asks to change that setting. Snapshot
# the current Multimedia default BEFORE any privileged PnP operation.
. (Join-Path $PSScriptRoot 'DefaultRenderGuard.ps1')
. (Join-Path $PSScriptRoot 'LabInputIntegrity.ps1')
$inputSnapshot = New-LouderMeLabInputSnapshot -Files ([ordered]@{
  INF = $inf
  CAT = $cat
  SYS = $sys
  BRIDGE = $BridgeDll
  NATIVE_DSP = $dspDll
  INDEPENDENT_TONE = $IndependentToneDll
  DEVCON = $DevconExe
})
Assert-LouderMeKitRuntime 'before first driver operation'
Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before first driver operation'
$defaultBefore = Get-LouderMeDefaultRenderFingerprint -BridgeDll $BridgeDll
if ($DefaultRouteConsent) { $originalRoles = Get-LouderMeRenderRoles -BridgeDll $BridgeDll }
Write-Host 'Preflight: existing Windows default multimedia playback identity captured (SHA256 only).'

. (Join-Path $PSScriptRoot 'LabEvidenceDirectory.ps1')
$sessionId = [guid]::NewGuid().ToString('D')
# Fail before the first privileged PnP operation for any reused folder,
# including one containing only metadata from a failed previous attempt.
$evidence = New-LouderMeLabEvidenceDirectory -Path $EvidenceDir -SessionId $sessionId
$script:EvidenceDir = $evidence
$script:BridgeDll = [IO.Path]::GetFullPath($BridgeDll)
$metadata = @(
  'LAB_VIRTUAL_RENDER_CI=NOT_APPLICABLE',
  "VM=$modelText",
  "LAB_SESSION_ID=$sessionId",
  'DRIVER_PACKAGE_SIGNATURE=VALID_LOCAL_VM',
  "KIT_APPROVED_SHA256=$KitSha256",
  "KIT_SOURCE_SHA=$KitSourceSha",
  "KIT_ACTIONS_RUN_ID=$KitRunId",
  'KIT_RUNTIME_PROVENANCE=PASS',
  "DRIVER_ORIGINAL_ACTIONS_ZIP_SHA256=$($signatureEvidence.OriginalArchiveSha256)",
  "DRIVER_LAB_SIGNED_CATALOG_SHA256=$($signatureEvidence.CatalogSha256)",
  "CAT_SHA256=$((Get-FileHash -LiteralPath $cat -Algorithm SHA256).Hash.ToLowerInvariant())",
  "SYS_SHA256=$((Get-FileHash -LiteralPath $sys -Algorithm SHA256).Hash.ToLowerInvariant())",
  'SPEAKER_AUDIO_MEASUREMENT=NOT_PERFORMED',
  'PRODUCTION_SIGNING=NOT_VERIFIED',
  "DEFAULT_RENDER_SHA256_BEFORE=$defaultBefore",
  "WINDOWS_DEFAULT_DEVICE_CHANGE=$(if ($DefaultRouteConsent) { 'MANUAL_OPERATOR_ONLY' } else { 'NOT_REQUESTED' })"
) + @(Get-LouderMeLabInputMetadata -Snapshot $inputSnapshot)
Write-LouderMeLabTextOnce -Path (Join-Path $evidence 'lab-metadata.txt') -Content (($metadata -join [Environment]::NewLine) + [Environment]::NewLine)

try {
  # Real physical native C++ DSP gain check must pass before privileged PnP.
  # A failed or missing amplitude comparison leaves SysVAD uninstalled.
  Assert-LouderMeKitRuntime 'before preinstall physical gain A/B'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before preinstall physical gain A/B'
  $physicalGainEvidence = @(Invoke-Bridge -BridgeArgs @(
    '--probe-direct-gain', '--output-id', $PhysicalEndpointId,
    '--confirm-experimental') -Label 'direct-physical-gain-before-driver')
  $acceptedGainLines = @($physicalGainEvidence | Where-Object {
    "$_" -match '^DIRECT_GAIN_AB: .* status=PHYSICAL_LOOPBACK_NATIVE_GAIN_AB_PASS$'
  })
  if ($acceptedGainLines.Count -ne 1) {
    throw 'Physical output native DSP 100/150 comparison did not supply one accepted WASAPI loopback amplitude ratio; driver installation forbidden.'
  }
  Assert-LouderMeKitRuntime 'after preinstall physical gain A/B'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'after preinstall physical gain A/B'
  $defaultAfterDirectGain = Get-LouderMeDefaultRenderFingerprint -BridgeDll $BridgeDll
  Assert-LouderMeDefaultRenderUnchanged -Expected $defaultBefore -Actual $defaultAfterDirectGain -Phase 'preinstall physical gain A/B'
  Write-Host 'Preinstall DSP+physical WASAPI gain A/B passed. Does NOT prove virtual-driver PCM or acoustic SPL.'
  Assert-LouderMeKitRuntime 'immediately before driver install'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'immediately before driver install'
  # Recheck the catalog membership and selected certificate at the
  # privileged boundary, not only before independent audio preflight.
  [void](Assert-LouderMeSignedLabCatalog -PackageDir $package -UnsignedSource $unsignedSource -SignToolExe $SignToolExe -SignerThumbprint $SignerThumbprint)
  # Recheck immediately before the only privileged creation operation.
  if ((Get-LabDevices).Count -ne 0) {
    throw 'LAB device appeared before install; no ownership established, refusing PnP operation.'
  }
  Write-Host "Installing LAB root device '$hardwareId' in disposable VM only."
  # WDK tools can echo private generated PnP instance IDs in stdout/stderr.
  # Keep only exit status; never upload their raw text to shared Actions logs.
  $installAttempted = $true
  $install = Invoke-LouderMeLabFiniteProcess -Executable $DevconExe `
    -Arguments @('install', $inf, $hardwareId) -TimeoutMs 45000
  if ($install.ExitCode -ne 0) {
    throw 'Devcon root-device installation failed; inspect package signing / VM test policy.'
  }
  for ($tries = 0; $tries -lt 30; $tries++) {
    $newDevices = @(Get-LabDevices)
    if ($newDevices.Count -eq 1 -and $newDevices[0].Confirmed -and $newDevices[0].Healthy) {
      $createdInstance = $newDevices[0].InstanceId
      break
    }
    Start-Sleep -Seconds 1
  }
  if (-not $createdInstance) {
    throw 'Virtual LAB PnP device did not become healthy within 30 seconds.'
  }
  Write-Host 'Installed exactly one new virtual LAB instance (private Windows PnP ID withheld).'
  # Abort BEFORE opening capture/physical speaker if PnP auto-switched the
  # user's default render endpoint during driver installation.
  $defaultAfterInstall = Get-LouderMeDefaultRenderFingerprint -BridgeDll $BridgeDll
  Assert-LouderMeDefaultRenderUnchanged -Expected $defaultBefore -Actual $defaultAfterInstall -Phase 'driver installation'

  Assert-LouderMeKitRuntime 'before WASAPI endpoint discovery'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before WASAPI endpoint discovery'
  $list = @(Invoke-Bridge -BridgeArgs @('--list-devices') -Label 'list-devices')
  # Resolve the newly installed PnP instance, not a friendly name.
  $instanceHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData(
    [Text.Encoding]::UTF8.GetBytes($createdInstance.ToUpperInvariant()))).ToLowerInvariant()
  $ownedEndpoint = Invoke-LouderMeLabFiniteProcess -Executable 'dotnet' -Arguments @(
    $BridgeDll, '--resolve-owned-lab-endpoint', $instanceHash
  ) -TimeoutMs 15000 -MaximumCharacters 4096
  $virtualId = $ownedEndpoint.StdOut.Trim()
  if ($ownedEndpoint.ExitCode -ne 0 -or -not [string]::IsNullOrWhiteSpace($ownedEndpoint.StdErr) -or
      [string]::IsNullOrWhiteSpace($virtualId) -or $virtualId.Length -gt 1024 -or
      $virtualId -match '[\r\n]' -or $virtualId -ceq $PhysicalEndpointId) {
    throw 'Exact newly installed PnP instance did not resolve to one distinct active render endpoint.'
  }
  $listed = @($list | ForEach-Object {
    if ($_ -match '^\[.+\] (?<deviceid>.+)$') { $Matches.deviceid.Trim() }
  })
  if (@($listed | Where-Object { $_ -ceq $virtualId }).Count -ne 1 -or
      @($listed | Where-Object { $_ -ceq $PhysicalEndpointId }).Count -ne 1) {
    throw 'Exact selected endpoint identities were not listed once by WASAPI.'
  }
  Write-Host 'Exact owned LAB PnP-to-render identity resolved (private IDs withheld).'
  Assert-LouderMeKitRuntime 'before virtual tone'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before virtual tone'
  [void](Invoke-Bridge -BridgeArgs @('--probe-virtual', '--source-id',
    $virtualId, '--confirm-experimental') -Label 'virtual-440hz')
  # The self-tone probe cannot prove PCM from a separate process. Isolate
  # that exact causal boundary BEFORE native DSP or physical playback.
  Assert-LouderMeKitRuntime 'before independent virtual PCM'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before independent virtual PCM'
  $isolatedVirtualProof = Join-Path $PSScriptRoot 'probe_independent_virtual_pcm.ps1'
  Require-File $isolatedVirtualProof
  Invoke-LouderMeLabProbeScript -ScriptPath $isolatedVirtualProof -TimeoutMs 120000 -Arguments @(
    '-BridgeDll', $BridgeDll, '-IndependentToneDll', $IndependentToneDll,
    '-VirtualEndpointId', $virtualId, '-LabConsent', $LabConsent,
    '-EvidenceDir', $evidence, '-SessionId', $sessionId
  )
  if (-not (Test-Path -LiteralPath (Join-Path $evidence 'independent-virtual-source-proof.json') -PathType Leaf)) {
    throw 'Independent Windows app PCM did not reach virtual loopback; physical/DSP tests forbidden.'
  }
  Assert-LouderMeKitRuntime 'after independent virtual PCM'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'after independent virtual PCM'
  Assert-LouderMeKitRuntime 'before physical tone'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before physical tone'
  [void](Invoke-Bridge -BridgeArgs @('--probe-route', '--source-id',
    $virtualId, '--output-id', $PhysicalEndpointId, '--boost', '150',
    '--confirm-experimental') -Label 'physical-route-440hz')
  # Exact same installed driver/endpoint is now exercised by a separate
  # Windows process sending PCM; the bridge creates no stimulus at all.
  $separateProbe = Join-Path $PSScriptRoot 'probe_independent_app_route.ps1'
  Require-File $separateProbe
  # Never accept a stale PASS left behind by an earlier unsuccessful VM
  # run. The user must provide a new evidence directory each run.
  foreach ($percent in @(100, 150)) {
    if (Test-Path (Join-Path $evidence "independent-source-result-$percent.json")) {
      throw "Stale independent source evidence for $percent% exists; choose a fresh evidence directory."
    }
  }
  # A separate opt-in operator phase exercises a real OS-selected default
  # source, never an automated default mutation. Only Console/Multimedia
  # may change; the communication role remains exactly the original.
  if ($DefaultRouteConsent) {
    Assert-LouderMeKitRuntime 'before manual default route selection'
    Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before manual default route selection'
    Assert-LouderMeRenderRoles -Expected $originalRoles -Actual (Get-LouderMeRenderRoles -BridgeDll $BridgeDll)
    $virtualHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData(
      [Text.Encoding]::UTF8.GetBytes($virtualId))).ToLowerInvariant()
    $approvedDefaultRoles = New-LouderMeApprovedDefaultRoles -Original $originalRoles -VirtualHash $virtualHash
    $operatorRoutePending = $true
    Wait-LouderMeOperatorRenderRoles -BridgeDll $BridgeDll -Expected $approvedDefaultRoles `
      -Instruction 'Inside this disposable VM only: manually select LouderMe Virtual Render as default playback (Console/Multimedia). Leave default communications unchanged; remember original playback roles. 90-second window; no automatic switch.'
    Assert-LouderMeKitRuntime 'after manual default route selection'
    Assert-LouderMeRenderRoles -Expected $approvedDefaultRoles -Actual (Get-LouderMeRenderRoles -BridgeDll $BridgeDll)
    $defaultRouteArgs = @('-ExpectedDefaultRoles', $approvedDefaultRoles)
  }
  # Give the complete subprobe a parent deadline in addition to each
  # bridge/source deadline. A hung nested probe must reach outer PnP cleanup.
  function Invoke-IndependentPhysicalProbe {
    param([ValidateSet(100,150)][int]$BoostPercent,
          [switch]$ExpectNoSource,
          [ValidateSet('before','after')][string]$ControlPhase = 'before',
          [ValidateSet('none','target-dry','target-cut','control-dry','control-cut','target-repeat')][string]$EqPhase = 'none')
    $probeArgs = @('-BridgeDll', $BridgeDll, '-IndependentToneDll', $IndependentToneDll,
      '-VirtualEndpointId', $virtualId, '-PhysicalEndpointId', $PhysicalEndpointId,
      '-LabConsent', $LabConsent, '-EvidenceDir', $evidence, '-SessionId', $sessionId,
      '-BoostPercent', [string]$BoostPercent)
    if ($ExpectNoSource) { $probeArgs += @('-ExpectNoSource','-ControlPhase',$ControlPhase) }
    if ($EqPhase -ne 'none') { $probeArgs += @('-EqBandHz',[string]$IndependentEqBandHz,'-EqPhase',$EqPhase) }
    $probeArgs += $defaultRouteArgs
    Invoke-LouderMeLabProbeScript -ScriptPath $separateProbe -Arguments $probeArgs -TimeoutMs 45000
  }
  # Real no-stimulus negative proof must pass BEFORE either renderer runs.
  Assert-LouderMeKitRuntime 'before silence control'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before silence control'
  Invoke-IndependentPhysicalProbe -BoostPercent 100 -ExpectNoSource -ControlPhase before
  if (-not (Test-Path -LiteralPath (Join-Path $evidence 'no-source-control-before.json') -PathType Leaf)) {
    throw 'Silence baseline failed; external source gain measurement forbidden.'
  }
  foreach ($percent in @(100, 150)) {
    Assert-LouderMeKitRuntime "before independent app $percent-percent probe"
    Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase "before independent app $percent-percent probe"
    Invoke-IndependentPhysicalProbe -BoostPercent $percent
    if (-not (Test-Path -LiteralPath (Join-Path $evidence "independent-source-result-$percent.json") -PathType Leaf)) {
      throw "Independent APP PCM at $percent% did not reach the virtual→native DSP→physical monitor."
    }
  }
  Assert-LouderMeKitRuntime 'after both independent source probes'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'after both independent source probes'
  # Five genuinely independent source processes, on the same selected
  # endpoints, exercise native selective EQ rather than another gain ratio.
  if ($IndependentEqBandHz) {
    foreach ($phase in @('target-dry','target-cut','control-dry','control-cut','target-repeat')) {
      Assert-LouderMeKitRuntime "before independent EQ $phase"
      Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase "before independent EQ $phase"
      Invoke-IndependentPhysicalProbe -BoostPercent 100 -EqPhase $phase
      $name = "independent-eq-$IndependentEqBandHz-$phase.json"
      Require-File (Join-Path $evidence $name)
      $eqNames += $name
    }
  }
  # The SAME real virtual and physical devices must reject silence again
  # after the sources exit, or 440Hz contamination makes the ratio suspect.
  Assert-LouderMeKitRuntime 'before final silence control'
  Invoke-IndependentPhysicalProbe -BoostPercent 100 -ExpectNoSource -ControlPhase after
  if (-not (Test-Path -LiteralPath (Join-Path $evidence 'no-source-control-after.json') -PathType Leaf)) {
    throw 'Post-source silence control failed; previous signal may be lingering.'
  }
  $validator = Join-Path $PSScriptRoot 'IndependentGainCheck.ps1'
  Require-File $validator
  . $validator
  # Real measured source evidence must pass the same data guard exercised in
  # native CI adversarial fixtures. Only accepted comparisons can leave a PASS.
  Assert-LouderMeKitRuntime 'after final silence control'
  Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'after final silence control'
  if ($DefaultRouteConsent) {
    $measurementDigests = Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names @(Get-LouderMeDefaultRouteEvidenceNames)
  }
  $ratio = Test-LouderMeIndependentGain -EvidenceDir $evidence -ExpectedSessionId $sessionId -RequireVirtualProof -ExpectedDefaultRoles $approvedDefaultRoles
  if ($DefaultRouteConsent) {
    Assert-LouderMeLabEvidenceDigests -Expected $measurementDigests -Actual (Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names @(Get-LouderMeDefaultRouteEvidenceNames))
  }
  if ($IndependentEqBandHz) {
    $eqNames += @('no-source-control-before.json','no-source-control-after.json','independent-source-result-100.json','independent-source-result-150.json')
    $eqDigests = Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names $eqNames
    $eqRecords = @{}
    foreach ($phase in @('target-dry','target-cut','control-dry','control-cut','target-repeat')) {
      $eqRecords[$phase] = Get-Content -LiteralPath (Join-Path $evidence "independent-eq-$IndependentEqBandHz-$phase.json") -Raw | ConvertFrom-Json
    }
    $reference = Get-Content -LiteralPath (Join-Path $evidence 'independent-source-result-100.json') -Raw | ConvertFrom-Json
    $eqProof = Test-LouderMeIndependentEq -Records $eqRecords -Band $IndependentEqBandHz -GainReference $reference -Session $sessionId -ExpectedDefaultRoles $approvedDefaultRoles
    Assert-LouderMeLabEvidenceDigests -Expected $eqDigests -Actual (Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names $eqNames)
  }
  Write-LouderMeLabTextOnce -Path (Join-Path $evidence 'independent-app-boost-ratio.txt') -Content ($ratio.ToString('F3', [Globalization.CultureInfo]::InvariantCulture) + [Environment]::NewLine)
  if ($operatorRoutePending) {
    Assert-LouderMeRenderRoles -Expected $approvedDefaultRoles -Actual (Get-LouderMeRenderRoles -BridgeDll $BridgeDll)
    Wait-LouderMeOperatorRenderRoles -BridgeDll $BridgeDll -Expected $originalRoles `
      -Instruction 'All test audio stopped. Manually restore the original Console/Multimedia/Communications defaults in this disposable VM. 90-second window; no automatic switch.'
    Assert-LouderMeKitRuntime 'after manual default restoration'
    $restoredDefaultRoles = Get-LouderMeRenderRoles -BridgeDll $BridgeDll
    Assert-LouderMeRenderRoles -Expected $originalRoles -Actual $restoredDefaultRoles
    $operatorRoutePending = $false
    Write-LouderMeLabTextOnce -Path (Join-Path $evidence 'operator-default-route-restored.txt') -Content ("MANUAL_DEFAULT_ROUTE_RESTORED=PASS" + [Environment]::NewLine)
  }
  # Even after a successful measurement, a Windows audio policy change by
  # another component invalidates the claim that this LAB never displaced
  # the pre-existing multimedia playback device.
  $defaultAfterProbe = Get-LouderMeDefaultRenderFingerprint -BridgeDll $BridgeDll
  Assert-LouderMeDefaultRenderUnchanged -Expected $defaultBefore -Actual $defaultAfterProbe -Phase 'completed audio probes'
} finally {
  # If any test failed after requesting a manual transition, allow only a
  # bounded operator restoration. Failure must NOT suppress owned PnP cleanup.
  if ($operatorRoutePending) {
    try {
      Assert-LouderMeKitRuntime 'before failed-session manual default restoration'
      Wait-LouderMeOperatorRenderRoles -BridgeDll $BridgeDll -Expected $originalRoles `
        -Instruction 'LAB failed and audio stopped. Restore original playback roles now, or revert the VM snapshot after owned-device cleanup.'
      Assert-LouderMeRenderRoles -Expected $originalRoles -Actual (Get-LouderMeRenderRoles -BridgeDll $BridgeDll)
    } catch { $cleanupFailure = 'Manual default restoration unconfirmed; restore VM snapshot.' }
  }
  # A device seen in a failed/partial install is not automatically ours.
  # Only a confirmed exact instance may be removed; otherwise restore the
  # required disposable VM snapshot, never guess from a root-ID wildcard.
  $allLabDevices = @(Get-LabDevices)
  $plan = Get-LouderMeLabCleanupPlan -InstallAttempted $installAttempted `
    -ConfirmedInstance $createdInstance -ObservedIds @($allLabDevices | ForEach-Object { $_.InstanceId })
  if ($plan.Failure) { $cleanupFailure = $plan.Failure }
  $toRemove = @($allLabDevices | Where-Object { $_.InstanceId -ceq $createdInstance -and $_.Confirmed -and $plan.RemoveConfirmed })
  if ($plan.RemoveConfirmed -and $toRemove.Count -ne 1) {
    $cleanupFailure = 'Owned PnP properties changed; no guessed removal. Restore VM snapshot.'
    $toRemove = @()
  }
  foreach ($device in $toRemove) {
    $id = $device.InstanceId
    Write-Warning 'Removing only LouderME LAB-owned device instance (private ID withheld).'
    # pnputil prints the private instance ID by default. Suppress native
    # output while preserving exit-code based rollback acceptance.
    try {
      $remove = Invoke-LouderMeLabFiniteProcess -Executable 'pnputil.exe' `
        -Arguments @('/remove-device', $id) -TimeoutMs 30000
      if ($remove.ExitCode -ne 0) {
        $cleanupFailure = 'PnPUtil failed to remove owned LAB device; restore VM snapshot.'
      }
    } catch {
      $cleanupFailure = 'PnPUtil cleanup exceeded bounded execution or could not run; restore VM snapshot.'
    }

  }
  Start-Sleep -Seconds 1
  if ((Get-LabDevices).Count -ne 0) {
    $cleanupFailure = 'LAB device still present after cleanup; revert VM snapshot immediately.'
  }
  # Device removal can also change the Windows default. Never report
  # cleanup SUCCESS without checking it again. Do NOT set defaults here:
  # changing the user's device behind their back is unacceptable.
  try {
    # Remove the owned device first; never execute a changed bridge just
    # to obtain a default-endpoint cleanup receipt.
    Assert-LouderMeKitRuntime 'before cleanup endpoint query'
    Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'before cleanup endpoint query'
    $defaultAfterCleanup = Get-LouderMeDefaultRenderFingerprint -BridgeDll $BridgeDll
    Assert-LouderMeDefaultRenderUnchanged -Expected $defaultBefore -Actual $defaultAfterCleanup -Phase 'driver cleanup'
    if ($DefaultRouteConsent) {
      $afterCleanupRoles = Get-LouderMeRenderRoles -BridgeDll $BridgeDll
      Assert-LouderMeRenderRoles -Expected $originalRoles -Actual $afterCleanupRoles
    }
    Write-LouderMeLabTextOnce -Path (Join-Path $evidence 'default-render-identity-after-cleanup.txt') -Content ("DEFAULT_RENDER_UNCHANGED=PASS" + [Environment]::NewLine + "SHA256=$defaultAfterCleanup" + [Environment]::NewLine)
  } catch {
    $cleanupFailure = "Windows default playback was changed or cannot be verified after cleanup: $($_.Exception.Message). Restore VM snapshot."
  }
  # Even a PASS from the DSP/gain verifier is invalid if any shipped test
  # input was replaced before teardown. Check after cleaning the device so
  # this integrity failure never leaves a kernel instance installed.
  try {
    Assert-LouderMeKitRuntime 'after driver cleanup'
    Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase 'after driver cleanup'
    Write-LouderMeLabTextOnce -Path (Join-Path $evidence 'lab-input-integrity-after-cleanup.txt') -Content ('INPUTS_UNCHANGED=PASS' + [Environment]::NewLine)
    Write-LouderMeLabTextOnce -Path (Join-Path $evidence 'kit-provenance-after-cleanup.txt') -Content ('KIT_RUNTIME_PROVENANCE=PASS' + [Environment]::NewLine)
  } catch {
    $cleanupFailure = 'A critical lab binary changed or became unobservable during session; restore VM snapshot.'
  }
  if ($cleanupFailure) { throw $cleanupFailure }
  Write-Host 'LAB cleanup verified; original default playback fingerprint retained. Restore VM snapshot.'
}
# A successful measurement is not a successful complete lab session until
# the exact owned device cleanup and input/default checks have also passed.
if ($DefaultRouteConsent) {
  # Do not bless measurements replaced during manual restore or PnP cleanup.
  Assert-LouderMeLabEvidenceDigests -Expected $measurementDigests -Actual (Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names @(Get-LouderMeDefaultRouteEvidenceNames))
  $receipt = New-LouderMeDefaultRouteReceipt -SessionId $sessionId -Original $originalRoles `
    -Approved $approvedDefaultRoles -Restored $restoredDefaultRoles -AfterCleanup $afterCleanupRoles `
    -VirtualHash $virtualHash -KitSha256 $KitSha256 -KitSourceSha $KitSourceSha -KitRunId $KitRunId -GainRatio $ratio
  $receipt.schema_version = 2
  $receipt.evidence_sha256 = Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names @(Get-LouderMeDefaultRouteEvidenceNames -IncludeCleanup)
  # Check the complete receipt, replay the numeric gate, and confirm the
  # original measurement snapshot again before the single-use PASS record.
  [void](Test-LouderMeDefaultRouteBundle -EvidenceDir $evidence -Receipt $receipt -ExpectedSessionId $sessionId `
    -ExpectedKitSha256 $KitSha256 -ExpectedKitSourceSha $KitSourceSha -ExpectedKitRunId $KitRunId)
  Assert-LouderMeLabEvidenceDigests -Expected $measurementDigests -Actual (Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names @(Get-LouderMeDefaultRouteEvidenceNames))
  Write-LouderMeLabJsonOnce -Path (Join-Path $evidence 'default-route-session-proof.json') -Record $receipt
  Write-Host 'LAB_DEFAULT_SELECTED_MULTIMEDIA_SOURCE_100_150_GAIN=PASS; synthetic external Windows process, manual original roles restored; NOT universal third-party apps, EQ, or acoustic SPL.'
}

if ($IndependentEqBandHz) {
  # Commit EQ evidence only after owned-device cleanup and original route
  # restoration. No existing physical gain receipt is silently upgraded.
  Assert-LouderMeLabEvidenceDigests -Expected $eqDigests -Actual (Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names $eqNames)
  $eqProof['kit_sha256'] = $KitSha256
  $eqProof['kit_source_sha'] = $KitSourceSha
  $eqProof['kit_run_id'] = $KitRunId
  $eqProof['evidence_sha256'] = Get-LouderMeLabEvidenceDigests -EvidenceDir $evidence -Names ($eqNames + @('default-render-identity-after-cleanup.txt','lab-input-integrity-after-cleanup.txt','kit-provenance-after-cleanup.txt'))
  Write-LouderMeLabJsonOnce -Path (Join-Path $evidence "independent-eq-$IndependentEqBandHz-proof.json") -Record $eqProof
  Write-Host "LAB_ROUTE_INDEPENDENT_APP_SELECTIVE_EQ=PASS bandHz=$IndependentEqBandHz; physical WASAPI loopback, NOT acoustic SPL."
}

Write-Host (("LAB_ROUTE_INDEPENDENT_APP_100_150_GAIN=PASS ratio={0:F3}; " +
  "NOT consumer sound, physical SPL or general app compatibility.") -f $ratio)

