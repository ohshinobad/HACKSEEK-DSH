---
title: "XSS：DOM 型"
severity: critical
product: ""
versions: ""
ports: ""
keywords: "xss,dom,next-gen,appsec,xss-dom-detect,md,型｜web应用安全·发现阶段｜xss,——,发现与判定要点"
entry: "- 探测输出覆盖全部入口点，未发现处也记录『已检查』"
verified: false
sources: "HACKSEEK · next-gen/appsec/xss-dom-detect.md"
---

# XSS：DOM 型

> 域：Web应用安全 · 阶段：发现 · 难度：高阶
> 定位：XSS：DOM 型 —— 发现与判定要点

## 目标与场景
前端 JS 把不可信数据写进 sink：sources→sink 链审计是核心方法论。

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
# 静态审计 sources/sinks
npx --yes @microsoft/DevSkim --input-dir ./static -i javascript
grep -rEn 'innerHTML|outerHTML|document\.write|eval\(|location\.(href|search|hash)' ./static --include=*.js | head -30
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
- 用 skill_search 检索：xss-dom
- 用 skill_search 检索：web
- 用 skill_search 检索：检测
