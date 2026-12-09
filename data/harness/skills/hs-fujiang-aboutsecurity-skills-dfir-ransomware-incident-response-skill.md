---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-dfir-ransomware-incident-response-skill
description: "Windows 勒索软件应急响应｜Windows 勒索软件应急响应：扩展名与勒索信识别、LockBit/BlackCat/Phobos 指纹、内存与卷影取证、4624/4625/7045/4688 溯源、加密前横向行为、恢复与检测点。 当共享盘出现大批改名文件、发现勒索信、卷影被删或需要评估能否解密时使用此 Skill。"
metadata:
  tags: "windows,勒索软件应急响应,fujiang,aboutsecurity,skills,dfir,ransomware-incident-response,skill,md,扩展名与勒索信识别,lockbit,blackcat,phobos,指纹,内存与卷影取证,4624,4625,7045,4688,溯源"
  category: "fujiang"
---

# Windows 勒索软件应急响应

## 适用判定

| 信号 | 判定 | 下一步 |
|------|------|--------|
| 共享盘出现统一后缀，如 `.abcd`、`.phobos`、`.basta` | 加密已发生 | 立即 Phase 2 止损，再 Phase 1 定性 |
| 目录里出现 `Restore-My-Files.txt`、`RECOVER-*-FILES.txt`、`info.hta` | 勒索信落地，家族可初判 | Phase 1 抓样本 + Phase 4 找入口 |
| 用户报「文件打不开、图标变白、记事本能开」 | 典型加密后表现 | 先确认是否还有进程在加密 |
| `vssadmin list shadows` 返回空且用户确认配过备份 | 卷影被主动删除 | Phase 5 查删除命令的执行记录 |
| 安全日志 1102 / System 104 | 日志被清 | 从 SIEM/转发端取日志，本地已不足以作为依据 |
| 多台主机同时中招且都在同一网段 | 横向移动或域内投递 | Phase 5 查 PsExec/服务创建/共享访问 |
| EDR 报「大量文件写入 + 熵值升高」 | 加密进行中 | 先断网保留内存，再杀进程 |
| 备份服务器/ESXi 也被加密 | 攻击者已拿到基础设施权限 | 按基础设施级事件处理，先隔离管理网 |

## 决策树

```text
入口（发现加密）
├─ 加密是否仍在进行（CPU/磁盘 IO 高、文件时间戳持续更新）
│   ├─ 是 -> 断网但不关机 -> dump 内存 -> 杀进程 -> 再取证
│   └─ 否 -> 直接取证，避免二次破坏
├─ 有没有可用备份
│   ├─ 有（离线/异地/未被加密） -> 直接在干净环境恢复，受害机只做取证
│   ├─ 只有卷影副本 -> 先复制出副本再恢复，防被同一脚本删除
│   └─ 无 -> 评估密钥恢复：内存残留 / 家族已知弱点 / 情报匹配
└─ 入口在哪
    ├─ 暴露面（RDP/VPN/Exchange/防火墙设备） -> 查 4625、VPN 日志、IIS 日志
    ├─ 钓鱼（附件/链接） -> 查邮件网关与 Outlook 附件缓存
    └─ 内网横向（先中一台再扩散） -> 查 7045、5140/5145、PsExec 落地文件
```

## Phase 1: 确认与家族定性

原理：先拿到「扩展名规律 + 勒索信 + 文件头」三件套，才能判断是已知家族（可能免费解密）还是变种。文件头判断的关键是看原文件魔数是否被整体覆盖：仅追加尾部的家族可部分恢复，整体重写的只能靠备份。

```powershell
# 1) 加密文件分布：按扩展名 + 近 24 小时写入聚类
$roots = 'D:\','E:\','\\fs01\share$'
Get-ChildItem $roots -Recurse -File -ErrorAction SilentlyContinue |
  Where-Object { $_.LastWriteTime -gt (Get-Date).AddHours(-24) } |
  Group-Object Extension | Sort-Object Count -Descending | Select-Object -First 20 Count,Name

# 2) 勒索信与说明文件
Get-ChildItem $roots -Recurse -File -Include *.txt,*.hta,*.html -ErrorAction SilentlyContinue |
  Where-Object { $_.Length -lt 200KB -and $_.Name -match 'readme|restore|recover|decrypt|how|info|help' } |
  Select-Object FullName,Length,LastWriteTime | Sort-Object LastWriteTime -Descending | Select-Object -First 20

# 3) 文件头：整体重写的样本，前 16 字节已不是原魔数
$b=[IO.File]::ReadAllBytes('D:\share\report.docx')[0..15]; ($b | ForEach-Object { $_.ToString('X2') }) -join ' '
```

