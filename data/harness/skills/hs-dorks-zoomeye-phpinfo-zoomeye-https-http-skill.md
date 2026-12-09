---
disable-model-invocation: true
name: hs-dorks-zoomeye-phpinfo-zoomeye-https-http-skill
description: "[ZOOMEYE] phpinfo（环境/路径/密钥泄露） —— ZoomEye × 协议变体｜# [ZOOMEYE] phpinfo（环境/路径/密钥泄露） —— ZoomEye × 协议变体"
metadata:
  tags: "zoomeye,phpinfo,环境,路径,密钥泄露,——,协议变体,dorks,phpinfo-zoomeye-https-http,skill,md"
  category: "dorks"
---

# [ZOOMEYE] phpinfo（环境/路径/密钥泄露） —— ZoomEye × 协议变体

**授权声明**：仅对授权目标使用；查询行为本身遵守引擎服务条款；命中敏感数据（PII/财务）只记录不下载。

## 一、目标：phpinfo（环境/路径/密钥泄露）

## 二、ZoomEye 语法要点
site:/hostname:/device:/app:/port:/country:

## 三、核心查询（ZoomEye 语法）
- `app:"phpinfo"`

## 四、变体应用：协议变体
同一 dork 分别查 http:// 与 https:// 版本（收录常不同）

## 五、误报处理与后续动作
- 命中后先看是否为蜜罐/聚合站（特征：同一模板大量重复）
- 敏感文件只验证存在性（HTTP 200 + 长度），不批量下载 PII
- 确认后转入后续：默认凭据验证 / 未授权接口测试 / 报告记录 CONFIRMED
- 记录查询语句与命中数，便于报告与复盘
