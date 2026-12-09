---
disable-model-invocation: true
name: hs-mc-anticheat-custom-custom-packet-level-packet-lib-skill
description: "[CUSTOM] 数据包级操作 × 自研反作弊 × ProtocolLib/PacketEvents｜# [CUSTOM] 数据包级操作 × 自研反作弊 × ProtocolLib/PacketEvents"
metadata:
  tags: "custom,数据包级操作,自研反作弊,protocollib,packetevents,mc-anticheat,custom-packet-level-packet-lib,skill,md"
  category: "mc-anticheat"
---

# [CUSTOM] 数据包级操作 × 自研反作弊 × ProtocolLib/PacketEvents

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：自研反作弊
- 检测原理：未知实现（插件市场/私有）
- 审计入口：先看配置文件/日志格式 → 黑盒探测
- 关键难点：通用方法：binary search 行为边界（逐步放大动作幅度找 flag 阈值）

## 二、技术方案：数据包级操作
1. 协议层：理解 MC 包顺序/事务（transaction/ping 语义）与压缩边界
2. 工具：ProtocolLib/PacketEvents（插件侧）或自研代理（Velocity 层）注入/改写
3. 时序：包间隔对齐 tick；split move（先转后移）规避组合检测
4. 验证：Wireshark/MC 协议解码器对比修改前后序列

## 三、工具链：ProtocolLib/PacketEvents
服务端插件监听/改写包（PacketListener）→ 构造合法/非法包序列测试反作弊反应
适配度：本组合（custom × packet-level）下，优先用 ProtocolLib/PacketEvents 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 乱序/缺事务包是最快暴露方式 → 保持完整事务链
- 自研反作弊 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
