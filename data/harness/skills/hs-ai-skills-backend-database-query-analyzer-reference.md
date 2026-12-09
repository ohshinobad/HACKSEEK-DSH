---
disable-model-invocation: true
name: hs-ai-skills-backend-database-query-analyzer-reference
description: "数据库查询分析器参考文档｜# 数据库查询分析器参考文档"
metadata:
  tags: "数据库查询分析器参考文档,ai-skills,backend,database-query-analyzer,reference,md"
  category: "ai-skills"
---

# 数据库查询分析器参考文档

## 数据库查询分析器概述

### 什么是数据库查询分析器
数据库查询分析器是一个专业的数据库性能监控和优化工具，用于捕获、分析、优化数据库查询语句。该工具支持多种数据库类型（MySQL、PostgreSQL、MongoDB、Redis等），提供实时查询监控、性能分析、索引优化建议、查询模式识别等功能，帮助数据库管理员和开发人员识别性能瓶颈、优化查询语句、提升数据库性能。

### 主要功能
- **查询捕获**: 支持从应用日志、数据库日志、网络流量等多种源头捕获查询语句
- **性能分析**: 提供执行时间、资源使用、锁等待等多维度性能分析
- **查询优化**: 包含索引分析、执行计划分析、查询重写建议等优化功能
- **模式识别**: 识别查询模式、异常查询、趋势分析等智能分析
- **报告生成**: 生成性能报告、优化报告、安全报告等多种报告类型
- **告警监控**: 提供实时告警、阈值监控、多渠道通知等监控功能

## 数据库查询分析器核心

