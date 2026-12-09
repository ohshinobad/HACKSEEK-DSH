---
name: hs-next-gen-cloud-docker-cap-add-esc-harden
description: "Docker：Capability 滥用（加固）｜Docker：Capability 滥用（加固）｜云安全·加固阶段｜CAP_SYS_ADMIN/NET_ADMIN/DAC_READ_SEARCH 是逃逸钥匙 —— 加固与审计"
metadata:
  tags: "docker,capability,滥用,加固,next-gen,cloud,docker-cap-add-esc-harden,md,｜云安全·加固阶段｜cap_sys_admin,net_admin,dac_read_search,是逃逸钥匙,——,加固与审计"
  category: "next-gen"
---

# Docker：Capability 滥用（加固）

> 域：云安全 · 阶段：加固 · 难度：进阶
> 定位：CAP_SYS_ADMIN/NET_ADMIN/DAC_READ_SEARCH 是逃逸钥匙 —— 加固与审计

## 目标与场景
对 Docker Capability 滥用 实施加固并建立持续审计，回归验证攻击面收敛。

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
docker inspect C --format '{{.HostConfig.CapAdd}}' | grep -c SYS_ADMIN  # 应为 0
docker run --cap-drop=ALL --security-opt no-new-privileges ...
```

## 验证方法
- 命令输出与预期一致（exit=0 / 返回数据结构完整）
- 把关键输出原文贴进测试记录，标注时间与来源

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 加固后回归 attack 命令应全部失败
- 审计命令纳入例行基线检查

## 关联检索
- 用 skill_search 检索：docker
- 用 skill_search 检索：cap-add-esc
- 用 skill_search 检索：加固
