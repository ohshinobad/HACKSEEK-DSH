---
disable-model-invocation: true
name: hs-iot-wifi-iot-wifi-iot-printer-nas-default-cred-skill
description: "[WIFI-IOT] 打印机/NAS 设备 × Wi-Fi (IoT 专属) × 默认凭据｜# [WIFI-IOT] 打印机/NAS 设备 × Wi-Fi (IoT 专属) × 默认凭据"
metadata:
  tags: "wifi-iot,打印机,nas,设备,wi-fi,iot,专属,默认凭据,wifi-iot-printer-nas-default-cred,skill,md"
  category: "iot"
---

# [WIFI-IOT] 打印机/NAS 设备 × Wi-Fi (IoT 专属) × 默认凭据

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：Wi-Fi (IoT 专属)（80/5555）
- 暴露面：IoT 设备自带 Web/ADB/Telnet
- 常用工具：nmap -sV | wpscan | ADB over TCP (5555)
- 攻击面：Telnet/ADB 默认开放→弱口令→固件泄露接口（/config.json /backup）

## 三、技术方案：默认凭据
查默认口令库（cirt.net/default-passwords、厂商手册）→ 逐个尝试（每账号 ≤2 次）→ 登录后立即改为记录证据（只读操作）

## 四、组合打法（Wi-Fi (IoT 专属) × 打印机/NAS）
1. 用 binwalk 为主要分析工具；nmap 先确认 80/5555 端口/服务暴露（nmap -sV）
2. 按「默认凭据」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 连续失败会锁定/告警；改密码破坏客户环境 → 证据截图后还原
- 打印机/NAS 类设备的 Wi-Fi (IoT 专属) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
