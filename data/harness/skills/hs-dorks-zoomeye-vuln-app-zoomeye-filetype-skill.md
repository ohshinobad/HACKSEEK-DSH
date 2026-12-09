---
disable-model-invocation: true
name: hs-dorks-zoomeye-vuln-app-zoomeye-filetype-skill
description: "[ZOOMEYE] 已知漏洞版本应用（对版本号打） —— ZoomEye × 文件类型组合｜# [ZOOMEYE] 已知漏洞版本应用（对版本号打） —— ZoomEye × 文件类型组合"
metadata:
  tags: "zoomeye,已知漏洞版本应用,对版本号打,——,文件类型组合,dorks,vuln-app-zoomeye-filetype,skill,md"
  category: "dorks"
---

# [ZOOMEYE] 已知漏洞版本应用（对版本号打） —— ZoomEye × 文件类型组合

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：已知漏洞版本应用（对版本号打）

## 二、ZoomEye 语法要点
site:/hostname:/device:/app:/port:/country:

## 三、核心查询（ZoomEye 语法）
- `app:"thinkphp"`

## 四、变体应用：文件类型组合
与 filetype:pdf/xls/sql/ext: 组合聚焦文档类泄露

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
