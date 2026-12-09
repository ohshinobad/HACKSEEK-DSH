---
disable-model-invocation: true
name: hs-iot-dnp3-dnp3-plc-fw-analyze-alt1-skill
description: "[DNP3] 工控 PLC/SCADA 设备 × DNP3 × 固件分析｜# [DNP3] 工控 PLC/SCADA 设备 × DNP3 × 固件分析"
metadata:
  tags: "dnp3,工控,plc,scada,设备,固件分析,iot,dnp3-plc-fw-analyze-alt1,skill,md"
  category: "iot"
---

# [DNP3] 工控 PLC/SCADA 设备 × DNP3 × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：工控 PLC/SCADA
- 攻击面：Modbus/S7/DNP3 + 工程软件
- 高危点：协议无认证、工程软件弱口令、组态文件泄露
- 预期产出：工艺参数、梯形图逻辑（只读验证）

## 二、协议要点：DNP3（20000）
- 暴露面：电力 SCADA 主从协议
- 常用工具：nmap -p20000 --script dnp3-info | scapy 定制
- 攻击面：伪装主站读数据点；可写点的越权写（只验证不写）

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（DNP3 × 工控 PLC/SCADA）
1. 用 scapy 为主要分析工具；nmap 先确认 20000 端口/服务暴露（nmap -p20000 --script dnp3-info）
2. 按「固件分析」流程操作；设备「工控 PLC/SCADA」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 工控 PLC/SCADA 类设备的 DNP3 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
