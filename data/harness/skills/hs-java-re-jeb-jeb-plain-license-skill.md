---
disable-model-invocation: true
name: hs-java-re-jeb-jeb-plain-license-skill
description: "[JEB] License/授权校验定位 处理 PLAIN 混淆 —— Patch 修改｜# [JEB] License/授权校验定位 处理 PLAIN 混淆 —— Patch 修改"
metadata:
  tags: "jeb,license,授权校验定位,处理,plain,混淆,——,patch,修改,java-re,jeb-plain-license,skill,md"
  category: "java-re"
---

# [JEB] License/授权校验定位 处理 PLAIN 混淆 —— Patch 修改

场景适配：服务端 JAR：启动脚本看 JVM 参数（agent/-D 调试入口）；接口层 Controller 即业务入口
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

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

## 三、License/授权校验定位 处理方案
1. 入口排查：字符串搜 trial/license/expire/register/activate（字符串还原后效果翻倍）
2. 跟踪校验链：UI 提示 → 校验方法 → 关键 boolean → 全部调用方
3. 验证点模型：日期比较（expire）、机器码（MAC/CPU 派生）、签名验证（公钥常量）、在线激活（URL）
4. 处理路线：patch 返回值（recaf 改字节码）/ 理解算法重签（RSA 校验需换公钥）/ 中间人伪装服务端

## 四、防坑清单
- 校验点常有多处冗余（保存校验+读取校验+启动校验）→ 全链路找齐再 patch，漏一处会闪退；签名校验优先考虑替换公钥而非伪造签名
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
