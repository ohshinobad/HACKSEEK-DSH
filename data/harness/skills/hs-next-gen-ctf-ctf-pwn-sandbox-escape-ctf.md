---
disable-model-invocation: true
name: hs-next-gen-ctf-ctf-pwn-sandbox-escape-ctf
description: "CTF·二进制：Seccomp/BPF 沙箱（解法）｜CTF·二进制：Seccomp/BPF 沙箱（解法）｜CTF实战·解题阶段｜Seccomp/BPF 沙箱 — 标准解法链"
metadata:
  tags: "ctf·二进制,seccomp,bpf,沙箱,解法,next-gen,ctf,ctf-pwn-sandbox-escape-ctf,md,｜ctf实战·解题阶段｜seccomp,标准解法链"
  category: "next-gen"
---

# CTF·二进制：Seccomp/BPF 沙箱（解法）

> 域：CTF实战 · 阶段：解题 · 难度：高阶
> 定位：Seccomp/BPF 沙箱 — 标准解法链

## 目标与场景
按解法链完成「Seccomp/BPF 沙箱」，拿到 flag 并复盘原理。

## 前置条件
- 已获书面授权（目标/范围/时间窗）
- 工作目录可写，工具链可用（见核心命令）
- 记录每步输出到现场记录文件

## 操作步骤
1. 核对授权范围与本条技能的适用性
2. 准备环境与目标信息（前置条件逐项确认）
3. 按核心命令从轻到重逐条执行，观察输出
4. 按验证方法确认效果，失败查『常见失败与修正』

## 核心命令
```bash
prctl seccomp 规则审计：seccomp-tools dump
openat/read/write 白名单打 flag
侧信道：shmem/ptrace 变体
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：ctf
- 用 skill_search 检索：pwn
- 用 skill_search 检索：sandbox-escape-ctf
