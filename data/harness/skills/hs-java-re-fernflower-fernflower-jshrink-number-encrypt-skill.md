---
disable-model-invocation: true
name: hs-java-re-fernflower-fernflower-jshrink-number-encrypt-skill
description: "[FERNFLOWER] 数字常量混淆 处理 JSHRINK 混淆 —— 静态分析｜# [FERNFLOWER] 数字常量混淆 处理 JSHRINK 混淆 —— 静态分析"
metadata:
  tags: "fernflower,数字常量混淆,处理,jshrink,混淆,——,静态分析,java-re,fernflower-jshrink-number-encrypt,skill,md"
  category: "java-re"
---

# [FERNFLOWER] 数字常量混淆 处理 JSHRINK 混淆 —— 静态分析

场景适配：Swing：窗体构造器→事件监听器→业务调用链
建议工作模式：全程不运行目标：反编译→读码→记录；安全（无执行风险）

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

## 三、数字常量混淆 处理方案
1. 识别：代码里全是 0x5A3F1E2D 式异或组合，真实常量被算式表达
2. 方案A：procyon --no-lazy-const / java-deobfuscator number-string-transformer 直接化简
3. 方案B：手工 — 常量折叠：把算式求值替换为结果（int 溢出注意按 32 位回绕）
4. 典型模式：a^b、(a<<x)|b、查表 int[] → 表本身也是混淆物需先还原表

## 四、防坑清单
- 浮点常量按 IEEE754 位模式存储（Float.intBitsToFloat）→ 求值时用位模式不是十进制
- JSHRINK 的字符串/流程可能叠加多种技术，先按 jshrink 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
