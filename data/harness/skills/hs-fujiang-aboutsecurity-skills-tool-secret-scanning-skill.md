---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-tool-secret-scanning-skill
description: "密钥泄露扫描｜密钥泄露扫描：git 历史/JS bundle/CI 日志/公开桶/镜像层的泄露面枚举、gitleaks 与 trufflehog 用法、正则速查、在线验证与误报过滤。当拿到源码仓库、前端站点或对象存储，需要找可用 AK/SK、Token、连接串时使用此 Skill。"
metadata:
  tags: "密钥泄露扫描,fujiang,aboutsecurity,skills,tool,secret-scanning,skill,md,git,历史,js,bundle,ci,日志,公开桶,镜像层的泄露面枚举,gitleaks,trufflehog,用法,正则速查"
  category: "fujiang"
---

# 密钥泄露扫描

凭据泄露的本质是"**文本里出现了一段能被验证的字符串**"。所以流程永远是：先枚举所有可能落盘的文本面（代码/历史/构建产物/日志/镜像/文档），再用规则做初筛，最后**逐条在线验证**——只有验证通过的才写进报告。跳过验证直接报 `AKIA...` 是这类任务最常见的翻车点。

## 适用判定

| 信号 | 判定 | 下一步 |
|------|------|--------|
| 拿到源码仓库 / `.git` 可访问 | 历史提交是主战场 | Phase 2 全历史扫描 |
| 目标是 SPA，`app.js` 几百 KB | 前端 bundle 常打包密钥 | Phase 3 JS 提取 |
| 发现 `.github/workflows`、`.gitlab-ci.yml` | CI 里常有部署密钥 | Phase 3 CI 配置与日志 |
| 发现开放 S3/OSS 桶、公开的 `backup.zip` | 备份与桶内文件含配置 | Phase 3 桶与备份 |
| 已有大量疑似命中但未验证 | 需要区分真假 | Phase 5 验证 |
| 报告里全是 `generic-api-key` 命中 | 规则太宽或熵阈值过低 | Phase 6 误报过滤 |

## 泄露面清单

| 面 | 采集方式 | 高价值内容 |
|----|----------|------------|
| git 历史 | `git log -p --all`、`git fsck --lost-found` | 已删除的 `.env`、旧配置、测试脚本 |
| 工作区文件 | `gitleaks dir .`、`rg -uu` | `.env`、`config/*.yml`、`docker-compose.yml` |
| JS bundle | `curl` 拉取 + `js-beautify` + 正则 | 地图/短信/支付 SDK 的 key |
| CI 日志 | Actions/GitLab 构建日志、`--debug` 输出 | 环境变量回显、`docker login` 命令 |
| 公开 S3/OSS | `aws s3 ls`、`ossutil ls`、桶列表页 | 备份包、`.env`、数据库导出 |
| Docker 镜像层 | `docker save` 后扫 tar，或 `trufflehog docker` | 构建时 `COPY .env` 残留 |
| npm/PyPI 包 | `npm pack` 解包、`pip download` | 发布时误带的 `.npmrc`、测试 key |
| Swagger/OpenAPI | `/swagger.json`、`/v3/api-docs` | 内网地址、示例 token、鉴权头 |
| 备份/临时文件 | `.bak`、`.zip`、`.tar.gz`、`.swp`、`~` | 完整源码与配置 |
| 错误页堆栈 | 触发 500、debug 页 | 绝对路径、连接串、内部主机名 |

## 决策树

```text
有源码/仓库？
├─ 有 .git
│   ├─ gitleaks detect --source . --log-opts="--all"
│   ├─ 命中少但怀疑 -> git fsck --lost-found 找悬空 commit
│   └─ 需要高置信 -> trufflehog git file://. --only-verified
├─ 只有打包产物（无 .git）
│   ├─ gitleaks detect --no-git --source .
│   └─ rg 手工正则 + 熵过滤
└─ 只有线上站点
    ├─ JS bundle -> Phase 3 提取
    ├─ 目录/备份扫描 -> dirsearch / ffuf
    └─ Swagger/错误页 -> 直接读，常带示例凭据
拿到候选后
├─ 有验证器（AWS/GitHub/Slack/阿里云/腾讯云）-> 直接打 API
├─ 无验证器（数据库串/JWT/私钥）-> 判断是否可连/可签，标注 unverified
└─ 验证失败（401/InvalidAccessKeyId）-> 记录为已轮换，不写高危
```

