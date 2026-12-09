---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-recon-cdn-origin-ip-discovery-skill
description: "CDN 源站 IP 发现｜CDN 源站 IP 发现：证书日志、历史 DNS、favicon hash、SPF/MX、JARM、旁站 C 段与 SSRF 回连，Host 绑定验证。 当响应头带 cf-ray/X-Cache、多地解析 IP 不同时使用此 Skill。"
metadata:
  tags: "cdn,源站,ip,发现,fujiang,aboutsecurity,skills,recon,cdn-origin-ip-discovery,skill,md,证书日志,历史,dns,favicon,hash,spf,mx,jarm,旁站"
  category: "fujiang"
---

# CDN 源站 IP 发现

## 核心结论

- 源站 IP 的泄露点几乎都在旁路系统：证书日志、历史 DNS、邮件服务器、SPF 记录、错误页、CI 配置。直接扫 CDN 段是效率最低的路径。
- 判定只有一条：**候选 IP + `Host` 头请求返回与 CDN 一致的页面，且 TLS 证书匹配目标域名**。页面像但证书是泛域名/他家域名，一律视为未确认。
- Cloudflare 站点的真实源站常藏在同账号的灰云子域（`direct.`、`origin.`、`ftp.`、`mail.`），先枚举子域再谈扫段。
- 拿到源站的价值：绕过 CDN 路径规范化、绕 WAF 规则、直接访问管理端口、看到真实 `Server` 版本。

## 适用判定

| 信号 | 判定 | 下一步 |
|------|------|--------|
| 多地 `dig` 返回不同 IP，且分属不同 ASN | 在 CDN 后 | Phase 1 认厂商 |
| 响应头含 `cf-ray`、`server: cloudflare` | Cloudflare | Phase 2 证书日志 + 子域 |
| 响应头含 `X-Served-By`、`Via: varnish` | Fastly / Varnish | Phase 2 favicon + 历史 DNS |
| 响应头含 `X-Amz-Cf-Id`、`X-Amz-Cf-Pop` | CloudFront | Phase 3 挖 S3 源站桶名 |
| 响应头含 `X-Akamai-Transformed`、`AkamaiGHost` | Akamai | Phase 2 JARM + C 段邻近 |
| 解析 IP 同一 /24、`Server` 带版本号 | 直连源站，无 CDN | 结束本 Skill，转端口扫描 |
| `TXT` 的 `spf1` 记录里出现 `ip4:` | 源站网段直接暴露 | Phase 3 验证该 IP |
| 存在 `mail.` 子域且解析到非 CDN IP | 邮件服务器常在源站同段 | Phase 3 扫该 IP 的 C 段 |

## 决策树

```text
入口: 目标域名
├─ 是否在 CDN 后?
│   ├─ 多地不同 IP / 有 CDN 头 -> Phase 1 认厂商
│   └─ 单 IP 固定 -> 已是源站, 直接扫端口
├─ 被动线索优先（零接触, 不触发告警）
│   ├─ crt.sh 证书 -> 历史子域 -> 解析出非 CDN IP
│   ├─ SecurityTrails/RapidDNS 历史 A -> 旧 IP 直连验证
│   ├─ SPF/MX/TXT -> ip4: 网段 -> masscan 该段
│   ├─ favicon hash -> Shodan/FOFA -> 同图标主机
│   └─ GitHub/JS/错误页 -> 硬编码 IP
├─ 主动线索（留日志）
│   ├─ 旁站反查 -> 同 IP 其他域名
│   ├─ C 段扫描 -> 同段 443 + 证书含目标域
│   └─ SSRF 回连 -> 看目标出口 IP
└─ 验证
    ├─ Host 绑定返回一致页面 + 证书匹配 -> 确认源站
    ├─ 页面一致但证书不匹配 -> 共享 IP, 继续核
    └─ 页面不一致 -> 丢弃换候选
```

## Phase 1：判定是否在 CDN 后并识别厂商

原理：先花钱在错误方向上是最常见的浪费。多地解析 + ASN 归属 + 响应头三件套，30 秒定性。

