---
disable-model-invocation: true
name: hs-java-re-ghidra-ghidra-stringer-anti-debug-skill
description: "[GHIDRA] 反调试/反Hook 绕过 处理 STRINGER 混淆 —— 动态调试｜# [GHIDRA] 反调试/反Hook 绕过 处理 STRINGER 混淆 —— 动态调试"
metadata:
  tags: "ghidra,反调试,反hook,绕过,处理,stringer,混淆,——,动态调试,java-re,ghidra-stringer-anti-debug,skill,md"
  category: "java-re"
---

# [GHIDRA] 反调试/反Hook 绕过 处理 STRINGER 混淆 —— 动态调试

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（STRINGER）
识别特征：Stringer：重壳（资源加密+完整性+反调试）、启动类有大量 native 触发
能力构成：多层壳 + 运行时解密（内存中才见真字符串）

## 二、GHIDRA 工具用法
```
analyzeHeadless proj -import libnative.so -postScript DecompileAll.java
```
- 强项：JNI/native 库（.so/.dll）反编译；Java 层+Native 层联合分析
- 局限：只管 native；Java 层另有工具
- 关键参数/技巧：关键校验藏在 .so 里时：jadx 看 Java 层调用的 JNI 方法名 → ghidra 搜导出函数

## 三、反调试/反Hook 绕过 处理方案
1. 识别：程序检测 IDE 端口(5005)/jstack 存在/agent 参数/System.exit 探测
2. 常见检测点：System.getProperty('javaagent')、Thread 轮询 Debug 标志、文件锁、时间差检测（isDebugged→慢）
3. 绕过：recaf patch 掉检测方法（改返回 true/false）；或 -D 篡改属性；或 agent 预先 hook 检测类
4. 时间差检测：调试断点会超时 → patch 定时器阈值或用无断点的 trace 工具

## 四、防坑清单
- 多层检测互相校验（A 校验 B）→ 找到最终校验汇合点（一个 boolean 汇总方法）一次性绕过
- STRINGER 的字符串/流程可能叠加多种技术，先按 stringer 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
