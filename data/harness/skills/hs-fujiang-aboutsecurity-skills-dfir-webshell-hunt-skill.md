---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-dfir-webshell-hunt-skill
description: "WebShell 与 JSP 内存马排查｜WebShell 与 JSP 内存马排查：时间线定位、菜刀/蚁剑/冰蝎/哥斯拉指纹、Filter 链异常、arthas dump 与 access.log 分析。 当站点被篡改、日志出现异常 POST 或怀疑 Tomcat 被植入内存马时使用此 Skill。"
metadata:
  tags: "webshell,jsp,内存马排查,fujiang,aboutsecurity,skills,dfir,webshell-hunt,skill,md,时间线定位,菜刀,蚁剑,冰蝎,哥斯拉指纹,filter,链异常,arthas,dump,access"
  category: "fujiang"
---

# WebShell 与 JSP 内存马排查

## 适用判定

| 信号 | 判定 | 下一步 |
|------|------|--------|
| 站点首页/JS 被插入 `<script>` 或跳转代码 | 已被改写的落地马或反代注入 | 走 Phase 1 定位最近修改文件 |
| nginx/apache 日志出现 POST 到 `/.well-known/xxx.php`、`/images/x.aspx` | 疑似 webshell 通信 | 走 Phase 4 行为聚类，再回 Phase 2 定家族 |
| EDR 报 `JSP/WebShell`、`PHP.Eval`、`Amsi` 告警 | 有落地文件 | Phase 1 + Phase 2 直接抓样本 |
| Tomcat 无新文件但 CPU 飙高、重启即失效 | 内存马特征 | 走 Phase 3，用 arthas dump 已加载类 |
| 页面返回固定长度乱码 base64 | 冰蝎/哥斯拉加密回包 | Phase 2 抓 Accept/Cookie 特征 |
| `web.xml` 修改时间晚于部署包 | 可能被改了 filter/servlet 注册 | Phase 3 比对 filter 链 |
| 大量 404 后又出现 200 的小文件请求 | 攻击者在上传/探测 | Phase 4 看同 IP 多路径序列 |
| 进程里有 `sh -c` 子进程挂在 web 用户下 | 已命令执行 | Phase 5 抓进程与网络，先取证 |

## 决策树

```text
入口（发现异常）
├─ 有文件落地迹象（mtime 变化 / 杀软告警）
│   ├─ 文件体积 <4KB、单行、含 eval/assert/base64   -> Phase 1+2：抓样本、定家族
│   ├─ 文件是正常业务文件但内容被追加尾部代码        -> 比对部署基线，看 ctime 与包内 hash
│   └─ 文件时间戳与 ctime 不一致（疑似 touch 伪造）   -> 按 ctime/USN 重建时间线
└─ 无文件落地（重启即失效 / 全站文件 hash 干净）
    ├─ JSP 容器（Tomcat/WebLogic/Resin）            -> Phase 3：web.xml、lib、arthas dump
    ├─ PHP 容器（php-fpm + opcache）                  -> 看 opcache 是否有已删文件的缓存，重启对比
    └─ .NET（IIS）                                    -> appcmd list modules、GAC 与 bin 目录
```

## Phase 1: 时间线锚定与高危文件定位

原理：webshell 一定会在文件系统上留下 mtime/ctime 变化，先用「最近变更 + 小体积 + 高危扩展名」把候选集从几十万压到几十个，再做内容判定。失败条件是攻击者已用 `touch -r` 对齐时间戳，此时只能靠 ctime 与 USN journal。

```bash
# 1) 全站脚本按修改时间倒排（GNU find，busybox 环境换成 -exec stat）
find /var/www /opt/tomcat/webapps -type f \
  \( -name '*.php' -o -name '*.php5' -o -name '*.phtml' -o -name '*.jsp' -o -name '*.jspx' -o -name '*.aspx' -o -name '*.ashx' \) \
  -printf '%TY-%Tm-%Td %TH:%TM %10s %p\n' 2>/dev/null | sort -r | head -40

# 2) 近 72 小时变更，并列 ctime：mtime 可伪造，ctime 由内核在 inode 变更时写入
find /var/www -type f -newermt '-72 hours' \
  -printf 'mtime=%TY-%Tm-%Td_%TH:%TM ctime=%CY-%Cm-%Cd_%CH:%CM %8s %p\n' 2>/dev/null | sort -r | head -40

# 3) 小体积 + 少行数，一句话马/短马的典型形态
find /var/www -type f -size -4k \( -name '*.php' -o -name '*.jsp' \) -exec wc -l {} + 2>/dev/null | sort -n | head -30
```

