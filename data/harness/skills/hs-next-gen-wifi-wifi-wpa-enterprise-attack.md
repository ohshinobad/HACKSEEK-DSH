---
disable-model-invocation: true
name: hs-next-gen-wifi-wifi-wpa-enterprise-attack
description: "无线：WPA 企业网(EAP)（攻击）｜无线：WPA 企业网(EAP)（攻击）｜无线与网络·攻击阶段｜WPA 企业网(EAP) — 攻击手册"
metadata:
  tags: "无线,wpa,企业网,eap,攻击,next-gen,wifi,wifi-wpa-enterprise-attack,md,｜无线与网络·攻击阶段｜wpa,攻击手册"
  category: "next-gen"
---

# 无线：WPA 企业网(EAP)（攻击）

> 域：无线与网络 · 阶段：攻击 · 难度：进阶
> 定位：WPA 企业网(EAP) — 攻击手册

## 目标与场景
无线目标「WPA 企业网(EAP)」攻击验证（需物理/无线授权）。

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
# PEAP/TTLS 内层 MSCHAPv2：抓身份+响应 → hashcat -m 5500
EAP-TLS 证书校验缺陷：伪造 AP 证书测试
凭证收集：evil twin + 内网代理转发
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
- 用 skill_search 检索：wifi
- 用 skill_search 检索：wpa-enterprise
