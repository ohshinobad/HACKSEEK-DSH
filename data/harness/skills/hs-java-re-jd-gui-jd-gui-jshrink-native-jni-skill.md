---
disable-model-invocation: true
name: hs-java-re-jd-gui-jd-gui-jshrink-native-jni-skill
description: "[JD-GUI] Native(JNI) 层配合分析 处理 JSHRINK 混淆 —— 密钥/算法定位｜# [JD-GUI] Native(JNI) 层配合分析 处理 JSHRINK 混淆 —— 密钥/算法定位"
metadata:
  tags: "jd-gui,native,jni,层配合分析,处理,jshrink,混淆,——,密钥,算法定位,java-re,jd-gui-jshrink-native-jni,skill,md"
  category: "java-re"
---

# [JD-GUI] Native(JNI) 层配合分析 处理 JSHRINK 混淆 —— 密钥/算法定位

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、JD-GUI 工具用法
```
jd-gui obf.jar   # GUI 浏览；File→Save All Sources 导出
```
- 强项：上手最快，浏览小工具
- 局限：对混淆还原力最弱、易崩
- 关键参数/技巧：只做快速浏览；导出失败时换 cfr/procyon
- 该目标类型优先工具：jadx / java-deobfuscator（本工具 jd-gui 作辅助/对比）

## 三、Native(JNI) 层配合分析 处理方案
1. 定位：jadx 里搜 native 方法与 System.loadLibrary('xxx')
2. ghidra 打开对应 .so/.dll，按 JNI 导出名（Java_包名_类名_方法名）定位实现
3. JNI 数据流：jstring→GetStringUTFChars、jbyteArray→GetByteArrayElements 附近就是真实逻辑
4. Java 层与 Native 层往返：native 回调 Java（CallVoidMethod）→ 回 jadx 找回调目标类

## 四、防坑清单
- 导出名可能 RegisterNatives 动态注册（搜 JNI_OnLoad）→ 静态名对不上，要在 JNI_OnLoad 里找映射表
- JSHRINK 的字符串/流程可能叠加多种技术，先按 jshrink 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
