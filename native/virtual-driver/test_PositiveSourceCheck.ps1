#requires -Version 7.0
# Pure adversarial fixtures. No driver, Windows sound endpoint, or PCM device
# is installed or exercised by this test.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'PositiveSourceCheck.ps1')

$goodOut = "EXTERNAL_SOURCE_READY`r`n" +
  "NATIVE_PCM_TRANSPORT_RECEIPT queued=96000 submitted=90000 suppressed=0 retained=6000 flushed=0`r`n" +
  "Physical LAB proof: frames=192000 RMS=0.01746 peak=0.03400 " +
  "matched440=0.02000 coherence=0.810 virtualProcessed=96000 physicalQueued=96000 renderConsumed=90000 starvedRenderReads=8 dropped=0`r`n" +
  "PASS: LAB independent source Windows process -> selected virtual endpoint -> own C++ DSP -> " +
  "separate physical WASAPI loopback 440 Hz identity. " +
  "NOT general third-party/default-app audio proof or acoustic loudness.`r`n"
$goodSource = "EXTERNAL_APP_TONE_FINISHED 440Hz frames=96000 channels=2; " +
  "physical loopback is verified only by the separate bridge.`r`n"

$passed = Test-LouderMePositiveSourceRoute -ExitCode 0 -StdOut $goodOut -StdErr '' `
  -SourceExitCode 0 -SourceStdOut $goodSource -SourceStdErr ''
if ($passed.physical_matched440_amplitude -ne 0.020 -or
    $passed.physical_coherence -ne 0.810 -or
    $passed.physical_monitor_frames -ne 192000 -or
    $passed.independent_source_frames -ne 96000 -or
    $passed.physical_queued_frames -ne 96000 -or
    $passed.render_consumed_frames -ne 90000 -or
    $passed.transport_retained_frames -ne 6000 -or
    $passed.transport_suppressed_frames -ne 0 -or
    $passed.transport_flushed_frames -ne 0 -or
    $passed.render_starved_reads -ne 8 -or
    $passed.dropped_frames -ne 0) {
  throw 'Valid independent app + physical measurement was rejected or misparsed.'
}

$script:rejected = 0
function Assert-Rejected {
  param(
    [Parameter(Mandatory)][string]$Reason,
    [int]$BridgeExit = 0,
    [int]$ToneExit = 0,
    [string]$BridgeOutput = $goodOut,
    [string]$BridgeError = '',
    [string]$ToneOutput = $goodSource,
    [string]$ToneError = ''
  )
  $isRejected = $false
  try {
    [void](Test-LouderMePositiveSourceRoute -ExitCode $BridgeExit `
      -StdOut $BridgeOutput -StdErr $BridgeError `
      -SourceExitCode $ToneExit -SourceStdOut $ToneOutput -SourceStdErr $ToneError)
  } catch { $isRejected = $true }
  if (-not $isRejected) { throw "False positive Windows source route proof accepted: $Reason" }
  $script:rejected++
}
Assert-Rejected -Reason 'bridge nonzero exit' -BridgeExit 4
Assert-Rejected -Reason 'source nonzero exit' -ToneExit 1
Assert-Rejected -Reason 'source explicit error' -ToneError 'EXTERNAL_APP_TONE_FAILED endpoint'
Assert-Rejected -Reason 'bridge explicit FAIL despite success' -BridgeError 'FAIL: no matching lab tone reached the physical render loopback'
Assert-Rejected -Reason 'bridge never ready' -BridgeOutput ($goodOut.Replace('EXTERNAL_SOURCE_READY','DEVICE_READY'))
Assert-Rejected -Reason 'stale duplicate bridge ready' -BridgeOutput ("EXTERNAL_SOURCE_READY`n" + $goodOut)
Assert-Rejected -Reason 'no finished independent process' -ToneOutput ''
Assert-Rejected -Reason 'duplicate finished process' -ToneOutput ($goodSource + $goodSource)
Assert-Rejected -Reason 'incorrect independent frequency' -ToneOutput ($goodSource.Replace('440Hz','500Hz'))
Assert-Rejected -Reason 'too little independent PCM' -ToneOutput ($goodSource.Replace('frames=96000','frames=1'))
Assert-Rejected -Reason 'no independent channels' -ToneOutput ($goodSource.Replace('channels=2','channels=0'))
foreach ($badChannels in @(3, 4, 5, 7)) {
  Assert-Rejected -Reason "unrecognized surround channel count $badChannels" -ToneOutput ($goodSource.Replace('channels=2',"channels=$badChannels"))
}
foreach ($goodChannels in @(6, 8)) {
  $valid = Test-LouderMePositiveSourceRoute -ExitCode 0 -StdOut $goodOut -StdErr '' -SourceExitCode 0 -SourceStdOut ($goodSource.Replace('channels=2',"channels=$goodChannels")) -SourceStdErr ''
  if ($valid.independent_source_channels -ne $goodChannels) {
    throw "Valid 5.1/7.1 independent source was rejected: $goodChannels"
  }
}
Assert-Rejected -Reason 'no real bridge PASS' -BridgeOutput ($goodOut.Replace('PASS: LAB independent source','INFO: LAB independent source'))
Assert-Rejected -Reason 'duplicate pasted PASS' -BridgeOutput ($goodOut + ($goodOut -split 'PASS: LAB independent source')[1].Insert(0,'PASS: LAB independent source'))
Assert-Rejected -Reason 'inflated success claim' -BridgeOutput ($goodOut.Replace('NOT general third-party/default-app audio proof or acoustic loudness.','General third-party audio proven.'))
Assert-Rejected -Reason 'no physical report' -BridgeOutput ($goodOut.Replace('Physical LAB proof:','Physical mock:'))
Assert-Rejected -Reason 'duplicate contradictory physical record' -BridgeOutput ($goodOut + ($goodOut -split 'Physical LAB proof:')[1].Insert(0,'Physical LAB proof:'))
Assert-Rejected -Reason 'fake incomplete frames only' -BridgeOutput ($goodOut.Replace('virtualProcessed=96000','virtualFake=96000'))
Assert-Rejected -Reason 'zero virtual PCM' -BridgeOutput ($goodOut.Replace('virtualProcessed=96000','virtualProcessed=0'))
Assert-Rejected -Reason 'no actual renderer PCM reads' -BridgeOutput ($goodOut.Replace('renderConsumed=90000','renderConsumed=0'))
Assert-Rejected -Reason 'legacy queue-only physicalEmitted claim' -BridgeOutput ($goodOut.Replace('renderConsumed=90000','physicalEmitted=90000'))
Assert-Rejected -Reason 'no PCM was enqueued to physical sink' -BridgeOutput ($goodOut.Replace('physicalQueued=96000','physicalQueued=0'))
Assert-Rejected -Reason 'render consumption exceeds all enqueued PCM' -BridgeOutput ($goodOut.Replace('renderConsumed=90000','renderConsumed=96001'))
Assert-Rejected -Reason 'missing render callback starvation provenance' -BridgeOutput ($goodOut.Replace('starvedRenderReads=8','starvedFake=8'))
Assert-Rejected -Reason 'non-numeric render starvation count' -BridgeOutput ($goodOut.Replace('starvedRenderReads=8','starvedRenderReads=NaN'))
Assert-Rejected -Reason 'no physical monitor' -BridgeOutput ($goodOut.Replace('frames=192000','frames=0'))
Assert-Rejected -Reason 'dropped PCM' -BridgeOutput ($goodOut.Replace('dropped=0','dropped=9'))
Assert-Rejected -Reason 'silent physical output' -BridgeOutput ($goodOut.Replace('matched440=0.02000','matched440=0.00000'))
Assert-Rejected -Reason 'incoherent frequency' -BridgeOutput ($goodOut.Replace('coherence=0.810','coherence=0.100'))
Assert-Rejected -Reason 'nonfinite physical amplitude' -BridgeOutput ($goodOut.Replace('matched440=0.02000','matched440=NaN'))
Assert-Rejected -Reason 'RMS higher than peak' -BridgeOutput ($goodOut.Replace('peak=0.03400','peak=0.00100'))
Assert-Rejected -Reason 'clipped peak' -BridgeOutput ($goodOut.Replace('peak=0.03400','peak=1.10000'))
Assert-Rejected -Reason 'silence despite PASS' -BridgeOutput ($goodOut.Replace('RMS=0.01746','RMS=0.00000'))
Assert-Rejected -Reason 'peak above actual verifier quiet ceiling' -BridgeOutput ($goodOut.Replace('peak=0.03400','peak=0.16000'))
Assert-Rejected -Reason 'impossible matched/RMS/coherence combination' -BridgeOutput ($goodOut.Replace('RMS=0.01746','RMS=0.01200'))
Assert-Rejected -Reason 'subthreshold tone' -BridgeOutput ($goodOut.Replace('matched440=0.02000','matched440=0.00600'))
Assert-Rejected -Reason 'unexpected source stderr' -ToneError 'unexpected decoder warning'
Assert-Rejected -Reason 'unexpected bridge stderr' -BridgeError 'unexpected route warning'
Assert-Rejected -Reason 'impossible two-second source frame count' -ToneOutput ($goodSource.Replace('frames=96000','frames=384002'))
Assert-Rejected -Reason 'odd two-second source frames' -ToneOutput ($goodSource.Replace('frames=96000','frames=96001'))
Assert-Rejected -Reason 'second malformed source completion' -ToneOutput ($goodSource + "EXTERNAL_APP_TONE_FINISHED 2500Hz invalid")
Write-Host "PASS: valid source+physical evidence and $script:rejected adversarial false positives rejected (no hardware)."

