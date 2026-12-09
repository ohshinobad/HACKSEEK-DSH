---
name: kb-linux-priv
description: CVE/PoC 知识库 · Linux 本地提权与组件命令执行（35 条，含 WgpSec 上游同步）：PwnKit(2021-4034)、Dirty Pipe(2022-0847)、Baron Samedit(2021-3156)、fs_context(2022-0185)、nf_tables(2023-32233/2024-1086)、overlayfs(2021-3493/2023-0386)、GameOver(lay)(2023-2640)、sudoedit(2023-22809)、io_uring(2024-0582)，以及 Shellshock、Erlang/OTP SSH(2025-32433)、CUPS、Aria2、PHP-FPM 等组件面。每条都有 PoC；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# Linux 本地提权（35 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

拿到低权 shell（`www-data`、`nobody`、容器内 root）之后的固定动作：

```bash
uname -a; cat /etc/os-release; id; sudo -l 2>/dev/null; find / -perm -4000 -type f 2>/dev/null
dpkg -l | grep -E 'sudo|policykit|glibc' 2>/dev/null || rpm -qa | grep -E 'sudo|polkit|glibc'
```

**先看内核与 glibc/sudo/polkit 版本**，再对条目；别一上来就编译不认识的内核 exploit —— 崩机比提权更容易发生。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| ghostscript | 3 | 3 | 0 | 0 | `cve-2018-16509-ghostscript.md` GhostScript 沙箱绕过命令执行漏洞（CVE-2018-1… |
| imagemagick | 3 | 2 | 0 | 1 | `cve-2016-3714-imagemagick.md` ImageMagick Imagetragick 命令注入漏洞 |
| Linux kernel | 2 | 0 | 2 | 0 | `cve-2022-0185-fs-context-overflow.md` fs_context 堆溢出提权（legacy_parse_par… |
| Ubuntu Linux kernel（overlayfs） | 2 | 0 | 2 | 0 | `cve-2021-3493-ubuntu-overlayfs.md` Ubuntu overlayfs 本地提权（2021） |
| openssl | 2 | 1 | 0 | 1 | `cve-2014-0160-openssl.md` OpenSSL 心脏出血内存泄露漏洞 |
| sudo | 2 | 0 | 2 | 0 | `cve-2021-3156-baron-samedit.md` Baron Samedit（sudo 堆溢出提权） |
| uwsgi | 2 | 0 | 1 | 1 | `cve-2018-7490-uwsgi.md` uWSGI PHP目录穿越漏洞 |
| Linux kernel netfilter | 1 | 0 | 1 | 0 | `cve-2024-1086-nftables.md` nf_tables 释放后重用提权 |
| Linux kernel overlayfs | 1 | 0 | 1 | 0 | `cve-2023-0386-overlayfs.md` overlayfs copy-up 权限绕过提权 |
| Linux kernel（netfilter nf_tables） | 1 | 0 | 1 | 0 | `cve-2023-32233-nftables.md` nf_tables 释放后重用提权（2023） |
| Linux 内核 io_uring（IORING_OP_FIXED_FILES） | 1 | 0 | 1 | 0 | `cve-2024-0582-io-uring-uaf.md` Linux io_uring 本地提权（CVE-2024-0582） |
| aria2 | 1 | 1 | 0 | 0 | `aria2-rce-aria2.md` Aria2 RPC 任意文件写入漏洞 |
| bash | 1 | 1 | 0 | 0 | `cve-2014-6271-bash.md` Bash Shellshock 远程命令注入漏洞 |
| celery | 1 | 1 | 0 | 0 | `celery-celery3-redis-unauth-celery.md` Celery Redis未授权访问+Pickle反序列化漏洞 |
| cups-browsed | 1 | 1 | 0 | 0 | `cve-2024-47176-cups-browsed.md` CUPS cups-browsed 链式漏洞：未授权远程命令执行（… |
| erlang-otp | 1 | 1 | 0 | 0 | `cve-2025-32433-erlang-otp.md` Erlang/OTP SSH 未授权远程代码执行漏洞 |
| git | 1 | 1 | 0 | 0 | `cve-2017-8386-git.md` GIT-SHELL 沙盒绕过命令执行漏洞 |
| inetutils | 1 | 1 | 0 | 0 | `cve-2026-24061-inetutils.md` GNU InetUtils telnetd 参数注入认证绕过漏洞 |
| librsvg | 1 | 0 | 0 | 1 | `cve-2023-38633-librsvg.md` librsvg XInclude 文件包含漏洞 |
| libssh | 1 | 1 | 0 | 0 | `cve-2018-10933-libssh.md` libssh 服务端权限认证绕过漏洞 |
| opensmtpd | 1 | 1 | 0 | 0 | `cve-2020-7247-opensmtpd.md` OpenSMTPD 远程命令执行漏洞 |
| openssh | 1 | 0 | 0 | 1 | `cve-2018-15473-openssh.md` OpenSSH 用户名枚举漏洞 |
| polkit (pkexec) | 1 | 0 | 1 | 0 | `cve-2021-4034-pwnkit.md` PwnKit（polkit pkexec 本地提权） |
| rsync | 1 | 1 | 0 | 0 | `rsync-common-rsync.md` Rsync 未授权访问漏洞 |
| samba | 1 | 1 | 0 | 0 | `cve-2017-7494-samba.md` Samba 远程命令执行漏洞 |
| supervisor | 1 | 1 | 0 | 0 | `cve-2017-11610-supervisor.md` Supervisord XML-RPC 远程命令执行漏洞 |

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2026-24061-inetutils.md` | GNU InetUtils telnetd 参数注入认证绕过漏洞 | 连接到目标 telnetd 服务 |
| `cve-2025-32433-erlang-otp.md` | Erlang/OTP SSH 未授权远程代码执行漏洞 | 连接目标 SSH 端口，发送 SSH 版本协商 banner |
| `cve-2024-47176-cups-browsed.md` | CUPS cups-browsed 链式漏洞：未授权远程命令执行（CVE-2024-47176 + CVE-2024-… | 在攻击机启动恶意 IPP 服务器并发送 UDP 浏览包（poc.py 会同时完成这两步）。 |
| `cve-2020-29599-imagemagick.md` | ImageMagick PDF密码位置命令注入漏洞 | 准备包含恶意命令的 SVG 文件 |
| `cve-2020-7247-opensmtpd.md` | OpenSMTPD 远程命令执行漏洞 | 连接目标 SMTP 端口 |
| `cve-2019-6116-ghostscript.md` | GhostScript 沙箱绕过命令执行漏洞（CVE-2019-6116） | 构造包含恶意 PostScript 代码的图片文件 |
| `cve-2018-10933-libssh.md` | libssh 服务端权限认证绕过漏洞 | 使用 POC 脚本连接目标 SSH 服务 |
| `cve-2017-11610-supervisor.md` | Supervisord XML-RPC 远程命令执行漏洞 | 发送特制的 XML-RPC 请求 |
| `cve-2017-7494-samba.md` | Samba 远程命令执行漏洞 | 连接 Samba 共享 |
| `cve-2017-8386-git.md` | GIT-SHELL 沙盒绕过命令执行漏洞 | SSH 连接到目标服务器的 git 用户 |
| `cve-2014-0160-openssl.md` | OpenSSL 心脏出血内存泄露漏洞 | 使用 nmap 心脏出血检测脚本确认漏洞 |
| `cve-2014-6271-bash.md` | Bash Shellshock 远程命令注入漏洞 | 发送HTTP请求，在User-Agent或其他头部中注入payload |
| `aria2-rce-aria2.md` | Aria2 RPC 任意文件写入漏洞 | 使用RPC接口下载文件到计划任务目录 |
| `celery-celery3-redis-unauth-celery.md` | Celery Redis未授权访问+Pickle反序列化漏洞 | 发现消息中间件未授权访问（Redis默认端口6379） |
| `rsync-common-rsync.md` | Rsync 未授权访问漏洞 | 列出 rsync 模块 |

## 用这一页的方法

1. 容器里先确认权限：`capsh --print`、`cat /proc/self/status | grep Cap`。有 `CAP_SYS_ADMIN` 时优先查 `cgroup`/`overlayfs`/`mount` 路线，不必打内核 UAF。
2. 内核 exploit 会 panic；先在同类内核的实验机跑通，再决定是否对生产执行。
3. 提权成功后先落一个可复现的凭据（`sudo` 用户、`authorized_keys`），再清 exploit 文件。
