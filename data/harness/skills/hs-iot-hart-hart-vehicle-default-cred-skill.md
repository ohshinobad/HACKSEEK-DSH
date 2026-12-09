---
disable-model-invocation: true
name: hs-iot-hart-hart-vehicle-default-cred-skill
description: "[HART] 车联网 TBox 设备 × HART × 默认凭据｜# [HART] 车联网 TBox 设备 × HART × 默认凭据"
metadata:
  tags: "hart,车联网,tbox,设备,默认凭据,iot,hart-vehicle-default-cred,skill,md"
  category: "iot"
---

# [HART] 车联网 TBox 设备 × HART × 默认凭据

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：车联网 TBox
- 攻击面：CAN + 蜂窝 + 云
- 高危点：CAN 总线命令重放、云 API 车控越权（远程开锁/启动）
- 预期产出：CAN 报文库、车控 API

## 二、协议要点：HART（4-20mA 叠加）
- 暴露面：工业变送器
- 常用工具：HART 调制解调器 + 共用工具（自动化难，知识层为主）
- 攻击面：读设备变量→写零点量程（破坏性，只读验证）

## 三、技术方案：默认凭据
查默认口令库（cirt.net/default-passwords、厂商手册）→ 逐个尝试（每账号 ≤2 次）→ 登录后立即改为记录证据（只读操作）

## 四、组合打法（HART × 车联网 TBox）
1. 用 flashrom 为主要分析工具；nmap 先确认 4-20mA 叠加 端口/服务暴露（HART 调制解调器 + 共用工具（自动化难，知识层为主））
2. 按「默认凭据」流程操作；设备「车联网 TBox」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 连续失败会锁定/告警；改密码破坏客户环境 → 证据截图后还原
- 车联网 TBox 类设备的 HART 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
