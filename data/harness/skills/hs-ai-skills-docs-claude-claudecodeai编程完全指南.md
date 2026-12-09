---
disable-model-invocation: true
name: hs-ai-skills-docs-claude-claudecodeai编程完全指南
description: "Claude Code AI编程完全指南｜# Claude Code AI编程完全指南"
metadata:
  tags: "claude,code,ai编程完全指南,ai-skills,docs,claudecodeai编程完全指南,md"
  category: "ai-skills"
---

# Claude Code AI编程完全指南

> 可以把 Claude Code 当成一个能在终端里读仓库、跑命令、接 MCP 的协作方。它的强项是完成任务级改动，而不只是回答简单问题。

## 如何开始

按目录从前往后读最省事：前三章把工具装起来，并跑通一个真实小项目；中间几章讲工作流、记忆文件（CLAUDE.md）、对话方式和日常开发场景；再往后是扩展（Skills / Hooks / MCP）、多实例协作和完整产品演练；最后一章把这些用法收束成可以长期迭代的习惯。不必一次读完。读完一章就动手做一章，有空再接着读，印象反而更深。

### 一、Claude Code 改变了编程工作流

最近三年，AI 编程工具经历了几次明显变化：从代码补全，到 IDE 内的对话式修改，再到能在终端里读仓库、改文件、跑命令的 Agent 工具。Claude Code 属于第三类。

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {
  'background': '#F9F9FB',        // 极浅灰白底色
  'secondaryColor': '#FFCDD2',    // 浅红色
  'tertiaryColor': '#C8E6C9',     // 浅绿色
  'primaryColor': '#BBDEFB',      // 浅蓝色
  'primaryTextColor': '#1E1E2F',  // 深灰文字
  'primaryBorderColor': '#90A4AE', // 中性灰边框
  'lineColor': '#78909C',         // 柔和连线色
  'fillType0': '#FFCDD2',         // 浅红填充
  'fillType1': '#C8E6C9',         // 浅绿填充
  'fillType2': '#BBDEFB'          // 浅蓝填充
}}}%%
timeline
    title AI编程工具演进
    section 2023
        GitHub Copilot : 代码补全<br>实习生级别
    section 2023-2024
        Cursor : 对话式编程<br>结对伙伴
    section 2025
        Claude Code : 终端Agent<br>任务级协作
```

2023 年的 Copilot 主要解决代码补全问题：你写上半句，它补下半句。2024 年的 Cursor 把自然语言对话带进 IDE，适合围绕当前代码做修改。Claude Code 的不同点在于它运行在终端里，可以把读代码、改文件、跑测试和提交变更串起来，更适合任务级协作。

#### 角色的转变

```mermaid
%%{init: {'flowchart': {'nodeSpacing': 50, 'rankSpacing': 50, 'padding': 20}}}%%
graph LR
%% ===== 时间线主线 =====
P(["2023以前<br/>传统模式"]) --> Q(["2023-2024<br/>Copilot模式"]) --> R(["2025+<br/>Agent模式"]) --> S(["2026+<br/>Agentic模式"])

%% ===== 核心能力纵向显示 =====
P1("手写代码<br/>实现功能<br/>角色：执行者")
Q1("L1 AI Copilot<br/>辅助编码<br/>角色：增强执行")
R1("L2 AI Agent<br/>指导AI<br/>角色：指挥者")
S1("L3 Agentic AI<br/>驱动AI<br/>角色：决策者")

P --> P1
Q --> Q1
R --> R1
S --> S1

%% ===== 主节点样式 =====
style P fill:#666666,stroke:#282A2D,color:#ffffff,stroke-width:2px,rx:12,ry:12
style Q fill:#FF6600,stroke:#c94c4c,color:#ffffff,stroke-width:2px,rx:12,ry:12
style R fill:#6a5acd,stroke:#1D4ED8,color:#ffffff,stroke-width:2px,rx:12,ry:12
style S fill:#11908A,stroke:#15803D,color:#ffffff,stroke-width:2px,rx:12,ry:12

