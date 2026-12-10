#requires -Version 7.0
<#
Pure fail-closed parser for a separately launched Windows source process
and the bridge's real physical WASAPI-loopback report. No driver install,
endpoint changes, audio capture, or physical QA is performed by this module.
#>
Set-StrictMode -Version Latest

# Both the observed terminal wire receipt and the persisted evidence must
# independently conserve the actual stopped queue. In the 5-second isolated
# probe there may be a bounded tail at stop, but no suppressed/flushed PCM.
# This is transport accounting, never acoustic evidence.
function Assert-LouderMePhysicalTransport {
  param([Parameter(Mandatory)]$Record, [switch]$Silence)
  $values = @{}
  foreach ($field in @('physical_queued_frames','render_consumed_frames',
      'transport_suppressed_frames','transport_retained_frames','transport_flushed_frames')) {
    $value = $Record.$field
    if ($value -isnot [int] -and $value -isnot [long]) {
      throw "Expected exact integer terminal PCM counter: $field."
    }
    if ($value -lt 0 -or $value -gt 2000000) {
      throw "Terminal PCM counter outside bounded LAB window: $field."
    }
    $values[$field] = [long]$value
  }
  if ($values.transport_suppressed_frames -ne 0 -or
      $values.transport_flushed_frames -ne 0 -or
      $values.transport_retained_frames -gt 48000 -or
      $values.physical_queued_frames -ne ($values.render_consumed_frames +
        $values.transport_suppressed_frames + $values.transport_retained_frames +
        $values.transport_flushed_frames) -or
      ($Silence -and $values.physical_queued_frames -ne 0)) {
    throw 'Terminal PCM receipt inconsistent, suppressed/flushed data or unsafe retained tail.'
  }
}

function Get-LouderMePhysicalTransportReceipt {
  param([Parameter(Mandatory)][string]$StdOut,
        [Parameter(Mandatory)][long]$Queued,
        [Parameter(Mandatory)][long]$Submitted,
        [switch]$Silence)
  $pattern = '(?m)^NATIVE_PCM_TRANSPORT_RECEIPT queued=(?<queued>[0-9]{1,19}) submitted=(?<submitted>[0-9]{1,19}) suppressed=(?<suppressed>[0-9]{1,19}) retained=(?<retained>[0-9]{1,19}) flushed=(?<flushed>[0-9]{1,19})\r?$'
  $matches = [regex]::Matches($StdOut, $pattern)
  if ($matches.Count -ne 1 -or
      [regex]::Matches($StdOut, '(?m)^NATIVE_PCM_TRANSPORT_RECEIPT').Count -ne 1) {
    throw 'Exactly one complete terminal PCM transport receipt is required.'
  }
  $receipt = $matches[0]
  $ready = [regex]::Match($StdOut, '(?m)^EXTERNAL_SOURCE_READY\r?$')
  $measurement = [regex]::Match($StdOut, '(?m)^Physical LAB proof:')
  if (-not $ready.Success -or -not $measurement.Success -or
      $receipt.Index -le $ready.Index -or $receipt.Index -ge $measurement.Index) {
    throw 'Terminal PCM receipt appeared outside the observed source session.'
  }
  $counters = @{}
  foreach ($field in @('queued','submitted','suppressed','retained','flushed')) {
    $counters[$field] = [long]::Parse($receipt.Groups[$field].Value,
      [Globalization.CultureInfo]::InvariantCulture)
  }
  if ($counters.queued -ne $Queued -or $counters.submitted -ne $Submitted) {
    throw 'Stopped PCM receipt disagrees with the physical monitor report.'
  }
  $record = [ordered]@{
    physical_queued_frames = $counters.queued
    render_consumed_frames = $counters.submitted
    transport_suppressed_frames = $counters.suppressed
    transport_retained_frames = $counters.retained
    transport_flushed_frames = $counters.flushed
  }
  Assert-LouderMePhysicalTransport -Record $record -Silence:$Silence
  return $record
}

