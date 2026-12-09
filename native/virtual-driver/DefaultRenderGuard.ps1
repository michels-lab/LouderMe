#requires -Version 7.0
<#
Read-only default playback endpoint identity guard for disposable Windows VMs.
Only checks a SHA-256 fingerprint returned by the native .NET WASAPI bridge.
No driver install, registry/default-device changes, endpoint IDs, or audio PCM.
#>
Set-StrictMode -Version Latest

function Test-LouderMeDefaultRenderFingerprint {
  [CmdletBinding()]
  param(
    [Parameter(Mandatory)][int]$ExitCode,
    [Parameter(Mandatory)][AllowEmptyString()][string]$Output
  )
  if ($ExitCode -ne 0) {
    throw "Windows default render fingerprint command failed (exit=$ExitCode)."
  }
  $normalized = $Output.Trim()
  $match = [regex]::Match($normalized, '\ADEFAULT_RENDER_SHA256=(?<fingerprint>[a-f0-9]{64})\z')
  if (-not $match.Success) {
    throw 'Default render identity must be one complete lowercase SHA256 record; refuse uncertain audio route.'
  }
  return $match.Groups['fingerprint'].Value
}

function Get-LouderMeDefaultRenderFingerprint {
  [CmdletBinding()]
  param([Parameter(Mandatory)][string]$BridgeDll)
  if (-not (Test-Path -LiteralPath $BridgeDll -PathType Leaf)) {
    throw 'The read-only WASAPI bridge is not present; refusing driver installation.'
  }
  . (Join-Path $PSScriptRoot 'LabProcessGuard.ps1')
  $result = Invoke-LouderMeLabFiniteProcess -Executable 'dotnet' `
    -Arguments @($BridgeDll, '--default-render-fingerprint') -TimeoutMs 15000 -MaximumCharacters 4096
  return Test-LouderMeDefaultRenderFingerprint -ExitCode $result.ExitCode -Output ($result.StdOut + "`n" + $result.StdErr)
}

function Assert-LouderMeDefaultRenderUnchanged {
  [CmdletBinding()]
  param(
    [Parameter(Mandatory)][string]$Expected,
    [Parameter(Mandatory)][string]$Actual,
    [Parameter(Mandatory)][string]$Phase
  )
  if ($Expected -cnotmatch '\A[a-f0-9]{64}\z' -or
      $Actual -cnotmatch '\A[a-f0-9]{64}\z' -or
      $Expected -cne $Actual) {
    throw "Windows default render changed or became unobservable during $Phase. Stop LAB audio, remove only the owned driver, and restore the VM snapshot."
  }
}

# Hash-only, canonical role tuple. Keep the original combined fingerprint
# contract for existing install/cleanup guards; this adds the role identity
# needed to authorize a manually selected virtual default.
function ConvertFrom-LouderMeRenderRoles {
  param([int]$ExitCode, [AllowEmptyString()][string]$Output)
  $m = [regex]::Match($Output.Trim(), '\ADEFAULT_RENDER_ROLES console=(?<console>[a-f0-9]{64}) multimedia=(?<multimedia>[a-f0-9]{64}) communications=(?<communications>[a-f0-9]{64})\z')
  if ($ExitCode -ne 0 -or -not $m.Success) { throw 'Default role tuple is unavailable or ambiguous.' }
  return $m.Value
}

function Get-LouderMeRenderRoles {
  param([Parameter(Mandatory)][string]$BridgeDll)
  . (Join-Path $PSScriptRoot 'LabProcessGuard.ps1')
  $result = Invoke-LouderMeLabFiniteProcess -Executable 'dotnet' `
    -Arguments @($BridgeDll, '--default-render-roles') -TimeoutMs 15000 -MaximumCharacters 4096
  return ConvertFrom-LouderMeRenderRoles -ExitCode $result.ExitCode -Output ($result.StdOut + "`n" + $result.StdErr)
}

function New-LouderMeApprovedDefaultRoles {
  param([string]$Original, [string]$VirtualHash)
  $originalRoles = ConvertFrom-LouderMeRenderRoles -ExitCode 0 -Output $Original
  if ($VirtualHash -cnotmatch '\A[a-f0-9]{64}\z' -or $originalRoles.Contains($VirtualHash)) {
    throw 'Default route test requires a new isolated virtual endpoint, not an original default role.'
  }
  $comm = $originalRoles.Substring($originalRoles.LastIndexOf('communications=') + 15)
  return "DEFAULT_RENDER_ROLES console=$VirtualHash multimedia=$VirtualHash communications=$comm"
}

