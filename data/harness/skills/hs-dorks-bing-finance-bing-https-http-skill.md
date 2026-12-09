---
disable-model-invocation: true
name: hs-dorks-bing-finance-bing-https-http-skill
description: "[BING] 财务文档（合规红线：仅授权目标） —— Bing × 协议变体｜# [BING] 财务文档（合规红线：仅授权目标） —— Bing × 协议变体"
metadata:
  tags: "bing,财务文档,合规红线,仅授权目标,——,协议变体,dorks,finance-bing-https-http,skill,md"
  category: "dorks"
---

# [BING] 财务文档（合规红线：仅授权目标） —— Bing × 协议变体

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：财务文档（合规红线：仅授权目标）

## 二、Bing 语法要点
contains:（在 URL 中）/ filetype: / site: / ip:

## 三、核心查询（Bing 语法）
- `ext:xls "salary" OR "工资"`（Google 原版，Bing 部分语法兼容）
- `intitle:"index of" "财务"`（Google 原版，Bing 部分语法兼容）
- Bing 独有：`contains:url路径`（如 contains:.env）

## 四、变体应用：协议变体
同一 dork 分别查 http:// 与 https:// 版本（收录常不同）

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