```bash
# 1. 多公共 DNS 解析，比对 IP 集合
for r in 8.8.8.8 1.1.1.1 9.9.9.9 223.5.5.5 114.114.114.114; do
  echo "== $r"; dig +short @$r target.example A; done

# 2. 无多地区节点时用 DoH 端点拿异地解析结果
curl -s 'https://dns.google/resolve?name=target.example&type=A' | jq -r '.Answer[]?.data'
curl -s -H 'accept: application/dns-json' 'https://cloudflare-dns.com/dns-query?name=target.example&type=A' | jq -r '.Answer[]?.data'

# 3. IP 归属 ASN（判断是否 CDN 自有段）
for ip in $(dig +short target.example A); do
  whois -h whois.cymru.com " -v $ip" | tail -1; done

# 4. 响应头与证书指纹
curl -sSI https://target.example/ | grep -iE 'server|cf-ray|x-cache|x-served-by|via|x-amz-cf|x-akamai|age'
echo | openssl s_client -connect target.example:443 -servername target.example 2>/dev/null \
  | openssl x509 -noout -subject -issuer -ext subjectAltName
```

| 厂商 | 头部特征 | 自有 ASN | 典型 CNAME |
|------|----------|----------|------------|
| Cloudflare | `cf-ray`、`server: cloudflare`、`cf-cache-status` | AS13335 | `*.cdn.cloudflare.net` |
| Akamai | `X-Akamai-Transformed`、`Server: AkamaiGHost` | AS20940 / AS16625 | `*.akamaiedge.net`、`*.edgekey.net` |
| Fastly | `X-Served-By: cache-xxx`、`Via: varnish` | AS54113 | `*.fastly.net` |
| AWS CloudFront | `X-Amz-Cf-Id`、`X-Amz-Cf-Pop` | AS16509 | `*.cloudfront.net` |
| 阿里云 CDN | `Via: cacheX.l2cnXXXX`、`Ali-CDN-Real-Ip`（偶见） | AS45102 | `*.kunlun*.com` |
| 腾讯云 CDN | `Server: tencent-cos`、`X-NWS-LOG-UUID` | AS45090 | `*.cdntip.com` |
| 网宿 ChinaNetCenter | `Server: CHINANETCENTER`、`X-Cache` | AS4812 | `*.wscdns.com` |
| Imperva / Incapsula | `X-Iinfo`、`visid_incap_*` Cookie | AS19551 | `*.incapdns.net` |

判据：
- 命中 -> 头部或 ASN 命中上表，进 Phase 2，优先走被动线索。
- 未命中 -> 解析 IP 同 ASN 且无 CDN 头，说明直接暴露，转 `naabu-portscan` / `nmap-scan`。
- 误报识别：`Server: cloudflare` 可能是源站 Nginx 的 `add_header` 伪造，以 `cf-ray` 是否存在为准。

## Phase 2：被动线索（零接触，先榨干）

原理：这些数据来自第三方历史记录，不会在目标日志留痕。

```bash
# 1. 证书透明日志：拿全部历史子域（%25 是 SQL LIKE 通配）
curl -s 'https://crt.sh/?q=%25.target.example&output=json' \
  | jq -r '.[].name_value' | tr ',' '\n' | sort -u > subs.txt && wc -l subs.txt

# 2. 子域批量解析，过滤掉 CDN 自有 ASN，剩下的就是源站候选
while read -r h; do
  ip=$(dig +short "$h" A | head -1); [ -z "$ip" ] && continue
  asn=$(whois -h whois.cymru.com " -v $ip" | tail -1 | awk -F'|' '{gsub(/ /,"",$1); print $1}')
  printf '%-40s %-16s AS%s\n' "$h" "$ip" "$asn"
done < subs.txt | grep -vE 'AS13335|AS20940|AS54113|AS16509' | tee origin-cand.txt

# 3. 历史 DNS：RapidDNS 免费，SecurityTrails 需 Key
curl -s 'https://rapiddns.io/subdomain/target.example?full=1' \
  | grep -oE '[a-z0-9._-]+\.target\.example' | sort -u | head -50
curl -s -H "APIKEY: $ST_KEY" 'https://api.securitytrails.com/v1/history/target.example/dns/a' \
  | jq -r '.records[].values[].ip'

# 4. ViewDNS 历史 IP
curl -s 'https://viewdns.info/iphistory/?domain=target.example' \
  | grep -oE '([0-9]{1,3}\.){3}[0-9]{1,3}' | sort -u

# 5. SPF / MX / TXT：源站网段与邮件服务器
dig +short target.example TXT | grep -i spf; dig +short target.example MX
dig +short _dmarc.target.example TXT

# 6. 邮件头 Received：触发一封自动回复邮件，从 Received 链看真实出口 IP
grep -iE '^Received:' mail.eml | grep -oE '([0-9]{1,3}\.){3}[0-9]{1,3}' | sort -u

# 7. Zone Transfer（配置错误时一次拿全量记录）
dig AXFR target.example @ns1.target.example
```

