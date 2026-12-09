---
disable-model-invocation: true
name: hs-mc-anticheat-grimac-grimac-fly-java-agent-hook-skill
description: "[GRIMAC] 飞行/悬浮模拟 × GrimAC × Java Agent Hook｜# [GRIMAC] 飞行/悬浮模拟 × GrimAC × Java Agent Hook"
metadata:
  tags: "grimac,飞行,悬浮模拟,java,agent,hook,mc-anticheat,grimac-fly-java-agent-hook,skill,md"
  category: "mc-anticheat"
---

# [GRIMAC] 飞行/悬浮模拟 × GrimAC × Java Agent Hook

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：GrimAC
- 检测原理：预测引擎：服务端 100% 模拟玩家物理（含 1.8-1.21 全版本物理），偏离预测即 flag。最强免费反作弊。
- 审计入口：开源（github.com/GrimAnticheat/Grim）→ 预测器代码在 prediction engine 模块，可审计支持/不支持的状态
- 关键难点：绕过核心=让模拟器算出与你相同的结果：必须精确复刻版本物理（摩擦/碰撞/Attribute）

## 二、技术方案：飞行/悬浮模拟
1. 检测原理：survivalfly——空中位置连续性（重力 0.08/0.05 建模）
2. 合法例外：跳-重置（每次落地重置跳）、气泡、梯子、elytra、缓降
3. 模拟：贴边跳/水路移动让重力检测通过
4. 验证：垂直位移序列与物理模型逐 tick 对比

## 三、工具链：Java Agent Hook
自写 agent（premain/agentmain + Instrumentation + ASM）注入客户端/服务端：hook 反作弊检查方法（观察 flag 判定输入）、trace 事件、dump 类
适配度：本组合（grimac × fly）下，优先用 Java Agent Hook 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- Grim 对『未加事件的悬停』极敏感 → 只在合法例外场景内评估
- GrimAC 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
