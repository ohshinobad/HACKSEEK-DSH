---
name: kb-java-web
description: CVE/PoC 知识库 · Java Web / CI / 中间件（189 条，含 WgpSec 上游同步）：WebLogic、Struts2、Spring、Tomcat(AJP/PUT)、Confluence、Jira、Jenkins、TeamCity、Solr、OFBiz、ActiveMQ、JBoss、Dubbo、Kafka、Nacos、XXL-JOB、JeecgBoot、Ruoyi、FineReport、Smartbi、Nexus、Artifactory、SonarQube、GitLab 等。每条都有 PoC 与验证步骤；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# Java Web / CMS / CI（189 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

若依(RuoYi) 二开 / Spring Boot 那类部署残留（默认口令、Druid、Actuator）与业务逻辑面一起在 `kb-gray-market`；这一栏是**有 CVE 的 Java Web / CI 组件**。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| weblogic | 22 | 17 | 5 | 0 | `cve-2016-3510-weblogic.md` WebLogic T3 反序列化漏洞 |
| spring | 11 | 6 | 5 | 0 | `cve-2016-4977-spring.md` Spring Security OAuth2 远程命令执行漏洞 |
| ofbiz | 10 | 9 | 1 | 0 | `cve-2020-9496-ofbiz.md` Apache OfBiz 反序列化命令执行漏洞（CVE-2020-… |
| solr | 9 | 7 | 2 | 0 | `cnvd-2023-27598-solr.md` Apache Solr ConfigSets API 未授权上传导… |
| jenkins | 7 | 5 | 2 | 0 | `cve-2015-8103-jenkins.md` Jenkins CLI 反序列化远程代码执行漏洞 |
| jira | 7 | 1 | 3 | 3 | `cve-2019-11581-jira.md` Atlassian Jira 模板注入RCE漏洞 |
| finereport | 6 | 3 | 3 | 0 | `finereport-channel-rce-finereport.md` 帆软FineReport channel 远程命令执行 |
| nacos | 6 | 5 | 1 | 0 | `nacos-auth-bypass-nacos.md` Nacos 认证绕过漏洞 |
| tomcat | 6 | 3 | 3 | 0 | `cve-2017-12617-tomcat.md` Apache Tomcat JSP Upload Bypass 远… |
| coldfusion | 5 | 4 | 0 | 1 | `cve-2010-2861-coldfusion.md` Adobe ColdFusion 目录穿越文件读取漏洞 |
| geoserver | 5 | 3 | 2 | 0 | `cve-2022-24816-geoserver.md` GeoServer JAI-EXT Jiffle代码注入RCE漏洞 |
| nexus | 5 | 3 | 2 | 0 | `cve-2019-5475-nexus.md` Sonatype Nexus Repository Manager… |
| activemq | 4 | 2 | 1 | 1 | `cve-2015-5254-activemq.md` Apache ActiveMQ 反序列化漏洞 |
| gitlab | 4 | 1 | 1 | 2 | `cve-2021-22205-gitlab.md` GitLab 远程命令执行漏洞 |
| java | 4 | 4 | 0 | 0 | `java-rmi-codebase-java.md` Java RMI Codebase 远程代码执行漏洞 |
| jboss | 4 | 4 | 0 | 0 | `cve-2017-12149-jboss.md` JBoss 5.x/6.x HttpInvoker 反序列化RCE… |
| Atlassian Confluence Data Center / Server | 3 | 3 | 0 | 0 | `cve-2023-22515-confluence-admin.md` Confluence 未授权管理员接管（setup 流程未关） |
| h2database | 3 | 3 | 0 | 0 | `cve-2018-10054-h2database.md` H2 Database Web Console认证RCE漏洞 |
| jeecgboot | 3 | 1 | 2 | 0 | `cve-2024-48307-jeecgboot.md` JeecgBoot onlDragDatasetHead getT… |
| jetty | 3 | 0 | 0 | 3 | `cve-2021-28164-jetty.md` Jetty %2e 路径穿越敏感信息泄露漏洞 |
| nfine | 3 | 0 | 0 | 3 | `cve-2023-2901-nfine.md` NFine快速开发平台 User/GetGridJson 未授权访… |
| spark | 3 | 3 | 0 | 0 | `cve-2020-9480-spark.md` Apache Spark 远程代码执行漏洞 |
| xxl-job | 3 | 2 | 1 | 0 | `xxl-job-default-token-xxl-job.md` XXL-JOB 默认 accessToken 身份认证绕过漏洞 |
| Atlassian Confluence Server / Data Center | 2 | 2 | 0 | 0 | `cve-2021-26084-confluence-ognl-preauth.md` Confluence 未授权 OGNL 注入（pre-auth，E… |
| JetBrains TeamCity | 2 | 2 | 0 | 0 | `cve-2023-42793-teamcity-auth-bypass.md` TeamCity 认证绕过 → 管理员令牌 → RCE |
| Oracle WebLogic Server | 2 | 2 | 0 | 0 | `cve-2019-2725-weblogic-async.md` WebLogic wls9_async_response 未授权 … |
| apache-druid | 2 | 1 | 1 | 0 | `qvd-2023-9629-apache-druid.md` Apache Druid Kafka JNDI 注入远程代码执行漏洞 |
| confluence | 2 | 1 | 0 | 1 | `cve-2019-3396-confluence.md` Atlassian Confluence 路径穿越+SSTI漏洞 |
| dubbo | 2 | 2 | 0 | 0 | `cve-2019-17564-dubbo.md` Apache Dubbo HTTP 协议反序列化 RCE |
| flink | 2 | 1 | 0 | 1 | `cve-2020-17518-flink.md` Apache Flink 任意文件写入漏洞 |
| rocketmq | 2 | 2 | 0 | 0 | `cve-2023-33246-rocketmq.md` Apache RocketMQ Broker 远程命令执行漏洞 |
| ruoyi | 2 | 1 | 1 | 0 | `ruoyi-shiro-deser-ruoyi.md` 若依CMS Shiro反序列化远程代码执行漏洞 |
| skywalking | 2 | 0 | 2 | 0 | `cve-2020-9483-skywalking.md` Apache SkyWalking SQL 注入 |
| Apache ActiveMQ / ActiveMQ Artemis | 1 | 1 | 0 | 0 | `cve-2023-46604-activemq-openwire.md` Apache ActiveMQ OpenWire 反序列化 RCE |
| Apache Druid 0.20.0 及更早（含 0.19.x） | 1 | 1 | 0 | 0 | `cve-2021-25646-druid-rce.md` Apache Druid 未授权 RCE（CVE-2021-256… |
| Apache OFBiz | 1 | 1 | 0 | 0 | `cve-2024-38856-ofbiz-unauth-rce.md` Apache OFBiz 未授权 RCE（CVE-2024-388… |
| Apache Solr | 1 | 0 | 1 | 0 | `cve-2019-17558-solr-velocity.md` Apache Solr Velocity 模板注入 RCE |
| Apache Struts 2（使用 FileUploadInterceptor 的应用） | 1 | 1 | 0 | 0 | `cve-2024-53677-struts2-s2-067.md` Struts2 文件上传路径穿越 → RCE（S2-067，CVE… |
| Apache Struts2 | 1 | 1 | 0 | 0 | `cve-2023-50164-struts2-s2-066.md` Struts2 文件上传路径穿越（S2-066） |
| Apache Tomcat | 1 | 1 | 0 | 0 | `cve-2020-1938-tomcat-ajp-ghostcat.md` Tomcat AJP 文件读取 / 包含（Ghostcat） |
| Apache Tomcat（Windows 部署 + readonly=false） | 1 | 1 | 0 | 0 | `cve-2017-12615-tomcat-put.md` Tomcat PUT 任意文件写入（JSP 落地） |
| GitLab CE / EE | 1 | 1 | 0 | 0 | `cve-2023-7028-gitlab-takeover.md` GitLab 任意账号接管（CVE-2023-7028） |
| Jenkins (weekly <= 2.441, LTS <= 2.426.2) | 1 | 0 | 1 | 0 | `cve-2024-23897-jenkins-file-read.md` Jenkins CLI 任意文件读取 |
| PaperCut NG / PaperCut MF | 1 | 1 | 0 | 0 | `cve-2023-27350-papercut-setup-bypass.md` PaperCut NG/MF 认证绕过 → RCE（CVE-202… |
| Spring Cloud Function 3.2.0 - 3.2.2 / 3.1.6 | 1 | 1 | 0 | 0 | `cve-2022-22963-spring-cloud-function.md` Spring Cloud Function SpEL 注入 RCE… |