| 数据源 | 免费 | 覆盖度 | 回溯 | 适用 |
|--------|------|--------|------|------|
| crt.sh | 是 | 高（全部公开证书） | 全历史 | 首选，子域最全 |
| RapidDNS | 是 | 中 | 有限 | 子域 + 同 IP 反查 |
| SecurityTrails | 有限 | 高 | 长 | 历史 A 记录，找老 IP |
| ViewDNS iphistory | 是 | 中 | 长 | 快速看 IP 变迁 |
| Shodan / Censys | 付费 | 高 | 中 | 按证书/图标反查 |
| FOFA / Hunter | 付费 | 高（国内） | 中 | 中文站点首选 |

判据：
- 命中 -> 出现非 CDN ASN 的 IP，且该 IP 的 443 证书 SAN 含目标域名。
- 未命中 -> 全部子域都在 CDN 段，说明所有入口都套了 CDN，转 Phase 3。
- 误报识别：crt.sh 会带出共享证书上的无关域名（SaaS、共享主机），用域名后缀过滤。

## Phase 3：主动线索与源站验证

原理：被动拿不到时，三个高价值面是 favicon 指纹、C 段邻近、SSRF 回连，都能把「猜」变成「测」。

```bash
# 1. favicon hash：mmh3 取图标哈希，再去 Shodan/FOFA 反查同图标主机
python3 - <<'PY'
import mmh3, requests, codecs
r = requests.get("https://target.example/favicon.ico", timeout=10, headers={"User-Agent": "Mozilla/5.0"})
print("http.favicon.hash:" + str(mmh3.hash(codecs.encode(r.content, "base64"))))
PY
shodan search --fields ip_str,port,hostnames "http.favicon.hash:-1234567890" | head -20
# FOFA: icon_hash="-1234567890" / cert="target.example" && country="CN" / body="唯一文案"
# Hunter: cert="target.example" || icon_hash="-1234567890"
# Shodan: http.html_hash:<页面正文哈希> 可反查同模板源站

# 2. JARM 指纹：源站与 CDN 边缘的 TLS 配置不同，可用来聚类
git clone https://github.com/salesforce/jarm.git /tmp/jarm 2>/dev/null
python3 /tmp/jarm/jarm.py target.example
python3 /tmp/jarm/jarm.py 203.0.113.10

# 3. 旁站反查同 IP 上的其他域名
curl -s "https://api.hackertarget.com/reverseiplookup/?q=203.0.113.10"

# 4. C 段邻近扫描：只打 443/80/8080/8443，控速
masscan 203.0.113.0/24 -p443,80,8080,8443 --rate 1000 -oG /tmp/seg.txt
grep -i open /tmp/seg.txt | awk '{print $2}' | sort -u > /tmp/seg-ips.txt

# 5. 逐 IP 验证：Host 绑定 + 证书 + 页面哈希 三重比对
for ip in $(cat /tmp/seg-ips.txt); do
  code=$(curl -k -s -o /tmp/p.html -w '%{http_code}' --max-time 6 -H 'Host: target.example' "https://$ip/")
  title=$(grep -oiE '<title>[^<]*' /tmp/p.html | head -1)
  cn=$(echo | openssl s_client -connect "$ip:443" -servername target.example 2>/dev/null | openssl x509 -noout -subject 2>/dev/null)
  printf '%-16s %s %-40s %s\n' "$ip" "$code" "$title" "$cn"
done

# 6. 内容哈希比对（去掉动态 token 后比，比状态码可靠）
curl -s https://target.example/ | sed -E 's/[0-9a-f]{32}//g' | sha256sum
curl -sk -H 'Host: target.example' https://203.0.113.10/ | sed -E 's/[0-9a-f]{32}//g' | sha256sum

# 7. 错误页泄露内网地址；SSRF 回连看出口 IP（攻击机先 nc -lvnp 8000）
curl -s -H 'Host: target.example' 'https://203.0.113.10/%00' \
  | grep -oE '(10|172\.(1[6-9]|2[0-9]|3[01])|192\.168)\.[0-9.]+' | sort -u
curl -s 'https://target.example/fetch?url=http://203.0.113.99:8000/ping'
```

| 工具 | 用途 | 命令要点 |
|------|------|----------|
| CloudFail | 聚合 crt.sh + DNS 历史找源站 | `python3 cloudfail.py -t target.example` |
| fav-up | favicon hash + Shodan 批量反查 | `python3 favUp.py -d target.example -shodan-key $KEY` |
| masscan | 快速扫候选 /24 的 443 | `--rate 1000` 起步 |
| Shodan CLI | 按 favicon/cert 搜 | `shodan search 'ssl.cert.subject.CN:"target.example"'` |
| FOFA / Hunter | 国内资产，支持 icon_hash/cert | `cert="target.example"` |
| jarm | 服务端 TLS 配置指纹 | 与边缘 JARM 不同即不同部署 |
| dnsx | 批量解析子域 | `dnsx -l subs.txt -a -resp` |