判据：
- 命中：某个 `/uploads/`、`/images/`、`/tmp/` 下的 `.php`，mtime 落在告警时间窗，体积 200B~3KB，行数 1~5 行 -> 直接进 Phase 2。
- 未命中：候选全是框架自身文件（`vendor/`、`node_modules/`、`static/`）-> 用 `-path` 排除后重扫，或改用 ctime 口径。
- 误报：`cache/`、`runtime/`、`storage/framework/views/` 是框架编译产物，mtime 天天变，属正常。

## Phase 2: 内容特征扫描与家族指纹

原理：不管怎么混淆，动态执行必然落到少数 sink 上；家族指纹则来自客户端与服务端的协议约定（参数名、加密器、Accept 头、Cookie 名）。所以先扫 sink 缩小范围，再用流量特征定家族。

```bash
# PHP sink 扫描（-I 跳过二进制，--include 限制范围避免全盘 grep 撑爆内存）
grep -rIn --include='*.php' -E 'eval[[:space:]]*\(|assert[[:space:]]*\(|system[[:space:]]*\(|passthru[[:space:]]*\(|shell_exec[[:space:]]*\(|popen[[:space:]]*\(|proc_open[[:space:]]*\(|base64_decode[[:space:]]*\(|gzinflate[[:space:]]*\(|str_rot13[[:space:]]*\(|create_function[[:space:]]*\(' /var/www 2>/dev/null | head -60

# 变量函数：$a($_POST['x']) —— 免杀马最爱，关键字里看不到 eval
grep -rIn --include='*.php' -E '\$[A-Za-z_][A-Za-z0-9_]*[[:space:]]*\([[:space:]]*\$_(POST|GET|REQUEST|COOKIE)' /var/www 2>/dev/null | head -40

# JSP / ASPX sink
grep -rIn --include='*.jsp' --include='*.jspx' --include='*.jspf' -E 'Runtime\.getRuntime|ProcessBuilder|defineClass|ScriptEngineManager|@WebServlet|Cipher\.getInstance|request\.getReader' /opt/tomcat/webapps 2>/dev/null | head -60
grep -rIn --include='*.aspx' --include='*.ashx' -E 'Request\[|eval\(|ProcessStartInfo|Assembly\.Load|JScript' /inetpub/wwwroot 2>/dev/null | head -40
```

```powershell
# Windows/IIS 侧快速倒排
Get-ChildItem C:\inetpub\wwwroot -Recurse -Include *.asp,*.aspx,*.ashx,*.php -ErrorAction SilentlyContinue |
  Sort-Object LastWriteTime -Descending | Select-Object -First 30 LastWriteTime,Length,FullName
Select-String -Path C:\inetpub\wwwroot\*.aspx -Pattern 'Request\[|eval\(|ProcessStartInfo|Assembly\.Load' -List
```

家族指纹对照：

| 家族 | 服务端落地特征 | 连接/流量特征 | 一条命令验证 |
|------|----------------|---------------|--------------|
| 中国菜刀 | `@eval($_POST['z0'])`、`base64_decode($_POST['z1'])`、`$GLOBALS['...']` 拼接 | body `z0=<payload>&z1=<base64>`，两参数成对出现，UA 可自定义 | `grep -rn "z0\|z1" /var/www` |
| 蚁剑 AntSword | `$_POST['ant']`、`assert` 与 `base64_decode` 组合、`function_exists('assert')` 探测 | 默认 UA `antSword/v2.x`，回包 base64 前拼随机串 | `grep -ai antsword access.log` |
| 冰蝎 Behinder 3.0 | JSP 走 `javax.crypto.Cipher` + `AES/ECB/PKCS5Padding`；PHP 走 `openssl_decrypt` 并 `substr($content,16)` 去 IV | 先发带 `pass` 的请求做密钥协商，之后 body 全密文；固定 `Accept: text/html, image/gif, image/jpeg, *; q=.2, */*; q=.2`；默认 16 位密钥 = `md5("rebeyond")[0:16]` = `e45e329feb5d925b` | `grep -c 'q=\.2' access.log` |
| 哥斯拉 Godzilla | JSP 用 `ClassLoader` 反射 + `defineClass`；PHP 用 `eval(gzinflate(base64_decode()))` | 生成时自定义 `pass` 参数与加密器（JAVA_AES_BASE64 / PHP_XOR_BASE64），Cookie 名常被改成 `PHPSESSID` 之外的值 | 比对 cookie 名与站点真实会话名 |
| Behinder 4.0 / 魔改 | 密钥与加密器可配，落地特征被抹 | 流量字节无稳定特征，靠行为（固定间隔、固定长度、单文件高频）判定 | 看请求间隔与响应长度分布 |

