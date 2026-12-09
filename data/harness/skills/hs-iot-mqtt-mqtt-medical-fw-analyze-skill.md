---
disable-model-invocation: true
name: hs-iot-mqtt-mqtt-medical-fw-analyze-skill
description: "[MQTT] 医疗设备 设备 × MQTT × 固件分析｜# [MQTT] 医疗设备 设备 × MQTT × 固件分析"
metadata:
  tags: "mqtt,医疗设备,设备,固件分析,iot,mqtt-medical-fw-analyze,skill,md"
  category: "iot"
---

# [MQTT] 医疗设备 设备 × MQTT × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：医疗设备
- 攻击面：老旧系统 + DICOM/HL7
- 高危点：DICOM 无认证（C-ECHO/存储）、HL7 消息伪造、老旧 Windows
- 预期产出：患者数据枚举（合规红线：只验证不导出）

## 二、协议要点：MQTT（1883/8883）
- 暴露面：匿名订阅 # 可读全部主题；弱口令；未加密明文
- 常用工具：mosquitto_sub -h IP -t '#' -v | mosquitto_pub | mqtt-explorer
- 攻击面：匿名枚举主题树→发现控制主题（开关/舵机）→发布注入；broker 弱口令爆破；TLS 证书不校验

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（MQTT × 医疗设备）
1. 用 nmap 为主要分析工具；nmap 先确认 1883/8883 端口/服务暴露（mosquitto_sub -h IP -t '#' -v）
2. 按「固件分析」流程操作；设备「医疗设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 医疗设备 类设备的 MQTT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
