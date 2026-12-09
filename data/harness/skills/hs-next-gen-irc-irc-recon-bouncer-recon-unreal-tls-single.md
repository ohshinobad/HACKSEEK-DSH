---
disable-model-invocation: true
name: hs-next-gen-irc-irc-recon-bouncer-recon-unreal-tls-single
description: "IRC 协议与资产侦察：Bouncer（ZNC/soju）侦察 · UnrealIRCd 6 / TLS / 单机｜IRC 协议与资产侦察：Bouncer（ZNC/soju）侦察 · UnrealIRCd 6 / TLS / 单机｜IRC攻防·侦察阶段｜Bouncer（ZNC/soju）侦察 —— UnrealIRCd 6 / TLS / 单机实测"
metadata:
  tags: "irc,协议与资产侦察,bouncer,znc,soju,侦察,unrealircd,tls,单机,next-gen,irc-recon-bouncer-recon-unreal-tls-single,md,单机｜irc攻防·侦察阶段｜bouncer,——,单机实测"
  category: "next-gen"
---

# IRC 协议与资产侦察：Bouncer（ZNC/soju）侦察 · UnrealIRCd 6 / TLS / 单机

> 域：IRC攻防 · 阶段：侦察 · 难度：入门
> 定位：Bouncer（ZNC/soju）侦察 —— UnrealIRCd 6 / TLS / 单机实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 单机 环境下完成「Bouncer（ZNC/soju）侦察」侦察并输出可复现记录。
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
printf 'CAP LS 302\r\n' | nc 10.0.0.5 6697
curl -s http://10.0.0.5:8080/ | head -20
```

## 验证方法
- 检测到 soju/ZNC 标识即存在 bouncer；Web 面板可登录爆破

## 常见失败与修正
- bouncer 常复用 6697 与自签证书
- soju 的 irc+insecure 端口可能开放
- TLS 变体：`nc` 需换 `openssl s_client -quiet`，否则看不到明文

## 防守视角（检测与加固）
- 对 UnrealIRCd 6 / TLS / 单机 场景建立连接/命令/频率基线告警
- 加固后回归本技能 cmds 应全部失败或触发告警

## 关联检索
- 用 skill_search 检索：irc
- 用 skill_search 检索：recon
- 用 skill_search 检索：unreal
- 用 skill_search 检索：tls
- 用 skill_search 检索：single
