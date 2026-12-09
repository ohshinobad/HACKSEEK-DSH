---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-general-skill-library-ops-skill
description: "技能库维护（元技能）｜技能库维护元技能：249 个 skill 的分类分布、frontmatter 与命名规范、新增五步流程、pwsh 批量校验脚本、去重与 references 拆分。当需要新增/修改/校验 SKILL.md、判断分类或排查 skill 未命中时使用此 Skill。"
metadata:
  tags: "技能库维护,元技能,fujiang,aboutsecurity,skills,general,skill-library-ops,skill,md,技能库维护元技能,249,的分类分布,frontmatter,与命名规范,新增五步流程,pwsh,批量校验脚本,去重与,references,拆分"
  category: "fujiang"
---

# 技能库维护（元技能）

技能库不是文档仓库，而是**给 Agent 的检索单元**：能不能被 `skill_search` 命中、命中后是否给出可执行命令，取决于三件事——目录名与 `name` 是否一致、`description` 是否写清触发条件、正文是否包含判据。任何一项缺失，这个 skill 就等于不存在。

## 适用判定

| 信号 | 判定 | 下一步 |
|------|------|------|
| 现有 skill 覆盖不到当前场景 | 需要新增 | 走五步流程 Step 1 缺口分析 |
| 某 skill 内容过时/命令失效 | 需要修订 | 直接改正文，保持结构不变 |
| `skill_search` 搜关键词搜不到已知 skill | 检索元数据有问题 | 查 `description`/`tags`，见常见错误表 |
| 两个 skill 描述高度重叠 | 需要合并或加边界说明 | 去重方法一节 |
| 正文超过 320 行 | 需要拆分 | `references/` 拆分 |
| 校验脚本报 `name 与目录不一致` | 元数据损坏 | 改 `name` 或重命名目录 |

## 库的物理结构

根目录：`%USERPROFILE%\.dsh\fujiang-skills\aboutsecurity\skills`

```text
skills\<category>[\<sub>]\<name>\SKILL.md
示例：
skills\hardware\firmware-analysis\SKILL.md          # 无 sub
skills\code-audit\java\java-audit-pipeline\SKILL.md  # 有 sub
skills\tool\nmap-scan\SKILL.md
```

- 一级目录 = `category`，必须与 frontmatter 的 `category` 完全相同。
- 有子目录的分类：`code-audit`（java/php）、`exploit`（advanced/auth/binary/network-service/web-method）、`postexploit`（product）。
- 每个 skill 一个目录，目录内必须有 `SKILL.md`；长内容放同目录 `references/`。
- 基线快照 273 个 `SKILL.md`（2026-12-03 扩容后），分布如下；有并发新增后用下方分布脚本重算并更新本表：

| 分类 | 数量 | 典型内容 |
|------|------|----------|
| exploit | 86 | Web/漏洞利用（sql-injection、xss、ssrf、文件上传等） |
| tool | 45 | 单工具用法（nmap-scan、ffuf-fuzz、hashcat-crack） |
| cloud | 28 | AWS/Azure/GCP/阿里云/腾讯云/华为云/K8s |
| lateral | 18 | AD 域、Kerberos、NTLM 中继、横向移动 |
| postexploit | 17 | Linux/Windows 后渗透、持久化、容器逃逸 |
| code-audit | 16 | Java/PHP 白盒审计（含 java/、php/ 两个子目录） |
| ctf | 14 | CTF 各方向 |
| ai-security | 9 | Prompt 注入、MCP、Agent 安全 |
| recon | 8 | 资产侦察、JS 提取、被动 OSINT |
| general | 7 | 流程与元技能（本 skill 所在分类） |
| dfir | 6 | 取证与应急响应 |
| evasion | 6 | 免杀与沙箱对抗 |
| mobile | 4 | Android/iOS/小程序 |
| threat-intel | 3 | 情报与 IOC |
| malware | 3 | 恶意样本分析 |
| hardware | 3 | 固件/射频/总线 |
| **合计** | **273** | |

## frontmatter 规范

只有三个顶层字段：`name`、`description`、`metadata`（内含 `tags`、`category`）。`description` 必须写成**单行双引号串**，正文里先写能力与覆盖点，再写"当 … 时使用此 Skill。"。

为什么不用 `|` 块标量：DSH 的 `skill_search` 解析 frontmatter 时不展开块标量，会把描述读成字面量 `|`，该 skill 在检索结果里等于没有描述，命中率显著下降。全库 48 个历史文件已批量改成单行串。

