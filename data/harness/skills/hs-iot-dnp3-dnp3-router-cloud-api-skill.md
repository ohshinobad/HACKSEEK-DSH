---
disable-model-invocation: true
name: hs-iot-dnp3-dnp3-router-cloud-api-skill
description: "[DNP3] 路由器 设备 × DNP3 × 云端 API 滥用｜# [DNP3] 路由器 设备 × DNP3 × 云端 API 滥用"
metadata:
  tags: "dnp3,路由器,设备,云端,api,滥用,iot,dnp3-router-cloud-api,skill,md"
  category: "iot"
---

# [DNP3] 路由器 设备 × DNP3 × 云端 API 滥用

**授权声明**：仅对自有或书面授权的设备执行；破坏性操作（写寄存器/降级/刷机）只做只读验证。

## 一、目标画像：路由器
- 攻击面：Web 管理面 + WAN 服务 + 固件
- 高危点：默认凭据 admin/admin、固件命令注入（ping/diag 功能）、UPnP WAN 暴露、WAN 管理口泄露
- 预期产出：配置文件（PPPoe 密码/WiFi 密码）、固件逆向

## 二、协议要点：DNP3（20000）
- 暴露面：电力 SCADA 主从协议
- 常用工具：nmap -p20000 --script dnp3-info | scapy 定制
- 攻击面：伪装主站读数据点；可写点的越权写（只验证不写）

## 三、技术方案：云端 API 滥用
抓 APP 流量（mitmproxy + 证书）→ 拿 API 端点与鉴权方式 → 测越权（改设备 ID/用户 ID）→ 批量枚举接口限流

## 四、组合打法（DNP3 × 路由器）
1. 用 esptool 为主要分析工具；nmap 先确认 20000 端口/服务暴露（nmap -p20000 --script dnp3-info）
2. 按「云端 API 滥用」流程操作；设备「路由器」的高危点优先验证（只读）
3. 命中后最小化验证：输出证据（响应原文/抓包截图）标注 CONFIRMED，其余标 LIKELY
4. 穿透云侧时（若有 APP/云端）：走「proto-reverse」云端 API 滥用流程做越权验证

## 五、防坑
- APP 有证书绑定（SSL Pinning）→ frida 绕过（ objection pinning-disable）
- 路由器 类设备的 DNP3 有厂商私有实现差异，以实机抓包为准
- 产出全部落 /root/loot/<device>/，证据链完整
