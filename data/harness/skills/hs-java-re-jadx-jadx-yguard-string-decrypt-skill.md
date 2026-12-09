---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-yguard-string-decrypt-skill
description: "[JADX] 字符串加密还原 处理 YGUARD 混淆 —— 密钥/算法定位｜# [JADX] 字符串加密还原 处理 YGUARD 混淆 —— 密钥/算法定位"
metadata:
  tags: "jadx,字符串加密还原,处理,yguard,混淆,——,密钥,算法定位,java-re,jadx-yguard-string-decrypt,skill,md"
  category: "java-re"
---

# [JADX] 字符串加密还原 处理 YGUARD 混淆 —— 密钥/算法定位

场景适配：Bukkit/插件：plugin.yml 定入口类；事件监听器注册链是核心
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

## 三、字符串加密还原 处理方案
1. 定位解密方法：全局搜 byte[]/XOR/ClassLoader.defineClass 的静态方法（jadx 搜索 decrypt/decode/`Class.forName`）
2. 方案A 静态：确认解密类无外部依赖 → 写 driver 直接调用解密方法批量解密（java-deobfuscator string-decrypter）
3. 方案B 运行时：解密类自校验/带 native → Java Agent 在该方法 return 处插桩 dump 明文，或 attach 调试器断点拿返回值
4. 替换回写：把解密调用替换为明文字面量（ASM/JavaDeobfuscator）→ 重新反编译

## 四、防坑清单
- 解密方法可能对调用处字节码校验（防替换）→ 先 patch 校验再替换；多次解密嵌套（字符串套字符串）要迭代到不动点
- YGUARD 的字符串/流程可能叠加多种技术，先按 yguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
