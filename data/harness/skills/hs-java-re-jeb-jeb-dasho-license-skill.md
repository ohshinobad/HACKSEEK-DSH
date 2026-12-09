---
disable-model-invocation: true
name: hs-java-re-jeb-jeb-dasho-license-skill
description: "[JEB] License/授权校验定位 处理 DASHO 混淆 —— 源码工程重建｜# [JEB] License/授权校验定位 处理 DASHO 混淆 —— 源码工程重建"
metadata:
  tags: "jeb,license,授权校验定位,处理,dasho,混淆,——,源码工程重建,java-re,jeb-dasho-license,skill,md"
  category: "java-re"
---

# [JEB] License/授权校验定位 处理 DASHO 混淆 —— 源码工程重建

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（DASHO）
识别特征：Preverifier 痕迹、字符串与流程双重加密、常有运行时完整性校验（自改字节码）
能力构成：字符串+流程+完整性自检（检测到调试器/修改会走假分支）

## 二、JEB 工具用法
```
jeb_client.jar   # 商业：AST 级反混淆引擎，可写 python 脚本批处理
```
- 强项：内置反混淆引擎（控制流/字符串）；脚本 API 批量还原
- 局限：商业授权
- 关键参数/技巧：重度混淆（Stringer/DashO）时 JEB 比 free 工具强一档

## 三、License/授权校验定位 处理方案
1. 入口排查：字符串搜 trial/license/expire/register/activate（字符串还原后效果翻倍）
2. 跟踪校验链：UI 提示 → 校验方法 → 关键 boolean → 全部调用方
3. 验证点模型：日期比较（expire）、机器码（MAC/CPU 派生）、签名验证（公钥常量）、在线激活（URL）
4. 处理路线：patch 返回值（recaf 改字节码）/ 理解算法重签（RSA 校验需换公钥）/ 中间人伪装服务端

## 四、防坑清单
- 校验点常有多处冗余（保存校验+读取校验+启动校验）→ 全链路找齐再 patch，漏一处会闪退；签名校验优先考虑替换公钥而非伪造签名
- DASHO 的字符串/流程可能叠加多种技术，先按 dasho 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
