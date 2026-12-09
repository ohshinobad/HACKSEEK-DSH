---
disable-model-invocation: true
name: hs-ai-skills-devops-monitoring-alerting-reference
description: "监控告警参考文档｜# 监控告警参考文档"
metadata:
  tags: "监控告警参考文档,ai-skills,devops,monitoring-alerting,reference,md"
  category: "ai-skills"
---

# 监控告警参考文档

## 监控告警概述

### 什么是监控告警系统
监控告警系统是一个综合性的运维监控解决方案，用于实时监控系统状态、收集性能指标、检测异常情况、发送告警通知和执行自动化响应。该系统支持多种监控目标、灵活的告警规则、多渠道通知和智能化的运维自动化，帮助运维团队快速发现和解决问题，保障系统稳定运行。

### 主要功能
- **多维度监控**: 应用性能、基础设施、业务指标、用户体验监控
- **实时指标收集**: 支持Agent、API、日志等多种数据采集方式
- **智能告警检测**: 阈值告警、趋势告警、异常检测和复合告警
- **多渠道通知**: 邮件、短信、即时消息、电话等多种通知方式
- **可视化仪表板**: 实时监控图表、系统概览和业务指标展示
- **自动化响应**: 自动扩容、自动重启、故障转移和自动修复
- **集成能力**: 与主流监控工具和云平台深度集成
- **数据分析**: 历史数据分析、趋势预测和容量规划

## 核心监控引擎

