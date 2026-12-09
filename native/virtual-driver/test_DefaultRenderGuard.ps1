#requires -Version 7.0
# Device-free contract: synthetic hashes only, no audio endpoints or drivers.
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'DefaultRenderGuard.ps1')
$expected = ('a' * 64)
$other = ('b' * 64)
$parsed = Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output ("DEFAULT_RENDER_SHA256=$expected`r`n")
if ($parsed -cne $expected) { throw 'Read-only default output fingerprint changed.' }
Assert-LouderMeDefaultRenderUnchanged -Expected $expected -Actual $expected -Phase 'after-cleanup'
$script:rejectCount = 0
function Reject([string]$name, [scriptblock]$block) {
  try { & $block | Out-Null } catch { $script:rejectCount++; return }
  throw "Default route preflight false positive: $name"
}
Reject 'failed WASAPI call' { Test-LouderMeDefaultRenderFingerprint -ExitCode 1 -Output "DEFAULT_RENDER_SHA256=$expected" }
Reject 'empty render enumeration' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output '' }
Reject 'legacy friendly name' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output '[Speakers] Sensitive endpoint ID' }
Reject 'duplicate records' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "DEFAULT_RENDER_SHA256=$expected`nDEFAULT_RENDER_SHA256=$expected" }
Reject 'extra log text' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "Warning`nDEFAULT_RENDER_SHA256=$expected" }
Reject 'mixed-case fingerprint' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "DEFAULT_RENDER_SHA256=$($expected.ToUpperInvariant())" }
Reject 'truncated digest' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "DEFAULT_RENDER_SHA256=$($expected.Substring(0,63))" }
Reject 'extended digest' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "DEFAULT_RENDER_SHA256=$expected$(('a' * 1))" }
Reject 'raw endpoint leak' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "DEFAULT_RENDER_SHA256=$expected endpoint={PRIVATE}" }
Reject 'renamed field' { Test-LouderMeDefaultRenderFingerprint -ExitCode 0 -Output "DEFAULT_DEVICE_ID=$expected" }
Reject 'default device changed' { Assert-LouderMeDefaultRenderUnchanged -Expected $expected -Actual $other -Phase 'after-install' }
Reject 'identity temporarily unknown' { Assert-LouderMeDefaultRenderUnchanged -Expected $expected -Actual '' -Phase 'after-install' }
Reject 'invalid expected digest' { Assert-LouderMeDefaultRenderUnchanged -Expected 'unknown' -Actual $expected -Phase 'after-install' }
Reject 'faked uppercase actual' { Assert-LouderMeDefaultRenderUnchanged -Expected $expected -Actual $expected.ToUpperInvariant() -Phase 'after-cleanup' }
if ($script:rejectCount -ne 14) { throw "Expected 14 adversarial route fixtures; got $script:rejectCount." }
Write-Host "PASS: default Windows multimedia render identity guard and 14 false-positive controls (no device)."

