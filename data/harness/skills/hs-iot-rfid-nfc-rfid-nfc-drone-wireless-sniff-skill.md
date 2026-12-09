---
disable-model-invocation: true
name: hs-iot-rfid-nfc-rfid-nfc-drone-wireless-sniff-skill
description: "[RFID-NFC] 无人机 设备 × RFID/NFC × 无线嗅探｜# [RFID-NFC] 无人机 设备 × RFID/NFC × 无线嗅探"
metadata:
  tags: "rfid-nfc,无人机,设备,rfid,nfc,无线嗅探,iot,rfid-nfc-drone-wireless-sniff,skill,md"
  category: "iot"
---

# [RFID-NFC] 无人机 设备 × RFID/NFC × 无线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：无人机
- 攻击面：WiFi 遥控链路 + GPS
- 高危点：WiFi 遥控未加密（Kali 抓包重放）、GPS 欺骗、APP 云 API
- 预期产出：链路参数、航点

## 二、协议要点：RFID/NFC（13.56MHz/125kHz）
- 暴露面：门禁卡/支付卡
- 常用工具：proxmark3 | MIFARE Classic 工具 (mfoc/mfcuk) | Proxmark3 GUI
- 攻击面：MIFARE Classic 硬化漏洞（mfoc 离线破解）→ 卡复制克隆；UID 卡模拟

## 三、技术方案：无线嗅探
对应协议抓包工具（KillerBee/Wireshark/rtl_433）→ 被动收集（入网瞬间最有价值）→ 分析明文字段与重放窗口

## 四、组合打法（RFID/NFC × 无人机）
1. 用 esptool 为主要分析工具；nmap 先确认 13.56MHz/125kHz 端口/服务暴露（proxmark3）
2. 按「无线嗅探」流程操作；设备「无人机」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密包无法直接看 → 等配对/OTA 瞬间抓密钥
- 无人机 类设备的 RFID/NFC 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
