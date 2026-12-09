---
disable-model-invocation: true
name: hs-java-re-cfr-cfr-plain-native-jni-skill
description: "[CFR] Native(JNI) 层配合分析 处理 PLAIN 混淆 —— 动态调试｜# [CFR] Native(JNI) 层配合分析 处理 PLAIN 混淆 —— 动态调试"
metadata:
  tags: "cfr,native,jni,层配合分析,处理,plain,混淆,——,动态调试,java-re,cfr-plain-native-jni,skill,md"
  category: "java-re"
---

# [CFR] Native(JNI) 层配合分析 处理 PLAIN 混淆 —— 动态调试

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：IDEA Remote JVM attach（目标加 -agentlib:jdwp=transport=dt_socket,server=y,suspend=n,address=5005）；断点落在关键分支看真实数据

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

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
- 该目标类型优先工具：jadx / java-deobfuscator（本工具 cfr 作辅助/对比）

## 三、Native(JNI) 层配合分析 处理方案
1. 定位：jadx 里搜 native 方法与 System.loadLibrary('xxx')
2. ghidra 打开对应 .so/.dll，按 JNI 导出名（Java_包名_类名_方法名）定位实现
3. JNI 数据流：jstring→GetStringUTFChars、jbyteArray→GetByteArrayElements 附近就是真实逻辑
4. Java 层与 Native 层往返：native 回调 Java（CallVoidMethod）→ 回 jadx 找回调目标类

## 四、防坑清单
- 导出名可能 RegisterNatives 动态注册（搜 JNI_OnLoad）→ 静态名对不上，要在 JNI_OnLoad 里找映射表
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
