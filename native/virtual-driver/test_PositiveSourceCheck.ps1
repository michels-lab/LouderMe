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
