---
disable-model-invocation: true
name: hs-iot-ble-ble-printer-nas-proto-reverse-skill
description: "[BLE] 打印机/NAS 设备 × BLE 蓝牙 × 协议逆向｜# [BLE] 打印机/NAS 设备 × BLE 蓝牙 × 协议逆向"
metadata:
  tags: "ble,打印机,nas,设备,蓝牙,协议逆向,iot,ble-printer-nas-proto-reverse,skill,md"
  category: "iot"
---

# [BLE] 打印机/NAS 设备 × BLE 蓝牙 × 协议逆向

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：BLE 蓝牙（N/A）
- 暴露面：GATT 服务/特征值；配对模式漏洞
- 常用工具：bluetoothctl | gatttool -b MAC --char-write-req | bettercap ble.recon
- 攻击面：GATT 枚举→未保护特征值直接写→配对降级（Just Works）→嗅探

## 三、技术方案：协议逆向
Wireshark 抓正常命令流 → 对比多组样本定位魔数/长度/校验（CRC16）→ scapy 构造重放 → 逐步改字段观察设备反应

## 四、组合打法（BLE 蓝牙 × 打印机/NAS）
1. 用 scapy 为主要分析工具；nmap 先确认 N/A 端口/服务暴露（bluetoothctl）
2. 按「协议逆向」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 校验和错了设备静默丢弃 → 先精确还原校验算法
- 打印机/NAS 类设备的 BLE 蓝牙 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
