---
disable-model-invocation: true
name: hs-java-re-java-deobfuscator-java-deobfuscator-proguard-native-jni-skill
description: "[JAVA-DEOBFUSCATOR] Native(JNI) 层配合分析 处理 PROGUARD 混淆 —— Java Agent Hook｜# [JAVA-DEOBFUSCATOR] Native(JNI) 层配合分析 处理 PROGUARD 混淆 —— Java Agent Hook"
metadata:
  tags: "java-deobfuscator,native,jni,层配合分析,处理,proguard,混淆,——,java,agent,hook,java-re,java-deobfuscator-proguard-native-jni,skill,md"
  category: "java-re"
---

# [JAVA-DEOBFUSCATOR] Native(JNI) 层配合分析 处理 PROGUARD 混淆 —— Java Agent Hook

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（PROGUARD）
识别特征：类名变 a/b/c，方法名 a()；无字符串加密；可能附 mapping.txt
能力构成：仅名字混淆 + 内联/裁剪（标准配置无加密）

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
- 该目标类型优先工具：jadx / fernflower（本工具 java-deobfuscator 作辅助/对比）

## 三、Native(JNI) 层配合分析 处理方案
1. 定位：jadx 里搜 native 方法与 System.loadLibrary('xxx')
2. ghidra 打开对应 .so/.dll，按 JNI 导出名（Java_包名_类名_方法名）定位实现
3. JNI 数据流：jstring→GetStringUTFChars、jbyteArray→GetByteArrayElements 附近就是真实逻辑
4. Java 层与 Native 层往返：native 回调 Java（CallVoidMethod）→ 回 jadx 找回调目标类

## 四、防坑清单
- 导出名可能 RegisterNatives 动态注册（搜 JNI_OnLoad）→ 静态名对不上，要在 JNI_OnLoad 里找映射表
- PROGUARD 的字符串/流程可能叠加多种技术，先按 proguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
