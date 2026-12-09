---
disable-model-invocation: true
name: hs-java-re-recaf-recaf-allatori-poison-skill
description: "[RECAF] 反编译器毒化处理 处理 ALLATORI 混淆 —— 密钥/算法定位｜# [RECAF] 反编译器毒化处理 处理 ALLATORI 混淆 —— 密钥/算法定位"
metadata:
  tags: "recaf,反编译器毒化处理,处理,allatori,混淆,——,密钥,算法定位,java-re,recaf-allatori-poison,skill,md"
  category: "java-re"
---

# [RECAF] 反编译器毒化处理 处理 ALLATORI 混淆 —— 密钥/算法定位

场景适配：服务端 JAR：启动脚本看 JVM 参数（agent/-D 调试入口）；接口层 Controller 即业务入口
建议工作模式：从加密结果倒推：hook Cipher.doFinal / MessageDigest.digest 打印入参出参 → 定位密钥常量与算法

## 一、混淆器特征（ALLATORI）
识别特征：jar 内有 Allatori.class / Decrypt 类；manifest/日志有 allatori 字样；字符串经静态解密方法
能力构成：字符串加密（随机解密方法）+ 流程混淆 + 名字混淆 + 水印

## 二、RECAF 工具用法
```
java -jar recaf.jar   # GUI：拖入 JAR，选择类 → 反编译视图 / 字节码视图 / 编辑器
```
- 强项：反编译+字节码编辑+回写 JAR 一体；改 smali 级别字节码最方便
- 局限：编辑复杂类要懂字节码
- 关键参数/技巧：Patch 首选：定位方法 → 覆盖字节码 → Export Program

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- ALLATORI 的字符串/流程可能叠加多种技术，先按 allatori 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
