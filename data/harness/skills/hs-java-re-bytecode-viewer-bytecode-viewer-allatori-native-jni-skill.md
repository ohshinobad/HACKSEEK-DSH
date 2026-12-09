---
disable-model-invocation: true
name: hs-java-re-bytecode-viewer-bytecode-viewer-allatori-native-jni-skill
description: "[BYTECODE-VIEWER] Native(JNI) 层配合分析 处理 ALLATORI 混淆 —— 网络协议还原｜# [BYTECODE-VIEWER] Native(JNI) 层配合分析 处理 ALLATORI 混淆 —— 网络协议还原"
metadata:
  tags: "bytecode-viewer,native,jni,层配合分析,处理,allatori,混淆,——,网络协议还原,java-re,bytecode-viewer-allatori-native-jni,skill,md"
  category: "java-re"
---

# [BYTECODE-VIEWER] Native(JNI) 层配合分析 处理 ALLATORI 混淆 —— 网络协议还原

场景适配：服务端 JAR：启动脚本看 JVM 参数（agent/-D 调试入口）；接口层 Controller 即业务入口
建议工作模式：hook socket 流（agent 或 wireshark）→ 对比明文；序列化对象抓包用 -Djava.io.debug 类参数辅助

## 一、混淆器特征（ALLATORI）
识别特征：jar 内有 Allatori.class / Decrypt 类；manifest/日志有 allatori 字样；字符串经静态解密方法
能力构成：字符串加密（随机解密方法）+ 流程混淆 + 名字混淆 + 水印

## 二、BYTECODE-VIEWER 工具用法
```
java -jar bytecode-viewer.jar   # 内置多引擎同屏对比（cfr/procyon/fernflower）
```
- 强项：三引擎并排对比，一眼看出哪个引擎对该类还原最好
- 局限：GUI 工具，不便脚本化
- 关键参数/技巧：拿不准用哪个反编译器时先用它对比

## 三、Native(JNI) 层配合分析 处理方案
1. 定位：jadx 里搜 native 方法与 System.loadLibrary('xxx')
2. ghidra 打开对应 .so/.dll，按 JNI 导出名（Java_包名_类名_方法名）定位实现
3. JNI 数据流：jstring→GetStringUTFChars、jbyteArray→GetByteArrayElements 附近就是真实逻辑
4. Java 层与 Native 层往返：native 回调 Java（CallVoidMethod）→ 回 jadx 找回调目标类

## 四、防坑清单
- 导出名可能 RegisterNatives 动态注册（搜 JNI_OnLoad）→ 静态名对不上，要在 JNI_OnLoad 里找映射表
- ALLATORI 的字符串/流程可能叠加多种技术，先按 allatori 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
