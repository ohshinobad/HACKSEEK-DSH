---
disable-model-invocation: true
name: hs-java-re-jeb-jeb-plain-anti-debug-skill
description: "[JEB] 反调试/反Hook 绕过 处理 PLAIN 混淆 —— 网络协议还原｜# [JEB] 反调试/反Hook 绕过 处理 PLAIN 混淆 —— 网络协议还原"
metadata:
  tags: "jeb,反调试,反hook,绕过,处理,plain,混淆,——,网络协议还原,java-re,jeb-plain-anti-debug,skill,md"
  category: "java-re"
---

# [JEB] 反调试/反Hook 绕过 处理 PLAIN 混淆 —— 网络协议还原

场景适配：游戏客户端：网络协议类（序列化）+ 渲染 hook 点是重点；协议号常为数字混淆物
建议工作模式：hook socket 流（agent 或 wireshark）→ 对比明文；序列化对象抓包用 -Djava.io.debug 类参数辅助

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
- 该目标类型优先工具：jadx / java-deobfuscator（本工具 jeb 作辅助/对比）

## 三、反调试/反Hook 绕过 处理方案
1. 识别：程序检测 IDE 端口(5005)/jstack 存在/agent 参数/System.exit 探测
2. 常见检测点：System.getProperty('javaagent')、Thread 轮询 Debug 标志、文件锁、时间差检测（isDebugged→慢）
3. 绕过：recaf patch 掉检测方法（改返回 true/false）；或 -D 篡改属性；或 agent 预先 hook 检测类
4. 时间差检测：调试断点会超时 → patch 定时器阈值或用无断点的 trace 工具

## 四、防坑清单
- 多层检测互相校验（A 校验 B）→ 找到最终校验汇合点（一个 boolean 汇总方法）一次性绕过
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
