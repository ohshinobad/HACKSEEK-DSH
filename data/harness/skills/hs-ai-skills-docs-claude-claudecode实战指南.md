---
disable-model-invocation: true
name: hs-ai-skills-docs-claude-claudecode实战指南
description: "Claude Code 实战指南｜# Claude Code 实战指南"
metadata:
  tags: "claude,code,实战指南,ai-skills,docs,claudecode实战指南,md"
  category: "ai-skills"
---

# Claude Code 实战指南

> 这些都是日常工作里真的遇到过的场景。提示词、步骤、踩过的坑都放在这里，方便备查。

## 提示词框架使用说明

本指南中的提示词示例使用了 **BROKE、CRISPE、ROBOTIC** 等框架，这些框架有助于结构化提示词，可**按需使用**。

## 完整项目实战

### 场景 1：电商系统从 0 到 1

一个人 2 周内上线电商 MVP，要覆盖商品、购物车、订单、支付四个核心模块。技术栈完全没定，先让 Claude 给个能落地的方案。

#### 第 1 轮：选型（CRISPE 框架）

```
# Context（上下文）
要做一个电商 MVP，时间只有 2 周，1 个全栈在写。
核心功能：商品列表、购物车、订单、支付。技术栈还没定。

# Role（角色）
你是一位全栈架构师，擅长快速 MVP 开发和技术选型。

# Instructions（指令）
给一套能快速搭起来、后面也好迭代的方案，列出选型理由。

# Steps（步骤）
1. 分析 2 周时间约束下的技术选型优先级
2. 给出前端、后端、数据库、支付、部署的完整技术栈
3. 说明每个选型的理由，特别关注开发速度和后续扩展性
4. 列出潜在风险和应对方案

# Preferences（偏好）
- 优先选择成熟生态和托管服务
- 避免需要大量配置的工具
- 考虑后续迭代成本

# Example（示例）
类似的项目可以参考：Next.js + Vercel + Supabase 的快速开发模式
```

Claude 给的方案（节选）：前端 Next.js 14 + shadcn/ui，后端 Node + Express + MongoDB，支付走 Stripe，部署 Vercel + Railway。理由是这套栈生态成熟、部署最省事，2 周内能跑通。

#### 第 2 轮：质疑选型，看是否撑得住后续扩展（BROKE 框架）

```
# Background（背景）
你之前建议用 MongoDB + Stripe。但我有几点顾虑需要重新评估。

# Role（角色）
你是一位技术架构师，需要从长期维护和扩展性角度重新审视选型。

# Objective（目标）
重新评估 MongoDB 和 Stripe 的适用性，给出更稳妥的替代方案。

# Key Information（关键信息）
- 订单和库存对一致性要求高，涉及事务和外键约束
- Stripe 在国内不能直接收人民币
- 需要预留支付渠道的替换空间

# Example（示例）
类似项目通常用 PostgreSQL 处理订单，用适配器模式抽象支付层
```

Claude 同意 PostgreSQL 更合适：订单/库存涉及事务和外键约束，Mongo 处理起来要绕。Stripe 国内不能直接收人民币，建议把支付层抽象成 `PaymentProvider` 接口，先实现 `StripeProvider`，上线时按需替换 `WechatPayProvider`、`AlipayProvider`。

确定调整后的栈：Next.js 14 + PostgreSQL + Prisma + Stripe（适配器模式）+ Vercel/Railway。

**系统架构图**：
```mermaid
graph TB
    subgraph Frontend ["前端层"]
        A[Next.js 14 + TS]
        B[Tailwind + shadcn/ui]
    end
    subgraph Backend ["后端层"]
        C[Node.js + Express]
        D[(MongoDB)]
    end
    subgraph ThirdParty ["第三方服务"]
        E[Stripe 支付]
        F[Vercel / Railway]
    end
    A --> C
    C --> D
    C --> E
    A --> F

    classDef fe fill:#e3f2fd,stroke:#1565c0,stroke-width:2px,color:#0d47a1;
    classDef be fill:#f1f8e9,stroke:#2e7d32,stroke-width:2px,color:#1b5e20;
    classDef tp fill:#f3e5f5,stroke:#7b1fa2,stroke-width:2px,color:#4a148c;
    class A,B fe;
    class C,D be;
    class E,F tp;
```

#### 第 3 轮：让 Claude 生成项目骨架（ROBOTIC 框架）

