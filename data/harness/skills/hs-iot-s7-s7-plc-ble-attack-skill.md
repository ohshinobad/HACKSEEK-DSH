---
disable-model-invocation: true
name: hs-iot-s7-s7-plc-ble-attack-skill
description: "[S7] 工控 PLC/SCADA 设备 × Siemens S7 × 蓝牙攻击｜# [S7] 工控 PLC/SCADA 设备 × Siemens S7 × 蓝牙攻击"
metadata:
  tags: "s7,工控,plc,scada,设备,siemens,蓝牙攻击,iot,s7-plc-ble-attack,skill,md"
  category: "iot"
---

# [S7] 工控 PLC/SCADA 设备 × Siemens S7 × 蓝牙攻击

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：Siemens S7（102）
- 暴露面：PLC 直连；老固件无认证
- 常用工具：nmap -p102 --script s7-info | plcscan | snap7 python 库
- 攻击面：读 CPU 状态→下载/上传 DB 块→启停 CPU（Stop 破坏性，只做只读验证）

## 三、技术方案：蓝牙攻击
bluetoothctl/gatttool 枚举 GATT → 未加密特征值直写 → 配对降级 → APP 抓包对照特征值语义

## 四、组合打法（Siemens S7 × 工控 PLC/SCADA）
1. 用 ch341a 为主要分析工具；nmap 先确认 102 端口/服务暴露（nmap -p102 --script s7-info）
2. 按「蓝牙攻击」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 特征值语义靠 APP 逆向对照；写错值可能让设备重启/变砖（先只读）
- 工控 PLC/SCADA 类设备的 Siemens S7 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
