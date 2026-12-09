---
disable-model-invocation: true
name: hs-iot-coap-coap-vehicle-cloud-api-skill
description: "[COAP] 车联网 TBox 设备 × CoAP × 云端 API 滥用｜# [COAP] 车联网 TBox 设备 × CoAP × 云端 API 滥用"
metadata:
  tags: "coap,车联网,tbox,设备,云端,api,滥用,iot,coap-vehicle-cloud-api,skill,md"
  category: "iot"
---

# [COAP] 车联网 TBox 设备 × CoAP × 云端 API 滥用

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：CoAP（5683/udp）
- 暴露面：UDP 明文；/.well-known/core 可枚举资源树
- 常用工具：coap-client (libcoap) | nmap -sU -p5683 --script coap-resources
- 攻击面：GET /.well-known/core 枚举资源→操作 LED/继电器端点；DTLS PSK 弱密钥

## 三、技术方案：云端 API 滥用
抓 APP 流量（mitmproxy + 证书）→ 拿 API 端点与鉴权方式 → 测越权（改设备 ID/用户 ID）→ 批量枚举接口限流

## 四、组合打法（CoAP × 车联网 TBox）
1. 用 frida 为主要分析工具；nmap 先确认 5683/udp 端口/服务暴露（coap-client (libcoap)）
2. 按「云端 API 滥用」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「proto-reverse」云端 API 滥用流程做越权验证

## 五、防坑
- APP 有证书绑定（SSL Pinning）→ frida 绕过（ objection pinning-disable）
- 车联网 TBox 类设备的 CoAP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