```
# Role（角色）
你是一位前端工程化专家，擅长项目架构和工具链配置。

# Objective（目标）
基于确定的技术栈生成完整的项目骨架。

# Background（背景）
技术栈：Next.js 14 + PostgreSQL + Prisma + Stripe（适配器模式）+ Vercel/Railway
时间约束：2 周内完成 MVP

# Output format（输出格式）
1. 完整的目录结构
2. pnpm-workspace.yaml 配置
3. 初始 Prisma schema（User / Product / Cart / Order 四个模型）
4. CLAUDE.md 文档
5. ESLint + Prettier + Husky 配置

# Tone（语气）
专业、简洁、可直接执行

# Instructions（指令）
- monorepo 结构（pnpm workspace）
- apps/web（Next.js）、packages/db（Prisma schema）、packages/payment（适配器）
- 预置 ESLint + Prettier + Husky
- 写一个 CLAUDE.md 把这些约定固化

# Constraints（约束）
- 所有配置文件必须可直接使用，无需额外修改
- Prisma schema 要包含必要的关系和索引
- CLAUDE.md 要包含项目约定和开发规范
```

Claude 输出了目录、`pnpm-workspace.yaml`、初始 Prisma schema（User / Product / Cart / Order 四个模型）和一份精简的 `CLAUDE.md`。我在它生成的 CLAUDE.md 里又补了"金额单位统一用 cents（避免浮点）"和"所有 API 路由必须经 zod 校验"两条。

#### 第 4 轮：高风险模块单独开 session（BROKE 框架）

下单和支付链路是最容易出问题的地方，单独开 session 慢慢推：

```
# Background（背景）
下单和支付是电商系统的核心链路，涉及库存扣减、订单创建、支付处理等多个环节，容易出现并发、幂等、事务等问题。

# Role（角色）
你是一位后端架构师，擅长分布式事务和高并发场景的处理。

# Objective（目标）
实现一个可靠的下单接口，确保数据一致性和系统稳定性。

# Key Information（关键信息）
- 需要在事务里做库存扣减 + 订单写入 + 创建 Stripe PaymentIntent
- 任一步失败整个事务回滚
- Stripe 异步 webhook 回来后才把订单状态置为 PAID
- 幂等：同一个 cart_id 重复下单返回同一个 order_id
- PaymentIntent 创建是网络请求，不能放在数据库事务里

# Example（示例）
类似的两阶段提交模式：先在事务里建订单（状态 PENDING_PAYMENT），事务提交后再创建 PaymentIntent
```

Claude 给的实现里漏了一个细节——`PaymentIntent` 创建调用是网络请求，放在数据库事务里会拉长事务持续时间。我追问后改成两阶段：先在事务里建订单（状态 `PENDING_PAYMENT`），事务提交后再创建 `PaymentIntent`，更新订单的 `payment_intent_id` 字段。

#### 第 5 轮：上线前自查（CRISPE 框架）

```
# Context（上下文）
项目即将上线，需要对下单和支付相关代码进行全面审查，确保没有遗漏的安全和稳定性问题。

# Role（角色）
你是一位代码审查专家，擅长发现并发、安全、性能等问题。

# Instructions（指令）
用 code-review Skill 扫一遍下单和支付相关代码，重点检查以下维度。

# Steps（步骤）
1. 检查并发竞态问题（库存扣减、订单创建）
2. 检查金额计算是否正确（避免浮点数精度问题）
3. 检查敏感信息是否泄露到日志
4. 检查 Stripe webhook 是否验签
5. 给出优先级排序的修复清单

# Preferences（偏好）
- 优先标记高风险问题
- 给出具体的修复建议
- 列出修复的优先级

# Example（示例）
常见问题：库存扣减没用 SELECT FOR UPDATE、金额计算用 float、错误日志包含信用卡信息、webhook 没校验签名
```

Claude 报出 4 个问题：库存扣减没用 `SELECT FOR UPDATE`（并发下卖超）、运费计算用了 float（要换 decimal）、错误日志里把信用卡 fingerprint 打了出来、webhook 没校验 `stripe-signature` header。修完后才上线。

**两周排期**：
- Day 1：选型确认 + 初始化 + CI 跑通
- Day 2–3：商品列表、购物车、订单核心流程
- Day 4：Stripe 支付链路（两阶段提交 + webhook）
- Day 5–6：管理后台 + 数据看板
- Day 7：全量回归 + code-review 扫一遍
- Day 8–13：UI 打磨 + 修小问题
- Day 14：上线

**几个经验**：
- 时间约束摆最前面，Claude 才会给你"两周能上线"而不是"理论上最好"的方案
- 第一轮方案不用照单全收，质疑两三个选型点能换来更稳的栈
- 高风险模块（支付、下单、权限）单独开 session，给出明确的并发/幂等/审计要求

---

### 场景 2：SaaS 平台迭代开发

已有 SaaS 平台，要在 3 天内加一个团队协作模块。重点是不能破坏现有数据隔离。

#### 第 1 轮：先问风险，不直接要方案（BROKE 框架）

