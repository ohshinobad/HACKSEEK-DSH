---
title: "Azure：Storage Account 与 SAS（加固）"
severity: critical
product: ""
versions: ""
ports: ""
keywords: "azure,storage,account,sas,加固,next-gen,cloud,azure-storage-harden,md,｜云安全·加固阶段｜sas,token,过期,权限,公开容器三线泄露,——,加固与审计"
entry: "- 命令输出与预期一致（exit=0 / 返回数据结构完整）"
verified: false
sources: "HACKSEEK · next-gen/cloud/azure-storage-harden.md"
---

# Azure：Storage Account 与 SAS（加固）

> 域：云安全 · 阶段：加固 · 难度：进阶
> 定位：SAS Token 过期/权限/公开容器三线泄露 —— 加固与审计

## 目标与场景
对 Azure Storage Account 与 SAS 实施加固并建立持续审计，回归验证攻击面收敛。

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
az storage account update --name acc --min-tls-version TLS1_2 --allow-shared-key-access false
az monitor diagnostic-settings create --name blob-audit --resource ACC-BLOB --logs '[{"category":"StorageRead","enabled":true}]'
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 加固后回归 attack 命令应全部失败
- 审计命令纳入例行基线检查

## 关联检索
- 用 skill_search 检索：azure
- 用 skill_search 检索：storage
- 用 skill_search 检索：加固