### 指标收集器
```python
# metrics_collector.py
import time
import psutil
import requests
import json
import threading
import queue
from typing import Dict, List, Any, Optional, Callable
from dataclasses import dataclass
from enum import Enum
from datetime import datetime
import logging

class MetricType(Enum):
    COUNTER = "counter"
    GAUGE = "gauge"
    HISTOGRAM = "histogram"
    SUMMARY = "summary"

class DataSource(Enum):
    AGENT = "agent"
    API = "api"
    LOG = "log"
    CUSTOM = "custom"

@dataclass
class Metric:
    name: str
    value: float
    metric_type: MetricType
    timestamp: datetime
    labels: Dict[str, str]
    source: str

@dataclass
class CollectionConfig:
    source_type: DataSource
    collection_interval: int  # 秒
    timeout: int = 30
    retry_count: int = 3
    batch_size: int = 100

class MetricsCollector:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.metrics_queue = queue.Queue()
        self.collectors = {}
        self.is_running = False
        self.collection_threads = []
        self.callbacks = []
    
    def add_collector(self, name: str, collector_func: Callable[[], List[Metric]], config: CollectionConfig):
        """添加指标收集器"""
        self.collectors[name] = {
            'function': collector_func,
            'config': config,
            'last_collection': 0
        }
        self.logger.info(f"添加指标收集器: {name}")
    
    def add_callback(self, callback: Callable[[Metric], None]):
        """添加指标回调"""
        self.callbacks.append(callback)
    
    def start_collection(self):
        """开始指标收集"""
        self.is_running = True
        
        for name, collector_info in self.collectors.items():
            thread = threading.Thread(
                target=self._collection_loop,
                args=(name, collector_info)
            )
            thread.daemon = True
            thread.start()
            self.collection_threads.append(thread)
        
        self.logger.info("指标收集已启动")
    
    def stop_collection(self):
        """停止指标收集"""
        self.is_running = False
        
        for thread in self.collection_threads:
            thread.join()
        
        self.logger.info("指标收集已停止")
    
    def _collection_loop(self, name: str, collector_info: Dict[str, Any]):
        """收集循环"""
        collector_func = collector_info['function']
        config = collector_info['config']
        
        while self.is_running:
            try:
                current_time = time.time()
                
                # 检查是否到了收集时间
                if current_time - collector_info['last_collection'] >= config.collection_interval:
                    # 收集指标
                    metrics = collector_func()
                    
                    # 处理指标
                    for metric in metrics:
                        self._process_metric(metric)
                    
                    collector_info['last_collection'] = current_time
                
                time.sleep(1)
                
            except Exception as e:
                self.logger.error(f"收集器 {name} 运行失败: {e}")
                time.sleep(config.collection_interval)
    
    def _process_metric(self, metric: Metric):
        """处理指标"""
        try:
            # 放入队列
            self.metrics_queue.put(metric)
            
            # 调用回调
            for callback in self.callbacks:
                callback(metric)
                
        except Exception as e:
            self.logger.error(f"处理指标失败: {e}")
    
    def get_metrics(self, timeout: float = 1.0) -> List[Metric]:
        """获取指标"""
        metrics = []
        try:
            while True:
                metric = self.metrics_queue.get(timeout=timeout)
                metrics.append(metric)
        except queue.Empty:
            pass
        return metrics

# 系统指标收集器
def collect_system_metrics() -> List[Metric]:
    """收集系统指标"""
    metrics = []
    timestamp = datetime.now()
    
    # CPU指标
    cpu_percent = psutil.cpu_percent(interval=1)
    metrics.append(Metric(
        name="system_cpu_usage",
        value=cpu_percent,
        metric_type=MetricType.GAUGE,
        timestamp=timestamp,
        labels={"host": "localhost"},
        source="system"
    ))
    
    # 内存指标
    memory = psutil.virtual_memory()
    metrics.append(Metric(
        name="system_memory_usage",
        value=memory.percent,
        metric_type=MetricType.GAUGE,
        timestamp=timestamp,
        labels={"host": "localhost"},
        source="system"
    ))
    
    metrics.append(Metric(
        name="system_memory_available",
        value=memory.available,
        metric_type=MetricType.GAUGE,
        timestamp=timestamp,
        labels={"host": "localhost"},
        source="system"
    ))
    
    # 磁盘指标
    disk = psutil.disk_usage('/')
    disk_usage = (disk.used / disk.total) * 100
    metrics.append(Metric(
        name="system_disk_usage",
        value=disk_usage,
        metric_type=MetricType.GAUGE,
        timestamp=timestamp,
        labels={"host": "localhost", "mount": "/"},
        source="system"
    ))
    
    # 网络指标
    network = psutil.net_io_counters()
    metrics.append(Metric(
        name="system_network_bytes_sent",
        value=network.bytes_sent,
        metric_type=MetricType.COUNTER,
        timestamp=timestamp,
        labels={"host": "localhost"},
        source="system"
    ))
    
    metrics.append(Metric(
        name="system_network_bytes_recv",
        value=network.bytes_recv,
        metric_type=MetricType.COUNTER,
        timestamp=timestamp,
        labels={"host": "localhost"},
        source="system"
    ))
    
    return metrics

# 应用指标收集器
def collect_application_metrics() -> List[Metric]:
    """收集应用指标"""
    metrics = []
    timestamp = datetime.now()
    
    # 模拟应用指标
    import random
    
    # 响应时间
    response_time = random.uniform(50, 500)
    metrics.append(Metric(
        name="app_response_time",
        value=response_time,
        metric_type=MetricType.GAUGE,
        timestamp=timestamp,
        labels={"service": "web-api", "endpoint": "/api/users"},
        source="application"
    ))
    
    # 请求计数
    request_count = random.randint(100, 1000)
    metrics.append(Metric(
        name="app_requests_total",
        value=request_count,
        metric_type=MetricType.COUNTER,
        timestamp=timestamp,
        labels={"service": "web-api", "method": "GET"},
        source="application"
    ))
    
    # 错误率
    error_rate = random.uniform(0, 5)
    metrics.append(Metric(
        name="app_error_rate",
        value=error_rate,
        metric_type=MetricType.GAUGE,
        timestamp=timestamp,
        labels={"service": "web-api"},
        source="application"
    ))
    
    return metrics

# 使用示例
collector = MetricsCollector()

# 添加系统指标收集器
system_config = CollectionConfig(
    source_type=DataSource.AGENT,
    collection_interval=30
)
collector.add_collector("system", collect_system_metrics, system_config)

# 添加应用指标收集器
app_config = CollectionConfig(
    source_type=DataSource.CUSTOM,
    collection_interval=60
)
collector.add_collector("application", collect_application_metrics, app_config)

# 启动收集
collector.start_collection()

# 获取指标
while True:
    metrics = collector.get_metrics(timeout=1.0)
    for metric in metrics:
        print(f"{metric.timestamp} {metric.name}: {metric.value}")
    time.sleep(1)
```

