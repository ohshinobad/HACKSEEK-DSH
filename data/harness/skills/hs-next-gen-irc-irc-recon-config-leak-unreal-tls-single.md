---
disable-model-invocation: true
name: hs-next-gen-irc-irc-recon-config-leak-unreal-tls-single
description: "IRC 协议与资产侦察：配置与面板泄露 · UnrealIRCd 6 / TLS / 单机｜IRC 协议与资产侦察：配置与面板泄露 · UnrealIRCd 6 / TLS / 单机｜IRC攻防·侦察阶段｜配置与面板泄露 —— UnrealIRCd 6 / TLS / 单机实测"
metadata:
  tags: "irc,协议与资产侦察,配置与面板泄露,unrealircd,tls,单机,next-gen,irc-recon-config-leak-unreal-tls-single,md,单机｜irc攻防·侦察阶段｜配置与面板泄露,——,单机实测"
  category: "next-gen"
---

# IRC 协议与资产侦察：配置与面板泄露 · UnrealIRCd 6 / TLS / 单机

> 域：IRC攻防 · 阶段：侦察 · 难度：入门
> 定位：配置与面板泄露 —— UnrealIRCd 6 / TLS / 单机实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 单机 环境下完成「配置与面板泄露」侦察并输出可复现记录。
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
curl -s http://10.0.0.5/ | head -30
curl -s http://10.0.0.5/admin/ -o /dev/null -w '%{http_code}\n'
ffuf -u http://10.0.0.5/FUZZ -w /usr/share/seclists/Discovery/Web-Content/common.txt -mc 200,301,401,403
```

## 验证方法
- 发现 Web 管理面板 / 状态页 / 配置文件
- 401/403 也算有价值入口

## 常见失败与修正
- {name} 管理面板常见 8080/8443
- 敏感路径含 /stats /server-status /config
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
