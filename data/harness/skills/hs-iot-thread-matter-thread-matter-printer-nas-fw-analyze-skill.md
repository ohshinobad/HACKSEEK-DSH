---
disable-model-invocation: true
name: hs-iot-thread-matter-thread-matter-printer-nas-fw-analyze-skill
description: "[THREAD-MATTER] 打印机/NAS 设备 × Thread/Matter × 固件分析｜# [THREAD-MATTER] 打印机/NAS 设备 × Thread/Matter × 固件分析"
metadata:
  tags: "thread-matter,打印机,nas,设备,thread,matter,固件分析,iot,thread-matter-printer-nas-fw-analyze,skill,md"
  category: "iot"
---

# [THREAD-MATTER] 打印机/NAS 设备 × Thread/Matter × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：Thread/Matter（6LowPAN）
- 暴露面：新智能家居标准
- 常用工具：otbr (OpenThread Border Router) | Matter 控制器
- 攻击面：Matter 配对码泄露（打印在包装/二维码）→ 未授权配对；Thread 边界路由设备枚举

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（Thread/Matter × 打印机/NAS）
1. 用 mitmproxy 为主要分析工具；nmap 先确认 6LowPAN 端口/服务暴露（otbr (OpenThread Border Router)）
2. 按「固件分析」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 打印机/NAS 类设备的 Thread/Matter 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
