---
disable-model-invocation: true
name: hs-next-gen-osint-osint-social-username-verify
description: "OSINT：用户名全网画像（验证）｜OSINT：用户名全网画像（验证）｜开源情报·验证阶段｜用户名全网画像 — 验证"
metadata:
  tags: "osint,用户名全网画像,验证,next-gen,osint-social-username-verify,md,｜开源情报·验证阶段｜用户名全网画像"
  category: "next-gen"
---

# OSINT：用户名全网画像（验证）

> 域：开源情报 · 阶段：验证 · 难度：入门
> 定位：用户名全网画像 — 验证

## 目标与场景
对「用户名全网画像」收集结果做归属与时效验证，输出置信度标注（CONFIRMED/LIKELY）。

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
命中账号归属验证（头像/发帖时间线）
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：osint
- 用 skill_search 检索：social-username