function Test-LouderMePositiveSourceRoute {
  [CmdletBinding()]
  param(
    [Parameter(Mandatory)][int]$ExitCode,
    [Parameter(Mandatory)][AllowEmptyString()][string]$StdOut,
    [Parameter(Mandatory)][AllowEmptyString()][string]$StdErr,
    [Parameter(Mandatory)][int]$SourceExitCode,
    [Parameter(Mandatory)][AllowEmptyString()][string]$SourceStdOut,
    [Parameter(Mandatory)][AllowEmptyString()][string]$SourceStdErr,
    [AllowEmptyString()][string]$ExpectedDefaultSourceHash = '',
    [ValidateSet(60,150,400,440,1000,2500,6000,12000)][int]$ExpectedFrequency = 440,
    [ValidateSet(0,60,150,400,1000,2500,6000,12000)][int]$ExpectedEqBand = 0,
    [ValidateSet(0,-4)][int]$ExpectedCut = 0
  )
  $eq = $ExpectedEqBand -ne 0
  if (($eq -and $ExpectedFrequency -eq 440) -or
      (-not $eq -and ($ExpectedFrequency -ne 440 -or $ExpectedCut -ne 0))) {
    throw 'Invalid independent EQ measurement expectation.'
  }
  $eqRoute = $null
  $configMarkers = [regex]::Matches($StdOut, '(?m)^EXTERNAL_EQ_CONFIGURATION[^\r\n]*\r?$')
  $laneMarkers = [regex]::Matches($StdOut, '(?m)^EXTERNAL_EQ_LANES[^\r\n]*\r?$')
  if ($eq) {
    $configPattern = '^EXTERNAL_EQ_CONFIGURATION frequencyHz=' + $ExpectedFrequency +
      ' bandHz=' + $ExpectedEqBand + ' cutDb=' + $ExpectedCut +
      ' routeSha256=(?<route>[a-f0-9]{64})\r?$'
    if ($configMarkers.Count -ne 1 -or $laneMarkers.Count -ne 1) {
      throw 'Exactly one EQ configuration and physical lane receipt is mandatory.'
    }
    $match = [regex]::Match($configMarkers[0].Value, $configPattern)
    if (-not $match.Success) { throw 'Measured EQ configuration does not match requested phase.' }
    $eqRoute = $match.Groups['route'].Value
  } elseif ($configMarkers.Count -ne 0 -or $laneMarkers.Count -ne 0) {
    throw 'An EQ probe cannot masquerade as legacy gain evidence.'
  }
  if ($ExitCode -ne 0 -or $SourceExitCode -ne 0 -or
      -not [string]::IsNullOrWhiteSpace($StdErr) -or
      -not [string]::IsNullOrWhiteSpace($SourceStdErr)) {
    throw 'Bridge or separate source process failed; no independent route proof.'
  }
  if ([regex]::Matches($StdOut, '(?m)^EXTERNAL_SOURCE_READY\r?$').Count -ne 1) {
    throw 'Independent source must follow exactly one live bridge readiness marker.'
  }
  # An explicit-device source cannot stand in for a default-selected app.
  $defaultMarkers = [regex]::Matches($SourceStdOut,
    '(?m)^EXTERNAL_APP_DEFAULT_MULTIMEDIA_SHA256=.*\r?$')
  if ($ExpectedDefaultSourceHash) {
    if ($ExpectedDefaultSourceHash -cnotmatch '\A[a-f0-9]{64}\z' -or
        $defaultMarkers.Count -ne 1 -or
        $defaultMarkers[0].Value.TrimEnd("`r") -cne "EXTERNAL_APP_DEFAULT_MULTIMEDIA_SHA256=$ExpectedDefaultSourceHash") {
      throw 'Missing or mismatched independently resolved Multimedia default source.'
    }
  } elseif ($defaultMarkers.Count -ne 0) {
    throw 'Unexpected default-source evidence in explicit endpoint mode.'
  }
  $finished = [regex]::Matches($SourceStdOut,
    ('(?m)^EXTERNAL_APP_TONE_FINISHED ' + $ExpectedFrequency + 'Hz frames=(?<frames>\d+) channels=(?<channels>\d+); physical loopback is verified only by the separate bridge\.\r?$'))
  if ($finished.Count -ne 1 -or
      [regex]::Matches($SourceStdOut, '(?m)^EXTERNAL_APP_TONE_FINISHED').Count -ne 1) {
    throw 'Separate Windows source process did not conclusively finish exactly one tone.'
  }
  $success = [regex]::Matches($StdOut,
    ('(?m)^PASS: LAB independent source Windows process -> selected virtual endpoint -> own C\+\+ DSP -> separate physical WASAPI loopback ' + $ExpectedFrequency + ' Hz identity\. NOT general third-party/default-app audio proof or acoustic loudness\.\r?$'))
  if ($success.Count -ne 1 -or
      [regex]::Matches($StdOut, '(?m)^PASS: LAB independent source').Count -ne 1) {
    throw 'Bridge emitted missing, duplicate, or inflated independent route PASS.'
  }
  $measurements = [regex]::Matches($StdOut,
    ('(?m)^Physical LAB proof: frames=(?<frames>\d+) RMS=(?<rms>\d+(?:\.\d+)?) peak=(?<peak>\d+(?:\.\d+)?) matched' + $ExpectedFrequency + '=(?<tone>\d+(?:\.\d+)?) coherence=(?<coherence>\d+(?:\.\d+)?) virtualProcessed=(?<virtual>\d+) physicalQueued=(?<queued>\d+) renderConsumed=(?<consumed>\d+) starvedRenderReads=(?<starved>\d+) dropped=(?<drops>\d+)\r?$'))
  if ($measurements.Count -ne 1 -or
      [regex]::Matches($StdOut, '(?m)^Physical LAB proof:').Count -ne 1) {
    throw 'A unique, complete physical-route measurement is mandatory.'
  }
  $culture = [Globalization.CultureInfo]::InvariantCulture
  $metric = $measurements[0]
  $number = @{}
  foreach ($field in @('frames', 'rms', 'peak', 'tone', 'coherence',
                        'virtual', 'queued', 'consumed', 'starved', 'drops')) {
    $number[$field] = [double]::Parse($metric.Groups[$field].Value, $culture)
    if (-not [double]::IsFinite($number[$field])) {
      throw "Invalid physical monitor measurement: $field"
    }
  }
  if ($success[0].Index -le $metric.Index) {
    throw 'Independent route PASS must follow the terminal physical measurement.'
  }
  # These counters originate as decimal digits, not floating point estimates.
  $queued = [long]::Parse($metric.Groups['queued'].Value, $culture)
  $submitted = [long]::Parse($metric.Groups['consumed'].Value, $culture)
  $transport = Get-LouderMePhysicalTransportReceipt -StdOut $StdOut -Queued $queued -Submitted $submitted
  $sourceFrames = [double]::Parse($finished[0].Groups['frames'].Value, $culture)
  $sourceChannels = [double]::Parse($finished[0].Groups['channels'].Value, $culture)
  if (-not [double]::IsFinite($sourceFrames) -or
      -not [double]::IsFinite($sourceChannels) -or
      $sourceFrames -lt 88200 -or $sourceFrames -gt 384000 -or $sourceFrames % 2 -ne 0 -or
      $sourceChannels -notin @(1, 2, 6, 8) -or
      $sourceChannels % 1 -ne 0) {
    throw 'Separate source did not report plausible real PCM output.'
  }
  if ($number.frames -lt 44100 -or
      $number.virtual -lt 44100 -or
      $number.queued -lt 44100 -or
      $number.consumed -lt 44100 -or
      $number.consumed -gt $number.queued -or
      $number.drops -ne 0 -or
      $number.tone -lt 0.007 -or $number.tone -ge 0.15 -or
      $number.coherence -lt 0.50 -or $number.coherence -gt 1.02 -or
      $number.rms -lt 0.005 -or $number.rms -ge 0.15 -or
      $number.peak -lt 0.012 -or $number.peak -lt $number.rms -or $number.peak -gt 0.15 -or
      $number.tone -gt (2 * $number.peak)) {
    throw 'Physical loopback missing, clipped, contaminated, or dropped samples.'
  }
  # Coherence = matched / (sqrt(2) * RMS); allow printed rounding.
  $expectedCoherence = $number.tone / ([Math]::Sqrt(2) * $number.rms)
  if ([Math]::Abs($expectedCoherence - $number.coherence) -gt 0.005) {
    throw 'Physical matched amplitude, RMS and coherence disagree.'
  }
  $record = [ordered]@{
    physical_matched440_amplitude = $number.tone
    physical_coherence = $number.coherence
    physical_rms = $number.rms
    physical_peak = $number.peak
    physical_monitor_frames = [long]$number.frames
    virtual_processed_frames = [long]$number.virtual
    physical_queued_frames = [long]$number.queued
    render_consumed_frames = $submitted
    transport_suppressed_frames = $transport.transport_suppressed_frames
    transport_retained_frames = $transport.transport_retained_frames
    transport_flushed_frames = $transport.transport_flushed_frames
    render_starved_reads = [long]$number.starved
    dropped_frames = [long]$number.drops
    independent_source_frames = [long]$sourceFrames
    independent_source_channels = [int]$sourceChannels
  }
  if ($eq) {
    $readyAt = [regex]::Match($StdOut, '(?m)^EXTERNAL_SOURCE_READY\r?$').Index
    if ($configMarkers[0].Index -ge $readyAt -or
        $laneMarkers[0].Index -le $metric.Index -or $laneMarkers[0].Index -ge $success[0].Index -or
        $sourceChannels -notin @(1,2)) {
      throw 'EQ receipt is outside the selected mono/stereo source session.'
    }
    $lanePattern = '^EXTERNAL_EQ_LANES frequencyHz=' + $ExpectedFrequency +
      ' amplitudes=(?<lanes>[0-9]+\.[0-9]{6}(?:,[0-9]+\.[0-9]{6})?)\r?$'
    $lane = [regex]::Match($laneMarkers[0].Value, $lanePattern)
    if (-not $lane.Success) { throw 'Invalid physical EQ lane receipt.' }
    $amplitudes = @($lane.Groups['lanes'].Value.Split(',') | ForEach-Object {
      [double]::Parse($_, $culture)
    })
    foreach ($v in $amplitudes) {
      if ($v -lt [Math]::Max(0.004, 0.40 * $number.tone) -or $v -gt 0.15) {
        throw 'Physical EQ speaker lane missing or invalid.'
      }
    }
    $record.Remove('physical_matched440_amplitude')
    $record['physical_matched_amplitude'] = $number.tone
    $record['frequency_hz'] = $ExpectedFrequency
    $record['eq_band_hz'] = $ExpectedEqBand
    $record['eq_cut_db'] = $ExpectedCut
    $record['eq_route_sha256'] = $eqRoute
    $record['physical_lane_amplitudes'] = $amplitudes
  }
  return $record
}

