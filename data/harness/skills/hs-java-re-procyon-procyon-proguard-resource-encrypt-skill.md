---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-proguard-resource-encrypt-skill
description: "[PROCYON] 资源/配置加密还原 处理 PROGUARD 混淆 —— 动态调试｜# [PROCYON] 资源/配置加密还原 处理 PROGUARD 混淆 —— 动态调试"
metadata:
  tags: "procyon,资源,配置加密还原,处理,proguard,混淆,——,动态调试,java-re,procyon-proguard-resource-encrypt,skill,md"
  category: "java-re"
---

# [PROCYON] 资源/配置加密还原 处理 PROGUARD 混淆 —— 动态调试

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（PROGUARD）
识别特征：类名变 a/b/c，方法名 a()；无字符串加密；可能附 mapping.txt
能力构成：仅名字混淆 + 内联/裁剪（标准配置无加密）

## 二、PROCYON 工具用法
```
java -jar procyon-decompiler.jar obf.jar -o out
```
```
java -jar procyon-decompiler.jar -jar obf.jar ClassName
```
- 强项：泛型/内部类/lambda/switch-string 还原质量业界最佳
- 局限：速度一般；对字节码毒化敏感
- 关键参数/技巧：-ea 开启激进分析；配合 --no-lazy-const 处理数字混淆
- 该目标类型优先工具：jadx / java-deobfuscator（本工具 procyon 作辅助/对比）

## 三、资源/配置加密还原 处理方案
1. 识别：配置文件是乱码/二进制（非明文 properties/xml）
2. 定位解密：读资源的类（getResourceAsStream 后紧跟 Cipher/解密方法）
3. 密钥来源排查：硬编码常量 / 类名拼接 / 机器码派生 / 配套解密工具
4. 批量导出：hook 解密函数（或写 driver）把所有资源解密落盘

## 四、防坑清单
- 密钥可能被字符串加密再包一层 → 先做字符串还原再做资源还原；部分资源按需解密（运行时才解）需动态触发
- PROGUARD 的字符串/流程可能叠加多种技术，先按 proguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
