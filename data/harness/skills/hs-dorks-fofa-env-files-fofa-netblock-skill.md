---
disable-model-invocation: true
name: hs-dorks-fofa-env-files-fofa-netblock-skill
description: "[FOFA] .env 配置泄露（数据库/密钥） —— FOFA × 网段聚焦｜# [FOFA] .env 配置泄露（数据库/密钥） —— FOFA × 网段聚焦"
metadata:
  tags: "fofa,env,配置泄露,数据库,密钥,——,网段聚焦,dorks,env-files-fofa-netblock,skill,md"
  category: "dorks"
---

# [FOFA] .env 配置泄露（数据库/密钥） —— FOFA × 网段聚焦

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：.env 配置泄露（数据库/密钥）

## 二、FOFA 语法要点
title=/body=/header=/domain=/icon_hash=/app=/country=/after="2024-01-01"

## 三、核心查询（FOFA 语法）
- `body="DB_PASSWORD=" && body=".env"`

## 四、变体应用：网段聚焦
Shodan net:10.0.0.0/8 或 Google site:in-addr.arpa 聚焦网段

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
