---
disable-model-invocation: true
name: hs-iot-lorawan-lorawan-medical-ble-attack-skill
description: "[LORAWAN] 医疗设备 设备 × LoRaWAN × 蓝牙攻击｜# [LORAWAN] 医疗设备 设备 × LoRaWAN × 蓝牙攻击"
metadata:
  tags: "lorawan,医疗设备,设备,蓝牙攻击,iot,lorawan-medical-ble-attack,skill,md"
  category: "iot"
---

# [LORAWAN] 医疗设备 设备 × LoRaWAN × 蓝牙攻击

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：医疗设备
- 攻击面：老旧系统 + DICOM/HL7
- 高危点：DICOM 无认证（C-ECHO/存储）、HL7 消息伪造、老旧 Windows
- 预期产出：患者数据枚举（合规红线：只验证不导出）

## 二、协议要点：LoRaWAN（Sub-GHz）
- 暴露面：远距离低功耗；AppSKey/NetworkSKey 双层
- 常用工具：rtl_sdr + lorawan 解码器 | chirpstack 探测
- 攻击面：嗅探明文负载（无加密段）→ 重放（帧计数器不校验的设备）→ 网关 API 弱口令

## 三、技术方案：蓝牙攻击
bluetoothctl/gatttool 枚举 GATT → 未加密特征值直写 → 配对降级 → APP 抓包对照特征值语义

## 四、组合打法（LoRaWAN × 医疗设备）
1. 用 ghidra 为主要分析工具；nmap 先确认 Sub-GHz 端口/服务暴露（rtl_sdr + lorawan 解码器）
2. 按「蓝牙攻击」流程操作；设备「医疗设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 特征值语义靠 APP 逆向对照；写错值可能让设备重启/变砖（先只读）
- 医疗设备 类设备的 LoRaWAN 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