$expected = ('a' * 64)
$marker = "EXTERNAL_APP_DEFAULT_MULTIMEDIA_SHA256=$expected"
$selected = "$marker`r`n$goodSource"
[void](Test-LouderMePositiveSourceRoute -ExitCode 0 -StdOut $goodOut -StdErr '' -SourceExitCode 0 -SourceStdOut $selected -SourceStdErr '' -ExpectedDefaultSourceHash $expected)
foreach ($bad in @($goodSource, $selected.Replace($expected, ('b' * 64)), "$marker`n$selected",
                   $selected.Replace($expected, $expected.ToUpperInvariant()))) {
  $defaultCaseRejected = $false
  try { [void](Test-LouderMePositiveSourceRoute -ExitCode 0 -StdOut $goodOut -StdErr '' -SourceExitCode 0 -SourceStdOut $bad -SourceStdErr '' -ExpectedDefaultSourceHash $expected) }
  catch { $defaultCaseRejected = $true }
  if (-not $defaultCaseRejected) { throw 'False default-selected source receipt accepted.' }
}
Assert-Rejected -Reason 'default receipt cannot masquerade as explicit source' -ToneOutput $selected
Assert-Rejected -Reason 'missing terminal queue receipt' -BridgeOutput ($goodOut.Replace('NATIVE_PCM_TRANSPORT_RECEIPT','LEGACY_RECEIPT'))
Assert-Rejected -Reason 'duplicated terminal queue receipt' -BridgeOutput ($goodOut + "NATIVE_PCM_TRANSPORT_RECEIPT queued=96000 submitted=90000 suppressed=0 retained=6000 flushed=0")
Assert-Rejected -Reason 'receipt does not conserve PCM' -BridgeOutput ($goodOut.Replace('retained=6000','retained=5999'))
Assert-Rejected -Reason 'receipt disagrees with monitor' -BridgeOutput ($goodOut.Replace('submitted=90000','submitted=89999').Replace('retained=6000','retained=6001'))
Assert-Rejected -Reason 'suppressed samples hidden behind successful measurement' -BridgeOutput ($goodOut.Replace('suppressed=0 retained=6000','suppressed=1 retained=5999'))
Assert-Rejected -Reason 'flushed samples hidden behind successful measurement' -BridgeOutput ($goodOut.Replace('retained=6000 flushed=0','retained=5999 flushed=1'))
Assert-Rejected -Reason 'overflowed counter' -BridgeOutput ($goodOut.Replace('retained=6000','retained=9999999999999999999'))
Assert-Rejected -Reason 'stale receipt before readiness' -BridgeOutput ($goodOut.Replace("EXTERNAL_SOURCE_READY`r`n", '').Replace('Physical LAB proof:',"EXTERNAL_SOURCE_READY`r`nPhysical LAB proof:"))
if ($script:rejected -ne 53) { throw 'Explicit source negative-case counter changed unexpectedly.' }
Write-Host 'PASS: independent OS-default source marker required; five adversarial scope/identity cases rejected.'


