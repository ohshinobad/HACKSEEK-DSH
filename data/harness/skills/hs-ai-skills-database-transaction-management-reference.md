---
disable-model-invocation: true
name: hs-ai-skills-database-transaction-management-reference
description: "数据库事务管理参考文档｜# 数据库事务管理参考文档"
metadata:
  tags: "数据库事务管理参考文档,ai-skills,database,transaction-management,reference,md"
  category: "ai-skills"
---

# 数据库事务管理参考文档

## 事务管理概述

### 什么是事务管理
事务管理是数据库系统中确保数据一致性和完整性的核心机制。事务是一组原子性的操作序列，这些操作要么全部成功执行，要么全部失败回滚。事务管理器负责协调和控制事务的执行，包括事务的开始、提交、回滚等操作。在分布式系统中，事务管理还需要处理跨多个资源管理器的协调问题，确保分布式事务的ACID特性。

### 主要功能
- **事务生命周期管理**: 管理事务的开始、提交、回滚等生命周期
- **隔离级别控制**: 提供不同的事务隔离级别，控制并发事务之间的可见性
- **分布式事务协调**: 支持分布式事务的协调和管理
- **事务监控和日志**: 提供事务执行的监控、日志记录和分析功能
- **异常处理和回滚**: 处理事务执行过程中的异常，确保数据一致性
- **性能优化**: 优化事务执行性能，减少锁等待和死锁

## 事务管理核心

