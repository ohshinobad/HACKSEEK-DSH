---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-proguard-rename-recover-skill
description: "[PROCYON] 类名/方法名混淆还原 处理 PROGUARD 混淆 —— 动态调试｜# [PROCYON] 类名/方法名混淆还原 处理 PROGUARD 混淆 —— 动态调试"
metadata:
  tags: "procyon,类名,方法名混淆还原,处理,proguard,混淆,——,动态调试,java-re,procyon-proguard-rename-recover,skill,md"
  category: "java-re"
---

# [PROCYON] 类名/方法名混淆还原 处理 PROGUARD 混淆 —— 动态调试

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（PROGUARD）
识别特征：类名变 a/b/c，方法名 a()；无字符串加密；可能附 mapping.txt
能力构成：仅名字混淆 + 内联/裁剪（标准配置无加密）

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
- 该目标类型优先工具：jadx / java-deobfuscator（本工具 procyon 作辅助/对比）

## 三、类名/方法名混淆还原 处理方案
1. 有 mapping.txt（proguard）：java -jar retrace.jar mapping.txt stack.txt 逆映射堆栈；批量还原用工具读 mapping 重写 jar
2. 无 mapping：按结构推理 —— 入口(manifest/Main-Class/CLI 参数) → 核心业务(字符串密集) → 库类(特征包名 net.sf.json 等)分层重命名
3. 批量重命名：jadx --deobf 生成可读名；recaf 里手工改关键类；krakatau 汇编级改常量池 name
4. 参考交叉引用：字段类型/调用签名/字符串常量是重命名的最好依据

## 四、防坑清单
- 反射调用类名/方法名的字符串不能盲目重命名（会断反射）→ 全局搜 Class.forName/getMethod 先标注
- PROGUARD 的字符串/流程可能叠加多种技术，先按 proguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
