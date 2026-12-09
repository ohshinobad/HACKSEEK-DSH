---
disable-model-invocation: true
name: hs-java-re-cfr-cfr-plain-reflection-skill
description: "[CFR] 反射调用还原 处理 PLAIN 混淆 —— 源码工程重建｜# [CFR] 反射调用还原 处理 PLAIN 混淆 —— 源码工程重建"
metadata:
  tags: "cfr,反射调用还原,处理,plain,混淆,——,源码工程重建,java-re,cfr-plain-reflection,skill,md"
  category: "java-re"
---

# [CFR] 反射调用还原 处理 PLAIN 混淆 —— 源码工程重建

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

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

## 三、反射调用还原 处理方案
1. 识别：大量 Class.forName('xxx') / getMethod('yyy') —— 混淆器把直接调用改反射
2. 收集：hook Class.forName/getMethod 打印所有反射目标（运行时最全）
3. 静态整理：jadx 搜索反射调用点，结合字符串还原后的明文整理成直接调用表
4. 替换：AST/ASM 把反射调用改回直接调用 → 逻辑立刻可读

## 四、防坑清单
- 反射参数本身被字符串加密 → 必须先还原字符串；返回类型未知时用运行时 dump 的实际类型
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
