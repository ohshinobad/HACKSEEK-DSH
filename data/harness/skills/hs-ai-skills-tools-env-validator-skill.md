---
disable-model-invocation: true
name: hs-ai-skills-tools-env-validator-skill
description: "环境验证器技能｜当验证环境变量时，检查配置，查找缺失变量，管理密钥。在部署前验证环境。"
metadata:
  tags: "环境验证器技能,ai-skills,tools,env-validator,skill,md,当验证环境变量时,检查配置,查找缺失变量,管理密钥,在部署前验证环境"
  category: "ai-skills"
---

# 环境验证器技能

## 概述

环境变量控制应用行为。缺失或错误的变量会导致运行时故障。在部署前必须验证。

**核心原则**: 错误的环境 = 坏掉的应用。好的环境管理应该完整、安全、一致、可验证。坏的环境管理会导致应用崩溃、安全漏洞、配置混乱。

## 何时使用

**始终:**
- 部署到任何环境之前
- 应用无法启动时
- 检查密钥泄露时
- 验证数据库连接时
- 核实API凭证时

**触发短语:**
- "检查我的环境"
- "密钥是否泄露？"
- "缺失环境变量"
- "验证配置"
- "检查数据库连接"

## 环境验证器技能功能

### 环境检查
- 必需变量验证
- 类型检查
- 格式验证
- 值范围检查
- 默认值设置
- 条件依赖验证

### 安全验证
- 密钥泄露检测
- 敏感信息扫描
- 权限检查
- 加密验证
- 访问控制
- 审计日志

### 连接测试
- 数据库连接
- API端点测试
- 外部服务验证
- 网络连通性
- 认证测试
- 超时检查

### 配置管理
- 环境差异检查
- 配置文件验证
- 版本一致性
- 变更追踪
- 回滚支持
- 文档生成

## 常见环境错误

**❌ 缺失变量**
- 必需环境变量未设置
- 配置文件路径错误
- 数据库连接信息缺失
- API密钥未配置

**❌ 类型错误**
- 端口号不是数字
- 布尔值格式错误
- 路径不存在
- URL格式不正确

**❌ 安全问题**
- 密钥硬编码在代码中
- 敏感信息打印到日志
- 弱密码策略
- 权限配置不当

**❌ 连接问题**
- 数据库无法连接
- API端点不可达
- 网络超时
- 认证失败

## 代码示例

### 环境验证器

