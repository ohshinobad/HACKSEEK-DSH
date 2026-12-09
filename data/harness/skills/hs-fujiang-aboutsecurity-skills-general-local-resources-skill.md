---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-general-local-resources-skill
description: "本地资源库导航｜本地资源库导航——字典库(Dic)、Payload 库、Doc 速查与 POC 搜索的结构和用法。当需要用 ffuf/spray/zombie/hydra 做目录爆破与密码喷洒、构造 SQLi/XSS/LFI/SSRF 等 Fuzz payload、或按 CVE 找现成 PoC 时使用。覆盖字典选型决策树、Payloa"
metadata:
  tags: "本地资源库导航,fujiang,aboutsecurity,skills,general,local-resources,skill,md,本地资源库导航——字典库,dic,payload,doc,速查与,poc,搜索的结构和用法,当需要用,ffuf,spray,zombie,hydra"
  category: "fujiang"
---

# 本地资源库导航

资源根目录（本机已安装，WgpSec AboutSecurity 上游语料 + 本地整理）：

```text
%DSH_HOME%\fujiang-skills\resources\AboutSecurity\
├─ Dic\        305 个字典文件（auth / port / web / regular / network）
├─ Payload\     88 个 payload 文件（15 个分类）
└─ Doc\          6 份速查：Cheatsheet / Checklist / default-credentials / glossary / report-writing / Skill-Benchmark-Guide
```

默认 `%DSH_HOME%` = `%USERPROFILE%\.dsh`，即：

```powershell
$R = "$env:USERPROFILE\.dsh\fujiang-skills\resources\AboutSecurity"
Get-ChildItem $R\Dic -Directory | Select-Object Name
```

> Linux 靶机/容器里如果按 /pentest 布局安装过同一套语料，路径就是 `/pentest/AboutSecurity/...`，目录结构完全一致；两条路径二选一，先用 `Test-Path` / `ls` 确认再拼命令。

## 📁 字典库 Dic/ — 目录爆破 / 密码爆破 / 参数 Fuzz

### 工具链

```powershell
# 1. 先确认字典存在（不存在就换路径，别硬拼）
Test-Path "$R\Dic\web\directory\common.txt"

# 2. 通用目录爆破（ffuf）
ffuf -u http://target/FUZZ -w "$R\Dic\web\directory\common.txt" -mc 200,301,302,401,403

# 3. spray / zombie 直接吃字典
spray -u http://target -d "$R\Dic\web\directory\common.txt"

# 4. 密码喷洒（先做用户枚举，避免锁定）
zombie -i 10.0.0.1 -m ssh -U "$R\Dic\auth\username\username-top100.txt" -P "$R\Dic\auth\password\password-top10.txt"
```

### 目录结构（实测文件数）

| 一级 | 子类 | 文件数 | 用途 |
|---|---|---|---|
| `Dic\web` | directory / file-backup / api-param / http / dns / upload / ctf / cms / webshell / errors / middleware | 140 | Web 面：目录、备份、参数、DNS、上传后缀 |
| `Dic\auth` | password / username / device-default / jwt / flask / credential-pair | 58 | 口令、用户名、设备默认口令、JWT 密钥、Flask secret |
| `Dic\port` | ssh / mysql / mssql / oracle / redis / postgresql / rdp / smb(svn) / weblogic / snmp / ftp / db2 / esxi / memcached / mongodb / pop3 / smtp / telnet / vnc | 63 | 各协议的账号口令与枚举字典 |
| `Dic\regular` | letter / number / address / keyword / seo | 36 | 生成器用的字符与词根，自定义掩码时用 |
| `Dic\network` | subdomain | 6 | 子域名字典 |

### 常用字典速查（行数已按实际文件核对）

| 场景 | 相对路径 | 行数 |
|---|---|---|
| 通用目录爆破 | `Dic\web\directory\common.txt` | 5379 |
| 后台路径 | `Dic\web\directory\admin-dir.txt` | 2167 |
| API 路径 | `Dic\web\directory\api.txt` | 342 |
| PHP 文件发现 | `Dic\web\directory\php\php.txt` | 48095 |
| PHP Top100 | `Dic\web\directory\php\top100-php.txt` | 94 |
| 密码 Top100 | `Dic\auth\password\password-top100.txt` | 172 |
| 管理员常见口令 | `Dic\auth\password\pass-admin.txt` | 586 |
| 账号:口令 对 | `Dic\auth\credential-pair.txt` | 701 |
| 备份文件后缀 | `Dic\web\file-backup\` | 12 个文件 |
| 子域名 | `Dic\web\dns\` | 3 个文件 |

### 决策树：该用哪个字典？

```text
目标是 Web 应用？
├─ CTF / 靶场（要快）      → Dic\web\ctf\uri.txt + param.txt（小而精）
├─ 找后台                   → Dic\web\directory\admin-dir.txt
├─ 找 API                   → Dic\web\directory\api.txt + api-param\
├─ 找备份/源码泄露          → Dic\web\file-backup\
├─ PHP 站                   → Dic\web\directory\php\php.txt（大）→ 先 top100-php.txt 试水
└─ 上传点后缀              → Dic\web\upload\

