---
disable-model-invocation: true
name: hs-dorks-shodan-finance-shodan-netblock-skill
description: "[SHODAN] 财务文档（合规红线：仅授权目标） —— Shodan × 网段聚焦｜# [SHODAN] 财务文档（合规红线：仅授权目标） —— Shodan × 网段聚焦"
metadata:
  tags: "shodan,财务文档,合规红线,仅授权目标,——,网段聚焦,dorks,finance-shodan-netblock,skill,md"
  category: "dorks"
---

# [SHODAN] 财务文档（合规红线：仅授权目标） —— Shodan × 网段聚焦

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：财务文档（合规红线：仅授权目标）

## 二、Shodan 语法要点
product/version/hostname/port/country:-city/http.title/http.html/has_screenshot/after:

## 三、核心查询（Shodan 语法）
- （此类以网页索引为主，Shodan 用法：搜索其 banner 特征后结合 finance）
- 补充：`http.title:"index" after:2025-01-01`（新暴露）

## 四、变体应用：网段聚焦
Shodan net:10.0.0.0/8 或 Google site:in-addr.arpa 聚焦网段

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
