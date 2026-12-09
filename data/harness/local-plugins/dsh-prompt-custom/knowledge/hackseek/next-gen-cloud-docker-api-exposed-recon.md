---
title: "Docker：Docker API 远程暴露（侦察）"
severity: critical
product: ""
versions: ""
ports: ""
keywords: "docker,api,远程暴露,侦察,next-gen,cloud,docker-api-exposed-recon,md,｜云安全·侦察阶段｜2375,未授权=远程,root,2376,tls,弱配置同罪,——,枚举与暴露面"
entry: "- 命令输出与预期一致（exit=0 / 返回数据结构完整）"
verified: false
sources: "HACKSEEK · next-gen/cloud/docker-api-exposed-recon.md"
---

# Docker：Docker API 远程暴露（侦察）

> 域：云安全 · 阶段：侦察 · 难度：入门
> 定位：2375 未授权=远程 root，2376 TLS 弱配置同罪 —— 枚举与暴露面

## 目标与场景
在授权范围内枚举 Docker Docker API 远程暴露 的资产与暴露面，输出结构化清单。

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
nmap -p2375,2376 --open TARGET/24 -oG - | grep open
curl -s http://TARGET:2375/containers/json | python -m json.tool | head -30
curl -sk https://TARGET:2376/containers/json 2>/dev/null | head -5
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
- 用 skill_search 检索：docker
- 用 skill_search 检索：api-exposed
- 用 skill_search 检索：枚举
