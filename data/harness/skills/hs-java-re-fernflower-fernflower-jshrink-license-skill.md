---
disable-model-invocation: true
name: hs-java-re-fernflower-fernflower-jshrink-license-skill
description: "[FERNFLOWER] License/授权校验定位 处理 JSHRINK 混淆 —— 网络协议还原｜# [FERNFLOWER] License/授权校验定位 处理 JSHRINK 混淆 —— 网络协议还原"
metadata:
  tags: "fernflower,license,授权校验定位,处理,jshrink,混淆,——,网络协议还原,java-re,fernflower-jshrink-license,skill,md"
  category: "java-re"
---

# [FERNFLOWER] License/授权校验定位 处理 JSHRINK 混淆 —— 网络协议还原

场景适配：MC Mod：依赖 mc 版本映射（MCP/Yarn）→ 结合 mapping 反混淆效果极佳；类名混淆常被 mc 映射表直接还原
建议工作模式：hook socket 流（agent 或 wireshark）→ 对比明文；序列化对象抓包用 -Djava.io.debug 类参数辅助

## 一、混淆器特征（JSHRINK）
识别特征：JShrink：单文件壳、字符串轻度加密
能力构成：轻量

## 二、FERNFLOWER 工具用法
```
java -cp fernflower.jar org.jetbrains.java.decompiler.main.decompiler.ConsoleDecompiler -dgs=1 obf.jar out/
```
- 强项：IntelliJ 同内核，还原结构清晰；IDEA 里 attach 直接看反编译
- 局限：参数文档少
- 关键参数/技巧：-dgs=1 保存合成方法；-hdc=0 保留原始属性

## 三、License/授权校验定位 处理方案
1. 入口排查：字符串搜 trial/license/expire/register/activate（字符串还原后效果翻倍）
2. 跟踪校验链：UI 提示 → 校验方法 → 关键 boolean → 全部调用方
3. 验证点模型：日期比较（expire）、机器码（MAC/CPU 派生）、签名验证（公钥常量）、在线激活（URL）
4. 处理路线：patch 返回值（recaf 改字节码）/ 理解算法重签（RSA 校验需换公钥）/ 中间人伪装服务端

## 四、防坑清单
- 校验点常有多处冗余（保存校验+读取校验+启动校验）→ 全链路找齐再 patch，漏一处会闪退；签名校验优先考虑替换公钥而非伪造签名
- JSHRINK 的字符串/流程可能叠加多种技术，先按 jshrink 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
