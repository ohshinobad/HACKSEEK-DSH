---
disable-model-invocation: true
name: hs-iot-s7-s7-tv-wireless-sniff-alt1-skill
description: "[S7] 智能电视/盒子 设备 × Siemens S7 × 无线嗅探｜# [S7] 智能电视/盒子 设备 × Siemens S7 × 无线嗅探"
metadata:
  tags: "s7,智能电视,盒子,设备,siemens,无线嗅探,iot,s7-tv-wireless-sniff-alt1,skill,md"
  category: "iot"
---

# [S7] 智能电视/盒子 设备 × Siemens S7 × 无线嗅探

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能电视/盒子
- 攻击面：ADB/UPnP/DIAL + 遥控协议
- 高危点：ADB 5555 开放→安装应用、DIAL 投屏滥用、遥控协议重放
- 预期产出：屏幕控制权

## 二、协议要点：Siemens S7（102）
- 暴露面：PLC 直连；老固件无认证
- 常用工具：nmap -p102 --script s7-info | plcscan | snap7 python 库
- 攻击面：读 CPU 状态→下载/上传 DB 块→启停 CPU（Stop 破坏性，只做只读验证）

## 三、技术方案：无线嗅探
对应协议抓包工具（KillerBee/Wireshark/rtl_433）→ 被动收集（入网瞬间最有价值）→ 分析明文字段与重放窗口

## 四、组合打法（Siemens S7 × 智能电视/盒子）
1. 用 wireshark 为主要分析工具；nmap 先确认 102 端口/服务暴露（nmap -p102 --script s7-info）
2. 按「无线嗅探」流程操作；设备「智能电视/盒子」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密包无法直接看 → 等配对/OTA 瞬间抓密钥
- 智能电视/盒子 类设备的 Siemens S7 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
