---
title: "CRLF 与响应头注入"
severity: high
product: ""
versions: ""
ports: ""
keywords: "crlf,与响应头注入,next-gen,appsec,crlf-header-injection-impact,md,与响应头注入｜web应用安全·影响与组合阶段｜crlf,——,危害升级与链式组合"
entry: "- 升级链每一步均有证据，最终危害可量化"
verified: false
sources: "HACKSEEK · next-gen/appsec/crlf-header-injection-impact.md"
---

# CRLF 与响应头注入

> 域：Web应用安全 · 阶段：影响与组合 · 难度：进阶
> 定位：CRLF 与响应头注入 —— 危害升级与链式组合

## 目标与场景
把换行注入响应头：拆包投毒/cookie 注入/缓存联动。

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
# 组合：与缓存投毒联动持久化拆分响应
# 影响：全站访客 XSS/固定会话证据
```

## 验证方法
- 升级链每一步均有证据，最终危害可量化

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：crlf-header-injection
- 用 skill_search 检索：组合拳
- 用 skill_search 检索：横向
