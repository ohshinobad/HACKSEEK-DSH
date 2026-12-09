---
disable-model-invocation: true
name: hs-windows-windows-shell-rules-skill
description: "Windows Shell 命令规则（HACKSEEK run_command 工具专用）｜# Windows Shell 命令规则（HACKSEEK run_command 工具专用）"
metadata:
  tags: "windows,shell,命令规则,hackseek,run_command,工具专用,windows-shell-rules,skill,md"
  category: "windows"
---

# Windows Shell 命令规则（HACKSEEK run_command 工具专用）

本工具的 run_command 默认通过 `powershell.exe -NoProfile -NonInteractive -Command` 执行，
输出编码已强制 UTF-8。命令前缀 `cmd:` 时改用 cmd.exe /c 执行。

## 引号规则（最高频错误源）

PowerShell 里字符串用单引号（原样）或双引号（插值）：

```powershell
# 正确：路径用单引号，避免 $ 与空格问题
Get-Content 'C:\Program Files\App\config.json'

# 错误：双引号里 $foo 会被插值
Get-Content "C:\Users\$name\file"   # $name 为空时变成 C:\Users\\file

# 参数含空格传给原生命令时的经典坑：
#   PowerShell 会把整串引号传错。5.1 以下用 --% 停止解析：
cmd --% /c "dir C:\Program Files"
```

JSON 里写命令时（本工具参数是 JSON）注意转义：
- JSON 里 `\"` 是一个引号；PowerShell 内层再用单引号可完全避免嵌套。

## 退出码与错误判断

```powershell
$LASTEXITCODE   # 最近一个原生命令的退出码（exe/cmd）
$?              # 最近一条语句是否成功（PowerShell 层面）
# PowerShell 原生 cmdlet 失败不设 $LASTEXITCODE，用 try/catch：
try { Get-Item 'C:\不存在' -ErrorAction Stop } catch { $_.Exception.Message }
```

## 常用对应关系（Linux → Windows）

| Linux | Windows (PowerShell) |
|---|---|
| ls -la | Get-ChildItem -Force |
| cat / head / tail | Get-Content / -TotalCount N / -Tail N |
| grep | Select-String -Pattern |
| which | Get-Command <name> |
| kill -9 | Stop-Process -Id <pid> -Force |
| ps aux | Get-Process \| Format-Table |
| env \| grep X | Get-ChildItem env: \| Where-Object Name -like '*X*' |
| curl | Invoke-WebRequest / curl.exe（真 curl 自带） |
| wc -l | (Get-Content f).Count |
| find | Get-ChildItem -Recurse -Filter |
| sed -i | -replace 操作符 + Set-Content |

## 输出处理

- 对象管道：`Get-Process | Where-Object CPU -gt 10 | Select-Object -First 5`
- 原生命令输出是文本；PowerShell cmdlet 输出是对象，优先用对象过滤而非文本 grep
- 长输出截断自己控制：`| Out-String -Width 200 | Select-Object -First 1`
- JSON：`Invoke-RestMethod` 自动解析；`ConvertFrom-Json` 解析文本

## 本工具专用注意

1. 不要用交互式命令（会卡死）：`pause`、`ftp`、需要 stdin 的程序
2. 长时间命令必须给 timeout 参数（默认 120s，上限 600s）
3. 超时会连进程树一起 taskkill，正在写的文件可能损坏
4. 需要管理员权限的操作先测试是否已提权：`[Security.Principal.WindowsPrincipal]::new([Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)`
5. 路径永远用绝对路径或明确 cd；相对路径基于工具的 cwd
