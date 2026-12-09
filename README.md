# HACKSEEK

**本机运行的 AI 安全工程工作台**

12,686 个安全技能 · 1,195 条漏洞知识 · 作战人设与作战规程 · 纯黑白界面

Windows 10 / 11 x64 · 一键安装 · 数据全部留在本机

[快速开始](#快速开始) · [常见问题](#常见问题) · [English](#english-quick-start)

---

## 快速开始

> 不需要 Node，不需要命令行基础，不需要手动改配置。

1. 点右上角 **Code → Download ZIP**，解压到英文路径（例如 `D:\HACKSEEK`）
2. 双击 **`一键安装 HACKSEEK.cmd`**
3. 等待脚本完成；DSH 窗口打开后，进入 **设置 → 模型服务**，填入你自己的 API Key

安装脚本会自动完成四件事：

| 步骤 | 说明 |
|---|---|
| 检查底座 | 已安装 DSH Desktop 则跳过；否则从官网 `dshdesktop.com` 下载并安装（约 250 MB） |
| 连接启动器 | 创建 `app` 目录联接，让可视化启动器直接复用官方底座 |
| 部署作战层 | 增量同步技能、索引、作战规程与配置到 `%APPDATA%\dsh-desktop\harness` |
| 启动 | 打开 DSH；之后可随时双击 `HACKSEEK Launcher.exe` |

> 已经装过 DSH Desktop 也能直接用：脚本只做增量同步，不会覆盖你的模型、Key 与会话。

### 系统要求

- Windows 10 / 11 x64
- 约 2 GB 磁盘空间（技能库 + 底座）
- 首次安装需联网下载底座；使用模型需联网

### 首次配置模型

打开 **设置 → 模型服务**，选择服务商并填入 API Key：

- DeepSeek / OpenAI / Anthropic / Gemini 等主流服务商
- 内置 GLM 路由：`glm-4.6`（204k 上下文）与 `glm-4.5-air`（131k）

Key 只写入本机凭据存储，不会进入仓库、日志或会话文件。

---

## 内置能力

| 方向 | 内容 |
|---|---|
| 技能库 | 12,686 个技能，覆盖 Web/API、内网/AD、云与容器、逆向、IoT/工控、CTF、蓝队 |
| 漏洞知识 | 1,195 条，按产品 / 端口 / 报错指纹自动匹配 |
| 作战人设 | 结论先行、证据优先、结论分级（CONFIRMED / LIKELY / UNCONFIRMED） |
| 作战规程 | `AGENTS.md` 每次对话自动注入：检索、计划、执行、复核、复盘 |
| 学习闭环 | 任务结束沉淀 `hs-lesson-*.md`，下次检索直接复用 |
| 界面 | 深色 Obsidian Mono / 浅色 Clear Mono，中英文自动跟随 |
| 稳定性 | 模型请求最多 8 次自动重试，断流容忍 10 分钟，上下文 65% 自动压缩 |

---

## 目录结构

```
HACKSEEK\
├─ 一键安装 HACKSEEK.cmd    一键安装（推荐）
├─ HACKSEEK Launcher.exe    可视化启动器
├─ install\                安装脚本
├─ app\                    DSH Desktop 程序（安装脚本自动创建联接）
├─ data\harness\           作战层与技能库
│  ├─ skills\              12,686 个技能
│  ├─ skills-index.txt     技能索引
│  ├─ local-plugins\       皮肤 + 知识库插件
│  ├─ profiles\desktop\    主题 / 语言 / 模型配置
│  ├─ AGENTS.md            作战规程
│  └─ prompt-custom.json   作战人设
├─ docs\docs.html          HTML 说明文档（中 / EN）
└─ README.md               本文件
```

> 安装后数据会同步到 `%APPDATA%\dsh-desktop\harness`；仓库目录可以移动，但移动后需要重新运行一次一键安装。

---

## 日常使用

- **启动**：双击 `HACKSEEK Launcher.exe`（或再次运行一键安装）
- **停止 / 检查环境 / 打开日志 / 打开说明文档**：启动器右侧按钮
- **升级**：重新下载 ZIP 覆盖，再运行一次一键安装（增量同步）
- **新增技能**：写入 `%APPDATA%\dsh-desktop\harness\skills\`，重启 DSH 生效

---

## 常见问题

**Q：Windows 提示"未知发布者"？**
A：启动器未做代码签名，点「更多信息 → 仍要运行」即可。

**Q：双击后没有窗口？**
A：脚本会等待底座安装，第一次约 1-2 分钟；若仍无窗口，任务管理器结束所有 `DSH Desktop` 进程后重试。

**Q：会覆盖我已有的 Key 和模型设置吗？**
A：不会。同步时跳过 `profiles` 目录，只在你从未配置过 profile 时写入默认配置。

**Q：需要管理员权限吗？**
A：不需要。DSH Desktop 默认按用户安装，目录联接也不需要提权。

**Q：技能没有生效？**
A：技能在启动时载入，新增或修改后重启 DSH；索引可用 `skills-index.txt` 检索。

**Q：如何彻底卸载？**
A：删除本目录；如需清理数据，删除 `%APPDATA%\dsh-desktop\harness\skills` 下新增的技能，并在系统设置中卸载 DSH Desktop。

---

## 隐私与合规

- 仓库与安装脚本**不包含任何 API Key、账号、Cookie 或会话记录**
- 技能、知识、日志、会话全部保存在本机
- 模型请求由你自己的 Key 发起，数据流向取决于你选择的服务商
- **仅用于自有资产与已获授权的安全测试**，请遵守当地法律法规

---

## 鸣谢与许可

- **DSH Desktop**：由 Dataelem 开发，官网 <https://dshdesktop.com>，开源仓库 <https://github.com/dataelement/dsh-desktop>。本项目不包含其安装包，安装时从官方地址获取，与 Dataelem 无隶属关系。
- **HACKSEEK 代码与文档**：[MIT](LICENSE)
- **技能与知识内容**：仅限授权测试使用，详见 [NOTICE.md](NOTICE.md)

---

## English quick start

1. **Code → Download ZIP**, extract to an ASCII path such as `D:\HACKSEEK`
2. Double-click **`一键安装 HACKSEEK.cmd`**
3. When DSH opens, go to **Settings → Models** and paste your API key

The installer detects or downloads the official DSH Desktop base from `dshdesktop.com`, creates an `app` junction for the launcher, then incrementally syncs skills, playbook and config into `%APPDATA%\dsh-desktop\harness`.

Windows 10/11 x64 · no Node required · nothing leaves your machine except model requests · for authorized security testing only.
