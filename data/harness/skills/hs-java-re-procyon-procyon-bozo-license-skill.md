---
disable-model-invocation: true
name: hs-java-re-procyon-procyon-bozo-license-skill
description: "[PROCYON] License/授权校验定位 处理 BOZO 混淆 —— 静态分析｜# [PROCYON] License/授权校验定位 处理 BOZO 混淆 —— 静态分析"
metadata:
  tags: "procyon,license,授权校验定位,处理,bozo,混淆,——,静态分析,java-re,procyon-bozo-license,skill,md"
  category: "java-re"
---

# [PROCYON] License/授权校验定位 处理 BOZO 混淆 —— 静态分析

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：全程不运行目标：反编译→读码→记录；安全（无执行风险）

## 一、混淆器特征（BOZO）
识别特征：Bozo/JNode 系：入口类加密、JAR 自定义加载器启动
能力构成：类加密（运行时解密 class）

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
- 该目标类型优先工具：jadx / fernflower（本工具 procyon 作辅助/对比）

## 三、License/授权校验定位 处理方案
1. 入口排查：字符串搜 trial/license/expire/register/activate（字符串还原后效果翻倍）
2. 跟踪校验链：UI 提示 → 校验方法 → 关键 boolean → 全部调用方
3. 验证点模型：日期比较（expire）、机器码（MAC/CPU 派生）、签名验证（公钥常量）、在线激活（URL）
4. 处理路线：patch 返回值（recaf 改字节码）/ 理解算法重签（RSA 校验需换公钥）/ 中间人伪装服务端

## 四、防坑清单
- 校验点常有多处冗余（保存校验+读取校验+启动校验）→ 全链路找齐再 patch，漏一处会闪退；签名校验优先考虑替换公钥而非伪造签名
- BOZO 的字符串/流程可能叠加多种技术，先按 bozo 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
