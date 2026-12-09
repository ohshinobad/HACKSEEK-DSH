---
disable-model-invocation: true
name: hs-mc-anticheat-watchdog-watchdog-timer-client-inject-skill
description: "[WATCHDOG] 定时器/Tick 加速 × Watchdog (Hypixel) × 客户端注入｜# [WATCHDOG] 定时器/Tick 加速 × Watchdog (Hypixel) × 客户端注入"
metadata:
  tags: "watchdog,定时器,tick,加速,hypixel,客户端注入,mc-anticheat,watchdog-timer-client-inject,skill,md"
  category: "mc-anticheat"
---

# [WATCHDOG] 定时器/Tick 加速 × Watchdog (Hypixel) × 客户端注入

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：Watchdog (Hypixel)
- 检测原理：专有 ML/统计（不可见），延迟长、批量处罚
- 审计入口：闭源且私有 → 只能黑盒统计
- 关键难点：检测延迟数十秒→数百秒：无法即时验证，需长会话统计评估

## 二、技术方案：定时器/Tick 加速
1. 检测原理：统计每秒飞行包数（正常 ~20/s，加速会超）
2. 对齐：包速率贴合 tick 节奏（50ms），抖动 ±2-4ms 模拟网络
3. 事务对齐：Verus/Intave 对 transaction 包序敏感 → 保持 ping 补偿序列
4. 加速幅度：用二分法找阈值（如 1.02x 不 flag，1.05x flag）

## 三、工具链：客户端注入
自研客户端/注入器（字节码注入）实现测试动作；模拟真人输入流
适配度：本组合（watchdog × timer）下，优先用 客户端注入 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 长期统计会累积暴露 → 评估时短会话+归一化间隔
- Watchdog (Hypixel) 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
