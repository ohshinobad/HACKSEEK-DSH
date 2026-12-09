---
disable-model-invocation: true
name: hs-iot-zigbee-zigbee-router-chip-debug-skill
description: "[ZIGBEE] 路由器 设备 × Zigbee × 芯片级调试接口｜# [ZIGBEE] 路由器 设备 × Zigbee × 芯片级调试接口"
metadata:
  tags: "zigbee,路由器,设备,芯片级调试接口,iot,zigbee-router-chip-debug,skill,md"
  category: "iot"
---

# [ZIGBEE] 路由器 设备 × Zigbee × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：Zigbee（2.4GHz）
- 暴露面：Zigbee Alliance 网络；安装密钥可被嗅探
- 常用工具：killerbee (zbid/zbdump/zbnetwork) | CC2531 sniff 硬件
- 攻击面：被动嗅探入网密钥（新设备配网瞬间）→ 冒充协调器 → zbreplay 重放命令

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（Zigbee × 路由器）
1. 用 scapy 为主要分析工具；nmap 先确认 2.4GHz 端口/服务暴露（killerbee (zbid/zbdump/zbnetwork)）
2. 按「芯片级调试接口」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 路由器 类设备的 Zigbee 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
