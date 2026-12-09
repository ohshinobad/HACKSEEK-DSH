---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-stringer-full-restore-skill
description: "[PROCYON] 完整源码工程重建 处理 STRINGER 混淆 —— Patch 修改｜# [PROCYON] 完整源码工程重建 处理 STRINGER 混淆 —— Patch 修改"
metadata:
  tags: "procyon,完整源码工程重建,处理,stringer,混淆,——,patch,修改,java-re,procyon-stringer-full-restore,skill,md"
  category: "java-re"
---

# [PROCYON] 完整源码工程重建 处理 STRINGER 混淆 —— Patch 修改

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

## 一、混淆器特征（STRINGER）
识别特征：Stringer：重壳（资源加密+完整性+反调试）、启动类有大量 native 触发
能力构成：多层壳 + 运行时解密（内存中才见真字符串）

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

## 三、完整源码工程重建 处理方案
1. 顺序：先字符串/数字还原 → 再流程还原 → 再重命名 → 最后导出源码
2. jadx --export-gradle 生成 Gradle 工程 → IDEA 打开逐模块修复编译错误
3. 反编译产物修不完是正常的：分层策略 —— 核心逻辑类手修，工具类用反编译产物直接引用（不修）
4. 质量验证：还原源码编译出的 jar 与原 jar 行为一致性测试（相同输入对比输出）

## 四、防坑清单
- 反编译代码可能引用被裁剪的库 → 补依赖（mvnrepository 按类名反查）；不要追求 100% 可编译，追求核心逻辑 100% 可读
- STRINGER 的字符串/流程可能叠加多种技术，先按 stringer 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
