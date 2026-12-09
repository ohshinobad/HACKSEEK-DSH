---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-bozo-number-encrypt-skill
description: "[PROCYON] 数字常量混淆 处理 BOZO 混淆 —— 动态调试｜# [PROCYON] 数字常量混淆 处理 BOZO 混淆 —— 动态调试"
metadata:
  tags: "procyon,数字常量混淆,处理,bozo,混淆,——,动态调试,java-re,procyon-bozo-number-encrypt,skill,md"
  category: "java-re"
---

# [PROCYON] 数字常量混淆 处理 BOZO 混淆 —— 动态调试

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（BOZO）
识别特征：Bozo/JNode 系：入口类加密、JAR 自定义加载器启动
能力构成：类加密（运行时解密 class）

## 二、PROCYON 工具用法
```
java -jar procyon-decompiler.jar obf.jar -o out
```
```
java -jar procyon-decompiler.jar -jar obf.jar ClassName
```
- 强项：泛型/内部类/lambda/switch-string 还原质量业界最佳
- 局限：速度一般；对字节码毒化敏感
- 关键参数/技巧：-ea 开启激进分析；配合 --no-lazy-const 处理数字混淆
- 该目标类型优先工具：jadx / dex2jar（本工具 procyon 作辅助/对比）

## 三、数字常量混淆 处理方案
1. 识别：代码里全是 0x5A3F1E2D 式异或组合，真实常量被算式表达
2. 方案A：procyon --no-lazy-const / java-deobfuscator number-string-transformer 直接化简
3. 方案B：手工 — 常量折叠：把算式求值替换为结果（int 溢出注意按 32 位回绕）
4. 典型模式：a^b、(a<<x)|b、查表 int[] → 表本身也是混淆物需先还原表

## 四、防坑清单
- 浮点常量按 IEEE754 位模式存储（Float.intBitsToFloat）→ 求值时用位模式不是十进制
- BOZO 的字符串/流程可能叠加多种技术，先按 bozo 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
