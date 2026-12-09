---
disable-model-invocation: true
name: hs-iot-bacnet-bacnet-plc-chip-debug-skill
description: "[BACNET] 工控 PLC/SCADA 设备 × BACnet × 芯片级调试接口｜# [BACNET] 工控 PLC/SCADA 设备 × BACnet × 芯片级调试接口"
metadata:
  tags: "bacnet,工控,plc,scada,设备,芯片级调试接口,iot,bacnet-plc-chip-debug,skill,md"
  category: "iot"
---

# [BACNET] 工控 PLC/SCADA 设备 × BACnet × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：BACnet（47808/udp）
- 暴露面：楼宇自控；Who-Is 广播即可枚举全部设备
- 常用工具：bacnet-utils (bacwi/bacr) | nmap -sU -p47808 --script bacnet-info
- 攻击面：Who-Is 枚举→读对象（温度/门禁状态）→写对象篡改楼宇控制

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（BACnet × 工控 PLC/SCADA）
1. 用 mitmproxy 为主要分析工具；nmap 先确认 47808/udp 端口/服务暴露（bacnet-utils (bacwi/bacr)）
2. 按「芯片级调试接口」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 工控 PLC/SCADA 类设备的 BACnet 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
