---
disable-model-invocation: true
name: hs-iot-upnp-upnp-sensor-gw-web-panel-skill
description: "[UPNP] 传感器网关 设备 × UPnP/SSDP × Web 面板渗透｜# [UPNP] 传感器网关 设备 × UPnP/SSDP × Web 面板渗透"
metadata:
  tags: "upnp,传感器网关,设备,ssdp,web,面板渗透,iot,upnp-sensor-gw-web-panel,skill,md"
  category: "iot"
---

# [UPNP] 传感器网关 设备 × UPnP/SSDP × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：传感器网关
- 攻击面：MQTT/CoAP 上行 + 传感下行
- 高危点：上行明文、下行节点克隆、时间同步 NTP 弱配置
- 预期产出：传感数据流

## 二、协议要点：UPnP/SSDP（1900/udp）
- 暴露面：内网设备自描述
- 常用工具：nmap --script upnp-info |Miranda (UPnP 工具) | gupnp-av-cocoa
- 攻击面：SSDP M-SEARCH 枚举→拿 device.xml→外部 IP 暴露的 WAN 口 UPnP 转发滥用

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（UPnP/SSDP × 传感器网关）
1. 用 nmap 为主要分析工具；nmap 先确认 1900/udp 端口/服务暴露（nmap --script upnp-info |Miranda (UPnP 工具)）
2. 按「Web 面板渗透」流程操作；设备「传感器网关」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 传感器网关 类设备的 UPnP/SSDP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
