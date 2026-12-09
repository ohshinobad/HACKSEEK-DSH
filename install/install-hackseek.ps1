# HACKSEEK 一键安装脚本（Windows 10 / 11 x64）
# 用法：powershell -NoProfile -ExecutionPolicy Bypass -File install\install-hackseek.ps1
# 可选：-NoLaunch 只部署不启动，用于检查环境

[CmdletBinding()]
param([switch]$NoLaunch)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$root = Split-Path -Parent $PSScriptRoot
$appDir = Join-Path $root 'app'
$launcher = Join-Path $root 'HACKSEEK Launcher.exe'
$harnessSrc = Join-Path $root 'data\harness'
$harnessDst = Join-Path $env:APPDATA 'dsh-desktop\harness'
$setupUrl = 'https://dshdesktop.com/download/dsh-desktop-windows-x64-setup.exe'
$installedDir = Join-Path $env:LOCALAPPDATA 'Programs\DSH Desktop'
$exe = Join-Path $installedDir 'DSH Desktop.exe'

function Step([string]$text) {
  Write-Host ''
  Write-Host "==> $text" -ForegroundColor White
}

function Info([string]$text) {
  Write-Host "    $text" -ForegroundColor Gray
}

Write-Host 'HACKSEEK · DSH Desktop 1.3.8' -ForegroundColor White
Write-Host '本机 AI 安全工程工作台 · 一键安装' -ForegroundColor DarkGray

# ---------- 1. 底座 ----------
Step '1/4 检查 DSH Desktop 底座'

if (-not (Test-Path -LiteralPath $exe)) {
  $alt = Join-Path $env:ProgramFiles 'DSH Desktop\DSH Desktop.exe'
  if (Test-Path -LiteralPath $alt) {
    $exe = $alt
    $installedDir = Split-Path -Parent $alt
  }
}

if (-not (Test-Path -LiteralPath $exe)) {
  Info '未检测到 DSH Desktop，准备从官方地址下载安装包（约 250 MB）'
  $setup = Join-Path $env:TEMP 'dsh-desktop-windows-x64-setup.exe'
  try {
    [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
    Invoke-WebRequest -Uri $setupUrl -OutFile $setup -UseBasicParsing
  } catch {
    throw "下载失败：$($_.Exception.Message)`r`n请手动打开 https://dshdesktop.com 安装 DSH Desktop，然后重新运行本脚本。"
  }
  Info '下载完成，即将运行官方安装程序，请按提示完成安装'
  Start-Process -FilePath $setup -Wait
  for ($i = 0; $i -lt 60; $i++) {
    if (Test-Path -LiteralPath $exe) { break }
    Start-Sleep -Seconds 2
  }
  if (-not (Test-Path -LiteralPath $exe)) {
    throw '未检测到安装结果。请手动安装 DSH Desktop 后重新运行本脚本。'
  }
}

Info "底座：$exe"

# ---------- 2. 目录联接 ----------
Step '2/4 连接可视化启动器'

$appExe = Join-Path $appDir 'DSH Desktop.exe'
if (Test-Path -LiteralPath $appExe) {
  Info '已存在 app 目录，跳过。'
} else {
  if (Test-Path -LiteralPath $appDir) {
    $item = Get-Item -LiteralPath $appDir -Force
    if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) {
      $item.Delete()
      Info '已移除失效的目录联接。'
    }
  }
  if (-not (Test-Path -LiteralPath $appDir)) {
    try {
      New-Item -ItemType Junction -Path $appDir -Target $installedDir | Out-Null
      Info "已创建目录联接：app -> $installedDir"
    } catch {
      Info '创建目录联接失败，将直接启动已安装的 DSH Desktop。'
    }
  }
}

# ---------- 3. 部署 ----------
Step '3/4 部署技能与作战层'

if (-not (Test-Path -LiteralPath $harnessSrc)) {
  throw '缺少 data\harness，请确认 ZIP 已完整解压。'
}

New-Item -ItemType Directory -Force -Path $harnessDst | Out-Null

$rcArgs = @($harnessSrc, $harnessDst, '/E', '/XO', '/NFL', '/NDL', '/NJH', '/NJS', '/R:1', '/W:1')
if (Test-Path -LiteralPath (Join-Path $harnessDst 'profiles')) {
  $rcArgs += '/XD'
  $rcArgs += (Join-Path $harnessDst 'profiles')
  Info '检测到已有 profile：保留你的模型、Key 与会话设置'
}

& robocopy @rcArgs | Out-Null
if ($LASTEXITCODE -ge 8) {
  throw "同步失败（robocopy 退出码 $LASTEXITCODE）"
}

$copyFiles = @('AGENTS.md', 'CLAUDE.md', 'prompt-custom.json', 'skills-index.txt', 'skills-index-lite.txt', 'desktop-product.patch.yml')
foreach ($name in $copyFiles) {
  $src = Join-Path $harnessSrc $name
  if (Test-Path -LiteralPath $src) {
    Copy-Item -LiteralPath $src -Destination (Join-Path $harnessDst $name) -Force
  }
}

$profilePatch = Join-Path $harnessDst 'profiles\desktop\cordis.patch.yml'
if (-not (Test-Path -LiteralPath $profilePatch)) {
  New-Item -ItemType Directory -Force -Path (Split-Path -Parent $profilePatch) | Out-Null
  Copy-Item -LiteralPath (Join-Path $harnessSrc 'profiles\desktop\cordis.patch.yml') -Destination $profilePatch -Force
  Info '已写入默认模型、界面与会话稳定性配置'
}

Info "已同步到 $harnessDst"
$global:LASTEXITCODE = 0

# ---------- 4. 启动 ----------
Step '4/4 启动 HACKSEEK'

if ($NoLaunch) {
  Info '已跳过启动（-NoLaunch）'
  exit 0
}

if (Test-Path -LiteralPath $appExe) {
  if (Test-Path -LiteralPath $launcher) {
    Start-Process -FilePath $launcher -ArgumentList '--auto'
  } else {
    Start-Process -FilePath $appExe
  }
} else {
  Start-Process -FilePath $exe
}

Info '完成。首次启动请在「设置 → 模型服务」填入自己的 API Key。'
exit 0
