---
name: kb-ai
description: CVE/PoC 知识库 · AI 基础设施与应用（26 条，含 WgpSec 上游同步）：Ollama 未授权、vLLM / Open WebUI / Qdrant / RAGFlow 未授权与 SSRF、Langflow / Dify / Flowise / n8n 未授权 RCE、ComfyUI-Manager(CVE-2025-67303/CVE-2026-22777)、AnythingLLM、LocalAI、browser-use Pickle 反序列化、Gradio、text-generation-webui、Dify RSC 反序列化(CVE-2025-55182)。每条都有 PoC 与验证步骤；公开资料整理，verified=false。
verified: false
sources: 本地精校 + WgpSec AboutSecurity（Vuln/ 上游语料，commit c0d3a46）+ 公开 CVE 公告/分析；出处见各条「参考」
---

# AI 基础设施与应用（26 条）
> 条目为公开资料整理（出处见文末「参考」），`利用步骤` 属待验证假设；出报告前按目标版本自验并把 `verified` 置为 true。

AI 应用是「无鉴权 + 自带代码执行」的高价值目标：多数推理/编排平台默认不带认证，或把工作流当成可执行代码。

- **先认平台**：`/api/tags`(Ollama)、`/v1/models`(vLLM/TGI)、`/api/v1`(Dify)、`/api/v1/flows`(Langflow)、`/api/v1/prediction`(Flowise)。
- **再认权限**：多数未授权面可直接读模型、拉历史对话、下载工作流（含凭据）。
- **最后才打 RCE**：`/v1/chat/completions` 的 tool 回调、工作流的代码节点、ComfyUI 的 custom node 安装都是天然执行点。
- 取证只取 1 条对话/1 个模型名做证据，不要批量导出用户数据。

## 条目

### 按产品分布

| 产品 / 组件 | 条数 | critical | high | medium | 代表条目 |
|---|---|---|---|---|---|
| langflow | 4 | 3 | 1 | 0 | `cve-2025-3248-langflow.md` Langflow validate/code API 未授权RCE… |
| ollama | 4 | 2 | 2 | 0 | `cve-2024-45436-ollama.md` Ollama extractFromZipFile 目录穿越远程代… |
| dify | 3 | 2 | 0 | 1 | `cve-2025-55182-dify.md` Dify 控制台 React Server Components … |
| comfyui | 2 | 1 | 1 | 0 | `cve-2025-67303-comfyui.md` ComfyUI-Manager - 配置文件未授权读写导致RCE |
| gradio | 2 | 0 | 0 | 2 | `cve-2023-51449-gradio.md` Gradio 目录穿越任意文件读取漏洞 |
| anythingllm | 1 | 1 | 0 | 0 | `anythingllm-rce-anythingllm.md` AnythingLLM 多个远程代码执行漏洞 |
| browser-use | 1 | 1 | 0 | 0 | `browser-use-pickle-rce-browser-use.md` browser-use WebUI Pickle 反序列化远程代码… |
| flowise | 1 | 1 | 0 | 0 | `flowise-auth-bypass-rce-flowise.md` Flowise 认证绕过与远程代码执行漏洞 |
| label-studio | 1 | 0 | 1 | 0 | `cve-2025-25295-label-studio.md` Label Studio SDK 路径遍历任意文件读取漏洞 |
| localai | 1 | 1 | 0 | 0 | `localai-rce-localai.md` LocalAI 模型加载远程代码执行漏洞 |
| opencode | 1 | 1 | 0 | 0 | `cve-2026-22812-opencode.md` OpenCode HTTP 服务未授权远程代码执行漏洞 |
| openwebui | 1 | 0 | 1 | 0 | `openwebui-ssrf-openwebui.md` Open WebUI 路径穿越与认证绕过漏洞 |
| qdrant | 1 | 0 | 1 | 0 | `qdrant-unacc-qdrant.md` Qdrant 向量数据库未授权访问漏洞 |
| ragflow | 1 | 1 | 0 | 0 | `ragflow-rce-and-account-takeover-ragflow.md` RAGFlow 远程代码执行与账户接管漏洞 |
| text-generation-webui | 1 | 1 | 0 | 0 | `tgwui-unacc-rce-text-generation-webui.md` text-generation-webui 未授权访问与代码执行漏洞 |
| vllm | 1 | 0 | 1 | 0 | `vllm-unacc-vllm.md` vLLM API 未授权访问漏洞 |

### 优先看（每产品一条 critical）

| 文件 | 漏洞 | 入口 |
|---|---|---|
| `cve-2026-22812-opencode.md` | OpenCode HTTP 服务未授权远程代码执行漏洞 | 确认 OpenCode HTTP 服务可访问 |
| `cve-2026-27966-langflow.md` | Langflow CSV Agent 远程代码执行漏洞 | 访问 Langflow 获取或创建包含 CSV Agent 节点的流程 |
| `cve-2025-55182-dify.md` | Dify 控制台 React Server Components 反序列化 RCE | 命令输出会被拼接到 /login?a=<命令输出 的重定向 URL 中 |
| `cve-2025-67303-comfyui.md` | ComfyUI-Manager - 配置文件未授权读写导致RCE | 完整一键利用命令 |
| `cve-2024-45436-ollama.md` | Ollama extractFromZipFile 目录穿越远程代码执行漏洞 | 确认目标版本 < 0.1.47 |
| `anythingllm-rce-anythingllm.md` | AnythingLLM 多个远程代码执行漏洞 | 检查认证状态（首次安装可直接注册） |
| `browser-use-pickle-rce-browser-use.md` | browser-use WebUI Pickle 反序列化远程代码执行漏洞 | 生成默认配置的 pickle 文件 |
| `flowise-auth-bypass-rce-flowise.md` | Flowise 认证绕过与远程代码执行漏洞 | 认证绕过 — 读取凭据 |
| `localai-rce-localai.md` | LocalAI 模型加载远程代码执行漏洞 | 列出已加载模型 |
| `ragflow-rce-and-account-takeover-ragflow.md` | RAGFlow 远程代码执行与账户接管漏洞 | CVE-2024-10131: add_llm RCE |
| `tgwui-unacc-rce-text-generation-webui.md` | text-generation-webui 未授权访问与代码执行漏洞 | 未授权模型调用 |

## 用这一页的方法

1. **先确认平台与版本**：`/v1/models`、`/api/tags`、页面 footer、`/api/version`；版本对不上就别把 PoC 当结论。
2. **未授权读取优先**：模型清单、工作流、历史对话、`.env` 都是只读证据，比 RCE 更安全也更有说服力。
3. **RCE 只做最小验证**：`id` / `hostname` / DNS 外带三选一，别落文件、别改配置。
4. 报告里写清「平台 + 版本 + 未授权面 + 证据」，修复建议给到具体版本或网关前置鉴权。
