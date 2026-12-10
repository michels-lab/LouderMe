#requires -Version 7.0
<#
Pure, fail-closed numeric proof validator for independent Windows app
WASAPI physical-loopback measurements. This module NEVER installs a driver,
opens a device, changes system volume, or claims acoustic SPL.
#>
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'VirtualSourceSilenceCheck.ps1')
. (Join-Path $PSScriptRoot 'PositiveSourceCheck.ps1')

function Test-LouderMeIndependentGain {
  [CmdletBinding()]
  param(
    [Parameter(Mandatory)][string]$EvidenceDir,
    [Parameter(Mandatory)][string]$ExpectedSessionId,
    [switch]$RequireVirtualProof,
    [AllowEmptyString()][string]$ExpectedDefaultRoles = ''
  )
  $parsedSession = [guid]::Empty
  if (-not [guid]::TryParse($ExpectedSessionId, [ref]$parsedSession) -or
      $parsedSession -eq [guid]::Empty) {
    throw 'A valid nonempty physical LAB session GUID is mandatory.'
  }
  $session = $parsedSession.ToString('D')
  $paths = @(
    'no-source-control-before.json',
    'independent-source-result-100.json',
    'independent-source-result-150.json',
    'no-source-control-after.json'
  )
  $identityFields = @(
    'virtual_endpoint_sha256', 'physical_endpoint_sha256',
    'bridge_binary_sha256', 'source_binary_sha256'
  )
  $records = @{}
  $expectedIdentity = $null
  foreach ($name in $paths) {
    $path = Join-Path $EvidenceDir $name
    if (-not (Test-Path -LiteralPath $path -PathType Leaf)) {
      throw "Missing session-bound Windows audio LAB evidence: $name"
    }
    $record = Get-Content -LiteralPath $path -Raw -ErrorAction Stop |
      ConvertFrom-Json -ErrorAction Stop
    if ($null -eq $record -or $record.session_id -cne $session) {
      throw "Mixed, missing, or stale LAB session ID in $name"
    }
    $fingerprints = @{}
    foreach ($field in $identityFields) {
      $value = $record.$field
      if ($value -isnot [string] -or $value -cnotmatch '^[a-f0-9]{64}$') {
        throw "Missing or invalid redacted LAB binary/device fingerprint $field in $name"
      }
      $fingerprints[$field] = $value
      if ($null -ne $expectedIdentity -and
          $value -cne $expectedIdentity[$field]) {
        throw "LAB audio device/binary identity changed between phases: $field in $name"
      }
    }
    if ($null -eq $expectedIdentity) {
      $expectedIdentity = $fingerprints
      if ($fingerprints.virtual_endpoint_sha256 -ceq
          $fingerprints.physical_endpoint_sha256) {
        throw 'Physical proof must use distinct virtual/physical endpoints.'
      }
    }
    if ($ExpectedDefaultRoles) {
      $virtualHash = $fingerprints.virtual_endpoint_sha256
      $rolePattern = '\ADEFAULT_RENDER_ROLES console=' + $virtualHash +
        ' multimedia=' + $virtualHash + ' communications=[a-f0-9]{64}\z'
      if ($ExpectedDefaultRoles -cnotmatch $rolePattern -or
          $record.default_render_roles -isnot [string] -or
          $record.default_render_roles -cne $ExpectedDefaultRoles) {
        throw 'Default-route A/B/control used a different or missing approved role tuple.'
      }
      if ($name -like 'independent-source-result-*' -and
          ($record.source_selection -cne 'windows-default-multimedia' -or
           $record.default_source_sha256 -cne $virtualHash)) {
        throw 'Explicit selection or wrong default-source identity cannot satisfy default-route proof.'
      }
    } else {
      # Older explicit-route receipts lack this optional metadata.
      # Do not silently downgrade a default-route run to explicit proof.
      if ($record.PSObject.Properties['default_render_roles'] -or
          ($record.PSObject.Properties['source_selection'] -and
           $record.source_selection -cne 'explicit-virtual-endpoint')) {
        throw 'Default-selected evidence requires the independently approved default role tuple.'
      }
    }
    $records[$name] = $record
  }
  if ($RequireVirtualProof) {
    $virtualFile = Join-Path $EvidenceDir 'independent-virtual-source-proof.json'
    if (-not (Test-Path -LiteralPath $virtualFile -PathType Leaf)) {
      throw 'Required independent virtual PCM source proof is missing.'
    }
    $virtual = Get-Content -LiteralPath $virtualFile -Raw -ErrorAction Stop |
      ConvertFrom-Json -ErrorAction Stop
    if ($null -eq $virtual -or $virtual.status -cne 'PASS' -or
        $virtual.session_id -cne $session -or
        $virtual.stimulus -cne 'separate Windows process' -or
        $virtual.physical_output_verified -cne $false -or
        $virtual.global_windows_audio_verified -cne $false -or
        $virtual.acoustic_spl_verified -cne $false) {
      throw 'Invalid, cross-session or overclaimed virtual-only source proof.'
    }
    foreach ($field in @('virtual_endpoint_sha256', 'bridge_binary_sha256',
                         'source_binary_sha256')) {
      $value = $virtual.$field
      if ($value -isnot [string] -or $value -cnotmatch '^[a-f0-9]{64}$' -or
          $value -cne $expectedIdentity[$field]) {
        throw "Virtual-only source proof identity does not match the physical route: $field."
      }
    }
    foreach ($field in @('virtual_monitor_frames',
                         'virtual_matched440_amplitude', 'virtual_coherence',
                         'independent_source_frames', 'independent_source_channels')) {
      $value = $virtual.$field
      if ($null -eq $value -or $value -is [bool] -or
          $value -isnot [ValueType] -or
          -not [double]::IsFinite([double]$value)) {
        throw "Virtual-only source measurement is non-numeric or missing: $field."
      }
    }
    if ([double]$virtual.virtual_monitor_frames -lt 4000 -or
        [double]$virtual.virtual_monitor_frames % 1 -ne 0 -or
        [double]$virtual.independent_source_frames -lt 16000 -or
        [double]$virtual.independent_source_frames -gt 384000 -or
        [double]$virtual.independent_source_frames % 2 -ne 0 -or
        [double]$virtual.independent_source_channels % 1 -ne 0 -or
        [int]$virtual.independent_source_channels -notin @(1, 2, 6, 8) -or
        [double]$virtual.virtual_matched440_amplitude -lt 0.007 -or
        [double]$virtual.virtual_matched440_amplitude -gt 0.15 -or
        [double]$virtual.virtual_coherence -lt 0.50 -or
        [double]$virtual.virtual_coherence -gt 1.0) {
      throw 'Independent virtual-source PCM lacks complete and coherent 440 Hz evidence.'
    }
    Assert-LouderMeVirtualPcmMetrics -Record $virtual
    if ($virtual.virtual_monitor_frames -lt $virtual.independent_source_frames * 0.9 -or
        $virtual.virtual_monitor_frames -gt $virtual.independent_source_frames * 10) {
      throw 'Persisted virtual monitor duration does not match independent source.'
    }
    # One fixed 440-Hz tone on every channel cannot prove correct physical
    # speaker positions: a Windows 7.1 lane swap also preserves 440Hz.
    # For every non-mono source, require the EXTRA independent frequency-map
    # capture in the same VM session before accepting real physical A/B.
    $virtualChannels = [int]$virtual.independent_source_channels
    if ($virtualChannels -gt 1) {
      if ($virtual.speaker_map_verified -cne $true) {
        throw 'Multichannel virtual PCM proof lacks the separate speaker-position frequency measurement.'
      }
      foreach ($field in @('speaker_map_channels',
                           'speaker_map_min_own_amplitude',
                           'speaker_map_max_leakage_amplitude')) {
        $value = $virtual.$field
        if ($null -eq $value -or $value -is [bool] -or
            $value -isnot [ValueType] -or
            -not [double]::IsFinite([double]$value)) {
          throw "Multichannel virtual speaker-map metric invalid: $field."
        }
      }
      $mapChannels = [double]$virtual.speaker_map_channels
      $mapOwn = [double]$virtual.speaker_map_min_own_amplitude
      $mapLeak = [double]$virtual.speaker_map_max_leakage_amplitude
      if ($mapChannels % 1 -ne 0 -or
          $mapChannels -ne $virtualChannels -or
          $mapOwn -lt 0.004 -or $mapOwn -gt 0.15 -or
          $mapLeak -lt 0 -or $mapLeak -gt 0.30 * $mapOwn) {
        throw 'Virtual speaker-map source reports incorrect, missing or crossmixed channels.'
      }
    } elseif ($virtual.speaker_map_verified -cne $false) {
      throw 'Mono virtual source incorrectly claims or omits speaker-position verification.'
    }
    # A matching positive virtual tone can be stale or another background
    # 440-Hz stream. Require SAME endpoint/binaries and a real completed
    # receive-only listener with NO source, both before and after the tone.
    foreach ($controlPhase in @('before', 'after')) {
      $negativePath = Join-Path $EvidenceDir "virtual-no-source-$controlPhase.json"
      if (-not (Test-Path -LiteralPath $negativePath -PathType Leaf)) {
        throw "Missing $controlPhase virtual-only no-source control."
      }
      $negative = Get-Content -LiteralPath $negativePath -Raw -ErrorAction Stop |
        ConvertFrom-Json -ErrorAction Stop
      if ($null -eq $negative -or $negative.status -cne 'PASS' -or
          $negative.session_id -cne $session -or
          $negative.control_phase -cne $controlPhase -or
          $negative.control -cne 'negative: virtual WASAPI listener active, independent source absent' -or
          $negative.stimulus_launched -cne $false -or
          $negative.bridge_rejected_for_no_tone -cne $true -or
          $negative.physical_output_verified -cne $false -or
          $negative.global_windows_audio_verified -cne $false -or
          $negative.acoustic_spl_verified -cne $false) {
        throw "Invalid $controlPhase virtual-only no-source provenance."
      }
      foreach ($field in @('virtual_endpoint_sha256',
                           'bridge_binary_sha256', 'source_binary_sha256')) {
        $value = $negative.$field
        if ($value -isnot [string] -or $value -cnotmatch '^[a-f0-9]{64}$' -or
            $value -cne $expectedIdentity[$field]) {
          throw "Virtual $controlPhase negative source used a different device or binary: $field."
        }
      }
      foreach ($field in @('virtual_monitor_frames',
                           'virtual_matched440_amplitude', 'virtual_coherence')) {
        $value = $negative.$field
        if ($null -eq $value -or $value -is [bool] -or
            $value -isnot [ValueType] -or
            -not [double]::IsFinite([double]$value)) {
          throw "Invalid numeric $controlPhase virtual-only silence measurement: $field."
        }
      }
      if ([double]$negative.virtual_monitor_frames -lt 0 -or
          [double]$negative.virtual_monitor_frames -gt 10000000 -or
          [double]$negative.virtual_monitor_frames % 1 -ne 0 -or
          [double]$negative.virtual_matched440_amplitude -lt 0 -or
          [double]$negative.virtual_matched440_amplitude -gt 0.003 -or
          [double]$negative.virtual_coherence -lt 0 -or
          [double]$negative.virtual_coherence -gt 1.0001) {
        throw "Residual virtual 440 Hz contaminated $controlPhase control."
      }
      Assert-LouderMeVirtualPcmMetrics -Record $negative -Silence
    }
  }
  foreach ($phase in @('before', 'after')) {
    $record = $records["no-source-control-$phase.json"]
    if ($record.status -cne 'PASS' -or
        $record.control_phase -cne $phase -or
        $record.control -cne 'negative: virtual bridge capture active, independent source absent' -or
        $record.stimulus_launched -cne $false -or
        $record.bridge_failed_for_missing_tone -cne $true -or
        $record.general_third_party_audio_proven -cne $false -or
        $record.acoustic_spl_proven -cne $false) {
      throw "Missing valid $phase no-stimulus physical listener control."
    }
    foreach ($field in @('matched440_amplitude', 'physical_monitor_frames',
                         'physical_rms', 'physical_peak', 'physical_coherence', 'dropped_frames')) {
      $value = $record.$field
      if ($null -eq $value -or $value -is [bool] -or $value -isnot [ValueType] -or
          -not [double]::IsFinite([double]$value)) {
        throw "Non-numeric $phase no-source control: $field"
      }
    }
    if ([double]$record.matched440_amplitude -lt 0 -or
        [double]$record.matched440_amplitude -gt 0.003 -or
        [double]$record.physical_rms -lt 0 -or [double]$record.physical_rms -gt 0.003 -or
        [double]$record.physical_peak -lt [double]$record.physical_rms -or
        [double]$record.physical_peak -gt 0.012 -or
        [double]$record.physical_coherence -lt 0 -or [double]$record.physical_coherence -gt 1.0 -or
        [double]$record.matched440_amplitude -gt (2 * [double]$record.physical_peak + 0.00001) -or
        [double]$record.dropped_frames -ne 0 -or
        [double]$record.physical_monitor_frames -lt 1 -or
        [double]$record.physical_monitor_frames % 1 -ne 0) {
      throw "Invalid $phase no-source physical monitor evidence."
    }
    foreach ($field in @('virtual_processed_frames', 'physical_queued_frames',
                         'render_consumed_frames', 'render_starved_reads')) {
      $value = $record.$field
      if ($null -eq $value -or $value -is [bool] -or
          $value -isnot [ValueType] -or
          -not [double]::IsFinite([double]$value) -or
          ([double]$value % 1) -ne 0) {
        throw "Missing no-source callback/queue counter: $field at $phase."
      }
    }
    Assert-LouderMePhysicalTransport -Record $record -Silence
    if ([double]$record.virtual_processed_frames -ne 0 -or
        [double]$record.physical_queued_frames -ne 0 -or
        [double]$record.render_consumed_frames -ne 0 -or
        [double]$record.render_starved_reads -lt 0) {
      throw "Source-free $phase control was contaminated by application PCM."
    }
  }
  $m = @{}
  $physicalWindowFrames = $null
  $referenceSource = $null
  foreach ($boost in @(100, 150)) {
    $record = $records["independent-source-result-$boost.json"]
    if ($null -eq $record -or $record.status -cne 'PASS' -or
        $record.stimulus -cne 'separate Windows process' -or
        $record.general_third_party_audio_proven -cne $false -or
        $record.acoustic_spl_proven -cne $false) {
      throw "Incorrect or inflated proof scope at $boost percent boost."
    }
    if ($record.boost_percent -is [bool] -or
        $record.boost_percent -isnot [ValueType] -or
        [double]$record.boost_percent -ne [double]$boost) {
      throw "Invalid or swapped recorded boost value at $boost percent."
    }
    foreach ($field in @('physical_matched440_amplitude', 'physical_coherence', 'physical_rms', 'physical_peak')) {
      $value = $record.$field
      if ($null -eq $value -or $value -is [bool] -or
          $value -isnot [ValueType]) {
        throw "Non-numeric lab PCM measurement: $field"
      }
      $numeric = [double]$value
      if (-not [double]::IsFinite($numeric)) {
        throw "Nonfinite lab PCM measurement: $field"
      }
    }
    # The trusted positive-source parser also emits frame-level evidence.
    # Require it again here: a hand-edited JSON PASS without real capture
    # counters must never survive the final 100/150 gain acceptance.
    $pcmCounters = @{}
    foreach ($field in @('physical_monitor_frames', 'virtual_processed_frames',
                         'physical_queued_frames', 'render_consumed_frames',
                         'render_starved_reads', 'dropped_frames',
                         'independent_source_frames', 'independent_source_channels')) {
      $value = $record.$field
      if ($null -eq $value -or $value -is [bool] -or
          $value -isnot [ValueType] -or
          -not [double]::IsFinite([double]$value) -or
          ([double]$value % 1) -ne 0) {
        throw "Missing or fractional physical PCM provenance: $field at $boost."
      }
      $pcmCounters[$field] = [double]$value
    }
    if ($pcmCounters.render_starved_reads -lt 0 -or
        $pcmCounters.physical_monitor_frames -lt 44100 -or
        $pcmCounters.virtual_processed_frames -lt 44100 -or
        $pcmCounters.physical_queued_frames -lt 44100 -or
        $pcmCounters.render_consumed_frames -lt 44100 -or
        $pcmCounters.render_consumed_frames -gt $pcmCounters.physical_queued_frames -or
        $pcmCounters.dropped_frames -ne 0 -or
        $pcmCounters.independent_source_frames -lt 88200 -or
        $pcmCounters.independent_source_frames -gt 384000 -or
        $pcmCounters.independent_source_frames % 2 -ne 0 -or
        $pcmCounters.independent_source_channels -notin @(1, 2, 6, 8)) {
      throw "Incomplete independent-source and physical-output PCM at $boost."
    }
    Assert-LouderMePhysicalTransport -Record $record
    # A/B from different channel layouts or rates is not a gain comparison:
    # 5.1/7.1->stereo downmix can change the measured amplitude on its own.
    if ($null -eq $referenceSource) {
      $referenceSource = @{
        frames = $pcmCounters.independent_source_frames
        channels = $pcmCounters.independent_source_channels
      }
    } elseif ($referenceSource.frames -ne $pcmCounters.independent_source_frames -or
              $referenceSource.channels -ne $pcmCounters.independent_source_channels) {
      throw 'Cannot compare Boost 100/150: independent source format changed.'
    }
    if ($RequireVirtualProof -and
        ($pcmCounters.independent_source_frames -ne [double]$virtual.independent_source_frames -or
         $pcmCounters.independent_source_channels -ne [double]$virtual.independent_source_channels)) {
      throw 'Virtual-only and physical A/B proofs came from different independent PCM source formats.'
    }
    if ($null -eq $physicalWindowFrames) {
      $physicalWindowFrames = $pcmCounters.physical_monitor_frames
    } else {
      $windowRatio = $pcmCounters.physical_monitor_frames / $physicalWindowFrames
      if ($windowRatio -lt 0.90 -or $windowRatio -gt 1.10) {
        throw 'Cannot compare Boost 100/150: physical monitor windows differ.'
      }
    }
    $amp = [double]$record.physical_matched440_amplitude
    $coherence = [double]$record.physical_coherence
    if ($amp -lt 0.007 -or $amp -ge 0.15 -or
        $coherence -lt 0.50 -or $coherence -gt 1.0) {
      throw "Invalid physical 440 Hz amplitude/coherence at $boost percent boost."
    }
    $rms = [double]$record.physical_rms
    $peak = [double]$record.physical_peak
    if ($rms -lt 0.005 -or $peak -lt 0.012 -or $peak -lt $rms -or $peak -gt 0.15 -or
        $amp -gt (2 * $peak) -or
        [Math]::Abs($coherence - $amp / ([Math]::Sqrt(2) * $rms)) -gt 0.005) {
      throw "Physical amplitude, coherence, RMS or peak inconsistent at $boost percent."
    }
    $m[$boost] = $amp
  }
  $ratio = $m[150] / $m[100]
  if (-not [double]::IsFinite($ratio) -or
      $ratio -lt 1.30 -or $ratio -gt 1.70) {
    throw "Independent Windows app physical gain 100 to 150% ratio failed: $ratio"
  }
  return $ratio
}

