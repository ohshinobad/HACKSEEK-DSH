---
disable-model-invocation: true
name: hs-iot-coap-coap-tv-wireless-sniff-alt1-skill
description: "[COAP] 智能电视/盒子 设备 × CoAP × 无线嗅探｜# [COAP] 智能电视/盒子 设备 × CoAP × 无线嗅探"
metadata:
  tags: "coap,智能电视,盒子,设备,无线嗅探,iot,coap-tv-wireless-sniff-alt1,skill,md"
  category: "iot"
---

# [COAP] 智能电视/盒子 设备 × CoAP × 无线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能电视/盒子
- 攻击面：ADB/UPnP/DIAL + 遥控协议
- 高危点：ADB 5555 开放→安装应用、DIAL 投屏滥用、遥控协议重放
- 预期产出：屏幕控制权

## 二、协议要点：CoAP（5683/udp）
- 暴露面：UDP 明文；/.well-known/core 可枚举资源树
- 常用工具：coap-client (libcoap) | nmap -sU -p5683 --script coap-resources
- 攻击面：GET /.well-known/core 枚举资源→操作 LED/继电器端点；DTLS PSK 弱密钥

## 三、技术方案：无线嗅探
对应协议抓包工具（KillerBee/Wireshark/rtl_433）→ 被动收集（入网瞬间最有价值）→ 分析明文字段与重放窗口

## 四、组合打法（CoAP × 智能电视/盒子）
1. 用 nmap 为主要分析工具；nmap 先确认 5683/udp 端口/服务暴露（coap-client (libcoap)）
2. 按「无线嗅探」流程操作；设备「智能电视/盒子」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密包无法直接看 → 等配对/OTA 瞬间抓密钥
- 智能电视/盒子 类设备的 CoAP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
