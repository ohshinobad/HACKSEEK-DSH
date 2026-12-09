---
disable-model-invocation: true
name: hs-next-gen-irc-irc-recon-service-enum-unreal-tls-linked
description: "IRC 协议与资产侦察：服务账号（NickServ）枚举 · UnrealIRCd 6 / TLS / 多服务器链路｜IRC 协议与资产侦察：服务账号（NickServ）枚举 · UnrealIRCd 6 / TLS / 多服务器链路｜IRC攻防·侦察阶段｜服务账号（NickServ）枚举 —— UnrealIRCd 6 / TLS / 多服务器链路实测"
metadata:
  tags: "irc,协议与资产侦察,服务账号,nickserv,枚举,unrealircd,tls,多服务器链路,next-gen,irc-recon-service-enum-unreal-tls-linked,md,多服务器链路｜irc攻防·侦察阶段｜服务账号,——,多服务器链路实测"
  category: "next-gen"
---

# IRC 协议与资产侦察：服务账号（NickServ）枚举 · UnrealIRCd 6 / TLS / 多服务器链路

> 域：IRC攻防 · 阶段：侦察 · 难度：入门
> 定位：服务账号（NickServ）枚举 —— UnrealIRCd 6 / TLS / 多服务器链路实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 多服务器链路 环境下完成「服务账号（NickServ）枚举」侦察并输出可复现记录。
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
printf 'NICK p\r\nUSER p 0 * :p\r\nPRIVMSG NickServ :INFO admin\r\n' | nc 10.0.0.5 6697
printf 'PRIVMSG NickServ :HELP\r\n' | nc 10.0.0.5 6697
```

## 验证方法
- NickServ 返回账号注册时间/最后登录/邮件掩码
- 可枚举管理员账号命名规律

## 常见失败与修正
- Anope/Atheme 可能限制查询频率
- info 不泄露邮箱但泄露最后 seen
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
