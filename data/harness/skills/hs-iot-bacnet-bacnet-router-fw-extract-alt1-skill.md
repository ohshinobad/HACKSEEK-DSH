---
disable-model-invocation: true
name: hs-iot-bacnet-bacnet-router-fw-extract-alt1-skill
description: "[BACNET] 路由器 设备 × BACnet × 固件提取｜# [BACNET] 路由器 设备 × BACnet × 固件提取"
metadata:
  tags: "bacnet,路由器,设备,固件提取,iot,bacnet-router-fw-extract-alt1,skill,md"
  category: "iot"
---

# [BACNET] 路由器 设备 × BACnet × 固件提取

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：BACnet（47808/udp）
- 暴露面：楼宇自控；Who-Is 广播即可枚举全部设备
- 常用工具：bacnet-utils (bacwi/bacr) | nmap -sU -p47808 --script bacnet-info
- 攻击面：Who-Is 枚举→读对象（温度/门禁状态）→写对象篡改楼宇控制

## 三、技术方案：固件提取
拆机定位 Flash 芯片（SPI NOR/NAND）→ ch341a/Pomona 夹离线读取 → 或在线 dd if=/dev/mtd0；UART 口接线（TX/RX/GND，波特率 115200/57600）拿 shell

## 四、组合打法（BACnet × 路由器）
1. 用 wireshark 为主要分析工具；nmap 先确认 47808/udp 端口/服务暴露（bacnet-utils (bacwi/bacr)）
2. 按「固件提取」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「cloud-api」云端 API 滥用流程做越权验证

## 五、防坑
- SPI 读注意供电（外部供电 vs 板载）；UART 无输出找 boot 参数（u-boot bootargs）
- 路由器 类设备的 BACnet 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
