---
name: kb-edge-device
description: CVE/PoC 知识库 · 边界设备与远程运维（48 条，含 WgpSec 上游同步）：PAN-OS(2024-3400/CVE-2024-0012)、Ivanti(2023-46805+2024-21887)、Pulse Secure(2019-11510)、Citrix ADC(2019-19781)、FortiOS(2018-13379/2020-12812/2022-40684)、F5 BIG-IP(2020-5902/2021-22986/2022-1388)、Check Point(2024-24919)、FortiManager(2024-47575)，以及 Cisco/H3C/锐捷/深信服/安恒/大华/海康/浪潮/GoAhead/AppWeb/Webmin 等设备面。每条都有 PoC；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# 边界设备 / VPN / 负载均衡（48 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

这类目标的价值不在单机权限，而在**会话与凭据**：SSL VPN 的内存里活着所有人的令牌，ADC 的配置里躺着后端地址与证书，防火墙的管理面往往直通内网核心。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| cisco | 3 | 2 | 1 | 0 | `cve-2020-3331-cisco.md` Cisco RV110W/RV215W 缓冲区溢出远程代码执行 |
| webmin | 3 | 2 | 1 | 0 | `cve-2019-15107-webmin.md` Webmin 远程命令执行漏洞 |
| goahead | 2 | 2 | 0 | 0 | `cve-2017-17562-goahead.md` GoAhead 远程命令执行漏洞 |
| h3c | 2 | 2 | 0 | 0 | `h3c-secpath-login-h3c.md` H3C SecPath 堡垒机 任意用户登录漏洞 |
| nsfocus | 2 | 2 | 0 | 0 | `nsfocus-sas-login-nsfocus.md` 绿盟 SAS 堡垒机 任意用户登录漏洞 |
| ruijie | 2 | 1 | 1 | 0 | `ruijie-eg-rce-ruijie.md` 锐捷 EG 易网关 cli.php 远程命令执行漏洞 |
| sangfor | 2 | 2 | 0 | 0 | `sangfor-ad-login-rce-sangfor.md` 深信服应用交付管理系统 login 远程命令执行漏洞 |
| Check Point Quantum Security Gateway / CloudGuard（开启 IPSec VPN 或移动访问） | 1 | 1 | 0 | 0 | `cve-2024-24919-checkpoint-quantum.md` Check Point Quantum 安全网关任意文件读（CVE… |
| Citrix NetScaler ADC / Gateway | 1 | 1 | 0 | 0 | `cve-2019-19781-citrix-path-traversal.md` Citrix ADC 路径穿越 → 模板注入 RCE |
| F5 BIG-IP (iControl REST) | 1 | 1 | 0 | 0 | `cve-2022-1388-f5-icontrol.md` F5 BIG-IP iControl REST 认证绕过 → 命令… |
| F5 BIG-IP / BIG-IQ（iControl REST） | 1 | 1 | 0 | 0 | `cve-2021-22986-f5-icontrol.md` F5 iControl REST 未授权 RCE（2021 变体） |
| F5 BIG-IP（TMUI 管理面） | 1 | 1 | 0 | 0 | `cve-2020-5902-f5-tmui.md` F5 BIG-IP TMUI 未授权 RCE（..;/ 路径穿越） |
| Fortinet FortiClient EMS 7.0 / 7.2 | 1 | 1 | 0 | 0 | `cve-2023-48788-forticlient-ems-sqli.md` FortiClient EMS SQL 注入 → 未认证 RCE（… |
| Fortinet FortiManager / FortiManager Cloud | 1 | 1 | 0 | 0 | `cve-2024-47575-fortimanager-fortijump.md` FortiManager 未认证 RCE（FortiJump，CV… |
| Fortinet FortiOS | 1 | 0 | 1 | 0 | `cve-2020-12812-fortios-2fa-case-bypass.md` FortiOS SSL VPN 双因素绕过（用户名大小写） |
| Fortinet FortiOS (SSL VPN web portal) | 1 | 1 | 0 | 0 | `cve-2018-13379-fortinet-fortios.md` FortiOS SSL VPN 路径穿越（凭据读取） |
| Fortinet FortiOS / FortiProxy | 1 | 1 | 0 | 0 | `cve-2022-40684-fortios-auth-bypass.md` FortiOS / FortiProxy 管理面认证绕过（假 Fo… |
| Fortra GoAnywhere MFT | 1 | 1 | 0 | 0 | `cve-2024-0204-goanywhere-auth-bypass.md` GoAnywhere MFT 认证绕过 → 新建管理员（CVE-2… |
| Ivanti Connect Secure (原 Pulse Secure) / Policy Secure | 1 | 1 | 0 | 0 | `cve-2023-46805-2024-21887-ivanti.md` Ivanti Connect Secure 认证绕过 + 命令注入… |
| Ivanti Endpoint Manager Mobile（原 MobileIron） | 1 | 1 | 0 | 0 | `cve-2023-35078-ivanti-epmm-auth-bypass.md` Ivanti EPMM 认证绕过（CVE-2023-35078） |
| Palo Alto Networks PAN-OS (GlobalProtect) | 1 | 1 | 0 | 0 | `cve-2024-3400-panos-globalprotect.md` PAN-OS GlobalProtect 命令注入 |
| Palo Alto PAN-OS（GlobalProtect / 管理界面） | 1 | 1 | 0 | 0 | `cve-2024-0012-panos-auth-bypass.md` PAN-OS 管理面认证绕过 → root RCE（CVE-202… |
| Pulse Secure Connect Secure / Policy Secure | 1 | 1 | 0 | 0 | `cve-2019-11510-pulse-secure-file-read.md` Pulse Secure 任意文件读取（凭据与会话） |
| anheng | 1 | 1 | 0 | 0 | `anheng-gateway-rce-anheng.md` 安恒明御安全网关 aaa_portal_auth_local_su… |
| appweb | 1 | 0 | 1 | 0 | `cve-2018-8715-appweb.md` AppWeb 认证绕过漏洞 |
| citrix | 1 | 1 | 0 | 0 | `cve-2023-4966-citrix.md` Citrix NetScaler ADC/Gateway 信息泄露… |
| dahua | 1 | 1 | 0 | 0 | `dahua-smart-park-upload-dahua.md` 大华智慧园区综合管理平台 user_save.action 未授权… |
| dns | 1 | 0 | 0 | 1 | `dns-dns-zone-transfer-dns.md` DNS 域传送漏洞 |
| hikvision | 1 | 1 | 0 | 0 | `cve-2021-36260-hikvision.md` 海康威视摄像头命令注入漏洞 |
| huawei | 1 | 1 | 0 | 0 | `cve-2017-17215-huawei.md` 华为 HG532 远程命令执行 |
| inspur | 1 | 1 | 0 | 0 | `cve-2020-21224-inspur.md` 浪潮 ClusterEngine V4.0 远程命令执行漏洞 |
| mini_httpd | 1 | 0 | 0 | 1 | `cve-2018-18778-mini-httpd.md` mini_httpd 任意文件读取漏洞 |
| nostromo | 1 | 1 | 0 | 0 | `cve-2019-16278-nostromo.md` Nostromo nhttpd 目录遍历远程代码执行 |
| ntopng | 1 | 0 | 1 | 0 | `cve-2021-28073-ntopng.md` ntopng权限绕过漏洞 |
| roxy-wi | 1 | 1 | 0 | 0 | `cve-2022-31137-roxy-wi.md` Roxy-WI options.py 远程命令执行漏洞 |
| sangfor-ngaf | 1 | 1 | 0 | 0 | `sangfor-ngaf-rce-sangfor-ngaf.md` 深信服 NGAF 下一代防火墙 login.cgi 远程命令执行漏洞 |
| sunlogin | 1 | 1 | 0 | 0 | `cnvd-2022-10270-sunlogin.md` 向日葵远程控制软件 远程命令执行漏洞 |
| topsec | 1 | 1 | 0 | 0 | `topsec-topapp-rce-topsec.md` 天融信 TopApp-LB 负载均衡系统远程命令执行漏洞 |
| zeroshell | 1 | 1 | 0 | 0 | `cve-2019-12725-zeroshell.md` ZeroShell 3.9.0 远程命令执行漏洞 |

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2024-0012-panos-auth-bypass.md` | PAN-OS 管理面认证绕过 → root RCE（CVE-2024-0012 + CVE-2024-9474） | /php/ztp_gate.php?PanGPSRunning=true 绕过认证 → 用 /php/u |
| `cve-2024-0204-goanywhere-auth-bypass.md` | GoAnywhere MFT 认证绕过 → 新建管理员（CVE-2024-0204） | /goanywhere/images/..;/wizard/InitialAccountSetup.xh |
| `cve-2024-24919-checkpoint-quantum.md` | Check Point Quantum 安全网关任意文件读（CVE-2024-24919） | POST /clients/MyCRL 的 a 参数读任意文件 |
| `cve-2024-3400-panos-globalprotect.md` | PAN-OS GlobalProtect 命令注入 | - |
| `cve-2024-47575-fortimanager-fortijump.md` | FortiManager 未认证 RCE（FortiJump，CVE-2024-47575） | FGFM（541）协议未认证注册 → 下发脚本 |
| `cve-2023-35078-ivanti-epmm-auth-bypass.md` | Ivanti EPMM 认证绕过（CVE-2023-35078） | /mifs/aad/api/v2/admins/users 未授权 |
| `cve-2023-46805-2024-21887-ivanti.md` | Ivanti Connect Secure 认证绕过 + 命令注入（串联） | - |
| `cve-2023-48788-forticlient-ems-sqli.md` | FortiClient EMS SQL 注入 → 未认证 RCE（CVE-2023-48788） | /api/v1/fortitray/installer 的 multipart 字段注入 |
| `cve-2023-4966-citrix.md` | Citrix NetScaler ADC/Gateway 信息泄露漏洞（Citrix Bleed） | 向 /oauth/idp/.well-known/openid-configuration 发送超长 H |
| `cve-2022-1388-f5-icontrol.md` | F5 BIG-IP iControl REST 认证绕过 → 命令执行 | - |
| `cve-2022-31137-roxy-wi.md` | Roxy-WI options.py 远程命令执行漏洞 | 向 /app/options.py 发送 POST 请求 |
| `cve-2022-40684-fortios-auth-bypass.md` | FortiOS / FortiProxy 管理面认证绕过（假 Forwarded 头） | Forwarded: for="127.0.0.1" 冒充本地 |
| `cve-2021-1497-cisco.md` | Cisco HyperFlex HX 远程命令执行漏洞 | 确认目标为 Cisco HyperFlex HX 设备 |
| `cve-2021-22986-f5-icontrol.md` | F5 iControl REST 未授权 RCE（2021 变体） | POST /mgmt/tm/util/bash 带假 token |
| `cve-2021-36260-hikvision.md` | 海康威视摄像头命令注入漏洞 | 确认目标为海康威视设备（通过指纹识别） |
| `cve-2021-42342-goahead.md` | GoAhead 环境变量注入RCE漏洞 | 编写恶意动态链接库 |
| `cve-2020-21224-inspur.md` | 浪潮 ClusterEngine V4.0 远程命令执行漏洞 | 向 /login 接口发送 POST 请求 |
| `cve-2020-35606-webmin.md` | Webmin 远程命令执行 | 登录 Webmin |
| `cve-2020-5902-f5-tmui.md` | F5 BIG-IP TMUI 未授权 RCE（..;/ 路径穿越） | /tmui/login.jsp/..;/tmui/locallb/workspace/tmshCmd.j |
| `cve-2019-11510-pulse-secure-file-read.md` | Pulse Secure 任意文件读取（凭据与会话） | /dana-na/../dana/html5acc/guacamole/ 穿越 |
| `cve-2019-12725-zeroshell.md` | ZeroShell 3.9.0 远程命令执行漏洞 | 确认目标为 ZeroShell 系统 |
| `cve-2019-16278-nostromo.md` | Nostromo nhttpd 目录遍历远程代码执行 | 构造包含 %0d 编码的目录遍历路径 |
| `cve-2019-19781-citrix-path-traversal.md` | Citrix ADC 路径穿越 → 模板注入 RCE | - |
| `cve-2018-13379-fortinet-fortios.md` | FortiOS SSL VPN 路径穿越（凭据读取） | - |
| `cve-2017-17215-huawei.md` | 华为 HG532 远程命令执行 | 确认目标为华为 HG532 路由器 |
| `anheng-gateway-rce-anheng.md` | 安恒明御安全网关 aaa_portal_auth_local_submit 远程命令执行漏洞 | 确认目标为安恒明御安全网关 |
| `cnvd-2022-10270-sunlogin.md` | 向日葵远程控制软件 远程命令执行漏洞 | 扫描目标 40000-65535 端口范围找到向日葵 Web 服务 |
| `dahua-smart-park-upload-dahua.md` | 大华智慧园区综合管理平台 user_save.action 未授权用户创建及文件上传漏洞 | 确认目标为大华智慧园区综合管理平台 |
| `h3c-secpath-login-h3c.md` | H3C SecPath 堡垒机 任意用户登录漏洞 | 确认目标为 H3C SecPath 运维审计系统 |
| `nsfocus-sas-login-nsfocus.md` | 绿盟 SAS 堡垒机 任意用户登录漏洞 | 确认目标为绿盟 SAS 堡垒机 |
| `ruijie-eg-rce-ruijie.md` | 锐捷 EG 易网关 cli.php 远程命令执行漏洞 | 确认目标为锐捷 EG 易网关 |
| `sangfor-ad-login-rce-sangfor.md` | 深信服应用交付管理系统 login 远程命令执行漏洞 | 向 /rep/login 发送 POST 请求 |
| `sangfor-ngaf-rce-sangfor-ngaf.md` | 深信服 NGAF 下一代防火墙 login.cgi 远程命令执行漏洞 | 确认目标为深信服 NGAF 下一代防火墙 |
| `topsec-topapp-rce-topsec.md` | 天融信 TopApp-LB 负载均衡系统远程命令执行漏洞 | 访问 enabletooldebug.php 接口 |

## 用这一页的方法

1. **先认设备再打洞**：登录页特征 + 版本接口，别把 PAN-OS 的 PoC 打到 FortiGate 上。
2. 设备类目标优先做**只读取证**（配置导出、会话表），破坏性利用（改策略、删证书）放最后。
3. 打之前确认是否在生产链路：VPN/ADC 一旦崩，整条业务断。选低峰窗口，先在不影响的节点验。
4. 拿到设备后第一件事：导配置（含本地账号与哈希）、抓 `sslvpn_websession` / `SESSID` 表，用来横向到内网。
