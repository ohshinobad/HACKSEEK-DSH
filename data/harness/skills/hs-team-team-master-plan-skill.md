---
disable-model-invocation: true
name: hs-team-team-master-plan-skill
description: "多 Agent 团队作战总纲（HACKSEEK 团队引擎使用手册）｜# 多 Agent 团队作战总纲（HACKSEEK 团队引擎使用手册）"
metadata:
  tags: "agent,团队作战总纲,hackseek,团队引擎使用手册,team,team-master-plan,skill,md"
  category: "team"
---

# 多 Agent 团队作战总纲（HACKSEEK 团队引擎使用手册）

复杂任务不要单打独斗——用 dispatch_team 工具组建多 Agent 团队并行分工。

## 何时组队

- 任务含 ≥3 个独立子领域（如：侦察 + 漏洞验证 + 报告）
- 需要多角度验证防误报（分析员结论 → 验证员复核）
- 需要并行扫多个目标/多个漏洞面

## 标准团队模板

1. **侦察小队**（并行）：recon-web / recon-net / recon-osint
2. **分析小队**（并行）：vuln-analyzer / code-analyzer / config-analyzer
3. **验证员**（必配）：对分析员的每个结论做最小化复现验证
4. **整合员**：汇总去重、按证据强度排序、输出报告

## dispatch_team 调用规范

```json
{
  "objective": "对 10.0.0.5 做全面渗透评估",
  "agents": [
    {"role": "recon", "task": "收集 10.0.0.5 端口与服务信息，输出事实清单"},
    {"role": "vuln",   "task": "针对 recon 发现的服务分析可利用漏洞"},
    {"role": "verify", "task": "对 vuln 给出的每个漏洞做最小化验证，标注 确认/误报/待定"}
  ],
  "parallel": true
}
```

- role ∈ recon / vuln / exploit / analyst / coder / verify / report（也可自定义角色名，写在 task 里）
- parallel=true 并行执行（默认）；有依赖顺序时 false
- 每个 agent 独立会话与工具权限（与本主 agent 相同的工具集）

## 防误报铁律（verify 角色必读）

- 每个结论必须有证据：命令输出原文 / HTTP 响应原文 / 文件内容摘录
- 无法复现的结论标注「待定」，不许写成「确认」
- 高危结论（RCE/SQLi）用最小化无害验证（OOB 回调 / 只读探测）
- 报告区分三级：CONFIRMED（已复现）/ LIKELY（多证据但未复现）/ UNCONFIRMED（单来源）

## 产出整合

- 各 agent 报告先去重（同目标同漏洞合并）
- 按证据强度排序输出，不按发现顺序
- 整合后写入学习记忆（memory_save）：本次分工结构 + 效率最高的打法
