---
title: "GraphQL 攻击面"
severity: medium
product: ""
versions: ""
ports: ""
keywords: "graphql,攻击面,next-gen,appsec,graphql-attacks-detect,md,攻击面｜web应用安全·发现阶段｜graphql,——,发现与判定要点"
entry: "- 探测输出覆盖全部入口点，未发现处也记录『已检查』"
verified: false
sources: "HACKSEEK · next-gen/appsec/graphql-attacks-detect.md"
---

# GraphQL 攻击面

> 域：Web应用安全 · 阶段：发现 · 难度：进阶
> 定位：GraphQL 攻击面 —— 发现与判定要点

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
# 内省枚举
curl -s -H 'Content-Type: application/json' -d '{"query":"{__schema{types{name fields{name type{name}}}}}"}' http://target/graphql
graphql-pathfinder http://target/graphql  # 或 graphw00f 指纹
```

## 验证方法
- 探测输出覆盖全部入口点，未发现处也记录『已检查』

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：graphql-attacks
- 用 skill_search 检索：web
- 用 skill_search 检索：检测
