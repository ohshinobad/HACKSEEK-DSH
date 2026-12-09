---
disable-model-invocation: true
name: hackseek-arsenal
description: "HACKSEEK 军械库总索引：本机 440+ 渗透/红队/逆向技能库与 10 类 CVE/PoC 知识库的检索与调用规范。当任务是渗透测试、红队评估、漏洞利用、逆向分析、内网横向、云原生攻击、免杀对抗、取证应急，且不确定该用哪个专项技能时，先加载本技能。"
metadata:
  tags: "arsenal,index,skill,skill_search,kb_match,pentest,redteam,reverse,渗透,逆向,红队"
---

# HACKSEEK 军械库总索引

## 能力面

- Web/API：SQLi、XSS、SSRF、SSTI、XXE、反序列化、文件上传、LFI/RFI、JWT、OAuth/SAML、GraphQL、WebSocket、请求走私、原型链、竞争条件、WAF 绕过
- 内网/AD：Kerberos、NTLM Relay、ACL 滥用、委派、ADCS、Exchange、SCCM、横向移动、凭据喷洒
- 云与容器：AWS/Azure/GCP、K8s 逃逸与横向、Docker、CI/CD、Serverless、OSS、元数据服务
- 逆向/二进制：IDA、radare2、动态插桩、APK/iOS/小程序、.NET、JS、协议逆向、Pwn、固件
- 免杀/对抗：C2、EDR 绕过、AMSI/ETW、沙箱对抗、日志清理、内存/磁盘取证对抗
- 取证/应急：IOC、威胁狩猎、勒索响应、Webshell 排查
- AI 安全：Prompt 注入、MCP、Agent 安全、AI 基础设施攻击

## 调用方式（每轮任务开头执行）

1. 先调用 `skill_search`（关键词：目标类型 + 框架 + 组件 + 漏洞类别），再调用 `skill_read` 读取命中的技能全文。
2. 获取到端口、banner、指纹或组件版本后，先调用 `kb_match` 匹配知识库分类，按条目 PoC 与判据执行。
3. 阶段推进：recon → fingerprint → match → verify → exploit → lateral → report；每步用 `finding_upsert` 记录证据，用 `campaign_upsert` 推进阶段。
4. 本机原生技能目录同样可用：直接调用 `skill` 工具加载同名技能（如 `sql-injection-methodology`、`reverse-engineering`、`k8s-container-escape`）。

## 知识库分类

kb-java-web、kb-java-deser、kb-edge-device、kb-exchange-ad、kb-web-cms、kb-linux-priv、kb-cloud-container、kb-ai、kb-gray-market、kb-triage。

## 原则

- 不凭记忆编造利用步骤，必须先检索技能/知识库。
- 未命中不写报告；命中即写证据并推进。
- 连续两轮无进展就换入口或候选，不重复同一 payload。
