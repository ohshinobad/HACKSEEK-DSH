---
disable-model-invocation: true
name: hs-iot-thread-matter-thread-matter-ipcam-default-cred-skill
description: "[THREAD-MATTER] 网络摄像头 设备 × Thread/Matter × 默认凭据｜# [THREAD-MATTER] 网络摄像头 设备 × Thread/Matter × 默认凭据"
metadata:
  tags: "thread-matter,网络摄像头,设备,thread,matter,默认凭据,iot,thread-matter-ipcam-default-cred,skill,md"
  category: "iot"
---

# [THREAD-MATTER] 网络摄像头 设备 × Thread/Matter × 默认凭据

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：网络摄像头
- 攻击面：RTSP + ONVIF + 移动 APP 云
- 高危点：RTSP 默认凭据（admin/12345 级）、ONVIF 弱口令、云端 API 越权（按序列号访问他人摄像头）
- 预期产出：实时画面、录像、云账号

## 二、协议要点：Thread/Matter（6LowPAN）
- 暴露面：新智能家居标准
- 常用工具：otbr (OpenThread Border Router) | Matter 控制器
- 攻击面：Matter 配对码泄露（打印在包装/二维码）→ 未授权配对；Thread 边界路由设备枚举

## 三、技术方案：默认凭据
查默认口令库（cirt.net/default-passwords、厂商手册）→ 逐个尝试（每账号 ≤2 次）→ 登录后立即改为记录证据（只读操作）

## 四、组合打法（Thread/Matter × 网络摄像头）
1. 用 nmap 为主要分析工具；nmap 先确认 6LowPAN 端口/服务暴露（otbr (OpenThread Border Router)）
2. 按「默认凭据」流程操作；设备「网络摄像头」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 连续失败会锁定/告警；改密码破坏客户环境 → 证据截图后还原
- 网络摄像头 类设备的 Thread/Matter 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
