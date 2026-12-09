---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-stringer-rename-recover-skill
description: "[JADX] 类名/方法名混淆还原 处理 STRINGER 混淆 —— Java Agent Hook｜# [JADX] 类名/方法名混淆还原 处理 STRINGER 混淆 —— Java Agent Hook"
metadata:
  tags: "jadx,类名,方法名混淆还原,处理,stringer,混淆,——,java,agent,hook,java-re,jadx-stringer-rename-recover,skill,md"
  category: "java-re"
---

# [JADX] 类名/方法名混淆还原 处理 STRINGER 混淆 —— Java Agent Hook

场景适配：桌面 JAR：入口看 manifest Main-Class；GUI 事件链是业务入口
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（STRINGER）
识别特征：Stringer：重壳（资源加密+完整性+反调试）、启动类有大量 native 触发
能力构成：多层壳 + 运行时解密（内存中才见真字符串）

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

## 三、类名/方法名混淆还原 处理方案
1. 有 mapping.txt（proguard）：java -jar retrace.jar mapping.txt stack.txt 逆映射堆栈；批量还原用工具读 mapping 重写 jar
2. 无 mapping：按结构推理 —— 入口(manifest/Main-Class/CLI 参数) → 核心业务(字符串密集) → 库类(特征包名 net.sf.json 等)分层重命名
3. 批量重命名：jadx --deobf 生成可读名；recaf 里手工改关键类；krakatau 汇编级改常量池 name
4. 参考交叉引用：字段类型/调用签名/字符串常量是重命名的最好依据

## 四、防坑清单
- 反射调用类名/方法名的字符串不能盲目重命名（会断反射）→ 全局搜 Class.forName/getMethod 先标注
- STRINGER 的字符串/流程可能叠加多种技术，先按 stringer 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
