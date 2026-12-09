---
disable-model-invocation: true
name: hs-iot-zwave-zwave-plc-ota-hijack-skill
description: "[ZWAVE] 工控 PLC/SCADA 设备 × Z-Wave × OTA 升级劫持｜# [ZWAVE] 工控 PLC/SCADA 设备 × Z-Wave × OTA 升级劫持"
metadata:
  tags: "zwave,工控,plc,scada,设备,z-wave,ota,升级劫持,iot,zwave-plc-ota-hijack,skill,md"
  category: "iot"
---

# [ZWAVE] 工控 PLC/SCADA 设备 × Z-Wave × OTA 升级劫持

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：Z-Wave（908/909MHz）
- 暴露面：Sub-GHz 智能家居
- 常用工具：zwave-js | OpenZWave | SDR (rtl_433)
- 攻击面：网络密钥提取→命令重放（开门）；S2 未普及设备明文

## 三、技术方案：OTA 升级劫持
抓 OTA 请求 → 检查是否 HTTPS/验签 → 中间人替换固件包（授权测试环境）→ 观察验签逻辑

## 四、组合打法（Z-Wave × 工控 PLC/SCADA）
1. 用 wireshark 为主要分析工具；nmap 先确认 908/909MHz 端口/服务暴露（zwave-js）
2. 按「OTA 升级劫持」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 验签在 u-boot 还是应用层决定绕过难度；本技能只做验证不实际植入
- 工控 PLC/SCADA 类设备的 Z-Wave 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
