---
disable-model-invocation: true
name: hs-java-re-cfr-cfr-dasho-poison-skill
description: "[CFR] 反编译器毒化处理 处理 DASHO 混淆 —— 源码工程重建｜# [CFR] 反编译器毒化处理 处理 DASHO 混淆 —— 源码工程重建"
metadata:
  tags: "cfr,反编译器毒化处理,处理,dasho,混淆,——,源码工程重建,java-re,cfr-dasho-poison,skill,md"
  category: "java-re"
---

# [CFR] 反编译器毒化处理 处理 DASHO 混淆 —— 源码工程重建

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（DASHO）
识别特征：Preverifier 痕迹、字符串与流程双重加密、常有运行时完整性校验（自改字节码）
能力构成：字符串+流程+完整性自检（检测到调试器/修改会走假分支）

## 二、CFR 工具用法
```
java -jar cfr.jar obf.jar --outputdir out
```
```
java -jar cfr.jar obf.jar --analysetype true --decodeenumswitch false
```
- 强项：单类快速反编译、语法还原质量高、参数可精细关各种语法糖还原
- 局限：不支持项目级重建；对异常/锁结构混淆需调参
- 关键参数/技巧：--recovertypeclash true 处理类型冲突；单个混淆类快速看逻辑选它最快
- 该目标类型优先工具：jadx / fernflower（本工具 cfr 作辅助/对比）

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- DASHO 的字符串/流程可能叠加多种技术，先按 dasho 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
