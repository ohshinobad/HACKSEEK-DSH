---
disable-model-invocation: true
name: hs-iot-onvif-onvif-router-web-panel-alt1-skill
description: "[ONVIF] 路由器 设备 × ONVIF (摄像头) × Web 面板渗透｜# [ONVIF] 路由器 设备 × ONVIF (摄像头) × Web 面板渗透"
metadata:
  tags: "onvif,路由器,设备,摄像头,web,面板渗透,iot,onvif-router-web-panel-alt1,skill,md"
  category: "iot"
---

# [ONVIF] 路由器 设备 × ONVIF (摄像头) × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：ONVIF (摄像头)（8899/80）
- 暴露面：摄像头互操作标准，WS-UsernameToken 弱认证
- 常用工具：nmap -p8899 --script onvif-info | onvif 工具集
- 攻击面：GetProfiles/GetStreamUri 拿 RTSP 路径→rtsp 默认凭据→直看画面

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（ONVIF (摄像头) × 路由器）
1. 用 hydra 为主要分析工具；nmap 先确认 8899/80 端口/服务暴露（nmap -p8899 --script onvif-info）
2. 按「Web 面板渗透」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 路由器 类设备的 ONVIF (摄像头) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
