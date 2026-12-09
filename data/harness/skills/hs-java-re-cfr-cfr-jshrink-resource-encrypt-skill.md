---
disable-model-invocation: true
name: hs-java-re-cfr-cfr-jshrink-resource-encrypt-skill
description: "[CFR] 资源/配置加密还原 处理 JSHRINK 混淆 —— 密钥/算法定位｜# [CFR] 资源/配置加密还原 处理 JSHRINK 混淆 —— 密钥/算法定位"
metadata:
  tags: "cfr,资源,配置加密还原,处理,jshrink,混淆,——,密钥,算法定位,java-re,cfr-jshrink-resource-encrypt,skill,md"
  category: "java-re"
---

# [CFR] 资源/配置加密还原 处理 JSHRINK 混淆 —— 密钥/算法定位

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、CFR 工具用法
```
java -jar cfr.jar obf.jar --outputdir out
```
```
java -jar cfr.jar obf.jar --analysetype true --decodeenumswitch false
```
- 强项：单类快速反编译、语法还原质量高、参数可精细关各种语法糖还原
- 局限：不支持项目级重建；对异常/锁结构混淆需调参
- 关键参数/技巧：--recovertypeclash true 处理类型冲突；单个混淆类快速看逻辑选它最快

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