```
# Background（背景）
现有 SaaS（React 18 + Node.js）要加团队协作模块，涉及团队创建/管理、项目管理、实时评论 @ 提醒等功能，数据严格按租户隔离，100+ 并发。

# Role（角色）
你是一位系统架构师，擅长评估架构风险和设计复杂系统。

# Objective（目标）
先识别风险点，说明怎么破坏现有架构最容易，再给出解决方案。

# Key Information（关键信息）
- 团队创建/管理、项目管理
- 实时评论 @ 提醒
- 数据严格按租户隔离，100+ 并发
- 不能破坏现有数据隔离

# Example（示例）
类似功能的常见风险：实时通信选型容易跑偏、权限要在数据库层做行级隔离、@ 提醒的邮件发送如果同步写会让接口变慢
```

Claude 列出的风险：
1. 实时通信选型容易跑偏，自己搭 WebSocket 维护成本高
2. 权限要在数据库层做行级隔离，光在中间件判断不够，绕过中间件就漏
3. @ 提醒的邮件/站内信发送如果同步写在评论接口里，会让评论 P95 变长
4. 现有 user 表如果没有 `team_id` 概念，加协作会引入循环依赖

#### 第 2 轮：让 Claude 给方案，并指出哪些是"成熟方案"（CRISPE 框架）

```
# Context（上下文）
基于之前识别的 4 个风险，需要给出解决方案。

# Role（角色）
你是一位技术选型专家，擅长选择成熟的技术方案。

# Instructions（指令）
针对这 4 个风险，给一套现成轮子能解决的方案。不要从零造，能用托管服务就用。

# Steps（步骤）
1. 针对每个风险给出对应的解决方案
2. 说明每个方案为什么是"成熟方案"
3. 列出具体的工具/服务名称
4. 说明如何与现有系统集成

# Preferences（偏好）
- 优先选择托管服务
- 避免自己搭建基础设施
- 选择有良好文档和社区支持的方案

# Example（示例）
实时通信可以用 Supabase Realtime，权限可以用 PostgreSQL RLS，消息队列可以用 BullMQ
```

Claude 的方案：
- 实时通信用 Supabase Realtime（托管 + Postgres CDC）
- 权限用 PostgreSQL RLS（Row Level Security），策略写在数据库层
- @ 提醒发送走消息队列异步化（用现有 BullMQ）
- 加一张 `team_memberships` 关联表，user 表不动

#### 第 3 轮：评审 Schema（ROBOTIC 框架）

```
# Role（角色）
你是一位数据库架构师，擅长 PostgreSQL RLS 策略设计。

# Objective（目标）
把 schema 详细写出来，特别是 RLS 策略。

# Background（背景）
需要实现"用户只能看到自己所在 team 的项目"这条策略，确保数据严格按租户隔离。

# Output format（输出格式）
1. 完整的 SQL schema（表结构）
2. RLS 策略的完整 SQL
3. 应用层如何设置 current_user_id 的示例
4. 边界情况的处理方案（如管理员跨租户查询）

# Tone（语气）
技术性强、精确、可执行

# Instructions（指令）
- 把 schema 详细写出来，特别是 RLS 策略
- 我要看一下"用户只能看到自己所在 team 的项目"这条策略具体怎么写

# Constraints（约束）
- RLS 策略必须在数据库层实现
- 不能依赖应用层过滤
- 要考虑管理员跨租户查询的场景
```

```sql
-- projects 表的 RLS 策略
CREATE POLICY tenant_isolation ON projects
  FOR ALL
  USING (
    team_id IN (
      SELECT team_id FROM team_memberships
      WHERE user_id = current_setting('app.current_user_id')::uuid
    )
  );

-- 应用层在每次请求开始时 SET LOCAL app.current_user_id
```

我追问了一个边界情况：**管理员需要跨租户查询时怎么办？** Claude 给的答案是加一个 `bypass_rls` 角色，管理员请求时切换 role。

**数据库模型**：
```mermaid
erDiagram
    USERS ||--o{ TEAM_MEMBERS : "属于"
    TEAMS ||--o{ TEAM_MEMBERS : "包含"
    TEAMS ||--o{ PROJECTS : "管理"
    PROJECTS ||--o{ COMMENTS : "拥有"
    USERS ||--o{ COMMENTS : "发表"

    USERS {
        uuid id PK
        string email
        string role
    }
    TEAMS {
        uuid id PK
        string name
    }
```

#### 第 4 轮：实时评论上线后才发现的坑（BROKE 框架）

实现过程中触发了一个原本没预期的问题：

