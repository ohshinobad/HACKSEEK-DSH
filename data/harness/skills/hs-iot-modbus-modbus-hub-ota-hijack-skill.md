---
disable-model-invocation: true
name: hs-iot-modbus-modbus-hub-ota-hijack-skill
description: "[MODBUS] 智能家居中枢 设备 × Modbus TCP × OTA 升级劫持｜# [MODBUS] 智能家居中枢 设备 × Modbus TCP × OTA 升级劫持"
metadata:
  tags: "modbus,智能家居中枢,设备,tcp,ota,升级劫持,iot,modbus-hub-ota-hijack,skill,md"
  category: "iot"
---

# [MODBUS] 智能家居中枢 设备 × Modbus TCP × OTA 升级劫持

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能家居中枢
- 攻击面：MQTT/Zigbee 网关 + 本地面板
- 高危点：MQTT 匿名、本地面板未认证 RCE、Zigbee 入网密钥
- 预期产出：全屋设备控制权

## 二、协议要点：Modbus TCP（502）
- 暴露面：无认证协议（协议层无密码）
- 常用工具：modbus_cli | mbtget | nmap -p502 --script modbus-discover
- 攻击面：读保持寄存器（工艺数据）→写线圈（直接控制设备）→写单个寄存器篡改设定值；工控场景危险度最高

## 三、技术方案：OTA 升级劫持
抓 OTA 请求 → 检查是否 HTTPS/验签 → 中间人替换固件包（授权测试环境）→ 观察验签逻辑

## 四、组合打法（Modbus TCP × 智能家居中枢）
1. 用 hydra 为主要分析工具；nmap 先确认 502 端口/服务暴露（modbus_cli）
2. 按「OTA 升级劫持」流程操作；设备「智能家居中枢」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 验签在 u-boot 还是应用层决定绕过难度；本技能只做验证不实际植入
- 智能家居中枢 类设备的 Modbus TCP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
