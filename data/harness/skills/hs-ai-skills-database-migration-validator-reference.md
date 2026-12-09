---
disable-model-invocation: true
name: hs-ai-skills-database-migration-validator-reference
description: "数据库迁移验证参考文档｜# 数据库迁移验证参考文档"
metadata:
  tags: "数据库迁移验证参考文档,ai-skills,database,migration-validator,reference,md"
  category: "ai-skills"
---

# 数据库迁移验证参考文档

## 数据库迁移验证概述

### 什么是数据库迁移验证
数据库迁移验证是确保数据从一个数据库系统迁移到另一个系统后，数据的完整性、一致性和业务逻辑正确性的关键过程。验证过程包括结构验证、数据验证、性能验证和业务验证等多个维度，通过自动化工具和自定义规则来检测迁移过程中的问题，确保迁移结果的准确性和可靠性。现代迁移验证系统支持多种数据库类型、大数据量处理、实时验证和详细报告生成。

### 主要功能
- **结构验证**: 验证表结构、字段类型、约束和索引的一致性
- **数据验证**: 验证数据完整性、一致性和业务规则的正确性
- **性能验证**: 验证迁移后的查询性能和系统性能
- **业务验证**: 验证业务流程和业务规则的正确执行
- **自动化报告**: 生成详细的验证报告和差异分析
- **实时监控**: 提供验证过程的实时监控和告警

## 数据库迁移验证核心