```yaml
---
name: can-bus-attack
description: "车载 CAN 总线渗透：OBD-II 接线与 SocketCAN 配置、candump/cansend 报文捕获与重放、UDS 诊断（0x10/0x27/0x2E/0x31/0x3E）、seed-key 逆向、网关过滤绕过与总线注入。当接触 OBD-II 接口、需要读取或重放 CAN 报文、刷写 ECU、或判断诊断防火墙是否存在时使用此 Skill。"
metadata:
  tags: "canbus,汽车,UDS,OBD-II,socketcan,candump,seed-key,ecu,重放,注入"
  category: "hardware"
---
```

规则：
- 首行必须是 `---`，且第 5-9 行内必须出现第二个 `---` 收尾。
- `name` = 目录名，逐字符相同（kebab-case，全小写）。
- `category` = 一级目录名，不是子目录名（`code-audit/java/xxx` 的 category 是 `code-audit`）。
- `tags` 用英文逗号分隔的字符串（包在双引号里），10 个左右，中英混合，便于检索。
- 文件必须 UTF-8 **无 BOM**；`description` 用双引号包一整行，内部若出现双引号要改单引号，否则 YAML 直接解析失败。
- 总长 60-140 字，超过会被截断展示，过短则检索命中率低。

## 命名规范

| 模式 | 适用 | 已有例子 |
|------|------|----------|
| `<服务>-pentesting` | 单一协议/端口的测试方法 | `ssh-pentesting`、`redis-pentesting`、`snmp-pentesting` |
| `<对象>-attack` | 具体攻击手法 | `redis-attack`、`kafka-attack`、`exchange-attack` |
| `<漏洞>-methodology` | 漏洞类方法论 | `sql-injection-methodology`、`xss-methodology`、`ssrf-methodology` |
| `<平台>-tactics` | 平台/产品的战术合集 | `argocd-tactics`、`harbor-tactics`、`terraform-tactics` |
| `<工具>-<动作>` | tool 分类的单工具 | `nmap-scan`、`ffuf-fuzz`、`hashcat-crack`、`gau-urlfetch` |
| `<对象>-enum` | 枚举 | `adinfo-enum`、`bloodhound-enum` |
| `ctf-<方向>` | CTF | `ctf-pwn`、`ctf-crypto`、`ctf-forensics` |
| `<对象>-evasion` / `<对象>-bypass` | 规避与绕过 | `log-evasion`、`waf-bypass-methodology` |

硬规则：全小写 kebab-case，2-4 段，不用下划线/空格/大写/中文，不与已有 249 个名字重复（含别名近似），动词优先（`detect-`/`scan-`/`exploit-`）或对象优先（`redis-`/`k8s-`）但同一分类内保持一致。

## 新增流程（5 步）

```text
1 缺口分析  -> 2 定位分类 -> 3 写 SKILL.md -> 4 校验脚本 -> 5 检索验证
        ^                                                        |
        +------------------ 未通过则回到 3 <----------------------+
```

Step 1 缺口分析：先用 `skill_search` 搜 2-3 个关键词，确认没有现成 skill 覆盖。若已有一个覆盖 70%，优先**补该 skill**而不是新建，避免同类分裂。

Step 2 定位分类：按"读者在什么场景会想起它"归类。工具用法进 `tool`，攻击链进 `exploit`，云厂商进 `cloud`，流程/元技能进 `general`。错分类会导致检索路径断裂。

Step 3 写 SKILL.md：套 `_TEMPLATE.md`，正文 180-320 行，至少 2 个表格、4 个代码块、1 个 text 围栏决策树，必须写判据、常见坑、衔接。

Step 4 校验脚本：跑下面的 pwsh 脚本，零输出才算通过。

Step 5 检索验证：`skill_search` 用 3 个不同关键词各搜一次，确认能命中且排在前 5；再 `skill_read` 确认渲染正常。

```powershell
# 校验单个文件或整库；零输出 = 全部通过
$root = '%USERPROFILE%\.dsh\fujiang-skills\aboutsecurity\skills'
$bt   = ([string][char]96) * 3   # 三个反引号，避免在代码块里写出围栏
$bad  = @()
foreach ($f in Get-ChildItem $root -Recurse -Filter SKILL.md) {
    $rel = $f.FullName.Substring($root.Length + 1)
    $seg = $rel -split '\\'
    $dir = $seg[-2]; $cat = $seg[0]
    $raw = Get-Content -LiteralPath $f.FullName -Raw -Encoding UTF8
    $ln  = $raw -split "`r?`n"
    $name = [regex]::Match($raw, '(?m)^name:\s*(\S+)').Groups[1].Value
    $ctg  = [regex]::Match($raw, '(?m)^\s+category:\s*"?([a-z\-]+)"?').Groups[1].Value
    $bom  = (([System.IO.File]::ReadAllBytes($f.FullName))[0..2] -join ',') -eq '239,187,191'
    if ($ln[0].Trim() -ne '---')            { $bad += "$rel : 首行不是 ---" }
    if ($name -ne $dir)                     { $bad += "$rel : name=$name 与目录 $dir 不一致" }
    if ($ctg  -ne $cat)                     { $bad += "$rel : category=$ctg 与一级目录 $cat 不一致" }
    if ($ln.Count -lt 120)                  { $bad += "$rel : 行数 $($ln.Count) < 120" }
    if ($bom)                               { $bad += "$rel : 含 UTF-8 BOM" }
    if (($ln | Where-Object { $_ -match '^\|--' }).Count -lt 2) { $bad += "$rel : 表格不足 2 个" }
    if (($ln | Where-Object { $_ -match "^$bt" }).Count -lt 8)  { $bad += "$rel : 代码块不足 4 个" }
    if (-not ($ln -match "^$bt" + 'text'))  { $bad += "$rel : 缺少 text 决策树块" }
}
if ($bad) { $bad } else { "OK: $((Get-ChildItem $root -Recurse -Filter SKILL.md).Count) 个 skill 全部通过" }
```

