---
disable-model-invocation: true
name: hs-iot-wifi-iot-wifi-iot-plc-fw-analyze-skill
description: "[WIFI-IOT] 工控 PLC/SCADA 设备 × Wi-Fi (IoT 专属) × 固件分析｜# [WIFI-IOT] 工控 PLC/SCADA 设备 × Wi-Fi (IoT 专属) × 固件分析"
metadata:
  tags: "wifi-iot,工控,plc,scada,设备,wi-fi,iot,专属,固件分析,wifi-iot-plc-fw-analyze,skill,md"
  category: "iot"
---

# [WIFI-IOT] 工控 PLC/SCADA 设备 × Wi-Fi (IoT 专属) × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：Wi-Fi (IoT 专属)（80/5555）
- 暴露面：IoT 设备自带 Web/ADB/Telnet
- 常用工具：nmap -sV | wpscan | ADB over TCP (5555)
- 攻击面：Telnet/ADB 默认开放→弱口令→固件泄露接口（/config.json /backup）

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（Wi-Fi (IoT 专属) × 工控 PLC/SCADA）
1. 用 mitmproxy 为主要分析工具；nmap 先确认 80/5555 端口/服务暴露（nmap -sV）
2. 按「固件分析」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 工控 PLC/SCADA 类设备的 Wi-Fi (IoT 专属) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
