---
disable-model-invocation: true
name: hs-iot-proprietary-proprietary-router-ble-attack-alt1-skill
description: "[PROPRIETARY] 路由器 设备 × 私有协议 × 蓝牙攻击｜# [PROPRIETARY] 路由器 设备 × 私有协议 × 蓝牙攻击"
metadata:
  tags: "proprietary,路由器,设备,私有协议,蓝牙攻击,iot,proprietary-router-ble-attack-alt1,skill,md"
  category: "iot"
---

# [PROPRIETARY] 路由器 设备 × 私有协议 × 蓝牙攻击

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：私有协议（任意）
- 暴露面：厂商自定义 TCP/UDP
- 常用工具：nmap 服务识别 | Wireshark 抓包逆向 | scapy 重放
- 攻击面：抓包对比命令序列→定位魔数/校验和算法→重放/伪造命令包

## 三、技术方案：蓝牙攻击
bluetoothctl/gatttool 枚举 GATT → 未加密特征值直写 → 配对降级 → APP 抓包对照特征值语义

## 四、组合打法（私有协议 × 路由器）
1. 用 hydra 为主要分析工具；nmap 先确认 任意 端口/服务暴露（nmap 服务识别）
2. 按「蓝牙攻击」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 特征值语义靠 APP 逆向对照；写错值可能让设备重启/变砖（先只读）
- 路由器 类设备的 私有协议 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
