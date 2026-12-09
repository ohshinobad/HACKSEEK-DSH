---
disable-model-invocation: true
name: hs-dorks-google-finance-google-country-skill
description: "[GOOGLE] 财务文档（合规红线：仅授权目标） —— Google × 限定国家/地区｜# [GOOGLE] 财务文档（合规红线：仅授权目标） —— Google × 限定国家/地区"
metadata:
  tags: "google,财务文档,合规红线,仅授权目标,——,限定国家,地区,dorks,finance-google-country,skill,md"
  category: "dorks"
---

# [GOOGLE] 财务文档（合规红线：仅授权目标） —— Google × 限定国家/地区

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：财务文档（合规红线：仅授权目标）

## 二、Google 语法要点
inurl/intitle/intext/filetype/ext/site/cache/before:2024-01-01/after:2023-06-01/-排除词 / OR 组合

## 三、核心查询（Google 语法）
- `ext:xls "salary" OR "工资"`
- `intitle:"index of" "财务"`
- `ext:pdf "invoice" site:target.com`
- Bing 等价：把语法换成 contains:/filetype: 语义（见引擎说明）

## 四、变体应用：限定国家/地区
Shodan/FOFA/ZoomEye 追加 country:XX / region:XX 聚焦地理范围

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
