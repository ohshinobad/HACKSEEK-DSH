---
title: "Azure：VM 扩展与 RunCommand（利用）"
severity: critical
product: ""
versions: ""
ports: ""
keywords: "azure,vm,扩展与,runcommand,利用,next-gen,cloud,azure-vm-extensions-attack,md,｜云安全·攻击利用阶段｜customscript,扩展历史含明文命令与密钥,——,利用手法"
entry: "- 命令输出与预期一致（exit=0 / 返回数据结构完整）"
verified: false
sources: "HACKSEEK · next-gen/cloud/azure-vm-extensions-attack.md"
---

# Azure：VM 扩展与 RunCommand（利用）

> 域：云安全 · 阶段：攻击利用 · 难度：进阶
> 定位：CustomScript 扩展历史含明文命令与密钥 —— 利用手法

## 目标与场景
基于侦察结果实施最小化利用验证，每步留证据（命令+输出），不破坏业务。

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
az vm run-command invoke --resource-group g --vm-name v --command-id RunPowerShellScript --scripts 'whoami'
az vm extension set -n CustomScript --vm-name v --publisher Microsoft.Compute --settings file://cfg.json
cat /var/lib/waagent/CustomScriptHandler/*/download/0/*.ps1  # 实例内扩展历史
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 命令权限不足时先确认身份与角色边界，再申请授权扩面

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：azure
- 用 skill_search 检索：vm-extensions
- 用 skill_search 检索：利用
