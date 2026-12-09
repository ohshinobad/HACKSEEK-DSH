---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-dasho-number-encrypt-skill
description: "[JADX] 数字常量混淆 处理 DASHO 混淆 —— Patch 修改｜# [JADX] 数字常量混淆 处理 DASHO 混淆 —— Patch 修改"
metadata:
  tags: "jadx,数字常量混淆,处理,dasho,混淆,——,patch,修改,java-re,jadx-dasho-number-encrypt,skill,md"
  category: "java-re"
---

# [JADX] 数字常量混淆 处理 DASHO 混淆 —— Patch 修改

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

## 一、混淆器特征（DASHO）
识别特征：Preverifier 痕迹、字符串与流程双重加密、常有运行时完整性校验（自改字节码）
能力构成：字符串+流程+完整性自检（检测到调试器/修改会走假分支）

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
- DASHO 的字符串/流程可能叠加多种技术，先按 dasho 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
