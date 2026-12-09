---
disable-model-invocation: true
name: hs-iot-modbus-modbus-vehicle-web-panel-alt1-skill
description: "[MODBUS] 车联网 TBox 设备 × Modbus TCP × Web 面板渗透｜# [MODBUS] 车联网 TBox 设备 × Modbus TCP × Web 面板渗透"
metadata:
  tags: "modbus,车联网,tbox,设备,tcp,web,面板渗透,iot,modbus-vehicle-web-panel-alt1,skill,md"
  category: "iot"
---

# [MODBUS] 车联网 TBox 设备 × Modbus TCP × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：Modbus TCP（502）
- 暴露面：无认证协议（协议层无密码）
- 常用工具：modbus_cli | mbtget | nmap -p502 --script modbus-discover
- 攻击面：读保持寄存器（工艺数据）→写线圈（直接控制设备）→写单个寄存器篡改设定值；工控场景危险度最高

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（Modbus TCP × 车联网 TBox）
1. 用 killerbee 为主要分析工具；nmap 先确认 502 端口/服务暴露（modbus_cli）
2. 按「Web 面板渗透」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 车联网 TBox 类设备的 Modbus TCP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
