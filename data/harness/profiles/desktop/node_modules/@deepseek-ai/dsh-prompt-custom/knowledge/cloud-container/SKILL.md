---
name: kb-cloud-container
description: CVE/PoC 知识库 · 云原生 / 虚拟化 / 数据存储 / 运维面板（139 条，含 WgpSec 上游同步）：Redis 未授权、Docker API 2375、Kubernetes/etcd、runc(2024-21626)、cgroups(2022-0492)、vCenter(2021-21972)、Nacos(2021-29441)、ES/Kibana/CouchDB/ClickHouse/MinIO/MongoDB 未授权、RabbitMQ、Nexus、Harbor、ArgoCD、Portainer、JumpServer、Grafana、Zabbix、Druid、AWS 权限面。每条都有 PoC；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# 云 / 容器 / 中间件（139 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

判据永远是"**这个服务能不能被直连**"。博彩/跑分那类站点特别常见的三件套：`bucket` 公开可列（证件照、充值凭证）、`3306/27017` 弱口令暴露、`Redis` 裸奔。它们比任何 CVE 都更值钱。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| grafana | 7 | 2 | 3 | 2 | `cve-2021-39226-grafana.md` Grafana Snapshot 未授权访问/删除漏洞 |
| saltstack | 5 | 3 | 1 | 1 | `cve-2020-11651-saltstack.md` SaltStack 信息泄露导致权限提升漏洞 |
| 1panel | 4 | 2 | 2 | 0 | `cve-2024-39911-1panel.md` 1Panel - 前台 User-Agent SQL 注入写 We… |
| apisix | 4 | 3 | 1 | 0 | `apisix-default-key-rce-apisix.md` Apache APISIX 默认密钥与Dashboard远程代码执行 |
| docker | 4 | 3 | 1 | 0 | `docker-privileged-escape-docker.md` Docker 特权容器逃逸 |
| elasticsearch | 4 | 2 | 2 | 0 | `cve-2014-3120-elasticsearch.md` Elasticsearch MVEL 脚本引擎远程代码执行 |
| kibana | 4 | 3 | 0 | 1 | `cve-2019-7609-kibana.md` Kibana 原型链污染RCE漏洞 |
| mssql | 4 | 2 | 2 | 0 | `mssql-clr-rce-mssql.md` MSSQL - CLR Assembly 远程代码执行 |
| pgadmin | 4 | 4 | 0 | 0 | `cve-2022-4223-pgadmin.md` pgAdmin <= 6.16 无授权远程命令执行漏洞 |
| phpmyadmin | 4 | 2 | 2 | 0 | `cve-2016-5734-phpmyadmin.md` phpMyAdmin 4.0.x—4.6.2 远程代码执行漏洞 |
| portainer | 4 | 3 | 0 | 1 | `cve-2018-12678-portainer.md` Portainer - CRLF注入Request Splitti… |
| postgres | 4 | 1 | 3 | 0 | `postgres-udf-rce-postgres.md` PostgreSQL - UDF/PL扩展远程代码执行 |
| rabbitmq | 4 | 2 | 2 | 0 | `rabbitmq-default-creds-rabbitmq.md` RabbitMQ - 默认凭据 guest/guest 未授权访问 |
| zabbix | 4 | 3 | 1 | 0 | `cve-2017-2824-zabbix.md` Zabbix Server Active Proxy Trappe… |
| airflow | 3 | 2 | 1 | 0 | `cve-2020-11978-airflow.md` Apache Airflow 示例DAG命令注入漏洞 |
| couchdb | 3 | 2 | 1 | 0 | `cve-2017-12636-couchdb.md` CouchDB 任意命令执行漏洞 |
| harbor | 3 | 1 | 1 | 1 | `cve-2026-4404-harbor.md` Harbor - 硬编码默认管理员凭据 |
| jimureport | 3 | 2 | 1 | 0 | `cve-2023-4450-jimureport.md` JeecgBoot JimuReport FreeMarker S… |
| kubernetes | 3 | 3 | 0 | 0 | `k8s-apiserver-unauth-kubernetes.md` Kubernetes API Server 未授权访问 |
| minio | 3 | 0 | 2 | 1 | `cve-2021-21287-minio.md` MinIO SSRF 漏洞 |
| n8n | 3 | 3 | 0 | 0 | `cve-2025-68613-n8n.md` n8n表达式沙箱逃逸至RCE漏洞 |
| redis | 3 | 3 | 0 | 0 | `cve-2022-0543-redis.md` Redis Lua沙盒绕过命令执行 |
| vcenter | 3 | 1 | 1 | 1 | `cve-2021-22005-vcenter.md` VMware vCenter Server Analytics 任… |
| argocd | 2 | 1 | 1 | 0 | `cve-2024-31989-argocd.md` ArgoCD - Redis未授权缓存投毒导致K8s集群接管 |
| aws-s3 | 2 | 0 | 1 | 1 | `s3-account-id-enum-aws-s3.md` S3 Bucket Account ID 侧信道枚举 (s3:Re… |
| hugegraph | 2 | 2 | 0 | 0 | `cve-2024-27348-hugegraph.md` Apache HugeGraph Gremlin API远程代码执… |
| jumpserver | 2 | 1 | 1 | 0 | `jumpserver-unauth-rce-jumpserver.md` JumpServer 未授权接口远程命令执行漏洞 |
| kong | 2 | 2 | 0 | 0 | `cve-2020-11710-kong.md` Kong - Admin API 未授权访问 |
| metersphere | 2 | 1 | 1 | 0 | `metersphere-plugin-rce-metersphere.md` MeterSphere 插件接口未授权访问及远程代码执行 |
| mysql | 2 | 1 | 1 | 0 | `mysql-udf-rce-mysql.md` MySQL - UDF 提权与文件操作 |
| opentsdb | 2 | 2 | 0 | 0 | `cve-2020-35476-opentsdb.md` OpenTSDB 命令注入漏洞（CVE-2020-35476） |
| showdoc | 2 | 1 | 1 | 0 | `cnvd-2020-26585-showdoc.md` ShowDoc 前台任意文件上传漏洞 |
| superset | 2 | 2 | 0 | 0 | `cve-2023-27524-superset.md` Apache Superset 硬编码JWT密钥导致认证绕过漏洞 |
| vmware | 2 | 1 | 1 | 0 | `cve-2021-21978-vmware.md` VMware View Planner 未授权远程代码执行漏洞 |
| yapi | 2 | 2 | 0 | 0 | `yapi-mongodb-inj-yapi.md` YApi NoSQL注入导致远程命令执行漏洞 |
| Alibaba Nacos | 1 | 1 | 0 | 0 | `cve-2021-29441-nacos.md` Nacos 认证绕过（User-Agent 白名单） |
| Docker Engine | 1 | 1 | 0 | 0 | `docker-api-2375.md` Docker Remote API 未授权（直接拿宿主） |
| Grafana 8.0.0 - 8.3.0 | 1 | 0 | 1 | 0 | `cve-2021-43798-grafana-file-read.md` Grafana 插件路径穿越任意文件读（CVE-2021-4379… |
| Linux kernel cgroup v1 | 1 | 0 | 1 | 0 | `cve-2022-0492-cgroup-release-agent.md` cgroups release_agent 容器逃逸 |
| MongoDB | 1 | 1 | 0 | 0 | `mongodb-unauth.md` MongoDB 未授权访问（直接拖库） |
| PostgreSQL 9.3 - 11 | 1 | 0 | 1 | 0 | `cve-2019-9193-postgres.md` PostgreSQL COPY PROGRAM 命令执行（CVE-… |
| Redis | 1 | 1 | 0 | 0 | `redis-unauth.md` Redis 未授权（写文件 / 模块加载 / 主从复制） |
| Sonatype Nexus Repository Manager 3.x | 1 | 1 | 0 | 0 | `cve-2019-7238-nexus-rce.md` Nexus Repository 未授权 RCE（CVE-2019… |
| VMware ESXi 7.x / 8.x（已入 AD 域） | 1 | 1 | 0 | 0 | `cve-2024-37085-esxi-auth-bypass.md` VMware ESXi 认证绕过 → hypervisor 失守（… |
| VMware Workspace ONE Access / Identity Manager | 1 | 1 | 0 | 0 | `cve-2022-22954-workspace-one-ssti.md` VMware Workspace ONE Access 模板注入 … |

> 其余 18 个产品（VMware vCenter Server、Veeam Backup & Replication、Veeam Backup & Replication 12.x、aws-apigateway、aws-lambda、aws-sns、clickhouse、influxdb 等）未单列，完整清单见调用本 skill 时自动追加的文件索引。

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2026-21858-n8n.md` | n8n Content-Type混淆任意文件读取至RCE漏洞 | 访问 /form/vulnerable-form 确认表单端点存在 |
| `cve-2026-4404-harbor.md` | Harbor - 硬编码默认管理员凭据 | 识别目标为Harbor：访问 /api/v2.0/systeminfo 确认 |
| `cve-2025-1087-kong-insomnia.md` | Kong Insomnia - Nunjucks 模板注入 RCE | 构造包含Nunjucks SSTI payload的Insomnia项目文件（.insomnia目录或导 |
| `cve-2025-13780-pgadmin.md` | pgAdmin4 <= 9.10 后台Restore工具命令注入漏洞 | 登录 pgAdmin |
| `cve-2025-1974-ingress-nginx.md` | Kubernetes Ingress-NGINX Admission Controller 未授权 RCE (Ingr… | 推荐使用 https://github.com/Esonhugh/ingressNightmare-CV |
| `cve-2025-54424-1panel.md` | 1Panel - 客户端证书绕过 WebSocket 终端 RCE | 生成自签名客户端证书，CN 设为 panelclient |
| `cve-2024-21626-runc-leaky-vessels.md` | runc 文件描述符泄露逃逸（Leaky Vessels） | WORKDIR /proc/self/fd/N 拿到宿主 fd |
| `cve-2024-27348-hugegraph.md` | Apache HugeGraph Gremlin API远程代码执行漏洞 | 发送恶意 Gremlin 查询到 /gremlin 接口 |
| `cve-2024-31989-argocd.md` | ArgoCD - Redis未授权缓存投毒导致K8s集群接管 | Python利用脚本 |
| `cve-2024-37085-esxi-auth-bypass.md` | VMware ESXi 认证绕过 → hypervisor 失守（CVE-2024-37085） | AD 里新建 "ESX Admins" 组 → 自动获得 ESXi 管理权 |
| `cve-2024-40711-veeam-rce.md` | Veeam Backup 未认证 RCE（CVE-2024-40711） | 9419 控制台凭据反序列化 |
| `cve-2024-44893-jimureport.md` | JimuReport dict/list 权限提升漏洞 | 直接向 /jeecg-boot/jmreport/dict/list 发送带 JmReport-Shar |
| `cve-2024-9264-grafana.md` | Grafana SQL Expressions 远程代码执行漏洞 | 登录 Grafana（默认 admin:admin） |
| `cve-2023-25826-opentsdb.md` | OpenTSDB 命令注入漏洞（CVE-2023-25826） | 核对入口和产品，不要把指纹命中当成漏洞成立 |
| `cve-2023-27524-superset.md` | Apache Superset 硬编码JWT密钥导致认证绕过漏洞 | 使用脚本伪造管理员会话 Cookie |
| `cve-2022-0543-redis.md` | Redis Lua沙盒绕过命令执行 | 连接目标 Redis |
| `cve-2022-22954-workspace-one-ssti.md` | VMware Workspace ONE Access 模板注入 RCE | /catalog-portal/ui/oauth/verify?deviceUdid= |
| `cve-2022-23131-zabbix.md` | Zabbix SAML SSO 认证绕过漏洞 | 访问目标 Zabbix 登录页面，获取 zbxsession cookie |
| `cve-2022-24706-couchdb.md` | CouchDB Erlang分布式协议代码执行漏洞 | 通过epmd获取集群通信端口 |
| `redis-unauth.md` | Redis 未授权（写文件 / 模块加载 / 主从复制） | - |
| `cve-2021-21972-vcenter-upload.md` | vCenter Server 未授权上传 → RCE（vROPS 插件） | POST /ui/vropspluginui/rest/services/uploadova |
| `cve-2021-21978-vmware.md` | VMware View Planner 未授权远程代码执行漏洞 | 构造包含命令执行功能的 Python webshell 脚本（shell.py） |
| `cve-2021-22005-vcenter.md` | VMware vCenter Server Analytics 任意文件上传 RCE | 确认 Analytics 服务可访问（检测 /analytics/telemetry/ph/api/le |
| `cve-2021-25281-saltstack.md` | SaltStack salt-api 未授权远程代码执行漏洞 | 确认 salt-api 端口可访问 |
| `cve-2021-29441-nacos.md` | Nacos 认证绕过（User-Agent 白名单） | - |
| `cve-2021-34371-neo4j.md` | Neo4j Shell Server 反序列化漏洞 | 使用 Java RMI 客户端连接目标 1337 端口 |
| `cve-2021-45232-apisix.md` | Apache APISIX Dashboard API权限绕过导致RCE | 导出当前配置 |
| `cve-2020-11710-kong.md` | Kong - Admin API 未授权访问 | 访问目标8001端口，确认Admin API未授权可访问 |
| `cve-2020-11978-airflow.md` | Apache Airflow 示例DAG命令注入漏洞 | 访问Airflow管理界面 http://target:8080 |
| `cve-2020-1947-shardingsphere.md` | Apache ShardingSphere SnakeYAML 反序列化远程代码执行 | 访问 ShardingSphere-UI |
| `cve-2020-7012-kibana.md` | Kibana upgrade-assistant 原型链污染RCE漏洞 | 修改 Kibana 映射允许 upgrade-assistant-telemetry 文档 |
| `cve-2019-10758-mongo-express.md` | Mongo Express 远程代码执行漏洞 | 使用默认账号密码发送 POST 请求到 /checkValid |
| `cve-2019-7238-nexus-rce.md` | Nexus Repository 未授权 RCE（CVE-2019-7238） | POST /service/extdirect 的 EL 注入 |
| `cve-2018-12678-portainer.md` | Portainer - CRLF注入Request Splitting SSRF至RCE | 通过CRLF注入构造HTTP Pipeline请求 |
| `cve-2016-5734-phpmyadmin.md` | phpMyAdmin 4.0.x—4.6.2 远程代码执行漏洞 | 登录 phpMyAdmin |
| `cve-2016-9565-nagios.md` | Nagios Core RSS 注入远程代码执行 | 搭建恶意 HTTP 服务器伪造 Nagios RSS 响应 |

## 用这一页的方法

- 从**前端资源**开始收集：JS 里的图片域名、`config.js` 的 `ossUrl`、下载链接的 `?Expires=` 签名 → 反推 bucket 名。
- 对象存储只列举、只取 1 个对象做证据；DB 只取 `select 1` 与一行样例，别拖库。
- 拿到 DB 后优先看"会员/订单/提现/代理"四张表，那是这类目标的全部价值。
