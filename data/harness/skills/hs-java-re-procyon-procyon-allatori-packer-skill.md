---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-allatori-packer-skill
description: "[PROCYON] 加壳/自解密 JAR 处理 处理 ALLATORI 混淆 —— 密钥/算法定位｜# [PROCYON] 加壳/自解密 JAR 处理 处理 ALLATORI 混淆 —— 密钥/算法定位"
metadata:
  tags: "procyon,加壳,自解密,jar,处理,allatori,混淆,——,密钥,算法定位,java-re,procyon-allatori-packer,skill,md"
  category: "java-re"
---

# [PROCYON] 加壳/自解密 JAR 处理 处理 ALLATORI 混淆 —— 密钥/算法定位

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（ALLATORI）
识别特征：jar 内有 Allatori.class / Decrypt 类；manifest/日志有 allatori 字样；字符串经静态解密方法
能力构成：字符串加密（随机解密方法）+ 流程混淆 + 名字混淆 + 水印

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

## 三、加壳/自解密 JAR 处理 处理方案
1. 识别：JAR 里只有一个加载器类 + 加密资源；直接反编译全是壳
2. 原理：壳类在运行时解密真实 class 并 defineClass
3. 方案A 运行时 dump：Java Agent 遍历所有已加载 Class → 反射拿 resource → 写回 .class（javaagent dump 工具/自写 30 行 agent）
4. 方案B 定位壳的解密函数静态调用（前提：解密不依赖运行时状态）
5. dump 出的 class 组装回 JAR → 常规反编译

## 四、防坑清单
- dump 时机要晚（所有类加载完，如 main 执行后）；类可能延迟加载（点击功能才加载）→ 覆盖所有功能后再 dump
- ALLATORI 的字符串/流程可能叠加多种技术，先按 allatori 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
