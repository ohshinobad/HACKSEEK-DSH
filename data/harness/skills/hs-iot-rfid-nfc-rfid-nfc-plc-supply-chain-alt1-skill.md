---
disable-model-invocation: true
name: hs-iot-rfid-nfc-rfid-nfc-plc-supply-chain-alt1-skill
description: "[RFID-NFC] 工控 PLC/SCADA 设备 × RFID/NFC × 供应链固件后门｜# [RFID-NFC] 工控 PLC/SCADA 设备 × RFID/NFC × 供应链固件后门"
metadata:
  tags: "rfid-nfc,工控,plc,scada,设备,rfid,nfc,供应链固件后门,iot,rfid-nfc-plc-supply-chain-alt1,skill,md"
  category: "iot"
---

# [RFID-NFC] 工控 PLC/SCADA 设备 × RFID/NFC × 供应链固件后门

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：RFID/NFC（13.56MHz/125kHz）
- 暴露面：门禁卡/支付卡
- 常用工具：proxmark3 | MIFARE Classic 工具 (mfoc/mfcuk) | Proxmark3 GUI
- 攻击面：MIFARE Classic 硬化漏洞（mfoc 离线破解）→ 卡复制克隆；UID 卡模拟

## 三、技术方案：供应链固件后门
对比官方固件与设备实机固件哈希 → 逆向第三方组件版本 → 检查已知后门（Mozi/Mirai 特征）

## 四、组合打法（RFID/NFC × 工控 PLC/SCADA）
1. 用 wireshark 为主要分析工具；nmap 先确认 13.56MHz/125kHz 端口/服务暴露（proxmark3）
2. 按「供应链固件后门」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 固件差异可能只是厂商定制 → 以行为分析（外连域名/端口）为准
- 工控 PLC/SCADA 类设备的 RFID/NFC 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
