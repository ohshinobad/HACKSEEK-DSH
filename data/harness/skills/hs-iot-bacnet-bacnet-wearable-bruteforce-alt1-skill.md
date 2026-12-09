---
disable-model-invocation: true
name: hs-iot-bacnet-bacnet-wearable-bruteforce-alt1-skill
description: "[BACNET] 可穿戴设备 设备 × BACnet × 服务爆破｜# [BACNET] 可穿戴设备 设备 × BACnet × 服务爆破"
metadata:
  tags: "bacnet,可穿戴设备,设备,服务爆破,iot,bacnet-wearable-bruteforce-alt1,skill,md"
  category: "iot"
---

# [BACNET] 可穿戴设备 设备 × BACnet × 服务爆破

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：可穿戴设备
- 攻击面：BLE + 配套 APP
- 高危点：BLE 健康数据明文、APP 云端 API 越权（他人健康数据）
- 预期产出：健康数据流

## 二、协议要点：BACnet（47808/udp）
- 暴露面：楼宇自控；Who-Is 广播即可枚举全部设备
- 常用工具：bacnet-utils (bacwi/bacr) | nmap -sU -p47808 --script bacnet-info
- 攻击面：Who-Is 枚举→读对象（温度/门禁状态）→写对象篡改楼宇控制

## 三、技术方案：服务爆破
nmap 识别服务 → hydra 精准爆破（-t 4 防锁死）→ 设备 Web 面板常有防爆破延迟 → 观察响应时间调整

## 四、组合打法（BACnet × 可穿戴设备）
1. 用 flashrom 为主要分析工具；nmap 先确认 47808/udp 端口/服务暴露（bacnet-utils (bacwi/bacr)）
2. 按「服务爆破」流程操作；设备「可穿戴设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- IoT Web 面板爆破可能触发永久锁定 → 先确认锁定策略
- 可穿戴设备 类设备的 BACnet 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
