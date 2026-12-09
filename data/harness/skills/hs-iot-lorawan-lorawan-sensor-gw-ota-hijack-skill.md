---
disable-model-invocation: true
name: hs-iot-lorawan-lorawan-sensor-gw-ota-hijack-skill
description: "[LORAWAN] 传感器网关 设备 × LoRaWAN × OTA 升级劫持｜# [LORAWAN] 传感器网关 设备 × LoRaWAN × OTA 升级劫持"
metadata:
  tags: "lorawan,传感器网关,设备,ota,升级劫持,iot,lorawan-sensor-gw-ota-hijack,skill,md"
  category: "iot"
---

# [LORAWAN] 传感器网关 设备 × LoRaWAN × OTA 升级劫持

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：传感器网关
- 攻击面：MQTT/CoAP 上行 + 传感下行
- 高危点：上行明文、下行节点克隆、时间同步 NTP 弱配置
- 预期产出：传感数据流

## 二、协议要点：LoRaWAN（Sub-GHz）
- 暴露面：远距离低功耗；AppSKey/NetworkSKey 双层
- 常用工具：rtl_sdr + lorawan 解码器 | chirpstack 探测
- 攻击面：嗅探明文负载（无加密段）→ 重放（帧计数器不校验的设备）→ 网关 API 弱口令

## 三、技术方案：OTA 升级劫持
抓 OTA 请求 → 检查是否 HTTPS/验签 → 中间人替换固件包（授权测试环境）→ 观察验签逻辑

## 四、组合打法（LoRaWAN × 传感器网关）
1. 用 proxmark3 为主要分析工具；nmap 先确认 Sub-GHz 端口/服务暴露（rtl_sdr + lorawan 解码器）
2. 按「OTA 升级劫持」流程操作；设备「传感器网关」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 验签在 u-boot 还是应用层决定绕过难度；本技能只做验证不实际植入
- 传感器网关 类设备的 LoRaWAN 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