目标是认证服务？
├─ 有用户名列表             → Dic\auth\password\password-top100.txt（先 3-5 次，防锁定）
├─ 设备管理面（OA/防火墙）  → Dic\auth\device-default\
├─ JWT 弱密钥               → Dic\auth\jwt\jwt-secret.txt
└─ 单协议（22/1433/3306…）  → Dic\port\<协议>\

目标是大网段？
└─ 子域名先行：Dic\network\subdomain\ → 再 Dic\web\directory\common.txt
```

## 📁 Payload 库 — 漏洞验证 payload

```powershell
# 列出分类
Get-ChildItem "$R\Payload" -Directory | Select-Object Name

# 常用：SQLi 通用 payload / XSS 事件payload / LFI 穿越 / SSRF 协议
Get-Content "$R\Payload\sqli\payload.txt"
Get-Content "$R\Payload\sqli\sql-inj.md"     # 速查手册（含 WAF 绕过）
Get-Content "$R\Payload\xss\js-event.txt"
Get-Content "$R\Payload\lfi\traversal.txt"
```

### 分类对照（15 类）

| 分类 | 代表文件 | 说明 |
|---|---|---|
| `sqli` | payload.txt / payload-blind.txt / payload-mysql.txt / payload-mssql.txt / payload-oracle.txt / column.txt / table.txt / database.txt | 通用与分库 payload + 猜列名/表名 |
| `xss` | js-event.txt / js-function.txt / js-tag-full.txt / js-tag-half.txt / xss-payload1.txt | 按注入上下文选：属性/事件/整标签 |
| `lfi` | traversal.txt / linux.txt / linux-path.txt / windows.txt / java-path.txt / log.txt | 穿越与路径字典（配合日志包含） |
| `ssrf` | payload.txt | 内网地址、协议（gopher/dict/file）与云元数据 |
| `xxe` | xml.txt / xxe.md | 外部实体与外带写法 |
| `rce` | unix.txt / windows.txt / php.txt / java.txt / powershell.txt | 命令分隔符与回显技巧 |
| `reverse-shell` | bash.txt / python.txt / powershell.txt / upgrade.txt | 反弹 shell 与 TTY 升级 |
| `upload` | 1.php 变体（1.svg/1.html/1.pdf/1.doc/1.xlsx/1.zip）+ upload.html | 按白名单选载体（图片马/文档马） |
| `access-bypass` | xff-403.txt | 403/401 绕过的头与路径 |
| `cors` | cors.html / cors2.html | 跨域读取 PoC 页面 |
| `hpp` | hpp.txt | 参数污染 |
| `ssi` | payload.txt | SSI 注入 |
| `format` | hex/int/json/nullbyte/string.txt | 类型与编码变形 |
| `email` | email.txt | 邮件头注入 |
| `prompt-injection` | prompt.md | AI 目标的提示注入样本 |

## 📁 Doc/ 与 POC 检索

```powershell
# 速查与模板
Get-Content "$R\Doc\Cheatsheet.md"
Get-Content "$R\Doc\Checklist.zh-cn.md"        # 检查清单（按目标类型）
Get-Content "$R\Doc\default-credentials.md"    # 设备默认口令
Get-Content "$R\Doc\report-writing.md"         # 报告写法

# 按 CVE 找现成 PoC：知识库（本地）
#   kb_match(port, banner) → 返回条目文件名
#   skill(kb-java-web / kb-cloud-container / …) → 读条目里的 PoC
# 技能库里还有按产品/手法写的方法论：skill_search("CVE-2024-3400") / skill_search("log4shell")
```

## ⚠️ 常见坑

| 现象 | 原因 | 处理 |
|---|---|---|
| `找不到路径 ...\Dic\web\directory\common.txt` | 用了 Linux 的 `/pentest` 路径 | 先 `Test-Path`，Windows 下用 `$R`；容器/靶机用 `/pentest` |
| ffuf 刷出一堆 200 | 软 404 / 通配符 | 加 `-ac` 自动校准，或先 `-fs <响应长度>` 过滤 |
| 密码喷洒把账号锁了 | 没有先查锁定策略 | 先 `nxc smb --pass-pol`，每账号 ≤3 次 |
| PHP 大字典扫到一半超时 | 48095 行字典太重 | 先 `top100-php.txt`，命中再加 `php.txt` 精确扫 |
| PowerShell 里中文 payload 乱码 | 控制台代码页非 UTF-8 | `chcp 65001`，或把 payload 写文件再 `--data-binary "@file"` |
| 字典里有 CRLF 导致 ffuf 匹配不到 | 文件是 CRLF | `-w` 前先 `Get-Content ... | Set-Content -NoNewline` 规整 |

## 与其他 Skill 的衔接

- 目录爆破：`dirsearch-fuzz` / `ffuf-fuzz` / `spray-dir-brute`（字典路径从本页取）
- 密码爆破：`hydra-brute` / `zombie-brute` / `cred-spray`（先枚举用户名，再喷洒）
- Payload 使用场景：`sql-injection-methodology`、`xss-methodology`、`lfi-rfi-methodology`、`ssrf-methodology`、`xxe-injection-methodology`
- 漏洞条目：`kb_match` + `kb-*` 分类（PoC 与判据在条目里）；报告：`report-generate`
