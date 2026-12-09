---
disable-model-invocation: true
name: hs-java-re-dex2jar-dex2jar-dasho-number-encrypt-skill
description: "[DEX2JAR] 数字常量混淆 处理 DASHO 混淆 —— Patch 修改｜# [DEX2JAR] 数字常量混淆 处理 DASHO 混淆 —— Patch 修改"
metadata:
  tags: "dex2jar,数字常量混淆,处理,dasho,混淆,——,patch,修改,java-re,dex2jar-dasho-number-encrypt,skill,md"
  category: "java-re"
---

# [DEX2JAR] 数字常量混淆 处理 DASHO 混淆 —— Patch 修改

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

## 一、混淆器特征（DASHO）
识别特征：Preverifier 痕迹、字符串与流程双重加密、常有运行时完整性校验（自改字节码）
能力构成：字符串+流程+完整性自检（检测到调试器/修改会走假分支）

## 二、DEX2JAR 工具用法
```
d2j-dex2jar.bat classes.dex -o app.jar   # APK→JAR 后交给 cfr/procyon
```
- 强项：把 APK 的 DEX 转 JAR，接通所有 Java 反编译工具
- 局限：转换有损；复杂 APK 优先直接 jadx
- 关键参数/技巧：jadx 失败时 dex2jar+cfr 是备用路线
- 该目标类型优先工具：jadx / fernflower（本工具 dex2jar 作辅助/对比）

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
