---
disable-model-invocation: true
name: hs-iot-bacnet-bacnet-tv-web-panel-skill
description: "[BACNET] 智能电视/盒子 设备 × BACnet × Web 面板渗透｜# [BACNET] 智能电视/盒子 设备 × BACnet × Web 面板渗透"
metadata:
  tags: "bacnet,智能电视,盒子,设备,web,面板渗透,iot,bacnet-tv-web-panel,skill,md"
  category: "iot"
---

# [BACNET] 智能电视/盒子 设备 × BACnet × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能电视/盒子
- 攻击面：ADB/UPnP/DIAL + 遥控协议
- 高危点：ADB 5555 开放→安装应用、DIAL 投屏滥用、遥控协议重放
- 预期产出：屏幕控制权

## 二、协议要点：BACnet（47808/udp）
- 暴露面：楼宇自控；Who-Is 广播即可枚举全部设备
- 常用工具：bacnet-utils (bacwi/bacr) | nmap -sU -p47808 --script bacnet-info
- 攻击面：Who-Is 枚举→读对象（温度/门禁状态）→写对象篡改楼宇控制

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（BACnet × 智能电视/盒子）
1. 用 binwalk 为主要分析工具；nmap 先确认 47808/udp 端口/服务暴露（bacnet-utils (bacwi/bacr)）
2. 按「Web 面板渗透」流程操作；设备「智能电视/盒子」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 智能电视/盒子 类设备的 BACnet 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
