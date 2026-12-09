---
disable-model-invocation: true
name: hs-dorks-fofa-dir-listing-fofa-filetype-skill
description: "[FOFA] 目录列表（敏感文件入口） —— FOFA × 文件类型组合｜# [FOFA] 目录列表（敏感文件入口） —— FOFA × 文件类型组合"
metadata:
  tags: "fofa,目录列表,敏感文件入口,——,文件类型组合,dorks,dir-listing-fofa-filetype,skill,md"
  category: "dorks"
---

# [FOFA] 目录列表（敏感文件入口） —— FOFA × 文件类型组合

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：目录列表（敏感文件入口）

## 二、FOFA 语法要点
title=/body=/header=/domain=/icon_hash=/app=/country=/after="2024-01-01"

## 三、核心查询（FOFA 语法）
- `title="Index of /"`

## 四、变体应用：文件类型组合
与 filetype:pdf/xls/sql/ext: 组合聚焦文档类泄露

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
