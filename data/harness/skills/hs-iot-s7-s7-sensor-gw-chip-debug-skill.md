---
disable-model-invocation: true
name: hs-iot-s7-s7-sensor-gw-chip-debug-skill
description: "[S7] 传感器网关 设备 × Siemens S7 × 芯片级调试接口｜# [S7] 传感器网关 设备 × Siemens S7 × 芯片级调试接口"
metadata:
  tags: "s7,传感器网关,设备,siemens,芯片级调试接口,iot,s7-sensor-gw-chip-debug,skill,md"
  category: "iot"
---

# [S7] 传感器网关 设备 × Siemens S7 × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：传感器网关
- 攻击面：MQTT/CoAP 上行 + 传感下行
- 高危点：上行明文、下行节点克隆、时间同步 NTP 弱配置
- 预期产出：传感数据流

## 二、协议要点：Siemens S7（102）
- 暴露面：PLC 直连；老固件无认证
- 常用工具：nmap -p102 --script s7-info | plcscan | snap7 python 库
- 攻击面：读 CPU 状态→下载/上传 DB 块→启停 CPU（Stop 破坏性，只做只读验证）

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（Siemens S7 × 传感器网关）
1. 用 ghidra 为主要分析工具；nmap 先确认 102 端口/服务暴露（nmap -p102 --script s7-info）
2. 按「芯片级调试接口」流程操作；设备「传感器网关」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 传感器网关 类设备的 Siemens S7 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
