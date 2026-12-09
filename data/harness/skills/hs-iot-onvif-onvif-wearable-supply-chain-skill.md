---
disable-model-invocation: true
name: hs-iot-onvif-onvif-wearable-supply-chain-skill
description: "[ONVIF] 可穿戴设备 设备 × ONVIF (摄像头) × 供应链固件后门｜# [ONVIF] 可穿戴设备 设备 × ONVIF (摄像头) × 供应链固件后门"
metadata:
  tags: "onvif,可穿戴设备,设备,摄像头,供应链固件后门,iot,onvif-wearable-supply-chain,skill,md"
  category: "iot"
---

# [ONVIF] 可穿戴设备 设备 × ONVIF (摄像头) × 供应链固件后门

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：可穿戴设备
- 攻击面：BLE + 配套 APP
- 高危点：BLE 健康数据明文、APP 云端 API 越权（他人健康数据）
- 预期产出：健康数据流

## 二、协议要点：ONVIF (摄像头)（8899/80）
- 暴露面：摄像头互操作标准，WS-UsernameToken 弱认证
- 常用工具：nmap -p8899 --script onvif-info | onvif 工具集
- 攻击面：GetProfiles/GetStreamUri 拿 RTSP 路径→rtsp 默认凭据→直看画面

## 三、技术方案：供应链固件后门
对比官方固件与设备实机固件哈希 → 逆向第三方组件版本 → 检查已知后门（Mozi/Mirai 特征）

## 四、组合打法（ONVIF (摄像头) × 可穿戴设备）
1. 用 binwalk 为主要分析工具；nmap 先确认 8899/80 端口/服务暴露（nmap -p8899 --script onvif-info）
2. 按「供应链固件后门」流程操作；设备「可穿戴设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 固件差异可能只是厂商定制 → 以行为分析（外连域名/端口）为准
- 可穿戴设备 类设备的 ONVIF (摄像头) 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