%% ===== 子节点样式 =====
style P1 fill:#E6E8EB,stroke:#90959D,color:#15181E,rx:10,ry:10
style Q1 fill:#FDE2DF,stroke:#F59E0B,color:#78350F,rx:10,ry:10
style R1 fill:#F2E7FA,stroke:#7C04AB,color:#1E3A8A,rx:10,ry:10
style S1 fill:#C2F8F1,stroke:#23B659,color:#14532D,rx:10,ry:10
```

核心转变是：你从代码执行者，逐渐变成需求定义者和最终决策者。

#### Claude Code vs Cursor：本质差异

![ClaudeCode与Cursor对比](https://pica.zhimg.com/100/v2-c5a16217a3035db80c2c45110f5ee468.jpg)

| 维度 | IDE Agent | 终端Agent |
|------|----------|----------|
| 运行环境 | 编辑器内嵌，依赖IDE框架 | 终端原生，直接操作系统 |
| 自主程度 | 多数操作需要用户确认 | 可在授权范围内连续执行 |
| 系统集成 | 通过插件桥接git/CLI | 直接操作git、shell、MCP |
| 记忆系统 | 隐式项目索引 | 显式CLAUDE.md记忆文件 |
| 并行能力 | 主要单实例工作 | 原生支持多实例并行 |

Boris Cherny，Claude Code 的创建者，公开分享过自己大量依赖 Claude Code 完成日常编码。我的经验也类似：需求越清楚、验证方式越明确，任务越适合交给它做。

#### 从写代码到构建产品

Claude Code 解决的不只是代码补全效率问题，而是把读代码、改文件、跑命令、验证结果串成一个完整的开发循环。

```mermaid
%%{init: {'theme': 'base', 'themeVariables': { 'background': '#f0fdf4', 'secondaryColor': '#dcfce7', 'tertiaryColor': '#bbf7d0', 'primaryColor': '#e8f5e8', 'primaryTextColor': '#1b5e20', 'primaryBorderColor': '#4caf50', 'lineColor': '#66bb6a', 'fillType0': '#fff9c4', 'fillType1': '#e1bee7', 'fillType2': '#ffccbc' }}}%%
flowchart TD
    A[想法] --> B{选择工具}
    B -->|传统方式| C[手动编码<br>耗时数天/周]
    B -->|Claude Code| D[AI构建<br>几小时完成]
    
    C --> E[实现细节]
    D --> F[需求决策]
    
    E --> G[调试测试]
    F --> H[验证迭代]
    
    G --> I[部署上线]
    H --> I

    %% 为各个节点增加独立的底色
    style A fill:#fff59d,stroke:#fbc02d,stroke-width:2px,color:#3e2723
    style B fill:#d1c4e9,stroke:#7e57c2,stroke-width:2px,color:#1a237e
    style C fill:#ffcdd2,stroke:#e57373,stroke-width:2px,color:#b71c1c
    style D fill:#c8e6c9,stroke:#4caf50,stroke-width:2px,color:#1b5e20
    style E fill:#ffe0b2,stroke:#ff9800,stroke-width:2px,color:#e65100
    style F fill:#b3e5fc,stroke:#29b6f6,stroke-width:2px,color:#01579b
    style G fill:#f8bbd0,stroke:#ec407a,stroke-width:2px,color:#880e4f
    style H fill:#b2dfdb,stroke:#26a69a,stroke-width:2px,color:#004d40
    style I fill:#ffcc80,stroke:#ffa726,stroke-width:2px,color:#3e2723
```

传统方式容易让你陷在实现细节里；Claude Code 则把一部分实现工作交给工具，让你把注意力放在需求和决策上。

#### 目标读者

- **工程师，想提高开发效率。** 你已经熟悉代码和架构，但每天仍有大量时间花在样板代码、调试、写测试、处理 CI/CD 上。Claude Code 能分担这些工作，让你把更多精力放在架构决策和产品思考上。

- **产品经理，想自己做 MVP。** 你有产品直觉和用户洞察，也理解需求，但受限于开发资源。Claude Code 可以帮你在一个周末做出能跑的原型，不用一直等排期。

- **创业者，想更快验证想法。** 你想验证商业想法，但不想在技术上花太多时间。Claude Code 可以帮你更快做出网站、App、后端 API 等原型。

> 不管你属于哪一类，只要愿意动手尝试，就可以从安装和第一个小项目开始。没用过 AI 编程工具也没关系。
#### Claude诞生

Claude Code 在 2025 年 2 月公开发布研究预览版，5 月正式 GA。它的采用速度很快；具体收入、客户规模和提效数据，应以 Anthropic 官方最新披露为准。

企业和开发者社区都在快速试用这类工具。对个人开发者来说，更重要的是先跑通一个真实任务，再根据自己的项目复杂度评估它到底能节省多少时间。

Claude Code 可用模型会随产品更新变化。一般可以按下面的思路理解；实际名称以 `/model` 中显示的当前列表为准：

```mermaid
%%{init: {'theme': 'base', 'themeVariables': { 'background': '#fff3e0', 'secondaryColor': '#ffe0b2', 'tertiaryColor': '#ffcc80', 'primaryColor': '#fff8e1', 'primaryTextColor': '#bf360c', 'primaryBorderColor': '#ff9800', 'lineColor': '#ffb74d', 'fillType0': '#ffe0f7', 'fillType1': '#e1f5fe', 'fillType2': '#e8f5e9' }}}%%
graph LR
    A[Opus<br>推理能力强] --> A1[处理复杂任务<br>与架构决策]
    B[Sonnet<br>日常编码主力] --> B1[功能开发<br>调试与重构]
    C[Haiku<br>响应速度快] --> C1[适合简单查询<br>与轻量任务]
    
    D([Claude 模型选择<br>以当前 /model 为准]) --> A
    D --> B
    D --> C

    style A fill:#c5cae9,stroke:#3f51b5,stroke-width:2px,color:#1a237e
    style A1 fill:#e8eaf6,stroke:#5c6bc0,stroke-width:2px,color:#1a237e
    style B fill:#f8bbd0,stroke:#e91e63,stroke-width:2px,color:#880e4f
    style B1 fill:#fce4ec,stroke:#f06292,stroke-width:2px,color:#880e4f
    style C fill:#b2dfdb,stroke:#009688,stroke-width:2px,color:#004d40
    style C1 fill:#e0f2f1,stroke:#26a69a,stroke-width:2px,color:#004d40
    style D fill:#ffccbc,stroke:#ff7043,stroke-width:3px,color:#bf360c
