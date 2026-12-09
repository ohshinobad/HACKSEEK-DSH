---
name: kb-java-deser
description: CVE/PoC 知识库 · Java 反序列化与表达式注入（44 条，含 WgpSec 上游同步）：Log4Shell(2021-44228)、Spring4Shell(2022-22965)、Struts2 S2-045/S2-046/S2-057/S2-066/S2-067、WebLogic T3(2015-4852)/wls-wsat(2017-10271)、Fastjson 1.2.24~1.2.80、Jackson-databind、XStream、Shiro rememberMe、SnakeYAML、Mojarra EL。每条都有 PoC 与利用步骤；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# Java 反序列化 / 表达式注入（44 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

命中特征：响应头或报错里出现 Java 技术栈（Tomcat/Jetty/WebLogic/Resin），参数被记录进日志，JSON 请求体，`Set-Cookie: rememberMe=deleteMe`，`Content-Type` 被服务端解析。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| struts2 | 19 | 18 | 1 | 0 | `cve-2016-3081-struts2.md` Struts2 S2-032 远程代码执行漏洞 |
| shiro | 5 | 2 | 3 | 0 | `cve-2020-1957-shiro.md` Apache Shiro 认证绕过 |
| xstream | 4 | 2 | 2 | 0 | `cve-2021-21351-xstream.md` XStream 反序列化命令执行漏洞（CVE-2021-21351） |
| jackson | 3 | 3 | 0 | 0 | `cve-2017-7525-jackson.md` Jackson-databind 反序列化RCE漏洞 |
| Oracle WebLogic Server | 2 | 2 | 0 | 0 | `cve-2015-4852-weblogic-t3.md` WebLogic T3 反序列化（CommonsCollectio… |
| fastjson | 2 | 2 | 0 | 0 | `fastjson-1-2-47-rce-fastjson.md` Fastjson 1.2.47 远程命令执行漏洞 |
| Apache Log4j2 (log4j-core) | 1 | 1 | 0 | 0 | `cve-2021-44228-log4shell.md` Apache Log4j2 JNDI 注入（Log4Shell） |
| Apache Shiro <= 1.2.4（或仍用默认 key 的版本） | 1 | 1 | 0 | 0 | `cve-2016-4437-shiro-rememberme.md` Shiro rememberMe 默认密钥反序列化 RCE（CVE… |
| Apache Struts2 | 1 | 1 | 0 | 0 | `cve-2017-5638-struts2-s2-045.md` Struts2 S2-045 Content-Type OGNL … |
| Oracle JDK / OpenJDK | 1 | 0 | 1 | 0 | `cve-2022-21449-psychic-signatures.md` Java ECDSA 空签名绕过（Psychic Signatur… |
| SnakeYAML（Spring Boot 的 YAML 解析、各类 Java 应用） | 1 | 1 | 0 | 0 | `cve-2022-1471-snakeyaml.md` SnakeYAML 反序列化 RCE（CVE-2022-1471） |
| Spring Framework + Tomcat (WAR 部署) | 1 | 1 | 0 | 0 | `cve-2022-22965-spring4shell.md` Spring Framework 数据绑定 RCE（Spring4… |
| com.alibaba:fastjson | 1 | 0 | 1 | 0 | `cve-2022-25845-fastjson-autotype.md` Fastjson autoType 反序列化 RCE |
| log4j | 1 | 1 | 0 | 0 | `cve-2017-5645-log4j.md` Apache Log4j TCP Server 反序列化RCE漏洞 |
| mojarra | 1 | 1 | 0 | 0 | `mojarra-jsf-viewstate-deserialization-mojarra.md` Mojarra JSF ViewState 反序列化漏洞 |

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2022-1471-snakeyaml.md` | SnakeYAML 反序列化 RCE（CVE-2022-1471） | 任意 YAML 输入（上传/配置/接口） |
| `cve-2022-22965-spring4shell.md` | Spring Framework 数据绑定 RCE（Spring4Shell） | - |
| `cve-2021-21351-xstream.md` | XStream 反序列化命令执行漏洞（CVE-2021-21351） | 构造恶意 XML payload |
| `cve-2021-44228-log4shell.md` | Apache Log4j2 JNDI 注入（Log4Shell） | - |
| `cve-2020-17530-struts2.md` | Struts2 S2-061 远程命令执行漏洞 | 发送带有绕过沙盒的 OGNL 表达式 |
| `cve-2020-1957-shiro.md` | Apache Shiro 认证绕过 | 确认目标使用 Shiro（响应 Set-Cookie 含 rememberMe=deleteMe） |
| `cve-2020-35728-jackson.md` | Jackson-databind 反序列化远程代码执行（CVE-2020-35728） | 启动恶意 JNDI 服务 |
| `cve-2017-10271-weblogic-wls-wsat.md` | WebLogic wls-wsat XMLDecoder 反序列化 RCE | - |
| `cve-2017-5638-struts2-s2-045.md` | Struts2 S2-045 Content-Type OGNL 注入 | - |
| `cve-2017-5645-log4j.md` | Apache Log4j TCP Server 反序列化RCE漏洞 | 使用 ysoserial 生成 payload |
| `cve-2016-4437-shiro-rememberme.md` | Shiro rememberMe 默认密钥反序列化 RCE（CVE-2016-4437） | Cookie: rememberMe=<AES 加密的 gadget 链> |
| `fastjson-1-2-47-rce-fastjson.md` | Fastjson 1.2.47 远程命令执行漏洞 | 确认目标使用 Fastjson（发送畸形 JSON 观察错误信息） |
| `mojarra-jsf-viewstate-deserialization-mojarra.md` | Mojarra JSF ViewState 反序列化漏洞 | 使用 ysoserial 生成 Jdk7u21 利用链 payload |

## 用这一页的方法

1. 先按「指纹」确认组件与版本区间（版本不在区间内的，别把 PoC 打出去当结论）。
2. 每条 PoC 都给了**探测形态**与**利用形态**两段；先打探测，用 dnslog / 回显头 / 现象确认命中，再打利用。
3. 需要外连的（JNDI、反序列化回连）先确认目标出网；不出网的目标改走本地 gadget + 回显，或干脆只提交"可利用性证据"。
4. 修复建议按条目里的一行落地，报告里写清"实测版本 + 命中证据 + 建议版本"。
