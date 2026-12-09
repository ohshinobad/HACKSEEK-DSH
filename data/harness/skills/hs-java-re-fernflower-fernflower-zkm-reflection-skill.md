---
disable-model-invocation: true
name: hs-java-re-fernflower-fernflower-zkm-reflection-skill
description: "[FERNFLOWER] 反射调用还原 处理 ZKM 混淆 —— 静态分析｜# [FERNFLOWER] 反射调用还原 处理 ZKM 混淆 —— 静态分析"
metadata:
  tags: "fernflower,反射调用还原,处理,zkm,混淆,——,静态分析,java-re,fernflower-zkm-reflection,skill,md"
  category: "java-re"
---

# [FERNFLOWER] 反射调用还原 处理 ZKM 混淆 —— 静态分析

场景适配：Swing：窗体构造器→事件监听器→业务调用链
建议工作模式：全程不运行目标：反编译→读码→记录；安全（无执行风险）

## 一、混淆器特征（ZKM）
识别特征：Zelix KlassMaster：流程极度平坦化、字符串自研加密、有 'ZKM' 痕迹；方法体全是 switch-state
能力构成：控制流平坦化天花板 + 字符串加密 + 死代码插入

## 二、FERNFLOWER 工具用法
```
java -cp fernflower.jar org.jetbrains.java.decompiler.main.decompiler.ConsoleDecompiler -dgs=1 obf.jar out/
```
- 强项：IntelliJ 同内核，还原结构清晰；IDEA 里 attach 直接看反编译
- 局限：参数文档少
- 关键参数/技巧：-dgs=1 保存合成方法；-hdc=0 保留原始属性

## 三、反射调用还原 处理方案
1. 识别：大量 Class.forName('xxx') / getMethod('yyy') —— 混淆器把直接调用改反射
2. 收集：hook Class.forName/getMethod 打印所有反射目标（运行时最全）
3. 静态整理：jadx 搜索反射调用点，结合字符串还原后的明文整理成直接调用表
4. 替换：AST/ASM 把反射调用改回直接调用 → 逻辑立刻可读

## 四、防坑清单
- 反射参数本身被字符串加密 → 必须先还原字符串；返回类型未知时用运行时 dump 的实际类型
- ZKM 的字符串/流程可能叠加多种技术，先按 zkm 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