# Real bridge wire is frequency-tagged. A fixture cannot move a 440 Hz PASS
# into EQ, change a cut, drop a speaker or substitute an unrelated source.
$eqOut = "EXTERNAL_EQ_CONFIGURATION frequencyHz=1000 bandHz=1000 cutDb=-4 routeSha256=" + ('a' * 64) + [Environment]::NewLine +
  $goodOut.Replace('matched440=', 'matched1000=').Replace('440 Hz identity', '1000 Hz identity').Replace(
    'PASS: LAB independent source', "EXTERNAL_EQ_LANES frequencyHz=1000 amplitudes=0.020000,0.020000" + [Environment]::NewLine + 'PASS: LAB independent source')
$eqSource = $goodSource.Replace('440Hz','1000Hz')
$eqArgs = @{ ExitCode=0; StdErr=''; SourceExitCode=0; SourceStdErr=''; SourceStdOut=$eqSource;
  ExpectedFrequency=1000; ExpectedEqBand=1000; ExpectedCut=-4 }
$eqRecord = Test-LouderMePositiveSourceRoute @eqArgs -StdOut $eqOut
if ($eqRecord.physical_matched_amplitude -ne 0.02 -or $eqRecord.frequency_hz -ne 1000 -or
    $eqRecord.physical_lane_amplitudes.Count -ne 2 -or $eqRecord.Contains('physical_matched440_amplitude')) {
  throw 'Frequency-specific receipt misparsed.'
}
foreach ($badEq in @($eqOut.Replace('cutDb=-4','cutDb=0'),
    $eqOut.Replace('matched1000=','matched440='), $eqOut.Replace('frequencyHz=1000 amplitudes','frequencyHz=60 amplitudes'),
    $eqOut.Replace('0.020000,0.020000','0.020000,0.000000'),
    $eqOut.Replace('EXTERNAL_EQ_CONFIGURATION','FAKE_CONFIGURATION'),
    $eqOut.Replace('EXTERNAL_EQ_LANES','FAKE_LANES'),
    ($eqOut + "EXTERNAL_EQ_LANES frequencyHz=1000 amplitudes=0.020000"))) {
  $rejectedEq = $false
  try { [void](Test-LouderMePositiveSourceRoute @eqArgs -StdOut $badEq) }
  catch { $rejectedEq = $true }
  if (-not $rejectedEq) { throw 'Invalid selective EQ wire accepted.' }
}
$session = '12345678-1234-1234-1234-123456789abc'
function New-EqFixture([string]$Phase, [double]$Amplitude) {
  $expected = Get-LouderMeEqPhase -Band 1000 -Phase $Phase
  $record = [ordered]@{}
  foreach ($key in $eqRecord.Keys) { $record[$key] = $eqRecord[$key] }
  $record['status'] = 'PASS'
  $record['session_id'] = $session
  $record['boost_percent'] = 100
  $record['eq_band_hz'] = 1000
  $record['frequency_hz'] = $expected.Frequency
  $record['eq_cut_db'] = $expected.Cut
  $record['eq_phase'] = $Phase
  $record['stimulus'] = 'separate Windows process'
  $record['source_selection'] = 'explicit-virtual-endpoint'
  $record['virtual_endpoint_sha256'] = 'b' * 64
  $record['physical_endpoint_sha256'] = 'c' * 64
  $record['bridge_binary_sha256'] = 'd' * 64
  $record['source_binary_sha256'] = 'e' * 64
  $record['general_third_party_audio_proven'] = $false
  $record['acoustic_spl_proven'] = $false
  $record['physical_matched_amplitude'] = $Amplitude
  $record['physical_rms'] = $Amplitude / ([Math]::Sqrt(2) * 0.81)
  $record['physical_lane_amplitudes'] = @($Amplitude,$Amplitude)
  return ($record | ConvertTo-Json -Depth 6 | ConvertFrom-Json)
}
$reference = New-EqFixture 'target-dry' 0.020
$phases = @{'target-dry' = (New-EqFixture 'target-dry' 0.020);
  'target-cut' = (New-EqFixture 'target-cut' 0.0126);
  'control-dry' = (New-EqFixture 'control-dry' 0.020);
  'control-cut' = (New-EqFixture 'control-cut' 0.020);
  'target-repeat' = (New-EqFixture 'target-repeat' 0.020)}