```
# Background（背景）
评论实现完了，但本地测试时发现删除评论后，其他用户的页面没有自动消失。后端 DELETE 接口确实执行了，Supabase Realtime 也推了 DELETE 事件。

# Role（角色）
你是一位前端调试专家，擅长定位实时通信相关的问题。

# Objective（目标）
找出前端订阅代码的问题，确保删除评论后其他用户页面能自动更新。

# Key Information（关键信息）
- 后端 DELETE 接口执行成功
- Supabase Realtime 推了 DELETE 事件
- 其他用户页面没有自动消失
- 前端只订阅了 INSERT 和 UPDATE

# Example（示例）
Supabase Realtime 的 * 通配在某些 SDK 版本里不生效，要显式列出三个事件
```

Claude 看完后定位到：前端只订阅了 `INSERT` 和 `UPDATE`，漏了 `DELETE`。Supabase Realtime 的 `*` 通配在某些 SDK 版本里不生效，要显式列出三个事件。修完一行代码搞定。

**三天排期**：
- Day 1：Schema + RLS 策略 + Supabase Realtime 接入
- Day 2：团队/项目 CRUD + 权限中间件 + 前端列表页
- Day 3：实时评论 + @ 提醒（异步队列）+ 修删除同步 bug

让 Claude 先做风险评估，再让它给"用成熟轮子"的方案，能少踩很多坑。最容易出问题的地方往往不是大模块，是评审 schema 时漏掉的边界情况——多问一句"如果是 X 怎么办"。

---

### 场景 3：Plan 规划模式（复杂任务）

Plan 模式适合复杂任务：先让 Claude 制定计划，再逐步执行和调整。避免一次性甩大需求，导致输出不可控。

#### 第 1 轮：让 Claude 制定计划

```
我要重构用户认证模块，涉及以下改动：
- 从 JWT 切换到 Session
- 引入 Redis 存储会话
- 添加 OAuth2 登录（Google/GitHub）
- 更新所有相关 API 的鉴权逻辑

先制定一个详细的执行计划，包括：
1. 改动范围和风险评估
2. 执行步骤和依赖关系
3. 每步的验证方法
4. 回滚方案
```

Claude 给出的计划：

**风险评估**：
- 高风险：所有 API 鉴权逻辑改动，影响面大
- 中风险：Redis 集成，需要考虑可用性
- 低风险：OAuth2 集成，独立模块

**执行计划**：
1. Day 1：Redis 集成 + 会话存储基础（独立验证）
2. Day 2：OAuth2 登录流程（独立验证）
3. Day 3：API 鉴权逻辑切换（分批，先非核心 API）
4. Day 4：核心 API 鉴权切换 + 全量回归
5. Day 5：JWT 清理 + 监控告警

#### 第 2 轮：质疑计划，调整优先级

```
Day 3 分批切 API 的风险太高，容易导致线上问题。
调整一下：
1. 先在测试环境完整跑一遍
2. 用灰度发布，先切 10% 流量
3. 保留 JWT 作为降级方案
```

Claude 调整后的计划：
- 增加"测试环境完整验证"步骤
- Day 3 改为"灰度发布 10% → 50% → 100%"
- 添加"JWT 降级开关"，灰度期间可快速回切

#### 第 3 轮：逐步执行，每步验证

```
开始执行 Day 1：Redis 集成。
要求：
1. 只做 Redis 集成，不动其他逻辑
2. 写一个简单的 set/get 测试验证
3. 确认 Redis 故障时的降级策略
```

Claude 完成 Redis 集成后，继续下一步。

#### 第 4 轮：中途发现问题，调整计划

```
OAuth2 集成时发现 Google 的回调 URL 需要域名，但我们还在开发环境。
调整计划：
1. 先跳过 OAuth2，专注 Session 切换
2. OAuth2 改到第二阶段
3. 先用本地测试账号验证流程
```

Claude 同意调整，更新计划并继续执行。

**Plan 模式的价值**：
- 把复杂任务拆解成可验证的小步
- 中途发现问题可以灵活调整
- 每步都有验证点，风险可控
- 避免一次性大改动导致的灾难

---

### 场景 4：移动 App 跨平台开发

电商 App 要 iOS、Android 都上，预算和时间都紧。

#### 第 1 轮：方案对比（CRISPE 框架）

```
# Context（上下文）
电商 App，iOS 和 Android 都要，预算有限，时间紧。

# Role（角色）
你是一位移动端技术选型专家，擅长跨平台开发方案评估。

# Instructions（指令）
列三个候选方案对比：React Native、Flutter、各写一套原生。告诉我哪个最合适，理由是什么。

# Steps（步骤）
1. 列出三个方案的优缺点对比
2. 从开发成本、维护成本、性能、生态成熟度等维度评估
3. 给出最终推荐方案
4. 说明推荐理由和潜在风险

# Preferences（偏好）
- 优先考虑开发速度和成本
- 考虑团队现有技术栈
- 关注长期维护成本

# Example（示例）
如果团队已有 React 经验，React Native 可能是更好的选择
```

