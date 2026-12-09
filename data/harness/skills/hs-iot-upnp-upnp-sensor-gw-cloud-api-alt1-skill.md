---
disable-model-invocation: true
name: hs-iot-upnp-upnp-sensor-gw-cloud-api-alt1-skill
description: "[UPNP] 传感器网关 设备 × UPnP/SSDP × 云端 API 滥用｜# [UPNP] 传感器网关 设备 × UPnP/SSDP × 云端 API 滥用"
metadata:
  tags: "upnp,传感器网关,设备,ssdp,云端,api,滥用,iot,upnp-sensor-gw-cloud-api-alt1,skill,md"
  category: "iot"
---

# [UPNP] 传感器网关 设备 × UPnP/SSDP × 云端 API 滥用

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：传感器网关
- 攻击面：MQTT/CoAP 上行 + 传感下行
- 高危点：上行明文、下行节点克隆、时间同步 NTP 弱配置
- 预期产出：传感数据流

## 二、协议要点：UPnP/SSDP（1900/udp）
- 暴露面：内网设备自描述
- 常用工具：nmap --script upnp-info |Miranda (UPnP 工具) | gupnp-av-cocoa
- 攻击面：SSDP M-SEARCH 枚举→拿 device.xml→外部 IP 暴露的 WAN 口 UPnP 转发滥用

## 三、技术方案：云端 API 滥用
抓 APP 流量（mitmproxy + 证书）→ 拿 API 端点与鉴权方式 → 测越权（改设备 ID/用户 ID）→ 批量枚举接口限流

## 四、组合打法（UPnP/SSDP × 传感器网关）
1. 用 nmap 为主要分析工具；nmap 先确认 1900/udp 端口/服务暴露（nmap --script upnp-info |Miranda (UPnP 工具)）
2. 按「云端 API 滥用」流程操作；设备「传感器网关」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「proto-reverse」云端 API 滥用流程做越权验证

## 五、防坑
- APP 有证书绑定（SSL Pinning）→ frida 绕过（ objection pinning-disable）
- 传感器网关 类设备的 UPnP/SSDP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
