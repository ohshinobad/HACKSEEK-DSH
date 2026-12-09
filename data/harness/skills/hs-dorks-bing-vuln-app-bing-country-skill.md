---
disable-model-invocation: true
name: hs-dorks-bing-vuln-app-bing-country-skill
description: "[BING] 已知漏洞版本应用（对版本号打） —— Bing × 限定国家/地区｜# [BING] 已知漏洞版本应用（对版本号打） —— Bing × 限定国家/地区"
metadata:
  tags: "bing,已知漏洞版本应用,对版本号打,——,限定国家,地区,dorks,vuln-app-bing-country,skill,md"
  category: "dorks"
---

# [BING] 已知漏洞版本应用（对版本号打） —— Bing × 限定国家/地区

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：已知漏洞版本应用（对版本号打）

## 二、Bing 语法要点
contains:（在 URL 中）/ filetype: / site: / ip:

## 三、核心查询（Bing 语法）
- `inurl:viewforum.php "powered by phpbb"`（Google 原版，Bing 部分语法兼容）
- `inurl:"dir/listing" jsp`（Google 原版，Bing 部分语法兼容）
- Bing 独有：`contains:url路径`（如 contains:.env）

## 四、变体应用：限定国家/地区
Shodan/FOFA/ZoomEye 追加 country:XX / region:XX 聚焦地理范围

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
