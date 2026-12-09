---
disable-model-invocation: true
name: hs-iot-nb-iot-nb-iot-plc-cloud-api-skill
description: "[NB-IOT] 工控 PLC/SCADA 设备 × NB-IoT × 云端 API 滥用｜# [NB-IOT] 工控 PLC/SCADA 设备 × NB-IoT × 云端 API 滥用"
metadata:
  tags: "nb-iot,工控,plc,scada,设备,云端,api,滥用,iot,nb-iot-plc-cloud-api,skill,md"
  category: "iot"
---

# [NB-IOT] 工控 PLC/SCADA 设备 × NB-IoT × 云端 API 滥用

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：NB-IoT（蜂窝）
- 暴露面：运营商蜂窝 IoT
- 常用工具：运营商侧平台 API 侦察
- 攻击面：云平台弱口令→批量设备管理 API（账号枚举→越权查看他人设备）

## 三、技术方案：云端 API 滥用
抓 APP 流量（mitmproxy + 证书）→ 拿 API 端点与鉴权方式 → 测越权（改设备 ID/用户 ID）→ 批量枚举接口限流

## 四、组合打法（NB-IoT × 工控 PLC/SCADA）
1. 用 binwalk 为主要分析工具；nmap 先确认 蜂窝 端口/服务暴露（运营商侧平台 API 侦察）
2. 按「云端 API 滥用」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「proto-reverse」云端 API 滥用流程做越权验证

## 五、防坑
- APP 有证书绑定（SSL Pinning）→ frida 绕过（ objection pinning-disable）
- 工控 PLC/SCADA 类设备的 NB-IoT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