判据：
- 命中：扩展名统一为 7~9 位随机串 + 每个目录一份同内容 txt -> 自动化勒索，非定向破坏。
- 命中：`.docx` 头仍是 `50 4B 03 04` 但打不开 -> 只加密了部分区段或加了容器头，恢复概率略高。
- 未命中：文件头变成 `89 50 4E 47`（PNG）-> 文件被替换成图片，属破坏型而非加密型。

家族标记对照（扩展名可配置，最终以勒索信 + 样本哈希 + 情报比对为准）：

| 家族 | 扩展名规律 | 勒索信 | 附加特征 |
|------|-----------|--------|----------|
| LockBit 3.0 (Black) | 随机 7~9 位后缀，逐文件不同 | `Restore-My-Files.txt` | 改桌面壁纸；会先删卷影、停服务 |
| BlackCat / ALPHV | 随机 7 位后缀 | `RECOVER-<victim>-FILES.txt` | 文件尾附加元数据，note 内含 `ALPHV` 字样 |
| Phobos | `.[id].[邮箱].phobos` | `info.txt` + `info.hta` | 常经 RDP 手工投放，配套改壁纸 |
| Clop / Cl0p | `.clop` | `ClopReadMe.txt` | 常借助文件传输类产品漏洞批量投递 |
| Akira | `.akira` | `akira_readme.txt` | 同时针对 Windows 与 ESXi |
| Black Basta | `.basta` | `readme.txt` | 常先用 QakBot/钓鱼拿初始权限 |

```yara
rule Ransom_Note_Generic
{
    meta:
        author = "ir-team"
        description = "通用勒索信识别，用于批量筛共享盘"
    strings:
        $a1 = "Restore-My-Files" ascii wide nocase
        $a2 = "RECOVER-" ascii wide nocase
        $a3 = "your files have been encrypted" ascii wide nocase
        $a4 = "decryption key" ascii wide nocase
        $a5 = "Tor Browser" ascii wide nocase
    condition:
        filesize < 2MB and 2 of them
}
```

```bash
yara -r Ransom_Note_Generic.yar /mnt/share 2>/dev/null | head -20
```

## Phase 2: 止损顺序

原理：顺序错了会丢证据或扩大损失。断网可以，断电不行（内存里的密钥与进程上下文会消失）；停共享优先于杀进程，避免加密器在断开前把剩余文件跑完。

| 顺序 | 动作 | 命令 | 为什么 |
|------|------|------|--------|
| 1 | 网络隔离（保留管理口） | 交换机 ACL 或 `New-NetFirewallRule` | 阻断横向与 C2，同时留取证通道 |
| 2 | 停共享 | `Get-SmbShare \| Remove-SmbShare` | 共享是扩散最快的路径 |
| 3 | 禁用账号 | `Disable-ADAccount` | 阻断攻击者用已有凭据回流 |
| 4 | dump 内存 | `winpmem` / `DumpIt` | 密钥、明文凭据、进程都在内存里 |
| 5 | 杀加密进程 | `Stop-Process -Id` | 顺序在取证之后 |
| 6 | 保留样本 | 加密前后文件各取 3 个 + 勒索信 | 解密工具匹配要用原始对 |

