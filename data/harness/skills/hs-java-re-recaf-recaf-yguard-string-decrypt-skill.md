---
disable-model-invocation: true
name: hs-java-re-recaf-recaf-yguard-string-decrypt-skill
description: "[RECAF] 字符串加密还原 处理 YGUARD 混淆 —— 密钥/算法定位｜# [RECAF] 字符串加密还原 处理 YGUARD 混淆 —— 密钥/算法定位"
metadata:
  tags: "recaf,字符串加密还原,处理,yguard,混淆,——,密钥,算法定位,java-re,recaf-yguard-string-decrypt,skill,md"
  category: "java-re"
---

# [RECAF] 字符串加密还原 处理 YGUARD 混淆 —— 密钥/算法定位

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（YGUARD）
识别特征：yGuard：名字混淆为主，log 里有 yguard 字样，无流程混淆
能力构成：名字混淆 + 严格裁剪

## 二、RECAF 工具用法
```
java -jar recaf.jar   # GUI：拖入 JAR，选择类 → 反编译视图 / 字节码视图 / 编辑器
```
- 强项：反编译+字节码编辑+回写 JAR 一体；改 smali 级别字节码最方便
- 局限：编辑复杂类要懂字节码
- 关键参数/技巧：Patch 首选：定位方法 → 覆盖字节码 → Export Program
- 该目标类型优先工具：jadx / fernflower（本工具 recaf 作辅助/对比）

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
