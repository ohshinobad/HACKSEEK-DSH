---
disable-model-invocation: true
name: hs-java-re-fernflower-fernflower-jshrink-poison-skill
description: "[FERNFLOWER] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试｜# [FERNFLOWER] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试"
metadata:
  tags: "fernflower,反编译器毒化处理,处理,jshrink,混淆,——,动态调试,java-re,fernflower-jshrink-poison,skill,md"
  category: "java-re"
---

# [FERNFLOWER] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试

场景适配：Swing：窗体构造器→事件监听器→业务调用链
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、FERNFLOWER 工具用法
```
java -cp fernflower.jar org.jetbrains.java.decompiler.main.decompiler.ConsoleDecompiler -dgs=1 obf.jar out/
```
- 强项：IntelliJ 同内核，还原结构清晰；IDEA 里 attach 直接看反编译
- 局限：参数文档少
- 关键参数/技巧：-dgs=1 保存合成方法；-hdc=0 保留原始属性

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
