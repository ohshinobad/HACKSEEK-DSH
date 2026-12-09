---
title: "SQL 注入：UNION 联合查询"
severity: high
product: ""
versions: ""
ports: ""
keywords: "sql,注入,union,联合查询,next-gen,appsec,sqli-union-bypass,md,联合查询｜web应用安全·绕过阶段｜sql,——,过滤,waf,绕过"
entry: "- 绕过后行为与直接利用一致，记录 WAF 拦截特征"
verified: false
sources: "HACKSEEK · next-gen/appsec/sqli-union-bypass.md"
---

# SQL 注入：UNION 联合查询

> 域：Web应用安全 · 阶段：绕过 · 难度：入门
> 定位：SQL 注入：UNION 联合查询 —— 过滤/WAF 绕过

## 目标与场景
列数对齐后直接回显数据，是效率最高的注入取数方式；核心是快速确定列数与回显位。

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
# 关键字过滤：UNioN SeLeCt 大小写混合 / /*!50000union*/ 版本注释
curl -s "http://target/item?id=-1 /*!50000UNION*/ /*!50000SELECT*/ 1,2,3-- -"
# 列数不齐：NULL 补位填充类型差异
curl -s "http://target/item?id=-1 UNION SELECT NULL,NULL,NULL,NULL-- -"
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
- 用 skill_search 检索：sqli-union
- 用 skill_search 检索：bypass
- 用 skill_search 检索：WAF
