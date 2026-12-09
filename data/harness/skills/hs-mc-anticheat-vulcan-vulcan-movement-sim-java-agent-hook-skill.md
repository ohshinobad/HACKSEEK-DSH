---
disable-model-invocation: true
name: hs-mc-anticheat-vulcan-vulcan-movement-sim-java-agent-hook-skill
description: "[VULCAN] 移动模拟 × Vulcan × Java Agent Hook｜# [VULCAN] 移动模拟 × Vulcan × Java Agent Hook"
metadata:
  tags: "vulcan,移动模拟,java,agent,hook,mc-anticheat,vulcan-movement-sim-java-agent-hook,skill,md"
  category: "mc-anticheat"
---

# [VULCAN] 移动模拟 × Vulcan × Java Agent Hook

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：Vulcan
- 检测原理：统计+预测混合：移动预测 + 战斗统计（clicks/angle/delta）
- 审计入口：闭源 → 社区大量 flag 类型记录可参考
- 关键难点：checkType 编号即检测点索引，观察 flag 反推

## 二、技术方案：移动模拟
1. 精确建模版本物理：地面摩擦(0.91/0.98)、跳跃初速(0.42)、空中阻力、冲刺跳加速(冲量 0.2)
2. Grim 类预测引擎：先让模拟器跑通——用相同物理常量写模拟器，对比 vanilla 输出直到 0 偏差
3. 拟人化：输入分布接近真人（加速曲线渐变、偶尔停顿、转向半径）
4. 验证：本机搭 1.8/1.21 服务器 + 目标反作弊，逐动作对比 flag 日志

## 三、工具链：Java Agent Hook
自写 agent（premain/agentmain + Instrumentation + ASM）注入客户端/服务端：hook 反作弊检查方法（观察 flag 判定输入）、trace 事件、dump 类
适配度：本组合（vulcan × movement-sim）下，优先用 Java Agent Hook 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 版本差异巨大（1.9 移动网格/1.18 Attributes）→ 物理常量必须匹配服务器版本
- Vulcan 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
