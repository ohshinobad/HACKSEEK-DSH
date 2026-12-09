---
disable-model-invocation: true
name: hs-windows-windows-admin-registry-skill
description: "Windows 提权状态 / 注册表 / UAC 速查｜# Windows 提权状态 / 注册表 / UAC 速查"
metadata:
  tags: "windows,提权状态,注册表,uac,速查,windows-admin-registry,skill,md"
  category: "windows"
---

# Windows 提权状态 / 注册表 / UAC 速查

## 提权状态检测（任何管理操作前先做这个）

```powershell
$isAdmin = [Security.Principal.WindowsPrincipal]::new(
    [Security.Principal.WindowsIdentity]::GetCurrent()
).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
"admin=$isAdmin  user=$(whoami)"
```
非管理员时不要反复尝试管理操作——直接报告并建议用户提权。

## 提权方式（弹 UAC，自动化环境慎用）

```powershell
Start-Process powershell -Verb RunAs -ArgumentList '-Command', 'whoami > C:\temp\out.txt' -Wait
# 静默提权只有服务/计划任务路径（本地管理员组内）：
schtasks /create /tn ElevateTask /tr "cmd /c whoami > C:\temp\out.txt" /sc once /st 00:00 /ru SYSTEM /rl HIGHEST /f
schtasks /run /tn ElevateTask
```

## 注册表

```powershell
# 五大根：HKLM: HKCU: HKCR: HKU: HKCC:（PS 驱动器语法）
Get-ChildItem 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall' |   # 已安装软件
  ForEach-Object { Get-ItemProperty $_.PSPath } |
  Select-Object DisplayName, DisplayVersion, InstallDate

Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Services\*.svc' -ErrorAction SilentlyContinue

# 读值
Get-ItemPropertyValue 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion' ProductName
# 写值（需权限对应 hive）
Set-ItemProperty 'HKCU:\Software\MyApp' -Name 'Cfg' -Value 1 -Type DWord
New-Item -Path 'HKCU:\Software\MyApp\Sub' -Force
Remove-ItemProperty 'HKCU:\Software\MyApp' -Name 'Cfg'

# reg.exe 等价（远程/批处理好用）：
reg query HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run
reg add HKCU\Software\MyApp /v Cfg /t REG_DWORD /d 1 /f
```

## UAC / 完整性级别

```powershell
whoami /groups | findstr /i "Mandatory"     # High=管理员完整令牌，Medium=标准令牌
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System' |
  Select-Object EnableLUA, ConsentPromptBehaviorAdmin
```

## 常用系统路径注册表

```powershell
# PATH（用户级 + 机器级）
[Environment]::GetEnvironmentVariable('Path','User')
[Environment]::GetEnvironmentVariable('Path','Machine')
# 追加 PATH（永久）：
[Environment]::SetEnvironmentVariable('Path',
  [Environment]::GetEnvironmentVariable('Path','User') + ';C:\my\bin', 'User')
```

## 事件日志（排查/取证）

```powershell
Get-WinEvent -LogName Security -MaxEvents 50 |
  Where-Object Id -in 4624,4625,4688 | Select-Object TimeCreated, Id, Message
# 4624=登录成功 4625=登录失败 4688=进程创建
Get-WinEvent -FilterHashtable @{LogName='System'; Level=2; StartTime=(Get-Date).AddHours(-1)}   # 近 1 小时错误
```
