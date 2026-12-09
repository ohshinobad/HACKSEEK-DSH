---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-yguard-number-encrypt-skill
description: "[JADX] 数字常量混淆 处理 YGUARD 混淆 —— 密钥/算法定位｜# [JADX] 数字常量混淆 处理 YGUARD 混淆 —— 密钥/算法定位"
metadata:
  tags: "jadx,数字常量混淆,处理,yguard,混淆,——,密钥,算法定位,java-re,jadx-yguard-number-encrypt,skill,md"
  category: "java-re"
---

# [JADX] 数字常量混淆 处理 YGUARD 混淆 —— 密钥/算法定位

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（YGUARD）
识别特征：yGuard：名字混淆为主，log 里有 yguard 字样，无流程混淆
能力构成：名字混淆 + 严格裁剪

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

## 三、数字常量混淆 处理方案
1. 识别：代码里全是 0x5A3F1E2D 式异或组合，真实常量被算式表达
2. 方案A：procyon --no-lazy-const / java-deobfuscator number-string-transformer 直接化简
3. 方案B：手工 — 常量折叠：把算式求值替换为结果（int 溢出注意按 32 位回绕）
4. 典型模式：a^b、(a<<x)|b、查表 int[] → 表本身也是混淆物需先还原表

## 四、防坑清单
- 浮点常量按 IEEE754 位模式存储（Float.intBitsToFloat）→ 求值时用位模式不是十进制
- YGUARD 的字符串/流程可能叠加多种技术，先按 yguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
