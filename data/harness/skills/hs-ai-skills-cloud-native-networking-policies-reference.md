---
disable-model-invocation: true
name: hs-ai-skills-cloud-native-networking-policies-reference
description: "Kubernetes网络策略参考文档｜# Kubernetes网络策略参考文档"
metadata:
  tags: "kubernetes网络策略参考文档,ai-skills,cloud-native,networking-policies,reference,md"
  category: "ai-skills"
---

# Kubernetes网络策略参考文档

## Kubernetes网络策略概述

### 什么是Kubernetes网络策略
Kubernetes网络策略是Kubernetes提供的原生网络流量控制机制，用于定义Pod之间以及Pod与外部服务之间的通信规则。网络策略基于标签选择器工作，可以控制入站（ingress）和出站（egress）流量，实现微服务架构中的网络隔离和安全防护。网络策略是云原生安全体系的重要组成部分，为Kubernetes集群提供了细粒度的网络访问控制。

### 主要功能
- **网络隔离**: 实现Pod级别的网络隔离，控制服务间通信
- **流量控制**: 精确控制入站和出站流量，支持端口和协议级别的控制
- **安全防护**: 防止未经授权的网络访问，增强集群安全性
- **合规支持**: 满足安全合规要求，如PCI-DSS、HIPAA等
- **微服务安全**: 为微服务架构提供网络层面的安全保障
- **多租户隔离**: 在多租户环境中实现租户间的网络隔离

## Kubernetes网络策略核心

