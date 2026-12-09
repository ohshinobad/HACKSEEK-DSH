---
disable-model-invocation: true
name: hs-ai-skills-devops-infrastructure-analyzer-reference
description: "基础设施分析器参考文档｜# 基础设施分析器参考文档"
metadata:
  tags: "基础设施分析器参考文档,ai-skills,devops,infrastructure-analyzer,reference,md"
  category: "ai-skills"
---

# 基础设施分析器参考文档

## 基础设施分析器概述

### 什么是基础设施分析器
基础设施分析器是一个综合性的基础设施评估和优化工具，用于分析系统架构、性能瓶颈、安全配置和成本效益。该工具支持多种基础设施类型（云、本地、混合），提供自动化发现、实时监控、智能分析和优化建议，帮助运维团队构建可扩展、高可用、安全可靠且成本效益的基础设施架构。

### 主要功能
- **架构分析**: 自动发现系统拓扑，分析组件依赖关系，评估架构合理性
- **性能监控**: 实时监控资源使用情况，识别性能瓶颈，提供优化建议
- **安全评估**: 全面检查安全配置，验证合规性，识别安全风险
- **成本分析**: 分析资源成本，识别优化机会，提供成本控制建议
- **扩展性评估**: 评估系统扩展能力，规划容量增长，设计扩展策略
- **可用性分析**: 评估系统可用性，设计冗余方案，制定灾难恢复计划
- **自动化运维**: 支持自动化发现、分析和优化流程
- **集成能力**: 与主流监控工具和云平台集成

## 核心分析引擎

