---
disable-model-invocation: true
name: hs-iot-zwave-zwave-wearable-fw-analyze-skill
description: "[ZWAVE] 可穿戴设备 设备 × Z-Wave × 固件分析｜# [ZWAVE] 可穿戴设备 设备 × Z-Wave × 固件分析"
metadata:
  tags: "zwave,可穿戴设备,设备,z-wave,固件分析,iot,zwave-wearable-fw-analyze,skill,md"
  category: "iot"
---

# [ZWAVE] 可穿戴设备 设备 × Z-Wave × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：可穿戴设备
- 攻击面：BLE + 配套 APP
- 高危点：BLE 健康数据明文、APP 云端 API 越权（他人健康数据）
- 预期产出：健康数据流

## 二、协议要点：Z-Wave（908/909MHz）
- 暴露面：Sub-GHz 智能家居
- 常用工具：zwave-js | OpenZWave | SDR (rtl_433)
- 攻击面：网络密钥提取→命令重放（开门）；S2 未普及设备明文

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（Z-Wave × 可穿戴设备）
1. 用 ghidra 为主要分析工具；nmap 先确认 908/909MHz 端口/服务暴露（zwave-js）
2. 按「固件分析」流程操作；设备「可穿戴设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 可穿戴设备 类设备的 Z-Wave 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
