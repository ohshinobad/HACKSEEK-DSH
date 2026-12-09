---
disable-model-invocation: true
name: hs-kali-kali-recon-tools-skill
description: "Kali 侦察工具集（nmap 深度 / masscan / 子域名 / OSINT）｜# Kali 侦察工具集（nmap 深度 / masscan / 子域名 / OSINT）"
metadata:
  tags: "kali,侦察工具集,nmap,深度,masscan,子域名,osint,kali-recon-tools,skill,md"
  category: "kali"
---

# Kali 侦察工具集（nmap 深度 / masscan / 子域名 / OSINT）

## nmap（最常用，参数要精准）

```bash
# 快速 Top1000 + 服务版本
nmap -sV --top-ports 1000 -oA /loot/nmap-top 10.0.0.5

# 全端口 TCP SYN（推荐，快且准）
nmap -sS -p- --min-rate 3000 -oA /loot/nmap-full 10.0.0.5

# UDP 关键端口（慢，只扫常用）
nmap -sU --top-ports 50 10.0.0.5

# 服务+脚本探测（漏洞类）
nmap -sV -sC -p 80,443,8080 --script vuln 10.0.0.5
nmap -p 445 --script smb-vuln-* 10.0.0.5        # SMB 漏洞族
nmap -p 21 --script ftp-anon,ftp-bounce 10.0.0.5

# 主机发现（内网存活）
nmap -sn 10.0.0.0/24
nmap -sn -PR 10.0.0.0/24                        # ARP 扫（同网段最准）
```
记忆点：`-sS` 隐蔽 SYN、`-sV` 版本、`-sC` 默认脚本、`-Pn` 跳过 ping（防火墙环境必加）、
`-oA` 三格式落盘、`--min-rate` 提速、`--open` 只显示开放。

## masscan（超大规模段）

```bash
masscan -p1-65535 10.0.0.0/8 --rate 10000 -oG /loot/masscan.gnmp
# 先 masscan 找开放 → 再 nmap 精扫版本（组合拳）
nmap -sV -p <从masscan得到的端口列表> -iL hosts.txt
```

## 子域名 / 资产

```bash
amass enum -d target.com -o /loot/amass.txt
sublist3r -d target.com -o /loot/subs.txt
theHarvester -d target.com -b crtsh,bing -f /loot/osint.html
# 狂暴模式（证书透明 + DNS 爆破组合）：
amass enum -brute -d target.com -o /loot/amass-all.txt
```

## 目录爆破（配合 Web 阶段）

```bash
gobuster dir -u http://target -w /usr/share/wordlists/dirb/common.txt -x php,html,bak -t 30 -o /loot/gobuster.txt
feroxbuster -u http://target -w /usr/share/seclists/Discovery/Web-Content/raft-medium-directories.txt -t 40
# DNS 爆破：
gobuster dns -d target.com -w /usr/share/seclists/Discovery/DNS/subdomains-top1million-5000.txt
```

## OSINT 一站式

```bash
recon-ng                    # 交互式（用 marketplace 安装模块后 run）
dnsrecon -d target.com -t std,brt -d /loot
exiftool *.jpg              # 图片元数据（内网路径/用户名）
```

## 误报防控（侦察阶段）

- nmap 显示 open|filtered ≠ 开放，需针对性确认（连一次端口）
- masscan 高速扫描有丢包 → 结果必须 nmap 复核
- 子域名收集结果需解析验证（`host sub.target.com` 或 dig），死域名剔除
- Web 目录爆破的软 404：用 -w 自定义或观察响应长度聚类排除