## Phase 1: 范围界定与快扫

先跑一遍低成本扫描拿到数量级，再决定要不要打全历史。gitleaks 的默认行为是"有 `.git` 就扫历史"，扫裸目录必须显式 `--no-git`。

```bash
# 当前仓库全历史 + JSON 报告（--source 指仓库根）
gitleaks detect --source . --report-format json --report-path leaks.json --verbose

# 裸目录（解压的源码包、镜像层、备份包）
gitleaks detect --source ./unpacked --no-git --report-format json --report-path leaks-dir.json

# 自定义规则文件
gitleaks detect --source . --config .gitleaks.toml --report-format json --report-path leaks2.json

# v8.19+ 新子命令写法（detect 已逐步弃用）
gitleaks git . --log-opts="--all" --report-format json --report-path leaks.json
gitleaks dir . --report-format json --report-path leaks-dir.json

# 只扫最近改动 / 预提交阶段
gitleaks detect --source . --log-opts="--since=2026-01-01"
gitleaks protect --staged -v
```

判据：
- `leaks.json` 里 `[]` 且 `--verbose` 无 `leaks found` -> 该面干净，换下一个面（不要扩大规则硬凑）。
- 命中条数几十到几百且多为 `generic-api-key` -> 规则太宽，先做 Phase 6，别急着逐条验证。
- 命中集中在 `.env`/`config` 路径 -> 直接进 Phase 5 验证，这是最可能真的一类。

## Phase 2: 历史、悬空对象与 reflog

"提交里删掉了"不等于"仓库里没有"。只要对象还在 `.git/objects` 里，就能捞出来；即使做过 `rebase`/`reset`，`reflog` 与悬空 commit 仍然指向旧树。

```bash
# 全分支全历史里搜某个关键字（含被删除的行）
git log -p --all -S 'AKIA' --oneline
git log -p --all -S 'password' -- '*.env' '*.yml'

# 列出所有历史对象并逐个看内容
git rev-list --objects --all | git cat-file --batch-check='%(objecttype) %(objectname) %(rest)'
git grep -I 'AKIA[0-9A-Z]\{16\}' $(git rev-list --all) -- 2>/dev/null | head -50

# 悬空对象（reset/rebase 后遗留的 commit 与 blob）
git fsck --lost-found --unreachable
git show $(git fsck --lost-found 2>/dev/null | awk '/blob/{print $3}' | head -1)

# reflog：被 reset 掉的提交在这里
git reflog --all
git show HEAD@{3}:.env
```

判据：
- `git log -S 'AKIA'` 输出提交但当前文件里没有 -> 历史泄露确认，`git show <commit>:<path>` 取原文。
- `git fsck --lost-found` 列出 `unreachable blob` -> 有被删除但未 gc 的内容，逐个 `git cat-file -p` 读。
- `git reflog` 显示 `reset: moving to HEAD~3` -> 那 3 个提交的内容仍可用 `HEAD@{n}` 取回。

## Phase 3: 非 git 面（前端、镜像、CI、桶）

线上资产里的密钥往往比仓库里更多，因为构建产物不会做 secret 清理。前端重点看 sourcemap 与 SDK 初始化参数；镜像重点看层里的 `COPY` 残留。

```bash
# 前端：拉 JS + 格式化 + 正则
curl -s https://target/static/js/app.3f2a.js -o app.js
npx js-beautify app.js -o app.pretty.js
rg -n 'AKIA|LTAI|AKID|AIza|xox[baprs]-|ghp_|apiKey|secretKey|accessKey' app.pretty.js

# sourcemap 里常含完整源码
curl -s https://target/static/js/app.3f2a.js.map -o app.js.map && jq -r '.sourcesContent[]?' app.js.map | rg -n 'AKIA|password|token'

# Docker 镜像层
docker save registry.example.com/app:1.2.3 -o app.tar
mkdir -p img && tar -xf app.tar -C img
trufflehog filesystem img --results=verified
gitleaks detect --source img --no-git --report-format json --report-path img-leaks.json

# trufflehog 直接扫镜像与桶
trufflehog docker --image registry.example.com/app:1.2.3 --only-verified
trufflehog s3 --bucket my-bucket --only-verified

# CI 配置与日志
rg -n 'secrets\.|AWS_|DOCKER_|TOKEN|PASSWORD' .github/workflows .gitlab-ci.yml Jenkinsfile
rg -n 'auths|eyJhdXRoc' build.log      # docker login 的 base64 认证回显
```

