---
disable-model-invocation: true
name: hs-iot-rfid-nfc-rfid-nfc-printer-nas-fw-extract-skill
description: "[RFID-NFC] 打印机/NAS 设备 × RFID/NFC × 固件提取｜# [RFID-NFC] 打印机/NAS 设备 × RFID/NFC × 固件提取"
metadata:
  tags: "rfid-nfc,打印机,nas,设备,rfid,nfc,固件提取,iot,rfid-nfc-printer-nas-fw-extract,skill,md"
  category: "iot"
---

# [RFID-NFC] 打印机/NAS 设备 × RFID/NFC × 固件提取

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：RFID/NFC（13.56MHz/125kHz）
- 暴露面：门禁卡/支付卡
- 常用工具：proxmark3 | MIFARE Classic 工具 (mfoc/mfcuk) | Proxmark3 GUI
- 攻击面：MIFARE Classic 硬化漏洞（mfoc 离线破解）→ 卡复制克隆；UID 卡模拟

## 三、技术方案：固件提取
拆机定位 Flash 芯片（SPI NOR/NAND）→ ch341a/Pomona 夹离线读取 → 或在线 dd if=/dev/mtd0；UART 口接线（TX/RX/GND，波特率 115200/57600）拿 shell

## 四、组合打法（RFID/NFC × 打印机/NAS）
1. 用 hydra 为主要分析工具；nmap 先确认 13.56MHz/125kHz 端口/服务暴露（proxmark3）
2. 按「固件提取」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- SPI 读注意供电（外部供电 vs 板载）；UART 无输出找 boot 参数（u-boot bootargs）
- 打印机/NAS 类设备的 RFID/NFC 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