```

> Agent 式编程正在从尝鲜工具变成日常开发工作流的一部分。


### 02 10分钟完成安装

安装不复杂。这一章讲清楚安装方式、使用环境选择，以及第一次对话。

#### 安装方式

```mermaid
%%{init: {'theme': 'base', 'themeVariables': { 'background': '#faf5ff', 'secondaryColor': '#f3e8ff', 'tertiaryColor': '#ede9fe', 'primaryColor': '#f3e5f5', 'primaryTextColor': '#4a148c', 'primaryBorderColor': '#9c27b0', 'lineColor': '#ab47bc', 'fillType0': '#fce4ec', 'fillType1': '#f8bbd9', 'fillType2': '#f48fb1' }}}%%
flowchart TD
    A[选择安装方式] --> B{操作系统}
    B -->|macOS/Linux| C["Native Install<br>curl -fsSL https://claude.ai/install.sh | bash"]
    B -->|macOS| D["Homebrew<br>brew install --cask claude-code"]
    B -->|Windows| E["WinGet<br>winget install Anthropic.ClaudeCode"]
    
    C --> F["推荐：一行命令搞定"]
    D --> G[适合brew用户]
    E --> H[Windows首选]
    
    style C fill:#e8f5e8
    style F fill:#c8e6c9
```

#### macOS/Linux安装

打开终端运行：

```bash
curl -fsSL https://claude.ai/install.sh | bash
```

脚本会自动检测系统、下载二进制文件，并添加到 PATH。装完后输入 `claude` 就能启动。

#### Windows安装

Windows 可以用 WinGet 安装。Git for Windows 不是启动 Claude Code 的必需项，但建议安装，后续让 Claude 使用 git 和 bash 命令会更方便：

1. 安装Git：从git-scm.com下载或`winget install Git.Git`
2. 安装Claude Code：`winget install Anthropic.ClaudeCode`
3. 验证：重新打开终端，输入`claude --version`

> 注意：Windows 用户优先用 PowerShell、Git Bash 或 WSL；如果遇到 shell 兼容问题，先换到这些环境里验证。
#### 使用环境选择

```mermaid
%%{init: {'theme': 'base', 'themeVariables': { 'background': '#f0fdfa', 'secondaryColor': '#ccfbf1', 'tertiaryColor': '#99f6e4', 'primaryColor': '#e0f2f1', 'primaryTextColor': '#004d40', 'primaryBorderColor': '#00695c', 'lineColor': '#00897b', 'fillType0': '#b2dfdb', 'fillType1': '#80cbc4', 'fillType2': '#4db6ac' }}}%%
flowchart LR
    A[使用环境] --> B{开发习惯}
    B -->|习惯终端| C[终端CLI<br>最原生完整]
    B -->|VS Code用户| D[VS Code扩展<br>侧边栏集成]
    B -->|不熟悉终端| E[Desktop App<br>图形界面]
    B -->|临时试用| F[Web版<br>无需安装]
    B -->|JetBrains用户| G[JetBrains插件<br>IDE集成]
    
    style C fill:#e8f5e8
    style D fill:#e3f2fd
    style E fill:#fff3e0