判据：
- `sourcemap` 的 `sourcesContent` 里有完整 `.ts` 源码 -> 可按源码审计继续，凭据通常在 `config.ts`/`env.ts`。
- 镜像层里出现 `/app/.env` 或 `/root/.npmrc` -> 有效凭据概率极高（构建时被 `COPY` 进去）。
- CI 日志出现 `AWS_SECRET_ACCESS_KEY=****` 掩码 -> 不可用；出现未掩码的完整值才可用。

## Phase 4: 正则与熵

规则扫描的漏报主要来自"格式变体"：带引号、带前缀、被拆分、被 base64。手写正则时用宽松边界，再用熵值压误报。

| 类型 | 正则 | 备注 |
|------|------|------|
| AWS 长期密钥 | `AKIA[0-9A-Z]{16}` | 配 40 位 secret |
| AWS 临时密钥 | `ASIA[0-9A-Z]{16}` | 需同时有 session token |
| 阿里云 AK | `LTAI[0-9A-Za-z]{12,20}` | 常见 16-20 位 |
| 腾讯云 SecretId | `AKID[0-9A-Za-z]{32,36}` | 配 SecretKey |
| GitHub Token | `gh[pousr]_[A-Za-z0-9]{36}` | 新版 `github_pat_[0-9A-Za-z_]{82}` |
| Slack Token | `xox[baprs]-[0-9A-Za-z-]{10,48}` | `xoxb` 机器人、`xoxp` 用户 |
| Google API Key | `AIza[0-9A-Za-z_-]{35}` | 地图/Firebase 常用 |
| JWT | `eyJ[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}` | 直接塞进 `jwt_tool` 看 claims |
| 私钥 | `-----BEGIN (RSA|OPENSSH|EC|DSA|PGP) PRIVATE KEY-----` | 命中即高危 |
| 数据库连接串 | `(mysql|postgres|postgresql|mongodb|redis|mssql)://[^:\s]+:[^@\s]+@` | 含明文口令 |
| Stripe | `sk_live_[0-9a-zA-Z]{24,}` | `sk_test_` 是测试 |
| SendGrid | `SG\.[A-Za-z0-9_-]{22}\.[A-Za-z0-9_-]{43}` | 可直接发信 |
| npm Token | `//registry\.npmjs\.org/:_authToken=[A-Za-z0-9-]{36}` | `.npmrc` 常见 |

```bash
# 批量扫（源码 + 历史导出的文本），先宽后窄
rg -uu -n --no-heading -e 'AKIA[0-9A-Z]{16}' -e 'LTAI[0-9A-Za-z]{12,20}' \
   -e 'AKID[0-9A-Za-z]{32,36}' -e 'gh[pousr]_[A-Za-z0-9]{36}' \
   -e 'xox[baprs]-[0-9A-Za-z-]{10,48}' -e 'AIza[0-9A-Za-z_-]{35}' . > hits.txt

# 熵过滤：Shannon 熵 >= 4.0 才留
python3 -c "
import math,re,collections
e=lambda s:-sum(v/len(s)*math.log2(v/len(s)) for v in collections.Counter(s).values())
[print(f'{e(t):.2f}\t{t}') for l in open('hits.txt',errors='ignore')
 for t in re.findall(r'[A-Za-z0-9_\-+/=]{16,}',l) if e(t)>=4.0]"

# base64 段落解码后二次扫描（混淆常见手法）
rg -o '[A-Za-z0-9+/]{40,}={0,2}' app.pretty.js | sort -u | while read b; do
  echo "$b" | base64 -d 2>/dev/null | rg -n 'AKIA|LTAI|password|secret' && echo "^^ from $b"
done
```

