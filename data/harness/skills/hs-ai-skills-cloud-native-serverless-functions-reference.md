---
disable-model-invocation: true
name: hs-ai-skills-cloud-native-serverless-functions-reference
description: "无服务器函数参考文档｜# 无服务器函数参考文档"
metadata:
  tags: "无服务器函数参考文档,ai-skills,cloud-native,serverless-functions,reference,md"
  category: "ai-skills"
---

# 无服务器函数参考文档

## 无服务器函数概述

### 什么是无服务器函数
无服务器函数是一种事件驱动的计算模型，允许开发者在不管理服务器的情况下运行代码。函数按需执行，自动扩展，并按实际使用量计费。这种模式特别适合处理短暂的工作负载、事件驱动的任务和微服务架构中的单个功能。无服务器函数支持多种编程语言和运行时环境，提供了高度灵活性和成本效益。

### 主要功能
- **事件驱动**: 基于各种事件源触发执行，如HTTP请求、消息队列、数据库变更等
- **自动扩展**: 根据负载自动调整实例数量，无需手动管理
- **按需计费**: 仅在实际执行时计费，空闲时不产生费用
- **多语言支持**: 支持Node.js、Python、Java、Go等多种编程语言
- **快速部署**: 支持快速部署和更新，适合持续集成和持续部署
- **内置监控**: 提供执行监控、日志记录和性能分析功能

## 无服务器函数核心

