---
disable-model-invocation: true
name: hs-java-re-recaf-recaf-dasho-reflection-skill
description: "[RECAF] 反射调用还原 处理 DASHO 混淆 —— 动态调试｜# [RECAF] 反射调用还原 处理 DASHO 混淆 —— 动态调试"
metadata:
  tags: "recaf,反射调用还原,处理,dasho,混淆,——,动态调试,java-re,recaf-dasho-reflection,skill,md"
  category: "java-re"
---

# [RECAF] 反射调用还原 处理 DASHO 混淆 —— 动态调试

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（DASHO）
识别特征：Preverifier 痕迹、字符串与流程双重加密、常有运行时完整性校验（自改字节码）
能力构成：字符串+流程+完整性自检（检测到调试器/修改会走假分支）

## 二、RECAF 工具用法
```
java -jar recaf.jar   # GUI：拖入 JAR，选择类 → 反编译视图 / 字节码视图 / 编辑器
```
- 强项：反编译+字节码编辑+回写 JAR 一体；改 smali 级别字节码最方便
- 局限：编辑复杂类要懂字节码
- 关键参数/技巧：Patch 首选：定位方法 → 覆盖字节码 → Export Program
- 该目标类型优先工具：jadx / dex2jar（本工具 recaf 作辅助/对比）

## 三、反射调用还原 处理方案
1. 识别：大量 Class.forName('xxx') / getMethod('yyy') —— 混淆器把直接调用改反射
2. 收集：hook Class.forName/getMethod 打印所有反射目标（运行时最全）
3. 静态整理：jadx 搜索反射调用点，结合字符串还原后的明文整理成直接调用表
4. 替换：AST/ASM 把反射调用改回直接调用 → 逻辑立刻可读

## 四、防坑清单
- 反射参数本身被字符串加密 → 必须先还原字符串；返回类型未知时用运行时 dump 的实际类型
- DASHO 的字符串/流程可能叠加多种技术，先按 dasho 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
