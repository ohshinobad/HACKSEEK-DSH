---
disable-model-invocation: true
name: hs-next-gen-irc-irc-recon-banner-finger-unreal-tls-linked
description: "IRC 协议与资产侦察：服务端版本指纹 · UnrealIRCd 6 / TLS / 多服务器链路｜IRC 协议与资产侦察：服务端版本指纹 · UnrealIRCd 6 / TLS / 多服务器链路｜IRC攻防·侦察阶段｜服务端版本指纹 —— UnrealIRCd 6 / TLS / 多服务器链路实测"
metadata:
  tags: "irc,协议与资产侦察,服务端版本指纹,unrealircd,tls,多服务器链路,next-gen,irc-recon-banner-finger-unreal-tls-linked,md,多服务器链路｜irc攻防·侦察阶段｜服务端版本指纹,——,多服务器链路实测"
  category: "next-gen"
---

# IRC 协议与资产侦察：服务端版本指纹 · UnrealIRCd 6 / TLS / 多服务器链路

> 域：IRC攻防 · 阶段：侦察 · 难度：入门
> 定位：服务端版本指纹 —— UnrealIRCd 6 / TLS / 多服务器链路实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 多服务器链路 环境下完成「服务端版本指纹」侦察并输出可复现记录。
变体条件：传输=TLS（端口 6697）· 部署=多服务器链路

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
printf 'NICK probe\r\nUSER probe 0 * :probe\r\n' | nc 10.0.0.5 6697
printf 'CAP LS 302\r\n' | nc 10.0.0.5 6697
openssl s_client -connect 10.0.0.5:6697 -quiet 2>/dev/null | head
```

## 验证方法
- 001/002/004 数值含软件名与版本
- CAP LS 返回 IRCv3 能力集合

## 常见失败与修正
- {name} 可能隐藏版本，用 005 的 ISUPPORT 反推
- TLS 需 -quiet 否则输出握手噪声
- TLS 变体：`nc` 需换 `openssl s_client -quiet`，否则看不到明文
- 链路变体：跨服务器命令需注意服务端 K 线与 trust 传播

## 防守视角（检测与加固）
- 对 UnrealIRCd 6 / TLS / 多服务器链路 场景建立连接/命令/频率基线告警
- 加固后回归本技能 cmds 应全部失败或触发告警

## 关联检索
- 用 skill_search 检索：irc
- 用 skill_search 检索：recon
- 用 skill_search 检索：unreal
- 用 skill_search 检索：tls
- 用 skill_search 检索：linked
