---
disable-model-invocation: true
name: hs-java-re-jeb-jeb-plain-rename-recover-skill
description: "[JEB] 类名/方法名混淆还原 处理 PLAIN 混淆 —— 源码工程重建｜# [JEB] 类名/方法名混淆还原 处理 PLAIN 混淆 —— 源码工程重建"
metadata:
  tags: "jeb,类名,方法名混淆还原,处理,plain,混淆,——,源码工程重建,java-re,jeb-plain-rename-recover,skill,md"
  category: "java-re"
---

# [JEB] 类名/方法名混淆还原 处理 PLAIN 混淆 —— 源码工程重建

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

## 二、JEB 工具用法
```
jeb_client.jar   # 商业：AST 级反混淆引擎，可写 python 脚本批处理
```
- 强项：内置反混淆引擎（控制流/字符串）；脚本 API 批量还原
- 局限：商业授权
- 关键参数/技巧：重度混淆（Stringer/DashO）时 JEB 比 free 工具强一档

## 三、类名/方法名混淆还原 处理方案
1. 有 mapping.txt（proguard）：java -jar retrace.jar mapping.txt stack.txt 逆映射堆栈；批量还原用工具读 mapping 重写 jar
2. 无 mapping：按结构推理 —— 入口(manifest/Main-Class/CLI 参数) → 核心业务(字符串密集) → 库类(特征包名 net.sf.json 等)分层重命名
3. 批量重命名：jadx --deobf 生成可读名；recaf 里手工改关键类；krakatau 汇编级改常量池 name
4. 参考交叉引用：字段类型/调用签名/字符串常量是重命名的最好依据

## 四、防坑清单
- 反射调用类名/方法名的字符串不能盲目重命名（会断反射）→ 全局搜 Class.forName/getMethod 先标注
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
