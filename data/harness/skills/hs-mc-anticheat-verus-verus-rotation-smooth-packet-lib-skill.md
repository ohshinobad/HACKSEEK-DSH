---
disable-model-invocation: true
name: hs-mc-anticheat-verus-verus-rotation-smooth-packet-lib-skill
description: "[VERUS] 平滑转向 × Verus × ProtocolLib/PacketEvents｜# [VERUS] 平滑转向 × Verus × ProtocolLib/PacketEvents"
metadata:
  tags: "verus,平滑转向,protocollib,packetevents,mc-anticheat,verus-rotation-smooth-packet-lib,skill,md"
  category: "mc-anticheat"
---

# [VERUS] 平滑转向 × Verus × ProtocolLib/PacketEvents

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：Verus
- 检测原理：预测+分批处理（batches），移动检查粒度细
- 审计入口：闭源
- 关键难点：对 tick 时序敏感 → timer 类需精确对齐事务

## 二、技术方案：平滑转向
1. 检测原理：GCD 检查（rotation delta 与 sensitivity 量化步长不匹配）、角速度上限、圆弧轨迹
2. 还原 sensitivity：从客户端设置反推量化步长 → 所有可能 yaw 都是步长整数倍
3. 平滑实现：贝塞尔/样条路径 + 步长对齐
4. 验证：对 rotation delta 做 GCD 分析（真人数据 vs 模拟数据）

## 三、工具链：ProtocolLib/PacketEvents
服务端插件监听/改写包（PacketListener）→ 构造合法/非法包序列测试反作弊反应
适配度：本组合（verus × rotation-smooth）下，优先用 ProtocolLib/PacketEvents 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- sensitivity=0 时无量化 → GCD 检测失效（部分反作弊会额外校验）
- Verus 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