```powershell
# 只封高危出向，保留 3389 管理通道给取证机
New-NetFirewallRule -DisplayName "IR-Block-SMB" -Direction Outbound -Protocol TCP -LocalPort 445 -Action Block
New-NetFirewallRule -DisplayName "IR-Block-RDP-Out" -Direction Outbound -Protocol TCP -LocalPort 3389 -Action Block

# 停共享（保留管理共享）
Get-SmbShare | Where-Object { $_.Name -notin 'IPC$','ADMIN$' } | Remove-SmbShare -Force

# 禁用可疑与被复用的账号
Disable-ADAccount -Identity svc_backup
Search-ADAccount -AccountDisabled:$false -UsersOnly | Where-Object { $_.LastLogonDate -lt (Get-Date).AddDays(-90) } | Disable-ADAccount

# 记录当前连接，确认还有没有活动会话
Get-NetTCPConnection -State Established | Select-Object LocalAddress,LocalPort,RemoteAddress,RemotePort,OwningProcess
```

判据：
- 止损成功：加密文件数量在 10 分钟内不再增长（对比两次 `Get-ChildItem` 计数）。
- 止损不彻底：仍出现新后缀文件 -> 还有未隔离主机或计划任务在跑，回到 Phase 5 找持久化。

## Phase 3: 现场取证

原理：勒索事件的核心证据有四类——内存（密钥/凭据）、文件系统元数据（$MFT/USN 看批量改名）、卷影（能否恢复）、事件日志（谁在什么时候做了什么）。全部只读采集，产物落到外置盘。

```powershell
# 1) 内存（先做，重启即失效）
.\winpmem_mini_x64_rc2.exe C:\evidence\mem.raw
# 备选：.\DumpIt.exe /O C:\evidence\mem.raw

# 2) 卷影副本现状与删除痕迹
vssadmin list shadows
vssadmin list shadowstorage
Get-CimInstance Win32_ShadowCopy | Select-Object InstallDate,DeviceObject,VolumeName

# 3) $MFT 与 USN：批量改名/删除的时间线
icat.exe \\.\C: 0 > C:\evidence\C_MFT.bin
MFTECmd.exe -f C:\evidence\C_MFT.bin --csv C:\evidence\mft
fsutil usn readjournal C: csv > C:\evidence\usn.csv

# 4) 事件日志整包导出（本地可能已被清，能拿多少拿多少）
wevtutil epl Security C:\evidence\Security.evtx
wevtutil epl System C:\evidence\System.evtx
wevtutil epl Application C:\evidence\Application.evtx
wevtutil epl "Microsoft-Windows-Sysmon/Operational" C:\evidence\Sysmon.evtx
EvtxECmd.exe -d C:\evidence --csv C:\evidence\evtx_csv
```

```bash
# 5) 内存侧快速验证：有没有残留 AES 密钥/凭据
vol -f mem.raw windows.info
vol -f mem.raw windows.pslist
vol -f mem.raw windows.malfind | head -60
aeskeyfind -v mem.raw
bulk_extractor -o /evidence/bulk mem.raw
```

判据：
- 命中：`$MFT` 里同一秒内数百个文件 Rename -> 批处理加密；`USN` 里先 Delete 后 Create 同名不同大小 -> 覆盖式加密。
- 命中：`aeskeyfind` 输出候选 128/256 位密钥 -> 可尝试离线解密（仅对用该密钥直接加密文件的家族有效）。
- 未命中：卷影列表为空但备份服务器有快照 -> 走备份恢复，不必纠缠本地。

## Phase 4: 入口溯源

原理：勒索只是最后一跳，真正的入口在更早的认证与投递环节。按「暴露面 -> 凭据 -> 投递」三条线查，时间窗从第一个异常登录往前推 7~14 天。

```powershell
# RDP 爆破：4625 且 Logon Type=10，按目标账号聚合
Get-WinEvent -FilterHashtable @{LogName='Security';ID=4625;StartTime=(Get-Date).AddDays(-14)} -MaxEvents 5000 |
  Where-Object { $_.Message -match 'Logon Type:\s+10' } |
  Group-Object { $_.Properties[5].Value } | Sort-Object Count -Descending | Select-Object -First 20 Count,Name

# RDP 成功登录来源 IP
Get-WinEvent -FilterHashtable @{LogName='Security';ID=4624;StartTime=(Get-Date).AddDays(-14)} -MaxEvents 5000 |
  Where-Object { $_.Properties[8].Value -eq 10 } |
  Select-Object TimeCreated, @{n='User';e={$_.Properties[5].Value}}, @{n='SrcIP';e={$_.Properties[18].Value}} |
  Sort-Object TimeCreated -Descending | Select-Object -First 30

# 服务创建（PsExec/远控落地服务）
Get-WinEvent -FilterHashtable @{LogName='System';ID=7045} -MaxEvents 200 |
  Select-Object TimeCreated, @{n='Service';e={$_.Properties[0].Value}}, @{n='ImagePath';e={$_.Properties[1].Value}}

# 日志被清
Get-WinEvent -FilterHashtable @{LogName='Security';ID=1102} -MaxEvents 10
```

