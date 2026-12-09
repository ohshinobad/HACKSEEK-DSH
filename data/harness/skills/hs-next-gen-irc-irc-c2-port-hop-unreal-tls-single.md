---
disable-model-invocation: true
name: hs-next-gen-irc-irc-c2-port-hop-unreal-tls-single
description: "IRC 命令通道对抗：端口跳跃 · UnrealIRCd 6 / TLS / 单机｜IRC 命令通道对抗：端口跳跃 · UnrealIRCd 6 / TLS / 单机｜IRC攻防·C2对抗阶段｜端口跳跃 —— UnrealIRCd 6 / TLS / 单机实测"
metadata:
  tags: "irc,命令通道对抗,端口跳跃,unrealircd,tls,单机,next-gen,irc-c2-port-hop-unreal-tls-single,md,单机｜irc攻防·c2对抗阶段｜端口跳跃,——,单机实测"
  category: "next-gen"
---

# IRC 命令通道对抗：端口跳跃 · UnrealIRCd 6 / TLS / 单机

> 域：IRC攻防 · 阶段：C2对抗 · 难度：进阶
> 定位：端口跳跃 —— UnrealIRCd 6 / TLS / 单机实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 单机 环境下完成「端口跳跃」的通道构建/对抗验证。
变体条件：传输=TLS（端口 6697）· 部署=单机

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
for p in 6667 6697 7000 8080 8443 80 443; do timeout 2 bash -c "echo >/dev/tcp/10.0.0.5/$p" && echo "open $p"; done
```

## 验证方法
- 备用端口可连即具备跳跃能力

## 常见失败与修正
- 跳跃列表需加密存储
- TLS 变体：`nc` 需换 `openssl s_client -quiet`，否则看不到明文

## 防守视角（检测与加固）
- 对 UnrealIRCd 6 / TLS / 单机 场景建立连接/命令/频率基线告警
- 加固后回归本技能 cmds 应全部失败或触发告警

## 关联检索
- 用 skill_search 检索：irc
- 用 skill_search 检索：c2
- 用 skill_search 检索：unreal
- 用 skill_search 检索：tls
- 用 skill_search 检索：single
