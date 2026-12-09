---
disable-model-invocation: true
name: hs-iot-mqtt-mqtt-ipcam-cloud-api-skill
description: "[MQTT] 网络摄像头 设备 × MQTT × 云端 API 滥用｜# [MQTT] 网络摄像头 设备 × MQTT × 云端 API 滥用"
metadata:
  tags: "mqtt,网络摄像头,设备,云端,api,滥用,iot,mqtt-ipcam-cloud-api,skill,md"
  category: "iot"
---

# [MQTT] 网络摄像头 设备 × MQTT × 云端 API 滥用

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：网络摄像头
- 攻击面：RTSP + ONVIF + 移动 APP 云
- 高危点：RTSP 默认凭据（admin/12345 级）、ONVIF 弱口令、云端 API 越权（按序列号访问他人摄像头）
- 预期产出：实时画面、录像、云账号

## 二、协议要点：MQTT（1883/8883）
- 暴露面：匿名订阅 # 可读全部主题；弱口令；未加密明文
- 常用工具：mosquitto_sub -h IP -t '#' -v | mosquitto_pub | mqtt-explorer
- 攻击面：匿名枚举主题树→发现控制主题（开关/舵机）→发布注入；broker 弱口令爆破；TLS 证书不校验

## 三、技术方案：云端 API 滥用
抓 APP 流量（mitmproxy + 证书）→ 拿 API 端点与鉴权方式 → 测越权（改设备 ID/用户 ID）→ 批量枚举接口限流

## 四、组合打法（MQTT × 网络摄像头）
1. 用 nmap 为主要分析工具；nmap 先确认 1883/8883 端口/服务暴露（mosquitto_sub -h IP -t '#' -v）
2. 按「云端 API 滥用」流程操作；设备「网络摄像头」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「proto-reverse」云端 API 滥用流程做越权验证

## 五、防坑
- APP 有证书绑定（SSL Pinning）→ frida 绕过（ objection pinning-disable）
- 网络摄像头 类设备的 MQTT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
