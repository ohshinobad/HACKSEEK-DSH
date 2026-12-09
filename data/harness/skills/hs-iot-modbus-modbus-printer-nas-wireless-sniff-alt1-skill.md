---
disable-model-invocation: true
name: hs-iot-modbus-modbus-printer-nas-wireless-sniff-alt1-skill
description: "[MODBUS] 打印机/NAS 设备 × Modbus TCP × 无线嗅探｜# [MODBUS] 打印机/NAS 设备 × Modbus TCP × 无线嗅探"
metadata:
  tags: "modbus,打印机,nas,设备,tcp,无线嗅探,iot,modbus-printer-nas-wireless-sniff-alt1,skill,md"
  category: "iot"
---

# [MODBUS] 打印机/NAS 设备 × Modbus TCP × 无线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：Modbus TCP（502）
- 暴露面：无认证协议（协议层无密码）
- 常用工具：modbus_cli | mbtget | nmap -p502 --script modbus-discover
- 攻击面：读保持寄存器（工艺数据）→写线圈（直接控制设备）→写单个寄存器篡改设定值；工控场景危险度最高

## 三、技术方案：无线嗅探
对应协议抓包工具（KillerBee/Wireshark/rtl_433）→ 被动收集（入网瞬间最有价值）→ 分析明文字段与重放窗口

## 四、组合打法（Modbus TCP × 打印机/NAS）
1. 用 proxmark3 为主要分析工具；nmap 先确认 502 端口/服务暴露（modbus_cli）
2. 按「无线嗅探」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密包无法直接看 → 等配对/OTA 瞬间抓密钥
- 打印机/NAS 类设备的 Modbus TCP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
