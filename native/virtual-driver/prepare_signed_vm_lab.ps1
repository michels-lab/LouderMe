#requires -Version 7.0
# Manually test-sign the real WDK catalog ONLY in a snapshot-backed VM.
# Never install drivers, change boot policies, import certificates or update
# any Windows default audio endpoint. No keys or certificates are created.
[CmdletBinding()]
param(
  [Parameter(Mandatory)][string]$UnsignedLabZip,
  [Parameter(Mandatory)][string]$UnsignedLabSha256,
  [Parameter(Mandatory)][string]$SignToolExe,
  [Parameter(Mandatory)][ValidatePattern('^[A-Fa-f0-9]{40}$')][string]$SigningThumbprint,
  [Parameter(Mandatory)][string]$OutputDir,
  [Parameter(Mandatory)][ValidateSet('I_ACCEPT_DISPOSABLE_WINDOWS_VM_DRIVER_TEST')]
  [string]$LabConsent
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
. (Join-Path $PSScriptRoot 'SignedLabCatalogGuard.ps1')

if (-not [OperatingSystem]::IsWindows()) { throw 'Only supported in a disposable Windows VM.' }
$computer = Get-CimInstance -ClassName Win32_ComputerSystem -ErrorAction Stop
$model = "$($computer.Manufacturer) $($computer.Model)"
if ($model -notmatch '(?i)Virtual Machine|VMware|VirtualBox|QEMU|KVM|Xen|Parallels') {
  throw 'Refusing kernel lab signing on a non-VM host.'
}
Write-Warning 'A restorable VM snapshot is REQUIRED. Script cannot verify hypervisor snapshots.'
Write-Warning 'No driver will be installed, trusted roots imported or boot settings changed.'

$source = Get-LouderMeUnsignedLabSource -ZipPath $UnsignedLabZip -Sha256Sidecar $UnsignedLabSha256
$tool = Get-LouderMeTrustedSignTool -Path $SignToolExe
$thumbprint = $SigningThumbprint.ToUpperInvariant()
$cert = Get-Item -LiteralPath "Cert:\CurrentUser\My\$thumbprint" -ErrorAction Stop
if (-not $cert.HasPrivateKey -or [DateTime]::UtcNow -ge $cert.NotAfter.ToUniversalTime() -or
    [DateTime]::UtcNow -lt $cert.NotBefore.ToUniversalTime() -or
    -not @($cert.EnhancedKeyUsageList | Where-Object {
      $_.ObjectId.Value -eq '1.3.6.1.5.5.7.3.3'
    }).Count) {
  throw 'Valid existing CurrentUser Code Signing certificate with private key required.'
}
if ($cert.Subject -notmatch '(?i)LouderMe.*LAB|LAB.*LouderMe') {
  throw 'Refusing to sign with a non-LouderMe-LAB certificate.'
}
$out = [IO.Path]::GetFullPath($OutputDir)
if (Test-Path -LiteralPath $out) {
  throw 'Lab signing destination already exists; never overwrite older packages.'
}
# Publish only by moving our private staging directory into a new target.
$parent = [IO.Path]::GetDirectoryName($out)
if ([string]::IsNullOrWhiteSpace($parent) -or -not [IO.Directory]::Exists($parent)) {
  throw 'Existing parent directory required for LAB signing output.'
}
$stage = Join-Path $parent ('.louderme-sign-' + [guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($stage)
$success = $false
try {
  Add-Type -AssemblyName System.IO.Compression -ErrorAction Stop
  # Re-bind the extraction to the archive digest accepted earlier, using
  # one read-only handle for the hash and extraction, not a second path.
  $zipStream = [IO.File]::Open((Resolve-Path -LiteralPath $UnsignedLabZip).Path,
    [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::Read)
  $zip = $null
  try {
    if ($zipStream.Length -lt 1 -or $zipStream.Length -gt 32MB -or
        [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($zipStream)).ToLowerInvariant() -cne $source.ZipSha256) {
      throw 'Original WDK ZIP changed before private staging.'
    }
    $zipStream.Position = 0
    $zip = [IO.Compression.ZipArchive]::new($zipStream, [IO.Compression.ZipArchiveMode]::Read, $true)
    foreach ($name in @('LouderMeVirtualRenderLab.inf',
                         'LouderMeVirtualRenderLab.cat','TabletAudioSample.sys')) {
      $entry = $zip.GetEntry("LouderMe-VirtualRender-LAB-UNSIGNED/$name")
      if ($null -eq $entry) { throw "Unsigned WDK ZIP missing required file $name." }
      $value = Read-LouderMeBoundedZipEntry -Entry $entry
      [IO.File]::WriteAllBytes((Join-Path $stage $name), $value)
    }
  } finally {
    if ($null -ne $zip) { $zip.Dispose() }
    $zipStream.Dispose()
  }
  foreach ($entry in @(
      @{Name='LouderMeVirtualRenderLab.inf'; Digest=$source.InfSha256},
      @{Name='TabletAudioSample.sys'; Digest=$source.SysSha256},
      @{Name='LouderMeVirtualRenderLab.cat'; Digest=$source.CatSha256}
    )) {
    $actual = (Get-FileHash -LiteralPath (Join-Path $stage $entry.Name) -Algorithm SHA256).Hash.ToLowerInvariant()
    if ($actual -cne $entry.Digest) { throw 'Extracted WDK file diverged from CI-verified source.' }
  }
  $catalog = Join-Path $stage 'LouderMeVirtualRenderLab.cat'
  if ((Get-AuthenticodeSignature -LiteralPath $catalog).Status -ne 'NotSigned') {
    throw 'Inf2Cat source already signed. Refuse replacing a signature.'
  }
  Invoke-LouderMeCheckedSignTool -Path $tool.Path -Arguments @('sign','/fd','SHA256','/s','My','/sha1',$thumbprint,$catalog)
  $result = Assert-LouderMeSignedLabCatalog -PackageDir $stage -UnsignedSource $source -SignToolExe $tool.Path -SignerThumbprint $thumbprint
  [IO.Directory]::Move($stage, $out)
  $success = $true
  Write-Host 'PASS: trusted VM test catalog, exact original INF/SYS and SignTool PnP membership.'
  Write-Host ('Source artifact SHA256: ' + $result.OriginalArchiveSha256)
  Write-Host ('LAB catalog SHA256: ' + $result.CatalogSha256)
  Write-Warning 'NOT production Microsoft kernel signing. No driver installed or physical sound proved.'
} finally {
  if (-not $success -and (Test-Path -LiteralPath $stage)) {
    Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue
    Write-Warning 'Failed private LAB staging discarded; destination was never overwritten. No driver installation performed.'
  }
}
