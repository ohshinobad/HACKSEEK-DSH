---
disable-model-invocation: true
name: hs-java-re-bytecode-viewer-bytecode-viewer-stringer-poison-skill
description: "[BYTECODE-VIEWER] 反编译器毒化处理 处理 STRINGER 混淆 —— 静态分析｜# [BYTECODE-VIEWER] 反编译器毒化处理 处理 STRINGER 混淆 —— 静态分析"
metadata:
  tags: "bytecode-viewer,反编译器毒化处理,处理,stringer,混淆,——,静态分析,java-re,bytecode-viewer-stringer-poison,skill,md"
  category: "java-re"
---

# [BYTECODE-VIEWER] 反编译器毒化处理 处理 STRINGER 混淆 —— 静态分析

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：全程不运行目标：反编译→读码→记录；安全（无执行风险）

## 一、混淆器特征（STRINGER）
识别特征：Stringer：重壳（资源加密+完整性+反调试）、启动类有大量 native 触发
能力构成：多层壳 + 运行时解密（内存中才见真字符串）

## 二、BYTECODE-VIEWER 工具用法
```
java -jar bytecode-viewer.jar   # 内置多引擎同屏对比（cfr/procyon/fernflower）
```
- 强项：三引擎并排对比，一眼看出哪个引擎对该类还原最好
- 局限：GUI 工具，不便脚本化
- 关键参数/技巧：拿不准用哪个反编译器时先用它对比

## 三、反编译器毒化处理 处理方案
1. 识别：某类在 cfr/procyon/jadx 全部报错或输出假逻辑（毒化返回误导代码）
2. 方案A：krakatau 反汇编 → 人工审计字节码（重点 checkcast/异常表/堆栈形状陷阱）→ 修复 → 汇编回去
3. 方案B：recaf 打开看字节码视图（不经过反编译器），直接在字节码层理解逻辑
4. 方案C：跳过毒化类，运行时用 Java Agent dump 真实运行结构 + 调试器单步

## 四、防坑清单
- 毒化常伪造 'if(false) return' 假分支骗反编译器；以字节码为准，不要信反编译输出
- STRINGER 的字符串/流程可能叠加多种技术，先按 stringer 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
