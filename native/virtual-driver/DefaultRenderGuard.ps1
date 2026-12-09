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
