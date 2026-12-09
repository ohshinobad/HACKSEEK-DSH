---
disable-model-invocation: true
name: hs-mc-anticheat-verus-verus-humanization-packet-lib-skill
description: "[VERUS] 全面拟人化 × Verus × ProtocolLib/PacketEvents｜# [VERUS] 全面拟人化 × Verus × ProtocolLib/PacketEvents"
metadata:
  tags: "verus,全面拟人化,protocollib,packetevents,mc-anticheat,verus-humanization-packet-lib,skill,md"
  category: "mc-anticheat"
---

# [VERUS] 全面拟人化 × Verus × ProtocolLib/PacketEvents

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：Verus
- 检测原理：预测+分批处理（batches），移动检查粒度细
- 审计入口：闭源
- 关键难点：对 tick 时序敏感 → timer 类需精确对齐事务

## 二、技术方案：全面拟人化
1. 数据驱动：用真人操作录制（replay mod/自录）提取分布特征（速度/角度/CPS/停顿）
2. 噪声注入：高斯/对数正态 + 长程相关性（真人有节奏性）
3. 统计验证：对反作弊统计指标做 KS 检验（模拟分布 vs 真人分布）
4. 持续校准：每次 flag 都回写参数 → 收敛到不触发区间

## 三、工具链：ProtocolLib/PacketEvents
服务端插件监听/改写包（PacketListener）→ 构造合法/非法包序列测试反作弊反应
适配度：本组合（verus × humanization）下，优先用 ProtocolLib/PacketEvents 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 过拟合单服务器统计 → 换服务器（不同反作弊）需重新校准
- Verus 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
