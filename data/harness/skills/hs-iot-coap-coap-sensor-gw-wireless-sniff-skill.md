---
disable-model-invocation: true
name: hs-iot-coap-coap-sensor-gw-wireless-sniff-skill
description: "[COAP] 传感器网关 设备 × CoAP × 无线嗅探｜# [COAP] 传感器网关 设备 × CoAP × 无线嗅探"
metadata:
  tags: "coap,传感器网关,设备,无线嗅探,iot,coap-sensor-gw-wireless-sniff,skill,md"
  category: "iot"
---

# [COAP] 传感器网关 设备 × CoAP × 无线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：传感器网关
- 攻击面：MQTT/CoAP 上行 + 传感下行
- 高危点：上行明文、下行节点克隆、时间同步 NTP 弱配置
- 预期产出：传感数据流

## 二、协议要点：CoAP（5683/udp）
- 暴露面：UDP 明文；/.well-known/core 可枚举资源树
- 常用工具：coap-client (libcoap) | nmap -sU -p5683 --script coap-resources
- 攻击面：GET /.well-known/core 枚举资源→操作 LED/继电器端点；DTLS PSK 弱密钥

## 三、技术方案：无线嗅探
对应协议抓包工具（KillerBee/Wireshark/rtl_433）→ 被动收集（入网瞬间最有价值）→ 分析明文字段与重放窗口

## 四、组合打法（CoAP × 传感器网关）
1. 用 ghidra 为主要分析工具；nmap 先确认 5683/udp 端口/服务暴露（coap-client (libcoap)）
2. 按「无线嗅探」流程操作；设备「传感器网关」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密包无法直接看 → 等配对/OTA 瞬间抓密钥
- 传感器网关 类设备的 CoAP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