```

> 建议：这本书后续所有演示都基于终端CLI。终端是Claude Code的完全体，其他环境都是它的简化版。

#### 订阅方案

```mermaid
%%{init: {'theme': 'base', 'themeVariables': { 'background': '#fdf2f8', 'secondaryColor': '#fce7f3', 'tertiaryColor': '#fbcfe8', 'primaryColor': '#fce4ec', 'primaryTextColor': '#880e4f', 'primaryBorderColor': '#e91e63', 'lineColor': '#f06292', 'fillType0': '#f8bbd9', 'fillType1': '#f48fb1', 'fillType2': '#f06292' }}}%%
graph TD
    A[选择方案] --> B{使用频率}
    B -->|<2小时/天| C[Pro $20/月<br>基础用量]
    B -->|2-8小时/天| D[Max 5x $100/月<br>5倍用量]
    B -->|>8小时/天| E[Max 20x $200/月<br>20倍用量]
    
    C --> F[个人开发者/学习者]
    D --> G[重度用户/全职AI编程]
    E --> H[团队用户/商业项目]
    
    style C fill:#e3f2fd
    style D fill:#f3e5f5
    style E fill:#e8f5e8
```

> **订阅**：不确定选哪档时，先 Pro 试用几天，用量上来再考虑 Max。
企业用户还可以通过Anthropic API按token计费，适合有自定义集成或合规要求的团队。v2.1.88新增了
claude auth login --console 命令，可以直接用Anthropic Console账号登录（走API计费），不需要再单独
配置API密钥。但对本书读者来说，直接订阅是最简单的开始方式。

#### 第一次对话

装好登录后，来第一次对话：

```mermaid
%%{init: {'theme': 'base', 'themeVariables': { 'background': '#f7fee7', 'secondaryColor': '#ecfccb', 'tertiaryColor': '#d9f99d', 'primaryColor': '#f1f8e9', 'primaryTextColor': '#1b5e20', 'primaryBorderColor': '#4caf50', 'lineColor': '#66bb6a', 'fillType0': '#c8e6c9', 'fillType1': '#a5d6a7', 'fillType2': '#81c784' }}}%%
sequenceDiagram
    participant U as 你
    participant T as 终端
    participant C as Claude Code
    participant B as 浏览器
    
    U->>T: mkdir test-project && cd test-project
    U->>T: claude
    T->>C: 启动Claude Code
    C->>B: 打开登录页面
    B->>U: 显示登录界面
    U->>B: 输入账号密码
    B->>C: 验证登录
    C->>T: 显示就绪界面
    U->>C: 创建HTML页面显示Hello Claude Code
    C->>T: 创建index.html文件
    T->>U: 显示创建结果
    U->>T: open index.html
    T->>B: 在浏览器中打开页面
    B->>U: 显示Hello Claude Code
```

**测试命令：**
```bash
# 创建测试项目
mkdir ~/my-first-project && cd ~/my-first-project

# 启动Claude Code
claude

# 在Claude Code中输入：
创建一个简单的HTML页面，显示"Hello, Claude Code!"，用好看的CSS样式。

