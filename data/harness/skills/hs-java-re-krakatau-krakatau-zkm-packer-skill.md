---
disable-model-invocation: true
name: hs-java-re-krakatau-krakatau-zkm-packer-skill
description: "[KRAKATAU] 加壳/自解密 JAR 处理 处理 ZKM 混淆 —— Java Agent Hook｜# [KRAKATAU] 加壳/自解密 JAR 处理 处理 ZKM 混淆 —— Java Agent Hook"
metadata:
  tags: "krakatau,加壳,自解密,jar,处理,zkm,混淆,——,java,agent,hook,java-re,krakatau-zkm-packer,skill,md"
  category: "java-re"
---

# [KRAKATAU] 加壳/自解密 JAR 处理 处理 ZKM 混淆 —— Java Agent Hook

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（ZKM）
识别特征：Zelix KlassMaster：流程极度平坦化、字符串自研加密、有 'ZKM' 痕迹；方法体全是 switch-state
能力构成：控制流平坦化天花板 + 字符串加密 + 死代码插入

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
- 该目标类型优先工具：jadx / fernflower（本工具 krakatau 作辅助/对比）

## 三、加壳/自解密 JAR 处理 处理方案
1. 识别：JAR 里只有一个加载器类 + 加密资源；直接反编译全是壳
2. 原理：壳类在运行时解密真实 class 并 defineClass
3. 方案A 运行时 dump：Java Agent 遍历所有已加载 Class → 反射拿 resource → 写回 .class（javaagent dump 工具/自写 30 行 agent）
4. 方案B 定位壳的解密函数静态调用（前提：解密不依赖运行时状态）
5. dump 出的 class 组装回 JAR → 常规反编译

## 四、防坑清单
- dump 时机要晚（所有类加载完，如 main 执行后）；类可能延迟加载（点击功能才加载）→ 覆盖所有功能后再 dump
- ZKM 的字符串/流程可能叠加多种技术，先按 zkm 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
