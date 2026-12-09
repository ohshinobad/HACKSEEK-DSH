---
disable-model-invocation: true
name: hs-windows-windows-common-mistakes-skill
description: "AI 在 Windows 下的高频命令错误清单（写命令前自查）｜# AI 在 Windows 下的高频命令错误清单（写命令前自查）"
metadata:
  tags: "ai,windows,下的高频命令错误清单,写命令前自查,windows-common-mistakes,skill,md"
  category: "windows"
---

# AI 在 Windows 下的高频命令错误清单（写命令前自查）

本清单来自真实失败案例。写命令前对照一遍，可消除绝大多数报错。

## 1. grep/sed/awk/cat 等直接拿来用
❌ `cat file | grep -i error | awk '{print $2}'`
✅ PowerShell 等价：`Get-Content file | Select-String error`
（Windows 无这些 GNU 工具；要么换 PS 原生，要么装了 Git 才有 bash 工具集）

## 2. PowerShell 5.1 的 `&&` / `||`
❌ `cd C:\app && npm install`   （5.1 解析直接报错）
✅ `Set-Location C:\app; npm install` 或 `npm install; if ($LASTEXITCODE -eq 0) { ... }`

## 3. curl 别名陷阱
❌ `curl -I https://x.com`      （5.1 里 curl=Invoke-WebRequest，参数全错）
✅ `curl.exe -I https://x.com`

## 4. 路径分隔符与引号
❌ 正斜杠拼 Windows API 路径传给不兼容的程序
✅ 反斜杠 + 单引号：'C:\Program Files\App\x.exe'
❌ 路径含空格不加引号
✅ & 'C:\Program Files\App\x.exe' （调用操作符运行带空格路径）

## 5. 交互式命令卡死
❌ pause / ftp / ssh 无 -o BatchMode / python 无输入直接 read()
✅ 一切命令必须非交互、可超时

## 6. 编码踩坑
- 中文系统 cmd 默认 GBK：批处理含 UTF-8 文本会乱码 → 用 PowerShell 或 chcp 65001
- PowerShell 5.1 `>` 重定向默认 UTF-16LE → 明确 `-Encoding UTF8`
- 读 GBK 文件用 `-Encoding Default`

## 7. 杀进程只杀一半
❌ Stop-Process 杀 Electron 主进程，子进程残留
✅ `taskkill /PID <pid> /T /F`

## 8. 把 robocopy 非零退出当失败
✅ robocopy 退出码 0-7 都是成功；只有 ≥8 失败

## 9. 通配符行为差异
❌ PowerShell 里 `Get-ChildItem *.md` 只匹配当前层（OK），但
   `Remove-Item *.md` 在 5.1 会尝试删除 .markdown
✅ 用 `-Filter *.md` 或 `-Include *.md` 配合 -Recurse 明确语义

## 10. 环境变量作用域误解
- $env:X 只改当前进程；setx 只影响"以后"的进程
- 在本工具的单次 run_command 里 set 的变量不影响下一次调用

## 11. 服务名 vs 显示名
❌ `Get-Service "Windows Update"`（那是 DisplayName）
✅ `Get-Service wuauserv` 或 `Get-Service -DisplayName 'Windows Update'`

## 12. 管理员操作未提权
服务安装、注册表 HKLM 写、防火墙规则、schtasks /ru SYSTEM —— 先检测提权状态
（见 windows-admin-registry 技能），不是管理员就报告，不要重试到超时。

## 13. 数字比较语法
❌ `if ($a > 10)`（这是重定向！）
✅ `if ($a -gt 10)`

## 14. 调用带空格的可执行文件
❌ `C:\Program Files\App\tool.exe args`   （把 Program 当命令）
✅ `& 'C:\Program Files\App\tool.exe' args`

## 15. 递归删除忘记 -Recurse / -Force
❌ Remove-Item dir（有子项时报确认卡住）
✅ `Remove-Item dir -Recurse -Force -ErrorAction SilentlyContinue`