判据：
- 命中：同一文件同时出现 sink + `$_POST[...]` 取值 -> 高危，抓样本存证。
- 命中家族：Accept/Cookie/参数名三者中至少两个吻合 -> 可写家族结论。
- 未命中：只出现 `base64_decode` 但参数来自内部常量（图片解码、JWT）-> 常见误报，看数据来源是否可控。
- 误报：`vendor/laravel/framework` 里的 `eval` 是模板编译；`phpseclib` 里有 `Cipher`，属正常依赖。

落地样本先静态还原再谈家族，混淆层数常见 2~3 层：

```bash
# 只剥离 base64/gzinflate 外壳，不执行样本
php -r '$s=file_get_contents("shell.php"); if(preg_match("/base64_decode\(.([A-Za-z0-9+\/=]+)./",$s,$m)){ $d=base64_decode($m[1]); if(substr($d,0,2)==="\x1f\x8b") $d=gzdecode($d); file_put_contents("shell.dec.php",$d);}'
strings -n 6 shell.php | head -40          # 看硬编码 IP、密钥、参数名
grep -oE '[A-Za-z0-9+/]{80,}={0,2}' shell.php | head -5   # 找大段 base64 常量
```

判据：还原后能看到 `$_POST[...]` 与 `eval`/`assert` 的组合 -> 确认是马；只是 `include` 模板 -> 可能是框架缓存，需看调用方。

## Phase 3: JSP 内存马排查

原理：内存马不落文件，靠 `Filter`/`Servlet`/`Listener`/`Valve` 动态注册或字节码注入进 JVM，重启后消失。判定必须看「容器注册表 + 已加载类 + 类来源」，而不是文件系统。

```bash
# 1) 容器注册表与依赖库时间线
stat -c '%y %n' /opt/tomcat/webapps/ROOT/WEB-INF/web.xml
grep -nE '<filter-name>|<filter-class>|<servlet-class>|<listener-class>|<url-pattern>' /opt/tomcat/webapps/ROOT/WEB-INF/web.xml
find /opt/tomcat/webapps -path '*/WEB-INF/lib/*.jar' -printf '%TY-%Tm-%Td %TH:%TM %10s %p\n' | sort -r | head -20

# 2) Catalina 日志：动态 filterStart、类加载失败、内存马抛出的异常栈
grep -aiE 'filterStart|StandardContext|ClassNotFound|NoClassDefFound|SEVERE|IllegalAccess' /opt/tomcat/logs/catalina.out | tail -40
ls -l --time-style=full-iso /opt/tomcat/logs/
```

```bash
# 3) arthas 附着（不重启），dump 已加载类并反编译
PID=$(pgrep -f 'org.apache.catalina.startup.Bootstrap' | head -1)
java -jar arthas-boot.jar $PID
```

进入 arthas 交互后依次执行：

```text
sc -d *Filter*                 # 列出所有 Filter 实现，重点看 code-source 是否指向未知 jar
sc -d *Valve*                  # Tomcat 管道级后门常挂在 Valve
vmtool --action getInstances --className org.apache.catalina.core.ApplicationFilterChain --limit 5
dump -d /tmp/arthas-dump *Filter*   # 所有 Filter 实现的字节码落盘，含内存马
```