Claude 的对比结论：React Native 最合适。理由是团队已有 React 经验（学习成本最低）、Expo 把支付/推送/相机封装好了、热更新能避免每次小改都走 App Store 审核。Flutter 性能更好但要学 Dart，原生方案双倍工作量，都不适合当前情况。

#### 第 2 轮：Expo Managed 还是 Bare Workflow（BROKE 框架）

```
# Background（背景）
用 Expo 的话，Managed 工作流就够吗？我之前听说要接某些原生 SDK（比如统计、支付）的话，Managed 会受限。

# Role（角色）
你是一位 React Native 专家，熟悉 Expo 的工作流和原生模块集成。

# Objective（目标）
评估 Expo Managed 工作流是否够用，如果不够用，什么时候需要切换到 Bare Workflow。

# Key Information（关键信息）
- 需要接 Stripe 支付
- 需要推送通知
- 需要相机功能
- 可能需要接统计 SDK

# Example（示例）
Expo SDK 50 之后大部分常见原生模块都有官方支持，只有需要自己写原生模块时才需要 Bare
```

Claude 解释：Expo SDK 50 之后大部分常见原生模块都有官方支持（Stripe、Notifications、Camera 都覆盖了），Managed 够用。只有需要自己写原生模块或接非常小众的 SDK 时才需要 Bare。结论是先 Managed，遇到不行再 prebuild 切到 Bare（这条路是单向的，但 prebuild 工具能自动处理）。

#### 第 3 轮：项目骨架 + 离线策略（ROBOTIC 框架）

```
# Role（角色）
你是一位 React Native 项目架构师，擅长 Expo 和离线策略设计。

# Objective（目标）
生成项目骨架，包含离线浏览功能。

# Background（背景）
电商 App 需要支持离线浏览商品列表，提升用户体验。

# Output format（输出格式）
1. 完整的项目目录结构
2. package.json 配置
3. Expo Router 配置
4. React Query 配置
5. 离线缓存实现代码
6. MMKV 持久化配置

# Tone（语气）
技术性强、精确、可直接执行

# Instructions（指令）
- TypeScript + Expo Router（不要 React Navigation 老式写法）
- 状态管理用 React Query
- 商品列表要支持离线浏览（缓存 100 件最近浏览过的商品）
- 用 MMKV 持久化 Query Cache（AsyncStorage 性能不够）

# Constraints（约束）
- 必须使用 Expo Router
- 离线缓存要按 query key 分片存储
- 缓存策略要考虑性能和存储空间
```

Claude 生成的骨架里漏了一个细节——`AsyncStorage` 存大对象有性能问题（每次都是全量序列化）。我追问后改用 `MMKV`（同步、快 10 倍），并按 query key 分片存储。

**架构**：
```mermaid
graph TB
    subgraph UI ["UI 层"]
        A[React Native]
        B[Expo SDK]
        C[React Navigation]
    end
    subgraph State ["状态管理"]
        D[React Query]
        E[AsyncStorage]
    end
    subgraph Logic ["业务"]
        F[API Services]
        G[Offline Sync]
    end
    subgraph Native ["原生功能"]
        H[Stripe]
        I[相机 / 推送]
    end
    A --> C
    A --> D
    D --> F
    D --> E
    E --> G
    F --> H
    A --> I
    B --> A

    classDef ui fill:#fce4ec,stroke:#c2185b,stroke-width:2px,color:#880e4f;
    classDef st fill:#e0f7fa,stroke:#00838f,stroke-width:2px,color:#006064;
    classDef lg fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#e65100;
    classDef na fill:#fff3e0,stroke:#ef6c00,stroke-width:2px,color:#bf360c;
    class A,B,C ui;
    class D,E st;
    class F,G lg;
    class H,I na;
```

#### 第 4 轮：上架前再让 Claude 过一遍审核风险（CRISPE 框架）

```
# Context（上下文）
准备提交 App Store / Google Play，需要确保符合审核规范。

# Role（角色）
你是一位移动应用审核专家，熟悉 App Store 和 Google Play 的审核政策。

# Instructions（指令）
帮我列一下两个平台最常拒审的点，对照我们的代码看看有没有命中。

# Steps（步骤）
1. 列出 App Store 最常拒审的点
2. 列出 Google Play 最常拒审的点
3. 对照我们的代码检查是否命中
4. 给出修复建议

# Preferences（偏好）
- 重点关注隐私政策、权限申请
- IAP（我们没用，是不是要解释清楚）
- 后台任务、推送内容

# Example（示例）
常见拒审点：隐私政策跳转、相机权限的 NSCameraUsageDescription 文案、未使用 IAP 但有付费功能需声明走外部支付
```

