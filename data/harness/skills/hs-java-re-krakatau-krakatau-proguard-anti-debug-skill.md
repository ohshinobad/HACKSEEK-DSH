---
disable-model-invocation: true
name: hs-java-re-krakatau-krakatau-proguard-anti-debug-skill
description: "[KRAKATAU] 反调试/反Hook 绕过 处理 PROGUARD 混淆 —— 源码工程重建｜# [KRAKATAU] 反调试/反Hook 绕过 处理 PROGUARD 混淆 —— 源码工程重建"
metadata:
  tags: "krakatau,反调试,反hook,绕过,处理,proguard,混淆,——,源码工程重建,java-re,krakatau-proguard-anti-debug,skill,md"
  category: "java-re"
---

# [KRAKATAU] 反调试/反Hook 绕过 处理 PROGUARD 混淆 —— 源码工程重建

场景适配：桌面 JAR：入口看 manifest Main-Class；GUI 事件链是业务入口
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（PROGUARD）
识别特征：类名变 a/b/c，方法名 a()；无字符串加密；可能附 mapping.txt
能力构成：仅名字混淆 + 内联/裁剪（标准配置无加密）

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

## 三、反调试/反Hook 绕过 处理方案
1. 识别：程序检测 IDE 端口(5005)/jstack 存在/agent 参数/System.exit 探测
2. 常见检测点：System.getProperty('javaagent')、Thread 轮询 Debug 标志、文件锁、时间差检测（isDebugged→慢）
3. 绕过：recaf patch 掉检测方法（改返回 true/false）；或 -D 篡改属性；或 agent 预先 hook 检测类
4. 时间差检测：调试断点会超时 → patch 定时器阈值或用无断点的 trace 工具

## 四、防坑清单
- 多层检测互相校验（A 校验 B）→ 找到最终校验汇合点（一个 boolean 汇总方法）一次性绕过
- PROGUARD 的字符串/流程可能叠加多种技术，先按 proguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