### 网络策略引擎
```python
# kubernetes_networking_policies.py
import json
import yaml
import os
import time
import uuid
import logging
import threading
import queue
import re
import ipaddress
from typing import Dict, List, Any, Optional, Union, Callable, Type
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime, timedelta
from collections import defaultdict, Counter
from concurrent.futures import ThreadPoolExecutor
import statistics
import math
from kubernetes import client, config, watch
from kubernetes.client.rest import ApiException
import jinja2
import networkx as nx
from ipaddress import IPv4Network, IPv6Network, ip_network

class PolicyType(Enum):
    """策略类型枚举"""
    INGRESS = "ingress"
    EGRESS = "egress"
    BIDIRECTIONAL = "bidirectional"
    ISOLATION = "isolation"

class PolicyAction(Enum):
    """策略动作枚举"""
    ALLOW = "allow"
    DENY = "deny"
    LOG = "log"
    CUSTOM = "custom"

class Protocol(Enum):
    """协议枚举"""
    TCP = "TCP"
    UDP = "UDP"
    SCTP = "SCTP"
    ICMP = "ICMP"
    ANY = "any"

@dataclass
class NetworkPolicyRule:
    """网络策略规则"""
    rule_id: str
    policy_type: PolicyType
    action: PolicyAction
    description: str
    priority: int = 0
    enabled: bool = True
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class IngressRule:
    """入站规则"""
    rule_id: str
    from_sources: List[Dict[str, Any]] = field(default_factory=list)
    ports: List[Dict[str, Any]] = field(default_factory=list)
    action: PolicyAction = PolicyAction.ALLOW
    priority: int = 0
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class EgressRule:
    """出站规则"""
    rule_id: str
    to_destinations: List[Dict[str, Any]] = field(default_factory=list)
    ports: List[Dict[str, Any]] = field(default_factory=list)
    action: PolicyAction = PolicyAction.ALLOW
    priority: int = 0
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class NetworkPolicy:
    """网络策略"""
    policy_id: str
    name: str
    namespace: str
    pod_selector: Dict[str, str]
    policy_types: List[PolicyType]
    ingress_rules: List[IngressRule] = field(default_factory=list)
    egress_rules: List[EgressRule] = field(default_factory=list)
    ingress_action: PolicyAction = PolicyAction.ALLOW
    egress_action: PolicyAction = PolicyAction.ALLOW
    created_at: datetime = field(default_factory=datetime.now)
    updated_at: datetime = field(default_factory=datetime.now)
    labels: Dict[str, str] = field(default_factory=dict)
    annotations: Dict[str, str] = field(default_factory=dict)

@dataclass
class TrafficFlow:
    """流量流"""
    flow_id: str
    source_ip: str
    source_port: int
    dest_ip: str
    dest_port: int
    protocol: Protocol
    timestamp: datetime
    action: str
    policy_id: Optional[str] = None
    metadata: Dict[str, Any] = field(default_factory=dict)

class NetworkPolicyManager:
    """网络策略管理器"""
    
    def __init__(self, k8s_client=None):
        self.k8s_client = k8s_client or self._create_k8s_client()
        self.logger = logging.getLogger(__name__)
        self.policies = {}
        self.policy_graph = nx.DiGraph()
        self.traffic_flows = []
        self.lock = threading.Lock()
    
    def _create_k8s_client(self):
        """创建Kubernetes客户端"""
        try:
            config.load_kube_config()
            return client.NetworkingV1Api()
        except Exception as e:
            self.logger.error(f"创建Kubernetes客户端失败: {e}")
            raise
    
    def create_policy(self, policy: NetworkPolicy) -> bool:
        """创建网络策略"""
        try:
            # 创建Kubernetes NetworkPolicy对象
            k8s_policy = self._convert_to_k8s_policy(policy)
            
            # 应用到集群
            self.k8s_client.create_namespaced_network_policy(
                namespace=policy.namespace,
                body=k8s_policy
            )
            
            # 更新本地状态
            with self.lock:
                self.policies[policy.policy_id] = policy
                self._update_policy_graph()
            
            self.logger.info(f"网络策略创建成功: {policy.name}")
            return True
        
        except Exception as e:
            self.logger.error(f"创建网络策略失败: {e}")
            return False
    
    def update_policy(self, policy: NetworkPolicy) -> bool:
        """更新网络策略"""
        try:
            # 转换为Kubernetes对象
            k8s_policy = self._convert_to_k8s_policy(policy)
            
            # 更新集群中的策略
            self.k8s_client.patch_namespaced_network_policy(
                name=policy.name,
                namespace=policy.namespace,
                body=k8s_policy
            )
            
            # 更新本地状态
            with self.lock:
                policy.updated_at = datetime.now()
                self.policies[policy.policy_id] = policy
                self._update_policy_graph()
            
            self.logger.info(f"网络策略更新成功: {policy.name}")
            return True
        
        except Exception as e:
            self.logger.error(f"更新网络策略失败: {e}")
            return False
    
    def delete_policy(self, policy_id: str, namespace: str) -> bool:
        """删除网络策略"""
        try:
            policy = self.policies.get(policy_id)
            if not policy:
                self.logger.warning(f"策略不存在: {policy_id}")
                return False
            
            # 从集群删除
            self.k8s_client.delete_namespaced_network_policy(
                name=policy.name,
                namespace=policy.namespace
            )
            
            # 更新本地状态
            with self.lock:
                del self.policies[policy_id]
                self._update_policy_graph()
            
            self.logger.info(f"网络策略删除成功: {policy.name}")
            return True
        
        except Exception as e:
            self.logger.error(f"删除网络策略失败: {e}")
            return False
    
    def get_policy(self, policy_id: str) -> Optional[NetworkPolicy]:
        """获取网络策略"""
        with self.lock:
            return self.policies.get(policy_id)
    
    def list_policies(self, namespace: str = None) -> List[NetworkPolicy]:
        """列出网络策略"""
        with self.lock:
            policies = list(self.policies.values())
            if namespace:
                policies = [p for p in policies if p.namespace == namespace]
            return policies
    
    def _convert_to_k8s_policy(self, policy: NetworkPolicy) -> Dict[str, Any]:
        """转换为Kubernetes NetworkPolicy对象"""
        k8s_policy = {
            'apiVersion': 'networking.k8s.io/v1',
            'kind': 'NetworkPolicy',
            'metadata': {
                'name': policy.name,
                'namespace': policy.namespace,
                'labels': policy.labels,
                'annotations': policy.annotations
            },
            'spec': {
                'podSelector': policy.pod_selector,
                'policyTypes': [pt.value for pt in policy.policy_types]
            }
        }
        
        # 添加入站规则
        if PolicyType.INGRESS in policy.policy_types or PolicyType.BIDIRECTIONAL in policy.policy_types:
            k8s_policy['spec']['ingress'] = []
            for rule in policy.ingress_rules:
                ingress_rule = {}
                
                # 添加来源
                if rule.from_sources:
                    ingress_rule['from'] = []
                    for source in rule.from_sources:
                        if 'podSelector' in source:
                            ingress_rule['from'].append({'podSelector': source['podSelector']})
                        elif 'namespaceSelector' in source:
                            ingress_rule['from'].append({'namespaceSelector': source['namespaceSelector']})
                        elif 'ipBlock' in source:
                            ingress_rule['from'].append({'ipBlock': source['ipBlock']})
                
                # 添加端口
                if rule.ports:
                    ingress_rule['ports'] = []
                    for port in rule.ports:
                        port_rule = {}
                        if 'port' in port:
                            port_rule['port'] = port['port']
                        if 'protocol' in port:
                            port_rule['protocol'] = port['protocol']
                        if 'endPort' in port:
                            port_rule['endPort'] = port['endPort']
                        ingress_rule['ports'].append(port_rule)
                
                k8s_policy['spec']['ingress'].append(ingress_rule)
        
        # 添加出站规则
        if PolicyType.EGRESS in policy.policy_types or PolicyType.BIDIRECTIONAL in policy.policy_types:
            k8s_policy['spec']['egress'] = []
            for rule in policy.egress_rules:
                egress_rule = {}
                
                # 添加目标
                if rule.to_destinations:
                    egress_rule['to'] = []
                    for dest in rule.to_destinations:
                        if 'podSelector' in dest:
                            egress_rule['to'].append({'podSelector': dest['podSelector']})
                        elif 'namespaceSelector' in dest:
                            egress_rule['to'].append({'namespaceSelector': dest['namespaceSelector']})
                        elif 'ipBlock' in dest:
                            egress_rule['to'].append({'ipBlock': dest['ipBlock']})
                
                # 添加端口
                if rule.ports:
                    egress_rule['ports'] = []
                    for port in rule.ports:
                        port_rule = {}
                        if 'port' in port:
                            port_rule['port'] = port['port']
                        if 'protocol' in port:
                            port_rule['protocol'] = port['protocol']
                        if 'endPort' in port:
                            port_rule['endPort'] = port['endPort']
                        egress_rule['ports'].append(port_rule)
                
                k8s_policy['spec']['egress'].append(egress_rule)
        
        return k8s_policy
    
    def _update_policy_graph(self):
        """更新策略图"""
        self.policy_graph.clear()
        
        for policy in self.policies.values():
            # 添加策略节点
            self.policy_graph.add_node(
                policy.policy_id,
                name=policy.name,
                namespace=policy.namespace,
                type='policy'
            )
            
            # 添加Pod选择器节点
            selector_key = f"{policy.namespace}:{json.dumps(policy.pod_selector, sort_keys=True)}"
            self.policy_graph.add_node(
                selector_key,
                selector=policy.pod_selector,
                namespace=policy.namespace,
                type='pod_selector'
            )
            
            # 连接策略到选择器
            self.policy_graph.add_edge(policy.policy_id, selector_key, type='selects')
            
            # 添加入站连接
            for rule in policy.ingress_rules:
                for source in rule.from_sources:
                    if 'podSelector' in source:
                        source_key = f"{policy.namespace}:{json.dumps(source['podSelector'], sort_keys=True)}"
                        self.policy_graph.add_node(
                            source_key,
                            selector=source['podSelector'],
                            namespace=policy.namespace,
                            type='source'
                        )
                        self.policy_graph.add_edge(source_key, policy.policy_id, type='ingress')
            
            # 添加出站连接
            for rule in policy.egress_rules:
                for dest in rule.to_destinations:
                    if 'podSelector' in dest:
                        dest_key = f"{policy.namespace}:{json.dumps(dest['podSelector'], sort_keys=True)}"
                        self.policy_graph.add_node(
                            dest_key,
                            selector=dest['podSelector'],
                            namespace=policy.namespace,
                            type='destination'
                        )
                        self.policy_graph.add_edge(policy.policy_id, dest_key, type='egress')

class TrafficAnalyzer:
    """流量分析器"""
    
    def __init__(self, policy_manager: NetworkPolicyManager):
        self.policy_manager = policy_manager
        self.logger = logging.getLogger(__name__)
        self.traffic_data = defaultdict(list)
        self.analysis_results = {}
    
    def record_traffic(self, flow: TrafficFlow):
        """记录流量"""
        self.traffic_data[flow.dest_ip].append(flow)
        
        # 分析流量
        self._analyze_flow(flow)
    
    def _analyze_flow(self, flow: TrafficFlow):
        """分析流量流"""
        try:
            # 获取目标Pod的策略
            policies = self.policy_manager.list_policies()
            
            # 检查是否被策略允许
            action = self._evaluate_traffic(flow, policies)
            
            # 更新流动作
            flow.action = action
            
            # 记录分析结果
            if flow.policy_id not in self.analysis_results:
                self.analysis_results[flow.policy_id] = {
                    'allowed_count': 0,
                    'denied_count': 0,
                    'total_bytes': 0,
                    'flows': []
                }
            
            result = self.analysis_results[flow.policy_id]
            if action == 'allow':
                result['allowed_count'] += 1
            else:
                result['denied_count'] += 1
            
            result['flows'].append(flow)
        
        except Exception as e:
            self.logger.error(f"分析流量失败: {e}")
    
    def _evaluate_traffic(self, flow: TrafficFlow, policies: List[NetworkPolicy]) -> str:
        """评估流量"""
        # 简化的流量评估逻辑
        for policy in policies:
            # 检查入站策略
            if PolicyType.INGRESS in policy.policy_types:
                for rule in policy.ingress_rules:
                    if self._matches_ingress_rule(flow, rule):
                        flow.policy_id = policy.policy_id
                        return 'allow' if rule.action == PolicyAction.ALLOW else 'deny'
            
            # 检查出站策略
            if PolicyType.EGRESS in policy.policy_types:
                for rule in policy.egress_rules:
                    if self._matches_egress_rule(flow, rule):
                        flow.policy_id = policy.policy_id
                        return 'allow' if rule.action == PolicyAction.ALLOW else 'deny'
        
        # 默认行为
        return 'deny'
    
    def _matches_ingress_rule(self, flow: TrafficFlow, rule: IngressRule) -> bool:
        """检查是否匹配入站规则"""
        # 检查端口匹配
        if rule.ports:
            port_matched = False
            for port in rule.ports:
                if self._matches_port(flow.dest_port, port):
                    port_matched = True
                    break
            if not port_matched:
                return False
        
        # 检查来源匹配（简化实现）
        return True
    
    def _matches_egress_rule(self, flow: TrafficFlow, rule: EgressRule) -> bool:
        """检查是否匹配出站规则"""
        # 检查端口匹配
        if rule.ports:
            port_matched = False
            for port in rule.ports:
                if self._matches_port(flow.dest_port, port):
                    port_matched = True
                    break
            if not port_matched:
                return False
        
        # 检查目标匹配（简化实现）
        return True
    
    def _matches_port(self, port: int, port_rule: Dict[str, Any]) -> bool:
        """检查端口匹配"""
        if 'port' in port_rule:
            rule_port = port_rule['port']
            if isinstance(rule_port, int):
                return port == rule_port
            elif isinstance(rule_port, str):
                return str(port) == rule_port
        
        if 'endPort' in port_rule:
            start_port = port_rule.get('port', 0)
            end_port = port_rule['endPort']
            return start_port <= port <= end_port
        
        return True
    
    def get_traffic_statistics(self, policy_id: str = None) -> Dict[str, Any]:
        """获取流量统计"""
        if policy_id:
            return self.analysis_results.get(policy_id, {})
        
        # 聚合所有策略的统计
        total_stats = {
            'allowed_count': 0,
            'denied_count': 0,
            'total_bytes': 0,
            'policy_stats': {}
        }
        
        for pid, stats in self.analysis_results.items():
            total_stats['allowed_count'] += stats['allowed_count']
            total_stats['denied_count'] += stats['denied_count']
            total_stats['total_bytes'] += stats['total_bytes']
            total_stats['policy_stats'][pid] = stats
        
        return total_stats
    
    def get_top_talkers(self, limit: int = 10) -> List[Dict[str, Any]]:
        """获取流量最大的通信"""
        traffic_by_ip = defaultdict(int)
        
        for flows in self.traffic_data.values():
            for flow in flows:
                traffic_by_ip[flow.dest_ip] += 1
        
        top_talkers = sorted(
            traffic_by_ip.items(),
            key=lambda x: x[1],
            reverse=True
        )[:limit]
        
        return [{'ip': ip, 'count': count} for ip, count in top_talkers]

class PolicyValidator:
    """策略验证器"""
    
    def __init__(self, policy_manager: NetworkPolicyManager):
        self.policy_manager = policy_manager
        self.logger = logging.getLogger(__name__)
    
    def validate_policy(self, policy: NetworkPolicy) -> Dict[str, Any]:
        """验证策略"""
        validation_result = {
            'valid': True,
            'errors': [],
            'warnings': [],
            'recommendations': []
        }
        
        # 验证基本字段
        self._validate_basic_fields(policy, validation_result)
        
        # 验证选择器
        self._validate_selector(policy.pod_selector, validation_result)
        
        # 验证入站规则
        for rule in policy.ingress_rules:
            self._validate_ingress_rule(rule, validation_result)
        
        # 验证出站规则
        for rule in policy.egress_rules:
            self._validate_egress_rule(rule, validation_result)
        
        # 验证策略冲突
        self._validate_policy_conflicts(policy, validation_result)
        
        # 生成建议
        self._generate_recommendations(policy, validation_result)
        
        validation_result['valid'] = len(validation_result['errors']) == 0
        return validation_result
    
    def _validate_basic_fields(self, policy: NetworkPolicy, result: Dict[str, Any]):
        """验证基本字段"""
        if not policy.name:
            result['errors'].append("策略名称不能为空")
        
        if not policy.namespace:
            result['errors'].append("命名空间不能为空")
        
        if not policy.pod_selector:
            result['warnings'].append("Pod选择器为空，将影响所有Pod")
        
        if not policy.policy_types:
            result['errors'].append("策略类型不能为空")
    
    def _validate_selector(self, selector: Dict[str, str], result: Dict[str, Any]):
        """验证选择器"""
        if not isinstance(selector, dict):
            result['errors'].append("选择器必须是字典类型")
            return
        
        for key, value in selector.items():
            if not key or not isinstance(key, str):
                result['errors'].append(f"无效的选择器键: {key}")
            
            if no