```bash
# 4) 取不到 arthas 时的备选：jcmd / jmap / jstack
PID=$(pgrep -f 'org.apache.catalina.startup.Bootstrap' | head -1)
jcmd $PID VM.system_properties | grep -E 'catalina.base|catalina.home|java.class.path'
jcmd $PID GC.class_histogram | sort -k2 -rn | head -30
jmap -histo:live $PID | head -30
jstack $PID | grep -B2 -A8 -iE 'filter|valve|defineClass' | head -60

# 反编译 arthas dump 出来的类，看 doFilter 里是否反射调用 defineClass
javap -p -c $(find /tmp/arthas-dump -name '*Filter*.class' | head -1) | head -80
```

```powershell
# IIS/.NET 侧：模块与 handler 被动态注册是 .NET 内存马的典型落点
C:\Windows\System32\inetsrv\appcmd.exe list modules
C:\Windows\System32\inetsrv\appcmd.exe list config -section:system.webServer/handlers
Select-String -Path C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Config\web.config -Pattern 'type=".*, App_Code|HttpModule' -List
Get-ChildItem C:\Windows\Microsoft.NET\Framework64\v4.0.30319\Temporary* -Recurse -Filter *.dll -ErrorAction SilentlyContinue |
  Sort-Object LastWriteTime -Descending | Select-Object -First 10
```

判据：
- 命中：`sc -d` 出现 `code-source` 为空或指向 `/tmp`、`/dev/shm` 的类；`web.xml` 里 filter-class 是全限定名但磁盘上找不到对应 class/jar -> 内存马成立。
- 命中：`catalina.out` 在告警时刻出现 `filterStart` 且紧随 `ClassNotFoundException` -> 攻击者注册失败留下的痕迹。
- 未命中：`sc -d *Filter*` 全是 `org.apache.*`、`org.springframework.*` 且 code-source 指向正常 jar -> 该容器无内存马。
- 误报：热部署（`autoDeploy=true`）会产生 `filterStart`，需与发布记录对齐时间。

## Phase 4: 日志分析

原理：文件可以删，访问日志通常在独立分区或已转发到 SIEM。用「UA 异常 + 路径异常 + 响应长度异常 + 单 IP 路径数」四个维度聚类，能把人工翻日志变成排序问题。

```bash
cd /var/log/nginx
# Top IP / Top UA / 非脚本路径的 POST
awk '{print $1}' access.log | sort | uniq -c | sort -rn | head -15
awk -F'"' '{print $6}' access.log | sort | uniq -c | sort -rn | head -15
awk '$6=="\"POST"' access.log | awk '{print $7}' | sort | uniq -c | sort -rn | head -30

# 同一 IP 短时间内打多个路径（目录扫描/后门探测）
awk '{print $1, $7}' access.log | sort -u | awk '{c[$1]++} END{for(i in c) if(c[i]>30) print c[i], i}' | sort -rn | head -20

# 响应长度异常：同路径大小突变说明内容被替换，或后门回包
awk '{print $7, $10}' access.log | sort -k2 -rn | head -20
awk '$9==200 {print $7, $10}' access.log | sort | uniq -c | sort -rn | head -20

# 工具与家族 UA 指纹
grep -aiE 'antSword|behinder|godzilla|sqlmap|nikto|nuclei|ffuf|dirsearch|python-requests|Go-http-client' access.log | tail -40
```

判据：
- 命中：某 IP 在 3 分钟内请求 40+ 个不同路径且大量 404 -> 扫描；随后一个 200 的小文件 -> 极可能就是马。
- 命中：`POST /images/logo.png` 这类「图片路径 + POST + 状态 200 + 长度固定」-> 加密马上线。
- 未命中：UA 为空/乱码但请求的是静态资源且命中 CDN -> 常见于老客户端，归为噪音。
- 误报：监控探针会固定间隔请求固定路径，看间隔规律即可排除。

## Phase 5: 进程与网络

原理：落地马执行命令会 fork 子进程，内存马则在同一 JVM 内通过 `Runtime.exec` 起子进程；两者都会在进程树和 socket 表里留下父进程关系。看 PPID 比看命令行更可靠。