```powershell
# 分类分布重算（用于更新本文件的分布表）
$root = '%USERPROFILE%\.dsh\fujiang-skills\aboutsecurity\skills'
Get-ChildItem $root -Directory | ForEach-Object {
    [pscustomobject]@{
        Category = $_.Name
        Count    = (Get-ChildItem $_.FullName -Recurse -Filter SKILL.md).Count
    }
} | Sort-Object Count -Descending | Format-Table -AutoSize
```

判据：
- 脚本零输出且打印 `OK: 249 个 skill 全部通过` -> 通过，可提交。
- 报 `name=xxx 与目录 yyy 不一致` -> 改 frontmatter 或改目录名，二者必须统一（推荐改目录名，避免影响已有引用）。
- 报 `含 UTF-8 BOM` -> 用 `Set-Content -Encoding utf8NoBOM`（PS7）或 `[System.IO.File]::WriteAllText($p,$s,(New-Object System.Text.UTF8Encoding $false))` 重写。

## 去重方法

1. `skill_search` 依次搜：核心名词（`redis`）、动作（`scan`）、场景（`未授权`），看返回前 8 条。
2. 打开候选的 `description` 与 `tags`，与本 skill 做交集：**tags 重合 ≥5 个或 description 前 30 字语义相同**即视为重叠。
3. 重叠时三选一：并入已有 skill 的章节、拆成"方法论 + 工具"两个 skill、或在两者正文互相写"边界：本 skill 只做 X，Y 见 Z"。
4. 全库范围核对 tags 冲突：

```bash
cd /c/Users/<you>/.dsh/fujiang-skills/aboutsecurity/skills
grep -rh '^  tags:' --include=SKILL.md . | sort | uniq -c | sort -rn | head -20
grep -rl 'jwt' --include=SKILL.md . | xargs -I{} dirname {} | sort -u
```

判据：
- 搜 3 个关键词都只命中你的新 skill -> 无重复，通过。
- 命中已有 skill 且其正文已含同样命令 -> 合并，不新建。
- 两者都是"方法论"但一个偏 Web 一个偏云 -> 保留两个，各写边界。

## references/ 拆分

正文超 320 行或某章节命令超过 40 行时，拆到 `references/<topic>.md`，正文只留入口与判据。

```text
tool\nmap-scan\
├─ SKILL.md                 # 主文档，保留决策树 + 判据 + 常见坑
└─ references\
   ├─ nse-scripts.md        # NSE 脚本分类与常用脚本清单
   └─ timing-templates.md   # -T0..-T5 与 --min-rate 对照
```

正文写法：

```markdown
## 深入参考

- NSE 脚本完整清单与参数 → [references/nse-scripts.md](references/nse-scripts.md)
- 时序模板与限速对照 → [references/timing-templates.md](references/timing-templates.md)
```

规则：`references/` 内文件不写 frontmatter（不是 skill）；正文必须给出相对链接，否则 Agent 不会去读；拆分后正文仍要 ≥180 行，不能把判据也搬走。

## 常见错误

| 现象 | 原因 | 修复 |
|------|------|------|
| `skill_search` 完全搜不到 | `description` 缺触发条件，或 `name` 与目录不一致 | 补"当 … 时使用"，统一 name |
| YAML 解析失败 / 整个 skill 不加载 | 文件带 BOM，或 `description` 跨行写成 `|` 块标量 | 去 BOM，改成单行双引号串 |
| 分类统计对不上 | `category` 写成子目录名（如 `java`） | 改为一级目录名 `code-audit` |
| 检索命中率低 | `tags` 只有中文或只有 3 个 | 补到 10 个左右，中英混合 |
| 目录在但 skill 不在 | 只有目录没有 `SKILL.md` | 补文件或删空目录 |
| 内容被截断展示 | 正文超 320 行 | 拆 `references/` |
| 命令被复制后报错 | 写了伪代码/占位符 | 换成真实 flag，本地跑一遍 |
| 校验脚本报行数不足 | 中文标点+空行少 | 补判据与常见坑，不要靠堆空行 |
| Windows 下脚本乱码 | PS 5.1 默认按 GBK 读 UTF-8 | 显式 `-Encoding UTF8` 或 `[System.IO.File]::ReadAllLines` |
| 两个 skill 抢同一关键词 | 命名/描述重叠 | 加边界说明或合并 |