判据：
- 命中：单 IP 对多账号 4625 数百次后出现一次 4624 type 10 -> RDP 爆破成功，入口确认。
- 命中：7045 出现 `PSEXESVC` 且 ImagePath 指向 `C:\Windows\PSEXESVC.exe` -> 横向已发生。
- 未命中：全部 4624 都来自内网跳板且时间与运维窗口吻合 -> 换查 VPN 与邮件侧。

## Phase 5: 加密前行为（反取证与横向）

原理：勒索执行前必做三件事——断恢复路径（删卷影、关还原）、断日志、横向扩散。这三件事在 4688 与 7045 里留下极稳定的命令行特征，比样本本身更好抓。

```powershell
# 命令行审计要先开（默认 4688 不含命令行）
auditpol /set /subcategory:"Process Creation" /success:enable
reg add "HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System\Audit" /v ProcessCreationIncludeCmdLine_Enabled /t REG_DWORD /d 1 /f

# 反取证与扩散命令回溯
Get-WinEvent -FilterHashtable @{LogName='Security';ID=4688;StartTime=(Get-Date).AddDays(-7)} -MaxEvents 8000 |
  Where-Object { $_.Message -match 'vssadmin|wbadmin|bcdedit|wevtutil|cipher\.exe|net\.exe stop|sc\.exe stop|PsExec' } |
  Select-Object TimeCreated, @{n='Cmd';e={$_.Properties[8].Value}} | Sort-Object TimeCreated

# 共享访问：谁读了 ADMIN$（横向投递）
Get-WinEvent -FilterHashtable @{LogName='Security';ID=5140,5145} -MaxEvents 2000 |
  Where-Object { $_.Message -match 'ADMIN\$|C\$|IPC\$' } |
  Select-Object TimeCreated, @{n='Share';e={$_.Properties[6].Value}} | Select-Object -First 40
```

判据：
- 命中：`vssadmin.exe delete shadows /all /quiet` 或 `bcdedit /set {default} recoveryenabled No` -> 加密前置动作，时间点定为 T-加密。
- 命中：`wevtutil cl Security` 与 1102 同时出现 -> 攻击者清日志，本地日志可信度下降。
- 未命中：只有 `wbadmin` 的备份任务且每天固定时间 -> 正常运维，排除。

## Phase 6: 恢复与解密评估

原理：恢复优先级是「离线备份 > 卷影副本 > 解密工具 > 谈判」，任何一步都要在副本上验证，避免二次破坏。密钥恢复成功率整体偏低，但内存还在时值得试。

```powershell
# 卷影挂载后按需取文件（先复制，别直接覆盖生产盘）
cmd /c mklink /d C:\restore \\?\GLOBALROOT\Device\HarddiskVolumeShadowCopy12\

# Windows Server Backup 恢复
wbadmin get versions
wbadmin start recovery -version:12/01/2026-02:00 -itemType:File -items:D:\ -recoveryTarget:E:\restore -quiet
wbadmin start systemstaterecovery -version:12/01/2026-02:00 -quiet
```

```bash
# 用候选密钥在副本上试解（示例：AES-256-CBC，密钥来自 aeskeyfind 输出的 64 位小写 hex）
printf '%s' '000102030405060708090a0b0c0d0e0f101112131415161718191a1b1c1d1e1f' > key.hex
KEY=$(cat key.hex); IV=00000000000000000000000000000000
openssl enc -d -aes-256-cbc -K "$KEY" -iv "$IV" -in sample.enc -out sample.try
file sample.try   # 还原出原魔数才算成功
```

