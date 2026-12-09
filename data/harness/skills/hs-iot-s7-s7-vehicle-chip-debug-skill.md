---
disable-model-invocation: true
name: hs-iot-s7-s7-vehicle-chip-debug-skill
description: "[S7] 车联网 TBox 设备 × Siemens S7 × 芯片级调试接口｜# [S7] 车联网 TBox 设备 × Siemens S7 × 芯片级调试接口"
metadata:
  tags: "s7,车联网,tbox,设备,siemens,芯片级调试接口,iot,s7-vehicle-chip-debug,skill,md"
  category: "iot"
---

# [S7] 车联网 TBox 设备 × Siemens S7 × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：Siemens S7（102）
- 暴露面：PLC 直连；老固件无认证
- 常用工具：nmap -p102 --script s7-info | plcscan | snap7 python 库
- 攻击面：读 CPU 状态→下载/上传 DB 块→启停 CPU（Stop 破坏性，只做只读验证）

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（Siemens S7 × 车联网 TBox）
1. 用 proxmark3 为主要分析工具；nmap 先确认 102 端口/服务暴露（nmap -p102 --script s7-info）
2. 按「芯片级调试接口」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 车联网 TBox 类设备的 Siemens S7 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
