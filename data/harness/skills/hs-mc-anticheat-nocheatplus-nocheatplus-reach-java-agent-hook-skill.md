---
disable-model-invocation: true
name: hs-mc-anticheat-nocheatplus-nocheatplus-reach-java-agent-hook-skill
description: "[NOCHEATPLUS] 攻击距离建模 × NoCheatPlus (NCP) × Java Agent Hook｜# [NOCHEATPLUS] 攻击距离建模 × NoCheatPlus (NCP) × Java Agent Hook"
metadata:
  tags: "nocheatplus,攻击距离建模,ncp,java,agent,hook,mc-anticheat,nocheatplus-reach-java-agent-hook,skill,md"
  category: "mc-anticheat"
---

# [NOCHEATPLUS] 攻击距离建模 × NoCheatPlus (NCP) × Java Agent Hook

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：NoCheatPlus (NCP)
- 检测原理：阈值型检查器：moving(survivalfly/speed/fastfall)、fight(reach/angle/direction)、blockinteract。每个 check 独立阈值+VL 累计处罚。
- 审计入口：开源于 GitHub（github.com/NoCheatPlus/NoCheatPlus）→ 可直接源码审计每个 check 的判定公式
- 关键难点：阈值可配置性强，人类行为几乎不触发；弱点在 ping 补偿与例外权限（bypass 权限）

## 二、技术方案：攻击距离建模
1. 检测原理：attacker 视角距离 > 3.0(1.8)/3.0x(1.9+ hitbox 插值)
2. 边界：利用插值/延迟窗口压到 3.0±0.02；移动目标 + ping 补偿
3. 验证：靶机固定位置→记录每次攻击的实际距离分布→统计超限比例

## 三、工具链：Java Agent Hook
自写 agent（premain/agentmain + Instrumentation + ASM）注入客户端/服务端：hook 反作弊检查方法（观察 flag 判定输入）、trace 事件、dump 类
适配度：本组合（nocheatplus × reach）下，优先用 Java Agent Hook 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 1.9+ 攻击冷却（attack cooldown）影响伤害不影响 reach 检测；别混淆
- NoCheatPlus (NCP) 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
