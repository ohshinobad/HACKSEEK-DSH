---
disable-model-invocation: true
name: hs-windows-windows-cmd-vs-powershell-skill
description: "cmd.exe 与 PowerShell 的选择及 cmd 坑｜# cmd.exe 与 PowerShell 的选择及 cmd 坑"
metadata:
  tags: "cmd,exe,powershell,的选择及,windows,windows-cmd-vs-powershell,skill,md"
  category: "windows"
---

# cmd.exe 与 PowerShell 的选择及 cmd 坑

## 何时用 cmd（run_command 传 `cmd:` 前缀）

- 需要 cmd 内建语义：`for /f`、`if exist`、`setlocal`、批处理变量延迟
- 运行 .bat 批处理文件：`cmd: C:\path\to\script.bat`
- 依赖 cmd 特殊变量：`%ERRORLEVEL%` `%~dp0` `%CD%`
其余一律用默认 PowerShell——它功能更强、错误信息更好。

## cmd 经典坑（AI 最常犯）

```bat
:: 1. 变量在同一行不展开（延迟展开问题）
::    错误：if 1==1 ( set X=hello & echo %X% )   → 输出空
::    正确：
setlocal enabledelayedexpansion
if 1==1 ( set X=hello & echo !X! )

:: 2. %var% 在循环里永远取旧值，必须用 !var!

:: 3. 管道里的变量同理
:: 4. 引号嵌套：cmd 的转义是 ^ 和反斜杠无关
echo "he said ^"hi^""

:: 5. for 循环语法严格（空格敏感）
for /f "tokens=1,2" %a in ('dir /b') do @echo %a %b
:: 批处理文件里 %a 要写成 %%a
```

## 环境变量

```bat
set VAR=value          :: cmd 会话内生效（含尾部空格！等号后别留空格）
setx VAR value /m      :: 永久写入机器级（新进程才可见，当前会话看不到）
:: PowerShell 里：
$env:VAR = 'value'
[Environment]::SetEnvironmentVariable('VAR','value','Machine')  # 永久
```

## 命令链

```bat
cmd: a & b        :: a 完成后无条件执行 b
cmd: a && b       :: a 成功才执行 b
cmd: a || b       :: a 失败才执行 b
:: PowerShell 7 才支持 && ||；Windows 自带的 5.1 用：
cmd1; if ($?) { cmd2 }
```

## 判断文件/目录存在

```bat
cmd: if exist "C:\path\file.txt" (echo yes) else (echo no)
```
```powershell
Test-Path 'C:\path\file.txt'
Test-Path 'C:\path' -PathType Container   # 只判断目录
```

## 数字与比较

```powershell
# PowerShell：-eq -ne -gt -lt -ge -le（不是 == != > <）
if ($count -gt 10) { 'more' }
# 字符串比较默认不区分大小写：-ceq 区分大小写
```