### 告警检测引擎
```python
# alert_engine.py
import time
import threading
import statistics
from typing import Dict, List, Any, Optional, Callable
from dataclasses import dataclass
from enum import Enum
from datetime import datetime, timedelta
import logging

class AlertStatus(Enum):
    OK = "ok"
    WARNING = "warning"
    CRITICAL = "critical"
    UNKNOWN = "unknown"

class ComparisonOperator(Enum):
    GREATER_THAN = "gt"
    LESS_THAN = "lt"
    GREATER_EQUAL = "ge"
    LESS_EQUAL = "le"
    EQUAL = "eq"
    NOT_EQUAL = "ne"

@dataclass
class AlertRule:
    name: str
    metric_name: str
    operator: ComparisonOperator
    threshold: float
    duration: int  # 秒
    severity: AlertStatus
    labels: Dict[str, str]
    enabled: bool = True

@dataclass
class Alert:
    id: str
    rule_name: str
    severity: AlertStatus
    message: str
    triggered_at: datetime
    resolved_at: Optional[datetime]
    labels: Dict[str, str]
    annotations: Dict[str, str]

@dataclass
class MetricValue:
    value: float
    timestamp: datetime
    labels: Dict[str, str]

class AlertEngine:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.rules = {}
        self.active_alerts = {}
        self.metric_history = {}
        self.alert_callbacks = []
        self.is_running = False
        self.evaluation_thread = None
        self.max_history_size = 1000
    
    def add_rule(self, rule: AlertRule):
        """添加告警规则"""
        self.rules[rule.name] = rule
        self.logger.info(f"添加告警规则: {rule.name}")
    
    def remove_rule(self, rule_name: str):
        """移除告警规则"""
        if rule_name in self.rules:
            del self.rules[rule_name]
            self.logger.info(f"移除告警规则: {rule_name}")
    
    def add_alert_callback(self, callback: Callable[[Alert], None]):
        """添加告警回调"""
        self.alert_callbacks.append(callback)
    
    def process_metric(self, metric: Metric):
        """处理指标"""
        # 存储指标历史
        metric_key = self._get_metric_key(metric)
        if metric_key not in self.metric_history:
            self.metric_history[metric_key] = []
        
        metric_value = MetricValue(
            value=metric.value,
            timestamp=metric.timestamp,
            labels=metric.labels
        )
        
        self.metric_history[metric_key].append(metric_value)
        
        # 限制历史数据大小
        if len(self.metric_history[metric_key]) > self.max_history_size:
            self.metric_history[metric_key] = self.metric_history[metric_key][-self.max_history_size:]
    
    def start_evaluation(self, interval: int = 60):
        """开始告警评估"""
        self.is_running = True
        self.evaluation_thread = threading.Thread(
            target=self._evaluation_loop,
            args=(interval,)
        )
        self.evaluation_thread.daemon = True
        self.evaluation_thread.start()
        self.logger.info("告警评估已启动")
    
    def stop_evaluation(self):
        """停止告警评估"""
        self.is_running = False
        if self.evaluation_thread:
            self.evaluation_thread.join()
        self.logger.info("告警评估已停止")
    
    def _evaluation_loop(self, interval: int):
        """评估循环"""
        while self.is_running:
            try:
                self._evaluate_rules()
                time.sleep(interval)
            except Exception as e:
                self.logger.error(f"告警评估失败: {e}")
                time.sleep(interval)
    
    def _evaluate_rules(self):
        """评估所有规则"""
        for rule_name, rule in self.rules.items():
            if not rule.enabled:
                continue
            
            try:
                self._evaluate_rule(rule)
            except Exception as e:
                self.logger.error(f"评估规则 {rule_name} 失败: {e}")
    
    def _evaluate_rule(self, rule: AlertRule):
        """评估单个规则"""
        # 获取相关指标
        metric_values = self._get_metric_values(rule)
        
        if not metric_values:
            return
        
        # 检查是否触发告警
        is_alerting = self._check_alert_condition(rule, metric_values)
        
        alert_id = f"{rule.name}_{self._get_labels_hash(rule.labels)}"
        
        if is_alerting:
            # 检查是否已有活跃告警
            if alert_id not in self.active_alerts:
                # 创建新告警
                alert = Alert(
                    id=alert_id,
                    rule_name=rule.name,
                    severity=rule.severity,
                    message=self._generate_alert_message(rule, metric_values),
                    triggered_at=datetime.now(),
                    resolved_at=None,
                    labels=rule.labels,
                    annotations=self._generate_alert_annotations(rule, metric_values)
                )
                
                self.active_alerts[alert_id] = alert
                self._trigger_alert(alert)
                
                self.logger.warning(f"触发告警: {rule.name}")
        else:
            # 检查是否需要解决告警
            if alert_id in self.active_alerts:
                alert = self.active_alerts[alert_id]
                alert.resolved_at = datetime.now()
                self._resolve_alert(alert)
                del self.active_alerts[alert_id]
                
                self.logger.info(f"解决告警: {rule_name}")
    
    def _get_metric_key(self, metric: Metric) -> str:
        """获取指标键"""
        return f"{metric.name}_{hash(frozenset(metric.labels.items()))}"
    
    def _get_metric_values(self, rule: AlertRule) -> List[MetricValue]:
        """获取规则相关的指标值"""
        metric_key = f"{rule.metric_name}_{hash(frozenset(rule.labels.items()))}"
        return self.metric_history.get(metric_key, [])
    
    def _check_alert_condition(self, rule: AlertRule, metric_values: List[MetricValue]) -> bool:
        """检查告警条件"""
        if not metric_values:
            return False
        
        # 获取最近的指标值
        current_time = datetime.now()
        recent_values = [
            mv for mv in metric_values
            if current_time - mv.timestamp <= timedelta(seconds=rule.duration)
        ]
        
        if not recent_values:
            return False
        
        # 检查阈值条件
        latest_value = recent_values[-1].value
        
        if rule.operator == ComparisonOperator.GREATER_THAN:
            return latest_value > rule.threshold
        elif rule.operator == ComparisonOperator.LESS_THAN:
            return latest_value < rule.threshold
        elif rule.operator == ComparisonOperator.GREATER_EQUAL:
            return latest_value >= rule.threshold
        elif rule.operator == ComparisonOperator.LESS_EQUAL:
            return latest_value <= rule.threshold
        elif rule.operator == ComparisonOperator.EQUAL:
            return latest_value == rule.threshold
        elif rule.operator == ComparisonOperator.NOT_EQUAL:
            return latest_value != rule.threshold
        
        return False
    
    def _generate_alert_message(self, rule: AlertRule, metric_values: List[MetricValue]) -> str:
        """生成告警消息"""
        if not metric_values:
            return f"告警: {rule.name}"
        
        latest_value = metric_values[-1]
        return f"{rule.name}: {latest_value.value} {rule.operator.value} {rule.threshold}"
    
    def _generate_alert_annotations(self, rule: AlertRule, metric_values: List[MetricValue]) -> Dict[str, str]:
        """生成告警注释"""
        annotations = {
            "threshold": str(rule.threshold),
            "operator": rule.operator.value,
            "duration": str(rule.duration)
        }
        
        if metric_values:
            latest_value = metric_values[-1]
            annotations["current_value"] = str(latest_value.value)
            annotations["metric_timestamp"] = latest_value.timestamp.isoformat()
            
            # 计算统计信息
            values = [mv.value for mv in metric_values[-10:]]  # 最近10个值
            if len(values) > 1:
                annotations["avg_value"] = str(statistics.mean(values))
                annotations["min_value"] = str(min(values))
                annotations["max_value"] = str(max(values))
        
        return annotations
    
    def _get_labels_hash(self, labels: Dict[str, str]) -> str:
        """获取标签哈希"""
        return str(hash(frozenset(labels.items())))
    
    def _trigger_alert(self, alert: Alert):
        """触发告警"""
        for callback in self.alert_callbacks:
            try:
                callback(alert)
            except Exception as e:
                self.logger.error(f"告警回调执行失败: {e}")
    
    def _resolve_alert(self, alert: Alert):
        """解决告警"""
        for callback in self.alert_callbacks:
            try:
                callback(alert)
            except Exception as e:
                self.logger.error(f"告警解决回调执行失败: {e}")
    
    def get_active_alerts(self) -> List[Alert]:
        """获取活跃告警"""
        return list(self.active_alerts.values())

# 告警回调示例
def console_alert_callback(alert: Alert):
    """控制台告警回调"""
    if alert.resolved_at:
        print(f"[RESOLVED] {alert.severity.value.upper()} {alert.message}")
    else:
        print(f"[ALERT] {alert.severity.value.upper()} {alert.message}")

# 使用示例
alert_engine = AlertEngine()

# 添加告警规则
cpu_rule = AlertRule(
    name="high_cpu_usage",
    metric_name="system_cpu_usage",
    operator=ComparisonOperator.GREATER_THAN,
    threshold=80.0,
    duration=300,  # 5分钟
    severity=AlertStatus.WARNING,
    labels={"host": "localhost"}
)

memory_rule = AlertRule(
    name="high_memory_usage",
    metric_name="system_memory_usage",
    operator=ComparisonOperator.GREATER_THAN,
    threshold=90.0,
    duration=180,  # 3分钟
    severity=AlertStatus.CRITICAL,
    labels={"host": "localhost"}
)

alert_engine.add_rule(cpu_rule)
alert_engine.add_rule(memory_rule)

# 添加告警回调
alert_engine.add_alert_callback(console_alert_callback)

# 启动评估
alert_engine.start_evaluation(interval=60)
```

