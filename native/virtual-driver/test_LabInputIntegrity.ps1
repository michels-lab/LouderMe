#requires -Version 7.0
# Device-free adversarial tests; never launch Devcon, WASAPI, PnP or driver.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'LabInputIntegrity.ps1')

$root = Join-Path ([IO.Path]::GetTempPath()) "LouderMe-LabIntegrity-$([guid]::NewGuid().ToString('D'))"
[void][IO.Directory]::CreateDirectory($root)
function Assert-Fails([string]$Label, [scriptblock]$Action) {
  $rejected = $false
  try { & $Action | Out-Null } catch { $rejected = $true }
  if (-not $rejected) { throw "Lab input identity guard incorrectly accepted: $Label" }
}
try {
  $inputs = [ordered]@{}
  foreach ($label in @('INF','CAT','SYS','BRIDGE','NATIVE_DSP','INDEPENDENT_TONE','DEVCON')) {
    $file = Join-Path $root "$label.bin"
    $bytes = [Text.Encoding]::UTF8.GetBytes("LouderMe lab artifact role=$label; synthetic bytes only.")
    [IO.File]::WriteAllBytes($file, $bytes)
    $inputs[$label] = $file
  }
  $frozen = New-LouderMeLabInputSnapshot -Files $inputs
  Assert-LouderMeLabInputsUnchanged -Snapshot $frozen -Phase 'baseline'
  $metadata = @(Get-LouderMeLabInputMetadata -Snapshot $frozen)
  if ($metadata.Count -ne 7) { throw 'Seven independent input hashes required.' }
  foreach ($label in $inputs.Keys) {
    if (@($metadata | Where-Object { $_ -match "^INPUT_$($label)_SHA256=[a-f0-9]{64}$" }).Count -ne 1) {
      throw "Missing stable fingerprint for $label."
    }
  }
  if (($metadata -join [Environment]::NewLine).Contains($root) -or
      ($metadata -join [Environment]::NewLine).Contains('LouderMe lab artifact')) {
    throw 'Private local file paths or contents escaped into lab metadata.'
  }

  $original = [IO.File]::ReadAllBytes($inputs['BRIDGE'])
  # A content swap of equal length MUST be rejected. File size checks alone
  # do not bind the actual code that ran.
  $changed = [byte[]]$original.Clone()
  $changed[5] = $changed[5] -bxor 1
  [IO.File]::WriteAllBytes($inputs['BRIDGE'], $changed)
  Assert-Fails 'same-size bridge executable replacement' {
    Assert-LouderMeLabInputsUnchanged -Snapshot $frozen -Phase 'after tone'
  }
  [IO.File]::WriteAllBytes($inputs['BRIDGE'], $original)
  Assert-LouderMeLabInputsUnchanged -Snapshot $frozen -Phase 'after restoration'

  $oldNative = [IO.File]::ReadAllBytes($inputs['NATIVE_DSP'])
  [IO.File]::WriteAllBytes($inputs['NATIVE_DSP'], [Text.Encoding]::UTF8.GetBytes('short'))
  Assert-Fails 'native C++ DSP shortened after probe' {
    Assert-LouderMeLabInputsUnchanged -Snapshot $frozen -Phase 'after source'
  }
  [IO.File]::WriteAllBytes($inputs['NATIVE_DSP'], $oldNative)

  $oldDriver = [IO.File]::ReadAllBytes($inputs['SYS'])
  [IO.File]::Delete($inputs['SYS'])
  Assert-Fails 'kernel driver removed after signature check' {
    Assert-LouderMeLabInputsUnchanged -Snapshot $frozen -Phase 'after PnP cleanup'
  }
  [IO.File]::WriteAllBytes($inputs['SYS'], $oldDriver)
  Assert-LouderMeLabInputsUnchanged -Snapshot $frozen -Phase 'after cleanup'

  $badInputs = [ordered]@{}
  foreach ($label in $inputs.Keys) { $badInputs[$label] = $inputs[$label] }
  $badInputs['INDEPENDENT_TONE'] = $inputs['BRIDGE']
  Assert-Fails 'separate Windows app and bridge point to one executable' {
    New-LouderMeLabInputSnapshot -Files $badInputs
  }
  $badInputs.Remove('INDEPENDENT_TONE')
  Assert-Fails 'missing independent application input' {
    New-LouderMeLabInputSnapshot -Files $badInputs
  }
  $badInputs['INDEPENDENT_TONE'] = $inputs['INDEPENDENT_TONE']
  $badInputs['UNEXPECTED'] = $inputs['DEVCON']
  Assert-Fails 'unexpected eight-input alias bypass' {
    New-LouderMeLabInputSnapshot -Files $badInputs
  }

  [IO.File]::WriteAllBytes($inputs['CAT'], [byte[]]::new(0))
  Assert-Fails 'empty signed catalog input' {
    New-LouderMeLabInputSnapshot -Files $inputs
  }

  # Inspect real VM caller integration without executing privileged audio.
  $runner = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'run_disposable_lab.ps1') -Raw
  foreach ($marker in @(
    'New-LouderMeLabInputSnapshot',
    'Get-LouderMeLabInputMetadata',
    'before first driver operation',
    'before preinstall physical gain A/B',
    'after preinstall physical gain A/B',
    'immediately before driver install',
    'before WASAPI endpoint discovery',
    'before virtual tone',
    'before independent virtual PCM',
    'after independent virtual PCM',
    'before physical tone',
    'before silence control',
    'before independent app $percent-percent probe',
    'after both independent source probes',
    'after final silence control',
    'after driver cleanup',
    'INPUTS_UNCHANGED=PASS'
  )) {
    if (-not $runner.Contains($marker)) {
      throw "Real disposable VM runner missing mandatory fingerprint check: $marker"
    }
  }
  # Hardware-free source contract: an independent app must prove virtual
  # loopback PCM *before* the bridge can begin physical DSP routing.
  $virtualStep = $runner.IndexOf('probe_independent_virtual_pcm.ps1')
  $physicalStep = $runner.IndexOf('Assert-LouderMeLabInputsUnchanged -Snapshot $inputSnapshot -Phase ''before physical tone''')
  $boundedVirtual = $runner.IndexOf('Invoke-LouderMeLabProbeScript -ScriptPath $isolatedVirtualProof -TimeoutMs 120000')
  $virtualReceipt = $runner.IndexOf("independent-virtual-source-proof.json")
  $guard = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'LabProcessGuard.ps1') -Raw
  if ($virtualStep -lt 0 -or $boundedVirtual -le $virtualStep -or
      $virtualReceipt -le $boundedVirtual -or $physicalStep -le $virtualReceipt -or
      -not $runner.Contains("-RequireVirtualProof") -or
      -not $guard.Contains('if ($result.ExitCode -ne 0 -or -not [string]::IsNullOrWhiteSpace($result.StdErr))') -or
      $runner.Contains('pwsh -NoProfile -File $isolatedVirtualProof')) {
    throw 'VM lab skipped independent-app PCM proof at the virtual endpoint before physical DSP.'
  }
  # A physical loopback proof must pass before privileged virtual-driver
  # setup. Device-free source contract: inspect ordering and fail-closed
  # evidence requirements, never instantiate an audio endpoint here.
  $gainProbe = $runner.IndexOf("'--probe-direct-gain'")
  $gainAcceptance = $runner.IndexOf('PHYSICAL_LOOPBACK_NATIVE_GAIN_AB_PASS')
  $installStep = $runner.IndexOf('Write-Host "Installing LAB root device')
  $defaultIntegrity = $runner.IndexOf("'preinstall physical gain A/B'")
  if ($gainProbe -lt 0 -or $gainAcceptance -lt $gainProbe -or
      $installStep -lt $gainAcceptance -or $defaultIntegrity -lt $gainProbe -or
      $defaultIntegrity -gt $installStep -or
      -not $runner.Contains('if ($acceptedGainLines.Count -ne 1)') -or
      -not $runner.Contains("'direct-physical-gain-before-driver' { 40000 }")) {
    throw 'VM driver lab failed to require accepted direct C++ DSP physical WASAPI A/B before Devcon installation.'
  }
  if ($runner.Contains('--probe-direct-gain --auto-reconnect') -or
      $runner.Contains('SetDefaultEndpoint')) {
    throw 'Driver lab cannot auto-retry direct tone or silently change Windows defaults.'
  }
  if ($runner.Contains('LAB instance: $createdInstance') -or
      $runner.Contains('device instance: $id') -or
      $runner.Contains('LAB device $id') -or
      -not $runner.Contains('Invoke-LouderMeLabFiniteProcess -Executable $DevconExe') -or
      -not $runner.Contains("Invoke-LouderMeLabFiniteProcess -Executable 'pnputil.exe'") -or
      $runner.Contains('& $DevconExe install $inf $hardwareId') -or
      $runner.Contains('& pnputil /remove-device "$id"')) {
    throw 'Private PnP instance IDs may escape through script or native driver installer output.'
  }
  # The full kit must be verified before the first executable query, and
  # at every phase where the legacy seven-input snapshot is checked.
  $firstKit = $runner.IndexOf("Assert-LouderMeKitRuntime 'initial provenance preflight'")
  $firstBridge = $runner.IndexOf('$defaultBefore = Get-LouderMeDefaultRenderFingerprint')
  if ($firstKit -lt 0 -or $firstBridge -le $firstKit) {
    throw 'Runtime kit trust boundary is missing before first bridge execution.'
  }
  $checks = [regex]::Matches($runner, '(?m)^[ \t]*Assert-LouderMeLabInputsUnchanged -Snapshot \$inputSnapshot -Phase (?<phase>[^\r\n]+)\r?$')
  if ($checks.Count -lt 14) {
    throw 'Expected all existing lab input phase checks; missing or unreadable source.'
  }
  foreach ($match in $checks) {
    $phase = $match.Groups['phase'].Value
    $prefix = $runner.Substring(0, $match.Index).TrimEnd()
    if (-not $prefix.EndsWith("Assert-LouderMeKitRuntime $phase")) {
      throw 'A legacy input snapshot check lacks full kit provenance immediately before it.'
    }
  }
  $cleanupRemove = $runner.IndexOf("Invoke-LouderMeLabFiniteProcess -Executable 'pnputil.exe'")
  $cleanupKit = $runner.IndexOf("Assert-LouderMeKitRuntime 'before cleanup endpoint query'")
  $cleanupBridge = $runner.IndexOf('$defaultAfterCleanup = Get-LouderMeDefaultRenderFingerprint')
  if ($cleanupRemove -lt 0 -or $cleanupKit -le $cleanupRemove -or $cleanupBridge -le $cleanupKit) {
    throw 'Owned driver removal must precede provenance recheck, which must precede bridge execution.'
  }
  foreach ($required in @('--verify-runtime', '--expected-kit-sha256', '--runner-dir',
                          'VM_KIT_RUNTIME_PROVENANCE_PASS', 'kit-provenance-after-cleanup.txt',
                          'KIT_SOURCE_SHA=', 'KIT_ACTIONS_RUN_ID=')) {
    if (-not $runner.Contains($required)) { throw "Missing VM kit provenance contract: $required" }
  }
  Write-Host 'PASS: seven lab inputs pinned; same-size tamper, deleted driver, missing/alias/empty files rejected; every real VM phase and cleanup gated (no devices).'
  Write-Host 'PASS: full approved kit provenance required before bridge execution and every legacy integrity phase (source contract, no devices).'
} finally {
  Remove-Item -LiteralPath $root -Recurse -Force -ErrorAction SilentlyContinue
}


