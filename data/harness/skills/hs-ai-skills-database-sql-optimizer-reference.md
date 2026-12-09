---
disable-model-invocation: true
name: hs-ai-skills-database-sql-optimizer-reference
description: "SQL优化器参考文档｜# SQL优化器参考文档"
metadata:
  tags: "sql优化器参考文档,ai-skills,database,sql-optimizer,reference,md"
  category: "ai-skills"
---

# SQL优化器参考文档

## SQL优化器概述

### 什么是SQL优化器
SQL优化器是一种用于分析和优化SQL查询性能的工具，它通过分析查询执行计划、索引使用情况、表结构等因素，提供优化建议和自动优化功能。SQL优化器能够帮助数据库管理员和开发人员识别性能瓶颈，优化查询语句，提升数据库整体性能。它支持多种数据库类型，包括MySQL、PostgreSQL、Oracle、SQL Server等，提供全面的性能分析和优化解决方案。

### 主要功能
- **查询分析**: 分析SQL查询的执行计划、性能指标和资源使用情况
- **索引优化**: 分析索引使用情况，建议新增、删除或重建索引
- **表结构优化**: 分析表结构，建议字段类型优化、约束优化和分区策略
- **执行计划优化**: 优化查询执行计划，提供查询重写和提示优化
- **统计信息管理**: 收集和维护数据库统计信息，支持查询优化决策
- **性能监控**: 实时监控数据库性能，提供告警和报告功能
- **自动化优化**: 基于机器学习的自动优化和部署功能

## SQL优化器核心