> 其余 21 个产品（Spring Cloud Gateway（Actuator 暴露且可写）、aj-report、apache-cxf、apereo-cas、artifactory、crowd、glassfish、hadoop 等）未单列，完整清单见调用本 skill 时自动追加的文件索引。

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2025-24813-tomcat.md` | Tomcat 远程代码执行漏洞 | 发送带有 Content-Range 头的部分 PUT 请求 |
| `cve-2025-58360-geoserver.md` | GeoServer WMS SLD_BODY XXE任意文件读取/SSRF漏洞 | 构造包含 XXE payload 的 SLD XML |
| `cve-2024-27198-teamcity-bypass.md` | TeamCity 鉴权绕过（;.jsp 路径参数） | /app/rest/server;.jsp 越权后建管理员 |
| `cve-2024-36104-ofbiz.md` | Apache OFBiz 目录遍历致代码执行漏洞 | 确认目标是 OFBiz（8443 上能看到 /accounting 登录页） |
| `cve-2024-38856-ofbiz-unauth-rce.md` | Apache OFBiz 未授权 RCE（CVE-2024-38856） | /webtools/control/ProgramExport 未授权执行 Groovy |
| `cve-2024-42323-hertzbeat.md` | Apache HertzBeat SnakeYaml反序列化RCE漏洞 | 准备恶意 YAML 文件 |
| `cve-2024-45216-solr.md` | Apache Solr 认证绕过漏洞 | 通过认证绕过获取 Core 名称列表 |
| `cve-2024-48307-jeecgboot.md` | JeecgBoot onlDragDatasetHead getTotalData 未授权 SQL 注入漏洞 | 确认目标存在 /jeecg-boot/drag/onlDragDatasetHead/getTotalD |
| `cve-2024-53677-struts2-s2-067.md` | Struts2 文件上传路径穿越 → RCE（S2-067，CVE-2024-53677） | multipart 里 UploadFileName 用 ../ 穿越到 web 根 |
| `cve-2023-21839-weblogic.md` | WebLogic 未授权远程代码执行漏洞 | 使用 POC 工具发起 JNDI lookup |
| `cve-2023-22515-confluence-admin.md` | Confluence 未授权管理员接管（setup 流程未关） | 打开 setup 流程重建管理员 |
| `cve-2023-25194-kafka.md` | Apache Kafka Clients JNDI注入RCE漏洞 | 使用 Java-Chains 生成恶意 JNDI URL |
| `cve-2023-26360-coldfusion.md` | Adobe ColdFusion 不安全反序列化漏洞 | 借助反序列化原语读取/proc/self/environ获取路径信息 |
| `cve-2023-27350-papercut-setup-bypass.md` | PaperCut NG/MF 认证绕过 → RCE（CVE-2023-27350） | /app?service=page/SetupCompleted 未授权 → 打印脚本执行 |
| `cve-2023-33246-rocketmq.md` | Apache RocketMQ Broker 远程命令执行漏洞 | 使用 rocketmq-attack 工具攻击目标 |
| `cve-2023-34050-spring.md` | Spring AMQP 反序列化远程代码执行 | 确认目标使用Spring AMQP且版本在受影响范围内 |
| `cve-2023-46604-activemq-openwire.md` | Apache ActiveMQ OpenWire 反序列化 RCE | OpenWire 发 ClassInfo 加载远程 XML |
| `cve-2023-50164-struts2-s2-066.md` | Struts2 文件上传路径穿越（S2-066） | 篡改上传文件名的目录穿越 |
| `cve-2023-7028-gitlab-takeover.md` | GitLab 任意账号接管（CVE-2023-7028） | POST /users/password 的 user[email][] 传两个地址 |
| `cve-2022-22947-gateway-spel.md` | Spring Cloud Gateway Actuator SpEL 注入 RCE（CVE-2022-22947） | /actuator/gateway/routes 添加 SpEL 过滤器后 refresh |
| `cve-2022-22963-spring-cloud-function.md` | Spring Cloud Function SpEL 注入 RCE（CVE-2022-22963） | 请求头 spring.cloud.function.routing-expression |
| `cve-2022-23221-h2database.md` | H2 Database Web Console JDBC攻击RCE漏洞 | 在 JDBC URL 末尾添加 \ 绕过限制 |
| `cve-2022-26134-confluence-ognl.md` | Confluence 未授权 OGNL 注入（Confluence OGNL RCE） | - |
| `cve-2022-29464-wso2.md` | WSO2 任意文件上传远程代码执行漏洞 | 构造 multipart POST 请求上传 JSP webshell |
| `cve-2022-33891-spark.md` | Apache Spark doAs 远程命令执行漏洞 | 确认 Spark UI 可访问 |
| `cve-2021-22205-gitlab.md` | GitLab 远程命令执行漏洞 | 使用 POC 脚本构造恶意图片文件 |
| `cve-2021-25646-druid-rce.md` | Apache Druid 未授权 RCE（CVE-2021-25646） | POST /druid/indexer/v1/sampler 的 filter 里塞 JS |
| `cve-2021-35464-openam.md` | ForgeRock OpenAM Java 反序列化远程代码执行 | 确认 OpenAM 端点可访问 |
| `cve-2020-10199-nexus.md` | Nexus Repository Manager 3 远程命令执行漏洞（CVE-2020-10199） | 登录获取 Cookie 和 CSRF Token |
| `cve-2020-13925-kylin.md` | Apache Kylin 远程命令执行 | 使用默认凭证登录 Kylin |
| `cve-2020-13942-unomi.md` | Apache Unomi 表达式注入远程代码执行漏洞 | 向 /context.json 发送恶意表达式 |
| `cve-2020-14882-weblogic-console.md` | WebLogic 控制台未授权 RCE（console.portal 路径穿越） | /console/css/%252e%252e%252fconsole.portal |
| `cve-2020-17518-flink.md` | Apache Flink 任意文件写入漏洞 | 确认 Flink Web Dashboard 可访问 |
| `cve-2020-1938-tomcat-ajp-ghostcat.md` | Tomcat AJP 文件读取 / 包含（Ghostcat） | AJP 8009 读 WEB-INF/web.xml |
| `cve-2020-1948-dubbo.md` | Apache Dubbo Hessian 反序列化远程代码执行漏洞 | 探测目标 Dubbo 服务端口是否开放（默认 12345 或 20880） |
| `cve-2020-7961-liferay-portal.md` | Liferay Portal CE 反序列化RCE漏洞 | 编译恶意 Java 类 |

## 用这一页的方法

- 先看 `/prod-api/`、`/druid/`、`/actuator`、`/swagger-ui.html` 这四个"开发残留"，比找 CVE 快得多。
- Actuator/heapdump 里能直接捞到 DB/Redis 口令与 JWT secret —— 拿到就回落 `kb-triage` 的资产分层。
- 若依系后台的"定时任务"与"代码生成器"是现成 RCE 入口，比链式反序列化稳。
