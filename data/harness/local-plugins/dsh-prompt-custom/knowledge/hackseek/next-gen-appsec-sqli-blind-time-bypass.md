---
title: "SQL 注入：时间盲注"
severity: high
product: ""
versions: ""
ports: ""
keywords: "sql,注入,时间盲注,next-gen,appsec,sqli-blind-time-bypass,md,时间盲注｜web应用安全·绕过阶段｜sql,——,过滤,waf,绕过"
entry: "- 绕过后行为与直接利用一致，记录 WAF 拦截特征"
verified: false
sources: "HACKSEEK · next-gen/appsec/sqli-blind-time-bypass.md"
---

# SQL 注入：时间盲注

> 域：Web应用安全 · 阶段：绕过 · 难度：进阶
> 定位：SQL 注入：时间盲注 —— 过滤/WAF 绕过

## 目标与场景
页面完全无差异时的最后手段：SLEEP/WAITFOR 时延作信道；要控好并发与超时。

## 前置条件
- 已获书面授权（目标/范围/时间窗）
- 工作目录可写，工具链可用（见核心命令）
- 记录每步输出到现场记录文件

## 操作步骤
1. 核对授权范围与本条技能的适用性
2. 准备环境与目标信息（前置条件逐项确认）
3. 按核心命令从轻到重逐条执行，观察输出
4. 按验证方法确认效果，失败查『常见失败与修正』

## 核心命令
```bash
# SLEEP 被禁：benchmark 计算型时延 / 大结果集笛卡尔积
curl -s "http://target/item?id=1 AND IF(1=1,BENCHMARK(50000000,MD5('a')),0)"
# 无梯度响应：CONNECTION_ID() 锁表 / GET_LOCK 死锁法
```

## 验证方法
- 绕过后行为与直接利用一致，记录 WAF 拦截特征

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：sqli-blind-time
- 用 skill_search 检索：bypass
- 用 skill_search 检索：WAF
