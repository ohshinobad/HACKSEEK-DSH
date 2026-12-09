---
disable-model-invocation: true
name: hs-java-re-bytecode-viewer-bytecode-viewer-plain-resource-encrypt-skill
description: "[BYTECODE-VIEWER] 资源/配置加密还原 处理 PLAIN 混淆 —— 源码工程重建｜# [BYTECODE-VIEWER] 资源/配置加密还原 处理 PLAIN 混淆 —— 源码工程重建"
metadata:
  tags: "bytecode-viewer,资源,配置加密还原,处理,plain,混淆,——,源码工程重建,java-re,bytecode-viewer-plain-resource-encrypt,skill,md"
  category: "java-re"
---

# [BYTECODE-VIEWER] 资源/配置加密还原 处理 PLAIN 混淆 —— 源码工程重建

场景适配：桌面 JAR：入口看 manifest Main-Class；GUI 事件链是业务入口
建议工作模式：全量反编译→修编译错误→分层重构；以行为一致为验收标准

## 一、混淆器特征（PLAIN）
识别特征：普通构建：无混淆痕迹，类名语义完整
能力构成：无对抗，直接分析

## 二、BYTECODE-VIEWER 工具用法
```
java -jar bytecode-viewer.jar   # 内置多引擎同屏对比（cfr/procyon/fernflower）
```
- 强项：三引擎并排对比，一眼看出哪个引擎对该类还原最好
- 局限：GUI 工具，不便脚本化
- 关键参数/技巧：拿不准用哪个反编译器时先用它对比

## 三、资源/配置加密还原 处理方案
1. 识别：配置文件是乱码/二进制（非明文 properties/xml）
2. 定位解密：读资源的类（getResourceAsStream 后紧跟 Cipher/解密方法）
3. 密钥来源排查：硬编码常量 / 类名拼接 / 机器码派生 / 配套解密工具
4. 批量导出：hook 解密函数（或写 driver）把所有资源解密落盘

## 四、防坑清单
- 密钥可能被字符串加密再包一层 → 先做字符串还原再做资源还原；部分资源按需解密（运行时才解）需动态触发
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
