---
disable-model-invocation: true
name: hs-dorks-zoomeye-finance-zoomeye-country-skill
description: "[ZOOMEYE] 财务文档（合规红线：仅授权目标） —— ZoomEye × 限定国家/地区｜# [ZOOMEYE] 财务文档（合规红线：仅授权目标） —— ZoomEye × 限定国家/地区"
metadata:
  tags: "zoomeye,财务文档,合规红线,仅授权目标,——,限定国家,地区,dorks,finance-zoomeye-country,skill,md"
  category: "dorks"
---

# [ZOOMEYE] 财务文档（合规红线：仅授权目标） —— ZoomEye × 限定国家/地区

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：财务文档（合规红线：仅授权目标）

## 二、ZoomEye 语法要点
site:/hostname:/device:/app:/port:/country:

## 三、核心查询（ZoomEye 语法）
- （ZoomEye 用 hostname/device 维度搜索同类资产）

## 四、变体应用：限定国家/地区
Shodan/FOFA/ZoomEye 追加 country:XX / region:XX 聚焦地理范围

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
