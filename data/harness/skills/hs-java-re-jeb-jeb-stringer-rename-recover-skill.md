---
disable-model-invocation: true
name: hs-java-re-jeb-jeb-stringer-rename-recover-skill
description: "[JEB] 类名/方法名混淆还原 处理 STRINGER 混淆 —— Java Agent Hook｜# [JEB] 类名/方法名混淆还原 处理 STRINGER 混淆 —— Java Agent Hook"
metadata:
  tags: "jeb,类名,方法名混淆还原,处理,stringer,混淆,——,java,agent,hook,java-re,jeb-stringer-rename-recover,skill,md"
  category: "java-re"
---

# [JEB] 类名/方法名混淆还原 处理 STRINGER 混淆 —— Java Agent Hook

场景适配：Bukkit/插件：plugin.yml 定入口类；事件监听器注册链是核心
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（STRINGER）
识别特征：Stringer：重壳（资源加密+完整性+反调试）、启动类有大量 native 触发
能力构成：多层壳 + 运行时解密（内存中才见真字符串）

## 二、JEB 工具用法
```
jeb_client.jar   # 商业：AST 级反混淆引擎，可写 python 脚本批处理
```
- 强项：内置反混淆引擎（控制流/字符串）；脚本 API 批量还原
- 局限：商业授权
- 关键参数/技巧：重度混淆（Stringer/DashO）时 JEB 比 free 工具强一档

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
