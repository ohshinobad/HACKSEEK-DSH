---
disable-model-invocation: true
name: hs-iot-dnp3-dnp3-vehicle-ota-hijack-skill
description: "[DNP3] 车联网 TBox 设备 × DNP3 × OTA 升级劫持｜# [DNP3] 车联网 TBox 设备 × DNP3 × OTA 升级劫持"
metadata:
  tags: "dnp3,车联网,tbox,设备,ota,升级劫持,iot,dnp3-vehicle-ota-hijack,skill,md"
  category: "iot"
---

# [DNP3] 车联网 TBox 设备 × DNP3 × OTA 升级劫持

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：DNP3（20000）
- 暴露面：电力 SCADA 主从协议
- 常用工具：nmap -p20000 --script dnp3-info | scapy 定制
- 攻击面：伪装主站读数据点；可写点的越权写（只验证不写）

## 三、技术方案：OTA 升级劫持
抓 OTA 请求 → 检查是否 HTTPS/验签 → 中间人替换固件包（授权测试环境）→ 观察验签逻辑

## 四、组合打法（DNP3 × 车联网 TBox）
1. 用 nmap 为主要分析工具；nmap 先确认 20000 端口/服务暴露（nmap -p20000 --script dnp3-info）
2. 按「OTA 升级劫持」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 验签在 u-boot 还是应用层决定绕过难度；本技能只做验证不实际植入
- 车联网 TBox 类设备的 DNP3 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
