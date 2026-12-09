---
disable-model-invocation: true
name: hs-iot-proprietary-proprietary-wearable-proto-reverse-skill
description: "[PROPRIETARY] 可穿戴设备 设备 × 私有协议 × 协议逆向｜# [PROPRIETARY] 可穿戴设备 设备 × 私有协议 × 协议逆向"
metadata:
  tags: "proprietary,可穿戴设备,设备,私有协议,协议逆向,iot,proprietary-wearable-proto-reverse,skill,md"
  category: "iot"
---

# [PROPRIETARY] 可穿戴设备 设备 × 私有协议 × 协议逆向

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：可穿戴设备
- 攻击面：BLE + 配套 APP
- 高危点：BLE 健康数据明文、APP 云端 API 越权（他人健康数据）
- 预期产出：健康数据流

## 二、协议要点：私有协议（任意）
- 暴露面：厂商自定义 TCP/UDP
- 常用工具：nmap 服务识别 | Wireshark 抓包逆向 | scapy 重放
- 攻击面：抓包对比命令序列→定位魔数/校验和算法→重放/伪造命令包

## 三、技术方案：协议逆向
Wireshark 抓正常命令流 → 对比多组样本定位魔数/长度/校验（CRC16）→ scapy 构造重放 → 逐步改字段观察设备反应

## 四、组合打法（私有协议 × 可穿戴设备）
1. 用 wireshark 为主要分析工具；nmap 先确认 任意 端口/服务暴露（nmap 服务识别）
2. 按「协议逆向」流程操作；设备「可穿戴设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 校验和错了设备静默丢弃 → 先精确还原校验算法
- 可穿戴设备 类设备的 私有协议 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
