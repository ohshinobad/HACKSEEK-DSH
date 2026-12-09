---
disable-model-invocation: true
name: hs-iot-proprietary-proprietary-hub-hardware-spi-skill
description: "[PROPRIETARY] 智能家居中枢 设备 × 私有协议 × SPI/I2C 总线嗅探｜# [PROPRIETARY] 智能家居中枢 设备 × 私有协议 × SPI/I2C 总线嗅探"
metadata:
  tags: "proprietary,智能家居中枢,设备,私有协议,spi,i2c,总线嗅探,iot,proprietary-hub-hardware-spi,skill,md"
  category: "iot"
---

# [PROPRIETARY] 智能家居中枢 设备 × 私有协议 × SPI/I2C 总线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能家居中枢
- 攻击面：MQTT/Zigbee 网关 + 本地面板
- 高危点：MQTT 匿名、本地面板未认证 RCE、Zigbee 入网密钥
- 预期产出：全屋设备控制权

## 二、协议要点：私有协议（任意）
- 暴露面：厂商自定义 TCP/UDP
- 常用工具：nmap 服务识别 | Wireshark 抓包逆向 | scapy 重放
- 攻击面：抓包对比命令序列→定位魔数/校验和算法→重放/伪造命令包

## 三、技术方案：SPI/I2C 总线嗅探
逻辑分析仪接 SPI 总线 → 抓 Flash 读写 → 分析通信内容与密钥

## 四、组合打法（私有协议 × 智能家居中枢）
1. 用 esptool 为主要分析工具；nmap 先确认 任意 端口/服务暴露（nmap 服务识别）
2. 按「SPI/I2C 总线嗅探」流程操作；设备「智能家居中枢」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 时钟频率高时逻辑分析仪采样率要够；先降速设备
- 智能家居中枢 类设备的 私有协议 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