## 决策树

```text
想加内容
├─ 已有 skill 覆盖 ≥70%
│   ├─ 是 -> 补该 skill（加章节 + 加判据 + 更新 tags）
│   └─ 否 -> 新建
├─ 新建
│   ├─ 是工具用法 -> category=tool，命名 <工具>-<动作>
│   ├─ 是攻击链 -> category=exploit
│   ├─ 是云厂商/容器 -> category=cloud
│   ├─ 是流程/元技能 -> category=general
│   └─ 是硬件/射频/总线 -> category=hardware
├─ 写完
│   ├─ 行数 180-320 且表格≥2 代码块≥4 有决策树 -> 跑校验脚本
│   ├─ 超 320 行 -> 拆 references/ 后重跑
│   └─ 校验报错 -> 按错误表修，直到零输出
└─ 收尾
    ├─ skill_search 三关键词命中 -> 提交
    └─ 未命中 -> 改 description 首行关键词，再搜
```

## 载荷速查

| 目标 | 命令 | 说明 |
|------|------|------|
| 查数量 | `Get-ChildItem $root -Recurse -Filter SKILL.md \| Measure-Object` | 应为 249 |
| 查分类 | `Get-ChildItem $root -Directory` | 一级目录名 |
| 查重名 | `Get-ChildItem $root -Recurse -Filter SKILL.md \| % { $_.Directory.Name }` | 输出全部 name |
| 查 tags 冲突 | `grep -rh '^  tags:' --include=SKILL.md .` | 找重复关键词 |
| 去 BOM | `Set-Content -Encoding utf8NoBOM` | PS7；PS5 用 UTF8Encoding($false) |
| 搜 skill | `skill_search` 传关键词 | 新增后必做 |

## 常见坑与误判

- **PS 5.1 读 UTF-8 乱码**：`Get-Content` 默认按系统代码页解码，中文全文变乱码且行数会算错；一律加 `-Encoding UTF8` 或用 `[System.IO.File]::ReadAllLines`。
- **BOM 最难发现**：编辑器另存为 UTF-8 with BOM 后，YAML 首行变成 `\uFEFF---`，解析器直接失败；用字节前三位 `EF BB BF` 判定。
- **目录名与 name 不一致不报错**：多数工具按目录名注册，`name` 只用于展示，不一致时检索与统计会悄悄错位。
- **分类写子目录名**：`code-audit/java/xxx` 的 category 必须写 `code-audit`，写 `java` 会让分布统计多出一个假分类。
- **行数统计口径不同**：LF/CRLF 混用、尾随空行都会让 `wc -l` 与编辑器显示差 1-2 行，校验用 `ReadAllLines().Count`。
- **description 太长被截断**：超过 140 字后检索展示被截，触发条件那半句被切掉，等于没写。
- **代码块里嵌套三反引号**：正文出现四反引号或未闭合围栏会让后续内容全变代码块，校验脚本的 fence 计数是偶数才算平衡。
- **references 不写链接**：文件放进 `references/` 但正文没相对链接，Agent 永远不会读，等同于没拆。
- **改了目录名没更新引用**：其他 skill 正文里的"后续：xxx"会指向不存在的名字，改名前先 `grep -r` 全库。
- **新增后不重算分布表**：本文件的 249 与分类表会过期，每次新增后跑一次分布脚本并更新表格。

## 与其他 Skill 的衔接

- 前置：`skill_search`（先搜再写）、`judge-pentest`（判断某分类是否已有覆盖）、`efficiency-rules`（避免重复造同类 skill）。
- 后续：`report-generate`（把维护记录写进交付说明）、`local-resources`（字典/Payload 库的路径约定与本库一致）。
- 横向：`red-team-assessment`（作业流程编排会引用本库 skill 名，改名需同步）。

## 参考

- 本库根目录 `_TEMPLATE.md`（结构模板）与 `_RULES.md`（硬性规范）
- DSH 技能加载机制：`skill_search` / `skill_read` / `skill` 三个工具的分工
- YAML 1.2 单行双引号串转义规则与 UTF-8 BOM 对解析器的影响
