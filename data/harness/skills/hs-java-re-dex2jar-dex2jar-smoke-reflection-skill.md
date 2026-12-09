---
disable-model-invocation: true
name: hs-java-re-dex2jar-dex2jar-smoke-reflection-skill
description: "[DEX2JAR] 反射调用还原 处理 SMOKE 混淆 —— 源码工程重建｜# [DEX2JAR] 反射调用还原 处理 SMOKE 混淆 —— 源码工程重建"
metadata:
  tags: "dex2jar,反射调用还原,处理,smoke,混淆,——,源码工程重建,java-re,dex2jar-smoke-reflection,skill,md"
  category: "java-re"
---

# [DEX2JAR] 反射调用还原 处理 SMOKE 混淆 —— 源码工程重建

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（SMOKE）
识别特征：Smoke：字符串加密 + 轻流程混淆
能力构成：中等强度

## 二、DEX2JAR 工具用法
```
d2j-dex2jar.bat classes.dex -o app.jar   # APK→JAR 后交给 cfr/procyon
```
- 强项：把 APK 的 DEX 转 JAR，接通所有 Java 反编译工具
- 局限：转换有损；复杂 APK 优先直接 jadx
- 关键参数/技巧：jadx 失败时 dex2jar+cfr 是备用路线
- 该目标类型优先工具：jadx / fernflower（本工具 dex2jar 作辅助/对比）

## 三、反射调用还原 处理方案
1. 识别：大量 Class.forName('xxx') / getMethod('yyy') —— 混淆器把直接调用改反射
2. 收集：hook Class.forName/getMethod 打印所有反射目标（运行时最全）
3. 静态整理：jadx 搜索反射调用点，结合字符串还原后的明文整理成直接调用表
4. 替换：AST/ASM 把反射调用改回直接调用 → 逻辑立刻可读

## 四、防坑清单
- 反射参数本身被字符串加密 → 必须先还原字符串；返回类型未知时用运行时 dump 的实际类型
- SMOKE 的字符串/流程可能叠加多种技术，先按 smoke 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
