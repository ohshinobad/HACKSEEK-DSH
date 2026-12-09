---
title: "XSS：反射型"
severity: high
product: ""
versions: ""
ports: ""
keywords: "xss,反射型,next-gen,appsec,xss-reflected-bypass,md,反射型｜web应用安全·绕过阶段｜xss,——,过滤,waf,绕过"
entry: "- 绕过后行为与直接利用一致，记录 WAF 拦截特征"
verified: false
sources: "HACKSEEK · next-gen/appsec/xss-reflected-bypass.md"
---

# XSS：反射型

> 域：Web应用安全 · 阶段：绕过 · 难度：入门
> 定位：XSS：反射型 —— 过滤/WAF 绕过

## 目标与场景
输入即回显的脚本注入：从参数指纹到利用载荷到打cookie，一条链完成劫持证明。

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
# WAF 绕过：大小写/编码/标签变换
curl -s "http://target/search?q=<ScRiPt>alert(1)</ScRiPt>"
curl -s "http://target/search?q=%3Cimg%20src%3Dx%20onerror%3D%27alert(1)%27%3E"
# 标签白名单：SVG/详情展开/表单 autofocus 等冷门事件
```

## 验证方法
- 绕过后行为与直接利用一致，记录 WAF 拦截特征

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：xss-reflected
- 用 skill_search 检索：bypass
- 用 skill_search 检索：WAF
