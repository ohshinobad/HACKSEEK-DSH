---
disable-model-invocation: true
name: hs-dorks-google-pii-google-https-http-skill
description: "[GOOGLE] 个人信息表格（合规红线） —— Google × 协议变体｜# [GOOGLE] 个人信息表格（合规红线） —— Google × 协议变体"
metadata:
  tags: "google,个人信息表格,合规红线,——,协议变体,dorks,pii-google-https-http,skill,md"
  category: "dorks"
---

# [GOOGLE] 个人信息表格（合规红线） —— Google × 协议变体

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：个人信息表格（合规红线）

## 二、Google 语法要点
inurl/intitle/intext/filetype/ext/site/cache/before:2024-01-01/after:2023-06-01/-排除词 / OR 组合

## 三、核心查询（Google 语法）
- `ext:xlsx "身份证"`
- `intitle:"index of" "phone.csv"`
- `inurl:list "students" ext:xls`
- Bing 等价：把语法换成 contains:/filetype: 语义（见引擎说明）

## 四、变体应用：协议变体
同一 dork 分别查 http:// 与 https:// 版本（收录常不同）

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
