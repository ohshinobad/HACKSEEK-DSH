---
disable-model-invocation: true
name: hs-dorks-shodan-api-docs-shodan-country-skill
description: "[SHODAN] API 文档（可测未授权接口） —— Shodan × 限定国家/地区｜# [SHODAN] API 文档（可测未授权接口） —— Shodan × 限定国家/地区"
metadata:
  tags: "shodan,api,文档,可测未授权接口,——,限定国家,地区,dorks,api-docs-shodan-country,skill,md"
  category: "dorks"
---

# [SHODAN] API 文档（可测未授权接口） —— Shodan × 限定国家/地区

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：API 文档（可测未授权接口）

## 二、Shodan 语法要点
product/version/hostname/port/country:-city/http.title/http.html/has_screenshot/after:

## 三、核心查询（Shodan 语法）
- `http.title:"Swagger UI"`
- 补充：`http.title:"Swagger UI" after:2025-01-01`（新暴露）

## 四、变体应用：限定国家/地区
Shodan/FOFA/ZoomEye 追加 country:XX / region:XX 聚焦地理范围

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
