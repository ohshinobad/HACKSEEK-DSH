---
title: "OAuth/OIDC 配置缺陷"
severity: medium
product: ""
versions: ""
ports: ""
keywords: "oauth,oidc,配置缺陷,next-gen,appsec,oauth-misconfig-impact,md,配置缺陷｜web应用安全·影响与组合阶段｜oauth,——,危害升级与链式组合"
entry: "- 升级链每一步均有证据，最终危害可量化"
verified: false
sources: "HACKSEEK · next-gen/appsec/oauth-misconfig-impact.md"
---

# OAuth/OIDC 配置缺陷

> 域：Web应用安全 · 阶段：影响与组合 · 难度：高阶
> 定位：OAuth/OIDC 配置缺陷 —— 危害升级与链式组合

## 目标与场景
授权码流的状态/回调/域校验漏洞是账号接管直通车。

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
# 影响：接管他人账号（绑定劫持）→ 关联 SSO 平台横向
# 持久化：盗 token 调用资源 API 全量导出
```

## 验证方法
- 升级链每一步均有证据，最终危害可量化

## 常见失败与修正
- 编码/引号问题：Windows 命令注意单引号路径与 -gt/-eq 比较
- 网络受限：先探测出网与 DNS，再判断是否需要代理

## 防守视角（检测与加固）
- 对应攻击面收敛：最小权限 + 日志留存该类操作痕迹
- 对核心命令中的探测行为建立告警基线

## 关联检索
- 用 skill_search 检索：oauth-misconfig
- 用 skill_search 检索：组合拳
- 用 skill_search 检索：横向
