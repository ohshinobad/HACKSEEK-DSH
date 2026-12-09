---
disable-model-invocation: true
name: hs-iot-thread-matter-thread-matter-medical-cloud-api-alt1-skill
description: "[THREAD-MATTER] 医疗设备 设备 × Thread/Matter × 云端 API 滥用｜# [THREAD-MATTER] 医疗设备 设备 × Thread/Matter × 云端 API 滥用"
metadata:
  tags: "thread-matter,医疗设备,设备,thread,matter,云端,api,滥用,iot,thread-matter-medical-cloud-api-alt1,skill,md"
  category: "iot"
---

# [THREAD-MATTER] 医疗设备 设备 × Thread/Matter × 云端 API 滥用

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：医疗设备
- 攻击面：老旧系统 + DICOM/HL7
- 高危点：DICOM 无认证（C-ECHO/存储）、HL7 消息伪造、老旧 Windows
- 预期产出：患者数据枚举（合规红线：只验证不导出）

## 二、协议要点：Thread/Matter（6LowPAN）
- 暴露面：新智能家居标准
- 常用工具：otbr (OpenThread Border Router) | Matter 控制器
- 攻击面：Matter 配对码泄露（打印在包装/二维码）→ 未授权配对；Thread 边界路由设备枚举

## 三、技术方案：云端 API 滥用
抓 APP 流量（mitmproxy + 证书）→ 拿 API 端点与鉴权方式 → 测越权（改设备 ID/用户 ID）→ 批量枚举接口限流

## 四、组合打法（Thread/Matter × 医疗设备）
1. 用 ch341a 为主要分析工具；nmap 先确认 6LowPAN 端口/服务暴露（otbr (OpenThread Border Router)）
2. 按「云端 API 滥用」流程操作；设备「医疗设备」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「proto-reverse」云端 API 滥用流程做越权验证

## 五、防坑
- APP 有证书绑定（SSL Pinning）→ frida 绕过（ objection pinning-disable）
- 医疗设备 类设备的 Thread/Matter 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
