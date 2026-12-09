---
disable-model-invocation: true
name: hs-java-re-jd-gui-jd-gui-stringer-reflection-skill
description: "[JD-GUI] 反射调用还原 处理 STRINGER 混淆 —— 源码工程重建｜# [JD-GUI] 反射调用还原 处理 STRINGER 混淆 —— 源码工程重建"
metadata:
  tags: "jd-gui,反射调用还原,处理,stringer,混淆,——,源码工程重建,java-re,jd-gui-stringer-reflection,skill,md"
  category: "java-re"
---

# [JD-GUI] 反射调用还原 处理 STRINGER 混淆 —— 源码工程重建

场景适配：桌面 JAR：入口看 manifest Main-Class；GUI 事件链是业务入口
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（STRINGER）
识别特征：Stringer：重壳（资源加密+完整性+反调试）、启动类有大量 native 触发
能力构成：多层壳 + 运行时解密（内存中才见真字符串）

## 二、JD-GUI 工具用法
```
jd-gui obf.jar   # GUI 浏览；File→Save All Sources 导出
```
- 强项：上手最快，浏览小工具
- 局限：对混淆还原力最弱、易崩
- 关键参数/技巧：只做快速浏览；导出失败时换 cfr/procyon

## 三、反射调用还原 处理方案
1. 识别：大量 Class.forName('xxx') / getMethod('yyy') —— 混淆器把直接调用改反射
2. 收集：hook Class.forName/getMethod 打印所有反射目标（运行时最全）
3. 静态整理：jadx 搜索反射调用点，结合字符串还原后的明文整理成直接调用表
4. 替换：AST/ASM 把反射调用改回直接调用 → 逻辑立刻可读

## 四、防坑清单
- 反射参数本身被字符串加密 → 必须先还原字符串；返回类型未知时用运行时 dump 的实际类型
- STRINGER 的字符串/流程可能叠加多种技术，先按 stringer 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
