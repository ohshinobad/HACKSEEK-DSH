---
disable-model-invocation: true
name: hs-windows-windows-process-service-skill
description: "Windows 进程 / 服务 / 计划任务 管理速查｜# Windows 进程 / 服务 / 计划任务 管理速查"
metadata:
  tags: "windows,进程,服务,计划任务,管理速查,windows-process-service,skill,md"
  category: "windows"
---

# Windows 进程 / 服务 / 计划任务 管理速查

## 进程

```powershell
Get-Process                          # 全部进程（等价 tasklist）
Get-Process -Name notepad            # 按名（无扩展名！不是 notepad.exe）
Get-Process -Id 4321 | Format-List * # 详情
Get-Process | Where-Object CPU -gt 60   # CPU > 60 秒

# 命令行参数（tasklist 看不到的）：
Get-CimInstance Win32_Process | Select-Object ProcessId, Name, CommandLine

# 杀进程
Stop-Process -Name notepad -Force
Stop-Process -Id 4321 -Force
taskkill /PID 4321 /T /F             # /T 连子进程树，/F 强制 —— 杀 Electron/脚本树必用
```

## 服务

```powershell
Get-Service                          # 全部
Get-Service -Name '*ssh*'            # 模糊
Get-Service Spooler | Format-List *  # 详情

Start-Service / Stop-Service / Restart-Service Spooler   # 需要权限时报错明确
Set-Service Spooler -StartupType Disabled

# 服务对应的可执行文件：
Get-CimInstance Win32_Service | Select-Object Name, State, StartMode, PathName
```

## 计划任务

```powershell
Get-ScheduledTask | Where-Object State -ne Disabled | Select-Object TaskName, TaskPath, State
Get-ScheduledTaskInfo '\Microsoft\Windows\Update\AutoUpdate'   # 上次/下次运行

# 注册一次性任务（60 秒后运行 cmd）：
$action = New-ScheduledTaskAction -Execute 'cmd.exe' -Argument '/c whoami > C:\temp\out.txt'
$trigger = New-ScheduledTaskTrigger -Once -At (Get-Date).AddSeconds(60)
Register-ScheduledTask -TaskName 'HackseekDemo' -Action $action -Trigger $trigger
Unregister-ScheduledTask -TaskName 'HackseekDemo' -Confirm:$false
```

## 启动项（持久化侦察）

```powershell
Get-CimInstance Win32_StartupCommand | Select-Object Name, Command, Location, User
Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run'
Get-ItemProperty 'HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Run'
```

## 系统信息

```powershell
systeminfo                           # 完整（补丁/热修复/网络），输出大
Get-ComputerInfo | Select-Object OsName, OsVersion, CsProcessors
Get-HotFix | Sort-Object InstalledOn -Descending | Select-Object -First 5
whoami /all                          # 用户 + 组 + 特权（提权侦察核心）
whoami /priv                         # 当前特权（看 SeImpersonate 等）
```

## 注意

- Get-Process -Name 不带 .exe；tasklist /IM 带 .exe
- 杀进程树永远用 taskkill /T /F（Stop-Process 只杀单个进程）
- 服务/防火墙/计划任务注册大多需要管理员，先测提权状态
