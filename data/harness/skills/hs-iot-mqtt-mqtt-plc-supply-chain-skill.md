---
disable-model-invocation: true
name: hs-iot-mqtt-mqtt-plc-supply-chain-skill
description: "[MQTT] 工控 PLC/SCADA 设备 × MQTT × 供应链固件后门｜# [MQTT] 工控 PLC/SCADA 设备 × MQTT × 供应链固件后门"
metadata:
  tags: "mqtt,工控,plc,scada,设备,供应链固件后门,iot,mqtt-plc-supply-chain,skill,md"
  category: "iot"
---

# [MQTT] 工控 PLC/SCADA 设备 × MQTT × 供应链固件后门

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：MQTT（1883/8883）
- 暴露面：匿名订阅 # 可读全部主题；弱口令；未加密明文
- 常用工具：mosquitto_sub -h IP -t '#' -v | mosquitto_pub | mqtt-explorer
- 攻击面：匿名枚举主题树→发现控制主题（开关/舵机）→发布注入；broker 弱口令爆破；TLS 证书不校验

## 三、技术方案：供应链固件后门
对比官方固件与设备实机固件哈希 → 逆向第三方组件版本 → 检查已知后门（Mozi/Mirai 特征）

## 四、组合打法（MQTT × 工控 PLC/SCADA）
1. 用 ghidra 为主要分析工具；nmap 先确认 1883/8883 端口/服务暴露（mosquitto_sub -h IP -t '#' -v）
2. 按「供应链固件后门」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 固件差异可能只是厂商定制 → 以行为分析（外连域名/端口）为准
- 工控 PLC/SCADA 类设备的 MQTT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
