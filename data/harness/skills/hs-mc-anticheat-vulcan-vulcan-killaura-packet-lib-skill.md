---
disable-model-invocation: true
name: hs-mc-anticheat-vulcan-vulcan-killaura-packet-lib-skill
description: "[VULCAN] KillAura 角度模拟 × Vulcan × ProtocolLib/PacketEvents｜# [VULCAN] KillAura 角度模拟 × Vulcan × ProtocolLib/PacketEvents"
metadata:
  tags: "vulcan,killaura,角度模拟,protocollib,packetevents,mc-anticheat,vulcan-killaura-packet-lib,skill,md"
  category: "mc-anticheat"
---

# [VULCAN] KillAura 角度模拟 × Vulcan × ProtocolLib/PacketEvents

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：Vulcan
- 检测原理：统计+预测混合：移动预测 + 战斗统计（clicks/angle/delta）
- 审计入口：闭源 → 社区大量 flag 类型记录可参考
- 关键难点：checkType 编号即检测点索引，观察 flag 反推

## 二、技术方案：KillAura 角度模拟
1. 检测原理：攻击瞬间视线角度突变（GCD 限制下不可能的角度序列）
2. GCD：Minecraft 视角增量被 sensitivity 量化（gcd = 2^-24 * sensitivity 相关）→ 模拟真实鼠标精度
3. 平滑：攻击前预转（提前瞄准）+ 平滑因子（二项式插值）而非瞬移
4. 验证：录制真人操作回放对比角度序列统计特征

## 三、工具链：ProtocolLib/PacketEvents
服务端插件监听/改写包（PacketListener）→ 构造合法/非法包序列测试反作弊反应
适配度：本组合（vulcan × killaura）下，优先用 ProtocolLib/PacketEvents 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- Grim 会校验 rotation 与移动的物理一致性 → 转向必须配合移动方向
- Vulcan 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
