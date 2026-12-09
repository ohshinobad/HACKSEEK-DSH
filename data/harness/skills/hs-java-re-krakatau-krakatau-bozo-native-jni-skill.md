---
disable-model-invocation: true
name: hs-java-re-krakatau-krakatau-bozo-native-jni-skill
description: "[KRAKATAU] Native(JNI) 层配合分析 处理 BOZO 混淆 —— Patch 修改｜# [KRAKATAU] Native(JNI) 层配合分析 处理 BOZO 混淆 —— Patch 修改"
metadata:
  tags: "krakatau,native,jni,层配合分析,处理,bozo,混淆,——,patch,修改,java-re,krakatau-bozo-native-jni,skill,md"
  category: "java-re"
---

# [KRAKATAU] Native(JNI) 层配合分析 处理 BOZO 混淆 —— Patch 修改

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

## 一、混淆器特征（BOZO）
识别特征：Bozo/JNode 系：入口类加密、JAR 自定义加载器启动
能力构成：类加密（运行时解密 class）

## 二、KRAKATAU 工具用法
```
python krakatau/disassemble.py -r obf.jar -o asm_out
```
```
python krakatau/assemble.py -r asm_out -out rebuilt.jar
```
- 强项：字节码级精确反汇编/汇编；绕过反编译器毒化的唯一可靠手段
- 强项：可手工修复 invalid bytecode 后重新汇编
- 局限：输出是汇编不是 Java；工作量大
- 关键参数/技巧：反编译器全部报错时走这条路：disassemble → 手修 → assemble
- 该目标类型优先工具：jadx / java-deobfuscator（本工具 krakatau 作辅助/对比）

## 三、Native(JNI) 层配合分析 处理方案
1. 定位：jadx 里搜 native 方法与 System.loadLibrary('xxx')
2. ghidra 打开对应 .so/.dll，按 JNI 导出名（Java_包名_类名_方法名）定位实现
3. JNI 数据流：jstring→GetStringUTFChars、jbyteArray→GetByteArrayElements 附近就是真实逻辑
4. Java 层与 Native 层往返：native 回调 Java（CallVoidMethod）→ 回 jadx 找回调目标类

## 四、防坑清单
- 导出名可能 RegisterNatives 动态注册（搜 JNI_OnLoad）→ 静态名对不上，要在 JNI_OnLoad 里找映射表
- BOZO 的字符串/流程可能叠加多种技术，先按 bozo 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