Claude 列了 6 个常见拒审点（隐私政策跳转、相机权限的 NSCameraUsageDescription 文案、未使用 IAP 但有付费功能需声明走外部支付、推送权限请求时机过早、深色模式适配、儿童隐私 COPPA），其中 3 个命中了。逐个改完后两次审核都过了。

**节奏**：
- Day 1：初始化 + Expo Router + MMKV 持久化
- Day 2：首页商品列表（FlatList + React Query 分页 + 离线缓存）
- Day 3：Stripe 支付 + 离线同步队列
- Day 4：补审核合规点 + 截图 + 提交

提示词里把"双端 + 预算紧"摆出来，Claude 才会主动倾向跨平台方案。选型时让它做对比，比直接要"最优方案"更可信——你能看到它的推理过程。

---

## Vibe Coding 实战

Vibe Coding 不太正式，就是"边聊边写"。一边描述问题一边让 Claude 改代码，像和搭档结对编程。

#### Vibe Coding 工作流程

```mermaid
sequenceDiagram
    autonumber
    participant Dev as 开发者
    participant Claude as Claude Code
    participant Repo as 代码库

    Dev->>Claude: 描述问题
    Claude->>Repo: 读上下文
    Claude-->>Dev: 提建议 / 反问
    Dev->>Claude: 给方向
    Claude->>Repo: 写代码
    Repo-->>Claude: 编译/测试反馈
    Claude->>Dev: 展示结果
    loop 持续迭代
        Dev->>Claude: 调整
        Claude->>Repo: 改代码
    end

    rect rgb(232, 245, 233)
    Note over Dev,Repo: 关键：保持高频小步，别一次给一大堆需求
    end
```

### 实战：重构 2000 行的遗留代码

接手一个项目，`src/services/UserService.ts` 单文件 2000 行，鉴权、邮件、日志全混在一起。下面是和 Claude 一起一步步剥离它的全过程。

#### 第 1 步：让 Claude 摸清问题，自己别先下结论（BROKE 框架）

不要一上来就问"怎么拆"，先问"有什么问题"——这样能拿到 Claude 自己的判断，比你强行命令它按你的想法做更可靠。

```
# Background（背景）
这个项目代码太乱了，先看 src/services/UserService.ts，2000 行。

# Role（角色）
你是一位代码重构专家，擅长分析代码结构和识别问题。

# Objective（目标）
不要急着改，先回答我三个问题，帮我摸清问题。

# Key Information（关键信息）
- 文件：src/services/UserService.ts，2000 行
- 需要分析职责混用情况
- 需要识别最严重的问题
- 需要给出重构优先级

# Example（示例）
类似的问题通常包括：职责混用、类型缺失、错误处理不一致、测试覆盖不足
```

Claude 读完给出的判断：
- **6 类职责**：CRUD（行 1-200）、认证（行 200-600）、权限（行 600-900）、邮件发送（行 900-1200）、日志格式化（行 1200-1500）、数据验证（行 1500-2000）
- **Top 3 问题**：全 `any` 类型、错误处理散落各处（70+ 个不一致的 try-catch）、0 测试覆盖
- **下手顺序**：先按职责拆 → 再处理重复 → 最后补类型和测试。先拆是因为后两件事在 2000 行单文件里做没法 review

#### 第 2 步：拆 AuthService（保持外部接口不变）（ROBOTIC 框架）

```
# Role（角色）
你是一位代码重构专家，擅长渐进式重构和接口兼容。

# Objective（目标）
先把认证相关的代码拆到 AuthService，保持外部接口不变。

# Background（背景）
需要重构 2000 行的 UserService，先拆出认证相关代码。保持兼容性是关键，避免大量 git diff。

# Output format（输出格式）
1. AuthService 完整代码
2. UserService 中的 re-export 桥接代码
3. 需要后续删除的"临时 re-export"清单
4. 迁移步骤说明

# Tone（语气）
精确、可执行、标注清晰

# Instructions（指令）
- 保持所有调用方的 import 路径暂时不变（用 re-export 桥接）
- 提取后写一个 import 兼容层，让现有 controller 不用改
- 列出所有需要后续删除的"临时 re-export"，方便我们之后清理

# Constraints（约束）
- 必须标注 @deprecated
- 不能破坏现有功能
- 桥接层要清晰标注"待清理"
```

要求 "临时桥接" 这种细节很关键——直接拆 import 会让 git diff 爆炸，没法 review。

拆完后核心长这样：

