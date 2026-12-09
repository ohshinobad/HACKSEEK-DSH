---
title: "GraphQL 攻击面"
severity: medium
product: ""
versions: ""
ports: ""
keywords: "graphql,攻击面,next-gen,appsec,graphql-attacks-fix,md,攻击面｜web应用安全·修复与验证阶段｜graphql,——,修复方案与回归验证"
entry: "- 回归扫描无命中 + 功能正常（不因修复破坏业务）"
verified: false
sources: "HACKSEEK · next-gen/appsec/graphql-attacks-fix.md"
---

# GraphQL 攻击面

> 域：Web应用安全 · 阶段：修复与验证 · 难度：进阶
> 定位：GraphQL 攻击面 —— 修复方案与回归验证

## 目标与场景
内省与批量操作是 GraphQL 特有面：枚举 schema 即拿到攻击地图。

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
# 修复：禁内省 + cost/depth 限制 + Dataloader 层鉴权
# 回归：内省 4xx + 爆破触发限速
```

## 验证方法
- 回归扫描无命中 + 功能正常（不因修复破坏业务）

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 修复后用本类 detect 命令回归验证为『无命中』
- 把修复点写进威胁模型与代码评审清单

## 关联检索
- 用 skill_search 检索：graphql-attacks
- 用 skill_search 检索：修复
- 用 skill_search 检索：加固
