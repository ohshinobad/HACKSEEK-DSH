---
disable-model-invocation: true
name: hs-java-re-recaf-recaf-allatori-control-flow-skill
description: "[RECAF] 控制流平坦化还原 处理 ALLATORI 混淆 —— Patch 修改｜# [RECAF] 控制流平坦化还原 处理 ALLATORI 混淆 —— Patch 修改"
metadata:
  tags: "recaf,控制流平坦化还原,处理,allatori,混淆,——,patch,修改,java-re,recaf-allatori-control-flow,skill,md"
  category: "java-re"
---

# [RECAF] 控制流平坦化还原 处理 ALLATORI 混淆 —— Patch 修改

场景适配：Bukkit/插件：plugin.yml 定入口类；事件监听器注册链是核心
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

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

## 三、控制流平坦化还原 处理方案
1. 识别特征：方法体中心 switch(state){case...} + while(true)，变量为状态机
2. 方案A 工具：java-deobfuscator / JEB 反混淆引擎自动还原（对 ZKM 效果参差，试多条路径）
3. 方案B 手工：按 state 转移图画出执行序 → 按序拼接分支 → 重构为 if/while
4. 方案C 验证式还原：改写成等价逻辑后，用随机输入对比原程序与还原程序的输出（一致性测试）

## 四、防坑清单
- 状态可能由异常路径修改（try/catch 控制流）→ 静态分析会漏分支；用运行时插桩（打印 state 序列）辅助
- ALLATORI 的字符串/流程可能叠加多种技术，先按 allatori 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
