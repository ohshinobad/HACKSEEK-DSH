---
disable-model-invocation: true
name: hs-iot-thread-matter-thread-matter-drone-wireless-sniff-skill
description: "[THREAD-MATTER] 无人机 设备 × Thread/Matter × 无线嗅探｜# [THREAD-MATTER] 无人机 设备 × Thread/Matter × 无线嗅探"
metadata:
  tags: "thread-matter,无人机,设备,thread,matter,无线嗅探,iot,thread-matter-drone-wireless-sniff,skill,md"
  category: "iot"
---

# [THREAD-MATTER] 无人机 设备 × Thread/Matter × 无线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：无人机
- 攻击面：WiFi 遥控链路 + GPS
- 高危点：WiFi 遥控未加密（Kali 抓包重放）、GPS 欺骗、APP 云 API
- 预期产出：链路参数、航点

## 二、协议要点：Thread/Matter（6LowPAN）
- 暴露面：新智能家居标准
- 常用工具：otbr (OpenThread Border Router) | Matter 控制器
- 攻击面：Matter 配对码泄露（打印在包装/二维码）→ 未授权配对；Thread 边界路由设备枚举

## 三、技术方案：无线嗅探
对应协议抓包工具（KillerBee/Wireshark/rtl_433）→ 被动收集（入网瞬间最有价值）→ 分析明文字段与重放窗口

## 四、组合打法（Thread/Matter × 无人机）
1. 用 scapy 为主要分析工具；nmap 先确认 6LowPAN 端口/服务暴露（otbr (OpenThread Border Router)）
2. 按「无线嗅探」流程操作；设备「无人机」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密包无法直接看 → 等配对/OTA 瞬间抓密钥
- 无人机 类设备的 Thread/Matter 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
