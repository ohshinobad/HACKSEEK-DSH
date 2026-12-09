---
disable-model-invocation: true
name: hs-java-re-jd-gui-jd-gui-allatori-string-decrypt-skill
description: "[JD-GUI] 字符串加密还原 处理 ALLATORI 混淆 —— Java Agent Hook｜# [JD-GUI] 字符串加密还原 处理 ALLATORI 混淆 —— Java Agent Hook"
metadata:
  tags: "jd-gui,字符串加密还原,处理,allatori,混淆,——,java,agent,hook,java-re,jd-gui-allatori-string-decrypt,skill,md"
  category: "java-re"
---

# [JD-GUI] 字符串加密还原 处理 ALLATORI 混淆 —— Java Agent Hook

场景适配：Spring WAR：入口 web.xml/注解扫描；配置文件（application*.yml）常藏密钥
建议工作模式：自写 agent（premain/agentmain + Instrumentation）批量改字节码：hook 解密方法返回值、trace 方法调用、dump 已加载类

## 一、混淆器特征（ALLATORI）
识别特征：jar 内有 Allatori.class / Decrypt 类；manifest/日志有 allatori 字样；字符串经静态解密方法
能力构成：字符串加密（随机解密方法）+ 流程混淆 + 名字混淆 + 水印

## 二、JD-GUI 工具用法
```
jd-gui obf.jar   # GUI 浏览；File→Save All Sources 导出
```
- 强项：上手最快，浏览小工具
- 局限：对混淆还原力最弱、易崩
- 关键参数/技巧：只做快速浏览；导出失败时换 cfr/procyon

## 三、字符串加密还原 处理方案
1. 定位解密方法：全局搜 byte[]/XOR/ClassLoader.defineClass 的静态方法（jadx 搜索 decrypt/decode/`Class.forName`）
2. 方案A 静态：确认解密类无外部依赖 → 写 driver 直接调用解密方法批量解密（java-deobfuscator string-decrypter）
3. 方案B 运行时：解密类自校验/带 native → Java Agent 在该方法 return 处插桩 dump 明文，或 attach 调试器断点拿返回值
4. 替换回写：把解密调用替换为明文字面量（ASM/JavaDeobfuscator）→ 重新反编译

## 四、防坑清单
- 解密方法可能对调用处字节码校验（防替换）→ 先 patch 校验再替换；多次解密嵌套（字符串套字符串）要迭代到不动点
- ALLATORI 的字符串/流程可能叠加多种技术，先按 allatori 策略清一层再评估下一层
- 所有 patch 前备份原 JAR；改完做行为一致性验证（同输入对比输出）
- 反编译结果与本技能描述冲突时，以字节码/运行时实测为准，并把差异记入学习记忆

## 五、验证标准
- 还原产物可通过编译或可被再次反编译且逻辑一致
- 关键结论（密钥/校验点/协议字段）均有命令级证据（输出原文）
