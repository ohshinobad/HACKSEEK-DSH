---
disable-model-invocation: true
name: hs-iot-zigbee-zigbee-vehicle-bruteforce-skill
description: "[ZIGBEE] 车联网 TBox 设备 × Zigbee × 服务爆破｜# [ZIGBEE] 车联网 TBox 设备 × Zigbee × 服务爆破"
metadata:
  tags: "zigbee,车联网,tbox,设备,服务爆破,iot,zigbee-vehicle-bruteforce,skill,md"
  category: "iot"
---

# [ZIGBEE] 车联网 TBox 设备 × Zigbee × 服务爆破

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：Zigbee（2.4GHz）
- 暴露面：Zigbee Alliance 网络；安装密钥可被嗅探
- 常用工具：killerbee (zbid/zbdump/zbnetwork) | CC2531 sniff 硬件
- 攻击面：被动嗅探入网密钥（新设备配网瞬间）→ 冒充协调器 → zbreplay 重放命令

## 三、技术方案：服务爆破
nmap 识别服务 → hydra 精准爆破（-t 4 防锁死）→ 设备 Web 面板常有防爆破延迟 → 观察响应时间调整

## 四、组合打法（Zigbee × 车联网 TBox）
1. 用 scapy 为主要分析工具；nmap 先确认 2.4GHz 端口/服务暴露（killerbee (zbid/zbdump/zbnetwork)）
2. 按「服务爆破」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- IoT Web 面板爆破可能触发永久锁定 → 先确认锁定策略
- 车联网 TBox 类设备的 Zigbee 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