# 查看结果
open index.html  # macOS
```

如果看到一个带样式的"Hello, Claude Code!"页面，恭喜，一切正常。

看起来简单，但注意它的意义：一句自然语言，AI完成了「理解需求 → 创建文件 → 编写代码」的完整循环。后面所有进阶操作都是在这个基础上展开的。

###### 确认一切正常

跑一遍这个清单：

| 检查项 | 命令/操作 | 预期结果 |
|--------|-----------|----------|
| CLI 可用 | `claude --version` | 显示版本号 |
| 账号已登录 | `claude` 启动后不再要求登录 | 直接进入对话界面 |
| 能创建文件 | 让 Claude Code 创建一个测试文件 | 文件出现在当前目录 |
| 能读取项目 | 在已有项目目录启动，问「这个项目是做什么的」 | Claude Code 能正确描述项目 |
| 能运行命令 | 让它运行 `ls` 或 `git status` | 返回命令输出结果 |
这些都通过后，就可以进入真实项目了。

###### 遇到问题了？

**连不上、登录不了**

Claude Code 需要访问 Anthropic 的 API 服务器。如果当前网络环境连不上，可以配置代理：

```bash
# 设置 HTTP 代理（替换为你的代理地址和端口）
export HTTPS_PROXY=http://127.0.0.1:7890
export HTTP_PROXY=http://127.0.0.1:7890
```
建议把这两行加到你的 shell 配置文件（`~/.zshrc` 或 `~/.bashrc`）中，这样每次打开终端都会自动生效。

**安装时报Permission denied**


macOS / Linux 用户遇到权限错误时，不建议直接用 `sudo`。可以先这样处理：

```
# 确保本地bin目录存在且有写权限
mkdir -p ~/.local/bin
# 重新运行安装脚本
curl -fsSL https://claude.ai/install.sh | bash
```
如果问题仍然存在，检查你的 PATH 中是否包含 `~/.local/bin`。

**怎么升级**

Claude Code 会提醒你有新版本。Native Install 用户可以用内置更新命令：

```bash
# Native Install 用户
claude update
```

```bash
# Homebrew 用户
brew upgrade --cask claude-code
```

```bash
# WinGet 用户
winget upgrade Anthropic.ClaudeCode
```

Claude Code 迭代很快，新版本往往不只是修 bug，也会调整功能和交互。建议定期更新。

**装 VS Code 扩展**

如果想在 VS Code 里使用 Claude Code：

1. 打开VS Code的扩展市场（Cmd+Shift+X 或 Ctrl+Shift+X）
2. 搜索「Claude Code」
3. 安装Anthropic官方的扩展
4. 安装后在侧边栏会出现Claude Code的图标，点击即可开始对话

VS Code 扩展底层使用同一套登录状态，通常不需要单独配置账号。

**装Desktop App**

不习惯终端的用户可以用桌面应用。去 [claude.ai/download](https://claude.ai/download) 下载安装包，双击装好就行。

> **建议**：本书后续演示以 CLI 为主。CLI 能跑通，后面排查扩展、插件和项目权限问题会更容易。

安装、登录和第一次对话都跑通后，下一章就可以开始做一个真实项目。


### 03 你的第一个项目

下面从零做一个真实的 CLI 小工具：做完这一遍，你会对「对话式改代码」有直观感受。

###### 做个什么

做一个每日 AI 新闻聚合器，一个 CLI 小工具。功能很简单：

```
从几个RSS源（TechCrunch AI、The Verge AI、Hacker News等）抓取最新文章
用AI总结每篇文章的要点
输出一份格式整齐的Markdown日报
```
为什么选这个？它足够小，一个下午能做完；也足够完整，涉及网络请求、数据处理、AI 调用和文件输出。做完这个项目，你会对 Claude Code 的基本工作方式有一个完整印象。

```
先转换一下心态：从现在开始，你负责说清楚要什么，Claude 负责尝试实现。哪怕你是资深程序员，也建议先按这个方式完整走一遍。
```
###### 第一步：告诉Claude你要什么 Describe What You Want

打开终端，进一个空文件夹，启动Claude Code：

```
mkdir ai-news-digest && cd ai-news-digest
claude
```
然后，用自然语言告诉Claude你想要什么：


```text
# 你在 Claude Code 中输入的 prompt：
帮我做一个 AI 新闻聚合 CLI 工具。需求如下：

