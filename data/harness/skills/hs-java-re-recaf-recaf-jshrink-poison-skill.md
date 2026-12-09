---
disable-model-invocation: true
name: hs-java-re-recaf-recaf-jshrink-poison-skill
description: "[RECAF] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试｜# [RECAF] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试"
metadata:
  tags: "recaf,反编译器毒化处理,处理,jshrink,混淆,——,动态调试,java-re,recaf-jshrink-poison,skill,md"
  category: "java-re"
---

# [RECAF] 反编译器毒化处理 处理 JSHRINK 混淆 —— 动态调试

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、RECAF 工具用法
```
java -jar recaf.jar   # GUI：拖入 JAR，选择类 → 反编译视图 / 字节码视图 / 编辑器
```
- 强项：反编译+字节码编辑+回写 JAR 一体；改 smali 级别字节码最方便
- 局限：编辑复杂类要懂字节码
- 关键参数/技巧：Patch 首选：定位方法 → 覆盖字节码 → Export Program
- 该目标类型优先工具：jadx / dex2jar（本工具 recaf 作辅助/对比）

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- JSHRINK 的字符串/流程可能叠加多种技术，先按 jshrink 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
