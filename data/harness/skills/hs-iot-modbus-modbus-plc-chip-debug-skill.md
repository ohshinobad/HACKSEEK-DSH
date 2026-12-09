---
disable-model-invocation: true
name: hs-iot-modbus-modbus-plc-chip-debug-skill
description: "[MODBUS] 工控 PLC/SCADA 设备 × Modbus TCP × 芯片级调试接口｜# [MODBUS] 工控 PLC/SCADA 设备 × Modbus TCP × 芯片级调试接口"
metadata:
  tags: "modbus,工控,plc,scada,设备,tcp,芯片级调试接口,iot,modbus-plc-chip-debug,skill,md"
  category: "iot"
---

# [MODBUS] 工控 PLC/SCADA 设备 × Modbus TCP × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：Modbus TCP（502）
- 暴露面：无认证协议（协议层无密码）
- 常用工具：modbus_cli | mbtget | nmap -p502 --script modbus-discover
- 攻击面：读保持寄存器（工艺数据）→写线圈（直接控制设备）→写单个寄存器篡改设定值；工控场景危险度最高

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（Modbus TCP × 工控 PLC/SCADA）
1. 用 ch341a 为主要分析工具；nmap 先确认 502 端口/服务暴露（modbus_cli）
2. 按「芯片级调试接口」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 工控 PLC/SCADA 类设备的 Modbus TCP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
