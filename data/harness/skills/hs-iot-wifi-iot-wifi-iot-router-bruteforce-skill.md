---
disable-model-invocation: true
name: hs-iot-wifi-iot-wifi-iot-router-bruteforce-skill
description: "[WIFI-IOT] 路由器 设备 × Wi-Fi (IoT 专属) × 服务爆破｜# [WIFI-IOT] 路由器 设备 × Wi-Fi (IoT 专属) × 服务爆破"
metadata:
  tags: "wifi-iot,路由器,设备,wi-fi,iot,专属,服务爆破,wifi-iot-router-bruteforce,skill,md"
  category: "iot"
---

# [WIFI-IOT] 路由器 设备 × Wi-Fi (IoT 专属) × 服务爆破

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：Wi-Fi (IoT 专属)（80/5555）
- 暴露面：IoT 设备自带 Web/ADB/Telnet
- 常用工具：nmap -sV | wpscan | ADB over TCP (5555)
- 攻击面：Telnet/ADB 默认开放→弱口令→固件泄露接口（/config.json /backup）

## 三、技术方案：服务爆破
nmap 识别服务 → hydra 精准爆破（-t 4 防锁死）→ 设备 Web 面板常有防爆破延迟 → 观察响应时间调整

## 四、组合打法（Wi-Fi (IoT 专属) × 路由器）
1. 用 frida 为主要分析工具；nmap 先确认 80/5555 端口/服务暴露（nmap -sV）
2. 按「服务爆破」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- IoT Web 面板爆破可能触发永久锁定 → 先确认锁定策略
- 路由器 类设备的 Wi-Fi (IoT 专属) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