# DevCon may generate ROOT\MEDIA\0000 although the hardware ID is
# Root\LouderMe_VirtualRender_Lab. Match properties, not instance prefixes.
$hw = 'Root\LouderMe_VirtualRender_Lab'
$svc = 'louderme_virtualrender_lab'
$owned = [pscustomobject]@{PNPDeviceID='ROOT\MEDIA\0000';HardwareID=@($hw);Service=$svc;Present=$true;ConfigManagerErrorCode=0;Status='OK'}
$foreign = [pscustomobject]@{PNPDeviceID='ROOT\MEDIA\0001';HardwareID=@('ROOT\OTHER');Service='other';Present=$true;ConfigManagerErrorCode=0;Status='OK'}
$candidates = @(Select-LouderMeLabDevices -Devices @($owned,$foreign) -HardwareId $hw -Service $svc)
if ($candidates.Count -ne 1 -or -not $candidates[0].Confirmed -or -not $candidates[0].Healthy -or
    $candidates[0].InstanceId -cne $owned.PNPDeviceID) { throw 'Class-generated root instance misclassified.' }
foreach ($change in @('Service','HardwareID','PNPDeviceID')) {
  $bad = $owned.PSObject.Copy()
  if ($change -eq 'Service') { $bad.Service = 'other' }
  elseif ($change -eq 'HardwareID') { $bad.HardwareID = @('ROOT\OTHER') }
  else { $bad.PNPDeviceID = 'USB\OTHER\0000' }
  $result = @(Select-LouderMeLabDevices -Devices @($bad) -HardwareId $hw -Service $svc)
  if ($result.Count -ne 1 -or $result[0].Confirmed) { throw "Unsafe partial PnP match accepted: $change" }
}
$unhealthy = $owned.PSObject.Copy()
$unhealthy.ConfigManagerErrorCode = 10
$result = @(Select-LouderMeLabDevices -Devices @($unhealthy) -HardwareId $hw -Service $svc)
if ($result[0].Healthy) { throw 'Unhealthy installed driver accepted.' }
Write-Host 'PASS: class-generated instance, hardware/service match, partial-conflict and unhealthy PnP fixtures (no devices).'


$replaced = [pscustomobject]@{
  PNPDeviceID=$owned.PNPDeviceID; HardwareID=@('ROOT\OTHER'); Service='other';
  Present=$true; ConfigManagerErrorCode=0; Status='OK'
}
$result = @(Select-LouderMeLabDevices -Devices @($replaced) -HardwareId $hw -Service $svc -PreviouslyConfirmedInstance $owned.PNPDeviceID)
if ($result.Count -ne 1 -or $result[0].Confirmed) { throw 'Previously owned instance vanished from conflict set after property replacement.' }
$duplicateRejected = $false
try { [void](Select-LouderMeLabDevices -Devices @($owned,$owned) -HardwareId $hw -Service $svc) }
catch { $duplicateRejected = $true }
if (-not $duplicateRejected) { throw 'Duplicate PnP instance accepted.' }
Write-Host 'PASS: formerly owned instance remains in conflict set after replacement; duplicate instance rejected.'