### 查询分析引擎
```python
# sql_query_analyzer.py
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

class DatabaseType(Enum):
    """数据库类型枚举"""
    MYSQL = "mysql"
    POSTGRESQL = "postgresql"
    ORACLE = "oracle"
    SQLSERVER = "sqlserver"
    SQLITE = "sqlite"

class OptimizationType(Enum):
    """优化类型枚举"""
    QUERY = "query"
    INDEX = "index"
    TABLE = "table"
    EXECUTION_PLAN = "execution_plan"
    STATISTICS = "statistics"

class AnalysisLevel(Enum):
    """分析级别枚举"""
    BASIC = "basic"
    DETAILED = "detailed"
    DEEP = "deep"
    CUSTOM = "custom"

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
class QueryAnalysis:
    """查询分析结果"""
    query_id: str
    query_text: str
    database: str
    execution_time: float
    scan_rows: int
    return_rows: int
    index_usage: Dict[str, Any]
    execution_plan: Dict[str, Any]
    optimization_suggestions: List[Dict[str, Any]]
    analysis_time: datetime = field(default_factory=datetime.now)

@dataclass
class IndexAnalysis:
    """索引分析结果"""
    index_id: str
    table_name: str
    index_name: str
    index_type: str
    index_columns: List[str]
    usage_stats: Dict[str, Any]
    efficiency_score: float
    optimization_recommendations: List[Dict[str, Any]]
    analysis_time: datetime = field(default_factory=datetime.now)

@dataclass
class TableAnalysis:
    """表分析结果"""
    table_id: str
    table_name: str
    table_size: int
    row_count: int
    column_stats: List[Dict[str, Any]]
    partition_info: Dict[str, Any]
    optimization_suggestions: List[Dict[str, Any]]
    analysis_time: datetime = field(default_factory=datetime.now)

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
            elif self.config.type == DatabaseType.ORACLE:
                self._connect_oracle()
            elif self.config.type == DatabaseType.SQLSERVER:
                self._connect_sqlserver()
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
    
    def _connect_oracle(self):
        """连接Oracle"""
        dsn = cx_Oracle.makedsn(self.config.host, self.config.port, self.config.database)
        self.connection = cx_Oracle.connect(
            user=self.config.username,
            password=self.config.password,
            dsn=dsn,
            encoding=self.config.charset
        )
    
    def _connect_sqlserver(self):
        """连接SQL Server"""
        connection_string = f"DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={self.config.host},{self.config.port};DATABASE={self.config.database};UID={self.config.username};PWD={self.config.password}"
        self.connection = pyodbc.connect(connection_string)
    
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
        
        except Exception as e:
            self.logger.error(f"查询执行失败: {e}")
            raise
    
    def get_execution_plan(self, query: str) -> Dict[str, Any]:
        """获取执行计划"""
        try:
            if self.config.type == DatabaseType.MYSQL:
                return self._get_mysql_execution_plan(query)
            elif self.config.type == DatabaseType.POSTGRESQL:
                return self._get_postgresql_execution_plan(query)
            elif self.config.type == DatabaseType.ORACLE:
                return self._get_oracle_execution_plan(query)
            elif self.config.type == DatabaseType.SQLSERVER:
                return self._get_sqlserver_execution_plan(query)
            else:
                raise ValueError(f"不支持的数据库类型: {self.config.type}")
        
        except Exception as e:
            self.logger.error(f"获取执行计划失败: {e}")
            raise
    
    def _get_mysql_execution_plan(self, query: str) -> Dict[str, Any]:
        """获取MySQL执行计划"""
        try:
            explain_query = f"EXPLAIN FORMAT=JSON {query}"
            result = self.execute_query(explain_query)
            
            if result and result[0]:
                plan_json = result[0][0]
                plan_data = json.loads(plan_json)
                
                return {
                    'database': self.config.database,
                    'query': query,
                    'plan': plan_data,
                    'raw_output': plan_json
                }
            else:
                return {}
        
        except Exception as e:
            self.logger.error(f"获取MySQL执行计划失败: {e}")
            raise
    
    def _get_postgresql_execution_plan(self, query: str) -> Dict[str, Any]:
        """获取PostgreSQL执行计划"""
        try:
            explain_query = f"EXPLAIN (FORMAT JSON, ANALYZE, BUFFERS) {query}"
            result = self.execute_query(explain_query)
            
            if result and result[0]:
                plan_json = result[0][0]
                plan_data = json.loads(plan_json)
                
                return {
                    'database': self.config.database,
                    'query': query,
                    'plan': plan_data,
                    'raw_output': plan_json
                }
            else:
                return {}
        
        except Exception as e:
            self.logger.error(f"获取PostgreSQL执行计划失败: {e}")
            raise
    
    def _get_oracle_execution_plan(self, query: str) -> Dict[str, Any]:
        """获取Oracle执行计划"""
        try:
            explain_query = f"EXPLAIN PLAN FOR {query}"
            self.execute_query(explain_query)
            
            plan_query = "SELECT * FROM TABLE(DBMS_XPLAN.DISPLAY)"
            result = self.execute_query(plan_query)
            
            plan_text = '\n'.join([row[0] for row in result if row[0]])
            
            return {
                'database': self.config.database,
                'query': query,
                'plan': plan_text,
                'raw_output': plan_text
            }
        
        except Exception as e:
            self.logger.error(f"获取Oracle执行计划失败: {e}")
            raise
    
    def _get_sqlserver_execution_plan(self, query: str) -> Dict[str, Any]:
        """获取SQL Server执行计划"""
        try:
            explain_query = f"SET SHOWPLAN_XML ON; GO; {query}"
            result = self.execute_query(explain_query)
            
            if result and result[0]:
                plan_xml = result[0][0]
                
                return {
                    'database': self.config.database,
                    'query': query,
                    'plan': plan_xml,
                    'raw_output': plan_xml
                }
            else:
                return {}
        
        except Exception as e:
            self.logger.error(f"获取SQL Server执行计划失败: {e}")
            raise

class QueryAnalyzer:
    """查询分析器"""
    
    def __init__(self, connector: DatabaseConnector):
        self.connector = connector
        self.logger = logging.getLogger(__name__)
    
    def analyze_query(self, query: str, analysis_level: AnalysisLevel = AnalysisLevel.BASIC) -> QueryAnalysis:
        """分析查询"""
        try:
            # 获取执行计划
            execution_plan = self.connector.get_execution_plan(query)
            
            # 分析查询性能
            performance_stats = self._analyze_query_performance(query, execution_plan)
            
            # 分析索引使用
            index_usage = self._analyze_index_usage(execution_plan)
            
            # 生成优化建议
            optimization_suggestions = self._generate_optimization_suggestions(
                query, execution_plan, performance_stats, index_usage, analysis_level
            )
            
            # 创建分析结果
            analysis = QueryAnalysis(
                query_id=str(uuid.uuid4()),
                query_text=query,
                database=self.connector.config.database,
                execution_time=performance_stats.get('execution_time', 0),
                scan_rows=performance_stats.get('scan_rows', 0),
                return_rows=performance_stats.get('return_rows', 0),
                index_usage=index_usage,
                execution_plan=execution_plan,
                optimization_suggestions=optimization_suggestions
            )
            
            self.logger.info(f"查询分析完成: {analysis.query_id}")
            
            return analysis
        
        except Exception as e:
            self.logger.error(f"查询分析失败: {e}")
            raise
    
    def _analyze_query_performance(self, query: str, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析查询性能"""
        try:
            performance_stats = {}
            
            if self.connector.config.type == DatabaseType.MYSQL:
                performance_stats = self._analyze_mysql_performance(execution_plan)
            elif self.connector.config.type == DatabaseType.POSTGRESQL:
                performance_stats = self._analyze_postgresql_performance(execution_plan)
            elif self.connector.config.type == DatabaseType.ORACLE:
                performance_stats = self._analyze_oracle_performance(execution_plan)
            elif self.connector.config.type == DatabaseType.SQLSERVER:
                performance_stats = self._analyze_sqlserver_performance(execution_plan)
            
            return performance_stats
        
        except Exception as e:
            self.logger.error(f"查询性能分析失败: {e}")
            return {}
    
    def _analyze_mysql_performance(self, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析MySQL查询性能"""
        try:
            plan = execution_plan.get('plan', {})
            query_block = plan.get('query_block', {})
            
            performance_stats = {
                'execution_time': 0,
                'scan_rows': 0,
                'return_rows': 0,
                'cost': 0
            }
            
            # 提取成本信息
            if 'cost_info' in query_block:
                cost_info = query_block['cost_info']
                performance_stats['cost'] = cost_info.get('query_cost', 0)
            
            # 提取行数信息
            if 'table' in query_block:
                table_info = query_block['table']
                performance_stats['scan_rows'] = table_info.get('rows_examined_per_scan', 0)
                performance_stats['return_rows'] = table_info.get('rows_produced_per_join', 0)
            
            return performance_stats
        
        except Exception as e:
            self.logger.error(f"MySQL性能分析失败: {e}")
            return {}
    
    def _analyze_postgresql_performance(self, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析PostgreSQL查询性能"""
        try:
            plan = execution_plan.get('plan', [])
            
            performance_stats = {
                'execution_time': 0,
                'scan_rows': 0,
                'return_rows': 0,
                'cost': 0
            }
            
            if plan and len(plan) > 0:
                plan_info = plan[0].get('Plan', {})
                
                # 提取执行时间
                execution_time = plan_info.get('Execution Time', 0)
                performance_stats['execution_time'] = execution_time
                
                # 提取行数信息
                actual_rows = plan_info.get('Actual Rows', 0)
                plan_rows = plan_info.get('Plan Rows', 0)
                performance_stats['scan_rows'] = plan_rows
                performance_stats['return_rows'] = actual_rows
                
                # 提取成本信息
                total_cost = plan_info.get('Total Cost', 0)
                performance_stats['cost'] = total_cost
            
            return performance_stats
        
        except Exception as e:
            self.logger.error(f"PostgreSQL性能分析失败: {e}")
            return {}
    
    def _analyze_oracle_performance(self, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析Oracle查询性能"""
        try:
            plan_text = execution_plan.get('plan', '')
            
            performance_stats = {
                'execution_time': 0,
                'scan_rows': 0,
                'return_rows': 0,
                'cost': 0
            }
            
            # 解析Oracle执行计划文本
            lines = plan_text.split('\n')
            for line in lines:
                if 'Cost' in line:
                    # 提取成本信息
                    cost_match = re.search(r'Cost:\s*(\d+)', line)
                    if cost_match:
                        performance_stats['cost'] = int(cost_match.group(1))
                
                if 'Rows' in line:
                    # 提取行数信息
                    rows_match = re.search(r'Rows:\s*(\d+)', line)
                    if rows_match:
                        performance_stats['scan_rows'] = int(rows_match.group(1))
            
            return performance_stats
        
        except Exception as e:
            self.logger.error(f"Oracle性能分析失败: {e}")
            return {}
    
    def _analyze_sqlserver_performance(self, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析SQL Server查询性能"""
        try:
            plan_xml = execution_plan.get('plan', '')
            
            performance_stats = {
                'execution_time': 0,
                'scan_rows': 0,
                'return_rows': 0,
                'cost': 0
            }
            
            # 解析SQL Server执行计划XML
            try:
                root = ET.fromstring(plan_xml)
                
                # 提取成本信息
                for stmt in root.findall('.//StmtSimple'):
                    cost = stmt.get('EstimatedTotalSubtreeCost', '0')
                    performance_stats['cost'] = float(cost)
                
                # 提取行数信息
                for rel_op in root.findall('.//RelOp'):
                    estimate_rows = rel_op.get('EstimateRows', '0')
                    actual_rows = rel_op.get('ActualRows', '0')
                    
                    if estimate_rows:
                        performance_stats['scan_rows'] += float(estimate_rows)
                    if actual_rows:
                        performance_stats['return_rows'] += float(actual_rows)
            
            except ET.ParseError as e:
                self.logger.error(f"SQL Server执行计划XML解析失败: {e}")
            
            return performance_stats
        
        except Exception as e:
            self.logger.error(f"SQL Server性能分析失败: {e}")
            return {}
    
    def _analyze_index_usage(self, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析索引使用情况"""
        try:
            index_usage = {
                'used_indexes': [],
                'missing_indexes': [],
                'inefficient_indexes': []
            }
            
            if self.connector.config.type == DatabaseType.MYSQL:
                index_usage = self._analyze_mysql_index_usage(execution_plan)
            elif self.connector.config.type == DatabaseType.POSTGRESQL:
                index_usage = self._analyze_postgresql_index_usage(execution_plan)
            elif self.connector.config.type == DatabaseType.ORACLE:
                index_usage = self._analyze_oracle_index_usage(execution_plan)
            elif self.connector.config.type == DatabaseType.SQLSERVER:
                index_usage = self._analyze_sqlserver_index_usage(execution_plan)
            
            return index_usage
        
        except Exception as e:
            self.logger.error(f"索引使用分析失败: {e}")
            return {}
    
    def _analyze_mysql_index_usage(self, execution_plan: Dict[str, Any]) -> Dict[str, Any]:
        """分析MySQL索引使用"""
        try:
            plan = execution_plan.get('plan', {})
            query_block = plan.get('query_block', {})
            
            index_usage = {
                'used_indexes': [],
                'missing_indexes': [],
                'inefficient_indexes': []
            }
            
            # 分析表访问方式
            if 'table' in query_block:
                table_info = query_block['table']
                access_type = table_info.get('access_type', '')
                possible_keys = table_info.get('possible_keys', [])
                key = table_info.get('key', '')
                
                if key:
                    index_usage['used_indexes'].append({
                        'index_name': key,
                        'access_type': access_type,
                        'table': table_info.get('table_name', '')
                    })
                
                # 检查缺失索引
      