判据：
- 恢复成功：`file` 识别出原类型（`Microsoft Word`、`PDF document`），且能正常打开 -> 密钥正确，可批量。
- 恢复失败：解出乱码或长度不符 -> 密钥/IV/模式不匹配，换候选，别在原文件上反复试。
- 恢复无望：内存已丢、家族无公开弱点 -> 只能走备份重建，处置重点转向根因与加固。

## 蓝队检测点

| 检测点 | 数据源 | 规则要点 |
|--------|--------|----------|
| 卷影删除 | 4688 / Sysmon 1 | 命令行含 `delete shadows`、`resize shadowstorage` |
| 恢复禁用 | 4688 / 注册表审计 | `bcdedit` + `recoveryenabled` |
| 日志清空 | 1102 / 104 | 单主机短时间多条清空事件 |
| 批量改名 | Sysmon 11 / USN | 同一进程 1 分钟内 >200 次 Rename |
| 熵值突增 | EDR 文件写监控 | 写入内容熵 >7.5 且扩展名变化 |
| 勒索信落地 | Sysmon 11 | 文件名匹配 `readme/restore/recover` 且同内容多目录 |
| 服务横向 | 7045 + 5145 | `PSEXESVC`、随机 8 位服务名、ADMIN$ 写入 |
| RDP 爆破 | 4625 type 10 | 5 分钟内同源 >20 次失败 |
| 域内提权 | 4672 / 4769 | 非计划内的特权登录与服务票据请求 |
| 备份破坏 | 备份平台日志 | 备份任务被删、快照被移除、备份账号异常登录 |

## 常见坑与误判

- 直接关机/拔电源会丢内存里的密钥与未落盘日志；正确做法是断网保电，先 dump。
- `vssadmin list shadows` 为空不等于从来没有备份，可能是被 `delete shadows /all` 清了；查 `Win32_ShadowCopy`、备份服务器与 `4688` 里的删除记录。
- 事件日志默认滚动覆盖（Security 常见 20MB），高流量域控上几小时就滚完；必须从 SIEM/转发端取，本地 evtx 只能当补充。
- 时区：`Get-WinEvent` 输出是本地时间，Sysmon/防火墙常是 UTC，做时间线前统一转 UTC，否则入口判断会错一天。
- 在受害盘上跑杀软全盘扫描或数据恢复软件会覆盖未加密残片与已删除文件，取证盘只读挂载再操作。
- 扩展名只是表象，同一家族可配置后缀；把 `.phobos` 当成家族名而不看勒索信与哈希，容易选错解密工具。
- 公开解密工具要求版本精确匹配，版本不符时强行运行会改写文件头，二次破坏；先在副本目录试。
- 勒索信里的链接与「免费试用解密一个文件」页面可能带二次载荷，取证机上用隔离浏览器打开或只做文本提取。
- 样本打包要给压缩包加密码（惯例 `infected`），否则邮件网关/杀软会在流转中直接删掉附件。
- 恢复后立刻改全部口令并重置 `krbtgt` 两次，攻击者常留域内后门；只恢复文件等于把入口留在原地。

## 与其他 Skill 的衔接

- 前置：`emergency-response`（主机级排查基线与账户/进程检查）、`threat-hunting-evasion`（判断对手可能清掉哪些痕迹）。
- 前置：`ad-domain-attack`（确认入口是域内凭据滥用时，反查 Kerberoasting/委派路径）。
- 后续：`c2-beacon-analysis`（找到投递样本后提 C2 配置）、`malware-analysis-methodology`（样本定家族与弱点）。
- 后续：`memory-forensics-evasion`（内存镜像深入分析）、`disk-forensics-evasion`（$MFT/USN 时间线方法）。
- 后续：`report-generate`（输出事件报告与整改项）。

## 参考

- Microsoft 事件 ID 文档：4624/4625/4688/7045/1102/5140/5145 字段含义。
- Volatility 3 命令集：`windows.info`、`windows.pslist`、`windows.malfind`。
- Eric Zimmerman 工具集：`MFTECmd`、`EvtxECmd`；WinPmem 与 Magnet DumpIt 的内存采集用法。
- ID Ransomware 与 No More Ransom：按样本哈希/勒索信匹配家族与解密工具。
