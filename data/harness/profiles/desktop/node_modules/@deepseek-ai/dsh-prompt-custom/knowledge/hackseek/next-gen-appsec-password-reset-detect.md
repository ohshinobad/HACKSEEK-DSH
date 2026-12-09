---
title: "密码重置逻辑漏洞"
severity: high
product: ""
versions: ""
ports: ""
keywords: "密码重置逻辑漏洞,next-gen,appsec,password-reset-detect,md,密码重置逻辑漏洞｜web应用安全·发现阶段｜密码重置逻辑漏洞,——,发现与判定要点"
entry: "- 探测输出覆盖全部入口点，未发现处也记录『已检查』"
verified: false
sources: "HACKSEEK · next-gen/appsec/password-reset-detect.md"
---

# 密码重置逻辑漏洞

> 域：Web应用安全 · 阶段：发现 · 难度：进阶
> 定位：密码重置逻辑漏洞 —— 发现与判定要点

## 目标与场景
重置链路的每一步都可能错：host 头注入/可预测 token/响应泄露。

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
# 请求重置并审计邮件链接构造
curl -s -d 'email=user@target.com' http://target/reset -i
# Host 头注入测试
```

## 验证方法
- 探测输出覆盖全部入口点，未发现处也记录『已检查』

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：password-reset
- 用 skill_search 检索：web
- 用 skill_search 检索：检测