判据：
- 命中 -> 三重一致：`Host` 绑定后 200、标题与 CDN 一致、证书 SAN 含 `target.example`。
- 未命中 -> 200 但标题是默认页（`Welcome to nginx!`、`IIS Windows Server`），共享主机，丢弃。
- 误报识别：`Content-Length` 相同但 body 哈希不同，多为缓存页与动态页差异，改用 `/favicon.ico`、`/robots.txt` 比对。

## Phase 4：Cloudflare 与其他特殊情形

原理：Cloudflare 有上百万 Anycast IP，扫段毫无意义；有效路径只有「找同账号灰云子域」与「从其他服务泄露」。

```bash
# 1. 找灰云子域：解析结果落在目标自有 ASN 而非 AS13335
dnsx -l subs.txt -a -resp-only -silent | while read -r ip; do
  whois -h whois.cymru.com " -v $ip" | tail -1 | grep -q 'AS13335' || echo "$ip"
done | sort -u

# 2. 常见泄露子域逐个解析
for h in direct origin origin-www ftp mail smtp cpanel webmail dev staging test uat api-internal admin vpn git jenkins; do
  ip=$(dig +short "$h.target.example" A | head -1); [ -n "$ip" ] && printf '%-24s %s\n' "$h" "$ip"
done

# 3. 用官方段清单排除 CDN 自有 IP（1.1.1.1 / 1.0.0.1 是公共 DNS，不是源站）
curl -s https://www.cloudflare.com/ips-v4 > cf.txt
grepcidr -f cf.txt /tmp/seg-ips.txt

# 4. CloudFront：源站常是 S3 桶，桶名从页面资源 URL 里挖
dig +short target.example CNAME
curl -s https://target.example/ | grep -oE 'https?://[a-z0-9.-]+\.s3[.-][a-z0-9-]*\.amazonaws\.com' | sort -u
```

| 情形 | 可行性 | 做法 |
|------|--------|------|
| 存在灰云子域 | 高 | 子域枚举 + ASN 过滤，直接得源站 |
| 同账号有 Mailgun/Sendgrid | 中 | SPF 里的 `ip4:` 段直接验证 |
| 源站只信任 CF 回源 IP | 低 | 直连 403/重置，需要从 CDN 侧弱点迂回 |
| 全站 Cloudflare Tunnel | 极低 | 源站无公网入口，转打内部服务 |
| 全站 Workers | 极低 | 无传统源站，改打 API 后端域名 |

判据：
- 命中 -> 候选 IP 不在 `cf.txt` 段内，且 `Host` 绑定后返回目标页面。
- 未命中 -> 候选都落在 CF 段内，继续从 SPF、邮件头、GitHub 找。
- 误报识别：catch-all 虚拟主机对任意 `Host` 返回 200，必须比对内容哈希。

## Phase 5：从泄露点补齐

原理：开发与运维的疏忽是源站 IP 最稳定的来源，且不需要碰生产入口。

```bash
# 1. GitHub 代码搜索：硬编码 IP、部署脚本、.env
gh api -X GET search/code -f q='"target.example" "ssh"' --jq '.items[].html_url' 2>/dev/null

# 2. 克隆仓库后全量搜公网 IP
git clone --depth 1 https://github.com/target-org/infra.git /tmp/infra 2>/dev/null
grep -rInE '([0-9]{1,3}\.){3}[0-9]{1,3}' /tmp/infra | grep -vE '0\.0\.0\.0|127\.0\.0\.1' | head -30

# 3. 前端 JS 里的后端地址（API 域名常直连源站）
curl -s https://target.example/static/app.js | grep -oE 'https?://[a-zA-Z0-9._-]+' | sort -u

# 4. 错误页 / 调试页里的内网地址
for p in '/%00' '/..%2f' '/api/unknown' '/actuator/env'; do
  curl -s -o /tmp/e.html -w "$p -> %{http_code}\n" "https://target.example$p"
  grep -oE '(10|172\.(1[6-9]|2[0-9]|3[01])|192\.168)\.[0-9]{1,3}\.[0-9]{1,3}' /tmp/e.html | sort -u
done

# 5. 证书里是否含内网风格主机名（internal/dev 前缀）
curl -s 'https://crt.sh/?q=%25.target.example&output=json' | jq -r '.[].name_value' \
  | grep -iE 'internal|intra|lan|local|dev\.' | sort -u
```

