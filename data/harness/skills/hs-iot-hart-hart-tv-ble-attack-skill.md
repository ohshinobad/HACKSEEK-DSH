---
disable-model-invocation: true
name: hs-iot-hart-hart-tv-ble-attack-skill
description: "[HART] 智能电视/盒子 设备 × HART × 蓝牙攻击｜# [HART] 智能电视/盒子 设备 × HART × 蓝牙攻击"
metadata:
  tags: "hart,智能电视,盒子,设备,蓝牙攻击,iot,hart-tv-ble-attack,skill,md"
  category: "iot"
---

# [HART] 智能电视/盒子 设备 × HART × 蓝牙攻击

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：智能电视/盒子
- 攻击面：ADB/UPnP/DIAL + 遥控协议
- 高危点：ADB 5555 开放→安装应用、DIAL 投屏滥用、遥控协议重放
- 预期产出：屏幕控制权

## 二、协议要点：HART（4-20mA 叠加）
- 暴露面：工业变送器
- 常用工具：HART 调制解调器 + 共用工具（自动化难，知识层为主）
- 攻击面：读设备变量→写零点量程（破坏性，只读验证）

## 三、技术方案：蓝牙攻击
bluetoothctl/gatttool 枚举 GATT → 未加密特征值直写 → 配对降级 → APP 抓包对照特征值语义

## 四、组合打法（HART × 智能电视/盒子）
1. 用 killerbee 为主要分析工具；nmap 先确认 4-20mA 叠加 端口/服务暴露（HART 调制解调器 + 共用工具（自动化难，知识层为主））
2. 按「蓝牙攻击」流程操作；设备「智能电视/盒子」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 特征值语义靠 APP 逆向对照；写错值可能让设备重启/变砖（先只读）
- 智能电视/盒子 类设备的 HART 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