### 验证引擎
```python
# database_migration_validator.py
import json
import yaml
import os
import time
import uuid
import logging
import threading
import queue
import hashlib
import difflib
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
import pymongo
import redis
from contextlib import contextmanager
import subprocess
import tempfile
import csv
import xml.etree.ElementTree as ET

class ValidationType(Enum):
    """验证类型枚举"""
    STRUCTURE = "structure"
    DATA = "data"
    PERFORMANCE = "performance"
    BUSINESS = "business"
    CUSTOM = "custom"

class DatabaseType(Enum):
    """数据库类型枚举"""
    MYSQL = "mysql"
    POSTGRESQL = "postgresql"
    MONGODB = "mongodb"
    REDIS = "redis"
    CUSTOM = "custom"

class ValidationStatus(Enum):
    """验证状态枚举"""
    PENDING = "pending"
    RUNNING = "running"
    COMPLETED = "completed"
    FAILED = "failed"
    CANCELLED = "cancelled"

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
    ssl_config: Dict[str, Any] = field(default_factory=dict)
    connection_params: Dict[str, Any] = field(default_factory=dict)
    timeout: int = 30

@dataclass
class ValidationConfig:
    """验证配置"""
    validation_id: str
    name: str
    description: str
    validation_type: ValidationType
    source_database: DatabaseConfig
    target_database: DatabaseConfig
    scope_config: Dict[str, Any] = field(default_factory=dict)
    structure_config: Dict[str, Any] = field(default_factory=dict)
    data_config: Dict[str, Any] = field(default_factory=dict)
    performance_config: Dict[str, Any] = field(default_factory=dict)
    business_config: Dict[str, Any] = field(default_factory=dict)
    report_config: Dict[str, Any] = field(default_factory=dict)
    created_at: datetime = field(default_factory=datetime.now)

@dataclass
class ValidationResult:
    """验证结果"""
    result_id: str
    validation_id: str
    status: ValidationStatus
    start_time: datetime
    end_time: Optional[datetime] = None
    duration: float = 0.0
    total_checks: int = 0
    passed_checks: int = 0
    failed_checks: int = 0
    warning_checks: int = 0
    error_details: List[Dict[str, Any]] = field(default_factory=list)
    summary: Dict[str, Any] = field(default_factory=dict)
    details: Dict[str, Any] = field(default_factory=dict)

@dataclass
class TableSchema:
    """表结构"""
    table_name: str
    columns: List[Dict[str, Any]]
    constraints: List[Dict[str, Any]]
    indexes: List[Dict[str, Any]]
    metadata: Dict[str, Any] = field(default_factory=dict)

class DatabaseConnector:
    """数据库连接器"""
    
    def __init__(self, config: DatabaseConfig):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.connection = None
    
    def connect(self):
        """连接数据库"""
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
            
            self.logger.info(f"数据库连接成功: {self.config.name}")
        
        except Exception as e:
            self.logger.error(f"数据库连接失败: {e}")
            raise
    
    def _connect_mysql(self):
        """连接MySQL"""
        self.connection = mysql.connector.connect(
            host=self.config.host,
            port=self.config.port,
            user=self.config.username,
            password=self.config.password,
            database=self.config.database,
            charset=self.config.charset,
            connect_timeout=self.config.timeout,
            **self.config.connection_params
        )
    
    def _connect_postgresql(self):
        """连接PostgreSQL"""
        self.connection = psycopg2.connect(
            host=self.config.host,
            port=self.config.port,
            user=self.config.username,
            password=self.config.password,
            database=self.config.database,
            connect_timeout=self.config.timeout,
            **self.config.connection_params
        )
    
    def _connect_mongodb(self):
        """连接MongoDB"""
        client = pymongo.MongoClient(
            host=self.config.host,
            port=self.config.port,
            username=self.config.username,
            password=self.config.password,
            **self.config.connection_params
        )
        self.connection = client[self.config.database]
    
    def _connect_redis(self):
        """连接Redis"""
        self.connection = redis.Redis(
            host=self.config.host,
            port=self.config.port,
            password=self.config.password,
            decode_responses=True,
            **self.config.connection_params
        )
    
    def disconnect(self):
        """断开连接"""
        if self.connection:
            self.connection.close()
            self.connection = None
    
    def execute_query(self, query: str, params: Any = None) -> Any:
        """执行查询"""
        if not self.connection:
            self.connect()
        
        try:
            if self.config.type in [DatabaseType.MYSQL, DatabaseType.POSTGRESQL]:
                cursor = self.connection.cursor()
                cursor.execute(query, params)
                
                if query.strip().upper().startswith('SELECT'):
                    result = cursor.fetchall()
                    cursor.close()
                    return result
                else:
                    result = cursor.rowcount
                    self.connection.commit()
                    cursor.close()
                    return result
            
            elif self.config.type == DatabaseType.MONGODB:
                return self.connection.command(query)
            
            elif self.config.type == DatabaseType.REDIS:
                return self.connection.execute_command(query)
        
        except Exception as e:
            self.logger.error(f"查询执行失败: {e}")
            raise
    
    def get_table_schema(self, table_name: str) -> TableSchema:
        """获取表结构"""
        if self.config.type == DatabaseType.MYSQL:
            return self._get_mysql_schema(table_name)
        elif self.config.type == DatabaseType.POSTGRESQL:
            return self._get_postgresql_schema(table_name)
        elif self.config.type == DatabaseType.MONGODB:
            return self._get_mongodb_schema(table_name)
        else:
            raise ValueError(f"不支持的数据库类型: {self.config.type}")
    
    def _get_mysql_schema(self, table_name: str) -> TableSchema:
        """获取MySQL表结构"""
        try:
            # 获取列信息
            columns_query = f"""
                SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT, 
                       CHARACTER_MAXIMUM_LENGTH, NUMERIC_PRECISION, NUMERIC_SCALE
                FROM INFORMATION_SCHEMA.COLUMNS 
                WHERE TABLE_SCHEMA = '{self.config.database}' AND TABLE_NAME = '{table_name}'
                ORDER BY ORDINAL_POSITION
            """
            columns_data = self.execute_query(columns_query)
            
            columns = []
            for row in columns_data:
                columns.append({
                    'name': row[0],
                    'type': row[1],
                    'nullable': row[2] == 'YES',
                    'default': row[3],
                    'max_length': row[4],
                    'precision': row[5],
                    'scale': row[6]
                })
            
            # 获取约束信息
            constraints_query = f"""
                SELECT CONSTRAINT_NAME, CONSTRAINT_TYPE, COLUMN_NAME
                FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu
                JOIN INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc 
                     ON kcu.CONSTRAINT_NAME = tc.CONSTRAINT_NAME
                WHERE kcu.TABLE_SCHEMA = '{self.config.database}' AND kcu.TABLE_NAME = '{table_name}'
            """
            constraints_data = self.execute_query(constraints_query)
            
            constraints = []
            for row in constraints_data:
                constraints.append({
                    'name': row[0],
                    'type': row[1],
                    'column': row[2]
                })
            
            # 获取索引信息
            indexes_query = f"""
                SHOW INDEX FROM {table_name}
            """
            indexes_data = self.execute_query(indexes_query)
            
            indexes = []
            for row in indexes_data:
                indexes.append({
                    'name': row[2],
                    'column': row[4],
                    'unique': not row[1],
                    'type': row[10]
                })
            
            return TableSchema(
                table_name=table_name,
                columns=columns,
                constraints=constraints,
                indexes=indexes
            )
        
        except Exception as e:
            self.logger.error(f"获取MySQL表结构失败: {e}")
            raise
    
    def _get_postgresql_schema(self, table_name: str) -> TableSchema:
        """获取PostgreSQL表结构"""
        try:
            # 获取列信息
            columns_query = f"""
                SELECT column_name, data_type, is_nullable, column_default,
                       character_maximum_length, numeric_precision, numeric_scale
                FROM information_schema.columns 
                WHERE table_schema = 'public' AND table_name = '{table_name}'
                ORDER BY ordinal_position
            """
            columns_data = self.execute_query(columns_query)
            
            columns = []
            for row in columns_data:
                columns.append({
                    'name': row[0],
                    'type': row[1],
                    'nullable': row[2] == 'YES',
                    'default': row[3],
                    'max_length': row[4],
                    'precision': row[5],
                    'scale': row[6]
                })
            
            # 获取约束信息
            constraints_query = f"""
                SELECT tc.constraint_name, tc.constraint_type, kcu.column_name
                FROM information_schema.table_constraints tc
                JOIN information_schema.key_column_usage kcu 
                     ON tc.constraint_name = kcu.constraint_name
                WHERE tc.table_schema = 'public' AND tc.table_name = '{table_name}'
            """
            constraints_data = self.execute_query(constraints_query)
            
            constraints = []
            for row in constraints_data:
                constraints.append({
                    'name': row[0],
                    'type': row[1],
                    'column': row[2]
                })
            
            # 获取索引信息
            indexes_query = f"""
                SELECT indexname, indexdef
                FROM pg_indexes 
                WHERE schemaname = 'public' AND tablename = '{table_name}'
            """
            indexes_data = self.execute_query(indexes_query)
            
            indexes = []
            for row in indexes_data:
                indexes.append({
                    'name': row[0],
                    'definition': row[1]
                })
            
            return TableSchema(
                table_name=table_name,
                columns=columns,
                constraints=constraints,
                indexes=indexes
            )
        
        except Exception as e:
            self.logger.error(f"获取PostgreSQL表结构失败: {e}")
            raise
    
    def _get_mongodb_schema(self, collection_name: str) -> TableSchema:
        """获取MongoDB集合结构"""
        try:
            # 获取集合样本数据
            sample_data = list(self.connection[collection_name].find().limit(100))
            
            if not sample_data:
                return TableSchema(
                    table_name=collection_name,
                    columns=[],
                    constraints=[],
                    indexes=[]
                )
            
            # 分析字段类型
            field_types = {}
            for doc in sample_data:
                for key, value in doc.items():
                    if key not in field_types:
                        field_types[key] = set()
                    field_types[key].add(type(value).__name__)
            
            columns = []
            for field, types in field_types.items():
                columns.append({
                    'name': field,
                    'type': ', '.join(types),
                    'nullable': True,  # MongoDB字段默认可为空
                    'default': None
                })
            
            # 获取索引信息
            indexes = []
            index_info = self.connection[collection_name].index_information()
            for index_name, index_info in index_info.items():
                if index_name != '_id_':  # 跳过默认索引
                    indexes.append({
                        'name': index_name,
                        'fields': index_info.get('key', {}),
                        'unique': index_info.get('unique', False)
                    })
            
            return TableSchema(
                table_name=collection_name,
                columns=columns,
                constraints=[],
                indexes=indexes
            )
        
        except Exception as e:
            self.logger.error(f"获取MongoDB集合结构失败: {e}")
            raise

class StructureValidator:
    """结构验证器"""
    
    def __init__(self, source_connector: DatabaseConnector, target_connector: DatabaseConnector):
        self.source_connector = source_connector
        self.target_connector = target_connector
        self.logger = logging.getLogger(__name__)
    
    def validate_structure(self, table_name: str, config: Dict[str, Any]) -> Dict[str, Any]:
        """验证表结构"""
        try:
            # 获取源表和目标表结构
            source_schema = self.source_connector.get_table_schema(table_name)
            target_schema = self.target_connector.get_table_schema(table_name)
            
            # 验证列结构
            column_validation = self._validate_columns(source_schema.columns, target_schema.columns, config)
            
            # 验证约束
            constraint_validation = self._validate_constraints(source_schema.constraints, target_schema.constraints, config)
            
            # 验证索引
            index_validation = self._validate_indexes(source_schema.indexes, target_schema.indexes, config)
            
            # 汇总结果
            total_checks = column_validation['total'] + constraint_validation['total'] + index_validation['total']
            passed_checks = column_validation['passed'] + constraint_validation['passed'] + index_validation['passed']
            failed_checks = column_validation['failed'] + constraint_validation['failed'] + index_validation['failed']
            
            return {
                'table_name': table_name,
                'total_checks': total_checks,
                'passed_checks': passed_checks,
                'failed_checks': failed_checks,
                'column_validation': column_validation,
                'constraint_validation': constraint_validation,
                'index_validation': index_validation,
                'success_rate': passed_checks / total_checks if total_checks > 0 else 0
            }
        
        except Exception as e:
            self.logger.error(f"结构验证失败: {e}")
            return {
                'table_name': table_name,
                'total_checks': 0,
                'passed_checks': 0,
                'failed_checks': 1,
                'error': str(e),
                'success_rate': 0
            }
    
    def _validate_columns(self, source_columns: List[Dict], target_columns: List[Dict], config: Dict[str, Any]) -> Dict[str, Any]:
        """验证列结构"""
        validation_result = {
            'total': 0,
            'passed': 0,
            'failed': 0,
            'details': []
        }
        
        # 创建列映射
        source_col_map = {col['name']: col for col in source_columns}
        target_col_map = {col['name']: col for col in target_columns}
        
        # 检查所有列
        all_columns = set(source_col_map.keys()) | set(target_col_map.keys())
        
        for col_name in all_columns:
            validation_result['total'] += 1
            
            source_col = source_col_map.get(col_name)
            target_col = target_col_map.get(col_name)
            
            # 检查列是否存在
            if not source_col:
                validation_result['failed'] += 1
                validation_result['details'].append({
                    'column': col_name,
                    'issue': '目标表存在但源表不存在',
                    'severity': 'error'
                })
                continue
            
            if not target_col:
                validation_result['failed'] += 1
                validation_result['details'].append({
                    'column': col_name,
                    'issue': '源表存在但目标表不存在',
                    'severity': 'error'
                })
                continue
            
            # 检查列类型
            if not self._compare_column_types(source_col['type'], target_col['type'], config):
                validation_result['failed'] += 1
                validation_result['details'].append({
                    'column': col_name,
                    'issue': f'列类型不匹配: 源({source_col["type"]}) vs 目标({target_col["type"]})',
                    'severity': 'error'
                })
            else:
                validation_result['passed'] += 1
                validation_result['details'].append({
                    'column': col_name,
                    'issue': '列结构匹配',
                    'severity': 'info'
                })
        
        return validation_result
    
    def _compare_column_types(self, source_type: str, target_type: str, config: Dict[str, Any]) -> bool:
        """比较列类型"""
        # 简化的类型比较逻辑
        type_mappings = config.get('type_mappings', {})
        
        # 检查是否有自定义映射
        for src_type, tgt_type in type_mappings.items():
            if source_type == src_type and target_type == tgt_type:
                return True
        
        # 默认严格比较
        return source_type == target_type
    
    def _validate_constraints(self, source_constraints: List[Dict], target_constraints: List[Dict], config: Dict[str, Any]) -> Dict[str, Any]:
        """验证约束"""
        validation_result = {
            'total': 0,
            'passed': 0,
            'failed': 0,
            'details': []
        }
        
        # 创建约束映射
        source_constraint_map = {c['name']: c for c in source_constraints}
        target_constraint_map = {c['name']: c for c in target_constraints}
        
        # 检查所有约束
        all_constraints = set(sourc