判据：
- 命中且熵 ≥4.0、长度符合该类型固定长度 -> 进验证。
- 命中但熵 <3.5 或形如 `AKIAIOSFODNN7EXAMPLE` -> 官方示例，直接丢弃。
- 只在 `*.md`/`*test*`/`*example*` 路径出现 -> 文档示例，降级为 info。

## Phase 5: 在线验证

验证是唯一能决定严重级别的一步。原则：**只发最小只读请求**，不做写操作，不遍历数据。

```bash
# AWS：最权威的只读身份确认
export AWS_ACCESS_KEY_ID=AKIA...
export AWS_SECRET_ACCESS_KEY=...
aws sts get-caller-identity                 # 返回 Account/Arn 即有效
aws s3 ls                                   # 顺带看可见桶
# 临时凭据 ASIA 必须额外 export AWS_SESSION_TOKEN=...

# GitHub：看 token 归属与 scope
curl -s -H "Authorization: token ghp_xxx" https://api.github.com/user
curl -s -I -H "Authorization: token ghp_xxx" https://api.github.com/user | grep -i x-oauth-scopes

# Slack
curl -s -X POST -H "Authorization: Bearer xoxb-xxx" https://slack.com/api/auth.test

# 阿里云
aliyun configure set --profile leak --mode AK \
  --access-key-id LTAI... --access-key-secret ... --region cn-hangzhou
aliyun oss ls --profile leak
ossutil ls oss://bucket -e oss-cn-hangzhou.aliyuncs.com -i LTAI... -k ...

# 腾讯云
tccli cvm DescribeRegions --secretId AKID... --secretKey ... --region ap-guangzhou
coscli ls cos://bucket-1250000000 -e cos.ap-guangzhou.myqcloud.com

# Google API Key（以地图接口为例，无效会返回 REQUEST_DENIED）
curl -s "https://maps.googleapis.com/maps/api/geocode/json?address=test&key=AIza..."
```

判据：

| 返回 | 结论 | 报告动作 |
|------|------|----------|
| `sts get-caller-identity` 返回 Arn | 有效凭据 | 记 high/critical，附 Arn 与权限范围 |
| `An error occurred (InvalidClientTokenId)` | 已失效/已轮换 | 记 info，注明"历史泄露，当前不可用" |
| GitHub `/user` 返回 `login` | 有效 | 记录账号与 scope |
| `Bad credentials` / 401 | 失效 | 不写高危 |
| Slack `{"ok":true,"team":"..."}` | 有效 | 记录 workspace |
| `{"ok":false,"error":"invalid_auth"}` | 失效 | 丢弃 |
| 阿里云 `InvalidAccessKeyId` | 失效 | 丢弃 |
| 阿里云 `oss ls` 出桶列表 | 有效且可列举 | 记 high，附桶名 |
| 数据库连接串 TCP 可连且认证通过 | 有效 | 记 critical，注意只读验证 |

## Phase 6: 误报过滤

漏报可怕，误报更毁报告。三类必须剔除：官方示例值、文档占位符、已失效凭据。用 gitleaks 的 allowlist 与 trufflehog 的 verified 双保险。

```toml
# .gitleaks.toml 片段：自定义规则 + 白名单
[extend]
useDefault = true

[[rules]]
id = "corp-internal-token"
regex = '''corp_tok_[A-Za-z0-9]{32}'''
entropy = 4.0

[[allowlists]]
description = "示例与测试文件"
paths = ['''example/.*''', '''.*_test\.go''', '''docs/.*\.md''']
regexes = ['''AKIAIOSFODNN7EXAMPLE''', '''xoxb-000000000000-000000000000''']
```

```bash
# trufflehog：只保留验证通过的（最省事的误报过滤）
trufflehog git file:///repo --only-verified --json | jq -r '.DetectorName + " " + .Raw'
trufflehog filesystem ./unpacked --results=verified --json > verified.jsonl

# 按检测器限定，减少 generic 噪声
trufflehog filesystem . --include-detectors="AWS,Github,Slack,Alibaba" --results=verified

# gitleaks 报告里按规则与路径聚合，找噪声源
jq -r '.[] | .RuleID' leaks.json | sort | uniq -c | sort -rn | head
jq -r '.[] | select(.RuleID=="generic-api-key") | .File' leaks.json | sort | uniq -c | sort -rn | head
```

