---
disable-model-invocation: true
name: hs-iot-rfid-nfc-rfid-nfc-plc-web-panel-skill
description: "[RFID-NFC] 工控 PLC/SCADA 设备 × RFID/NFC × Web 面板渗透｜# [RFID-NFC] 工控 PLC/SCADA 设备 × RFID/NFC × Web 面板渗透"
metadata:
  tags: "rfid-nfc,工控,plc,scada,设备,rfid,nfc,web,面板渗透,iot,rfid-nfc-plc-web-panel,skill,md"
  category: "iot"
---

# [RFID-NFC] 工控 PLC/SCADA 设备 × RFID/NFC × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：RFID/NFC（13.56MHz/125kHz）
- 暴露面：门禁卡/支付卡
- 常用工具：proxmark3 | MIFARE Classic 工具 (mfoc/mfcuk) | Proxmark3 GUI
- 攻击面：MIFARE Classic 硬化漏洞（mfoc 离线破解）→ 卡复制克隆；UID 卡模拟

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（RFID/NFC × 工控 PLC/SCADA）
1. 用 wireshark 为主要分析工具；nmap 先确认 13.56MHz/125kHz 端口/服务暴露（proxmark3）
2. 按「Web 面板渗透」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 工控 PLC/SCADA 类设备的 RFID/NFC 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
