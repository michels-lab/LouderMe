#requires -Version 7.0
<#
Pure, device-free check for a COMPLETE 5-second virtual WASAPI receive-only
control when no independent Windows source executable was started.
A missing source is expected to return exit code 3, not success.
No PnP, audio API, disk capture, defaults or privileged side effects.
#>
Set-StrictMode -Version Latest

# The persisted measurement is checked by the same gate as the live marker.
# An old receipt lacking energy/peak data is not upgraded by assumption.
function Assert-LouderMeVirtualPcmMetrics {
  param([Parameter(Mandatory)]$Record, [switch]$Silence)
  foreach ($field in @('virtual_monitor_frames', 'virtual_matched440_amplitude',
                       'virtual_coherence', 'virtual_rms', 'virtual_peak')) {
    $value = $Record.$field
    if ($null -eq $value -or $value -is [bool] -or $value -isnot [ValueType] -or
        -not [double]::IsFinite([double]$value)) {
      throw "Missing or invalid virtual PCM metric: $field"
    }
  }
  $frames = [double]$Record.virtual_monitor_frames
  $amplitude = [double]$Record.virtual_matched440_amplitude
  $coherence = [double]$Record.virtual_coherence
  $rms = [double]$Record.virtual_rms
  $peak = [double]$Record.virtual_peak
  if ($frames -lt 0 -or $frames -gt 10000000 -or $frames % 1 -ne 0 -or
      $amplitude -lt 0 -or $coherence -lt 0 -or $coherence -gt 1.0001 -or
      $rms -lt 0 -or $peak -lt $rms -or $amplitude -gt (2 * $peak + 0.000002)) {
    throw 'Impossible virtual PCM measurement.'
  }
  if ($Silence) {
    if ($amplitude -gt 0.003 -or $rms -gt 0.003 -or $peak -gt 0.012 -or
        ($frames -eq 0 -and ($amplitude -ne 0 -or $rms -ne 0 -or
                             $peak -ne 0 -or $coherence -ne 0))) {
      throw 'Virtual no-source control contains background PCM or impossible idle data.'
    }
  } else {
    if ($frames -lt 4000 -or $amplitude -lt 0.007 -or $amplitude -gt 0.15 -or
        $coherence -lt 0.50 -or $rms -lt 0.005 -or $peak -lt 0.012 -or
        $peak -gt 0.15 -or
        [Math]::Abs($coherence - $amplitude / ([Math]::Sqrt(2) * $rms)) -gt 0.001) {
      throw 'Virtual source lacks coherent, bounded all-channel PCM.'
    }
  }
}
function Read-LouderMeVirtualPcmMetrics {
  param([Parameter(Mandatory)][AllowEmptyString()][string]$StdOut, [switch]$Silence)
  $proofLines = @($StdOut -split '\r?\n' | Where-Object { $_ -match '^VIRTUAL_EXTERNAL_PROOF' })
  if ($proofLines.Count -ne 1) { throw 'Exactly one virtual PCM metric record is required.' }
  $pattern = '^VIRTUAL_EXTERNAL_PROOF frames=(?<frames>[0-9]+) matched440=(?<amplitude>[0-9]+\.[0-9]{6}) coherence=(?<coherence>[0-9]+\.[0-9]{4}) rms=(?<rms>[0-9]+\.[0-9]{6}) peak=(?<peak>[0-9]+\.[0-9]{6})$'
  $proof = [regex]::Match($proofLines[0], $pattern)
  if (-not $proof.Success) { throw 'Virtual PCM metric record is incomplete or malformed.' }
  $culture = [Globalization.CultureInfo]::InvariantCulture
  $result = @{
    virtual_monitor_frames = [long]::Parse($proof.Groups['frames'].Value, $culture)
    virtual_matched440_amplitude = [double]::Parse($proof.Groups['amplitude'].Value, $culture)
    virtual_coherence = [double]::Parse($proof.Groups['coherence'].Value, $culture)
    virtual_rms = [double]::Parse($proof.Groups['rms'].Value, $culture)
    virtual_peak = [double]::Parse($proof.Groups['peak'].Value, $culture)
  }
  Assert-LouderMeVirtualPcmMetrics -Record $result -Silence:$Silence
  return $result
}
function Test-LouderMeVirtualPositiveSource {
  param([Parameter(Mandatory)][int]$ExitCode,
        [Parameter(Mandatory)][AllowEmptyString()][string]$StdOut,
        [Parameter(Mandatory)][AllowEmptyString()][string]$StdErr)
  if ($ExitCode -ne 0 -or -not [string]::IsNullOrWhiteSpace($StdErr) -or
      [regex]::Matches($StdOut, '(?m)^EXTERNAL_VIRTUAL_READY\r?$').Count -ne 1 -or
      [regex]::Matches($StdOut, '(?m)^PASS: independent Windows process -> LouderMe virtual WASAPI loopback 440 Hz identity\. No physical output or DSP was opened\.\r?$').Count -ne 1 -or
      [regex]::Matches($StdOut, '(?m)^PASS:').Count -ne 1) {
    throw 'Virtual source needs a successful, unique and narrowly scoped receiver receipt.'
  }
  return (Read-LouderMeVirtualPcmMetrics -StdOut $StdOut)
}

function Test-LouderMeVirtualNoSource {
  [CmdletBinding()]
  param(
    [Parameter(Mandatory)][int]$ExitCode,
    [AllowEmptyString()][Parameter(Mandatory)][string]$StdOut,
    [AllowEmptyString()][Parameter(Mandatory)][string]$StdErr,
    [Parameter(Mandatory)][ValidateSet('before', 'after')][string]$Phase
  )
  # The bridge must finish normally after StartRecording and reject
  # no-stimulus audio; exit 0 would indicate a false 440-Hz acceptance.
  if ($ExitCode -ne 3) {
    throw "No-source virtual listener did not reject absent 440-Hz PCM at $Phase."
  }
  $outLines = @($StdOut -split '\r?\n')
  $errLines = @($StdErr.Trim() -split '\r?\n')
  if (@($outLines | Where-Object { $_ -ceq 'EXTERNAL_VIRTUAL_READY' }).Count -ne 1 -or
      @($outLines | Where-Object { $_ -match '^PASS:|EXTERNAL_APP_TONE_FINISHED' }).Count -ne 0) {
    throw "Virtual $Phase control lacked capture readiness or falsely accepted a source."
  }
  if ($errLines.Count -ne 1 -or $errLines[0] -cne
      'FAIL: no matching 440 Hz tone in the virtual WASAPI loopback. Unrelated energy, silence and synthetic driver tones do not qualify.') {
    throw "Virtual $Phase control did not reach the intended no-tone detector."
  }
  $metrics = Read-LouderMeVirtualPcmMetrics -StdOut $StdOut -Silence
  return @{
    status = 'PASS'
    control = 'negative: virtual WASAPI listener active, independent source absent'
    control_phase = $Phase
    stimulus_launched = $false
    bridge_rejected_for_no_tone = $true
    virtual_monitor_frames = $metrics.virtual_monitor_frames
    virtual_matched440_amplitude = $metrics.virtual_matched440_amplitude
    virtual_coherence = $metrics.virtual_coherence
    virtual_rms = $metrics.virtual_rms
    virtual_peak = $metrics.virtual_peak
    physical_output_verified = $false
    global_windows_audio_verified = $false
    acoustic_spl_verified = $false
  }
}
