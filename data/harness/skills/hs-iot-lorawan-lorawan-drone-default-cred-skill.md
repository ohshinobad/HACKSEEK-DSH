---
disable-model-invocation: true
name: hs-iot-lorawan-lorawan-drone-default-cred-skill
description: "[LORAWAN] 无人机 设备 × LoRaWAN × 默认凭据｜# [LORAWAN] 无人机 设备 × LoRaWAN × 默认凭据"
metadata:
  tags: "lorawan,无人机,设备,默认凭据,iot,lorawan-drone-default-cred,skill,md"
  category: "iot"
---

# [LORAWAN] 无人机 设备 × LoRaWAN × 默认凭据

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：无人机
- 攻击面：WiFi 遥控链路 + GPS
- 高危点：WiFi 遥控未加密（Kali 抓包重放）、GPS 欺骗、APP 云 API
- 预期产出：链路参数、航点

## 二、协议要点：LoRaWAN（Sub-GHz）
- 暴露面：远距离低功耗；AppSKey/NetworkSKey 双层
- 常用工具：rtl_sdr + lorawan 解码器 | chirpstack 探测
- 攻击面：嗅探明文负载（无加密段）→ 重放（帧计数器不校验的设备）→ 网关 API 弱口令

## 三、技术方案：默认凭据
查默认口令库（cirt.net/default-passwords、厂商手册）→ 逐个尝试（每账号 ≤2 次）→ 登录后立即改为记录证据（只读操作）

## 四、组合打法（LoRaWAN × 无人机）
1. 用 scapy 为主要分析工具；nmap 先确认 Sub-GHz 端口/服务暴露（rtl_sdr + lorawan 解码器）
2. 按「默认凭据」流程操作；设备「无人机」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 连续失败会锁定/告警；改密码破坏客户环境 → 证据截图后还原
- 无人机 类设备的 LoRaWAN 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