function Assert-LouderMeRenderRoles {
  param([string]$Expected, [string]$Actual)
  $a = ConvertFrom-LouderMeRenderRoles -ExitCode 0 -Output $Actual
  $e = ConvertFrom-LouderMeRenderRoles -ExitCode 0 -Output $Expected
  if ($a -cne $e) { throw 'Approved default role tuple changed. Stop LAB audio and restore the VM snapshot.' }
}

function Wait-LouderMeOperatorRenderRoles {
  param([string]$BridgeDll, [string]$Expected, [string]$Instruction)
  [void](ConvertFrom-LouderMeRenderRoles -ExitCode 0 -Output $Expected)
  Write-Warning $Instruction
  $deadline = [Diagnostics.Stopwatch]::StartNew()
  while ($deadline.Elapsed.TotalSeconds -lt 90) {
    if ((Get-LouderMeRenderRoles -BridgeDll $BridgeDll) -ceq $Expected) { return }
    Start-Sleep -Milliseconds 750
  }
  throw 'Manual default route selection/restoration timed out. No automatic route change; restore VM snapshot.'
}

# Final acceptance is deliberately separate from measurement. It must
# attest both manual restoration and the observed post-removal role tuple.
# Pure helper: no Windows, file, device or network access.
function New-LouderMeDefaultRouteReceipt {
  param(
    [string]$SessionId, [string]$Original, [string]$Approved,
    [string]$Restored, [string]$AfterCleanup, [string]$VirtualHash,
    [string]$KitSha256, [string]$KitSourceSha, [string]$KitRunId,
    [double]$GainRatio
  )
  $session = [guid]::Empty
  if (-not [guid]::TryParse($SessionId, [ref]$session) -or $session -eq [guid]::Empty -or
      $KitSha256 -cnotmatch '\A[a-f0-9]{64}\z' -or $KitSourceSha -cnotmatch '\A[a-f0-9]{40}\z' -or
      $KitRunId -cnotmatch '\A[0-9]{5,20}\z' -or
      -not [double]::IsFinite($GainRatio) -or $GainRatio -lt 1.30 -or $GainRatio -gt 1.70) {
    throw 'Missing or invalid session, kit or measured gain provenance.'
  }
  Assert-LouderMeRenderRoles -Expected (New-LouderMeApprovedDefaultRoles -Original $Original -VirtualHash $VirtualHash) -Actual $Approved
  Assert-LouderMeRenderRoles -Expected $Original -Actual $Restored
  Assert-LouderMeRenderRoles -Expected $Original -Actual $AfterCleanup
  return [ordered]@{
    schema_version = 1
    status = 'PASS'
    session_id = $session.ToString('D')
    source_selection = 'windows-default-multimedia'
    original_roles = $Original
    approved_roles = $Approved
    restored_roles = $Restored
    after_owned_device_removal_roles = $AfterCleanup
    virtual_endpoint_sha256 = $VirtualHash
    kit_sha256 = $KitSha256
    kit_source_sha = $KitSourceSha
    kit_actions_run_id = $KitRunId
    gain_ratio_150_to_100 = $GainRatio
    manual_default_restore_verified = $true
    owned_device_cleanup_verified = $true
    general_third_party_audio_proven = $false
    equalizer_proven = $false
    acoustic_spl_proven = $false
    production_signing_proven = $false
  }
}

# Pure ownership decision. No PnP calls, no automatic cleanup of a merely
# matching root ID. An absent confirmed instance requires no deletion.
function Get-LouderMeLabCleanupPlan {
  [CmdletBinding()]
  param(
    [Parameter(Mandatory)][bool]$InstallAttempted,
    [AllowNull()][AllowEmptyString()][string]$ConfirmedInstance,
    [Parameter(Mandatory)][AllowEmptyCollection()][string[]]$ObservedIds
  )
  $failure = $null
  $remove = $false
  if (-not $InstallAttempted -or [string]::IsNullOrWhiteSpace($ConfirmedInstance)) {
    if ($ObservedIds.Count -ne 0) {
      $failure = 'Unowned or partial LAB install detected; no device removal. Restore VM snapshot.'
    }
  } else {
    $matching = @($ObservedIds | Where-Object { $_ -ceq $ConfirmedInstance })
    if ($matching.Count -eq 1) { $remove = $true }
    if ($matching.Count -gt 1 -or $ObservedIds.Count -ne $matching.Count) {
      $failure = 'Ambiguous LAB device inventory; leave unrelated instances alone and restore VM snapshot.'
    }
  }
  return [pscustomobject]@{ RemoveConfirmed = $remove; Failure = $failure }
}
