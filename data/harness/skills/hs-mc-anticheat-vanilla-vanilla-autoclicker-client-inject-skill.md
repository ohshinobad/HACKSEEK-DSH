---
disable-model-invocation: true
name: hs-mc-anticheat-vanilla-vanilla-autoclicker-client-inject-skill
description: "[VANILLA] AutoClicker 随机化 × Vanilla 服务端 × 客户端注入｜# [VANILLA] AutoClicker 随机化 × Vanilla 服务端 × 客户端注入"
metadata:
  tags: "vanilla,autoclicker,随机化,服务端,客户端注入,mc-anticheat,vanilla-autoclicker-client-inject,skill,md"
  category: "mc-anticheat"
---

# [VANILLA] AutoClicker 随机化 × Vanilla 服务端 × 客户端注入

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：Vanilla 服务端
- 检测原理：内置基础检查（moved-too-quickly/moved-wrongly/速度上限包级拒绝）
- 审计入口：Minecraft 源码/Yarn 映射直接审计
- 关键难点：阈值宽松（moved-too-quickly=每 tick 位移上限），注意 client 与 server tick 顺序

## 二、技术方案：AutoClicker 随机化
1. 检测原理：CPS 分布（方差过小/间隔规律）、点击与转向相关性
2. 拟人：CPS 范围 8-14、间隔用对数正态分布、加入 20-80ms 抖动与偶发停顿
3. 统计抹平：长会话的自相关系数要接近真人数据集
4. 验证：用反作弊的 CPS 统计页（如有）对比真人基线

## 三、工具链：客户端注入
自研客户端/注入器（字节码注入）实现测试动作；模拟真人输入流
适配度：本组合（vanilla × autoclicker）下，优先用 客户端注入 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 固定间隔（恒定 100ms）是最强特征 → 必须随机化
- Vanilla 服务端 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
