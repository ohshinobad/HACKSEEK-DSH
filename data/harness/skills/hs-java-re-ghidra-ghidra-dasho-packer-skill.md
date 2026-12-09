---
disable-model-invocation: true
name: hs-java-re-ghidra-ghidra-dasho-packer-skill
description: "[GHIDRA] 加壳/自解密 JAR 处理 处理 DASHO 混淆 —— 源码工程重建｜# [GHIDRA] 加壳/自解密 JAR 处理 处理 DASHO 混淆 —— 源码工程重建"
metadata:
  tags: "ghidra,加壳,自解密,jar,处理,dasho,混淆,——,源码工程重建,java-re,ghidra-dasho-packer,skill,md"
  category: "java-re"
---

# [GHIDRA] 加壳/自解密 JAR 处理 处理 DASHO 混淆 —— 源码工程重建

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（DASHO）
识别特征：Preverifier 痕迹、字符串与流程双重加密、常有运行时完整性校验（自改字节码）
能力构成：字符串+流程+完整性自检（检测到调试器/修改会走假分支）

## 二、GHIDRA 工具用法
```
analyzeHeadless proj -import libnative.so -postScript DecompileAll.java
```
- 强项：JNI/native 库（.so/.dll）反编译；Java 层+Native 层联合分析
- 局限：只管 native；Java 层另有工具
- 关键参数/技巧：关键校验藏在 .so 里时：jadx 看 Java 层调用的 JNI 方法名 → ghidra 搜导出函数
- 该目标类型优先工具：jadx / dex2jar（本工具 ghidra 作辅助/对比）

## 三、加壳/自解密 JAR 处理 处理方案
1. 识别：JAR 里只有一个加载器类 + 加密资源；直接反编译全是壳
2. 原理：壳类在运行时解密真实 class 并 defineClass
3. 方案A 运行时 dump：Java Agent 遍历所有已加载 Class → 反射拿 resource → 写回 .class（javaagent dump 工具/自写 30 行 agent）
4. 方案B 定位壳的解密函数静态调用（前提：解密不依赖运行时状态）
5. dump 出的 class 组装回 JAR → 常规反编译

## 四、防坑清单
- dump 时机要晚（所有类加载完，如 main 执行后）；类可能延迟加载（点击功能才加载）→ 覆盖所有功能后再 dump
- DASHO 的字符串/流程可能叠加多种技术，先按 dasho 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
