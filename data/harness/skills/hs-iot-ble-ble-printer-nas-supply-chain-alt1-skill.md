---
disable-model-invocation: true
name: hs-iot-ble-ble-printer-nas-supply-chain-alt1-skill
description: "[BLE] 打印机/NAS 设备 × BLE 蓝牙 × 供应链固件后门｜# [BLE] 打印机/NAS 设备 × BLE 蓝牙 × 供应链固件后门"
metadata:
  tags: "ble,打印机,nas,设备,蓝牙,供应链固件后门,iot,ble-printer-nas-supply-chain-alt1,skill,md"
  category: "iot"
---

# [BLE] 打印机/NAS 设备 × BLE 蓝牙 × 供应链固件后门

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：BLE 蓝牙（N/A）
- 暴露面：GATT 服务/特征值；配对模式漏洞
- 常用工具：bluetoothctl | gatttool -b MAC --char-write-req | bettercap ble.recon
- 攻击面：GATT 枚举→未保护特征值直接写→配对降级（Just Works）→嗅探

## 三、技术方案：供应链固件后门
对比官方固件与设备实机固件哈希 → 逆向第三方组件版本 → 检查已知后门（Mozi/Mirai 特征）

## 四、组合打法（BLE 蓝牙 × 打印机/NAS）
1. 用 scapy 为主要分析工具；nmap 先确认 N/A 端口/服务暴露（bluetoothctl）
2. 按「供应链固件后门」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 固件差异可能只是厂商定制 → 以行为分析（外连域名/端口）为准
- 打印机/NAS 类设备的 BLE 蓝牙 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
