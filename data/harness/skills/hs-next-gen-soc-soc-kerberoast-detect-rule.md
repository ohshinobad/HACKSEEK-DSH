---
disable-model-invocation: true
name: hs-next-gen-soc-soc-kerberoast-detect-rule
description: "蓝队检测：Kerberoasting 检测（规则）｜蓝队检测：Kerberoasting 检测（规则）｜蓝队检测·检测规则阶段｜Kerberoasting 检测 — 检测规则"
metadata:
  tags: "蓝队检测,kerberoasting,检测,规则,next-gen,soc,soc-kerberoast-detect-rule,md,｜蓝队检测·检测规则阶段｜kerberoasting,检测规则"
  category: "next-gen"
---

# 蓝队检测：Kerberoasting 检测（规则）

> 域：蓝队检测 · 阶段：检测规则 · 难度：进阶
> 定位：Kerberoasting 检测 — 检测规则

## 目标与场景
为「Kerberoasting 检测」建立可落地的检测规则。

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
4769 RC4 加密 + 单账号大量 TGS
sigma：4769 count by user window 10m > 10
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
- 用 skill_search 检索：soc
- 用 skill_search 检索：检测
- 用 skill_search 检索：kerberoast-detect
