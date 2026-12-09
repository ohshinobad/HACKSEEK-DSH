---
disable-model-invocation: true
name: hs-ai-skills-database-connection-pooling-reference
description: "数据库连接池参考文档｜# 数据库连接池参考文档"
metadata:
  tags: "数据库连接池参考文档,ai-skills,database,connection-pooling,reference,md"
  category: "ai-skills"
---

# 数据库连接池参考文档

## 数据库连接池概述

### 什么是数据库连接池
数据库连接池是一种数据库连接管理技术，通过预先创建并维护一组数据库连接，提供给应用程序复用，从而提高数据库访问性能和资源利用率。连接池管理连接的创建、分配、回收和销毁，避免频繁创建和销毁连接的开销，同时控制并发连接数，防止数据库过载。连接池是现代应用程序数据库访问层的核心组件，对系统性能和稳定性至关重要。

### 主要功能
- **连接复用**: 复用已建立的数据库连接，减少连接创建和销毁的开销
- **并发控制**: 控制同时活跃的连接数，防止数据库过载
- **自动管理**: 自动处理连接的创建、验证、回收和销毁
- **故障恢复**: 自动检测和处理连接故障，提供连接恢复机制
- **性能监控**: 监控连接池状态和性能指标，提供优化建议
- **负载均衡**: 支持多数据库服务器的负载均衡和故障转移

## 数据库连接池核心

