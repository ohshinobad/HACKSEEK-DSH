---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-allatori-anti-debug-skill
description: "[PROCYON] 反调试/反Hook 绕过 处理 ALLATORI 混淆 —— Java Agent Hook｜# [PROCYON] 反调试/反Hook 绕过 处理 ALLATORI 混淆 —— Java Agent Hook"
metadata:
  tags: "procyon,反调试,反hook,绕过,处理,allatori,混淆,——,java,agent,hook,java-re,procyon-allatori-anti-debug,skill,md"
  category: "java-re"
---

# [PROCYON] 反调试/反Hook 绕过 处理 ALLATORI 混淆 —— Java Agent Hook

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（ALLATORI）
识别特征：jar 内有 Allatori.class / Decrypt 类；manifest/日志有 allatori 字样；字符串经静态解密方法
能力构成：字符串加密（随机解密方法）+ 流程混淆 + 名字混淆 + 水印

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
- 该目标类型优先工具：jadx / fernflower（本工具 procyon 作辅助/对比）

## 三、反调试/反Hook 绕过 处理方案
1. 识别：程序检测 IDE 端口(5005)/jstack 存在/agent 参数/System.exit 探测
2. 常见检测点：System.getProperty('javaagent')、Thread 轮询 Debug 标志、文件锁、时间差检测（isDebugged→慢）
3. 绕过：recaf patch 掉检测方法（改返回 true/false）；或 -D 篡改属性；或 agent 预先 hook 检测类
4. 时间差检测：调试断点会超时 → patch 定时器阈值或用无断点的 trace 工具

## 四、防坑清单
- 多层检测互相校验（A 校验 B）→ 找到最终校验汇合点（一个 boolean 汇总方法）一次性绕过
- ALLATORI 的字符串/流程可能叠加多种技术，先按 allatori 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
