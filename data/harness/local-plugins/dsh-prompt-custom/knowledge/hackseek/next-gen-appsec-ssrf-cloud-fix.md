---
title: "SSRF：云元数据与凭证窃取"
severity: high
product: ""
versions: ""
ports: ""
keywords: "ssrf,云元数据与凭证窃取,next-gen,appsec,ssrf-cloud-fix,md,云元数据与凭证窃取｜web应用安全·修复与验证阶段｜ssrf,——,修复方案与回归验证"
entry: "- 回归扫描无命中 + 功能正常（不因修复破坏业务）"
verified: false
sources: "HACKSEEK · next-gen/appsec/ssrf-cloud-fix.md"
---

# SSRF：云元数据与凭证窃取

> 域：Web应用安全 · 阶段：修复与验证 · 难度：高阶
> 定位：SSRF：云元数据与凭证窃取 —— 修复方案与回归验证

## 目标与场景
元数据端点是云上 SSRF 的皇冠：拿到临时凭证即可横向进整套云资源。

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
# 修复：IMDSv2 强制 + 元数据代理白名单 + 凭证短周期
# 检测：CloudTrail 对 AssumeRole 异常来源告警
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
- 用 skill_search 检索：ssrf-cloud
- 用 skill_search 检索：修复
- 用 skill_search 检索：加固
