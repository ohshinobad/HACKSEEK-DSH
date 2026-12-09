---
disable-model-invocation: true
name: hs-next-gen-mobile-android-deeplink-abuse-attack
description: "Android：Deep Link 劫持（利用）｜Android：Deep Link 劫持（利用）｜移动安全·攻击阶段｜Deep Link 劫持 — 利用阶段实操手册"
metadata:
  tags: "android,deep,link,劫持,利用,next-gen,mobile,android-deeplink-abuse-attack,md,｜移动安全·攻击阶段｜deep,利用阶段实操手册"
  category: "next-gen"
---

# Android：Deep Link 劫持（利用）

> 域：移动安全 · 阶段：攻击 · 难度：进阶
> 定位：Deep Link 劫持 — 利用阶段实操手册

## 目标与场景
Android 平台「Deep Link 劫持」利用验证：最小化无破坏证明。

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
adb shell am start -a android.intent.action.VIEW -d 'app://x?next=http://evil'
intent 重定向链：接受外部 intent 再转发内部组件
WebView 参数注入（见 webview 条目）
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
- 用 skill_search 检索：android
- 用 skill_search 检索：deeplink-abuse
