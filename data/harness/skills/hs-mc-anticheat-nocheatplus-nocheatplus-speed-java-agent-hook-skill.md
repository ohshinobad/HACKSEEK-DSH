---
disable-model-invocation: true
name: hs-mc-anticheat-nocheatplus-nocheatplus-speed-java-agent-hook-skill
description: "[NOCHEATPLUS] 速度控制 × NoCheatPlus (NCP) × Java Agent Hook｜# [NOCHEATPLUS] 速度控制 × NoCheatPlus (NCP) × Java Agent Hook"
metadata:
  tags: "nocheatplus,速度控制,ncp,java,agent,hook,mc-anticheat,nocheatplus-speed-java-agent-hook,skill,md"
  category: "mc-anticheat"
---

# [NOCHEATPLUS] 速度控制 × NoCheatPlus (NCP) × Java Agent Hook

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：NoCheatPlus (NCP)
- 检测原理：阈值型检查器：moving(survivalfly/speed/fastfall)、fight(reach/angle/direction)、blockinteract。每个 check 独立阈值+VL 累计处罚。
- 审计入口：开源于 GitHub（github.com/NoCheatPlus/NoCheatPlus）→ 可直接源码审计每个 check 的判定公式
- 关键难点：阈值可配置性强，人类行为几乎不触发；弱点在 ping 补偿与例外权限（bypass 权限）

## 二、技术方案：速度控制
1. 检测原理：每 tick 位移超过物理上限（含 speed 属性/药水/疾跑加成）
2. 合法上限：疾跑跳连跳链（每跳 0.2 冲量）是合法最快 → 以此为基准
3. 微调：利用服务器 ping 补偿窗口 + 移动包分割（split moves）
4. 验证：对比合法玩家与测试行为的每 tick 位移直方图

## 三、工具链：Java Agent Hook
自写 agent（premain/agentmain + Instrumentation + ASM）注入客户端/服务端：hook 反作弊检查方法（观察 flag 判定输入）、trace 事件、dump 类
适配度：本组合（nocheatplus × speed）下，优先用 Java Agent Hook 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- Attributes（generic.movement_speed）修改会走合法通道 → 检查是否校验属性来源
- NoCheatPlus (NCP) 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