```typescript
// 拆之前：UserService.createUser 里塞了密码加密、写库、发欢迎邮件
async createUser(data: any) {
  if (!data.email) throw new Error('邮箱必填');
  const hashed = await bcrypt.hash(data.password, 10);
  const user = await db.users.create({ email: data.email, password: hashed });
  await sendEmail(user.email, '欢迎注册');   // CRUD 里混了副作用
  return user;
}

// 拆之后：AuthService 只关心认证
export class AuthService {
  async login(credentials: LoginDto) {
    const user = await this.validateUser(credentials.email, credentials.password);
    return { token: this.generateToken(user), user };
  }

  private async validateUser(email: string, password: string) {
    const user = await db.users.findOne({ email });
    if (!user) throw new UnauthorizedError('用户不存在');
    if (!(await bcrypt.compare(password, user.password)))
      throw new UnauthorizedError('密码错误');
    return user;
  }

  private generateToken(user: User) {
    return jwt.sign({ userId: user.id }, SECRET, { expiresIn: '7d' });
  }
}

// 桥接层：保持老 import 可用，标注"待清理"
// services/UserService.ts
/** @deprecated use AuthService.login */
export { login } from './AuthService';
```

#### 第 3 步：让 Claude 自己发现重复，不要预设答案（CRISPE 框架）

```
# Context（上下文）
拆完干净多了。现在扫一遍剩下的代码，找出重复模式。

# Role（角色）
你是一位代码重构专家，擅长识别和抽取重复代码。

# Instructions（指令）
找出 3-5 处最值得抽公共的重复。

# Steps（步骤）
1. 扫描剩余代码，识别重复模式
2. 对每处重复给出：重复次数、能省多少行、抽取方式
3. 按投入产出比排序
4. 给出抽取后的代码示例

# Preferences（偏好）
- 优先选择出现次数多的重复
- 优先选择能节省大量代码的重复
- 抽取方式要简单实用

# Example（示例）
常见抽取方式：utility 函数、decorator、基类、工具对象
```

Claude 找出三处重复：
- try-catch 模板（出现 47 次，抽成 `withErrorHandler` 高阶函数省约 280 行）
- 邮箱/密码验证（出现 12 次，抽成 `Validator` 工具对象省 60 行）
- 日志格式化（出现 23 次，已有 `logger`，建议统一调用习惯，不需要新抽取）

我让它先实现前两个：

```typescript
export async function withErrorHandler<T>(fn: () => Promise<T>, msg?: string): Promise<T> {
  try { return await fn(); }
  catch (e) {
    logger.error('Operation failed', { error: e, msg });
    throw new AppError(msg || '操作失败', e);
  }
}

export const Validator = {
  email: (e: string) => /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(e),
  password: (p: string) => p.length >= 8,
};
```

#### 第 4 步：替换 any，发现历史 bug（BROKE 框架）

```
# Background（背景）
把 any 全部换成实际类型。如果发现某处类型对不上是历史 bug，需要单独处理。

# Role（角色）
你是一位 TypeScript 类型专家，擅长类型安全和历史 bug 识别。

# Objective（目标）
把 any 全部换成实际类型，同时识别历史 bug。

# Key Information（关键信息）
- 调用方传的字段实际是 string，但被当 number 用
- metadata 字段在数据库里是 JSONB，老代码当成字符串拼接
- 日期字段在三处被当 timestamp（number），实际是 ISO string

# Example（示例）
类似的历史 bug：user.role 在两处被当成布尔值（`if (user.role)` 永远为真，因为是字符串）
```

这一步意外捞出 5 个潜伏 bug：
- `user.role` 在两处被当成布尔值（`if (user.role)` 永远为真，因为是字符串 `'admin'` / `'user'`）
- `metadata` 字段在数据库里是 JSONB，老代码当成字符串拼接
- 日期字段在三处被当 timestamp（number），实际是 ISO string

让 Claude 单独开一组 commit 修这些历史 bug，和重构本身分开提交。

#### 第 5 步：补测试（ROBOTIC 框架）

```
# Role（角色）
你是一位测试工程师，擅长编写单元测试和集成测试。

# Objective（目标）
给 AuthService 加测试，覆盖主要路径。

# Background（背景）
重构完成后需要补充测试，确保功能正确性。

# Output format（输出格式）
1. 完整的测试文件代码
2. 测试用例说明
3. testcontainers 配置（如果需要）
4. 测试覆盖率说明

# Tone（语气）
精确、可执行、覆盖全面

# Instructions（指令）
- 覆盖这几条路径：login 成功 / 用户不存在 / 密码错误 / token 过期
- register 成功 / 邮箱已存在 / 弱密码
- 不要 mock 整个 db，用 testcontainers 起真实 Postgres

# Constraints（约束）
- 测试必须可独立运行
- 不能依赖外部服务
- 测试用例要覆盖边界情况
```

