---
disable-model-invocation: true
name: hs-next-gen-mobile-android-root-detect-bypass-harden
description: "Android：Root 检测绕过（加固）｜Android：Root 检测绕过（加固）｜移动安全·加固阶段｜Root 检测绕过 — 加固阶段实操手册"
metadata:
  tags: "android,root,检测绕过,加固,next-gen,mobile,android-root-detect-bypass-harden,md,｜移动安全·加固阶段｜root,加固阶段实操手册"
  category: "next-gen"
---

# Android：Root 检测绕过（加固）

> 域：移动安全 · 阶段：加固 · 难度：进阶
> 定位：Root 检测绕过 — 加固阶段实操手册

## 目标与场景
Android 平台「Root 检测绕过」加固与回归。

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
# 检测加固：多信号交叉（su 二进制+挂载+包名+selinux 状态）
SafetyNet/Play Integrity API 接入
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 加固后回归 attack 命令应失败

## 关联检索
- 用 skill_search 检索：android
- 用 skill_search 检索：root-detect-bypass
