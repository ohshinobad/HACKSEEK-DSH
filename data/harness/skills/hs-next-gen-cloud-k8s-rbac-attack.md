---
name: hs-next-gen-cloud-k8s-rbac-attack
description: "Kubernetes：RBAC 权限地图（利用）｜Kubernetes：RBAC 权限地图（利用）｜云安全·攻击利用阶段｜ClusterRole/Binding 即攻击图谱，can-i --list 是起点 —— 利用手法"
metadata:
  tags: "kubernetes,rbac,权限地图,利用,next-gen,cloud,k8s-rbac-attack,md,｜云安全·攻击利用阶段｜clusterrole,binding,即攻击图谱,can-i,list,是起点,——,利用手法"
  category: "next-gen"
---

# Kubernetes：RBAC 权限地图（利用）

> 域：云安全 · 阶段：攻击利用 · 难度：进阶
> 定位：ClusterRole/Binding 即攻击图谱，can-i --list 是起点 —— 利用手法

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
kubectl get clusterrolebinding admin-b -o json  # subjects 枚举可提权目标
kubectl create clusterrolebinding hack --clusterrole=cluster-admin --user=u  # 提权(授权)
kubectl create token SA  # SA token 签发(1.24+)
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
- 用 skill_search 检索：k8s
- 用 skill_search 检索：rbac
- 用 skill_search 检索：利用
