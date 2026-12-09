---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-plain-license-skill
description: "[JADX] License/授权校验定位 处理 PLAIN 混淆 —— Patch 修改｜# [JADX] License/授权校验定位 处理 PLAIN 混淆 —— Patch 修改"
metadata:
  tags: "jadx,license,授权校验定位,处理,plain,混淆,——,patch,修改,java-re,jadx-plain-license,skill,md"
  category: "java-re"
---

# [JADX] License/授权校验定位 处理 PLAIN 混淆 —— Patch 修改

场景适配：APK：jadx 直接开；注意多 dex（classes2.dex）；native 层 .so 在 lib/<abi>/
建议工作模式：recaf/krakatau 直接改字节码；改前备份原 JAR；改后做一致性测试确认只影响了目标行为

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

## 二、JADX 工具用法
```
jadx -d out/ target.apk
```
```
jadx --show-bad-code --no-inline-anonymous -d out/ obf.jar
```
```
jadx-gui obf.jar
```
- 强项：APK/DEX 全自动还原、资源+代码一体、可导出 Gradle 工程（--export-gradle）
- 局限：对重度控制流混淆还原Readable度下降；超大JAR内存吃紧（-j 线程数控制）
- 关键参数/技巧：--show-bad-code 输出无法反编译的方法而不是跳过；--deobf 生成可读类名映射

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
