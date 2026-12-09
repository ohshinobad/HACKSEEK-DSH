---
disable-model-invocation: true
name: hs-java-re-jd-gui-jd-gui-yguard-control-flow-skill
description: "[JD-GUI] 控制流平坦化还原 处理 YGUARD 混淆 —— 静态分析｜# [JD-GUI] 控制流平坦化还原 处理 YGUARD 混淆 —— 静态分析"
metadata:
  tags: "jd-gui,控制流平坦化还原,处理,yguard,混淆,——,静态分析,java-re,jd-gui-yguard-control-flow,skill,md"
  category: "java-re"
---

# [JD-GUI] 控制流平坦化还原 处理 YGUARD 混淆 —— 静态分析

场景适配：桌面 JAR：入口看 manifest Main-Class；GUI 事件链是业务入口
建议工作模式：全程不运行目标：反编译→读码→记录；安全（无执行风险）

## 一、混淆器特征（YGUARD）
识别特征：yGuard：名字混淆为主，log 里有 yguard 字样，无流程混淆
能力构成：名字混淆 + 严格裁剪

## 二、JD-GUI 工具用法
```
jd-gui obf.jar   # GUI 浏览；File→Save All Sources 导出
```
- 强项：上手最快，浏览小工具
- 局限：对混淆还原力最弱、易崩
- 关键参数/技巧：只做快速浏览；导出失败时换 cfr/procyon

## 三、控制流平坦化还原 处理方案
1. 识别特征：方法体中心 switch(state){case...} + while(true)，变量为状态机
2. 方案A 工具：java-deobfuscator / JEB 反混淆引擎自动还原（对 ZKM 效果参差，试多条路径）
3. 方案B 手工：按 state 转移图画出执行序 → 按序拼接分支 → 重构为 if/while
4. 方案C 验证式还原：改写成等价逻辑后，用随机输入对比原程序与还原程序的输出（一致性测试）

## 四、防坑清单
- 状态可能由异常路径修改（try/catch 控制流）→ 静态分析会漏分支；用运行时插桩（打印 state 序列）辅助
- YGUARD 的字符串/流程可能叠加多种技术，先按 yguard 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
