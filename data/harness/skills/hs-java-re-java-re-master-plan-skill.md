---
disable-model-invocation: true
name: hs-java-re-java-re-master-plan-skill
description: "Java 逆向总纲（分析路线图）｜# Java 逆向总纲（分析路线图）"
metadata:
  tags: "java,逆向总纲,分析路线图,java-re,java-re-master-plan,skill,md"
  category: "java-re"
---

# Java 逆向总纲（分析路线图）

遇到任何 Java 逆向任务，先按本总纲定路线，再按矩阵技能细化执行。

## 第一步：识别混淆器（决定一切后续路线）

```powershell
# 解包看特征
Expand-Archive target.jar -DestinationPath unpacked   # jar 就是 zip
Get-ChildItem unpacked -Recurse | Select-Object Name
# 关键文件：META-INF\MANIFEST.MF（Main-Class / 引用库）、.class 分布、资源文件
```

对照特征速查（详见各混淆器矩阵技能）：
- 类名 a/b/c 无字符串加密 → ProGuard/yGuard（最简单）
- 有 Decrypt 类 + 字符串密文 → Allatori/Smoke
- 方法体全是 switch 状态机 → ZKM 控制流平坦化
- 启动类壳 + 加密资源 → Stringer/Bozo 加壳
- 反编译器输出假逻辑 → 字节码毒化

## 第二步：选工具路线

| 状态 | 路线 |
|---|---|
| APK | jadx 直开（备用 dex2jar+cfr） |
| 普通混淆 JAR | cfr / procyon 直接出可读源码 |
| 字符串/流程混淆 | 先 java-deobfuscator 清洗 → 再反编译 |
| 加壳/类加密 | 运行时 dump（Java Agent）→ 再反编译 |
| 反编译器毒化 | krakatau 字节码级 / recaf 字节码视图 |
| native 校验 | ghidra 分析 .so |

## 第三步：按需选择攻击模式

- 静态为主：找不到入手点时，运行时定位更快
- 动态：IDEA attach（目标加 -agentlib:jdwp=...）断点看真实数据
- Hook：自写 Java Agent（Instrumentation）批量 trace/dump——字符串加密的万能解法
- Patch：recaf 改字节码，改前备份，改后一致性验证

## 第四步：验证闭环

- 每个结论有命令级证据（输出原文）
- patch 后做行为一致性测试（同输入对比输出）
- 全程产物归档 /loot/<target>/

## 矩阵索引

skills/java-re/<工具>/ 下有 1000 篇「工具 × 混淆器 × 技术」组合技能，
用 skill_search 按具体场景检索（如：jadx allatori 字符串、krakatau 毒化、
procyon 数字混淆、agent hook 加壳）。
