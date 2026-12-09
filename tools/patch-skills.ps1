param(
  [Parameter(Mandatory=$true)][string]$Skills,
  [Parameter(Mandatory=$true)][string]$Marker
)
$ErrorActionPreference = 'SilentlyContinue'

# Keep a small core skill set model-visible; flag the rest as file-only so the
# model-facing skill catalog stays small. Works for both layouts:
#   skills\hs-*.md          (flat HACKSEEK skills)
#   skills\<name>\SKILL.md  (directory skills)
# Idempotent: core skills are un-flagged, everything else is flagged once.

if (-not (Test-Path -LiteralPath $Skills)) {
  Write-Host "  [skill-flags] skills dir missing: $Skills"
  exit 1
}

$core = @('hs-next-gen-ad-', 'hs-next-gen-appsec-', 'hs-next-gen-cloud-', 'hs-learned-lessons', 'hs-lesson-')
$utf8 = New-Object System.Text.UTF8Encoding($false)
$flagRe = New-Object System.Text.RegularExpressions.Regex('(?m)^disable-model-invocation\s*:\s*true\r?\n')
$nameRe = New-Object System.Text.RegularExpressions.Regex('(?m)^name:\s*"?([^"\r\n]+)"?')

$files = @()
$files += Get-ChildItem -LiteralPath $Skills -Filter *.md -File
$files += Get-ChildItem -LiteralPath $Skills -Recurse -Filter SKILL.md -File

$patched = 0
$skipped = 0
$unflagged = 0
$bad = 0

foreach ($f in $files) {
  $text = [System.IO.File]::ReadAllText($f.FullName)
  if (-not $text.StartsWith('---')) { $bad++; continue }

  $name = $f.BaseName
  $m = $nameRe.Match($text)
  if ($m.Success) { $name = $m.Groups[1].Value.Trim() }

  $isCore = $false
  foreach ($p in $core) {
    if ($name.StartsWith($p)) { $isCore = $true; break }
  }

  if ($isCore) {
    if ($flagRe.IsMatch($text)) {
      [System.IO.File]::WriteAllText($f.FullName, $flagRe.Replace($text, '', 1), $utf8)
      $unflagged++
    } else {
      $skipped++
    }
    continue
  }

  if ($flagRe.IsMatch($text)) { $skipped++; continue }

  $nl = $text.IndexOf("`n")
  if ($nl -lt 0) { $bad++; continue }

  $newText = $text.Substring(0, $nl + 1) + 'disable-model-invocation: true' + "`r`n" + $text.Substring($nl + 1)
  [System.IO.File]::WriteAllText($f.FullName, $newText, $utf8)
  $patched++
  if (($patched % 3000) -eq 0) { Write-Host "  [skill-flags] patched $patched ..." }
}

Set-Content -LiteralPath $Marker -Value 'v3' -Encoding ASCII
Write-Host "  [skill-flags] done: patched=$patched kept=$skipped unflagged=$unflagged bad=$bad"