```bash
ps -eww -o pid,ppid,user,etime,pcpu,args --sort=-pcpu | head -30
ss -antp | grep -E ':(80|443|8080|4444|5555|6666|9001)\b'
lsof -i -P -n | grep -E 'LISTEN|ESTABLISHED' | head -40

# web 用户下的 shell、以及被删除仍在运行的二进制
ps -u www-data -o pid,ppid,args
lsof +L1 2>/dev/null | head -20

# 逐个看可疑 PID 的启动参数、工作目录、加载的 so
for p in $(pgrep -f 'sh$|bash$|perl|python|curl|wget'); do
  echo "== $p"; tr '\0' ' ' < /proc/$p/cmdline; echo; ls -l /proc/$p/cwd /proc/$p/exe 2>/dev/null
done
```

判据：
- 命中：PPID 是 `java`/`php-fpm` 的 `sh -c "..."`，或 `lsof +L1` 里出现已删除的可执行文件 -> 高度可疑。
- 命中：`/proc/PID/maps` 里有 `/tmp/`、`/dev/shm/` 的 `.so` -> 用户态 rootkit 或注入。
- 未命中：`ss` 只有业务端口且对端都在内网 LB 网段 -> 网络侧干净。
- 误报：`cron` 起的 `sh -c` PPID 为 `crond`，不看 PPID 会误判。

## 交叉验证：基线比对

原理：单看单台机器容易漏「改的是正常文件」，把当前站点与发布基线逐文件对比，再加 PHP/计划任务的加载点检查，才能确认有没有留后门。失败条件是从来没做过基线，此时只能用安装包自带清单。

```bash
# 与发布包比对，只报差异文件
diff -rq /var/www/html /opt/release/html_current --exclude='cache' --exclude='runtime' --exclude='logs' 2>/dev/null | head -40

# 全站加载点：auto_prepend_file / .user.ini / .htaccess 是 PHP 后门的常见持久化位
grep -rn 'auto_prepend_file\|auto_append_file' /etc/php* /var/www/html/.user.ini 2>/dev/null
find /var/www/html -name '.htaccess' -newermt '-30 days' -exec grep -Hn 'AddType\|SetHandler\|php_value' {} \;

# 计划任务与启动项
crontab -l 2>/dev/null; ls -l /etc/cron.d/ /etc/cron.daily/ /var/spool/cron/ 2>/dev/null
systemctl list-units --type=service --state=running | head -30

# 部署包完整性（有清单时最省事）
sha256sum -c /opt/release/SHA256SUMS 2>/dev/null | grep -v ': OK'
```

判据：
- 命中：diff 报出「仅存在于生产」的 `.php`/`.jsp`，或 `.user.ini` 里被塞了 `auto_prepend_file=/tmp/x.png` -> 确认后门。
- 命中：crontab 里有 `curl -s http://... | sh` -> 定时回连，需连同样本一起取证。
- 未命中：diff 只有 `assets/` 与 `config.php`（口令差异）-> 属正常运维改动。

## Phase 6: 取证与处置顺序

原理：删除会破坏 inode 与进程关联，先固定证据再清除，才能在复盘和责任认定时站得住。顺序错了后面补不回来。

| 顺序 | 动作 | 命令 | 目的 |
|------|------|------|------|
| 1 | 记录现场时间与 hash | `sha256sum shell.php \| tee hash.txt` | 样本唯一标识，便于情报比对 |
| 2 | 保存进程与网络快照 | `ps -eww -o pid,ppid,args > ps.txt; ss -antp > ss.txt` | 固定父子关系与连接 |
| 3 | 打包 Web 目录副本 | `tar --xattrs --acls -czpf web.tgz /var/www/html` | 保留权限/扩展属性 |
| 4 | 复制日志（含轮转件） | `cp -a /var/log/nginx /evidence/logs` | 后续可反复分析 |
| 5 | dump JVM（内存马必做） | `jcmd $PID GC.heap_dump /evidence/heap.hprof` | 保留内存马字节码 |
| 6 | 摘除样本 | `mv shell.php /evidence/quarantine/` | 用移动代替删除，保留原件 |
| 7 | 下线/重建 | 从基线镜像重装，改全部口令与密钥 | 清掉未知持久化 |