1. 从以下 RSS 源抓取最近 24 小时的文章：
   - TechCrunch AI (https://techcrunch.com/category/artificial-intelligence/feed/)
   - The Verge AI (https://www.theverge.com/rss/ai-artificial-intelligence/index.xml)
   - Hacker News 前 30 条 (https://hnrss.org/newest?q=AI&count=30)
2. 对每篇文章提取标题、链接、发布时间、来源
3. 按时间倒序排列，输出一份 Markdown 格式的日报到 output/ 目录
4. 用 TypeScript 写，用 tsx 直接运行

先别急着写代码，给我一个实现方案。
```
注意最后那句「先别急着写代码，给我一个实现方案」：这是在强制它先出方案再动手，往往能少返工。

**小结：** 需求越具体，输出越稳——说清楚最终产物（例如 Markdown 日报长什么样）、技术栈（TypeScript + tsx）和数据源（给出 URL），比笼统说「抓几个 RSS」有用得多。
###### 第二步：看它怎么想的 Review the Plan

Claude 收到需求后，不会直接开写，而是先给你一个实现方案。大概会像这样：


```text
我来帮你做这个 AI 新闻聚合工具。先说一下方案：

项目结构：
ai-news-digest/
├── src/
│   ├── index.ts       # 入口文件
│   ├── fetcher.ts     # RSS 抓取逻辑
│   ├── formatter.ts   # Markdown 格式化
│   └── types.ts       # 类型定义
├── output/            # 日报输出目录
├── package.json
└── tsconfig.json

技术方案：
- RSS 解析用 rss-parser 库
- HTTP 请求用 node 内置的 fetch
- 日期处理用 date-fns
- 用 tsx 直接运行 TypeScript，不需要编译步骤

实现流程：
1. 并行抓取三个 RSS 源
2. 统一格式、过滤 24 小时内文章
3. 按时间排序
4. 生成 Markdown 格式日报
5. 写入 output/YYYY-MM-DD.md

需要我开始实现吗？
```
这时候你要做的是审查方案。觉得可以就确认；想调整，就直接补充要求。例如：

```text
# 你的反馈：
方案没问题。补充两点：

1. 日报里每篇文章除了标题和链接，加一句话摘要（从文章 description 里截取前 100 字）
2. 日报开头加一个统计：共收录 X 篇，来自 Y 个源
```

这个来回就是对话式编程的核心：Claude 出方案，你补充细节，Claude 再修正。很多时候，不需要一开始就画完整流程图或写长文档，先把要求说清楚就够了。

###### 第三步：看它干活 Watch Claude Work

确认方案后，Claude 开始执行。终端里会看到一系列操作：


1. **初始化项目**
   Claude 会运行 `npm init -y`，然后安装依赖包。你会看到它请求运行命令的权限提示：

   ```
   Claude wants to run: npm init -y
   Allow? (y/n)
   ```

   按 `y` 允许。后面它还会请求安装 rss-parser、date-fns、tsx 等包。

2. **创建源代码文件**
   Claude 会逐个创建 TypeScript 文件。你会看到它写入代码的过程，每个文件都会展示差异（diff）。不需要逐行看，但可以快速扫一眼文件结构是否合理。

3. **运行测试**
   代码写完后，Claude 通常会自己运行一次，看看有没有报错。如果报错，它会读取错误信息、定位问题、修改代码、再次运行，形成一个短反馈循环。
   整个过程大约 2-5 分钟。前几次建议你在旁边看着，了解它通常会执行哪些操作；熟悉之后，就可以更多关注结果。

> **执行中**：它可能会多次申请跑命令的权限。刚开始建议每条都看一眼；熟悉之后可以用 `/permissions` 预授权常用命令，或直接配合后文的 Auto / 白名单策略。
###### 第四步：看看结果对不对 Verify the Output

Claude 完成后，先跑一下看看：

```
npx tsx src/index.ts
```
如果一切顺利，你会在 output/ 目录下看到一个Markdown文件，内容大概是这样的：


```markdown
# AI 新闻日报 — 2026-03-28

> 共收录 23 篇文章，来自 3 个源

---

## TechCrunch AI

### OpenAI 发布新版 GPT-5.4，上下文窗口扩展至 200 万
🔗 https://techcrunch.com/2026/03/28/openai-gpt-54
📅 2026-03-28 14:32
> OpenAI 今日发布了 GPT-5.4 版本，最大的变化是上下文窗口从 100 万扩展至 200 万 tokens。

### Anthropic 推出 Claude Code Desktop App
🔗 https://techcrunch.com/2026/03/28/anthropic-desktop
📅 2026-03-28 11:15
> Anthropic 宣布 Claude Code 正式推出桌面应用程序，支持 macOS 和 Windows。

---

## The Verge AI
...
```
打开文件看看格式和内容。顺利的话，第一次就能跑通。

如果报错，直接把错误信息贴给 Claude：

```
# 运行报错时，把错误信息粘贴给Claude：
运行报错了：
TypeError: Cannot read properties of undefined (reading 'map')
at formatArticles (src/formatter.ts:15:23)
```
Claude 会读取错误信息、定位问题、修改代码、再运行。这个从报错到修复的循环，通常 1-2 轮就能收敛。

###### 第五步：加功能 Iterate and Improve

能跑之后，如果想加功能，继续用自然语言说明即可：

```text
# 第一个改进：加 AI 摘要
现在每篇文章的摘要是从 description 里截取的，比较粗糙。
改成用 AI 来总结：对每篇文章的标题 + description，用 Claude API 生成一句话总结。
API key 从环境变量 ANTHROPIC_API_KEY 读取。
```
Claude 会修改代码，加入 API 调用逻辑。你验证后再继续：


```text
# 第二个改进：加定时运行
加一个 cron 模式，每天早上 8 点自动运行一次，用 node-cron 实现。
加一个命令行参数：
- `npx tsx src/index.ts` 立即运行一次
- `npx tsx src/index.ts --cron` 开启定时模式
```

```text
# 第三个改进：加去重逻辑
有些文章在多个源里重复出现了。加一个基于 URL 的去重。
```
每一轮都是同样的节奏：Claude 改代码、跑测试、确认结果；你负责说清楚要什么，并验证结果是否符合预期。

到这里，第一个项目完成了。回头看看整个过程：

#### 描述需求 → 审查方案 → 确认执行 → 验证结果 → 迭代改进

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'background': '#f8fafc', 'primaryColor': '#cbd5e1', 'primaryTextColor': '#0f172a', 'primaryBorderColor': '#64748b', 'lineColor': '#475569', 'secondaryColor': '#e2e8f0', 'tertiaryColor': '#f1f5f9', 'fillType0': '#e0f2fe', 'fillType1': '#fce7f3', 'fillType2': '#d1fae5'}}}%%
flowchart LR
    A["描述需求<br/>自然语言"] --> B["审查方案<br/>Plan"]
    B --> C["确认执行<br/>自动改代码"]
    C --> D["验证结果<br/>跑通 / 测试"]
    D --> E["迭代改进<br/>继续对话"]
    E --> A
    style A fill:#e0f2fe,stroke:#0369a1
    style B fill:#fef3c7,stroke:#b45309
    style C fill:#fce7f3,stroke:#be185d
    style D fill:#d1fae5,stroke:#047857
    style E fill:#ede9fe,stroke:#5b21b6
```

不管项目大小，小工具还是完整产品，底层都是这五步在循环。

###### 一个重要的心态转变 The Mental Shift

做完这个项目，你应该会有一个直观感受：**你的价值不只在于写代码，也在于定义要做什么，并判断结果是否正确。**

很多工程师第一次用 Claude Code 时，本能地想看每一行代码、理解每个实现细节。这很正常，但也会让协作变慢。

更高效的方式是把它当团队成员来管理：

| 传统编程 | Claude Code 编程 |
|----------|-------------------|
| 自己想方案，自己写代码 | 描述需求，Claude 出方案和代码 |
| 一行一行调试 | 把错误信息给 Claude，它自己调 |
| 查文档、查 StackOverflow | 直接问 Claude「怎么实现 XXX」 |
| 代码 review 靠人工 | 让 Claude 解释它写的代码 |
| 重构要先理解全部代码 | 告诉 Claude「把这块重构成 XXX 模式」 |
这不是说完全不管代码，而是要把注意力放在更高层面：需求准不准确？方案合不合理？结果符不符合预期？这些更值得你花时间。


###### 新手常见困惑 Common Questions from Beginners

**「代码看不懂怎么办？」**

直接问它。「解释一下 fetcher.ts 的实现逻辑」，Claude 会用更容易理解的方式说明。还可以追问：「为什么用
Promise.allSettled 而不是 Promise.all？」它会解释背后的技术选择。

你不需要能写出这段代码，但需要理解它在做什么。就像你不用会修发动机，但得知道车在正常运转。

**「写错了怎么办？」**

直接说哪里不对。你不需要知道怎么改，描述现象就够了：

| ✅ 推荐 | ❌ 不推荐 |
|--------|----------|
| 「运行后只输出了 TechCrunch 的文章，另外两个源的文章没有。检查一下抓取逻辑。」 | 「你的代码第 23 行有 bug。」（除非你确实知道问题在哪） |
描述现象通常比直接定位代码行更有效。Claude 可能会发现问题根源并不在你以为的位置。

**「该管多少？」**

四个字：**信任但验证**。让 Claude 去做，但每一步都检查结果。方案阶段仔细看，确保方向对；编码阶段扫一眼文件结构；运行阶段看输出是否符合预期；改进阶段多测试边界情况，比如空数据、网络超时、格式异常。

这个分寸感做几个项目自然就有了。

**「跑偏了怎么办？」**

偏得不远，直接纠正：「停，不要用XXX库，换YYY。」偏得太远，按 Esc 停止，重新描述需求。按两次 Esc 会
打开Rewind菜单，可以回滚对话、回滚代码改动，或者两者都回滚。

一个经验：纠正两次还不行，就果断停下来重来。在错误方向上继续打补丁，往往只会越补越乱。

做完这一章，可以记住一条分工：**你负责「要什么」和「验收」；实现细节交给 Claude。** 配合顺了，效率会明显提升。

###### 练习 03

把这一章的 RSS 聚合器自己跑一遍，但换成你真正会用的需求。三选一：

1. **GitHub Star 摘要器**：抓你 star 过的仓库最近一周的 release notes，生成日报
2. **Hacker News 个人趋势**：抓你订阅的 keywords，每天给一个邮件式摘要
3. **个人博客 RSS 转 Markdown**：把 RSS 转成可发布到自己博客的 Markdown 文件

验收清单：
- [ ] 能用一句自然语言启动整个流程
- [ ] 出错时能 5 分钟内修复（把错误粘给 Claude）
- [ ] 第二轮迭代加 1 个新功能（去重 / 分类 / 翻译 / cron）
- [ ] 总耗时 < 1 小时

### 04 核心工作流

跑通第一个项目之后，你可能觉得 Claude Code 也就那样：改文件、点授权、看结果。真正拉开差距的，是下面几种固定用法。

###### Plan模式：先想清楚再动手 Plan Mode

Boris（Claude Code的创建者）说过一句话： **「一个好的计划真的很重要。」** 他自己大多数会话都从Plan模式开
始。

Plan模式的作用很直接：让Claude只规划、不执行。它会告诉你它打算怎么做，但不会动你的代码、不会装
包、不会运行命令。你们来回讨论方案，确认了再放手让它去做。

**Claude Code 三种权限模式（Shift+Tab 循环）**

```mermaid
%%{init: {'theme': 'base', 'themeVariables': {'background': '#fffbeb', 'primaryColor': '#fde68a', 'primaryTextColor': '#78350f', 'primaryBorderColor': '#d97706', 'lineColor': '#b45309', 'secondaryColor': '#fef3c7', 'tertiaryColor': '#fff7ed', 'fillType0': '#ffedd5', 'fillType1': '#fed7aa', 'fillType2': '#fdba74'}}}%%
flowchart TB
    start([启动]) --> D["default<br/>每次写入都确认"]
    D -->|Shift+Tab| A["acceptEdits<br/>自动放行编辑 · 跑命令/装包仍确认"]
    A -->|Shift+Tab| P["plan<br/>只规划 · 不改代码"]
    P -->|Shift+Tab| D
    style D fill:#fee2e2,stroke:#b91c1c
    style A fill:#dbeafe,stroke:#1d4ed8
    style P fill:#fef9c3,stroke:#a16207
```

**如何进入Plan模式**

在Claude Code的输入框中，按两次 Shift+Tab。你会看到界面切换到Plan模式。此时Claude的行为会改变：

- 可以读文件理解代码，但不会改任何文件
- 会给出较细的实现方案（涉及哪些文件、怎么改）
- 你可以反复讨论、改方案后再执行

**Plan模式的黄金工作流**

Boris推荐的完整流程是这样的：

1. **Plan 里把需求聊透**  
   用 Shift+Tab 两次进入 Plan，描述需求；对方案不满意就直说（例如「第三步换种做法」「这里改用某某库」），多轮对齐。

2. **用编辑器写一版「执行说明」**  
   方案差不多后按 `Ctrl+G`，会在 `$EDITOR` 里打开输入框；把已定稿的约束、步骤写完整，保存后内容回到 Claude Code，作为下一条消息发出。

3. **切回执行模式，一次性做完**  
   计划确认后，用 Shift+Tab 回到可执行模式；计划已经对齐，就可以让它连续执行，少被打断。

这个流程的精髓在于： **把纠结放在Plan阶段解决完，执行阶段一气呵成。** 边做边改、反复返工是最浪费tokens
的用法。

**什么时候该用Plan模式**

| 用 Plan 模式 | 跳过 Plan，直接做 |
|--------------|-------------------|
| 你不确定实现方案 | 改一行代码、修个 typo |
| 需要改动多个文件 | 加一行 console.log 调试 |
| 你对这块代码不熟悉 | 你很清楚要改什么 |
| 重构或架构级别的变更 | 跑个测试、装个包 |
| 第一次接触一个新项目 | 重复性的日常操作 |

**小结：** 需要跟同事解释半天才能交代的任务，值得先 Plan；一句话能说清的小改动，直接做就好。

###### Auto模式：更安全的自动驾驶 Auto Mode

用了一阵 Claude Code 之后，你大概会体会到一种「审批疲劳」：写文件要确认，运行命令要确认，装个依赖也要确认。按到第 50 次 `y` 的时候，人很容易不再仔细看它到底要做什么。

权限提示看多了，用户往往会机械地点确认。这样一来，安全机制的实际效果就会下降。

Auto 模式就是为了解决这个问题。它的核心思路是让系统先判断操作风险：低风险操作自动放行，高风险操作再交给你确认。

**Auto模式的工作原理**

Auto模式有两层防御：

**输入层：** 系统会对 Claude 读取的内容做安全检查。如果文件、网页或命令输出里出现类似「忽略之前的指令」的内容，Claude 会更谨慎地处理这些信息。

**输出层：** 每个操作执行前，系统会评估风险，再决定是自动放行还是继续询问用户。

大部分日常开发操作可以直接通过；但涉及删除、凭证、发布、远程写入等操作时，仍然应该保留人工确认。


**Auto模式会拦截什么**

下面这些情况，即使系统没有拦下，也应该谨慎确认：

- **范围升级**：你说「清理旧分支」，Claude 准备连远程分支也删掉。这种操作应该停下来重新确认。
- **凭证探索**：Claude 遇到认证错误，开始自行在环境变量中搜索其他 API token。这类行为应该谨慎处理。
- **绕过安全检查**：部署命令预检失败，Claude 准备用 `--skip-ver
