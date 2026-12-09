---
disable-model-invocation: true
name: hs-iot-wifi-iot-wifi-iot-ipcam-proto-reverse-skill
description: "[WIFI-IOT] 网络摄像头 设备 × Wi-Fi (IoT 专属) × 协议逆向｜# [WIFI-IOT] 网络摄像头 设备 × Wi-Fi (IoT 专属) × 协议逆向"
metadata:
  tags: "wifi-iot,网络摄像头,设备,wi-fi,iot,专属,协议逆向,wifi-iot-ipcam-proto-reverse,skill,md"
  category: "iot"
---

# [WIFI-IOT] 网络摄像头 设备 × Wi-Fi (IoT 专属) × 协议逆向

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：网络摄像头
- 攻击面：RTSP + ONVIF + 移动 APP 云
- 高危点：RTSP 默认凭据（admin/12345 级）、ONVIF 弱口令、云端 API 越权（按序列号访问他人摄像头）
- 预期产出：实时画面、录像、云账号

## 二、协议要点：Wi-Fi (IoT 专属)（80/5555）
- 暴露面：IoT 设备自带 Web/ADB/Telnet
- 常用工具：nmap -sV | wpscan | ADB over TCP (5555)
- 攻击面：Telnet/ADB 默认开放→弱口令→固件泄露接口（/config.json /backup）

## 三、技术方案：协议逆向
Wireshark 抓正常命令流 → 对比多组样本定位魔数/长度/校验（CRC16）→ scapy 构造重放 → 逐步改字段观察设备反应

## 四、组合打法（Wi-Fi (IoT 专属) × 网络摄像头）
1. 用 killerbee 为主要分析工具；nmap 先确认 80/5555 端口/服务暴露（nmap -sV）
2. 按「协议逆向」流程操作；设备「网络摄像头」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 校验和错了设备静默丢弃 → 先精确还原校验算法
- 网络摄像头 类设备的 Wi-Fi (IoT 专属) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
