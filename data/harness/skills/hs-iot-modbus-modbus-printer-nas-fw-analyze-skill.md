---
disable-model-invocation: true
name: hs-iot-modbus-modbus-printer-nas-fw-analyze-skill
description: "[MODBUS] 打印机/NAS 设备 × Modbus TCP × 固件分析｜# [MODBUS] 打印机/NAS 设备 × Modbus TCP × 固件分析"
metadata:
  tags: "modbus,打印机,nas,设备,tcp,固件分析,iot,modbus-printer-nas-fw-analyze,skill,md"
  category: "iot"
---

# [MODBUS] 打印机/NAS 设备 × Modbus TCP × 固件分析

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：打印机/NAS
- 攻击面：IPP/LPD + SMB/管理面
- 高危点：IPP 无认证打印、PRET 工具（打印机作业控制）、NAS 固件已知 CVE
- 预期产出：打印文档、NAS 文件

## 二、协议要点：Modbus TCP（502）
- 暴露面：无认证协议（协议层无密码）
- 常用工具：modbus_cli | mbtget | nmap -p502 --script modbus-discover
- 攻击面：读保持寄存器（工艺数据）→写线圈（直接控制设备）→写单个寄存器篡改设定值；工控场景危险度最高

## 三、技术方案：固件分析
binwalk -Me firmware.bin 递归提取 → firmwalker 扫敏感文件（etc/shadow/passwd）→ 文件系统是 squashfs/jffs2 → 找 httpd/busybox 配置与硬编码密钥

## 四、组合打法（Modbus TCP × 打印机/NAS）
1. 用 proxmark3 为主要分析工具；nmap 先确认 502 端口/服务暴露（modbus_cli）
2. 按「固件分析」流程操作；设备「打印机/NAS」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- 加密固件：先找解密 loader；binwalk -E 熵分析判断加密区
- 打印机/NAS 类设备的 Modbus TCP 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