$proof = Test-LouderMeIndependentEq -Records $phases -Band 1000 -GainReference $reference -Session $session
if ([Math]::Abs($proof.target_ratio - 0.63) -gt 0.001 -or $proof.control_ratio -ne 1 -or $proof.dry_repeat_ratio -ne 1) {
  throw 'Selective EQ A/B arithmetic incorrect.'
}
foreach ($mutation in @(
    @{phase='target-cut'; key='eq_cut_db'; value=0},
    @{phase='target-cut'; key='frequency_hz'; value=60},
    @{phase='target-cut'; key='physical_lane_amplitudes'; value=@(0.02,0.0052)},
    @{phase='control-cut'; key='physical_lane_amplitudes'; value=@(0.015,0.025)},
    @{phase='target-repeat'; key='eq_route_sha256'; value=('f'*64)},
    @{phase='target-repeat'; key='physical_monitor_frames'; value=96000},
    @{phase='control-dry'; key='dropped_frames'; value=1},
    @{phase='target-cut'; key='bridge_binary_sha256'; value=('f'*64)},
    @{phase='target-cut'; key='transport_retained_frames'; value=5999},
    @{phase='target-dry'; key='acoustic_spl_proven'; value=$true},
    @{phase='target-repeat'; key='independent_source_frames'; value=96002}
  )) {
  $copy = ($phases | ConvertTo-Json -Depth 8 | ConvertFrom-Json -AsHashtable)
  # Use actual JSON round trip to reproduce the persisted record.
  $copy[$mutation.phase][$mutation.key] = $mutation.value
  $bad = @{}
  foreach ($key in $copy.Keys) { $bad[$key] = ($copy[$key] | ConvertTo-Json -Depth 8 | ConvertFrom-Json) }
  $rejectedEq = $false
  try { [void](Test-LouderMeIndependentEq -Records $bad -Band 1000 -GainReference $reference -Session $session) }
  catch { $rejectedEq = $true }
  if (-not $rejectedEq) { throw "Selective EQ comparison accepted $($mutation.key)." }
}
Write-Host 'PASS: independent selective EQ target cut, distant control, dry repeat, physical lane identity and persisted negative cases (no hardware).'