```typescript
describe('AuthService', () => {
  it('错误密码应抛 UnauthorizedError', async () => {
    await expect(authService.login({ email: 'a@b.com', password: 'wrong' }))
      .rejects.toThrow('密码错误');
  });
  // 其他 case 类似
});
```

#### 第 6 步：复盘（CRISPE 框架）

```
# Context（上下文）
重构完成了，需要总结这次重构的经验和教训。

# Role（角色）
你是一位技术复盘专家，擅长总结项目经验和改进建议。

# Instructions（指令）
把这次重构总结一下，输出关键指标和改进建议。

# Steps（步骤）
1. 输出改动前/改动后对比表（文件数、行数、测试覆盖、类型覆盖）
2. 统计顺手修了多少历史 bug
3. 分析哪些环节如果重来会做得不一样
4. 给出未来重构的建议

# Preferences（偏好）
- 数据要具体可量化
- 改进建议要可执行
- 关注投入产出比

# Example（示例）
类似重构的常见改进点：第一步应该先生成依赖图，能更早发现反向依赖关系
```

Claude 总结的数据：单文件 2000 行 → 5 个文件均 < 300 行，重复代码砍掉六成，类型覆盖 0% → 95%，测试覆盖 0% → 80%，顺手修了 5 个历史 bug。

"重来会做得不一样"的部分：第一步就应该让我先生成一份 import 依赖图，那样能更早发现 `PermissionService` 其实被 6 个地方反向依赖（重构到第三步才发现，多绕了半天）。

#### 经验

整个过程一天半。对话节奏的几个关键：
- **第一步不要急着改，先让 Claude 给"诊断"**，能比你的预判更全面
- **每一步只问一件事**，不要让它"一次性拆完所有 service"，那样 diff 没法 review
- **遇到要动外部 API 的地方，要求加桥接层**（标注 deprecated）保持兼容
- **重构和修 bug 用不同 commit**，方便回滚和 review

---

## Spec Coding 指南

Spec Coding 是另一种风格：先把规格写清楚，再让 Claude 一步步实现。适合 PRD 已经定型、不想反复改的场景。

#### 完整流程

```mermaid
flowchart TD
    A[PRD 文档] --> B[需求澄清]
    B --> C{逻辑是否自洽}
    C -->|否| B
    C -->|是| D[技术方案设计]
    D --> E[Schema 设计]
    E --> F[API 设计]
    F --> G[数据库迁移]
    G --> H[控制器实现]
    H --> I[前端组件]
    I --> J[测试]
    J --> K{测试通过}
    K -->|否| L[修复]
    L --> J
    K -->|是| M[部署文档]
    M --> N[上线]

    classDef start fill:#e3f2fd,stroke:#1565c0,stroke-width:2px,color:#0d47a1;
    classDef proc fill:#fff9c4,stroke:#f57f17,stroke-width:2px,color:#e65100;
    classDef dec fill:#fff3e0,stroke:#ef6c00,stroke-width:2px,color:#bf360c;
    classDef done fill:#c8e6c9,stroke:#1b5e20,stroke-width:2px,color:#1b5e20;
    class A start;
    class B,D,E,F,G,H,I,J,L,M proc;
    class C,K dec;
    class N done;
```

### 实战：用户反馈系统

PRD 拿到手，先做一遍澄清，再让 Claude 出方案。下面是从产品文档到部署文档的完整对话流。

#### 第 1 步：把 PRD 念给 Claude，先问清楚（BROKE 框架）

注意提示词最后那句"告诉我有哪些地方说得不够清楚"——这是 Spec Coding 的灵魂，**让 Claude 主动找模糊点**，比你自己看一遍 PRD 全。

```
# Background（背景）
PRD 大致如下：
- 用户提交反馈（文本、截图、日志），分类（Bug / 建议 / 其他），优先级 4 档
- 管理员处理反馈，状态流转：待处理 → 处理中 → 已解决 → 已关闭
- 用户能查自己反馈的进度

非功能要求：3 秒响应、离线提交联网自动同步、加密存储、可批量导出。

# Role（角色）
你是一位产品需求分析师，擅长识别需求中的模糊点和冲突。

# Objective（目标）
不要急着给方案。先分析 PRD 的清晰度和可行性。

# Key Information（关键信息）
- 需要识别 PRD 里有哪些地方说得不够清楚
- 需要分析哪些非功能需求会显著影响技术选型
- 需要指出需求之间的冲突

# Example（示例）
常见模糊点：匿名提交、附件大小限制、管理员权限、通知渠道、数据保留策略
```

Claude 反问了 5 个点：
- **匿名提交？** 影响是否要登录、是否做防滥用
- **附件大小和格式上限？** 影响存储方案和前端校验
- **谁是管理员？能不能改用户提交的内容？** 影响权限模型
- **通知渠道？** 影响是否要接邮件服务