判据：
- `--only-verified` 后条数从数百降到个位数 -> 剩下的基本都真，优先验证这几条。
- 同一 `RuleID` 占 80% 以上且集中在 `node_modules`/`vendor` -> 加路径白名单后重扫。
- 阈值调到熵 4.5 后仍命中 -> 该值确实随机，重点核查。

## 载荷速查

| 场景 | 命令 | 说明 |
|------|------|------|
| 仓库全历史 | `gitleaks detect --source . --log-opts="--all"` | 默认含历史 |
| 裸目录 | `gitleaks detect --no-git --source .` | 解压包/镜像层 |
| 高置信 | `trufflehog git file://. --only-verified` | 只出验证通过 |
| 镜像/桶 | `trufflehog docker --image app:1.2.3` | 也可 `s3 --bucket` |
| 悬空对象 | `git fsck --lost-found --unreachable` | reset 后残留 |
| 搜删除行 | `git log -p --all -S 'AKIA'` | pickaxe |
| 熵过滤 | `entropy >= 4.0` | 压 generic 噪声 |

## 常见坑与误判

- **base64 混淆**：gitleaks/trufflehog 都不解 base64，`YUtJQVRFU1Q=` 这类完全扫不到；必须先把长 base64 段解开再二次扫描。
- **字符串拼接**：`"AKIA" + suffix`、`f"{prefix}_{token}"` 会让正则失配，要按变量名（`access_key`/`secret`/`token`）反查赋值处。
- **只删了提交但没 gc**：`git fsck --lost-found` 与 `git reflog` 仍能捞回；`git gc --prune=now` 前所有历史都在。
- **`--no-git` 与默认行为搞反**：有 `.git` 时 `gitleaks detect` 扫历史不扫工作区未提交文件，未提交的 `.env` 会漏，需要 `dir`/`--no-git` 再跑一次。
- **报告文件被覆盖**：同一 `--report-path` 多次运行只留最后一次，分面扫描要给不同文件名。
- **验证需要出网**：内网/离线环境 `trufflehog --only-verified` 全返回 unverified，此时只能手工构造验证请求或标 unverified。
- **熵阈值幻觉**：`entropy 4.5` 会漏掉 `AKIA` + 16 位大写（熵约 4.0），压误报不能只靠阈值。
- **`node_modules`/`vendor` 淹没结果**：先 `--exclude` 或 allowlist 路径，否则报告 90% 是依赖包里的测试 key。
- **示例值形态相似**：`AKIAIOSFODNN7EXAMPLE`、`xoxb-0000000000`、`sk_test_...` 都是官方样例，必须按已知示例清单剔除。

## 与其他 Skill 的衔接

- 前置：`information-disclosure-methodology`（找 `.git`/备份/Swagger）、`githacker-git-leak`（`.git` 目录不完整时先恢复仓库）、`js-api-extract`（bundle 里提端点与 key）、`gau-urlfetch`（历史 URL 找旧 bundle）。
- 后续：验证通过的云凭据 -> `cloud-aksk-exploit`、`cloud-iam-audit`、`aws-pentesting`、`aliyun-pentesting`、`tencent-pentesting`；JWT -> `jwt-attack-methodology`；数据库串 -> `database-tactics`。
- 横向：`oss-bucket-exploit`（桶可列举后直接取数据）、`supply-chain-audit`（CI 凭据泄露导致供应链投毒）。

## 参考

- gitleaks 官方仓库与 `.gitleaks.toml` 配置说明（rules/allowlists/entropy）
- trufflehog 文档（`git`/`filesystem`/`docker`/`s3` 子命令与 `--only-verified`/`--results=verified`）
- 各云厂商凭据格式与验证 API：AWS STS、阿里云 RAM/OSS、腾讯云 CAM/COS、GitHub REST、Slack Web API