### 连接池引擎
```python
# database_connection_pooling.py
import json
import yaml
import os
import time
import uuid
import logging
import threading
import queue
import hashlib
import socket
import ssl
from typing import Dict, List, Any, Optional, Union, Callable, Type
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime, timedelta
from collections import defaultdict, Counter, deque
from concurrent.futures import ThreadPoolExecutor
import statistics
import math
import weakref
import gc
import mysql.connector
import psycopg2
import pymongo
import redis
from contextlib import contextmanager

class PoolType(Enum):
    """连接池类型枚举"""
    GENERIC = "generic"
    MYSQL = "mysql"
    POSTGRESQL = "postgresql"
    MONGODB = "mongodb"
    REDIS = "redis"
    CUSTOM = "custom"

class DatabaseType(Enum):
    """数据库类型枚举"""
    MYSQL = "mysql"
    POSTGRESQL = "postgresql"
    MONGODB = "mongodb"
    REDIS = "redis"
    CUSTOM = "custom"

class ConnectionState(Enum):
    """连接状态枚举"""
    IDLE = "idle"
    ACTIVE = "active"
    CHECKED_OUT = "checked_out"
    INVALID = "invalid"
    DESTROYED = "destroyed"

@dataclass
class DatabaseConfig:
    """数据库配置"""
    config_id: str
    name: str
    type: DatabaseType
    host: str
    port: int
    username: str
    password: str
    database: str
    charset: str = "utf8mb4"
    timezone: str = "UTC"
    ssl_config: Dict[str, Any] = field(default_factory=dict)
    connection_params: Dict[str, Any] = field(default_factory=dict)
    timeout: int = 30
    auto_reconnect: bool = True
    reconnect_attempts: int = 3
    reconnect_delay: float = 1.0

@dataclass
class PoolConfig:
    """连接池配置"""
    pool_id: str
    name: str
    description: str
    database_config: DatabaseConfig
    min_connections: int = 5
    max_connections: int = 20
    initial_connections: int = 5
    connection_timeout: float = 30.0
    idle_timeout: float = 300.0
    max_lifetime: float = 3600.0
    validation_query: str = "SELECT 1"
    validation_interval: float = 30.0
    auto_extend: bool = True
    extend_factor: float = 1.5
    extend_max: int = 50
    shrink_idle: bool = True
    shrink_threshold: float = 0.8
    shrink_interval: float = 60.0
    created_at: datetime = field(default_factory=datetime.now)
    updated_at: datetime = field(default_factory=datetime.now)

@dataclass
class ConnectionWrapper:
    """连接包装器"""
    connection_id: str
    raw_connection: Any
    state: ConnectionState
    created_at: datetime
    last_used_at: datetime
    last_validated_at: datetime
    usage_count: int = 0
    error_count: int = 0
    is_valid: bool = True
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class PoolStatistics:
    """连接池统计"""
    pool_id: str
    timestamp: datetime
    total_connections: int
    active_connections: int
    idle_connections: int
    invalid_connections: int
    connections_created: int
    connections_destroyed: int
    checkout_count: int
    checkout_failures: int
    average_checkout_time: float
    average_connection_age: float
    peak_connections: int

class DatabaseConnection:
    """数据库连接"""
    
    def __init__(self, config: DatabaseConfig):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.raw_connection = None
        self.last_activity = datetime.now()
    
    def connect(self):
        """建立连接"""
        try:
            if self.config.type == DatabaseType.MYSQL:
                self._connect_mysql()
            elif self.config.type == DatabaseType.POSTGRESQL:
                self._connect_postgresql()
            elif self.config.type == DatabaseType.MONGODB:
                self._connect_mongodb()
            elif self.config.type == DatabaseType.REDIS:
                self._connect_redis()
            else:
                raise ValueError(f"不支持的数据库类型: {self.config.type}")
            
            self.last_activity = datetime.now()
            self.logger.debug(f"数据库连接成功: {self.config.name}")
        
        except Exception as e:
            self.logger.error(f"数据库连接失败: {e}")
            raise
    
    def _connect_mysql(self):
        """连接MySQL"""
        connection_params = {
            'host': self.config.host,
            'port': self.config.port,
            'user': self.config.username,
            'password': self.config.password,
            'database': self.config.database,
            'charset': self.config.charset,
            'connect_timeout': self.config.timeout,
            'autocommit': True,
            **self.config.connection_params
        }
        
        if self.config.ssl_config:
            connection_params.update(self.config.ssl_config)
        
        self.raw_connection = mysql.connector.connect(**connection_params)
    
    def _connect_postgresql(self):
        """连接PostgreSQL"""
        connection_params = {
            'host': self.config.host,
            'port': self.config.port,
            'user': self.config.username,
            'password': self.config.password,
            'database': self.config.database,
            'connect_timeout': self.config.timeout,
            **self.config.connection_params
        }
        
        if self.config.ssl_config:
            connection_params.update(self.config.ssl_config)
        
        self.raw_connection = psycopg2.connect(**connection_params)
    
    def _connect_mongodb(self):
        """连接MongoDB"""
        connection_params = {
            'host': self.config.host,
            'port': self.config.port,
            'username': self.config.username,
            'password': self.config.password,
            **self.config.connection_params
        }
        
        if self.config.ssl_config:
            connection_params.update(self.config.ssl_config)
        
        client = pymongo.MongoClient(**connection_params)
        self.raw_connection = client[self.config.database]
    
    def _connect_redis(self):
        """连接Redis"""
        connection_params = {
            'host': self.config.host,
            'port': self.config.port,
            'password': self.config.password,
            'decode_responses': True,
            **self.config.connection_params
        }
        
        if self.config.ssl_config:
            connection_params.update(self.config.ssl_config)
        
        self.raw_connection = redis.Redis(**connection_params)
    
    def disconnect(self):
        """断开连接"""
        try:
            if self.raw_connection:
                if self.config.type == DatabaseType.MYSQL:
                    self.raw_connection.close()
                elif self.config.type == DatabaseType.POSTGRESQL:
                    self.raw_connection.close()
                elif self.config.type == DatabaseType.MONGODB:
                    self.raw_connection.client.close()
                elif self.config.type == DatabaseType.REDIS:
                    self.raw_connection.close()
                
                self.raw_connection = None
                self.logger.debug(f"数据库连接断开: {self.config.name}")
        
        except Exception as e:
            self.logger.error(f"数据库连接断开失败: {e}")
    
    def is_valid(self) -> bool:
        """检查连接是否有效"""
        try:
            if not self.raw_connection:
                return False
            
            if self.config.type == DatabaseType.MYSQL:
                cursor = self.raw_connection.cursor()
                cursor.execute("SELECT 1")
                cursor.close()
            elif self.config.type == DatabaseType.POSTGRESQL:
                cursor = self.raw_connection.cursor()
                cursor.execute("SELECT 1")
                cursor.close()
            elif self.config.type == DatabaseType.MONGODB:
                self.raw_connection.command('ping')
            elif self.config.type == DatabaseType.REDIS:
                self.raw_connection.ping()
            
            self.last_activity = datetime.now()
            return True
        
        except Exception as e:
            self.logger.debug(f"连接验证失败: {e}")
            return False
    
    def execute_query(self, query: str, params: Any = None) -> Any:
        """执行查询"""
        try:
            if not self.raw_connection:
                self.connect()
            
            self.last_activity = datetime.now()
            
            if self.config.type in [DatabaseType.MYSQL, DatabaseType.POSTGRESQL]:
                cursor = self.raw_connection.cursor()
                cursor.execute(query, params)
                
                if query.strip().upper().startswith('SELECT'):
                    result = cursor.fetchall()
                else:
                    result = cursor.rowcount
                
                cursor.close()
                return result
            
            elif self.config.type == DatabaseType.MONGODB:
                return self.raw_connection.command(query)
            
            elif self.config.type == DatabaseType.REDIS:
                return self.raw_connection.execute_command(query)
        
        except Exception as e:
            self.logger.error(f"查询执行失败: {e}")
            raise

class ConnectionPool:
    """连接池"""
    
    def __init__(self, config: PoolConfig):
        self.config = config
        self.logger = logging.getLogger(__name__)
        
        # 连接管理
        self.connections = deque()
        self.active_connections = set()
        self.lock = threading.RLock()
        
        # 统计信息
        self.statistics = {
            'total_created': 0,
            'total_destroyed': 0,
            'checkout_count': 0,
            'checkout_failures': 0,
            'checkout_times': deque(maxlen=1000),
            'peak_connections': 0
        }
        
        # 后台任务
        self.running = False
        self.maintenance_thread = None
        self.validation_thread = None
        
        # 初始化连接池
        self._initialize_pool()
    
    def _initialize_pool(self):
        """初始化连接池"""
        try:
            # 创建初始连接
            for _ in range(self.config.initial_connections):
                self._create_connection()
            
            # 启动后台任务
            self.start_maintenance()
            
            self.logger.info(f"连接池初始化完成: {self.config.name}")
        
        except Exception as e:
            self.logger.error(f"连接池初始化失败: {e}")
            raise
    
    def start_maintenance(self):
        """启动维护任务"""
        if not self.running:
            self.running = True
            
            # 启动连接维护线程
            self.maintenance_thread = threading.Thread(
                target=self._maintenance_worker,
                daemon=True
            )
            self.maintenance_thread.start()
            
            # 启动连接验证线程
            self.validation_thread = threading.Thread(
                target=self._validation_worker,
                daemon=True
            )
            self.validation_thread.start()
            
            self.logger.info("连接池维护任务启动")
    
    def stop_maintenance(self):
        """停止维护任务"""
        self.running = False
        
        if self.maintenance_thread:
            self.maintenance_thread.join()
        
        if self.validation_thread:
            self.validation_thread.join()
        
        self.logger.info("连接池维护任务停止")
    
    @contextmanager
    def get_connection(self, timeout: float = None):
        """获取连接上下文管理器"""
        connection = None
        try:
            connection = self.checkout_connection(timeout)
            yield connection
        finally:
            if connection:
                self.checkin_connection(connection)
    
    def checkout_connection(self, timeout: float = None) -> DatabaseConnection:
        """检出连接"""
        timeout = timeout or self.config.connection_timeout
        start_time = time.time()
        
        try:
            with self.lock:
                # 尝试获取空闲连接
                while time.time() - start_time < timeout:
                    # 清理无效连接
                    self._cleanup_invalid_connections()
                    
                    # 尝试获取空闲连接
                    if self.connections:
                        connection = self.connections.popleft()
                        if connection.is_valid():
                            connection.state = ConnectionState.ACTIVE
                            self.active_connections.add(connection)
                            self.statistics['checkout_count'] += 1
                            self.statistics['checkout_times'].append(time.time() - start_time)
                            
                            # 更新峰值连接数
                            current_total = len(self.active_connections) + len(self.connections)
                            if current_total > self.statistics['peak_connections']:
                                self.statistics['peak_connections'] = current_total
                            
                            self.logger.debug(f"连接检出成功: {connection.connection_id}")
                            return connection
                        else:
                            # 连接无效，销毁并继续
                            self._destroy_connection(connection)
                    
                    # 如果没有空闲连接，尝试创建新连接
                    if self._can_create_connection():
                        connection = self._create_connection()
                        connection.state = ConnectionState.ACTIVE
                        self.active_connections.add(connection)
                        self.statistics['checkout_count'] += 1
                        self.statistics['checkout_times'].append(time.time() - start_time)
                        
                        # 更新峰值连接数
                        current_total = len(self.active_connections) + len(self.connections)
                        if current_total > self.statistics['peak_connections']:
                            self.statistics['peak_connections'] = current_total
                        
                        self.logger.debug(f"新连接创建并检出: {connection.connection_id}")
                        return connection
                    
                    # 等待连接释放
                    time.sleep(0.1)
                
                # 超时
                self.statistics['checkout_failures'] += 1
                raise TimeoutError(f"获取连接超时: {timeout}秒")
        
        except Exception as e:
            self.logger.error(f"连接检出失败: {e}")
            raise
    
    def checkin_connection(self, connection: DatabaseConnection):
        """检入连接"""
        try:
            with self.lock:
                if connection in self.active_connections:
                    self.active_connections.remove(connection)
                    
                    if connection.is_valid():
                        connection.state = ConnectionState.IDLE
                        connection.last_used_at = datetime.now()
                        self.connections.append(connection)
                        self.logger.debug(f"连接检入成功: {connection.connection_id}")
                    else:
                        # 连接无效，销毁
                        self._destroy_connection(connection)
                        self.logger.debug(f"无效连接销毁: {connection.connection_id}")
                else:
                    self.logger.warning(f"连接不在活跃列表中: {connection.connection_id}")
        
        except Exception as e:
            self.logger.error(f"连接检入失败: {e}")
    
    def _can_create_connection(self) -> bool:
        """检查是否可以创建新连接"""
        total_connections = len(self.active_connections) + len(self.connections)
        return total_connections < self.config.max_connections
    
    def _create_connection(self) -> DatabaseConnection:
        """创建新连接"""
        try:
            db_connection = DatabaseConnection(self.config.database_config)
            db_connection.connect()
            
            wrapper = ConnectionWrapper(
                connection_id=str(uuid.uuid4()),
                raw_connection=db_connection,
                state=ConnectionState.IDLE,
                created_at=datetime.now(),
                last_used_at=datetime.now(),
                last_validated_at=datetime.now()
            )
            
            self.statistics['total_created'] += 1
            self.logger.debug(f"新连接创建: {wrapper.connection_id}")
            
            return wrapper
        
        except Exception as e:
            self.logger.error(f"连接创建失败: {e}")
            raise
    
    def _destroy_connection(self, connection: ConnectionWrapper):
        """销毁连接"""
        try:
            if connection.raw_connection:
                connection.raw_connection.disconnect()
            
            connection.state = ConnectionState.DESTROYED
            self.statistics['total_destroyed'] += 1
            self.logger.debug(f"连接销毁: {connection.connection_id}")
        
        except Exception as e:
            self.logger.error(f"连接销毁失败: {e}")
    
    def _cleanup_invalid_connections(self):
        """清理无效连接"""
        invalid_connections = []
        
        for connection in list(self.connections):
            if not connection.is_valid():
                invalid_connections.append(connection)
        
        for connection in invalid_connections:
            self.connections.remove(connection)
            self._destroy_connection(connection)
        
        if invalid_connections:
            self.logger.debug(f"清理了 {len(invalid_connections)} 个无效连接")
    
    def _maintenance_worker(self):
        """维护工作线程"""
        while self.running:
            try:
                self._perform_maintenance()
                time.sleep(self.config.shrink_interval)
            
            except Exception as e:
                self.logger.error(f"维护工作错误: {e}")
                time.sleep(10)
    
    def _perform_maintenance(self):
        """执行维护任务"""
        with self.lock:
            # 清理过期连接
            self._cleanup_expired_connections()
            
            # 自动收缩连接池
            if self.config.shrink_idle:
                self._shrink_pool()
            
            # 自动扩展连接池
            if self.config.auto_extend:
                self._extend_pool()
    
    def _cleanup_expired_connections(self):
        """清理过期连接"""
        current_time = datetime.now()
        expired_connections = []
        
        for connection in list(self.connections):
            # 检查连接是否超过最大生命周期
            if (current_time - connection.created_at).total_seconds() > self.config.max_lifetime:
                expired_connections.append(connection)
            # 检查连接是否空闲超时
            elif (current_time - connection.last_used_at).total_seconds() > self.config.idle_timeout:
                expired_connections.append(connection)
        
        for connection in expired_connections:
            if connection in self.connections:
                self.connections.remove(connection)
                self._destroy_connection(connection)
        
        if expired_connections:
            self.logger.debug(f"清理了 {len(expired_connections)} 个过期连接")
    
    def _shrink_pool(self):
        """收缩连接池"""
        total_connections = len(self.active_connections) + len(self.connections)
        idle_connections = len(self.connections)
        
        # 如果空闲连接数超过阈值，收缩连接池
        if (idle_connections > self.config.min_connections and 
            idle_connections / total_connections > self.config.shrink_threshold):
            
            # 计算要销毁的连接数
            target_idle = max(self.config.min_connections, 
                         