### 事务管理器
```python
# transaction_manager.py
import json
import yaml
import os
import time
import uuid
import logging
import threading
import queue
import hashlib
import datetime
import re
import pandas as pd
import numpy as np
from typing import Dict, List, Any, Optional, Union, Callable, Type, Tuple
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime, timedelta
from collections import defaultdict, Counter, deque
from concurrent.futures import ThreadPoolExecutor, as_completed
import statistics
import math
import mysql.connector
import psycopg2
import cx_Oracle
import pyodbc
from contextlib import contextmanager
import subprocess
import tempfile
import csv
import xml.etree.ElementTree as ET

class TransactionIsolationLevel(Enum):
    """事务隔离级别枚举"""
    READ_UNCOMMITTED = "READ_UNCOMMITTED"
    READ_COMMITTED = "READ_COMMITTED"
    REPEATABLE_READ = "REPEATABLE_READ"
    SERIALIZABLE = "SERIALIZABLE"

class PropagationBehavior(Enum):
    """事务传播行为枚举"""
    REQUIRED = "REQUIRED"
    REQUIRES_NEW = "REQUIRES_NEW"
    MANDATORY = "MANDATORY"
    SUPPORTS = "SUPPORTS"
    NOT_SUPPORTED = "NOT_SUPPORTED"
    NEVER = "NEVER"
    NESTED = "NESTED"

class TransactionStatus(Enum):
    """事务状态枚举"""
    ACTIVE = "ACTIVE"
    COMMITTED = "COMMITTED"
    ROLLED_BACK = "ROLLED_BACK"
    FAILED = "FAILED"
    UNKNOWN = "UNKNOWN"

class DatabaseType(Enum):
    """数据库类型枚举"""
    MYSQL = "mysql"
    POSTGRESQL = "postgresql"
    ORACLE = "oracle"
    SQLSERVER = "sqlserver"
    SQLITE = "sqlite"

@dataclass
class TransactionDefinition:
    """事务定义"""
    transaction_id: str
    name: str
    isolation_level: TransactionIsolationLevel
    propagation_behavior: PropagationBehavior
    timeout: int = 30
    read_only: bool = False
    rollback_for: List[Type[Exception]] = field(default_factory=list)
    no_rollback_for: List[Type[Exception]] = field(default_factory=list)

@dataclass
class TransactionContext:
    """事务上下文"""
    transaction_id: str
    status: TransactionStatus
    start_time: datetime
    end_time: Optional[datetime] = None
    connection: Any = None
    savepoints: List[str] = field(default_factory=list)
    parent_transaction: Optional[str] = None
    child_transactions: List[str] = field(default_factory=list)

@dataclass
class TransactionLog:
    """事务日志"""
    log_id: str
    transaction_id: str
    operation: str
    timestamp: datetime
    details: Dict[str, Any]
    status: str
    error_message: Optional[str] = None

class DatabaseConnector:
    """数据库连接器"""
    
    def __init__(self, config: Dict[str, Any]):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.connection = None
        self.database_type = DatabaseType(config.get('type', 'mysql'))
    
    def connect(self):
        """连接数据库"""
        try:
            if self.database_type == DatabaseType.MYSQL:
                self._connect_mysql()
            elif self.database_type == DatabaseType.POSTGRESQL:
                self._connect_postgresql()
            elif self.database_type == DatabaseType.ORACLE:
                self._connect_oracle()
            elif self.database_type == DatabaseType.SQLSERVER:
                self._connect_sqlserver()
            else:
                raise ValueError(f"不支持的数据库类型: {self.database_type}")
            
            self.logger.info(f"数据库连接成功")
        
        except Exception as e:
            self.logger.error(f"数据库连接失败: {e}")
            raise
    
    def _connect_mysql(self):
        """连接MySQL"""
        self.connection = mysql.connector.connect(
            host=self.config.get('host'),
            port=self.config.get('port', 3306),
            user=self.config.get('username'),
            password=self.config.get('password'),
            database=self.config.get('database'),
            charset=self.config.get('charset', 'utf8mb4'),
            connect_timeout=self.config.get('timeout', 30)
        )
    
    def _connect_postgresql(self):
        """连接PostgreSQL"""
        self.connection = psycopg2.connect(
            host=self.config.get('host'),
            port=self.config.get('port', 5432),
            user=self.config.get('username'),
            password=self.config.get('password'),
            database=self.config.get('database'),
            connect_timeout=self.config.get('timeout', 30)
        )
    
    def _connect_oracle(self):
        """连接Oracle"""
        dsn = cx_Oracle.makedsn(
            self.config.get('host'), 
            self.config.get('port', 1521), 
            self.config.get('database')
        )
        self.connection = cx_Oracle.connect(
            user=self.config.get('username'),
            password=self.config.get('password'),
            dsn=dsn
        )
    
    def _connect_sqlserver(self):
        """连接SQL Server"""
        connection_string = f"DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={self.config.get('host')},{self.config.get('port', 1433)};DATABASE={self.config.get('database')};UID={self.config.get('username')};PWD={self.config.get('password')}"
        self.connection = pyodbc.connect(connection_string)
    
    def disconnect(self):
        """断开连接"""
        if self.connection:
            self.connection.close()
            self.connection = None
    
    def begin_transaction(self, isolation_level: TransactionIsolationLevel):
        """开始事务"""
        try:
            if self.database_type == DatabaseType.MYSQL:
                self._mysql_begin_transaction(isolation_level)
            elif self.database_type == DatabaseType.POSTGRESQL:
                self._postgresql_begin_transaction(isolation_level)
            elif self.database_type == DatabaseType.ORACLE:
                self._oracle_begin_transaction(isolation_level)
            elif self.database_type == DatabaseType.SQLSERVER:
                self._sqlserver_begin_transaction(isolation_level)
            
            self.logger.info(f"事务开始，隔离级别: {isolation_level.value}")
        
        except Exception as e:
            self.logger.error(f"开始事务失败: {e}")
            raise
    
    def _mysql_begin_transaction(self, isolation_level: TransactionIsolationLevel):
        """MySQL开始事务"""
        isolation_mapping = {
            TransactionIsolationLevel.READ_UNCOMMITTED: "READ UNCOMMITTED",
            TransactionIsolationLevel.READ_COMMITTED: "READ COMMITTED",
            TransactionIsolationLevel.REPEATABLE_READ: "REPEATABLE READ",
            TransactionIsolationLevel.SERIALIZABLE: "SERIALIZABLE"
        }
        
        cursor = self.connection.cursor()
        cursor.execute(f"SET TRANSACTION ISOLATION LEVEL {isolation_mapping[isolation_level]}")
        cursor.execute("START TRANSACTION")
        cursor.close()
    
    def _postgresql_begin_transaction(self, isolation_level: TransactionIsolationLevel):
        """PostgreSQL开始事务"""
        isolation_mapping = {
            TransactionIsolationLevel.READ_UNCOMMITTED: "READ UNCOMMITTED",
            TransactionIsolationLevel.READ_COMMITTED: "READ COMMITTED",
            TransactionIsolationLevel.REPEATABLE_READ: "REPEATABLE READ",
            TransactionIsolationLevel.SERIALIZABLE: "SERIALIZABLE"
        }
        
        cursor = self.connection.cursor()
        cursor.execute(f"BEGIN TRANSACTION ISOLATION LEVEL {isolation_mapping[isolation_level]}")
        cursor.close()
    
    def _oracle_begin_transaction(self, isolation_level: TransactionIsolationLevel):
        """Oracle开始事务"""
        # Oracle默认使用READ COMMITTED隔离级别
        cursor = self.connection.cursor()
        cursor.execute("SET TRANSACTION")
        cursor.close()
    
    def _sqlserver_begin_transaction(self, isolation_level: TransactionIsolationLevel):
        """SQL Server开始事务"""
        isolation_mapping = {
            TransactionIsolationLevel.READ_UNCOMMITTED: "READ UNCOMMITTED",
            TransactionIsolationLevel.READ_COMMITTED: "READ COMMITTED",
            TransactionIsolationLevel.REPEATABLE_READ: "REPEATABLE READ",
            TransactionIsolationLevel.SERIALIZABLE: "SERIALIZABLE"
        }
        
        cursor = self.connection.cursor()
        cursor.execute(f"SET TRANSACTION ISOLATION LEVEL {isolation_mapping[isolation_level]}")
        cursor.execute("BEGIN TRANSACTION")
        cursor.close()
    
    def commit_transaction(self):
        """提交事务"""
        try:
            self.connection.commit()
            self.logger.info("事务提交成功")
        
        except Exception as e:
            self.logger.error(f"事务提交失败: {e}")
            raise
    
    def rollback_transaction(self):
        """回滚事务"""
        try:
            self.connection.rollback()
            self.logger.info("事务回滚成功")
        
        except Exception as e:
            self.logger.error(f"事务回滚失败: {e}")
            raise
    
    def create_savepoint(self, name: str):
        """创建保存点"""
        try:
            cursor = self.connection.cursor()
            cursor.execute(f"SAVEPOINT {name}")
            cursor.close()
            self.logger.info(f"保存点创建成功: {name}")
        
        except Exception as e:
            self.logger.error(f"创建保存点失败: {e}")
            raise
    
    def rollback_to_savepoint(self, name: str):
        """回滚到保存点"""
        try:
            cursor = self.connection.cursor()
            cursor.execute(f"ROLLBACK TO SAVEPOINT {name}")
            cursor.close()
            self.logger.info(f"回滚到保存点成功: {name}")
        
        except Exception as e:
            self.logger.error(f"回滚到保存点失败: {e}")
            raise
    
    def release_savepoint(self, name: str):
        """释放保存点"""
        try:
            cursor = self.connection.cursor()
            cursor.execute(f"RELEASE SAVEPOINT {name}")
            cursor.close()
            self.logger.info(f"保存点释放成功: {name}")
        
        except Exception as e:
            self.logger.error(f"释放保存点失败: {e}")
            raise

class TransactionManager:
    """事务管理器"""
    
    def __init__(self, database_config: Dict[str, Any]):
        self.database_config = database_config
        self.logger = logging.getLogger(__name__)
        self.connector = DatabaseConnector(database_config)
        self.active_transactions: Dict[str, TransactionContext] = {}
        self.transaction_logs: List[TransactionLog] = []
        self.lock = threading.Lock()
        
    def initialize(self):
        """初始化事务管理器"""
        try:
            self.connector.connect()
            self.logger.info("事务管理器初始化成功")
        
        except Exception as e:
            self.logger.error(f"事务管理器初始化失败: {e}")
            raise
    
    def begin_transaction(self, definition: TransactionDefinition) -> str:
        """开始事务"""
        try:
            with self.lock:
                # 检查是否已有活动事务
                current_transaction = self._get_current_transaction()
                
                # 处理传播行为
                if current_transaction:
                    return self._handle_propagation(current_transaction, definition)
                else:
                    return self._create_new_transaction(definition)
        
        except Exception as e:
            self.logger.error(f"开始事务失败: {e}")
            raise
    
    def _get_current_transaction(self) -> Optional[TransactionContext]:
        """获取当前线程的事务"""
        current_thread = threading.current_thread()
        thread_id = current_thread.ident
        
        for transaction_id, context in self.active_transactions.items():
            if hasattr(context, 'thread_id') and context.thread_id == thread_id:
                return context
        
        return None
    
    def _handle_propagation(self, current_transaction: TransactionContext, 
                           definition: TransactionDefinition) -> str:
        """处理事务传播"""
        if definition.propagation_behavior == PropagationBehavior.REQUIRED:
            # 加入现有事务
            return current_transaction.transaction_id
        
        elif definition.propagation_behavior == PropagationBehavior.REQUIRES_NEW:
            # 创建新事务
            return self._create_new_transaction(definition)
        
        elif definition.propagation_behavior == PropagationBehavior.MANDATORY:
            # 必须在事务中
            return current_transaction.transaction_id
        
        elif definition.propagation_behavior == PropagationBehavior.NESTED:
            # 创建嵌套事务
            return self._create_nested_transaction(current_transaction, definition)
        
        else:
            # 其他传播行为
            return current_transaction.transaction_id
    
    def _create_new_transaction(self, definition: TransactionDefinition) -> str:
        """创建新事务"""
        transaction_id = str(uuid.uuid4())
        
        # 创建事务上下文
        context = TransactionContext(
            transaction_id=transaction_id,
            status=TransactionStatus.ACTIVE,
            start_time=datetime.now(),
            connection=self.connector.connection,
            thread_id=threading.current_thread().ident
        )
        
        # 开始数据库事务
        self.connector.begin_transaction(definition.isolation_level)
        
        # 添加到活动事务
        self.active_transactions[transaction_id] = context
        
        # 记录日志
        self._log_transaction_operation(transaction_id, "BEGIN", {
            'isolation_level': definition.isolation_level.value,
            'propagation_behavior': definition.propagation_behavior.value,
            'timeout': definition.timeout,
            'read_only': definition.read_only
        })
        
        self.logger.info(f"新事务创建成功: {transaction_id}")
        
        return transaction_id
    
    def _create_nested_transaction(self, parent_transaction: TransactionContext, 
                                 definition: TransactionDefinition) -> str:
        """创建嵌套事务"""
        transaction_id = str(uuid.uuid4())
        savepoint_name = f"sp_{transaction_id[:8]}"
        
        # 创建保存点
        self.connector.create_savepoint(savepoint_name)
        
        # 创建嵌套事务上下文
        context = TransactionContext(
            transaction_id=transaction_id,
            status=TransactionStatus.ACTIVE,
            start_time=datetime.now(),
            connection=parent_transaction.connection,
            parent_transaction=parent_transaction.transaction_id,
            thread_id=threading.current_thread().ident
        )
        
        # 添加保存点
        context.savepoints.append(savepoint_name)
        
        # 添加到活动事务
        self.active_transactions[transaction_id] = context
        
        # 更新父事务的子事务列表
        parent_transaction.child_transactions.append(transaction_id)
        
        # 记录日志
        self._log_transaction_operation(transaction_id, "BEGIN_NESTED", {
            'parent_transaction': parent_transaction.transaction_id,
            'savepoint': savepoint_name
        })
        
        self.logger.info(f"嵌套事务创建成功: {transaction_id}")
        
        return transaction_id
    
    def commit_transaction(self, transaction_id: str):
        """提交事务"""
        try:
            with self.lock:
                context = self.active_transactions.get(transaction_id)
                if not context:
                    raise ValueError(f"事务不存在: {transaction_id}")
                
                if context.parent_transaction:
                    # 嵌套事务：释放保存点
                    if context.savepoints:
                        savepoint_name = context.savepoints[-1]
                        self.connector.release_savepoint(savepoint_name)
                    
                    # 更新父事务
                    parent_context = self.active_transactions.get(context.parent_transaction)
                    if parent_context:
                        parent_context.child_transactions.remove(transaction_id)
                    
                    # 更新状态
                    context.status = TransactionStatus.COMMITTED
                    context.end_time = datetime.now()
                    
                    # 记录日志
                    self._log_transaction_operation(transaction_id, "COMMIT_NESTED", {
                        'parent_transaction': context.parent_transaction,
                        'savepoint': context.savepoints[-1] if context.savepoints else None
                    })
                    
                else:
                    # 根事务：提交数据库事务
                    self.connector.commit_transaction()
                    
                    # 更新状态
                    context.status = TransactionStatus.COMMITTED
                    context.end_time = datetime.now()
                    
                    # 记录日志
                    self._log_transaction_operation(transaction_id, "COMMIT_ROOT", {
                        'duration': (context.end_time - context.start_time).total_seconds()
                    })
                
                # 移除活动事务
                del self.active_transactions[transaction_id]
                
                self.logger.info(f"事务提交成功: {transaction_id}")
        
        except Exception as e:
            self.logger.error(f"事务提交失败: {transaction_id}, {e}")
            raise
    
    def rollback_transaction(self, transaction_id: str):
        """回滚事务"""
        try:
            with self.lock:
                context = self.active_transactions.get(transaction_id)
                if not context:
                    raise ValueError(f"事务不存在: {transaction_id}")
                
                if context.parent_transaction:
                    # 嵌套事务：回滚到保存点
                    if context.savepoints:
                        savepoint_name = context.savepoints[-1]
                        self.connector.rollback_to_savepoint(savepoint_name)
                    
                    # 更新父事务
                    parent_context = self.active_transactions.get(context.parent_transaction)
                    if parent_context:
                        parent_context.child_transactions.remove(transaction_id)
                    
                    # 更新状态
                    context.status = TransactionStatus.ROLLED_BACK
                    context.end_time = datetime.now()
                    
                    # 记录日志
                    self._log_transaction_operation(transaction_id, "ROLLBACK_NESTED", {
                        'parent_transaction': context.parent_transaction,
                        'savepoint': context.savepoints[-1] if context.savepoints else None
                    })
                    
                else:
                    # 根事务：回滚数据库事务
                    self.connector.rollback_transaction()
                    
                    # 更新状态
                    context.status = TransactionStatus.ROLLED_BACK
                    context.end_time = datetime.now()
                    
                    # 记录日志
                    self._log_transaction_operation(transaction_id, "ROLLBACK_ROOT", {
                        'duration': (context.end_time - context.start_time).total_seconds()
                    })
                
                # 移除活动事务
                del self.active_transactions[transaction_id]
                
                self.logger.info(f"事务回滚成功: {transaction_id}")
        
        except Exception as e:
            self.logger.error(f"事务回滚失败: {transaction_id}, {e}")
            raise
    
    def get_transaction_status(self, transaction_id: str) -> Optional[TransactionStatus]:
        """获取事务状态"""
        context = self.active_transactions.get(transaction_id)
        if context:
            return context.status
        
        # 检查日志中的历史事务
        fo
