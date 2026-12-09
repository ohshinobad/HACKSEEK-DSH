---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-yguard-poison-skill
description: "[PROCYON] 反编译器毒化处理 处理 YGUARD 混淆 —— 网络协议还原｜# [PROCYON] 反编译器毒化处理 处理 YGUARD 混淆 —— 网络协议还原"
metadata:
  tags: "procyon,反编译器毒化处理,处理,yguard,混淆,——,网络协议还原,java-re,procyon-yguard-poison,skill,md"
  category: "java-re"
---

# [PROCYON] 反编译器毒化处理 处理 YGUARD 混淆 —— 网络协议还原

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：hook socket 流（agent 或 wireshark）→ 对比明文；序列化对象抓包用 -Djava.io.debug 类参数辅助

## 一、混淆器特征（YGUARD）
识别特征：yGuard：名字混淆为主，log 里有 yguard 字样，无流程混淆
能力构成：名字混淆 + 严格裁剪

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

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- YGUARD 的字符串/流程可能叠加多种技术，先按 yguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
