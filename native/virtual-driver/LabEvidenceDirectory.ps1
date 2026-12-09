#requires -Version 7.0
<#
Pure, device-free evidence ownership helpers for LouderMe's disposable VM lab.
No driver, PnP, audio, admin, or physical endpoint access.
#>
Set-StrictMode -Version Latest

function Write-LouderMeLabTextOnce {
  [CmdletBinding()]
  param([Parameter(Mandatory)][string]$Path, [AllowEmptyString()][Parameter(Mandatory)][string]$Content)
  $fullPath = [IO.Path]::GetFullPath($Path)
  # CreateNew is atomic: never silently replace stale measurements or a log.
  $stream = [IO.FileStream]::new($fullPath, [IO.FileMode]::CreateNew,
    [IO.FileAccess]::Write, [IO.FileShare]::None)
  try {
    $writer = [IO.StreamWriter]::new($stream, [Text.UTF8Encoding]::new($false))
    try { $writer.Write($Content) }
    finally { $writer.Dispose() }
  } finally { $stream.Dispose() }
}

function Write-LouderMeLabJsonOnce {
  [CmdletBinding()]
  param([Parameter(Mandatory)][string]$Path, [Parameter(Mandatory)]$Record)
  Write-LouderMeLabTextOnce -Path $Path -Content ($Record | ConvertTo-Json -Depth 5)
}

function New-LouderMeLabEvidenceDirectory {
  [CmdletBinding()]
  param([Parameter(Mandatory)][string]$Path, [Parameter(Mandatory)][string]$SessionId)
  $parsedSession = [guid]::Empty
  if (-not [guid]::TryParse($SessionId, [ref]$parsedSession) -or
      $parsedSession -eq [guid]::Empty) {
    throw 'A fresh nonempty LAB session GUID is required before reserving evidence.'
  }
  $fullPath = [IO.Path]::GetFullPath($Path)
  if (Test-Path -LiteralPath $fullPath) {
    throw "Evidence directory or file already exists; choose a NEW, never-reused path: $fullPath"
  }
  $parent = [IO.Path]::GetDirectoryName($fullPath)
  if (-not [IO.Directory]::Exists($parent)) {
    throw "Evidence parent directory must already exist: $parent"
  }
  # The directory check rejects even an EMPTY old folder; the CreateNew
  # marker also prevents simultaneous calls that race to create this path.
  [void][IO.Directory]::CreateDirectory($fullPath)
  Write-LouderMeLabTextOnce -Path (Join-Path $fullPath 'lab-session.lock') -Content ($parsedSession.ToString('D') + [Environment]::NewLine)
  return $fullPath
}

function Protect-LouderMeLabLogLine {
  [CmdletBinding()]
  param([AllowEmptyString()][Parameter(Mandatory)][string]$Line,
        [string[]]$KnownEndpointIds = @(), [switch]$ListDevices)
  $safe = $Line
  if ($ListDevices -and $safe -match '^\[(?<friendly>.+)\] (?<endpoint>.+)$') {
    $safe = "[$($Matches.friendly)] [REDACTED_ENDPOINT_ID]"
  }
  foreach ($id in $KnownEndpointIds) {
    if (-not [string]::IsNullOrWhiteSpace($id) -and $id.Length -ge 5) {
      $safe = $safe.Replace($id, '[REDACTED_ENDPOINT_ID]')
    }
  }
  return $safe
}

# These are the exact redacted inputs to the independent native route gate.
# Keep the before/after silence controls, not just the two positive samples.
function Get-LouderMeDefaultRouteEvidenceNames {
  param([switch]$IncludeCleanup)
  @('lab-session.lock', 'lab-metadata.txt',
    'no-source-control-before.json', 'independent-source-result-100.json',
    'independent-source-result-150.json', 'no-source-control-after.json',
    'independent-virtual-source-proof.json', 'virtual-no-source-before.json',
    'virtual-no-source-after.json')
  if ($IncludeCleanup) {
    @('independent-app-boost-ratio.txt', 'operator-default-route-restored.txt',
      'default-render-identity-after-cleanup.txt', 'lab-input-integrity-after-cleanup.txt',
      'kit-provenance-after-cleanup.txt')
  }
}

function Get-LouderMeLabEvidenceDigests {
  param([Parameter(Mandatory)][string]$EvidenceDir,
        [Parameter(Mandatory)][string[]]$Names)
  $root = Get-Item -LiteralPath $EvidenceDir -Force -ErrorAction Stop
  if (-not $root.PSIsContainer -or ($root.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
    throw 'Evidence root must be an ordinary directory.'
  }
  $allowed = @(Get-LouderMeDefaultRouteEvidenceNames -IncludeCleanup)
  $digests = [ordered]@{}
  foreach ($name in $Names) {
    if ($name -cnotin $allowed -or $digests.Contains($name)) {
      throw 'Unknown or duplicate evidence filename.'
    }
    $item = Get-Item -LiteralPath (Join-Path $root.FullName $name) -Force -ErrorAction Stop
    if ($item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
      throw "Evidence is not an ordinary file: $name"
    }
    # Bound each redacted record and deny concurrent writers during hashing.
    $stream = [IO.File]::Open($item.FullName, [IO.FileMode]::Open,
      [IO.FileAccess]::Read, [IO.FileShare]::Read)
    try {
      if ($stream.Length -lt 1 -or $stream.Length -gt 1048576) {
        throw "Evidence size outside bounded record contract: $name"
      }
      $digests[$name] = [Convert]::ToHexString(
        [Security.Cryptography.SHA256]::HashData($stream)).ToLowerInvariant()
    } finally { $stream.Dispose() }
  }
  return $digests
}

function Assert-LouderMeLabEvidenceDigests {
  param([Parameter(Mandatory)][System.Collections.IDictionary]$Expected,
        [Parameter(Mandatory)][System.Collections.IDictionary]$Actual)
  if ($Expected.Count -ne $Actual.Count) { throw 'Evidence digest set changed.' }
  foreach ($name in $Expected.Keys) {
    if (@($Actual.Keys | Where-Object { $_ -ceq $name }).Count -ne 1 -or
        $Expected[$name] -isnot [string] -or
        $Expected[$name] -cnotmatch '\A[a-f0-9]{64}\z' -or
        $Actual[$name] -isnot [string] -or
        $Actual[$name] -cne $Expected[$name]) {
      throw "Evidence digest mismatch: $name"
    }
  }
}