# Offline review of a complete schema-v2 default-route receipt. The caller
# supplies kit and session identities from independent trusted intake, never
# infers them from the receipt being reviewed. No device/audio operations.
# Requires DefaultRenderGuard.ps1 and LabEvidenceDirectory.ps1 loaded.
function Test-LouderMeDefaultRouteBundle {
  param(
    [Parameter(Mandatory)][string]$EvidenceDir,
    [Parameter(Mandatory)][System.Collections.IDictionary]$Receipt,
    [Parameter(Mandatory)][string]$ExpectedSessionId,
    [Parameter(Mandatory)][string]$ExpectedKitSha256,
    [Parameter(Mandatory)][string]$ExpectedKitSourceSha,
    [Parameter(Mandatory)][string]$ExpectedKitRunId
  )
  if ($Receipt.schema_version -isnot [ValueType] -or $Receipt.schema_version -is [bool] -or
      $Receipt.schema_version -ne 2 -or
      $Receipt.evidence_sha256 -isnot [System.Collections.IDictionary]) {
    throw 'A complete schema-v2 evidence-bound receipt is required.'
  }
  $names = @(Get-LouderMeDefaultRouteEvidenceNames -IncludeCleanup)
  $before = Get-LouderMeLabEvidenceDigests -EvidenceDir $EvidenceDir -Names $names
  Assert-LouderMeLabEvidenceDigests -Expected $before -Actual $Receipt.evidence_sha256
  if ((Get-Content -LiteralPath (Join-Path $EvidenceDir 'lab-session.lock') -Raw).Trim() -cne $ExpectedSessionId) {
    throw 'Evidence directory session lock mismatch.'
  }
  # Check the independently approved identities against the original intake
  # and refuse missing, duplicated, or case-alias metadata keys.
  $metadata = @(Get-Content -LiteralPath (Join-Path $EvidenceDir 'lab-metadata.txt'))
  $required = [ordered]@{
    LAB_SESSION_ID = $ExpectedSessionId
    KIT_APPROVED_SHA256 = $ExpectedKitSha256
    KIT_SOURCE_SHA = $ExpectedKitSourceSha
    KIT_ACTIONS_RUN_ID = $ExpectedKitRunId
    KIT_RUNTIME_PROVENANCE = 'PASS'
    DRIVER_PACKAGE_SIGNATURE = 'VALID_LOCAL_VM'
    WINDOWS_DEFAULT_DEVICE_CHANGE = 'MANUAL_OPERATOR_ONLY'
    SPEAKER_AUDIO_MEASUREMENT = 'NOT_PERFORMED'
    PRODUCTION_SIGNING = 'NOT_VERIFIED'
  }
  foreach ($key in $required.Keys) {
    $keyMatches = @($metadata | Where-Object { $_ -imatch ('^' + [regex]::Escape($key) + '=') })
    if ($keyMatches.Count -ne 1 -or $keyMatches[0] -cne "$key=$($required[$key])") {
      throw "Missing, duplicate or mismatched intake metadata: $key"
    }
  }
  $fingerprint = @($metadata | Where-Object { $_ -imatch '^DEFAULT_RENDER_SHA256_BEFORE=' })
  if ($fingerprint.Count -ne 1 -or $fingerprint[0] -cnotmatch '\ADEFAULT_RENDER_SHA256_BEFORE=([a-f0-9]{64})\z') {
    throw 'Original default fingerprint missing or ambiguous.'
  }
  $defaultHash = $fingerprint[0].Substring('DEFAULT_RENDER_SHA256_BEFORE='.Length)
  $cleanup = @(Get-Content -LiteralPath (Join-Path $EvidenceDir 'default-render-identity-after-cleanup.txt'))
  if ($cleanup.Count -ne 2 -or $cleanup[0] -cne 'DEFAULT_RENDER_UNCHANGED=PASS' -or
      $cleanup[1] -cne "SHA256=$defaultHash") { throw 'Default cleanup fingerprint mismatch.' }
  foreach ($entry in @(
    @('operator-default-route-restored.txt', 'MANUAL_DEFAULT_ROUTE_RESTORED=PASS'),
    @('lab-input-integrity-after-cleanup.txt', 'INPUTS_UNCHANGED=PASS'),
    @('kit-provenance-after-cleanup.txt', 'KIT_RUNTIME_PROVENANCE=PASS')
  )) {
    if ((Get-Content -LiteralPath (Join-Path $EvidenceDir $entry[0]) -Raw).Trim() -cne $entry[1]) {
      throw "Missing exact cleanup marker: $($entry[0])"
    }
  }
  $ratio = Test-LouderMeIndependentGain -EvidenceDir $EvidenceDir -ExpectedSessionId $ExpectedSessionId `
    -RequireVirtualProof -ExpectedDefaultRoles $Receipt.approved_roles
  if ((Get-Content -LiteralPath (Join-Path $EvidenceDir 'independent-app-boost-ratio.txt') -Raw).Trim() -cne
      $ratio.ToString('F3', [Globalization.CultureInfo]::InvariantCulture)) {
    throw 'Stored gain ratio differs from validated samples.'
  }
  $canonical = New-LouderMeDefaultRouteReceipt -SessionId $ExpectedSessionId `
    -Original $Receipt.original_roles -Approved $Receipt.approved_roles `
    -Restored $Receipt.restored_roles -AfterCleanup $Receipt.after_owned_device_removal_roles `
    -VirtualHash $Receipt.virtual_endpoint_sha256 -KitSha256 $ExpectedKitSha256 `
    -KitSourceSha $ExpectedKitSourceSha -KitRunId $ExpectedKitRunId -GainRatio $ratio
  $canonical.schema_version = 2
  $canonical.evidence_sha256 = $before
  if ($Receipt.Count -ne $canonical.Count) { throw 'Unexpected default-route receipt fields.' }
  foreach ($key in $canonical.Keys) {
    if (@($Receipt.Keys | Where-Object { $_ -ceq $key }).Count -ne 1) {
      throw "Missing or aliased receipt field: $key"
    }
    if ($key -ceq 'evidence_sha256') { continue }
    $expected = $canonical[$key]
    $actual = $Receipt[$key]
    if ($key -ceq 'gain_ratio_150_to_100') {
      if ($actual -isnot [ValueType] -or $actual -is [bool] -or
          -not [double]::IsFinite([double]$actual) -or
          [Math]::Abs([double]$actual - $ratio) -gt 0.000000001) {
        throw 'Receipt gain does not match measured A/B.'
      }
    } elseif ($expected -is [bool]) {
      if ($actual -isnot [bool] -or $actual -ne $expected) { throw "Receipt claim mismatch: $key" }
    } elseif ($expected -is [string]) {
      if ($actual -isnot [string] -or $actual -cne $expected) { throw "Receipt identity mismatch: $key" }
    } elseif ($actual -ne $expected) { throw "Receipt value mismatch: $key" }
  }
  $after = Get-LouderMeLabEvidenceDigests -EvidenceDir $EvidenceDir -Names $names
  Assert-LouderMeLabEvidenceDigests -Expected $before -Actual $after
  return $ratio
}
