---
disable-model-invocation: true
name: hs-iot-mqtt-mqtt-router-web-panel-skill
description: "[MQTT] 路由器 设备 × MQTT × Web 面板渗透｜# [MQTT] 路由器 设备 × MQTT × Web 面板渗透"
metadata:
  tags: "mqtt,路由器,设备,web,面板渗透,iot,mqtt-router-web-panel,skill,md"
  category: "iot"
---

# [MQTT] 路由器 设备 × MQTT × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：MQTT（1883/8883）
- 暴露面：匿名订阅 # 可读全部主题；弱口令；未加密明文
- 常用工具：mosquitto_sub -h IP -t '#' -v | mosquitto_pub | mqtt-explorer
- 攻击面：匿名枚举主题树→发现控制主题（开关/舵机）→发布注入；broker 弱口令爆破；TLS 证书不校验

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（MQTT × 路由器）
1. 用 mitmproxy 为主要分析工具；nmap 先确认 1883/8883 端口/服务暴露（mosquitto_sub -h IP -t '#' -v）
2. 按「Web 面板渗透」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 路由器 类设备的 MQTT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
