---
disable-model-invocation: true
name: hs-iot-zwave-zwave-hub-chip-debug-skill
description: "[ZWAVE] 智能家居中枢 设备 × Z-Wave × 芯片级调试接口｜# [ZWAVE] 智能家居中枢 设备 × Z-Wave × 芯片级调试接口"
metadata:
  tags: "zwave,智能家居中枢,设备,z-wave,芯片级调试接口,iot,zwave-hub-chip-debug,skill,md"
  category: "iot"
---

# [ZWAVE] 智能家居中枢 设备 × Z-Wave × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能家居中枢
- 攻击面：MQTT/Zigbee 网关 + 本地面板
- 高危点：MQTT 匿名、本地面板未认证 RCE、Zigbee 入网密钥
- 预期产出：全屋设备控制权

## 二、协议要点：Z-Wave（908/909MHz）
- 暴露面：Sub-GHz 智能家居
- 常用工具：zwave-js | OpenZWave | SDR (rtl_433)
- 攻击面：网络密钥提取→命令重放（开门）；S2 未普及设备明文

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（Z-Wave × 智能家居中枢）
1. 用 proxmark3 为主要分析工具；nmap 先确认 908/909MHz 端口/服务暴露（zwave-js）
2. 按「芯片级调试接口」流程操作；设备「智能家居中枢」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 智能家居中枢 类设备的 Z-Wave 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
