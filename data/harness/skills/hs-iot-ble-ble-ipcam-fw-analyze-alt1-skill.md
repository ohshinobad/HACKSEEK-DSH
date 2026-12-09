---
disable-model-invocation: true
name: hs-iot-ble-ble-ipcam-fw-analyze-alt1-skill
description: "[BLE] 网络摄像头 设备 × BLE 蓝牙 × 固件分析｜# [BLE] 网络摄像头 设备 × BLE 蓝牙 × 固件分析"
metadata:
  tags: "ble,网络摄像头,设备,蓝牙,固件分析,iot,ble-ipcam-fw-analyze-alt1,skill,md"
  category: "iot"
---

# [BLE] 网络摄像头 设备 × BLE 蓝牙 × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：网络摄像头
- 攻击面：RTSP + ONVIF + 移动 APP 云
- 高危点：RTSP 默认凭据（admin/12345 级）、ONVIF 弱口令、云端 API 越权（按序列号访问他人摄像头）
- 预期产出：实时画面、录像、云账号

## 二、协议要点：BLE 蓝牙（N/A）
- 暴露面：GATT 服务/特征值；配对模式漏洞
- 常用工具：bluetoothctl | gatttool -b MAC --char-write-req | bettercap ble.recon
- 攻击面：GATT 枚举→未保护特征值直接写→配对降级（Just Works）→嗅探

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（BLE 蓝牙 × 网络摄像头）
1. 用 hydra 为主要分析工具；nmap 先确认 N/A 端口/服务暴露（bluetoothctl）
2. 按「固件分析」流程操作；设备「网络摄像头」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 网络摄像头 类设备的 BLE 蓝牙 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