### 通知管理器
```python
# notification_manager.py
import smtplib
import requests
import json
from typing import Dict, List, Any, Optional
from dataclasses import dataclass
from enum import Enum
from datetime import datetime
import logging
from email.mime.text import MIMEText
from email.mime.multipart import MIMEMultipart

class NotificationChannel(Enum):
    EMAIL = "email"
    SMS = "sms"
    SLACK = "slack"
    WEBHOOK = "webhook"
    DINGTALK = "dingtalk"
    WECHAT = "wechat"

class NotificationStatus(Enum):
    PENDING = "pending"
    SENT = "sent"
    FAILED = "failed"
    RETRY = "retry"

@dataclass
class NotificationConfig:
    channel: NotificationChannel
    enabled: bool = True
    retry_count: int = 3
    timeout: int = 30

@dataclass
class EmailConfig(NotificationConfig):
    smtp_server: str
    smtp_port: int
    username: str
    password: str
    use_tls: bool = True
    recipients: List[str] = None

@dataclass
class SMSConfig(NotificationConfig):
    provider: str
    api_key: str
    api_secret: str
    phone_numbers: List[str] = None
    sign_name: str = ""
    template_code: str = ""

@dataclass
class SlackConfig(NotificationConfig):
    webhook_url: str
    channel: str = "#alerts"
    username: str = "AlertBot"

@dataclass
class WebhookConfig(NotificationConfig):
    url: str
    method: str = "POST"
    headers: Dict[str, str] = None
    auth_token: str = ""

@dataclass
class DingTalkConfig(NotificationConfig):
    webhook_url: str
    secret: str = ""

@dataclass
class Notification:
    id: str
    channel: NotificationChannel
    recipient: str
    subject: str
    content: str
    status: NotificationStatus
    created_at: datetime
    sent_at: Optional[datetime]
    error_message: Optional[str]

class NotificationManager:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.configs = {}
        self.notification_history = []
        self.max_history_size = 1000
    
    def add_email_config(self, name: str, config: EmailConfig):
        """添加邮件配置"""
        self.configs[name] = config
        self.logger.info(f"添加邮件配置: {name}")
    
    def add_sms_config(self, name: str, config: SMSConfig):
        """添加短信配置"""
        self.configs[name]
