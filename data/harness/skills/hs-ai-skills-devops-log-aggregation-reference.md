---
disable-model-invocation: true
name: hs-ai-skills-devops-log-aggregation-reference
description: "日志聚合参考文档｜# 日志聚合参考文档"
metadata:
  tags: "日志聚合参考文档,ai-skills,devops,log-aggregation,reference,md"
  category: "ai-skills"
---

# 日志聚合参考文档

## 日志聚合概述

### 什么是日志聚合
日志聚合是一个集中化收集、处理、存储和分析分布式系统日志数据的解决方案。该工具支持多种日志源、实时处理、智能分析、可视化展示和告警通知，帮助运维团队快速定位问题、监控系统状态、优化性能和保障安全。

### 主要功能
- **多源日志收集**: 支持文件、API、消息队列、Syslog等多种日志源
- **实时日志处理**: 实时解析、过滤、丰富和转换日志数据
- **灵活存储策略**: 支持Elasticsearch、MongoDB等多种存储引擎
- **智能查询分析**: 提供强大的查询语言和可视化分析能力
- **自动告警通知**: 基于阈值、趋势和关键词的智能告警
- **性能优化**: 高并发处理、内存管理和存储优化
- **安全保障**: 访问控制、数据加密和权限管理
- **集成扩展**: 与监控工具、消息队列和云服务集成

## 核心组件架构

