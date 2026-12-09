---
disable-model-invocation: true
name: hs-java-re-dex2jar-dex2jar-jshrink-poison-skill
description: "[DEX2JAR] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试｜# [DEX2JAR] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试"
metadata:
  tags: "dex2jar,反编译器毒化处理,处理,jshrink,混淆,——,动态调试,java-re,dex2jar-jshrink-poison,skill,md"
  category: "java-re"
---

# [DEX2JAR] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试

场景适配：Bukkit/插件：plugin.yml 定入口类；事件监听器注册链是核心
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、DEX2JAR 工具用法
```
d2j-dex2jar.bat classes.dex -o app.jar   # APK→JAR 后交给 cfr/procyon
```
- 强项：把 APK 的 DEX 转 JAR，接通所有 Java 反编译工具
- 局限：转换有损；复杂 APK 优先直接 jadx
- 关键参数/技巧：jadx 失败时 dex2jar+cfr 是备用路线

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- JSHRINK 的字符串/流程可能叠加多种技术，先按 jshrink 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
