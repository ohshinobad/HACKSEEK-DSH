---
disable-model-invocation: true
name: hs-java-re-krakatau-krakatau-smoke-full-restore-skill
description: "[KRAKATAU] 完整源码工程重建 处理 SMOKE 混淆 —— 密钥/算法定位｜# [KRAKATAU] 完整源码工程重建 处理 SMOKE 混淆 —— 密钥/算法定位"
metadata:
  tags: "krakatau,完整源码工程重建,处理,smoke,混淆,——,密钥,算法定位,java-re,krakatau-smoke-full-restore,skill,md"
  category: "java-re"
---

# [KRAKATAU] 完整源码工程重建 处理 SMOKE 混淆 —— 密钥/算法定位

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（SMOKE）
识别特征：Smoke：字符串加密 + 轻流程混淆
能力构成：中等强度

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

## 三、完整源码工程重建 处理方案
1. 顺序：先字符串/数字还原 → 再流程还原 → 再重命名 → 最后导出源码
2. jadx --export-gradle 生成 Gradle 工程 → IDEA 打开逐模块修复编译错误
3. 反编译产物修不完是正常的：分层策略 —— 核心逻辑类手修，工具类用反编译产物直接引用（不修）
4. 质量验证：还原源码编译出的 jar 与原 jar 行为一致性测试（相同输入对比输出）

## 四、防坑清单
- 反编译代码可能引用被裁剪的库 → 补依赖（mvnrepository 按类名反查）；不要追求 100% 可编译，追求核心逻辑 100% 可读
- SMOKE 的字符串/流程可能叠加多种技术，先按 smoke 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
