---
disable-model-invocation: true
name: hs-kali-kali-overview-bridge-skill
description: "Kali Linux 作战总览与 VM 桥接（机主有 Kali 虚拟机时的驱动方式）｜# Kali Linux 作战总览与 VM 桥接（机主有 Kali 虚拟机时的驱动方式）"
metadata:
  tags: "kali,linux,作战总览与,vm,桥接,机主有,虚拟机时的驱动方式,kali-overview-bridge,skill,md"
  category: "kali"
---

# Kali Linux 作战总览与 VM 桥接（机主有 Kali 虚拟机时的驱动方式）

## Kali 工具全景（按阶段）

| 阶段 | 核心工具 |
|---|---|
| 信息收集 | nmap, masscan, amass, sublist3r, theHarvester, recon-ng, maltego, sparrow |
| Web 漏洞 | burpsuite, sqlmap, nikto, gobuster, feroxbuster, ffuf, wpscan, nuclei |
| 漏洞利用 | metasploit(msfconsole), searchsploit, setoolkit, crackmapexec, impacket |
| 密码破解 | hydra, john, hashcat, cewl, crunch, ophcrack |
| 无线 | aircrack-ng 全家桶, wifite, hostapd-wpe, hcxtools |
| 后渗透 | linpeas, linux-exploit-suggester, mimikatz(Windows 目标), chisel, proxychains, empire |
| 逆向/取证 | ghidra, radare2, binwalk, volatility, exiftool, steghide |
| 报告 | cherrytree, faraday, pipal |

## 从 Windows 主机驱动 Kali VM（自动化核心模式）

### 1. 探测 Kali VM 是否可达

```powershell
# 依次尝试常见 VM 网段（VMware NAT: 192.168.x.x / VirtualBox Host-Only: 192.168.56.x）
Test-NetConnection 192.168.56.102 -Port 22
# 或扫描本机所在网段的 22 端口
nmap -p 22 --open 192.168.56.0/24   # 若主机装了 nmap
```

### 2. SSH 免交互驱动（自动化关键）

```powershell
# 首次：配置密钥（手动一次，之后全自动）
ssh-keygen -t ed25519 -f $env:USERPROFILE\.ssh\kali_key -N '""'
type $env:USERPROFILE\.ssh\kali_key.pub | ssh root@192.168.56.102 "mkdir -p ~/.ssh && cat >> ~/.ssh/authorized_keys"

# 之后全部自动化（BatchMode 禁止交互卡死，StrictHostKeyChecking 免首次确认）：
ssh -i ~/.ssh/kali_key -o BatchMode=yes -o StrictHostKeyChecking=no root@192.168.56.102 "nmap -sV -p- 10.0.0.5"
```

- 在本工具 run_command 里执行时注意超时：nmap 全端口可能 5-30 分钟 → timeout 给足
- 输出经 SSH 回传，长任务先落盘再取：`ssh ... "nmap -oN /tmp/s.txt ... ; tail -50 /tmp/s.txt"`

### 3. 文件往返

```powershell
scp -i ~/.ssh/kali_key C:\local\report.md root@192.168.56.102:/root/
scp -i ~/.ssh/kali_key root@192.168.56.102:/root/loot/* C:\local\loot\
```

### 4. 分工策略（主机 vs Kali）

| 任务 | 放哪里 | 原因 |
|---|---|---|
| 端口扫描 masscan/nmap 深扫 | Kali | 工具原生、Linux 网络栈更好 |
| HTTP 请求/脚本化探测 | 主机 | 本工具 http_request 直接可用 |
| 漏洞利用 msf/hydra | Kali | 只有 Kali 有全套 |
| 密码爆破 hashcat | Kali（或主机装版） | GPU 直通时更快 |
| 报告/整理 | 主机 | 会话/导出在本工具 |

## Kali 内部自动化习惯

```bash
# 输出统一落盘 /root/loot/<target>/，便于回传
mkdir -p /root/loot/target1
nmap -sV -oA /root/loot/target1/nmap-full 10.0.0.5

# 工具不存在时安装
apt update && apt install -y gobuster

# 别用交互式（msfconsole 交互）：改用资源脚本
msfconsole -r /root/loot/task.rc -q -x "exit"
# 或一键模块执行
msfconsole -q -x "use exploit/multi/http/xxx; set RHOSTS 10.0.0.5; run; exit"
```

## 判定流程（AI 决策用）

1. 主机测 `Test-NetConnection <候选IP> -Port 22` 探测 Kali → 通则确定桥接
2. 不通 → 全部任务在主机 PowerShell/http_request 完成，或建议用户启动 VM
3. 有 Kali：Linux 特有工具（msf/hydra/aircrack）走 SSH；其余优先本机工具