### 查询分析引擎
```python
# database_query_analyzer.py
import json
import re
import time
import uuid
import logging
import threading
import queue
import hashlib
import sqlite3
import psycopg2
import pymongo
import redis
from typing import Dict, List, Any, Optional, Union, Callable, Type
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime, timedelta
from collections import defaultdict, Counter
from concurrent.futures import ThreadPoolExecutor
import statistics
import math
import numpy as np
from sklearn.cluster import KMeans
from sklearn.ensemble import IsolationForest
from sklearn.preprocessing import StandardScaler

class DatabaseType(Enum):
    """数据库类型枚举"""
    MYSQL = "mysql"
    POSTGRESQL = "postgresql"
    SQLITE = "sqlite"
    ORACLE = "oracle"
    SQLSERVER = "sqlserver"
    MONGODB = "mongodb"
    REDIS = "redis"
    ELASTICSEARCH = "elasticsearch"
    CASSANDRA = "cassandra"

class QueryType(Enum):
    """查询类型枚举"""
    SELECT = "SELECT"
    INSERT = "INSERT"
    UPDATE = "UPDATE"
    DELETE = "DELETE"
    CREATE = "CREATE"
    DROP = "DROP"
    ALTER = "ALTER"
    INDEX = "INDEX"
    UNKNOWN = "UNKNOWN"

class AnalysisType(Enum):
    """分析类型枚举"""
    PERFORMANCE = "performance"
    OPTIMIZATION = "optimization"
    PATTERN = "pattern"
    SECURITY = "security"
    TREND = "trend"

@dataclass
class DatabaseConnection:
    """数据库连接配置"""
    db_type: DatabaseType
    host: str
    port: int
    database: str
    username: str
    password: str
    connection_timeout: int = 30
    max_connections: int = 10
    min_connections: int = 1
    idle_timeout: int = 300

@dataclass
class QueryMetrics:
    """查询指标"""
    query_id: str
    query_text: str
    query_type: QueryType
    execution_time: float
    rows_examined: int
    rows_returned: int
    cpu_usage: float
    memory_usage: float
    disk_io: float
    lock_wait_time: float
    timestamp: datetime
    database: str
    user: str
    host: str
    error_message: Optional[str] = None

@dataclass
class IndexRecommendation:
    """索引建议"""
    table_name: str
    column_names: List[str]
    index_type: str
    estimated_improvement: float
    reason: str
    priority: str

@dataclass
class QueryPattern:
    """查询模式"""
    pattern_id: str
    pattern_type: str
    query_template: str
    frequency: int
    avg_execution_time: float
    similarity_threshold: float
    queries: List[QueryMetrics] = field(default_factory=list)

@dataclass
class PerformanceAlert:
    """性能告警"""
    alert_id: str
    alert_type: str
    severity: str
    message: str
    query_id: str
    threshold: float
    actual_value: float
    timestamp: datetime
    resolved: bool = False

class DatabaseConnector:
    """数据库连接器"""
    
    def __init__(self, config: DatabaseConnection):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.connection_pool = []
        self.lock = threading.Lock()
    
    def get_connection(self):
        """获取数据库连接"""
        with self.lock:
            if self.connection_pool:
                return self.connection_pool.pop()
            return self._create_connection()
    
    def return_connection(self, connection):
        """归还数据库连接"""
        with self.lock:
            if len(self.connection_pool) < self.config.max_connections:
                self.connection_pool.append(connection)
            else:
                self._close_connection(connection)
    
    def _create_connection(self):
        """创建新连接"""
        try:
            if self.config.db_type == DatabaseType.MYSQL:
                import pymysql
                return pymysql.connect(
                    host=self.config.host,
                    port=self.config.port,
                    database=self.config.database,
                    user=self.config.username,
                    password=self.config.password,
                    connect_timeout=self.config.connection_timeout
                )
            elif self.config.db_type == DatabaseType.POSTGRESQL:
                return psycopg2.connect(
                    host=self.config.host,
                    port=self.config.port,
                    database=self.config.database,
                    user=self.config.username,
                    password=self.config.password,
                    connect_timeout=self.config.connection_timeout
                )
            elif self.config.db_type == DatabaseType.SQLITE:
                return sqlite3.connect(self.config.database)
            elif self.config.db_type == DatabaseType.MONGODB:
                return pymongo.MongoClient(
                    host=self.config.host,
                    port=self.config.port,
                    connectTimeoutMS=self.config.connection_timeout * 1000
                )[self.config.database]
            elif self.config.db_type == DatabaseType.REDIS:
                return redis.Redis(
                    host=self.config.host,
                    port=self.config.port,
                    password=self.config.password,
                    socket_timeout=self.config.connection_timeout
                )
            else:
                raise ValueError(f"不支持的数据库类型: {self.config.db_type}")
        except Exception as e:
            self.logger.error(f"创建数据库连接失败: {e}")
            raise
    
    def _close_connection(self, connection):
        """关闭连接"""
        try:
            if hasattr(connection, 'close'):
                connection.close()
        except Exception as e:
            self.logger.error(f"关闭数据库连接失败: {e}")
    
    def execute_query(self, query: str, params: Optional[List] = None) -> List[Dict]:
        """执行查询"""
        connection = None
        try:
            connection = self.get_connection()
            cursor = connection.cursor()
            
            if params:
                cursor.execute(query, params)
            else:
                cursor.execute(query)
            
            if self.config.db_type in [DatabaseType.MYSQL, DatabaseType.POSTGRESQL]:
                columns = [desc[0] for desc in cursor.description]
                results = [dict(zip(columns, row)) for row in cursor.fetchall()]
            elif self.config.db_type == DatabaseType.SQLITE:
                columns = [desc[0] for desc in cursor.description]
                results = [dict(zip(columns, row)) for row in cursor.fetchall()]
            else:
                results = []
            
            return results
        except Exception as e:
            self.logger.error(f"执行查询失败: {e}")
            raise
        finally:
            if connection:
                self.return_connection(connection)

class QueryCapture:
    """查询捕获器"""
    
    def __init__(self, db_connector: DatabaseConnector):
        self.db_connector = db_connector
        self.logger = logging.getLogger(__name__)
        self.capture_queue = queue.Queue()
        self.running = False
        self.capture_thread = None
    
    def start_capture(self):
        """开始捕获查询"""
        self.running = True
        self.capture_thread = threading.Thread(target=self._capture_worker)
        self.capture_thread.start()
        self.logger.info("查询捕获已启动")
    
    def stop_capture(self):
        """停止捕获查询"""
        self.running = False
        if self.capture_thread:
            self.capture_thread.join()
        self.logger.info("查询捕获已停止")
    
    def _capture_worker(self):
        """捕获工作线程"""
        while self.running:
            try:
                queries = self._capture_queries()
                for query in queries:
                    self.capture_queue.put(query)
                time.sleep(1)
            except Exception as e:
                self.logger.error(f"捕获查询失败: {e}")
    
    def _capture_queries(self) -> List[QueryMetrics]:
        """捕获查询"""
        queries = []
        
        if self.db_connector.config.db_type == DatabaseType.MYSQL:
            queries = self._capture_mysql_queries()
        elif self.db_connector.config.db_type == DatabaseType.POSTGRESQL:
            queries = self._capture_postgresql_queries()
        elif self.db_connector.config.db_type == DatabaseType.MONGODB:
            queries = self._capture_mongodb_queries()
        
        return queries
    
    def _capture_mysql_queries(self) -> List[QueryMetrics]:
        """捕获MySQL查询"""
        queries = []
        
        try:
            # 获取慢查询
            slow_query_sql = """
            SELECT 
                query_time,
                lock_time,
                rows_sent,
                rows_examined,
                sql_text,
                db,
                user,
                host
            FROM mysql.slow_log 
            WHERE start_time >= DATE_SUB(NOW(), INTERVAL 1 MINUTE)
            """
            
            results = self.db_connector.execute_query(slow_query_sql)
            
            for result in results:
                query_metrics = QueryMetrics(
                    query_id=str(uuid.uuid4()),
                    query_text=result['sql_text'],
                    query_type=self._detect_query_type(result['sql_text']),
                    execution_time=float(result['query_time']),
                    rows_examined=int(result['rows_examined']),
                    rows_returned=int(result['rows_sent']),
                    cpu_usage=0.0,  # 需要额外计算
                    memory_usage=0.0,  # 需要额外计算
                    disk_io=0.0,  # 需要额外计算
                    lock_wait_time=float(result['lock_time']),
                    timestamp=datetime.now(),
                    database=result['db'],
                    user=result['user'],
                    host=result['host']
                )
                queries.append(query_metrics)
        
        except Exception as e:
            self.logger.error(f"捕获MySQL查询失败: {e}")
        
        return queries
    
    def _capture_postgresql_queries(self) -> List[QueryMetrics]:
        """捕获PostgreSQL查询"""
        queries = []
        
        try:
            # 获取活动查询
            active_query_sql = """
            SELECT 
                query,
                datname,
                usename,
                client_addr,
                state,
                query_start,
                state_change
            FROM pg_stat_activity 
            WHERE state = 'active'
            AND query_start >= NOW() - INTERVAL '1 minute'
            """
            
            results = self.db_connector.execute_query(active_query_sql)
            
            for result in results:
                query_metrics = QueryMetrics(
                    query_id=str(uuid.uuid4()),
                    query_text=result['query'],
                    query_type=self._detect_query_type(result['query']),
                    execution_time=0.0,  # 需要计算
                    rows_examined=0,  # 需要额外获取
                    rows_returned=0,  # 需要额外获取
                    cpu_usage=0.0,
                    memory_usage=0.0,
                    disk_io=0.0,
                    lock_wait_time=0.0,
                    timestamp=datetime.now(),
                    database=result['datname'],
                    user=result['usename'],
                    host=result['client_addr']
                )
                queries.append(query_metrics)
        
        except Exception as e:
            self.logger.error(f"捕获PostgreSQL查询失败: {e}")
        
        return queries
    
    def _capture_mongodb_queries(self) -> List[QueryMetrics]:
        """捕获MongoDB查询"""
        queries = []
        
        try:
            # 获取慢查询
            db = self.db_connector.get_connection()
            slow_queries = db.system.profile.find(
                {"millis": {"$gt": 100}}
            ).sort("ts", -1).limit(100)
            
            for query in slow_queries:
                query_metrics = QueryMetrics(
                    query_id=str(uuid.uuid4()),
                    query_text=str(query.get('command', {})),
                    query_type=QueryType.UNKNOWN,
                    execution_time=float(query.get('millis', 0)) / 1000,
                    rows_examined=int(query.get('nreturned', 0)),
                    rows_returned=int(query.get('nreturned', 0)),
                    cpu_usage=0.0,
                    memory_usage=0.0,
                    disk_io=0.0,
                    lock_wait_time=0.0,
                    timestamp=query.get('ts', datetime.now()),
                    database=query.get('ns', '').split('.')[0],
                    user="",
                    host=""
                )
                queries.append(query_metrics)
        
        except Exception as e:
            self.logger.error(f"捕获MongoDB查询失败: {e}")
        
        return queries
    
    def _detect_query_type(self, query_text: str) -> QueryType:
        """检测查询类型"""
        query_upper = query_text.upper().strip()
        
        if query_upper.startswith('SELECT'):
            return QueryType.SELECT
        elif query_upper.startswith('INSERT'):
            return QueryType.INSERT
        elif query_upper.startswith('UPDATE'):
            return QueryType.UPDATE
        elif query_upper.startswith('DELETE'):
            return QueryType.DELETE
        elif query_upper.startswith('CREATE'):
            return QueryType.CREATE
        elif query_upper.startswith('DROP'):
            return QueryType.DROP
        elif query_upper.startswith('ALTER'):
            return QueryType.ALTER
        elif 'INDEX' in query_upper:
            return QueryType.INDEX
        else:
            return QueryType.UNKNOWN

class PerformanceAnalyzer:
    """性能分析器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
    
    def analyze_performance(self, queries: List[QueryMetrics]) -> Dict[str, Any]:
        """分析性能"""
        if not queries:
            return {}
        
        analysis = {
            'execution_time_stats': self._analyze_execution_time(queries),
            'resource_usage_stats': self._analyze_resource_usage(queries),
            'query_frequency': self._analyze_query_frequency(queries),
            'slow_queries': self._identify_slow_queries(queries),
            'resource_intensive_queries': self._identify_resource_intensive_queries(queries)
        }
        
        return analysis
    
    def _analyze_execution_time(self, queries: List[QueryMetrics]) -> Dict[str, float]:
        """分析执行时间"""
        execution_times = [q.execution_time for q in queries]
        
        return {
            'mean': statistics.mean(execution_times),
            'median': statistics.median(execution_times),
            'min': min(execution_times),
            'max': max(execution_times),
            'std': statistics.stdev(execution_times) if len(execution_times) > 1 else 0,
            'p95': np.percentile(execution_times, 95),
            'p99': np.percentile(execution_times, 99)
        }
    
    def _analyze_resource_usage(self, queries: List[QueryMetrics]) -> Dict[str, Dict[str, float]]:
        """分析资源使用"""
        cpu_usage = [q.cpu_usage for q in queries if q.cpu_usage > 0]
        memory_usage = [q.memory_usage for q in queries if q.memory_usage > 0]
        disk_io = [q.disk_io for q in queries if q.disk_io > 0]
        
        stats = {}
        
        if cpu_usage:
            stats['cpu'] = {
                'mean': statistics.mean(cpu_usage),
                'max': max(cpu_usage),
                'p95': np.percentile(cpu_usage, 95)
            }
        
        if memory_usage:
            stats['memory'] = {
                'mean': statistics.mean(memory_usage),
                'max': max(memory_usage),
                'p95': np.percentile(memory_usage, 95)
            }
        
        if disk_io:
            stats['disk_io'] = {
                'mean': statistics.mean(disk_io),
                'max': max(disk_io),
                'p95': np.percentile(disk_io, 95)
            }
        
        return stats
    
    def _analyze_query_frequency(self, queries: List[QueryMetrics]) -> Dict[str, int]:
        """分析查询频率"""
        query_templates = {}
        
        for query in queries:
            template = self._normalize_query(query.query_text)
            query_templates[template] = query_templates.get(template, 0) + 1
        
        return dict(sorted(query_templates.items(), key=lambda x: x[1], reverse=True))
    
    def _identify_slow_queries(self, queries: List[QueryMetrics], threshold: float = 1.0) -> List[QueryMetrics]:
        """识别慢查询"""
        return [q for q in queries if q.execution_time > threshold]
    
    def _identify_resource_intensive_queries(self, queries: List[QueryMetrics]) -> List[QueryMetrics]:
        """识别资源密集型查询"""
        return [q for q in queries if q.cpu_usage > 80 or q.memory_usage > 80]
    
    def _normalize_query(self, query: str) -> str:
        """标准化查询"""
        # 移除注释
        query = re.sub(r'--.*', '', query)
        query = re.sub(r'/\*.*?\*/', '', query, flags=re.DOTALL)
        
        # 标准化空白字符
        query = re.sub(r'\s+', ' ', query).strip()
        
        # 替换字面量
        query = re.sub(r'\b\d+\b', '?', query)
        query = re.sub(r"'[^']*'", '?', query)
        query = re.sub(r'"[^"]*"', '?', query)
        
        return query

class QueryOptimizer:
    """查询优化器"""
    
    def __init__(self, db_connector: DatabaseConnector):
        self.db_connector = db_connector
        self.logger = logging.getLogger(__name__)
    
    def analyze_indexes(self, database: str, table: str) -> List[IndexRecommendation]:
        """分析索引"""
        recommendations = []
        
        try:
            if self.db_connector.config.db_type == DatabaseType.MYSQL:
                recommendations = self._analyze_mysql_indexes(database, table)
            elif self.db_connector.config.db_type == DatabaseType.POSTGRESQL:
                recommendations = self._analyze_postgresql_indexes(database, table)
        
        except Exception as e:
            self.logger.error(f"分析索引失败: {e}")
        
        return recommendations
    
    def _analyze_mysql_indexes(self, database: str, table: str) -> List[IndexRecommendation]:
        """分析MySQL索引"""
        recommendations = []
        
        try:
            # 获取表统计信息
            table_stats_sql = f"""
            SELECT 
                table_name,
                table_rows,
                avg_row_length,
                data_length,
                index_length
            FROM information_schema.tables 
            WHERE table_schema = '{database}' AND table_name = '{table}'
            """
            
            table_stats = self.db_connector.execute_query(table_stats_sql)
            
            if not table_stats:
                return recommendations
            
            stats = table_stats[0]
            row_count = stats['table_rows']
            
            # 获取索引信息
            index_stats_sql = f"""
            SELECT 
                index_name,
                column_name,
                cardinality
            FROM information_schema.statistics 
            WHERE table_schema = '{database}' AND table_name = '{table}'
            ORDER BY index_name, seq_in_index
            """
            
            index_stats = self.db_connector.execute_query(index_stats_sql)
            
            # 分析索引使用情况
            index_usage_sql = f"""
            SELECT 
                table_name,
                index_name,
                count_read,
                count_f