### 架构分析器
```python
# architecture_analyzer.py
import json
import networkx as nx
import matplotlib.pyplot as plt
from typing import Dict, List, Any, Optional, Tuple
from dataclasses import dataclass
from enum import Enum
from datetime import datetime
import logging

class ComponentType(Enum):
    SERVER = "server"
    LOAD_BALANCER = "load_balancer"
    DATABASE = "database"
    CACHE = "cache"
    STORAGE = "storage"
    FIREWALL = "firewall"
    ROUTER = "router"
    CONTAINER = "container"
    FUNCTION = "function"

class InfrastructureType(Enum):
    CLOUD = "cloud"
    ON_PREMISE = "on_premise"
    HYBRID = "hybrid"
    CONTAINERIZED = "containerized"
    SERVERLESS = "serverless"

@dataclass
class Component:
    id: str
    name: str
    type: ComponentType
    ip_address: str
    port: int
    status: str
    metadata: Dict[str, Any]
    dependencies: List[str] = None

@dataclass
class Connection:
    source: str
    target: str
    protocol: str
    port: int
    bandwidth: float
    latency: float

@dataclass
class ArchitectureAnalysis:
    components: List[Component]
    connections: List[Connection]
    topology_graph: nx.DiGraph
    single_points_of_failure: List[str]
    critical_paths: List[List[str]]
    redundancy_score: float
    complexity_score: float

class ArchitectureAnalyzer:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.components = []
        self.connections = []
        self.graph = nx.DiGraph()
    
    def add_component(self, component: Component):
        """添加组件"""
        self.components.append(component)
        self.graph.add_node(component.id, **component.__dict__)
    
    def add_connection(self, connection: Connection):
        """添加连接"""
        self.connections.append(connection)
        self.graph.add_edge(
            connection.source, 
            connection.target,
            protocol=connection.protocol,
            port=connection.port,
            bandwidth=connection.bandwidth,
            latency=connection.latency
        )
    
    def analyze_topology(self) -> Dict[str, Any]:
        """分析拓扑结构"""
        analysis = {
            'total_components': len(self.components),
            'total_connections': len(self.connections),
            'component_types': self._analyze_component_types(),
            'connectivity': self._analyze_connectivity(),
            'clusters': self._identify_clusters(),
            'hierarchy_levels': self._calculate_hierarchy_levels()
        }
        return analysis
    
    def _analyze_component_types(self) -> Dict[str, int]:
        """分析组件类型分布"""
        type_counts = {}
        for component in self.components:
            type_name = component.type.value
            type_counts[type_name] = type_counts.get(type_name, 0) + 1
        return type_counts
    
    def _analyze_connectivity(self) -> Dict[str, Any]:
        """分析连接性"""
        if not self.graph.nodes():
            return {}
        
        return {
            'density': nx.density(self.graph),
            'is_connected': nx.is_connected(self.graph.to_undirected()),
            'strongly_connected': nx.is_strongly_connected(self.graph),
            'average_clustering': nx.average_clustering(self.graph.to_undirected()),
            'diameter': nx.diameter(self.graph.to_undirected()) if nx.is_connected(self.graph.to_undirected()) else None
        }
    
    def _identify_clusters(self) -> List[List[str]]:
        """识别集群"""
        try:
            communities = nx.community.greedy_modularity_communities(self.graph.to_undirected())
            return [list(community) for community in communities]
        except:
            return []
    
    def _calculate_hierarchy_levels(self) -> int:
        """计算层级深度"""
        if not self.graph.nodes():
            return 0
        
        try:
            # 使用最长路径作为层级深度
            longest_path = nx.dag_longest_path(self.graph)
            return len(longest_path) if longest_path else 0
        except:
            return 0
    
    def identify_single_points_of_failure(self) -> List[str]:
        """识别单点故障"""
        spof = []
        
        # 检查每个节点是否为单点故障
        for node in self.graph.nodes():
            temp_graph = self.graph.copy()
            temp_graph.remove_node(node)
            
            # 检查移除该节点后图是否仍然连通
            if not nx.is_connected(temp_graph.to_undirected()):
                spof.append(node)
        
        return spof
    
    def calculate_redundancy_score(self) -> float:
        """计算冗余评分"""
        total_components = len(self.components)
        spof_count = len(self.identify_single_points_of_failure())
        
        if total_components == 0:
            return 0.0
        
        # 冗余评分 = (总组件数 - 单点故障数) / 总组件数
        redundancy_score = (total_components - spof_count) / total_components
        return redundancy_score
    
    def calculate_complexity_score(self) -> float:
        """计算复杂度评分"""
        if not self.graph.nodes():
            return 0.0
        
        # 基于图的复杂度指标
        node_count = len(self.graph.nodes())
        edge_count = len(self.graph.edges())
        
        # 复杂度评分基于边的数量与节点数量的比例
        if node_count <= 1:
            return 0.0
        
        complexity = edge_count / (node_count * (node_count - 1) / 2)
        return min(complexity, 1.0)
    
    def generate_topology_diagram(self, output_path: str = "topology.png"):
        """生成拓扑图"""
        plt.figure(figsize=(12, 8))
        
        # 设置布局
        pos = nx.spring_layout(self.graph, k=2, iterations=50)
        
        # 绘制节点
        for component_type in ComponentType:
            nodes = [n for n in self.graph.nodes() 
                    if self.graph.nodes[n]['type'] == component_type]
            nx.draw_networkx_nodes(
                self.graph, pos, nodelist=nodes,
                node_color=self._get_color_for_type(component_type),
                node_size=1000, alpha=0.8
            )
        
        # 绘制边
        nx.draw_networkx_edges(self.graph, pos, alpha=0.6, arrows=True)
        
        # 绘制标签
        labels = {n: self.graph.nodes[n]['name'] for n in self.graph.nodes()}
        nx.draw_networkx_labels(self.graph, pos, labels, font_size=8)
        
        plt.title("Infrastructure Topology")
        plt.axis('off')
        plt.tight_layout()
        plt.savefig(output_path, dpi=300, bbox_inches='tight')
        plt.close()
    
    def _get_color_for_type(self, component_type: ComponentType) -> str:
        """根据组件类型获取颜色"""
        color_map = {
            ComponentType.SERVER: '#3498db',
            ComponentType.LOAD_BALANCER: '#e74c3c',
            ComponentType.DATABASE: '#2ecc71',
            ComponentType.CACHE: '#f39c12',
            ComponentType.STORAGE: '#9b59b6',
            ComponentType.FIREWALL: '#34495e',
            ComponentType.ROUTER: '#16a085',
            ComponentType.CONTAINER: '#e67e22',
            ComponentType.FUNCTION: '#95a5a6'
        }
        return color_map.get(component_type, '#7f8c8d')
    
    def analyze_dependencies(self) -> Dict[str, Any]:
        """分析依赖关系"""
        dependency_analysis = {
            'dependency_matrix': self._create_dependency_matrix(),
            'circular_dependencies': self._find_circular_dependencies(),
            'dependency_depth': self._calculate_dependency_depth(),
            'critical_dependencies': self._identify_critical_dependencies()
        }
        return dependency_analysis
    
    def _create_dependency_matrix(self) -> Dict[str, Dict[str, bool]]:
        """创建依赖矩阵"""
        matrix = {}
        for source in self.graph.nodes():
            matrix[source] = {}
            for target in self.graph.nodes():
                matrix[source][target] = self.graph.has_edge(source, target)
        return matrix
    
    def _find_circular_dependencies(self) -> List[List[str]]:
        """查找循环依赖"""
        try:
            cycles = list(nx.simple_cycles(self.graph))
            return cycles
        except:
            return []
    
    def _calculate_dependency_depth(self) -> Dict[str, int]:
        """计算依赖深度"""
        depth_map = {}
        
        # 计算每个节点的最长路径
        for node in self.graph.nodes():
            try:
                longest_path = nx.dag_longest_path_length(self.graph, source=node)
                depth_map[node] = longest_path
            except:
                depth_map[node] = 0
        
        return depth_map
    
    def _identify_critical_dependencies(self) -> List[str]:
        """识别关键依赖"""
        critical_deps = []
        
        # 基于介数中心性识别关键节点
        centrality = nx.betweenness_centrality(self.graph)
        threshold = sum(centrality.values()) / len(centrality) if centrality else 0
        
        for node, centrality_score in centrality.items():
            if centrality_score > threshold:
                critical_deps.append(node)
        
        return critical_deps

# 使用示例
analyzer = ArchitectureAnalyzer()

# 添加组件
web_server = Component(
    id="web-1", name="Web Server 1", 
    type=ComponentType.SERVER, ip_address="10.0.1.10", 
    port=80, status="running", metadata={}
)

db_server = Component(
    id="db-1", name="Database Server",
    type=ComponentType.DATABASE, ip_address="10.0.1.20",
    port=3306, status="running", metadata={}
)

analyzer.add_component(web_server)
analyzer.add_component(db_server)

# 添加连接
connection = Connection(
    source="web-1", target="db-1",
    protocol="tcp", port=3306,
    bandwidth=1000, latency=5.0
)
analyzer.add_connection(connection)

# 分析架构
topology_analysis = analyzer.analyze_topology()
spof = analyzer.identify_single_points_of_failure()
redundancy_score = analyzer.calculate_redundancy_score()

print(f"拓扑分析: {topology_analysis}")
print(f"单点故障: {spof}")
print(f"冗余评分: {redundancy_score}")
```

