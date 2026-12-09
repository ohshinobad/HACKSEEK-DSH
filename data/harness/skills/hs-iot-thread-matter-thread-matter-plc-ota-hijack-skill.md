---
disable-model-invocation: true
name: hs-iot-thread-matter-thread-matter-plc-ota-hijack-skill
description: "[THREAD-MATTER] 工控 PLC/SCADA 设备 × Thread/Matter × OTA 升级劫持｜# [THREAD-MATTER] 工控 PLC/SCADA 设备 × Thread/Matter × OTA 升级劫持"
metadata:
  tags: "thread-matter,工控,plc,scada,设备,thread,matter,ota,升级劫持,iot,thread-matter-plc-ota-hijack,skill,md"
  category: "iot"
---

# [THREAD-MATTER] 工控 PLC/SCADA 设备 × Thread/Matter × OTA 升级劫持

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：Thread/Matter（6LowPAN）
- 暴露面：新智能家居标准
- 常用工具：otbr (OpenThread Border Router) | Matter 控制器
- 攻击面：Matter 配对码泄露（打印在包装/二维码）→ 未授权配对；Thread 边界路由设备枚举

## 三、技术方案：OTA 升级劫持
抓 OTA 请求 → 检查是否 HTTPS/验签 → 中间人替换固件包（授权测试环境）→ 观察验签逻辑

## 四、组合打法（Thread/Matter × 工控 PLC/SCADA）
1. 用 firmwalker 为主要分析工具；nmap 先确认 6LowPAN 端口/服务暴露（otbr (OpenThread Border Router)）
2. 按「OTA 升级劫持」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 验签在 u-boot 还是应用层决定绕过难度；本技能只做验证不实际植入
- 工控 PLC/SCADA 类设备的 Thread/Matter 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
