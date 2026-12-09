---
disable-model-invocation: true
name: hs-dorks-bing-phpinfo-bing-netblock-skill
description: "[BING] phpinfo（环境/路径/密钥泄露） —— Bing × 网段聚焦｜# [BING] phpinfo（环境/路径/密钥泄露） —— Bing × 网段聚焦"
metadata:
  tags: "bing,phpinfo,环境,路径,密钥泄露,——,网段聚焦,dorks,phpinfo-bing-netblock,skill,md"
  category: "dorks"
---

# [BING] phpinfo（环境/路径/密钥泄露） —— Bing × 网段聚焦

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：phpinfo（环境/路径/密钥泄露）

## 二、Bing 语法要点
contains:（在 URL 中）/ filetype: / site: / ip:

## 三、核心查询（Bing 语法）
- `inurl:phpinfo.php`（Google 原版，Bing 部分语法兼容）
- `intitle:"phpinfo()"`（Google 原版，Bing 部分语法兼容）
- Bing 独有：`contains:url路径`（如 contains:.env）

## 四、变体应用：网段聚焦
Shodan net:10.0.0.0/8 或 Google site:in-addr.arpa 聚焦网段

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