### 性能分析器
```python
# performance_analyzer.py
import psutil
import time
import numpy as np
from typing import Dict, List, Any, Optional
from dataclasses import dataclass
from datetime import datetime, timedelta
import threading
import logging

class MetricType(Enum):
    CPU = "cpu"
    MEMORY = "memory"
    NETWORK = "network"
    DISK = "disk"
    APPLICATION = "application"

class AlertLevel(Enum):
    INFO = "info"
    WARNING = "warning"
    CRITICAL = "critical"

@dataclass
class Metric:
    name: str
    value: float
    unit: str
    timestamp: datetime
    threshold: float
    alert_level: AlertLevel

@dataclass
class PerformanceIssue:
    component_id: str
    issue_type: str
    description: str
    severity: str
    recommendations: List[str]
    detected_at: datetime

class PerformanceAnalyzer:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.metrics_history = []
        self.performance_issues = []
        self.is_monitoring = False
        self.monitoring_thread = None
        self.thresholds = self._init_thresholds()
    
    def _init_thresholds(self) -> Dict[str, Dict[str, float]]:
        """初始化阈值配置"""
        return {
            'cpu': {
                'warning': 70.0,
                'critical': 90.0
            },
            'memory': {
                'warning': 80.0,
                'critical': 95.0
            },
            'disk': {
                'warning': 85.0,
                'critical': 95.0
            },
            'network': {
                'warning': 80.0,
                'critical': 95.0
            }
        }
    
    def start_monitoring(self, interval: int = 60):
        """开始性能监控"""
        self.is_monitoring = True
        
        def monitoring_loop():
            while self.is_monitoring:
                try:
                    self._collect_metrics()
                    self._analyze_performance()
                    time.sleep(interval)
                except Exception as e:
                    self.logger.error(f"监控错误: {e}")
        
        self.monitoring_thread = threading.Thread(target=monitoring_loop)
        self.monitoring_thread.daemon = True
        self.monitoring_thread.start()
        
        self.logger.info(f"性能监控已启动，间隔: {interval}秒")
    
    def stop_monitoring(self):
        """停止性能监控"""
        self.is_monitoring = False
        if self.monitoring_thread:
            self.monitoring_thread.join()
        self.logger.info("性能监控已停止")
    
    def _collect_metrics(self):
        """收集性能指标"""
        timestamp = datetime.now()
        
        # CPU指标
        cpu_percent = psutil.cpu_percent(interval=1)
        cpu_metric = Metric(
            name="cpu_usage",
            value=cpu_percent,
            unit="percent",
            timestamp=timestamp,
            threshold=self.thresholds['cpu']['warning'],
            alert_level=self._get_alert_level(cpu_percent, 'cpu')
        )
        self.metrics_history.append(cpu_metric)
        
        # 内存指标
        memory = psutil.virtual_memory()
        memory_metric = Metric(
            name="memory_usage",
            value=memory.percent,
            unit="percent",
            timestamp=timestamp,
            threshold=self.thresholds['memory']['warning'],
            alert_level=self._get_alert_level(memory.percent, 'memory')
        )
        self.metrics_history.append(memory_metric)
        
        # 磁盘指标
        disk = psutil.disk_usage('/')
        disk_percent = (disk.used / disk.total) * 100
        disk_metric = Metric(
            name="disk_usage",
            value=disk_percent,
            unit="percent",
            timestamp=timestamp,
            threshold=self.thresholds['disk']['warning'],
            alert_level=self._get_alert_level(disk_percent, 'disk')
        )
        self.metrics_history.append(disk_metric)
        
        # 网络指标
        network = psutil.net_io_counters()
        network_metric = Metric(
            name="network_bytes",
            value=network.bytes_sent + network.bytes_recv,
            unit="bytes",
            timestamp=timestamp,
            threshold=0,  # 网络流量需要特殊处理
            alert_level=AlertLevel.INFO
        )
        self.metrics_history.append(network_metric)
        
        # 保持历史记录在合理范围内
        if len(self.metrics_history) > 10000:
            self.metrics_history = self.metrics_history[-5000:]
    
    def _get_alert_level(self, value: float, metric_type: str) -> AlertLevel:
        """获取告警级别"""
        thresholds = self.thresholds.get(metric_type, {})
        
        if value >= thresholds.get('critical', 95):
            return AlertLevel.CRITICAL
        elif value >= thresholds.get('warning', 80):
            return AlertLevel.WARNING
        else:
            return AlertLevel.INFO
    
    def _analyze_performance(self):
        """分析性能问题"""
        if len(self.metrics_history) < 10:
            return
        
        # 获取最近的指标
        recent_metrics = self.metrics_history[-100:]
        
        # 分析CPU问题
        cpu_issues = self._analyze_cpu_issues(recent_metrics)
        self.performance_issues.extend(cpu_issues)
        
        # 分析内存问题
        memory_issues = self._analyze_memory_issues(recent_metrics)
        self.performance_issues.extend(memory_issues)
        
        # 分析磁盘问题
        disk_issues = self._analyze_disk_issues(recent_metrics)
        self.performance_issues.extend(disk_issues)
        
        # 分析网络问题
        network_issues = self._analyze_network_issues(recent_metrics)
        self.performance_issues.extend(network_issues)
        
        # 保持问题列表在合理范围内
        if len(self.performance_issues) > 1000:
            self.performance_issues = self.performance_issues[-500:]
    
    def _analyze_cpu_issues(self, metrics: List[Metric]) -> List[PerformanceIssue]:
        """分析CPU问题"""
        issues = []
        cpu_metrics = [m for m in metrics if m.name == "cpu_usage"]
        
        if len(cpu_metrics) < 5:
            return issues
        
        # 检查CPU使用率过高
        avg_cpu = np.mean([m.value for m in cpu_metrics])
        max_cpu = np.max([m.value for m in cpu_metrics])
        
        if max_cpu >= self.thresholds['cpu']['critical']:
            issue = PerformanceIssue(
                component_id="system",
                issue_type="cpu_overload",
                description=f"CPU使用率过高，峰值: {max_cpu:.1f}%",
                severity="critical",
                recommendations=[
                    "检查CPU密集型进程",
                    "考虑水平扩展",
                    "优化应用程序性能",
                    "增加CPU资源"
                ],
                detected_at=datetime.now()
            )
            issues.append(issue)
        elif avg_cpu >= self.thresholds['cpu']['warning']:
            issue = PerformanceIssue(
                component_id="system",
                issue_type="cpu_high",
                description=f"CPU使用率偏高，平均值: {avg_cpu:.1f}%",
                severity="warning",
                recommendations=[
                    "监控CPU使用趋势",
                    "优化进程调度",
                    "检查后台任务"
                ],
                detected_at=datetime.now()
            )
            issues.append(issue)
        
        return issues
    
    def _analyze_memory_issues(self, metrics: List[Metric]) -> List[PerformanceIssue]:
        """分析内存问题"""
        issues = []
        memory_metrics = [m for m in metrics if m.name == "memory_usage"]
        
        if len(memory_metrics) < 5:
            return issues
        
        # 检查内存使用率过高
        avg_memory = np.mean([m.value for m in memory_metrics])
        max_memory = np.max([m.value for m in memory_metrics])
        
        if max_memory >= self.thresholds['memory']['critical']:
            issue = PerformanceIssue(
                component_id="system",
                issue_type="memory_overload",
                description=f"内存使用率过高，峰值: {max_memory:.1f}%",
                severity="critical",
                recommendations=[
                    "检查内存泄漏",
                    "增加内存容量",
                    "优化内存使用",
                    "重启占用内存过多的进程"
                ],
                detected_at=datetime.now()
            )
            issues.append(issue)
        elif avg_memory >= self.thresholds['memory']['warning']:
            issue = PerformanceIssue(
                component_id="system",
                issue_type="memory_high",
                description=f"内存使用率偏高，平均值: {avg_memory:.1f}%",
                severity="warning",
                recommendations=[
                    "监控内存使用趋势",
                    "检查内存泄漏",
                    "优化应用程序"
                ],
                detected_at=datetime.now()
            )
            issues.append(issue)
        
        return issues
    
    def _analyze_disk_issues(self, metrics: List[Metric]) -> List[PerformanceIssue]:
        """分析磁盘问题"""
        issues = []
        disk_metrics = [m for m in metrics if m.name == "disk_usage"]
        
        if len(disk_metrics) < 5:
            return issues
        
        # 检查磁盘使用率过高
        avg_disk = np.mean([m.value for m in disk_metrics])
        max_disk = np.max([m.value for m in disk_metrics])
        
        if max_disk >= self.thresholds['disk']['critical']:
            issue = PerformanceIssue(
                component_id="system",
                issue_type="disk_full",
                description=f"磁盘使用率过高，峰值: {max_disk:.1f}%",
                severity="critical",
                recommendations=[
                    "清理不必要的文件",
                    "压缩或归档数据",
                    "增加存储容量",
                    "设置自动清理策略"
                ],
                detected_at=datetime.now()
            )
      
