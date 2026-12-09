---
disable-model-invocation: true
name: hs-java-re-jadx-jadx-zkm-resource-encrypt-skill
description: "[JADX] 资源/配置加密还原 处理 ZKM 混淆 —— Java Agent Hook｜# [JADX] 资源/配置加密还原 处理 ZKM 混淆 —— Java Agent Hook"
metadata:
  tags: "jadx,资源,配置加密还原,处理,zkm,混淆,——,java,agent,hook,java-re,jadx-zkm-resource-encrypt,skill,md"
  category: "java-re"
---

# [JADX] 资源/配置加密还原 处理 ZKM 混淆 —— Java Agent Hook

场景适配：服务端 JAR：启动脚本看 JVM 参数（agent/-D 调试入口）；接口层 Controller 即业务入口
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（ZKM）
识别特征：Zelix KlassMaster：流程极度平坦化、字符串自研加密、有 'ZKM' 痕迹；方法体全是 switch-state
能力构成：控制流平坦化天花板 + 字符串加密 + 死代码插入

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

## 三、资源/配置加密还原 处理方案
1. 识别：配置文件是乱码/二进制（非明文 properties/xml）
2. 定位解密：读资源的类（getResourceAsStream 后紧跟 Cipher/解密方法）
3. 密钥来源排查：硬编码常量 / 类名拼接 / 机器码派生 / 配套解密工具
4. 批量导出：hook 解密函数（或写 driver）把所有资源解密落盘

## 四、防坑清单
- 密钥可能被字符串加密再包一层 → 先做字符串还原再做资源还原；部分资源按需解密（运行时才解）需动态触发
- ZKM 的字符串/流程可能叠加多种技术，先按 zkm 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