function Get-LouderMeEqPhase {
  param([Parameter(Mandatory)][ValidateSet(60,150,400,1000,2500,6000,12000)][int]$Band,
        [Parameter(Mandatory)][ValidateSet('target-dry','target-cut','control-dry','control-cut','target-repeat')][string]$Phase)
  $control = if ($Band -le 400) { 6000 } else { 60 }
  $freq = if ($Phase.StartsWith('control-')) { $control } else { $Band }
  $cut = if ($Phase.EndsWith('-cut')) { -4 } else { 0 }
  $gains = @(0,0,0,0,0,0,0)
  $gains[[array]::IndexOf(@(60,150,400,1000,2500,6000,12000), $Band)] = $cut
  return @{ Frequency = $freq; Cut = $cut; Gains = ($gains -join ',') }
}


# Compare measured selective response, not a mere increase/decrease in the
# combined signal. All five phases must retain the same real route, formats,
# volume, binaries, source frame count and independently measured lanes.
function Test-LouderMeIndependentEq {
  [CmdletBinding()]
  param([Parameter(Mandatory)][System.Collections.IDictionary]$Records,
        [Parameter(Mandatory)][ValidateSet(60,150,400,1000,2500,6000,12000)][int]$Band,
        [Parameter(Mandatory)]$GainReference,
        [Parameter(Mandatory)][string]$Session,
        [AllowEmptyString()][string]$ExpectedDefaultRoles = '')
  $phases = @('target-dry','target-cut','control-dry','control-cut','target-repeat')
  if ($Records.Count -ne $phases.Count -or $Session -cnotmatch '\A[a-f0-9-]{36}\z' -or
      $GainReference.session_id -cne $Session -or $GainReference.status -cne 'PASS' -or
      $GainReference.boost_percent -ne 100) {
    throw 'Selective EQ requires all five phases and the independently accepted gain reference.'
  }
  $baseline = $Records['target-dry']
  $ids = @('virtual_endpoint_sha256','physical_endpoint_sha256','bridge_binary_sha256','source_binary_sha256')
  foreach ($phase in $phases) {
    $record = $Records[$phase]
    $expected = Get-LouderMeEqPhase -Band $Band -Phase $phase
    if ($null -eq $record -or $record.status -cne 'PASS' -or $record.session_id -cne $Session -or
        $record.stimulus -cne 'separate Windows process' -or $record.eq_phase -cne $phase -or
        $record.general_third_party_audio_proven -isnot [bool] -or $record.general_third_party_audio_proven -or
        $record.acoustic_spl_proven -isnot [bool] -or $record.acoustic_spl_proven -or
        $record.eq_route_sha256 -isnot [string] -or $record.eq_route_sha256 -cnotmatch '^[a-f0-9]{64}$' -or
        $record.eq_route_sha256 -cne $baseline.eq_route_sha256) {
      throw "Mixed, incomplete or overclaimed EQ phase: $phase."
    }
    foreach ($field in $ids) {
      if ($record.$field -isnot [string] -or $record.$field -cnotmatch '^[a-f0-9]{64}$' -or
          $record.$field -cne $GainReference.$field) {
        throw "EQ and accepted independent gain route identity disagree: $field."
      }
    }
    if ($record.virtual_endpoint_sha256 -ceq $record.physical_endpoint_sha256) {
      throw 'EQ virtual and physical endpoints cannot be identical.'
    }
    if ($ExpectedDefaultRoles) {
      if ($record.source_selection -cne 'windows-default-multimedia' -or
          $record.default_render_roles -cne $ExpectedDefaultRoles -or
          $record.default_source_sha256 -cne $record.virtual_endpoint_sha256) {
        throw 'EQ phase lost the approved default multimedia selection.'
      }
    } elseif ($record.source_selection -cne 'explicit-virtual-endpoint' -or
        $record.PSObject.Properties['default_render_roles']) {
      throw 'EQ default source requires explicit approved role metadata.'
    }
    foreach ($field in @('boost_percent','frequency_hz','eq_band_hz','eq_cut_db',
        'physical_monitor_frames','virtual_processed_frames','physical_queued_frames',
        'render_consumed_frames','render_starved_reads','dropped_frames',
        'independent_source_frames','independent_source_channels')) {
      $v = $record.$field
      if ($v -isnot [int] -and $v -isnot [long]) { throw "EQ integer counter missing: $field." }
    }
    if ($record.boost_percent -ne 100 -or $record.eq_band_hz -ne $Band -or
        $record.frequency_hz -ne $expected.Frequency -or $record.eq_cut_db -ne $expected.Cut -or
        $record.independent_source_channels -notin @(1,2) -or
        $record.independent_source_channels -ne $GainReference.independent_source_channels -or
        $record.independent_source_frames -ne $GainReference.independent_source_frames -or
        $record.independent_source_frames -lt 88200 -or
        $record.independent_source_frames -gt 384000 -or
        $record.independent_source_frames % 2 -ne 0 -or
        $record.virtual_processed_frames -lt 44100 -or
        $record.render_consumed_frames -lt 44100 -or
        $record.render_starved_reads -lt 0 -or $record.dropped_frames -ne 0 -or
        $record.physical_monitor_frames -lt 44100 -or
        $record.physical_monitor_frames / [double]$baseline.physical_monitor_frames -lt 0.90 -or
        $record.physical_monitor_frames / [double]$baseline.physical_monitor_frames -gt 1.10) {
      throw "Incomparable EQ source/monitor/counter evidence: $phase."
    }
    Assert-LouderMePhysicalTransport -Record $record
    foreach ($field in @('physical_matched_amplitude','physical_rms','physical_peak','physical_coherence')) {
      $v = $record.$field
      if ($v -isnot [ValueType] -or $v -is [bool] -or -not [double]::IsFinite([double]$v)) {
        throw "EQ numeric evidence missing: $field."
      }
    }
    $amp = [double]$record.physical_matched_amplitude
    $rms = [double]$record.physical_rms
    $peak = [double]$record.physical_peak
    $coherence = [double]$record.physical_coherence
    if ($amp -lt 0.007 -or $amp -ge 0.15 -or $rms -lt 0.005 -or $rms -gt $peak -or
        $peak -lt 0.012 -or $peak -gt 0.15 -or $amp -gt 2 * $peak -or
        $coherence -lt 0.50 -or $coherence -gt 1.02 -or
        [Math]::Abs($coherence - $amp / ([Math]::Sqrt(2) * $rms)) -gt 0.005) {
      throw "Invalid EQ measurement: $phase."
    }
    if ($record.physical_lane_amplitudes -isnot [array] -or
        $record.physical_lane_amplitudes.Count -notin @(1,2) -or
        $record.physical_lane_amplitudes.Count -ne $baseline.physical_lane_amplitudes.Count) {
      throw 'EQ physical lane count changed.'
    }
    foreach ($v in $record.physical_lane_amplitudes) {
      if ($v -isnot [ValueType] -or $v -is [bool] -or -not [double]::IsFinite([double]$v) -or
          $v -lt [Math]::Max(0.004, 0.40 * $amp) -or $v -gt 0.15) {
        throw "Invalid independent physical speaker lane: $phase."
      }
    }
  }
  $comparisons = @(
    @{ Dry = 'target-dry'; Wet = 'target-cut'; Min = 0.50; Max = 0.78; Key = 'target_ratio' },
    @{ Dry = 'control-dry'; Wet = 'control-cut'; Min = 0.85; Max = 1.15; Key = 'control_ratio' },
    @{ Dry = 'target-dry'; Wet = 'target-repeat'; Min = 0.85; Max = 1.15; Key = 'dry_repeat_ratio' }
  )
  $result = [ordered]@{
    status = 'PASS'
    session_id = $Session
    eq_band_hz = $Band
    source_selection = $baseline.source_selection
    eq_route_sha256 = $baseline.eq_route_sha256
    general_third_party_audio_proven = $false
    acoustic_spl_proven = $false
  }
  foreach ($c in $comparisons) {
    $dry = $Records[$c.Dry]; $wet = $Records[$c.Wet]
    $ratio = $wet.physical_matched_amplitude / [double]$dry.physical_matched_amplitude
    if ($ratio -lt $c.Min -or $ratio -gt $c.Max) { throw "Selective EQ $($c.Key) outside expected range." }
    for ($i = 0; $i -lt $dry.physical_lane_amplitudes.Count; $i++) {
      $laneRatio = $wet.physical_lane_amplitudes[$i] / [double]$dry.physical_lane_amplitudes[$i]
      if ($laneRatio -lt $c.Min -or $laneRatio -gt $c.Max) { throw "Selective EQ lane $i failed $($c.Key)." }
    }
    $result[$c.Key] = $ratio
  }
  return $result
}
