---
disable-model-invocation: true
name: hs-iot-zwave-zwave-ipcam-web-panel-skill
description: "[ZWAVE] 网络摄像头 设备 × Z-Wave × Web 面板渗透｜# [ZWAVE] 网络摄像头 设备 × Z-Wave × Web 面板渗透"
metadata:
  tags: "zwave,网络摄像头,设备,z-wave,web,面板渗透,iot,zwave-ipcam-web-panel,skill,md"
  category: "iot"
---

# [ZWAVE] 网络摄像头 设备 × Z-Wave × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：网络摄像头
- 攻击面：RTSP + ONVIF + 移动 APP 云
- 高危点：RTSP 默认凭据（admin/12345 级）、ONVIF 弱口令、云端 API 越权（按序列号访问他人摄像头）
- 预期产出：实时画面、录像、云账号

## 二、协议要点：Z-Wave（908/909MHz）
- 暴露面：Sub-GHz 智能家居
- 常用工具：zwave-js | OpenZWave | SDR (rtl_433)
- 攻击面：网络密钥提取→命令重放（开门）；S2 未普及设备明文

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（Z-Wave × 网络摄像头）
1. 用 flashrom 为主要分析工具；nmap 先确认 908/909MHz 端口/服务暴露（zwave-js）
2. 按「Web 面板渗透」流程操作；设备「网络摄像头」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 网络摄像头 类设备的 Z-Wave 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