### 日志收集器
```python
# log_collector.py
import os
import time
import json
import re
from typing import Dict, List, Any, Optional, Callable
from dataclasses import dataclass
from enum import Enum
from datetime import datetime
import threading
import queue
import logging
from watchdog.observers import Observer
from watchdog.events import FileSystemEventHandler

class CollectionType(Enum):
    FILE_MONITOR = "file_monitor"
    API_ENDPOINT = "api_endpoint"
    MESSAGE_QUEUE = "message_queue"
    SYSLOG = "syslog"
    CONTAINER_LOG = "container_log"

class LogLevel(Enum):
    DEBUG = "DEBUG"
    INFO = "INFO"
    WARNING = "WARNING"
    ERROR = "ERROR"
    CRITICAL = "CRITICAL"

@dataclass
class LogEntry:
    timestamp: datetime
    level: LogLevel
    message: str
    source: str
    metadata: Dict[str, Any]
    raw_data: str

@dataclass
class CollectionConfig:
    collection_type: CollectionType
    source_path: str
    file_pattern: str
    encoding: str = "utf-8"
    multiline_pattern: Optional[str] = None
    exclude_patterns: List[str] = None

class FileLogHandler(FileSystemEventHandler):
    def __init__(self, callback: Callable[[str], None], file_pattern: str):
        self.callback = callback
        self.file_pattern = re.compile(file_pattern)
        self.file_positions = {}
        super().__init__()
    
    def on_modified(self, event):
        if not event.is_directory and self.file_pattern.match(event.src_path):
            self._read_new_lines(event.src_path)
    
    def _read_new_lines(self, file_path: str):
        try:
            current_pos = self.file_positions.get(file_path, 0)
            with open(file_path, 'r', encoding='utf-8') as f:
                f.seek(current_pos)
                new_lines = f.readlines()
                self.file_positions[file_path] = f.tell()
                
                for line in new_lines:
                    if line.strip():
                        self.callback(line.strip())
        except Exception as e:
            logging.error(f"读取文件 {file_path} 失败: {e}")

class LogCollector:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.observers = []
        self.processors = []
        self.output_queue = queue.Queue()
        self.is_running = False
        self.collection_threads = []
    
    def add_file_source(self, config: CollectionConfig):
        """添加文件日志源"""
        if config.collection_type != CollectionType.FILE_MONITOR:
            raise ValueError("配置类型必须为FILE_MONITOR")
        
        event_handler = FileLogHandler(self._process_log_line, config.file_pattern)
        observer = Observer()
        observer.schedule(event_handler, config.source_path, recursive=True)
        self.observers.append(observer)
    
    def add_api_source(self, config: CollectionConfig):
        """添加API日志源"""
        if config.collection_type != CollectionType.API_ENDPOINT:
            raise ValueError("配置类型必须为API_ENDPOINT")
        
        # 启动API服务器接收日志
        thread = threading.Thread(target=self._start_api_server, args=(config,))
        thread.daemon = True
        self.collection_threads.append(thread)
    
    def add_syslog_source(self, config: CollectionConfig):
        """添加Syslog日志源"""
        if config.collection_type != CollectionType.SYSLOG:
            raise ValueError("配置类型必须为SYSLOG")
        
        thread = threading.Thread(target=self._start_syslog_server, args=(config,))
        thread.daemon = True
        self.collection_threads.append(thread)
    
    def _process_log_line(self, line: str):
        """处理日志行"""
        try:
            # 基本解析
            log_entry = self._parse_log_line(line)
            
            # 应用处理器
            for processor in self.processors:
                log_entry = processor.process(log_entry)
            
            # 放入输出队列
            self.output_queue.put(log_entry)
            
        except Exception as e:
            self.logger.error(f"处理日志行失败: {e}")
    
    def _parse_log_line(self, line: str) -> LogEntry:
        """解析日志行"""
        # 尝试JSON解析
        try:
            data = json.loads(line)
            return LogEntry(
                timestamp=datetime.fromisoformat(data.get('timestamp', datetime.now().isoformat())),
                level=LogLevel(data.get('level', 'INFO')),
                message=data.get('message', ''),
                source=data.get('source', 'unknown'),
                metadata=data.get('metadata', {}),
                raw_data=line
            )
        except json.JSONDecodeError:
            # 尝试标准日志格式解析
            return self._parse_standard_log(line)
    
    def _parse_standard_log(self, line: str) -> LogEntry:
        """解析标准日志格式"""
        # 简化的标准日志格式解析
        timestamp_pattern = r'(\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2})'
        level_pattern = r'(DEBUG|INFO|WARNING|ERROR|CRITICAL)'
        
        timestamp_match = re.search(timestamp_pattern, line)
        level_match = re.search(level_pattern, line)
        
        timestamp = datetime.fromisoformat(timestamp_match.group(1)) if timestamp_match else datetime.now()
        level = LogLevel(level_match.group(1)) if level_match else LogLevel.INFO
        
        return LogEntry(
            timestamp=timestamp,
            level=level,
            message=line,
            source='unknown',
            metadata={},
            raw_data=line
        )
    
    def _start_api_server(self, config: CollectionConfig):
        """启动API服务器"""
        from flask import Flask, request
        
        app = Flask(__name__)
        
        @app.route('/logs', methods=['POST'])
        def receive_logs():
            try:
                logs = request.json
                if isinstance(logs, list):
                    for log in logs:
                        self._process_log_line(json.dumps(log))
                else:
                    self._process_log_line(json.dumps(logs))
                return {'status': 'success'}, 200
            except Exception as e:
                self.logger.error(f"API接收日志失败: {e}")
                return {'status': 'error', 'message': str(e)}, 500
        
        app.run(host='0.0.0.0', port=8080)
    
    def _start_syslog_server(self, config: CollectionConfig):
        """启动Syslog服务器"""
        import socketserver
        import struct
        
        class SyslogHandler(socketserver.BaseRequestHandler):
            def handle(self):
                data = self.request[0]
                try:
                    # 简化的syslog解析
                    message = data.decode('utf-8').strip()
                    collector._process_log_line(message)
                except Exception as e:
                    logging.error(f"Syslog处理失败: {e}")
        
        server = socketserver.UDPServer(('0.0.0.0', 514), SyslogHandler)
        server.serve_forever()
    
    def add_processor(self, processor):
        """添加日志处理器"""
        self.processors.append(processor)
    
    def start_collection(self):
        """开始日志收集"""
        self.is_running = True
        
        # 启动文件监控
        for observer in self.observers:
            observer.start()
        
        # 启动其他收集线程
        for thread in self.collection_threads:
            thread.start()
        
        self.logger.info("日志收集已启动")
    
    def stop_collection(self):
        """停止日志收集"""
        self.is_running = False
        
        # 停止文件监控
        for observer in self.observers:
            observer.stop()
            observer.join()
        
        self.logger.info("日志收集已停止")
    
    def get_logs(self, timeout: float = 1.0) -> List[LogEntry]:
        """获取处理后的日志"""
        logs = []
        try:
            while True:
                log = self.output_queue.get(timeout=timeout)
                logs.append(log)
        except queue.Empty:
            pass
        return logs

# 使用示例
collector = LogCollector()

# 添加文件日志源
file_config = CollectionConfig(
    collection_type=CollectionType.FILE_MONITOR,
    source_path="/var/log",
    file_pattern=r".*\.log$"
)
collector.add_file_source(file_config)

# 启动收集
collector.start_collection()

# 获取日志
while True:
    logs = collector.get_logs()
    for log in logs:
        print(f"{log.timestamp} [{log.level}] {log.message}")
    time.sleep(1)
```