# No real PnP devices. Confirmed ownership and observed inventory only.
$owned = 'ROOT\LAB\OWNED'
$otherId = 'ROOT\LAB\OTHER'
foreach ($fixture in @(
  @{ Tried=$false; Id=$null; Seen=@(); Remove=$false; Fail=$false },
  @{ Tried=$false; Id=$null; Seen=@($otherId); Remove=$false; Fail=$true },
  @{ Tried=$true; Id=$null; Seen=@($otherId); Remove=$false; Fail=$true },
  @{ Tried=$true; Id=$owned; Seen=@($owned); Remove=$true; Fail=$false },
  @{ Tried=$true; Id=$owned; Seen=@(); Remove=$false; Fail=$false },
  @{ Tried=$true; Id=$owned; Seen=@($owned,$otherId); Remove=$true; Fail=$true },
  @{ Tried=$true; Id=$owned; Seen=@($owned,$owned); Remove=$false; Fail=$true },
  @{ Tried=$true; Id=$owned; Seen=@($otherId); Remove=$false; Fail=$true }
)) {
  $plan = Get-LouderMeLabCleanupPlan -InstallAttempted $fixture.Tried `
    -ConfirmedInstance $fixture.Id -ObservedIds $fixture.Seen
  if ($plan.RemoveConfirmed -ne $fixture.Remove -or [bool]$plan.Failure -ne $fixture.Fail) {
    throw 'Unsafe LAB cleanup ownership decision.'
  }
}
Write-Host 'PASS: eight exact PnP cleanup ownership fixtures; no device calls.'

# Synthetic canonical role tuples: manual selection changes only the two
# ordinary playback roles, never the communications endpoint.
$original = "DEFAULT_RENDER_ROLES console=$('1'*64) multimedia=$('2'*64) communications=$('3'*64)"
$selected = New-LouderMeApprovedDefaultRoles -Original $original -VirtualHash ('4'*64)
$wanted = "DEFAULT_RENDER_ROLES console=$('4'*64) multimedia=$('4'*64) communications=$('3'*64)"
if ($selected -cne $wanted) { throw 'Manual default transition tuple lost role identity.' }
Assert-LouderMeRenderRoles -Expected $wanted -Actual $selected
Reject 'communications changed' { Assert-LouderMeRenderRoles -Expected $wanted -Actual ($wanted.Replace(('3'*64),('5'*64))) }
Reject 'only one playback role changed' { Assert-LouderMeRenderRoles -Expected $wanted -Actual ($wanted.Replace("console=$('4'*64)","console=$('1'*64)")) }
Reject 'already original virtual' { New-LouderMeApprovedDefaultRoles -Original $original -VirtualHash ('1'*64) }
Reject 'ambiguous tuple' { ConvertFrom-LouderMeRenderRoles -ExitCode 0 -Output "$original`n$original" }
Reject 'failed query' { ConvertFrom-LouderMeRenderRoles -ExitCode 1 -Output $original }
Reject 'role alias' { ConvertFrom-LouderMeRenderRoles -ExitCode 0 -Output ($original.Replace('multimedia=', 'console=')) }
if ($script:rejectCount -ne 20) { throw 'Default-role transition negative fixture count mismatch.' }
Write-Host 'PASS: manual default role selection and six fail-closed transition controls (no devices).'

$receiptArgs = @{
  SessionId = '10000000-0000-0000-0000-000000000001'
  Original = $original; Approved = $wanted; Restored = $original; AfterCleanup = $original
  VirtualHash = ('4'*64); KitSha256 = ('a'*64); KitSourceSha = ('b'*40); KitRunId = '123456'
  GainRatio = 1.5
}
$receipt = New-LouderMeDefaultRouteReceipt @receiptArgs
if ($receipt.status -cne 'PASS' -or $receipt.after_owned_device_removal_roles -cne $original -or
    $receipt.general_third_party_audio_proven -or $receipt.equalizer_proven -or $receipt.acoustic_spl_proven) {
  throw 'Final receipt scope or identity invalid.'
}
foreach ($change in @(
    @{ Restored = $wanted }, @{ AfterCleanup = $wanted },
    @{ Approved = $wanted.Replace(('3'*64),('5'*64)) },
    @{ VirtualHash = ('1'*64) }, @{ KitSha256 = 'invalid' },
    @{ SessionId = [guid]::Empty.ToString() }, @{ GainRatio = [double]::NaN },
    @{ GainRatio = 1.75 }
  )) {
  $badArgs = $receiptArgs.Clone()
  foreach ($k in $change.Keys) { $badArgs[$k] = $change[$k] }
  Reject 'invalid final default route session receipt' { New-LouderMeDefaultRouteReceipt @badArgs }
}
if ($script:rejectCount -ne 28) { throw 'Final default route receipt fixture count mismatch.' }
Write-Host 'PASS: restored default-session receipt and eight false-positive controls (no devices).'
