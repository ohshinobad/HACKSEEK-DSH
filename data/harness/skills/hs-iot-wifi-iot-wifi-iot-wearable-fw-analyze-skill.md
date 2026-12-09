---
disable-model-invocation: true
name: hs-iot-wifi-iot-wifi-iot-wearable-fw-analyze-skill
description: "[WIFI-IOT] 可穿戴设备 设备 × Wi-Fi (IoT 专属) × 固件分析｜# [WIFI-IOT] 可穿戴设备 设备 × Wi-Fi (IoT 专属) × 固件分析"
metadata:
  tags: "wifi-iot,可穿戴设备,设备,wi-fi,iot,专属,固件分析,wifi-iot-wearable-fw-analyze,skill,md"
  category: "iot"
---

# [WIFI-IOT] 可穿戴设备 设备 × Wi-Fi (IoT 专属) × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：可穿戴设备
- 攻击面：BLE + 配套 APP
- 高危点：BLE 健康数据明文、APP 云端 API 越权（他人健康数据）
- 预期产出：健康数据流

## 二、协议要点：Wi-Fi (IoT 专属)（80/5555）
- 暴露面：IoT 设备自带 Web/ADB/Telnet
- 常用工具：nmap -sV | wpscan | ADB over TCP (5555)
- 攻击面：Telnet/ADB 默认开放→弱口令→固件泄露接口（/config.json /backup）

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（Wi-Fi (IoT 专属) × 可穿戴设备）
1. 用 binwalk 为主要分析工具；nmap 先确认 80/5555 端口/服务暴露（nmap -sV）
2. 按「固件分析」流程操作；设备「可穿戴设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 可穿戴设备 类设备的 Wi-Fi (IoT 专属) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
