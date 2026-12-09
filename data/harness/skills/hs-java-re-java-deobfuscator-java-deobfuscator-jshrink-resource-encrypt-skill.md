---
disable-model-invocation: true
name: hs-java-re-java-deobfuscator-java-deobfuscator-jshrink-resource-encrypt-skill
description: "[JAVA-DEOBFUSCATOR] 资源/配置加密还原 处理 JSHRINK 混淆 —— 密钥/算法定位｜# [JAVA-DEOBFUSCATOR] 资源/配置加密还原 处理 JSHRINK 混淆 —— 密钥/算法定位"
metadata:
  tags: "java-deobfuscator,资源,配置加密还原,处理,jshrink,混淆,——,密钥,算法定位,java-re,java-deobfuscator-jshrink-resource-encrypt,skill,md"
  category: "java-re"
---

# [JAVA-DEOBFUSCATOR] 资源/配置加密还原 处理 JSHRINK 混淆 —— 密钥/算法定位

场景适配：桌面 JAR：入口看 manifest Main-Class；GUI 事件链是业务入口
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、JAVA-DEOBFUSCATOR 工具用法
```
java -jar deobfuscator.jar --input obf.jar --output clean.jar --transform <name>
```
```
常用 transform: number-string-transformer / normalize-transformer / string-decrypter / unwrapper
```
- 强项：开源反混淆专用工具链，按混淆器选 transform 批量清洗
- 局限：每个混淆器需要正确配置 transform 组合
- 关键参数/技巧：ProGuard/yGuard 清洗效果好；ZKM/Allatori 需自定义 decryptor 注册

## 三、资源/配置加密还原 处理方案
1. 识别：配置文件是乱码/二进制（非明文 properties/xml）
2. 定位解密：读资源的类（getResourceAsStream 后紧跟 Cipher/解密方法）
3. 密钥来源排查：硬编码常量 / 类名拼接 / 机器码派生 / 配套解密工具
4. 批量导出：hook 解密函数（或写 driver）把所有资源解密落盘

## 四、防坑清单
- 密钥可能被字符串加密再包一层 → 先做字符串还原再做资源还原；部分资源按需解密（运行时才解）需动态触发
- JSHRINK 的字符串/流程可能叠加多种技术，先按 jshrink 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