```python
#!/usr/bin/env python3
import os
import re
import json
import yaml
import socket
import requests
from pathlib import Path
from typing import Dict, List, Optional, Any, Union, Callable
from dataclasses import dataclass, field
from enum import Enum
from datetime import datetime
import subprocess

class ValidationLevel(Enum):
    """验证级别"""
    ERROR = "error"
    WARNING = "warning"
    INFO = "info"

class VariableType(Enum):
    """变量类型"""
    STRING = "string"
    INTEGER = "integer"
    BOOLEAN = "boolean"
    URL = "url"
    EMAIL = "email"
    PATH = "path"
    JSON = "json"
    LIST = "list"

@dataclass
class EnvironmentVariable:
    """环境变量定义"""
    name: str
    required: bool = True
    var_type: VariableType = VariableType.STRING
    default: Optional[str] = None
    description: str = ""
    pattern: Optional[str] = None
    min_length: Optional[int] = None
    max_length: Optional[int] = None
    allowed_values: Optional[List[str]] = None
    sensitive: bool = False
    depends_on: Optional[List[str]] = None

@dataclass
class ValidationIssue:
    """验证问题"""
    level: ValidationLevel
    variable: str
    message: str
    suggestion: Optional[str] = None
    details: Optional[Dict] = None

@dataclass
class ConnectionTest:
    """连接测试"""
    name: str
    test_type: str
    config: Dict[str, Any]
    timeout: int = 30
    required: bool = True

class EnvironmentValidator:
    """环境验证器"""
    
    def __init__(self, config_file: Optional[str] = None):
        self.config_file = config_file
        self.variables: Dict[str, EnvironmentVariable] = {}
        self.connection_tests: List[ConnectionTest] = []
        self.issues: List[ValidationIssue] = []
        self.validation_rules = self._load_validation_rules()
        
        if config_file:
            self.load_config(config_file)
    
    def _load_validation_rules(self) -> Dict[str, Callable]:
        """加载验证规则"""
        return {
            VariableType.STRING: self._validate_string,
            VariableType.INTEGER: self._validate_integer,
            VariableType.BOOLEAN: self._validate_boolean,
            VariableType.URL: self._validate_url,
            VariableType.EMAIL: self._validate_email,
            VariableType.PATH: self._validate_path,
            VariableType.JSON: self._validate_json,
            VariableType.LIST: self._validate_list
        }
    
    def load_config(self, config_file: str):
        """加载配置文件"""
        config_path = Path(config_file)
        
        if not config_path.exists():
            self.add_issue(ValidationLevel.ERROR, "config", f"配置文件不存在: {config_file}")
            return
        
        try:
            with open(config_path, 'r', encoding='utf-8') as f:
                if config_path.suffix.lower() in ['.yaml', '.yml']:
                    config = yaml.safe_load(f)
                elif config_path.suffix.lower() == '.json':
                    config = json.load(f)
                else:
                    self.add_issue(ValidationLevel.ERROR, "config", f"不支持的配置文件格式: {config_path.suffix}")
                    return
            
            # 解析环境变量定义
            for var_name, var_config in config.get('variables', {}).items():
                self.variables[var_name] = EnvironmentVariable(
                    name=var_name,
                    required=var_config.get('required', True),
                    var_type=VariableType(var_config.get('type', 'string')),
                    default=var_config.get('default'),
                    description=var_config.get('description', ''),
                    pattern=var_config.get('pattern'),
                    min_length=var_config.get('min_length'),
                    max_length=var_config.get('max_length'),
                    allowed_values=var_config.get('allowed_values'),
                    sensitive=var_config.get('sensitive', False),
                    depends_on=var_config.get('depends_on')
                )
            
            # 解析连接测试
            for test_name, test_config in config.get('connection_tests', {}).items():
                self.connection_tests.append(ConnectionTest(
                    name=test_name,
                    test_type=test_config.get('type'),
                    config=test_config.get('config', {}),
                    timeout=test_config.get('timeout', 30),
                    required=test_config.get('required', True)
                ))
        
        except Exception as e:
            self.add_issue(ValidationLevel.ERROR, "config", f"加载配置文件失败: {e}")
    
    def add_issue(self, level: ValidationLevel, variable: str, message: str, suggestion: Optional[str] = None, details: Optional[Dict] = None):
        """添加验证问题"""
        issue = ValidationIssue(
            level=level,
            variable=variable,
            message=message,
            suggestion=suggestion,
            details=details
        )
        self.issues.append(issue)
    
    def validate_environment(self) -> List[ValidationIssue]:
        """验证环境"""
        self.issues.clear()
        
        # 验证环境变量
        self._validate_variables()
        
        # 检查密钥泄露
        self._check_secret_leakage()
        
        # 执行连接测试
        self._run_connection_tests()
        
        return self.issues
    
    def _validate_variables(self):
        """验证环境变量"""
        for var_name, var_def in self.variables.items():
            value = os.getenv(var_name)
            
            # 检查必需变量
            if var_def.required and not value and not var_def.default:
                self.add_issue(
                    ValidationLevel.ERROR,
                    var_name,
                    f"必需的环境变量未设置: {var_name}",
                    f"请设置 {var_name} 环境变量"
                )
                continue
            
            # 使用默认值
            if not value and var_def.default:
                value = var_def.default
            
            if value:
                # 类型验证
                validator = self.validation_rules.get(var_def.var_type)
                if validator:
                    if not validator(value, var_def):
                        return
                
                # 自定义模式验证
                if var_def.pattern:
                    if not re.match(var_def.pattern, value):
                        self.add_issue(
                            ValidationLevel.ERROR,
                            var_name,
                            f"变量值不匹配模式: {var_def.pattern}",
                            f"确保 {var_name} 符合格式要求"
                        )
                
                # 长度验证
                if var_def.min_length and len(value) < var_def.min_length:
                    self.add_issue(
                        ValidationLevel.ERROR,
                        var_name,
                        f"变量值长度不足: 最小长度 {var_def.min_length}"
                    )
                
                if var_def.max_length and len(value) > var_def.max_length:
                    self.add_issue(
                        ValidationLevel.ERROR,
                        var_name,
                        f"变量值长度超限: 最大长度 {var_def.max_length}"
                    )
                
                # 允许值验证
                if var_def.allowed_values and value not in var_def.allowed_values:
                    self.add_issue(
                        ValidationLevel.ERROR,
                        var_name,
                        f"变量值不在允许范围内: {', '.join(var_def.allowed_values)}"
                    )
                
                # 依赖验证
                if var_def.depends_on:
                    for dep_var in var_def.depends_on:
                        if not os.getenv(dep_var):
                            self.add_issue(
                                ValidationLevel.WARNING,
                                var_name,
                                f"依赖变量未设置: {dep_var}"
                            )
    
    def _validate_string(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证字符串"""
        if not isinstance(value, str):
            self.add_issue(ValidationLevel.ERROR, var_def.name, "变量值必须是字符串")
            return False
        return True
    
    def _validate_integer(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证整数"""
        try:
            int(value)
            return True
        except ValueError:
            self.add_issue(ValidationLevel.ERROR, var_def.name, "变量值必须是整数")
            return False
    
    def _validate_boolean(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证布尔值"""
        valid_values = ['true', 'false', '1', '0', 'yes', 'no', 'on', 'off']
        if value.lower() not in valid_values:
            self.add_issue(
                ValidationLevel.ERROR,
                var_def.name,
                f"变量值必须是布尔值: {', '.join(valid_values)}"
            )
            return False
        return True
    
    def _validate_url(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证URL"""
        url_pattern = re.compile(
            r'^https?://'  # http:// or https://
            r'(?:(?:[A-Z0-9](?:[A-Z0-9-]{0,61}[A-Z0-9])?\.)+[A-Z]{2,6}\.?|'  # domain...
            r'localhost|'  # localhost...
            r'\d{1,3}\.\d{1,3}\.\d{1,3}\.\d{1,3})'  # ...or ip
            r'(?::\d+)?'  # optional port
            r'(?:/?|[/?]\S+)$', re.IGNORECASE)
        
        if not url_pattern.match(value):
            self.add_issue(ValidationLevel.ERROR, var_def.name, "变量值必须是有效的URL")
            return False
        return True
    
    def _validate_email(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证邮箱"""
        email_pattern = re.compile(r'^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$')
        if not email_pattern.match(value):
            self.add_issue(ValidationLevel.ERROR, var_def.name, "变量值必须是有效的邮箱地址")
            return False
        return True
    
    def _validate_path(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证路径"""
        path = Path(value)
        if not path.exists():
            self.add_issue(
                ValidationLevel.WARNING,
                var_def.name,
                f"路径不存在: {value}",
                "请检查路径是否正确"
            )
        return True
    
    def _validate_json(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证JSON"""
        try:
            json.loads(value)
            return True
        except json.JSONDecodeError:
            self.add_issue(ValidationLevel.ERROR, var_def.name, "变量值必须是有效的JSON")
            return False
    
    def _validate_list(self, value: str, var_def: EnvironmentVariable) -> bool:
        """验证列表"""
        # 支持逗号分隔的列表
        items = [item.strip() for item in value.split(',')]
        if not items:
            self.add_issue(ValidationLevel.ERROR, var_def.name, "变量值不能为空列表")
            return False
        return True
    
    def _check_secret_leakage(self):
        """检查密钥泄露"""
        # 扫描代码文件中的硬编码密钥
        sensitive_patterns = [
            r'password\s*=\s*["\'][^"\']+["\']',
            r'secret\s*=\s*["\'][^"\']+["\']',
            r'api_key\s*=\s*["\'][^"\']+["\']',
            r'token\s*=\s*["\'][^"\']+["\']',
            r'aws_access_key_id\s*=\s*["\'][^"\']+["\']',
            r'aws_secret_access_key\s*=\s*["\'][^"\']+["\']'
        ]
        
        # 扫描常见代码文件
        code_extensions = ['.py', '.js', '.ts', '.java', '.go', '.rb', '.php']
        current_dir = Path('.')
        
        for ext in code_extensions:
            for file_path in current_dir.rglob(f'*{ext}'):
                if self._should_ignore_file(file_path):
                    continue
                
                try:
                    with open(file_path, 'r', encoding='utf-8') as f:
                        content = f.read()
                    
                    for pattern in sensitive_patterns:
                        matches = re.finditer(pattern, content, re.IGNORECASE)
                        for match in matches:
                            line_num = content[:match.start()].count('\n') + 1
                            self.add_issue(
                                ValidationLevel.ERROR,
                                "security",
                                f"发现硬编码敏感信息: {file_path}:{line_num}",
                                "请使用环境变量存储敏感信息"
                            )
                
                except Exception:
                    continue
    
    def _should_ignore_file(self, file_path: Path) -> bool:
        """判断是否应该忽略文件"""
        ignore_dirs = ['.git', '__pycache__', 'node_modules', '.vscode', '.idea']
        ignore_files = ['.env.example', '.env.template']
        
        # 检查目录
        for ignore_dir in ignore_dirs:
            if ignore_dir in file_path.parts:
                return True
        
        # 检查文件名
        if file_path.name in ignore_files:
            return True
        
        return False
    
    def _run_connection_tests(self):
        """执行连接测试"""
        for test in self.connection_tests:
            try:
                if test.test_type == 'database':
                    self._test_database_connection(test)
                elif test.test_type == 'api':
                    self._test_api_connection(test)
                elif test.test_type == 'tcp':
                    self._test_tcp_connection(test)
                elif test.test_type == 'http':
                    self._test_http_connection(test)
                else:
                    self.add_issue(
                        ValidationLevel.WARNING,
                        test.name,
                        f"不支持的连接测试类型: {test.test_type}"
                    )
            
            except Exception as e:
                level = ValidationLevel.ERROR if test.required else ValidationLevel.WARNING
                self.add_issue(
                    level,
                    test.name,
                    f"连接测试失败: {e}",
                    "请检查网络连接和配置"
                )
    
    def _test_database_connection(self, test: ConnectionTest):
        """测试数据库连接"""
        config = test.config
        db_type = config.get('type', 'postgresql')
        host = config.get('host', 'localhost')
        port = config.get('port', 5432)
        database = config.get('database')
        username = config.get('username')
        password = config.get('password')
        
        # 简单的TCP连接测试
        sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        sock.settimeout(test.timeout)
        
        try:
            result = sock.connect_ex((host, port))
            if result == 0:
                self.add_issue(
                    ValidationLevel.INFO,
                    test.name,
                    f"数据库连接成功: {host}:{port}"
                )
            else:
                self.add_issue(
                    ValidationLevel.ERROR,
                    test.name,
                    f"无法连接到数据库: {host}:{port}",
                    "请检查数据库服务是否运行"
                )
        finally:
            sock.close()
    
    def _test_api_connection(self, test: ConnectionTest):
        """测试API连接"""
        config = test.config
        url = config.get('url')
        method = config.get('method', 'GET')
        headers = config.get('headers', {})
        timeout = test.timeout
        
        try:
            response = requests.request(method, url, headers=headers, timeout=timeout)
            
            if response.status_code < 400:
                self.add_issue(
                    ValidationLevel.INFO,
                    test.name,
                    f"API连接成功: {url} (状态码: {response.status_code})"
                )
            else:
                self.add_issue(
                    ValidationLevel.ERROR,
                    test.name,
                    f"API返回错误状态码: {response.status_code}",
                    "请检查API端点是否正确"
                )
        
        except requests.exceptions.RequestException as e:
            self.add_issue(
                ValidationLevel.ERROR,
                test.name,
                f"API连接失败: {e}",
                "请检查URL和网络连接"
            )
    
    def _test_tcp_connection(self, test: ConnectionTest):
        """测试TCP连接"""
        config = test.config
        host = config.get('host')
        port = config.get('port')
        
        sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        sock.settimeout(test.timeout)
        
        try:
            result = sock.connect_ex((host, port))
            if result == 0:
                self.add_issue(
                    ValidationLevel.INFO,
                    test.name,
                    f"TCP连接成功: {host}:{port}"
                )
            else:
                self.add_issue(
                    ValidationLevel.ERROR,
                    test.name,
                    f"TCP连接失败: {host}:{port}",
                    "请检查服务是否运行"
                )
        finally:
            sock.close()
    
    def _test_http_connection(self, test: ConnectionTest):
        """测试HTTP连接"""
        config = test.config
        url = config.get('url')
        timeout = test.timeout
        
        try:
            response = requests.get(url, timeout=timeout)
            
            if response.status_code < 400:
                self.add_issue(
                    ValidationLevel.INFO,
                    test.name,
                    f"HTTP连接成功: {url} (状态码: {response.status_code})"
                )
            else:
                self.add_issue(
                    ValidationLevel.WARNING,
                    test.name,
                    f"HTTP返回状态码: {response.status_code}"
                )
        
        except requests.exceptions.RequestException as e:
            self.add_issue(
                ValidationLevel.ERROR,
                test.name,
                f"HTTP连接失败: {e}"
            )
    
    def generate_report(self) -> Dict:
        """生成验证报告"""
        # 执行验证
        self.validate_environment()
        
        # 统计信息
        error_count = len([i for i in self.issues if i.level == ValidationLevel.ERROR])
        warning_count = len([i for i in self.issues if i.level == ValidationLevel.WARNING])
        info_count = len([i for i in self.issues if i.level == ValidationLevel.INFO])
        
        # 按级别分组
        issues_by_level = {
            ValidationLevel.ERROR: [i for i in self.issues if i.level == ValidationLevel.ERROR],
            ValidationLevel.WARNING: [i for i in self.issues if i.level == ValidationLevel.WARNING],
            ValidationLevel.INFO: [i for i in self.issues if i.level == ValidationLevel.INFO]
        }
        
        return {
            'summary': {
                'total_issues': len(self.issues),
                'error_count': error_count,
                'warning_count': warning_count,
                'info_count': info_count,
                'validation_time': datetime.now().isoformat()
            },
            'issues': [
                {
                    'level': issue.level.value,
                    'variable': issue.variable,
                    'message': issue.message,
                    'suggestion': issue.suggestion,
 