```bash
mkdir -p /evidence/$(date +%Y%m%d_%H%M) && cd /evidence
sha256sum /var/www/html/shell.php | tee hash.txt
tar --xattrs --acls -czpf web_$(date +%s).tgz /var/www/html 2>/dev/null
ss -antp > ss.txt; ps -eww -o pid,ppid,user,etime,args > ps.txt
```

判据：
- 证据齐备：hash + 进程快照 + 目录包 + 日志 + 堆 dump 五项齐全 -> 可进入清除。
- 证据缺失：只剩删除后的空目录 -> 后续只能靠日志推断，结论里必须标注不确定。

## 载荷速查

| 场景 | 命令/载荷 | 说明 |
|------|-----------|------|
| 找最近改动 | `find /var/www -type f -newermt '-2 hours' -ls` | 告警时间窗内的变更 |
| 找一句话马 | `grep -rIl --include='*.php' -E '\$_(POST|GET)\[' /var/www` | 先粗筛取值点 |
| 找内存马类 | `sc -d *Filter*`（arthas） | 看 code-source |
| 找 jar 落地 | `find . -name '*.jar' -newermt '-7 days'` | WEB-INF/lib 新增 jar 是常见手法 |
| 找加密流量 | `grep -c 'q=\.2' access.log` | 冰蝎 Accept 头 |
| 找删除进程 | `lsof +L1` | 已被删但仍在运行 |
| 抓 socket 归属 | `ss -antp \| grep :8080` | 定位 PID |

## 常见坑与误判

- `find -mtime -1` 以 24 小时为粒度且按「整天」取整，跨天会漏；用 `-newermt '-6 hours'` 这类绝对时间窗。
- mtime 可被 `touch -r baseline.php shell.php` 精确伪造，单看 mtime 会放过样本；必须并列 ctime（`-printf '%C@'`）或读 USN journal。
- 关键字扫描会被拆分绕过：`$f='ev'.'al'; $f($x)`、`\x65val`、`$_POST['a']($_POST['b'])`；命中率靠 sink 全集 + 人工看小文件，纯 grep 会漏。
- 容器环境里镜像层自带的文件不算 webshell，要看运行时改动：`docker diff $(docker ps -q --filter name=web)`；只读层里的 `/var/www` 全量扫描会刷出几百个误报。
- 全盘 `grep -r` 在几十 GB 的 www 目录上会打满 IO 甚至 OOM，先 `--include` 限扩展名并加 `-I` 跳二进制。
- 日志时区错位：`access.log` 常是 UTC，系统日志是本地时区，事故时间线要用统一时区（建议全部转 UTC 后排序）。
- POST body 默认不进 access.log，加密马的关键证据在 body 里；需要 nginx `log_format` 加 `$request_body` 或靠全流量 pcap 回溯。
- Tomcat 若加了 `-XX:+DisableAttachMechanism`，arthas 附着会失败，改用 `jcmd`/启动时挂 java-agent；擅自重启 JVM 会丢掉内存马证据。
- Windows 上 `find` 不存在，用 `Get-ChildItem -Recurse | Sort LastWriteTime` 或 `dir /a /s /o:d`；`Select-String` 默认不递归，需显式给路径。
- 只删文件不清持久化（计划任务、cron、`.user.ini`、`auto_prepend_file`）会在一小时内被重新写回。

## 与其他 Skill 的衔接

- 前置：`emergency-response`（主机级排查总流程）、`log-evasion`（了解对手会清哪些日志，决定取证优先级）。
- 前置：`malware-analysis-methodology`（样本要脱壳/反混淆时）。
- 后续：`webshell-management`（拿到马之后如何命令行交互）、`c2-beacon-analysis`（回连流量要提 C2 配置时）。
- 后续：`memory-forensics-evasion`（JVM/内存取证深入）、`persist-maintain`（清完马要反查持久化）。
- 后续：`report-generate`（把时间线与证据整理成报告）。

## 参考

- Arthas 官方文档：`sc`、`jad`、`dump`、`vmtool` 命令说明。
- Behinder / Godzilla / AntSword 三个开源客户端的默认参数与加密器实现。
- Nginx `log_format` 与 `$request_body` 记录配置；Tomcat `catalina.out` 日志级别说明。
