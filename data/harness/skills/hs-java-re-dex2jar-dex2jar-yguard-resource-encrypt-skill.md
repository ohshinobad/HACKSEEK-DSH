---
disable-model-invocation: true
name: hs-java-re-dex2jar-dex2jar-yguard-resource-encrypt-skill
description: "[DEX2JAR] 资源/配置加密还原 处理 YGUARD 混淆 —— 动态调试｜# [DEX2JAR] 资源/配置加密还原 处理 YGUARD 混淆 —— 动态调试"
metadata:
  tags: "dex2jar,资源,配置加密还原,处理,yguard,混淆,——,动态调试,java-re,dex2jar-yguard-resource-encrypt,skill,md"
  category: "java-re"
---

# [DEX2JAR] 资源/配置加密还原 处理 YGUARD 混淆 —— 动态调试

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（YGUARD）
识别特征：yGuard：名字混淆为主，log 里有 yguard 字样，无流程混淆
能力构成：名字混淆 + 严格裁剪

## 二、DEX2JAR 工具用法
```
d2j-dex2jar.bat classes.dex -o app.jar   # APK→JAR 后交给 cfr/procyon
```
- 强项：把 APK 的 DEX 转 JAR，接通所有 Java 反编译工具
- 局限：转换有损；复杂 APK 优先直接 jadx
- 关键参数/技巧：jadx 失败时 dex2jar+cfr 是备用路线

## 三、资源/配置加密还原 处理方案
1. 识别：配置文件是乱码/二进制（非明文 properties/xml）
2. 定位解密：读资源的类（getResourceAsStream 后紧跟 Cipher/解密方法）
3. 密钥来源排查：硬编码常量 / 类名拼接 / 机器码派生 / 配套解密工具
4. 批量导出：hook 解密函数（或写 driver）把所有资源解密落盘

## 四、防坑清单
- 密钥可能被字符串加密再包一层 → 先做字符串还原再做资源还原；部分资源按需解密（运行时才解）需动态触发
- YGUARD 的字符串/流程可能叠加多种技术，先按 yguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
