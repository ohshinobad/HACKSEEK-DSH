---
disable-model-invocation: true
name: hs-iot-nb-iot-nb-iot-wearable-web-panel-skill
description: "[NB-IOT] 可穿戴设备 设备 × NB-IoT × Web 面板渗透｜# [NB-IOT] 可穿戴设备 设备 × NB-IoT × Web 面板渗透"
metadata:
  tags: "nb-iot,可穿戴设备,设备,web,面板渗透,iot,nb-iot-wearable-web-panel,skill,md"
  category: "iot"
---

# [NB-IOT] 可穿戴设备 设备 × NB-IoT × Web 面板渗透

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：可穿戴设备
- 攻击面：BLE + 配套 APP
- 高危点：BLE 健康数据明文、APP 云端 API 越权（他人健康数据）
- 预期产出：健康数据流

## 二、协议要点：NB-IoT（蜂窝）
- 暴露面：运营商蜂窝 IoT
- 常用工具：运营商侧平台 API 侦察
- 攻击面：云平台弱口令→批量设备管理 API（账号枚举→越权查看他人设备）

## 三、技术方案：Web 面板渗透
gobuster 扫路径 → 检查认证绕过（直接访问内部页面 / cookie 伪造）→ CGI 命令注入（ping/traceroute 功能点）→ 已知 CVE 对固件版本

## 四、组合打法（NB-IoT × 可穿戴设备）
1. 用 ch341a 为主要分析工具；nmap 先确认 蜂窝 端口/服务暴露（运营商侧平台 API 侦察）
2. 按「Web 面板渗透」流程操作；设备「可穿戴设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 命令注入用盲注验证（ping 回连自己）；固件版本号在页面 footer/headers
- 可穿戴设备 类设备的 NB-IoT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
