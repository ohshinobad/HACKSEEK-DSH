---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-bozo-poison-skill
description: "[JADX] 反编译器毒化处理 处理 BOZO 混淆 —— 密钥/算法定位｜# [JADX] 反编译器毒化处理 处理 BOZO 混淆 —— 密钥/算法定位"
metadata:
  tags: "jadx,反编译器毒化处理,处理,bozo,混淆,——,密钥,算法定位,java-re,jadx-bozo-poison,skill,md"
  category: "java-re"
---

# [JADX] 反编译器毒化处理 处理 BOZO 混淆 —— 密钥/算法定位

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（BOZO）
识别特征：Bozo/JNode 系：入口类加密、JAR 自定义加载器启动
能力构成：类加密（运行时解密 class）

## 二、JADX 工具用法
```
jadx -d out/ target.apk
```
```
jadx --show-bad-code --no-inline-anonymous -d out/ obf.jar
```
```
jadx-gui obf.jar
```
- 强项：APK/DEX 全自动还原、资源+代码一体、可导出 Gradle 工程（--export-gradle）
- 局限：对重度控制流混淆还原Readable度下降；超大JAR内存吃紧（-j 线程数控制）
- 关键参数/技巧：--show-bad-code 输出无法反编译的方法而不是跳过；--deobf 生成可读类名映射

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- BOZO 的字符串/流程可能叠加多种技术，先按 bozo 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
