---
disable-model-invocation: true
name: hs-iot-rfid-nfc-rfid-nfc-vehicle-chip-debug-skill
description: "[RFID-NFC] 车联网 TBox 设备 × RFID/NFC × 芯片级调试接口｜# [RFID-NFC] 车联网 TBox 设备 × RFID/NFC × 芯片级调试接口"
metadata:
  tags: "rfid-nfc,车联网,tbox,设备,rfid,nfc,芯片级调试接口,iot,rfid-nfc-vehicle-chip-debug,skill,md"
  category: "iot"
---

# [RFID-NFC] 车联网 TBox 设备 × RFID/NFC × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：RFID/NFC（13.56MHz/125kHz）
- 暴露面：门禁卡/支付卡
- 常用工具：proxmark3 | MIFARE Classic 工具 (mfoc/mfcuk) | Proxmark3 GUI
- 攻击面：MIFARE Classic 硬化漏洞（mfoc 离线破解）→ 卡复制克隆；UID 卡模拟

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（RFID/NFC × 车联网 TBox）
1. 用 scapy 为主要分析工具；nmap 先确认 13.56MHz/125kHz 端口/服务暴露（proxmark3）
2. 按「芯片级调试接口」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 车联网 TBox 类设备的 RFID/NFC 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
