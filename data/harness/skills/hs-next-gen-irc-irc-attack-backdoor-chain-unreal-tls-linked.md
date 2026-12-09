---
disable-model-invocation: true
name: hs-next-gen-irc-irc-attack-backdoor-chain-unreal-tls-linked
description: "IRC 服务端利用：历史后门与出厂默认凭据链 · UnrealIRCd 6 / TLS / 多服务器链路｜IRC 服务端利用：历史后门与出厂默认凭据链 · UnrealIRCd 6 / TLS / 多服务器链路｜IRC攻防·利用阶段｜历史后门与出厂默认凭据链 —— UnrealIRCd 6 / TLS / 多服务器链路实测"
metadata:
  tags: "irc,服务端利用,历史后门与出厂默认凭据链,unrealircd,tls,多服务器链路,next-gen,irc-attack-backdoor-chain-unreal-tls-linked,md,多服务器链路｜irc攻防·利用阶段｜历史后门与出厂默认凭据链,——,多服务器链路实测"
  category: "next-gen"
---

# IRC 服务端利用：历史后门与出厂默认凭据链 · UnrealIRCd 6 / TLS / 多服务器链路

> 域：IRC攻防 · 阶段：利用 · 难度：进阶
> 定位：历史后门与出厂默认凭据链 —— UnrealIRCd 6 / TLS / 多服务器链路实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 多服务器链路 环境下验证「历史后门与出厂默认凭据链」的可利用性（授权范围）。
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
# 各 IRCd 实现历史上均出现过默认口令 / 后门 / 危险默认值；先指纹再比对公开清单
printf 'NICK p\r\nUSER p 0 * :p\r\n' | nc 10.0.0.5 6697 | head -3
grep -nE 'password|passwd|oper' /etc/unrealircd/unrealircd.conf 2>/dev/null | head
```

## 验证方法
- 版本指纹命中公开 CVE/后门清单，且最小 PoC 可复现

## 常见失败与修正
- 典型为 UnrealIRCd 3.2.8.1 后门，不可套用到 6.x
- 默认 oper 口令尝试会触发 K 线，控制次数并记录
- TLS 变体：`nc` 需换 `openssl s_client -quiet`，否则看不到明文
- 链路变体：跨服务器命令需注意服务端 K 线与 trust 传播

## 防守视角（检测与加固）
- 对 UnrealIRCd 6 / TLS / 多服务器链路 场景建立连接/命令/频率基线告警
- 加固后回归本技能 cmds 应全部失败或触发告警

## 关联检索
- 用 skill_search 检索：irc
- 用 skill_search 检索：attack
- 用 skill_search 检索：unreal
- 用 skill_search 检索：tls
- 用 skill_search 检索：linked
