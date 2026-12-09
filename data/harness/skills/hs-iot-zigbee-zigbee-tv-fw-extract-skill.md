---
disable-model-invocation: true
name: hs-iot-zigbee-zigbee-tv-fw-extract-skill
description: "[ZIGBEE] 智能电视/盒子 设备 × Zigbee × 固件提取｜# [ZIGBEE] 智能电视/盒子 设备 × Zigbee × 固件提取"
metadata:
  tags: "zigbee,智能电视,盒子,设备,固件提取,iot,zigbee-tv-fw-extract,skill,md"
  category: "iot"
---

# [ZIGBEE] 智能电视/盒子 设备 × Zigbee × 固件提取

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能电视/盒子
- 攻击面：ADB/UPnP/DIAL + 遥控协议
- 高危点：ADB 5555 开放→安装应用、DIAL 投屏滥用、遥控协议重放
- 预期产出：屏幕控制权

## 二、协议要点：Zigbee（2.4GHz）
- 暴露面：Zigbee Alliance 网络；安装密钥可被嗅探
- 常用工具：killerbee (zbid/zbdump/zbnetwork) | CC2531 sniff 硬件
- 攻击面：被动嗅探入网密钥（新设备配网瞬间）→ 冒充协调器 → zbreplay 重放命令

## 三、技术方案：固件提取
拆机定位 Flash 芯片（SPI NOR/NAND）→ ch341a/Pomona 夹离线读取 → 或在线 dd if=/dev/mtd0；UART 口接线（TX/RX/GND，波特率 115200/57600）拿 shell

## 四、组合打法（Zigbee × 智能电视/盒子）
1. 用 ch341a 为主要分析工具；nmap 先确认 2.4GHz 端口/服务暴露（killerbee (zbid/zbdump/zbnetwork)）
2. 按「固件提取」流程操作；设备「智能电视/盒子」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- SPI 读注意供电（外部供电 vs 板载）；UART 无输出找 boot 参数（u-boot bootargs）
- 智能电视/盒子 类设备的 Zigbee 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
