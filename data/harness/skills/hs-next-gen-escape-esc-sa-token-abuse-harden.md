---
disable-model-invocation: true
name: hs-next-gen-escape-esc-sa-token-abuse-harden
description: "沙箱与取证：ServiceAccount Token 滥用（加固）｜沙箱与取证：ServiceAccount Token 滥用（加固）｜沙箱与取证·加固/归档阶段｜ServiceAccount Token 滥用 — 加固或归档"
metadata:
  tags: "沙箱与取证,serviceaccount,token,滥用,加固,next-gen,escape,esc-sa-token-abuse-harden,md,｜沙箱与取证·加固,归档阶段｜serviceaccount,加固或归档"
  category: "next-gen"
---

# 沙箱与取证：ServiceAccount Token 滥用（加固）

> 域：沙箱与取证 · 阶段：加固/归档 · 难度：进阶
> 定位：ServiceAccount Token 滥用 — 加固或归档

## 目标与场景
针对「ServiceAccount Token 滥用」实施加固或归档产出。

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
# RBAC 最小权限+token 轮换
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 加固后回归 attack 链应失败

## 关联检索
- 用 skill_search 检索：escape
- 用 skill_search 检索：sa-token-abuse