判据：
- 命中 -> 得到公网 IP 且能过 Phase 3 三重验证。
- 未命中 -> 只拿到 `10.x`/`172.16-31.x` 内网段，记入后续 SSRF 靶标清单，不进源站候选。
- 误报识别：JS 里的 IP 可能是统计、探针、已下线环境，逐个做 Host 绑定验证。

## 载荷速查

| 目标 | 动作 | 命令/语法 |
|------|------|-----------|
| 子域全集 | 证书日志 | `curl -s 'https://crt.sh/?q=%25.dom&output=json' \| jq -r '.[].name_value'` |
| 历史 IP | SecurityTrails | `GET /v1/history/{dom}/dns/a` |
| 同图标主机 | Shodan | `http.favicon.hash:-1234567890` |
| 证书反查 | Censys | `services.tls.certificates.leaf_data.subject.common_name: "dom"` |
| 国内资产 | FOFA | `cert="dom"` / `icon_hash="-123"` |
| TLS 指纹 | JARM | `python3 jarm.py host:443` |
| 同段发现 | masscan | `masscan 1.2.3.0/24 -p443 --rate 1000` |
| 反查同 IP 域名 | hackertarget | `reverseiplookup/?q=IP` |
| Host 绑定验证 | curl | `curl -k -H 'Host: dom' https://IP/` |
| 证书比对 | openssl | `s_client -connect IP:443 -servername dom` |
| 排除 CF 段 | grepcidr | `grepcidr -f cf.txt ips.txt` |
| 自动找源站 | CloudFail | `python3 cloudfail.py -t dom` |

## 常见坑与误判

- **共享 IP 误判**：一个 IP 上跑几百站点，`Host` 绑定返回 200 是常态。必须页面哈希 + 证书 SAN 两项都过。
- **catch-all 虚拟主机**：部分 Nginx 对任意 `Host` 返回默认站点，状态码永远 200。用 `/favicon.ico` 哈希比对。
- **1.1.1.1 / 1.0.0.1 是 Cloudflare 公共 DNS**，任何工具把它标成源站都是误报；`0.0.0.0`、`127.0.0.1`、`169.254.169.254`、`100.100.100.200` 同理都是默认值或元数据地址。
- **蜜罐**：扫 C 段时开 22/3389/6379 且 banner 过于干净的 IP 多为蜜罐。源站判定要基于 443 上的业务内容。
- **CDN 回源 IP 白名单**：源站只允许 CF 段访问时直连会重置，伪造 `CF-Connecting-IP`、`X-Forwarded-For` 通常无效，需从 CDN 侧弱点迂回。
- **历史 IP 已下线**：旧 A 记录对应的机器可能早已释放并分配给他人，验证必须看证书与页面。
- **JARM 对不同 SNI 结果不同**：必须带 `-servername`，否则拿到默认虚拟主机的指纹。
- **IPv6 常被遗漏**：查 `dig AAAA`，自建 CDN 的 AAAA 记录容易漏配代理。
- **C 段扫描要限定范围**：`/24` 是常态，`/16` 打草惊蛇。先确认 ASN 归属只扫目标自有段。

## 与其他 Skill 的衔接

- 前置：`subfinder-recon` / `subdomain-deep`（子域全集）、`tlsx-probe`（证书与 JARM）、`dnsx-resolve`（批量解析）、`passive-recon`（FOFA/Hunter 交叉）。
- 并行：`web-cache-deception`（源站可绕 CDN 规范化）、`waf-bypass-methodology`（直连源站绕 WAF）、`http-host-header-attacks`（Host 绑定本身是漏洞面）。
- 后续：源站确认后接 `naabu-portscan` / `nmap-scan`、`httpx-probe`、`web-vuln-scan`；SSRF 场景接 `ssrf-methodology` 与 `dns-rebinding-attack`。
- 报告：`report-generate`（源站暴露按信息泄露定级，通常 medium）。

## 参考

- Cloudflare 官方 IP 段清单：`https://www.cloudflare.com/ips-v4`、`/ips-v6`。
- Salesforce JARM 项目：`https://github.com/salesforce/jarm`。
- Shodan 语法文档：`http.favicon.hash`、`ssl.cert.subject.CN`。
- OWASP WSTG：Information Gathering 的架构指纹识别章节；RFC 8555 证书透明日志机制。
