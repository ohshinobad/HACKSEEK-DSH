---
disable-model-invocation: true
name: hs-iot-lorawan-lorawan-vehicle-hardware-spi-skill
description: "[LORAWAN] 车联网 TBox 设备 × LoRaWAN × SPI/I2C 总线嗅探｜# [LORAWAN] 车联网 TBox 设备 × LoRaWAN × SPI/I2C 总线嗅探"
metadata:
  tags: "lorawan,车联网,tbox,设备,spi,i2c,总线嗅探,iot,lorawan-vehicle-hardware-spi,skill,md"
  category: "iot"
---

# [LORAWAN] 车联网 TBox 设备 × LoRaWAN × SPI/I2C 总线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：LoRaWAN（Sub-GHz）
- 暴露面：远距离低功耗；AppSKey/NetworkSKey 双层
- 常用工具：rtl_sdr + lorawan 解码器 | chirpstack 探测
- 攻击面：嗅探明文负载（无加密段）→ 重放（帧计数器不校验的设备）→ 网关 API 弱口令

## 三、技术方案：SPI/I2C 总线嗅探
逻辑分析仪接 SPI 总线 → 抓 Flash 读写 → 分析通信内容与密钥

## 四、组合打法（LoRaWAN × 车联网 TBox）
1. 用 binwalk 为主要分析工具；nmap 先确认 Sub-GHz 端口/服务暴露（rtl_sdr + lorawan 解码器）
2. 按「SPI/I2C 总线嗅探」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 时钟频率高时逻辑分析仪采样率要够；先降速设备
- 车联网 TBox 类设备的 LoRaWAN 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
