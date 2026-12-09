---
disable-model-invocation: true
name: hs-windows-windows-network-skill
description: "Windows 网络 命令速查（侦察与诊断）｜# Windows 网络 命令速查（侦察与诊断）"
metadata:
  tags: "windows,网络,命令速查,侦察与诊断,windows-network,skill,md"
  category: "windows"
---

# Windows 网络 命令速查（侦察与诊断）

## 端口 / 连接

```powershell
# 监听端口（推荐，比 netstat 信息全）
Get-NetTCPConnection -State Listen | Select-Object LocalAddress, LocalPort, OwningProcess
# 等价 netstat：
netstat -ano | findstr LISTENING

# 端口连通测试（TCP）
Test-NetConnection 10.0.0.5 -Port 445
Test-NetConnection -ComputerName target.com -Port 443 -InformationLevel Quiet  # 只返回 True/False

# 根据端口找进程
Get-Process -Id (Get-NetTCPConnection -LocalPort 8080 -State Listen).OwningProcess
```

## 网络配置

```powershell
ipconfig /all                     # 完整适配器信息
Get-NetIPAddress -AddressFamily IPv4 | Select IPAddress, InterfaceAlias
Get-DnsClientServerAddress        # DNS
arp -a                            # ARP 缓存
route print                       # 路由表
Get-NetRoute -DestinationPrefix '0.0.0.0/0'   # 默认路由
```

## HTTP 请求

```powershell
# 用真 curl（Windows 10+ 自带 curl.exe，不是 alias！）
curl.exe -sS -o - -w "%{http_code}" https://target.com

# PowerShell 原生：
Invoke-WebRequest -Uri https://target.com -UseBasicParsing -TimeoutSec 15
Invoke-RestMethod -Uri https://api/target -Method Post -Body $json -ContentType 'application/json'

# 忽略证书错误（自签名）：
[ServerCertificateValidationCallback] = { $true }  # 仅测试环境
# 或加 -SkipCertificateCheck（PowerShell 6+）
```
注意：PowerShell 5.1 里 `curl` 是 Invoke-WebRequest 的别名！必须写 `curl.exe`。

## DNS / 主机发现

```powershell
Resolve-DnsName target.com          # A/CNAME/MX/TXT：-Type MX
nslookup -type=any target.com 8.8.8.8
ping -n 3 target.com                # -n 是次数（Linux 是 -c）
```

## 共享 / SMB

```powershell
net share                           # 本机共享
net view \\host                     # 远端共享（需权限）
Get-SmbShare                        # SMB 共享（管理员）
```

## 防火墙

```powershell
Get-NetFirewallRule -Enabled True | Select-Object -First 10 DisplayName, Direction, Action
New-NetFirewallRule -DisplayName 'Allow 8443' -Direction Inbound -LocalPort 8443 -Protocol TCP -Action Allow  # 需管理员
```

## 抓包 / 流量

```powershell
netsh trace start capture=yes tracefile=C:\temp\trace.etl   # 需管理员
pktmon start --capture --comp nics                            # Win10+ 内置抓包
```
