---
name: kb-web-cms
description: CVE/PoC 知识库 · Web 服务器 / 语言栈 / CMS / 国产 OA（222 条，含 WgpSec 上游同步）：Drupalgeddon2(2018-7600)、PHP-FPM(2019-11043)、PHP-CGI Windows(2024-4577)、ThinkPHP/ThinkAdmin、WordPress 插件链、Discuz/DedeCMS/PHPCMS/ECShop、Apache httpd(2021-41773)、Nginx 解析与 alias 穿越、Joomla(2023-23752)、Django/Flask/Laravel/Rails 各版本注入，以及泛微/致远/用友/通达/蓝凌/万户/金蝶/红帆等国产 OA 的未授权与 RCE。每条都有 PoC 与验证步骤；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# Web / CMS（222 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

这一栏全是**有 CVE 编号的框架/CMS 漏洞**（博彩包网那类业务逻辑面在 `kb-gray-market`）：

- 按版本打已知 CVE；先认组件与版本，再对区间。
- 白盒/黑盒都适用：`指纹 → 版本 → 条目`，落地物优先"无文件"（命令回显/反连），减少清理工作。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| weaver-oa | 13 | 7 | 4 | 2 | `cnvd-2021-01603-weaver-oa.md` 泛微OA E-Bridge 任意文件上传漏洞 |
| seeyon-oa | 9 | 7 | 2 | 0 | `cnvd-2019-19299-seeyon-oa.md` 致远OA A8 htmlofficeservlet 任意文件上传导… |
| yongyou | 9 | 9 | 0 | 0 | `chanjet-tplus-rce-yongyou.md` 畅捷通 T+ SQL注入/文件上传 RCE (QVD-2023-1… |
| php | 8 | 4 | 3 | 1 | `cve-2012-1823-php.md` PHP-CGI 远程代码执行漏洞 |
| tongda-oa | 8 | 6 | 2 | 0 | `cnvd-2019-34895-tongda-oa.md` 通达OA 前台文件上传+文件包含 RCE |
| httpd | 7 | 4 | 1 | 2 | `cve-2017-15715-httpd.md` Apache HTTPD 换行符解析漏洞 |
| nginx | 7 | 2 | 2 | 3 | `cve-2013-4547-nginx.md` Nginx 文件名逻辑漏洞 |
| django | 6 | 0 | 4 | 2 | `cve-2017-12794-django.md` Django调试页面XSS漏洞 |
| thinkphp | 6 | 5 | 1 | 0 | `cnvd-2018-24942-thinkphp.md` ThinkPHP 5.x 远程代码执行 |
| wordpress | 6 | 4 | 2 | 0 | `cve-2016-10033-wordpress.md` WordPress PHPMailer 远程代码执行 |
| drupal | 5 | 5 | 0 | 0 | `cve-2014-3704-drupal.md` Drupal Drupalgeddon SQL注入漏洞 |
| kingdee | 5 | 3 | 2 | 0 | `kingdee-cloud-upload-kingdee.md` 金蝶云星空 ScpSupRegHandler/ImpReportF… |
| landray-oa | 5 | 5 | 0 | 0 | `landray-admin-jndi-rce-landray-oa.md` 蓝凌OA admin.do JNDI远程命令执行 |
| wanhu-oa | 4 | 1 | 3 | 0 | `wanhu-file-upload-wanhu-oa.md` 万户OA ezOFFICE 多接口任意文件上传漏洞 |
| cacti | 3 | 2 | 1 | 0 | `cve-2022-46169-cacti.md` Cacti remote_agent.php 命令注入漏洞 |
| craftcms | 3 | 3 | 0 | 0 | `cve-2023-41892-craftcms.md` CraftCMS ConditionsController 远程代… |
| discuz | 3 | 1 | 1 | 1 | `discuz-wooyun-2010-080723-discuz.md` Discuz 7.x/6.x 全局变量防御绕过导致RCE漏洞 |
| iis | 3 | 1 | 1 | 1 | `iis-webdav-put-iis.md` IIS WebDAV PUT+MOVE 文件上传漏洞 |
| phpcms | 3 | 1 | 1 | 1 | `cve-2018-14399-phpcms.md` PHPCMS 9.6.0 前台任意文件上传漏洞 |
| python | 3 | 2 | 0 | 1 | `cve-2017-8291-python.md` Python PIL 远程命令执行漏洞（CVE-2017-8291… |
| rails | 3 | 1 | 0 | 2 | `cve-2019-5420-rails.md` Ruby on Rails 开发模式远程代码执行 |
| adminer | 2 | 0 | 2 | 0 | `cve-2021-21311-adminer.md` Adminer ElasticSearch/ClickHouse … |
| budibase | 2 | 1 | 1 | 0 | `budibase-unauth-rce-budibase.md` Budibase 未授权 Webhook RCE |
| cmsms | 2 | 1 | 1 | 0 | `cve-2021-26120-cmsms.md` CMS Made Simple Smarty SSTI代码执行漏洞 |
| gogs | 2 | 1 | 1 | 0 | `gogs-lfs-overwrite-gogs.md` Gogs LFS 对象跨仓库覆写与符号链接 RCE |
| joomla | 2 | 1 | 1 | 0 | `cve-2015-8562-joomla.md` Joomla 反序列化RCE漏洞 |
| laravel | 2 | 0 | 2 | 0 | `cve-2022-40734-laravel.md` Laravel Filemanager 任意文件读取漏洞 |
| leagsoft | 2 | 0 | 2 | 0 | `cnvd-2020-62256-leagsoft.md` 联软入网身份认证系统任意文件上传漏洞 |
| metabase | 2 | 1 | 0 | 1 | `cve-2023-38646-metabase.md` Metabase 未授权JDBC远程代码执行漏洞 |
| nginx-ui | 2 | 2 | 0 | 0 | `cve-2026-27944-nginx-ui.md` Nginx UI 未授权备份下载与密钥泄露 |
| node | 2 | 1 | 0 | 1 | `cve-2017-16082-node.md` node-postgres 代码执行漏洞 |
| nodejs | 2 | 1 | 1 | 0 | `cve-2017-5941-nodejs.md` Node.js node-serialize 反序列化远程代码执行 |
| trs-wcm | 2 | 1 | 1 | 0 | `trs-wcm-webservice-file-write-trs-wcm.md` TRS WCM 6.X WebService templatese… |
| ueditor | 2 | 1 | 1 | 0 | `ueditor-net-upload-ueditor.md` UEditor .NET 版 catchimage 远程文件上传漏洞 |
| vite | 2 | 0 | 0 | 2 | `cnvd-2022-44615-vite.md` Vite开发服务器任意文件读取漏洞 |
| zentao | 2 | 1 | 1 | 0 | `zentao-rce-zentao.md` 禅道项目管理系统远程代码执行漏洞 |
| Apache HTTP Server | 1 | 1 | 0 | 0 | `cve-2021-41773-apache-path-traversal.md` Apache HTTP Server 路径穿越 / CGI RCE |
| Drupal 7.x / 8.x | 1 | 1 | 0 | 0 | `cve-2018-7600-drupalgeddon2.md` Drupal 表单 API 远程代码执行（Drupalgeddon… |
| Joomla! | 1 | 0 | 0 | 1 | `cve-2023-23752-joomla-config-leak.md` Joomla 未授权配置泄露（API） |
| Laravel / Symfony / ThinkPHP / 自研 PHP | 1 | 1 | 0 | 0 | `php-object-injection.md` PHP 反序列化（POP 链 → RCE / phar 触发） |
| Laravel <= 8.4.2 + facade/ignition < 2.5.2 | 1 | 1 | 0 | 0 | `cve-2021-3129-laravel-ignition.md` Laravel Ignition 调试模式任意文件读 → RCE（… |
| Nginx（location alias 缺尾斜杠） | 1 | 0 | 1 | 0 | `nginx-alias-traversal.md` Nginx alias 路径穿越（读任意文件/源码泄露） |
| PHP on Windows（CGI/php-cgi） | 1 | 1 | 0 | 0 | `cve-2024-4577-phpcgi-windows.md` PHP-CGI Windows 参数注入（best-fit 编码） |
| PHP 应用（include/require 带用户输入） | 1 | 1 | 0 | 0 | `lfi-to-rce.md` 本地文件包含 → RCE（日志包含 / pearcmd / PHP… |
| PHP-FPM + Nginx（特定 fastcgi_split_path_info 配置） | 1 | 1 | 0 | 0 | `cve-2019-11043-phpfpm-underflow.md` PHP-FPM 路径信息下溢 RCE |

> 其余 64 个产品（PHPUnit（vendor 目录随项目部署）、ThinkPHP 5.0.x / 5.1.x、WordPress 插件 Backup Migration、WordPress 插件 Bricks Builder、WordPress 插件 WP-Automatic、cgi、chartbrew、coremail 等）未单列，完整清单见调用本 skill 时自动追加的文件索引。

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2026-25887-chartbrew.md` | Chartbrew MongoDB查询远程代码执行漏洞 | 登录Chartbrew并创建项目 |
| `cve-2026-27944-nginx-ui.md` | Nginx UI 未授权备份下载与密钥泄露 | 发送未认证请求到 /api/backup 获取加密备份 |
| `cve-2025-29927-next-js.md` | Next.js 中间件鉴权绕过漏洞 | 先不带任何头访问受保护路由，确认会被重定向到登录页（作为对照基准） |
| `cve-2025-32432-craftcms.md` | CraftCMS Yii类注入远程代码执行漏洞 | 请求 generate-transform 动作，从响应 JSON 里取 csrfTokenValue |
| `cve-2025-54068-livewire.md` | Livewire 组件属性水合RCE漏洞 | 使用 Livepyre 工具检测和利用漏洞 |
| `cve-2024-25600-bricks-rce.md` | WordPress Bricks 未授权 RCE（CVE-2024-25600） | /wp-json/bricks/v1/render_element 的 queryEditor 注入 |
| `cve-2024-27956-wp-automatic-sqli.md` | WordPress WP-Automatic 未授权 SQL 注入（CVE-2024-27956） | /wp-content/plugins/wp-automatic/csv.php 的 q 参数 |
| `cve-2024-4577-phpcgi-windows.md` | PHP-CGI Windows 参数注入（best-fit 编码） | - |
| `cve-2023-26145-pydash.md` | PyDash 原型链污染命令注入漏洞 | 通过 HTTP 响应头（Server、X-Powered-By）确认目标为 Python Web 应用 |
| `cve-2023-38646-metabase.md` | Metabase 未授权JDBC远程代码执行漏洞 | 确认目标是 Metabase：GET /api/session/properties 返回 JSON，或 |
| `cve-2023-39361-cacti.md` | Cacti graph_view.php SQL注入导致RCE漏洞 | 利用SQL注入获取管理员凭据 |
| `cve-2023-6553-backup-migration-rce.md` | WordPress Backup Migration 未授权 RCE（CVE-2023-6553） | backup-heart.php 参数注入 include |
| `cve-2022-35914-glpi.md` | GLPI htmLawed 远程命令执行漏洞 | 访问 htmLawedTest.php 获取 sid 和 token |
| `cve-2021-26120-cmsms.md` | CMS Made Simple Smarty SSTI代码执行漏洞 | 使用CVE-2019-9053获取管理员密码或设计师账户 |
| `cve-2021-3129-laravel-ignition.md` | Laravel Ignition 调试模式任意文件读 → RCE（CVE-2021-3129） | POST /_ignition/execute-solution 的 solution 参数 |
| `cve-2021-41773-apache-path-traversal.md` | Apache HTTP Server 路径穿越 / CGI RCE | /cgi-bin/.%2e/%2e%2e/bin/sh |
| `cve-2021-42013-httpd.md` | Apache HTTP Server 2.4.50 路径穿越漏洞 | 发送包含绕过字符的路径穿越请求 |
| `cve-2020-15906-tikiwiki.md` | Tiki Wiki CMS Groupware 认证绕过漏洞 | 使用 POC 脚本进行认证绕过 |
| `cve-2020-25213-wordpress.md` | WordPress File Manager 插件未授权文件上传 RCE | 构造 multipart POST 请求到 connector.minimal.php |
| `cve-2019-11043-phpfpm-underflow.md` | PHP-FPM 路径信息下溢 RCE | - |
| `cve-2019-16759-vbulletin.md` | vBulletin widget 配置代码执行 | - |
| `cve-2019-5420-rails.md` | Ruby on Rails 开发模式远程代码执行 | 利用 CVE-2019-5418 文件读取漏洞获取密钥 |
| `cve-2019-6339-drupal.md` | Drupal PHAR反序列化RCE漏洞 | 管理员登录后上传特制PoC图片作为头像 |
| `cve-2018-1000533-gitlist.md` | GitList 0.6.0 命令注入RCE漏洞 | 访问 GitList 中的某个仓库 |
| `cve-2018-14399-phpcms.md` | PHPCMS 9.6.0 前台任意文件上传漏洞 | 在攻击者可控的 HTTP 服务器放置 shell.txt，内容为 PHP 代码（如 <?php @eva |
| `cve-2018-7600-drupalgeddon2.md` | Drupal 表单 API 远程代码执行（Drupalgeddon2） | - |
| `thinkphp5-rce.md` | ThinkPHP 5.x 方法注入 / 路由 RCE | - |
| `cve-2017-16082-node.md` | node-postgres 代码执行漏洞 | 利用SQL注入或直接控制字段名触发漏洞 |
| `cve-2017-17405-ruby.md` | Ruby Net::FTP 模块命令注入漏洞 | 确认目标存在由用户指定 FTP 源与文件名的下载接口 |
| `cve-2017-5941-nodejs.md` | Node.js node-serialize 反序列化远程代码执行 | 构造包含 IIFE 的恶意序列化 JSON |
| `cve-2017-8291-python.md` | Python PIL 远程命令执行漏洞（CVE-2017-8291/GhostButt） | 构造包含恶意 GhostScript 代码的 EPS 文件（伪装成 PNG） |
| `cve-2017-9841-phpunit.md` | PHPUnit eval-stdin 远程代码执行 | POST /vendor/phpunit/.../eval-stdin.php |
| `cve-2015-2208-phpmoadmin.md` | phpMoAdmin 远程代码执行 | 向 moadmin.php 发送包含恶意 PHP 代码的请求 |
| `cve-2015-8562-joomla.md` | Joomla 反序列化RCE漏洞 | 先访问主页获取 session cookie |
| `cve-2013-4547-nginx.md` | Nginx 文件名逻辑漏洞 | 上传一个以空格结尾的文件（如 1.gif ） |
| `cve-2012-1823-php.md` | PHP-CGI 远程代码执行漏洞 | 先确认目标确实把路径交给 php-cgi：GET /index.php?-s，若响应里出现该 PHP 文 |

## 用这一页的方法

1. **先定位真实源站再谈漏洞**：这类站点普遍挂 CDN/云 WAF，`www.` 记录指向的是防护节点。证书透明（crt.sh）、favicon `icon_hash`、历史 DNS、子域、邮件头 `Received`、SPF/MX 都能翻出源站 IP，直连源站再打，成功率与稳定性完全不同。
2. **自研站的排序**：源码/备份泄露（一步拿到全站逻辑）→ 接口越权（读全量会员/订单）→ 支付回调（资金面）→ 上传（落地）→ 短信（辅助接管）。别从上传硬啃，先看有没有 `.git`。
3. **取证与扰动**：支付类只用自己的测试订单验证，报告写清"订单号 + 金额 + 状态变化"；越权只取 1-2 条记录，别把会员库拖下来当战果。