### 日志处理器
```python
# log_processor.py
import re
import json
import geoip2.database
import user_agents
from typing import Dict, List, Any, Optional
from dataclasses import dataclass
from datetime import datetime
import logging

@dataclass
class ProcessingRule:
    name: str
    pattern: str
    action: str
    target_field: str
    value_template: Optional[str] = None

class LogProcessor:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.rules = []
        self.field_mappings = {}
        self.filters = []
        self.enrichers = []
        
        # 初始化外部数据源
        self._init_external_sources()
    
    def _init_external_sources(self):
        """初始化外部数据源"""
        try:
            # GeoIP数据库
            self.geoip_reader = geoip2.database.Reader('GeoLite2-City.mmdb')
        except:
            self.geoip_reader = None
        
        try:
            # 用户代理解析器
            self.ua_parser = user_agents.UserAgent()
        except:
            self.ua_parser = None
    
    def add_parsing_rule(self, rule: ProcessingRule):
        """添加解析规则"""
        self.rules.append(rule)
    
    def add_field_mapping(self, source_field: str, target_field: str):
        """添加字段映射"""
        self.field_mappings[source_field] = target_field
    
    def add_filter(self, filter_func):
        """添加过滤器"""
        self.filters.append(filter_func)
    
    def add_enricher(self, enricher_func):
        """添加数据丰富器"""
        self.enrichers.append(enricher_func)
    
    def process(self, log_entry: LogEntry) -> LogEntry:
        """处理日志条目"""
        try:
            # 解析原始数据
            parsed_data = self._parse_raw_data(log_entry.raw_data)
            
            # 应用字段映射
            mapped_data = self._apply_field_mappings(parsed_data)
            
            # 应用过滤器
            if not self._apply_filters(mapped_data):
                return None
            
            # 数据丰富
            enriched_data = self._apply_enrichment(mapped_data)
            
            # 更新日志条目
            log_entry.metadata.update(enriched_data)
            
            return log_entry
            
        except Exception as e:
            self.logger.error(f"处理日志失败: {e}")
            return log_entry
    
    def _parse_raw_data(self, raw_data: str) -> Dict[str, Any]:
        """解析原始数据"""
        result = {}
        
        # 尝试JSON解析
        try:
            return json.loads(raw_data)
        except json.JSONDecodeError:
            pass
        
        # 应用解析规则
        for rule in self.rules:
            try:
                match = re.search(rule.pattern, raw_data)
                if match:
                    if rule.action == 'extract':
                        if rule.target_field and match.groups():
                            result[rule.target_field] = match.group(1)
                        elif rule.target_field:
                            result[rule.target_field] = match.group(0)
                    elif rule.action == 'replace' and rule.value_template:
                        result[rule.target_field] = match.expand(rule.value_template)
            except Exception as e:
                self.logger.error(f"应用解析规则失败: {e}")
        
        return result
    
    def _apply_field_mappings(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """应用字段映射"""
        mapped_data = {}
        
        for source_field, target_field in self.field_mappings.items():
            if source_field in data:
                mapped_data[target_field] = data[source_field]
        
        # 保留未映射的字段
        for field, value in data.items():
            if field not in self.field_mappings:
                mapped_data[field] = value
        
        return mapped_data
    
    def _apply_filters(self, data: Dict[str, Any]) -> bool:
        """应用过滤器"""
        for filter_func in self.filters:
            try:
                if not filter_func(data):
                    return False
            except Exception as e:
                self.logger.error(f"应用过滤器失败: {e}")
                return False
        
        return True
    
    def _apply_enrichment(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """应用数据丰富"""
        enriched_data = data.copy()
        
        for enricher_func in self.enrichers:
            try:
                enriched_data = enricher_func(enriched_data)
            except Exception as e:
                self.logger.error(f"应用数据丰富失败: {e}")
        
        return enriched_data
    
    def enrich_geoip(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """GeoIP数据丰富"""
        if not self.geoip_reader:
            return data
        
        ip_address = data.get('client_ip') or data.get('remote_addr')
        if ip_address:
            try:
                response = self.geoip_reader.city(ip_address)
                data['geoip'] = {
                    'country': response.country.name,
                    'country_code': response.country.iso_code,
                    'city': response.city.name,
                    'latitude': response.location.latitude,
                    'longitude': response.location.longitude
                }
            except:
                pass
        
        return data
    
    def enrich_user_agent(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """用户代理数据丰富"""
        if not self.ua_parser:
            return data
        
        user_agent = data.get('user_agent') or data.get('User-Agent')
        if user_agent:
            try:
                parsed_ua = self.ua_parser.parse(user_agent)
                data['user_agent_info'] = {
                    'browser': parsed_ua.browser.family,
                    'browser_version': parsed_ua.browser.version_string,
                    'os': parsed_ua.os.family,
                    'os_version': parsed_ua.os.version_string,
                    'device': parsed_ua.device.family
                }
            except:
                pass
        
        return data
    
    def enrich_timestamp(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """时间戳数据丰富"""
        timestamp = data.get('timestamp')
        if timestamp:
            try:
                if isinstance(timestamp, str):
                    dt = datetime.fromisoformat(timestamp)
                elif isinstance(timestamp, (int, float)):
                    dt = datetime.fromtimestamp(timestamp)
                else:
                    return data
                
                data['timestamp_enriched'] = {
                    'datetime': dt,
                    'date': dt.date().isoformat(),
                    'time': dt.time().isoformat(),
                    'hour': dt.hour,
                    'day_of_week': dt.weekday(),
                    'day_of_month': dt.day,
                    'month': dt.month,
                    'year': dt.year
                }
            except:
                pass
        
        return data

# 处理器示例
def create_web_log_processor() -> LogProcessor:
    """创建Web日志处理器"""
    processor = LogProcessor()
    
    # 添加解析规则
    processor.add_parsing_rule(ProcessingRule(
        name="apache_combined_log",
        pattern=r'(\S+) \S+ \S+ \[([\w:/]+\s[+\-]\d{4})\] "(\S+) (\S+) (\S+)" (\d{3}) (\d+) "([^"]*)" "([^"]*)"',
        action="extract",
        target_field="apache_log"
    ))
    
    # 添加字段映射
    processor.add_field_mapping("client_ip", "ip_address")
    processor.add_field_mapping("timestamp", "log_time")
    processor.add_field_mapping("method", "http_method")
    processor.add_field_mapping("url", "request_url")
    processor.add_field_mapping("status", "http_status")
    processor.add_field_mapping("size", "response_size")
    
    # 添加过滤器
    def filter_health_checks(data):
        """过滤健康检查请求"""
        url = data.get('request_url', '')
        return '/health' not in url and '/ping' not in url
    
    processor.add_filter(filter_health_checks)
    
    # 添加数据丰富器
    processor.add_enricher(processor.enrich_geoip)
    processor.add_enricher(processor.enrich_user_agent)
    processor.add_enricher(processor.enrich_timestamp)
    
    return processor

# 使用示例
processor = create_web_log_processor()
collector.add_processor(processor)
```

