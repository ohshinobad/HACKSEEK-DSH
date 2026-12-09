---
disable-model-invocation: true
name: hs-java-re-krakatau-krakatau-plain-control-flow-skill
description: "[KRAKATAU] 控制流平坦化还原 处理 PLAIN 混淆 —— Java Agent Hook｜# [KRAKATAU] 控制流平坦化还原 处理 PLAIN 混淆 —— Java Agent Hook"
metadata:
  tags: "krakatau,控制流平坦化还原,处理,plain,混淆,——,java,agent,hook,java-re,krakatau-plain-control-flow,skill,md"
  category: "java-re"
---

# [KRAKATAU] 控制流平坦化还原 处理 PLAIN 混淆 —— Java Agent Hook

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

## 二、KRAKATAU 工具用法
```
python krakatau/disassemble.py -r obf.jar -o asm_out
```
```
python krakatau/assemble.py -r asm_out -out rebuilt.jar
```
- 强项：字节码级精确反汇编/汇编；绕过反编译器毒化的唯一可靠手段
- 强项：可手工修复 invalid bytecode 后重新汇编
- 局限：输出是汇编不是 Java；工作量大
- 关键参数/技巧：反编译器全部报错时走这条路：disassemble → 手修 → assemble

## 三、控制流平坦化还原 处理方案
1. 识别特征：方法体中心 switch(state){case...} + while(true)，变量为状态机
2. 方案A 工具：java-deobfuscator / JEB 反混淆引擎自动还原（对 ZKM 效果参差，试多条路径）
3. 方案B 手工：按 state 转移图画出执行序 → 按序拼接分支 → 重构为 if/while
4. 方案C 验证式还原：改写成等价逻辑后，用随机输入对比原程序与还原程序的输出（一致性测试）

## 四、防坑清单
- 状态可能由异常路径修改（try/catch 控制流）→ 静态分析会漏分支；用运行时插桩（打印 state 序列）辅助
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
