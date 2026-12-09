---
disable-model-invocation: true
name: hs-next-gen-irc-irc-attack-ws-gateway-unreal-tls-single
description: "IRC 服务端利用：WebSocket 网关滥用 · UnrealIRCd 6 / TLS / 单机｜IRC 服务端利用：WebSocket 网关滥用 · UnrealIRCd 6 / TLS / 单机｜IRC攻防·利用阶段｜WebSocket 网关滥用 —— UnrealIRCd 6 / TLS / 单机实测"
metadata:
  tags: "irc,服务端利用,websocket,网关滥用,unrealircd,tls,单机,next-gen,irc-attack-ws-gateway-unreal-tls-single,md,单机｜irc攻防·利用阶段｜websocket,——,单机实测"
  category: "next-gen"
---

# IRC 服务端利用：WebSocket 网关滥用 · UnrealIRCd 6 / TLS / 单机

> 域：IRC攻防 · 阶段：利用 · 难度：进阶
> 定位：WebSocket 网关滥用 —— UnrealIRCd 6 / TLS / 单机实测

## 目标与场景
在 UnrealIRCd 6 / TLS / 单机 环境下验证「WebSocket 网关滥用」的可利用性（授权范围）。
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
curl -s -i http://10.0.0.5:8080/ | head -8
python - <<'EOF'
print('ws://10.0.0.5:8080 承载 IRC 消息，绕过端口策略')
EOF
```

## 验证方法
- WebSocket 通道可发送 PRIVMSG，说明 HTTP 出网可用

## 常见失败与修正
- 需确认网关路径与子协议
- TLS 变体：`nc` 需换 `openssl s_client -quiet`，否则看不到明文

## 防守视角（检测与加固）
- 对 UnrealIRCd 6 / TLS / 单机 场景建立连接/命令/频率基线告警
- 加固后回归本技能 cmds 应全部失败或触发告警

## 关联检索
- 用 skill_search 检索：irc
- 用 skill_search 检索：attack
- 用 skill_search 检索：unreal
- 用 skill_search 检索：tls
- 用 skill_search 检索：single