### 日志存储管理器
```python
# log_storage.py
import json
import time
from typing import Dict, List, Any, Optional
from dataclasses import dataclass
from datetime import datetime, timedelta
from enum import Enum
import logging
from elasticsearch import Elasticsearch
from pymongo import MongoClient
import redis

class StorageType(Enum):
    ELASTICSEARCH = "elasticsearch"
    MONGODB = "mongodb"
    REDIS = "redis"
    CUSTOM = "custom"

@dataclass
class StorageConfig:
    storage_type: StorageType
    connection_string: str
    index_name: str
    retention_days: int = 30
    shard_count: int = 1
    replica_count: int = 1

class LogStorage:
    def __init__(self, config: StorageConfig):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.client = None
        self._init_connection()
    
    def _init_connection(self):
        """初始化存储连接"""
        if self.config.storage_type == StorageType.ELASTICSEARCH:
            self.client = Elasticsearch([self.config.connection_string])
            self._create_elasticsearch_index()
        elif self.config.storage_type == StorageType.MONGODB:
            self.client = MongoClient(self.config.connection_string)
            self._create_mongodb_collection()
        elif self.config.storage_type == StorageType.REDIS:
            self.client = redis.from_url(self.config.connection_string)
    
    def _create_elasticsearch_index(self):
        """创建Elasticsearch索引"""
        if not self.client.indices.exists(index=self.config.index_name):
            index_mapping = {
                "mappings": {
                    "properties": {
                        "timestamp": {"type": "date"},
                        "level": {"type": "keyword"},
                        "message": {"type": "text"},
                        "source": {"type": "keyword"},
                        "metadata": {"type": "object"},
                        "raw_data": {"type": "text"}
                    }
                },
                "settings": {
                    "number_of_shards": self.config.shard_count,
                    "number_of_replicas": self.config.replica_count
                }
            }
            self.client.indices.create(index=self.config.index_name, body=index_mapping)
    
    def _create_mongodb_collection(self):
        """创建MongoDB集合"""
        db_name, collection_name = self.config.index_name.split('.', 1)
        db = self.client[db_name]
        collection = db[collection_name]
        
        # 创建索引
        collection.create_index([("timestamp", -1)])
        collection.create_index([("level", 1)])
        collection.create_index([("source", 1)])
    
    def store_log(self, log_entry: LogEntry):
        """存储日志条目"""
        try:
            doc = {
                "timestamp": log_entry.timestamp.isoformat(),
                "level": log_entry.level.value,
                "message": log_entry.message,
                "source": log_entry.source,
                "metadata": log_entry.metadata,
                "raw_data": log_entry.raw_data
            }
    
