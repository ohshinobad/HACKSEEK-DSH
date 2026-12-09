---
disable-model-invocation: true
name: hs-hypixel-setbacks-false-positive
description: "Setback 处理：避免把网络抖动当成异常，含判定模型、对照实验与误报控制。"
metadata:
  category: "game-security"
---

# Hypixel 移动模拟与绕过分析 · Setback 处理 · 误报控制

> 适用：自建服务器反作弊测试、客户端行为研究与误报分析。仅在你有权测试的环境使用。

## 触发条件
- 需要理解/模拟 **Setback 处理（Setback 处理）** 在服务端的判定；
- 关注点：避免把网络抖动当成异常；
- 目标是降低异常特征、减少误报，而不是破坏服务器规则。

## 判定模型
1. 服务器按 tick 采样位置/朝向，计算位移、加速度与预期值；
2. 与阈值比较，连续异常触发 setback 或惩罚；
3. 延迟、抖动、丢包会影响采样，需要单独建模。

## 模拟与验证步骤
1. **建立基线**：正常移动 120 tick，记录位置、速度、onGround、包间隔；
2. **构造变量**：只改变一个因素（如起跳时机/转向速度），重复采样；
3. **对齐时钟**：用事务/回包确认服务器 tick，避免本地时间漂移；
4. **指标对比**：位移误差、速度峰值、连跳间隔、回弹次数；
5. **误报控制**：对 RTT>150ms 或抖动>40ms 的样本单独分组，不纳入异常判定。

## 分析要点（误报控制）
- 位置包与朝向包分离发送时，顺序与数量要匹配原版；
- ground 状态必须与实际落地时机一致，否则会被判定为飞行；
- 击退后空中阻力与摩擦要按版本常数复现；
- setback 后先恢复状态再继续，避免连续触发。

## 观测代码（示例）
```text
for each tick:
    pos, look, onGround = sample()
    expected = simulate(prev, input, friction, gravity)
    error = distance(pos, expected)
    log(tick, pos, look, onGround, error, rtt, jitter)
```

## 验证与结论
- 同一实验至少 3 组、每组 ≥120 tick；
- 结论分级：CONFIRMED / LIKELY / UNCONFIRMED；
- 只报告有日志与对照的结果，不把推测写成结论。

## 常见坑
- 把网络抖动误判为移动异常；
- 只测一个版本，换版本后常数变化；
- 忽略回包顺序，导致事务对不上；
- 过度平滑导致操作延迟，反而触发其他判定。

## 记录
- 新发现写入 `hs-lesson-*` 并追加索引，注明版本与网络条件。