### 函数引擎
```python
# serverless_functions.py
import json
import yaml
import os
import time
import uuid
import logging
import threading
import queue
import asyncio
import subprocess
import tempfile
import shutil
import zipfile
import hashlib
import requests
from typing import Dict, List, Any, Optional, Union, Callable, Type
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime, timedelta
from collections import defaultdict, Counter
from concurrent.futures import ThreadPoolExecutor
import statistics
import math
import boto3
import azure.functions as azf
from google.cloud import functions_v2
import jinja2
import docker

class FunctionType(Enum):
    """函数类型枚举"""
    HTTP = "http"
    EVENT = "event"
    SCHEDULED = "scheduled"
    STREAM = "stream"
    CUSTOM = "custom"

class RuntimeType(Enum):
    """运行时类型枚举"""
    NODEJS = "nodejs"
    PYTHON = "python"
    JAVA = "java"
    GO = "go"
    DOTNET = "dotnet"
    CUSTOM = "custom"

class TriggerType(Enum):
    """触发器类型枚举"""
    HTTP = "http"
    QUEUE = "queue"
    DATABASE = "database"
    STORAGE = "storage"
    TIMER = "timer"
    CUSTOM = "custom"

@dataclass
class FunctionConfig:
    """函数配置"""
    function_id: str
    name: str
    description: str
    function_type: FunctionType
    runtime: RuntimeType
    handler: str
    code_source: str
    environment: Dict[str, str] = field(default_factory=dict)
    resources: Dict[str, Any] = field(default_factory=dict)
    timeout: int = 30
    memory: int = 256
    created_at: datetime = field(default_factory=datetime.now)
    updated_at: datetime = field(default_factory=datetime.now)
    tags: Dict[str, str] = field(default_factory=dict)

@dataclass
class TriggerConfig:
    """触发器配置"""
    trigger_id: str
    trigger_type: TriggerType
    name: str
    config: Dict[str, Any] = field(default_factory=dict)
    enabled: bool = True
    created_at: datetime = field(default_factory=datetime.now)

@dataclass
class ExecutionContext:
    """执行上下文"""
    execution_id: str
    function_id: str
    trigger_id: Optional[str]
    request_id: str
    start_time: datetime
    timeout: int
    environment: Dict[str, str] = field(default_factory=dict)
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class ExecutionResult:
    """执行结果"""
    execution_id: str
    function_id: str
    status: str
    start_time: datetime
    end_time: datetime
    duration: float
    memory_used: int
    cpu_time: float
    result: Any = None
    error: Optional[str] = None
    logs: List[str] = field(default_factory=list)

class FunctionRuntime:
    """函数运行时"""
    
    def __init__(self, runtime_type: RuntimeType):
        self.runtime_type = runtime_type
        self.logger = logging.getLogger(__name__)
        self.process_pool = {}
        self.max_processes = 10
    
    def execute_function(self, config: FunctionConfig, context: ExecutionContext, 
                        payload: Any = None) -> ExecutionResult:
        """执行函数"""
        try:
            start_time = datetime.now()
            
            # 准备执行环境
            env = self._prepare_environment(config, context)
            
            # 执行函数
            if self.runtime_type == RuntimeType.PYTHON:
                result = self._execute_python(config, context, payload, env)
            elif self.runtime_type == RuntimeType.NODEJS:
                result = self._execute_nodejs(config, context, payload, env)
            elif self.runtime_type == RuntimeType.JAVA:
                result = self._execute_java(config, context, payload, env)
            elif self.runtime_type == RuntimeType.GO:
                result = self._execute_go(config, context, payload, env)
            else:
                result = self._execute_custom(config, context, payload, env)
            
            end_time = datetime.now()
            duration = (end_time - start_time).total_seconds()
            
            return ExecutionResult(
                execution_id=context.execution_id,
                function_id=config.function_id,
                status="success" if result.error is None else "error",
                start_time=start_time,
                end_time=end_time,
                duration=duration,
                memory_used=result.memory_used,
                cpu_time=result.cpu_time,
                result=result.result,
                error=result.error,
                logs=result.logs
            )
        
        except Exception as e:
            self.logger.error(f"执行函数失败: {e}")
            return ExecutionResult(
                execution_id=context.execution_id,
                function_id=config.function_id,
                status="error",
                start_time=start_time,
                end_time=datetime.now(),
                duration=0,
                memory_used=0,
                cpu_time=0,
                error=str(e)
            )
    
    def _prepare_environment(self, config: FunctionConfig, context: ExecutionContext) -> Dict[str, str]:
        """准备执行环境"""
        env = os.environ.copy()
        env.update(config.environment)
        env.update(context.environment)
        
        # 添加运行时特定环境变量
        env.update({
            'FUNCTION_ID': config.function_id,
            'FUNCTION_NAME': config.name,
            'EXECUTION_ID': context.execution_id,
            'REQUEST_ID': context.request_id,
            'TIMEOUT': str(context.timeout),
            'MEMORY_LIMIT': str(config.memory)
        })
        
        return env
    
    def _execute_python(self, config: FunctionConfig, context: ExecutionContext, 
                       payload: Any, env: Dict[str, str]) -> ExecutionResult:
        """执行Python函数"""
        try:
            # 创建临时目录
            with tempfile.TemporaryDirectory() as temp_dir:
                # 写入代码文件
                code_file = os.path.join(temp_dir, 'function.py')
                with open(code_file, 'w', encoding='utf-8') as f:
                    f.write(config.code_source)
                
                # 写入payload文件
                payload_file = os.path.join(temp_dir, 'payload.json')
                with open(payload_file, 'w', encoding='utf-8') as f:
                    json.dump(payload, f)
                
                # 执行函数
                cmd = [
                    'python', '-c', f'''
import json
import sys
import os
sys.path.insert(0, '{temp_dir}')

# 加载函数
exec(open('{code_file}').read())

# 准备payload
with open('{payload_file}', 'r') as f:
    payload = json.load(f)

# 执行函数
try:
    result = {config.handler}(payload)
    print(json.dumps({{"status": "success", "result": result}}))
except Exception as e:
    print(json.dumps({{"status": "error", "error": str(e)}}))
'''
                ]
                
                process = subprocess.run(
                    cmd,
                    env=env,
                    capture_output=True,
                    text=True,
                    timeout=context.timeout,
                    cwd=temp_dir
                )
                
                # 解析结果
                if process.returncode == 0:
                    try:
                        output = json.loads(process.stdout.strip())
                        if output['status'] == 'success':
                            return ExecutionResult(
                                execution_id=context.execution_id,
                                function_id=config.function_id,
                                status="success",
                                start_time=datetime.now(),
                                end_time=datetime.now(),
                                duration=0,
                                memory_used=0,
                                cpu_time=0,
                                result=output['result'],
                                logs=process.stderr.split('\n') if process.stderr else []
                            )
                        else:
                            return ExecutionResult(
                                execution_id=context.execution_id,
                                function_id=config.function_id,
                                status="error",
                                start_time=datetime.now(),
                                end_time=datetime.now(),
                                duration=0,
                                memory_used=0,
                                cpu_time=0,
                                error=output['error'],
                                logs=process.stderr.split('\n') if process.stderr else []
                            )
                    except json.JSONDecodeError:
                        return ExecutionResult(
                            execution_id=context.execution_id,
                            function_id=config.function_id,
                            status="error",
                            start_time=datetime.now(),
                            end_time=datetime.now(),
                            duration=0,
                            memory_used=0,
                            cpu_time=0,
                            error="Invalid output format",
                            logs=process.stderr.split('\n') if process.stderr else []
                        )
                else:
                    return ExecutionResult(
                        execution_id=context.execution_id,
                        function_id=config.function_id,
                        status="error",
                        start_time=datetime.now(),
                        end_time=datetime.now(),
                        duration=0,
                        memory_used=0,
                        cpu_time=0,
                        error=process.stderr or process.stdout,
                        logs=process.stderr.split('\n') if process.stderr else []
                    )
        
        except subprocess.TimeoutExpired:
            return ExecutionResult(
                execution_id=context.execution_id,
                function_id=config.function_id,
                status="timeout",
                start_time=datetime.now(),
                end_time=datetime.now(),
                duration=context.timeout,
                memory_used=0,
                cpu_time=0,
                error="Function execution timeout"
            )
        except Exception as e:
            return ExecutionResult(
                execution_id=context.execution_id,
                function_id=config.function_id,
                status="error",
                start_time=datetime.now(),
                end_time=datetime.now(),
                duration=0,
                memory_used=0,
                cpu_time=0,
                error=str(e)
            )
    
    def _execute_nodejs(self, config: FunctionConfig, context: ExecutionContext, 
                       payload: Any, env: Dict[str, str]) -> ExecutionResult:
        """执行Node.js函数"""
        try:
            with tempfile.TemporaryDirectory() as temp_dir:
                # 写入代码文件
                code_file = os.path.join(temp_dir, 'function.js')
                with open(code_file, 'w', encoding='utf-8') as f:
                    f.write(config.code_source)
                
                # 写入payload文件
                payload_file = os.path.join(temp_dir, 'payload.json')
                with open(payload_file, 'w', encoding='utf-8') as f:
                    json.dump(payload, f)
                
                # 执行函数
                cmd = [
                    'node', '-e', f'''
const fs = require('fs');

// 加载函数
require('{code_file}');

// 准备payload
const payload = JSON.parse(fs.readFileSync('{payload_file}', 'utf8'));

// 执行函数
try {{
    const result = {config.handler}(payload);
    console.log(JSON.stringify({{status: 'success', result: result}}));
}} catch (e) {{
    console.log(JSON.stringify({{status: 'error', error: e.message}}));
}}
'''
                ]
                
                process = subprocess.run(
                    cmd,
                    env=env,
                    capture_output=True,
                    text=True,
                    timeout=context.timeout,
                    cwd=temp_dir
                )
                
                # 解析结果（类似Python逻辑）
                if process.returncode == 0:
                    try:
                        output = json.loads(process.stdout.strip())
                        if output['status'] == 'success':
                            return ExecutionResult(
                                execution_id=context.execution_id,
                                function_id=config.function_id,
                                status="success",
                                start_time=datetime.now(),
                                end_time=datetime.now(),
                                duration=0,
                                memory_used=0,
                                cpu_time=0,
                                result=output['result'],
                                logs=process.stderr.split('\n') if process.stderr else []
                            )
                        else:
                            return ExecutionResult(
                                execution_id=context.execution_id,
                                function_id=config.function_id,
                                status="error",
                                start_time=datetime.now(),
                                end_time=datetime.now(),
                                duration=0,
                                memory_used=0,
                                cpu_time=0,
                                error=output['error'],
                                logs=process.stderr.split('\n') if process.stderr else []
                            )
                    except json.JSONDecodeError:
                        return ExecutionResult(
                            execution_id=context.execution_id,
                            function_id=config.function_id,
                            status="error",
                            start_time=datetime.now(),
                            end_time=datetime.now(),
                            duration=0,
                            memory_used=0,
                            cpu_time=0,
                            error="Invalid output format",
                            logs=process.stderr.split('\n') if process.stderr else []
                        )
                else:
                    return ExecutionResult(
                        execution_id=context.execution_id,
                        function_id=config.function_id,
                        status="error",
                        start_time=datetime.now(),
                        end_time=datetime.now(),
                        duration=0,
                        memory_used=0,
                        cpu_time=0,
                        error=process.stderr or process.stdout,
                        logs=process.stderr.split('\n') if process.stderr else []
                    )
        
        except Exception as e:
            return ExecutionResult(
                execution_id=context.execution_id,
                function_id=config.function_id,
                status="error",
                start_time=datetime.now(),
                end_time=datetime.now(),
                duration=0,
                memory_used=0,
                cpu_time=0,
                error=str(e)
            )
    
    def _execute_java(self, config: FunctionConfig, context: ExecutionContext, 
                     payload: Any, env: Dict[str, str]) -> ExecutionResult:
        """执行Java函数"""
        # Java执行逻辑（简化实现）
        return ExecutionResult(
            execution_id=context.execution_id,
            function_id=config.function_id,
            status="error",
            start_time=datetime.now(),
            end_time=datetime.now(),
            duration=0,
            memory_used=0,
            cpu_time=0,
            error="Java runtime not implemented"
        )
    
    def _execute_go(self, config: FunctionConfig, context: ExecutionContext, 
                   payload: Any, env: Dict[str, str]) -> ExecutionResult:
        """执行Go函数"""
        # Go执行逻辑（简化实现）
        return ExecutionResult(
            execution_id=context.execution_id,
            function_id=config.function_id,
            status="error",
            start_time=datetime.now(),
            end_time=datetime.now(),
            duration=0,
            memory_used=0,
            cpu_time=0,
            error="Go runtime not implemented"
        )
    
    def _execute_custom(self, config: FunctionConfig, context: ExecutionContext, 
                       payload: Any, env: Dict[str, str]) -> ExecutionResult:
        """执行自定义函数"""
        # 自定义执行逻辑
        return ExecutionResult(
            execution_id=context.execution_id,
            function_id=config.function_id,
            status="error",
            start_time=datetime.now(),
            end_time=datetime.now(),
            duration=0,
            memory_used=0,
            cpu_time=0,
            error="Custom runtime not implemented"
        )

class TriggerManager:
    """触发器管理器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.triggers = {}
        self.event_handlers = defaultdict(list)
    
    def register_trigger(self, trigger: TriggerConfig):
        """注册触发器"""
        self.triggers[trigger.trigger_id] = trigger
        
        if trigger.trigger_type == TriggerType.HTTP:
            self._register_http_trigger(trigger)
        elif trigger.trigger_type == TriggerType.QUEUE:
            self._register_queue_trigger(trigger)
        elif trigger.trigger_type == TriggerType.TIMER:
            self._register_timer_trigger(trigger)
    
    def _register_http_trigger(self, trigger: TriggerConfig):
        """注册HTTP触发器"""
        # HTTP触发器注册逻辑
        pass
    
    def _register_queue_trigger(self, trigger: TriggerConfig):
        """注册队列触发器"""
        # 队列触发器注册逻辑
        pass
    
    def _register_timer_trigger(self, trigger: TriggerConfig):
        """注册定时触发器"""
        # 定时触发器注册逻辑
        pass

class FunctionManager:
    """函数管理器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.functions = {}
        self.runtimes = {}
        self.trigger_manager = TriggerManager()
        self.execution_queue = queue.Queue()
        self.executor = ThreadPoolExecutor(max_workers=10)
        self.execution_history = []
    
    def create_function(self, config: FunctionConfig) -> bool:
        """创建函数"""
        try:
            # 验证配置
            if not self._validate_config(config):
                return False
            
            # 创建运行时
            runtime = FunctionRuntime(config.runtime)
            self.runtimes[config.function_id] = runtime
            
            # 存储函数配置
            self.functions[config.function_id] = config
            
            self.logger.info(f"函数创建成功: {config.name}")
            return True
        
        except Exception as e:
            self.logger.error(f"创建函数失败: {e}")
            return False
    
    def update_function(self, config: FunctionConfig) -> bool:
        """更新函数"""
        try:
            if config.function_id not in self.functions:
                self.logger.error(f"函数不存在: {config.function_id}")
                return False
            
            # 更新配置
            config.updated_at = date
