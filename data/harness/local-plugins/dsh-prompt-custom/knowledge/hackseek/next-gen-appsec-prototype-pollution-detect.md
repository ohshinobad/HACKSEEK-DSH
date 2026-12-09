---
title: "原型污染"
severity: critical
product: ""
versions: ""
ports: ""
keywords: "原型污染,next-gen,appsec,prototype-pollution-detect,md,原型污染｜web应用安全·发现阶段｜原型污染,——,发现与判定要点"
entry: "- 探测输出覆盖全部入口点，未发现处也记录『已检查』"
verified: false
sources: "HACKSEEK · next-gen/appsec/prototype-pollution-detect.md"
---

# 原型污染

> 域：Web应用安全 · 阶段：发现 · 难度：高阶
> 定位：原型污染 —— 发现与判定要点

## 目标与场景
__proto__/constructor 注入改变全局行为：前端转 XSS，后端转 RCE 的桥。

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
# 探测：query/JSON 中的 __proto__ 键
curl -s "http://target/api/config?__proto__[admin]=1"
curl -s -H 'Content-Type: application/json' -d '{"__proto__":{"isAdmin":true}}' http://target/api/config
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
- 用 skill_search 检索：prototype-pollution
- 用 skill_search 检索：web
- 用 skill_search 检索：检测
