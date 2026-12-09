---
disable-model-invocation: true
name: hs-mc-anticheat-aac-aac-packet-level-java-agent-hook-skill
description: "[AAC] 数据包级操作 × AAC (Advanced Anti-Cheat) × Java Agent Hook｜# [AAC] 数据包级操作 × AAC (Advanced Anti-Cheat) × Java Agent Hook"
metadata:
  tags: "aac,数据包级操作,advanced,anti-cheat,java,agent,hook,mc-anticheat,aac-packet-level-java-agent-hook,skill,md"
  category: "mc-anticheat"
---

# [AAC] 数据包级操作 × AAC (Advanced Anti-Cheat) × Java Agent Hook

**授权声明**：仅对自有服务器或获得明确书面授权的反作弊系统做强度评估；本技能用于红队评估/反作弊研发验证，禁止用于破坏他人游戏环境。

## 一、反作弊机制：AAC (Advanced Anti-Cheat)
- 检测原理：启发式+统计：对移动做模式拟合，对战斗做角度/距离统计分布
- 审计入口：闭源 → 黑盒评估：只给合法输入观察 flag 类型编号反推检测点
- 关键难点：统计窗口短，突变敏感；平滑渐变行为穿透率高

## 二、技术方案：数据包级操作
1. 协议层：理解 MC 包顺序/事务（transaction/ping 语义）与压缩边界
2. 工具：ProtocolLib/PacketEvents（插件侧）或自研代理（Velocity 层）注入/改写
3. 时序：包间隔对齐 tick；split move（先转后移）规避组合检测
4. 验证：Wireshark/MC 协议解码器对比修改前后序列

## 三、工具链：Java Agent Hook
自写 agent（premain/agentmain + Instrumentation + ASM）注入客户端/服务端：hook 反作弊检查方法（观察 flag 判定输入）、trace 事件、dump 类
适配度：本组合（aac × packet-level）下，优先用 Java Agent Hook 落地

## 四、验证标准
- 每个结论附证据：flag 日志原文 / 统计分布对比 / 包序列
- 边界量化：给出不触发区间与触发区间（二分法测量）
- 长会话复验：短会话不 flag ≠ 安全，统计型反作弊需 ≥30 分钟复验
- 产出归档 /root/loot/<server>/ac-eval/

## 五、防坑
- 乱序/缺事务包是最快暴露方式 → 保持完整事务链
- AAC (Advanced Anti-Cheat) 的版本差异大（MC 1.8/1.12/1.21 物理不同）→ 物理常量必须匹配实服务器版本
- 修改前备份；评估结束还原所有测试配置
