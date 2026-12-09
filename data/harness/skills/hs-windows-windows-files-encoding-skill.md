---
disable-model-invocation: true
name: hs-windows-windows-files-encoding-skill
description: "Windows 文件操作与编码 速查｜# Windows 文件操作与编码 速查"
metadata:
  tags: "windows,文件操作与编码,速查,windows-files-encoding,skill,md"
  category: "windows"
---

# Windows 文件操作与编码 速查

## 查找

```powershell
# 按名（递归）
Get-ChildItem C:\target -Recurse -Filter '*.config' -File -ErrorAction SilentlyContinue

# 按内容（递归 grep）
Get-ChildItem C:\src -Recurse -Include *.py,*.js | Select-String -Pattern 'password\s*=' -List

# 最近修改
Get-ChildItem C:\logs -Recurse -File | Sort-Object LastWriteTime -Descending | Select-Object -First 10

# 大文件
Get-ChildItem C:\ -Recurse -File -ErrorAction SilentlyContinue |
  Sort-Object Length -Descending | Select-Object -First 10 FullName, @{n='MB';e={[math]::Round($_.Length/1MB,1)}}
```

## 读写

```powershell
Get-Content 'f.txt' -TotalCount 20        # 头 20 行
Get-Content 'f.log' -Tail 100 -Wait       # 尾部跟踪（类似 tail -f）
Get-Content 'f.txt' | Select-Object -Skip 100 -First 50   # 第 101-150 行

Set-Content 'out.txt' $text -Encoding UTF8
Add-Content 'log.txt' 'new line'
'line' | Out-File 'f.txt' -Append -Encoding utf8

# 带行号读：
$i=0; Get-Content f.txt | ForEach-Object { $i++; "{0,5}| {1}" -f $i, $_ }
```

## 编码（Windows 乱码根源）

```powershell
# 检测编码：中文文件常是 GBK；PowerShell 5.1 的 Out-File 默认 UTF-16LE！
Get-Content 'f.txt' -Encoding Default     # 系统默认（中文系统=GBK）
[IO.File]::ReadAllText($path, [Text.Encoding]::GetEncoding(936))   # 强制 GBK
[IO.File]::ReadAllText($path)             # .NET 默认 UTF-8（带 BOM 检测）

# 转码 GBK → UTF-8：
$gbk = [Text.Encoding]::GetEncoding(936)
[IO.File]::WriteAllText($dst, [IO.File]::ReadAllText($src, $gbk), [Text.Encoding]::UTF8)
```
写文件给本工具 read_file 读取时，统一用 UTF-8。

## 复制 / 移动 / 删除

```powershell
Copy-Item src dst -Recurse -Force
Move-Item src dst
Remove-Item dir -Recurse -Force           # 删目录必须 -Recurse；只读文件加 -Force
robocopy A B /E /COPY:DAT /DCOPY:DAT /R:1 /W:1 /MT:16   # 大目录首选；exit<8 都算成功
```
robocopy 退出码：0-7 是成功（1=有文件复制），≥8 才是失败——不要把非零当错误！

## 权限 / 属性 / 链接

```powershell
Get-Acl f.txt | Format-List
attrib +h file                            # 隐藏
New-Item -ItemType SymbolicLink -Path lnk -Value target   # 符号链接（需开发者模式/管理员）
New-Item -ItemType Junction -Path lnk -Value target       # 目录联接（无需管理员）
```

## 长路径（>260 字符）

```powershell
# 前缀 \\?\ 绕过 MAX_PATH：
[IO.Directory]::GetFiles('\\?\C:\very\deep\path')
# 或注册表开启长路径支持（需管理员）：
Set-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\FileSystem' LongPathsEnabled 1
```

## 哈希

```powershell
Get-FileHash f.exe -Algorithm SHA256     # MD5/SHA1/SHA256
```
