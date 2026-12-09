---
disable-model-invocation: true
name: hs-java-re-jd-gui-jd-gui-plain-packer-skill
description: "[JD-GUI] 加壳/自解密 JAR 处理 处理 PLAIN 混淆 —— 静态分析｜# [JD-GUI] 加壳/自解密 JAR 处理 处理 PLAIN 混淆 —— 静态分析"
metadata:
  tags: "jd-gui,加壳,自解密,jar,处理,plain,混淆,——,静态分析,java-re,jd-gui-plain-packer,skill,md"
  category: "java-re"
---

# [JD-GUI] 加壳/自解密 JAR 处理 处理 PLAIN 混淆 —— 静态分析

场景适配：服务端 JAR：启动脚本看 JVM 参数（agent/-D 调试入口）；接口层 Controller 即业务入口
建议工作模式：全程不运行目标：反编译→读码→记录；安全（无执行风险）

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

## 二、JD-GUI 工具用法
```
jd-gui obf.jar   # GUI 浏览；File→Save All Sources 导出
```
- 强项：上手最快，浏览小工具
- 局限：对混淆还原力最弱、易崩
- 关键参数/技巧：只做快速浏览；导出失败时换 cfr/procyon

## 三、加壳/自解密 JAR 处理 处理方案
1. 识别：JAR 里只有一个加载器类 + 加密资源；直接反编译全是壳
2. 原理：壳类在运行时解密真实 class 并 defineClass
3. 方案A 运行时 dump：Java Agent 遍历所有已加载 Class → 反射拿 resource → 写回 .class（javaagent dump 工具/自写 30 行 agent）
4. 方案B 定位壳的解密函数静态调用（前提：解密不依赖运行时状态）
5. dump 出的 class 组装回 JAR → 常规反编译

## 四、防坑清单
- dump 时机要晚（所有类加载完，如 main 执行后）；类可能延迟加载（点击功能才加载）→ 覆盖所有功能后再 dump
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
