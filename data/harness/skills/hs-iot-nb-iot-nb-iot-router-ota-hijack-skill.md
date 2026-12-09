---
disable-model-invocation: true
name: hs-iot-nb-iot-nb-iot-router-ota-hijack-skill
description: "[NB-IOT] 路由器 设备 × NB-IoT × OTA 升级劫持｜# [NB-IOT] 路由器 设备 × NB-IoT × OTA 升级劫持"
metadata:
  tags: "nb-iot,路由器,设备,ota,升级劫持,iot,nb-iot-router-ota-hijack,skill,md"
  category: "iot"
---

# [NB-IOT] 路由器 设备 × NB-IoT × OTA 升级劫持

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：NB-IoT（蜂窝）
- 暴露面：运营商蜂窝 IoT
- 常用工具：运营商侧平台 API 侦察
- 攻击面：云平台弱口令→批量设备管理 API（账号枚举→越权查看他人设备）

## 三、技术方案：OTA 升级劫持
抓 OTA 请求 → 检查是否 HTTPS/验签 → 中间人替换固件包（授权测试环境）→ 观察验签逻辑

## 四、组合打法（NB-IoT × 路由器）
1. 用 flashrom 为主要分析工具；nmap 先确认 蜂窝 端口/服务暴露（运营商侧平台 API 侦察）
2. 按「OTA 升级劫持」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 验签在 u-boot 还是应用层决定绕过难度；本技能只做验证不实际植入
- 路由器 类设备的 NB-IoT 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
