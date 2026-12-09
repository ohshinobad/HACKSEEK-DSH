---
disable-model-invocation: true
name: hs-iot-proprietary-proprietary-ipcam-chip-debug-skill
description: "[PROPRIETARY] 网络摄像头 设备 × 私有协议 × 芯片级调试接口｜# [PROPRIETARY] 网络摄像头 设备 × 私有协议 × 芯片级调试接口"
metadata:
  tags: "proprietary,网络摄像头,设备,私有协议,芯片级调试接口,iot,proprietary-ipcam-chip-debug,skill,md"
  category: "iot"
---

# [PROPRIETARY] 网络摄像头 设备 × 私有协议 × 芯片级调试接口

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：网络摄像头
- 攻击面：RTSP + ONVIF + 移动 APP 云
- 高危点：RTSP 默认凭据（admin/12345 级）、ONVIF 弱口令、云端 API 越权（按序列号访问他人摄像头）
- 预期产出：实时画面、录像、云账号

## 二、协议要点：私有协议（任意）
- 暴露面：厂商自定义 TCP/UDP
- 常用工具：nmap 服务识别 | Wireshark 抓包逆向 | scapy 重放
- 攻击面：抓包对比命令序列→定位魔数/校验和算法→重放/伪造命令包

## 三、技术方案：芯片级调试接口
找 UART/JTAG/SWD 焊盘（丝印 TX RX GND / 4-10pin 排针）→ 接 USB-TTL / JTAG 调试器 → u-boot shell / JTAG 内存 dump

## 四、组合打法（私有协议 × 网络摄像头）
1. 用 firmwalker 为主要分析工具；nmap 先确认 任意 端口/服务暴露（nmap 服务识别）
2. 按「芯片级调试接口」流程操作；设备「网络摄像头」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- u-boot 密码：按任意键窗口极短 → 用 CTRL+C 风暴；JTAG 关闭的话查 eFUSE
- 网络摄像头 类设备的 私有协议 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
