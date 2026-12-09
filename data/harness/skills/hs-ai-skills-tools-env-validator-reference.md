---
disable-model-invocation: true
name: hs-ai-skills-tools-env-validator-reference
description: "环境变量验证器参考文档｜# 环境变量验证器参考文档"
metadata:
  tags: "环境变量验证器参考文档,ai-skills,tools,env-validator,reference,md"
  category: "ai-skills"
---

# 环境变量验证器参考文档

## 环境变量验证器概述

### 什么是环境变量验证器
环境变量验证器是一个专门用于验证和管理应用程序环境变量的工具。该工具支持多种变量类型、验证规则、环境配置和错误处理，提供完整的变量定义、验证、报告和集成功能，帮助开发团队确保环境配置的正确性、安全性和一致性。

### 主要功能
- **变量定义**: 支持多种变量类型和约束定义
- **验证规则**: 提供基础验证、业务验证和安全验证
- **环境管理**: 支持多环境配置和环境特定验证
- **错误处理**: 完善的错误分类、处理和通知机制
- **报告生成**: 生成详细的验证报告和修复建议
- **集成能力**: 与CI/CD流程和应用框架无缝集成

## 环境变量验证引擎

### 验证器核心
```python
# env_validator.py
import os
import re
import json
import yaml
from typing import Dict, List, Any, Optional, Union, Callable
from dataclasses import dataclass, asdict, field
from enum import Enum
from pathlib import Path
import logging
from datetime import datetime

class VariableType(Enum):
    STRING = "string"
    NUMBER = "number"
    BOOLEAN = "boolean"
    ARRAY = "array"
    OBJECT = "object"
    EMAIL = "email"
    URL = "url"
    IP = "ip"
    JSON = "json"

class ValidationLevel(Enum):
    FATAL = "fatal"
    ERROR = "error"
    WARNING = "warning"
    INFO = "info"

class EnvironmentType(Enum):
    DEVELOPMENT = "development"
    TESTING = "testing"
    STAGING = "staging"
    PRODUCTION = "production"

@dataclass
class ValidationRule:
    name: str
    validator: Callable[[Any], bool]
    message: str
    level: ValidationLevel = ValidationLevel.ERROR
    enabled: bool = True

@dataclass
class VariableConstraint:
    min_length: Optional[int] = None
    max_length: Optional[int] = None
    min_value: Optional[Union[int, float]] = None
    max_value: Optional[Union[int, float]] = None
    pattern: Optional[str] = None
    allowed_values: Optional[List[Any]] = None
    forbidden_values: Optional[List[Any]] = None
    required: bool = True

@dataclass
class EnvironmentVariable:
    name: str
    var_type: VariableType
    description: str = ""
    default_value: Optional[str] = None
    constraint: Optional[VariableConstraint] = None
    validation_rules: List[ValidationRule] = field(default_factory=list)
    environments: List[EnvironmentType] = field(default_factory=list)
    is_sensitive: bool = False

@dataclass
class ValidationResult:
    variable_name: str
    is_valid: bool
    value: Optional[Any] = None
    errors: List[str] = field(default_factory=list)
    warnings: List[str] = field(default_factory=list)
    info: List[str] = field(default_factory=list)

@dataclass
class ValidationReport:
    total_variables: int
    valid_variables: int
    invalid_variables: int
    warnings_count: int
    errors_count: int
    fatal_count: int
    results: List[ValidationResult]
    execution_time: float
    timestamp: datetime
    environment: EnvironmentType

class EnvironmentValidator:
    def __init__(self):
        self.variables: Dict[str, EnvironmentVariable] = {}
        self.custom_validators: Dict[str, Callable] = {}
        self.logger = logging.getLogger(__name__)
        self._register_builtin_validators()
    
    def _register_builtin_validators(self):
        """注册内置验证器"""
        self.custom_validators.update({
            'email': self._validate_email,
            'url': self._validate_url,
            'ip': self._validate_ip,
            'json': self._validate_json,
            'port': self._validate_port,
            'database_url': self._validate_database_url
        })
    
    def add_variable(self, variable: EnvironmentVariable):
        """添加环境变量定义"""
        self.variables[variable.name] = variable
        self.logger.info(f"添加环境变量: {variable.name}")
    
    def remove_variable(self, variable_name: str):
        """移除环境变量定义"""
        if variable_name in self.variables:
            del self.variables[variable_name]
            self.logger.info(f"移除环境变量: {variable_name}")
    
    def add_custom_validator(self, name: str, validator: Callable[[Any], bool]):
        """添加自定义验证器"""
        self.custom_validators[name] = validator
        self.logger.info(f"添加自定义验证器: {name}")
    
    def validate_environment(self, environment: EnvironmentType = EnvironmentType.DEVELOPMENT,
                           env_vars: Optional[Dict[str, str]] = None) -> ValidationReport:
        """验证环境变量"""
        start_time = datetime.now()
        
        if env_vars is None:
            env_vars = dict(os.environ)
        
        results = []
        
        for var_name, variable in self.variables.items():
            # 检查变量是否适用于当前环境
            if variable.environments and environment not in variable.environments:
                continue
            
            result = self._validate_variable(variable, env_vars, environment)
            results.append(result)
        
        # 统计结果
        total_vars = len(results)
        valid_vars = sum(1 for r in results if r.is_valid)
        invalid_vars = total_vars - valid_vars
        warnings_count = sum(len(r.warnings) for r in results)
        errors_count = sum(len(r.errors) for r in results)
        fatal_count = sum(1 for r in results if any("FATAL" in error for error in r.errors))
        
        execution_time = (datetime.now() - start_time).total_seconds()
        
        report = ValidationReport(
            total_variables=total_vars,
            valid_variables=valid_vars,
            invalid_variables=invalid_vars,
            warnings_count=warnings_count,
            errors_count=errors_count,
            fatal_count=fatal_count,
            results=results,
            execution_time=execution_time,
            timestamp=start_time,
            environment=environment
        )
        
        self.logger.info(f"环境验证完成: {valid_vars}/{total_vars} 通过, 耗时 {execution_time:.2f}s")
        return report
    
    def _validate_variable(self, variable: EnvironmentVariable, 
                          env_vars: Dict[str, str], 
                          environment: EnvironmentType) -> ValidationResult:
        """验证单个变量"""
        result = ValidationResult(variable_name=variable.name, is_valid=True)
        
        # 获取变量值
        value = env_vars.get(variable.name, variable.default_value)
        
        if value is None:
            if variable.constraint and variable.constraint.required:
                result.errors.append(f"必需的环境变量 '{variable.name}' 未设置")
                result.is_valid = False
            return result
        
        result.value = value
        
        # 类型验证
        type_error = self._validate_type(value, variable.var_type)
        if type_error:
            result.errors.append(type_error)
            result.is_valid = False
        
        # 约束验证
        if variable.constraint:
            constraint_errors = self._validate_constraints(value, variable.constraint)
            result.errors.extend(constraint_errors)
            if constraint_errors:
                result.is_valid = False
        
        # 自定义验证规则
        for rule in variable.validation_rules:
            if not rule.enabled:
                continue
            
            try:
                if rule.validator(value):
                    if rule.level == ValidationLevel.INFO:
                        result.info.append(rule.message)
                    elif rule.level == ValidationLevel.WARNING:
                        result.warnings.append(rule.message)
                else:
                    if rule.level == ValidationLevel.FATAL:
                        result.errors.append(f"[FATAL] {rule.message}")
                        result.is_valid = False
                    elif rule.level == ValidationLevel.ERROR:
                        result.errors.append(rule.message)
                        result.is_valid = False
                    elif rule.level == ValidationLevel.WARNING:
                        result.warnings.append(rule.message)
                    elif rule.level == ValidationLevel.INFO:
                        result.info.append(rule.message)
            except Exception as e:
                result.errors.append(f"验证器 '{rule.name}' 执行失败: {e}")
                result.is_valid = False
        
        return result
    
    def _validate_type(self, value: str, var_type: VariableType) -> Optional[str]:
        """验证变量类型"""
        try:
            if var_type == VariableType.STRING:
                return None  # 字符串总是有效的
            elif var_type == VariableType.NUMBER:
                float(value)
            elif var_type == VariableType.BOOLEAN:
                if value.lower() not in ['true', 'false', '1', '0', 'yes', 'no', 'on', 'off']:
                    return f"值 '{value}' 不是有效的布尔值"
            elif var_type == VariableType.ARRAY:
                json.loads(value)  # 验证是否为有效的JSON数组
            elif var_type == VariableType.OBJECT:
                json.loads(value)  # 验证是否为有效的JSON对象
            elif var_type in [VariableType.EMAIL, VariableType.URL, VariableType.IP, VariableType.JSON]:
                validator_name = var_type.value
                if validator_name in self.custom_validators:
                    if not self.custom_validators[validator_name](value):
                        return f"值 '{value}' 不是有效的{var_type.value}"
            return None
        except (ValueError, json.JSONDecodeError) as e:
            return f"值 '{value}' 不是有效的{var_type.value}: {e}"
    
    def _validate_constraints(self, value: str, constraint: VariableConstraint) -> List[str]:
        """验证约束条件"""
        errors = []
        
        # 长度约束
        if constraint.min_length is not None and len(value) < constraint.min_length:
            errors.append(f"值长度 {len(value)} 小于最小长度 {constraint.min_length}")
        
        if constraint.max_length is not None and len(value) > constraint.max_length:
            errors.append(f"值长度 {len(value)} 大于最大长度 {constraint.max_length}")
        
        # 数值约束
        if constraint.min_value is not None or constraint.max_value is not None:
            try:
                num_value = float(value)
                if constraint.min_value is not None and num_value < constraint.min_value:
                    errors.append(f"值 {num_value} 小于最小值 {constraint.min_value}")
                if constraint.max_value is not None and num_value > constraint.max_value:
                    errors.append(f"值 {num_value} 大于最大值 {constraint.max_value}")
            except ValueError:
                pass  # 类型错误已在类型验证中处理
        
        # 正则表达式约束
        if constraint.pattern:
            if not re.match(constraint.pattern, value):
                errors.append(f"值 '{value}' 不匹配模式 '{constraint.pattern}'")
        
        # 允许值约束
        if constraint.allowed_values and value not in constraint.allowed_values:
            errors.append(f"值 '{value}' 不在允许的值列表中: {constraint.allowed_values}")
        
        # 禁止值约束
        if constraint.forbidden_values and value in constraint.forbidden_values:
            errors.append(f"值 '{value}' 在禁止的值列表中: {constraint.forbidden_values}")
        
        return errors
    
    def _validate_email(self, value: str) -> bool:
        """验证邮箱格式"""
        pattern = r'^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$'
        return re.match(pattern, value) is not None
    
    def _validate_url(self, value: str) -> bool:
        """验证URL格式"""
        pattern = r'^https?://(?:[-\w.])+(?:[:\d]+)?(?:/(?:[\w/_.])*(?:\?(?:[\w&=%.])*)?(?:#(?:\w*))?)?$'
        return re.match(pattern, value) is not None
    
    def _validate_ip(self, value: str) -> bool:
        """验证IP地址格式"""
        import ipaddress
        try:
            ipaddress.ip_address(value)
            return True
        except ValueError:
            return False
    
    def _validate_json(self, value: str) -> bool:
        """验证JSON格式"""
        try:
            json.loads(value)
            return True
        except json.JSONDecodeError:
            return False
    
    def _validate_port(self, value: str) -> bool:
        """验证端口号"""
        try:
            port = int(value)
            return 1 <= port <= 65535
        except ValueError:
            return False
    
    def _validate_database_url(self, value: str) -> bool:
        """验证数据库URL格式"""
        pattern = r'^[a-zA-Z]+://[a-zA-Z0-9:_-]+@[a-zA-Z0-9.-]+:[0-9]+/[a-zA-Z0-9_-]+$'
        return re.match(pattern, value) is not None
    
    def load_config_from_file(self, config_path: str):
        """从文件加载配置"""
        config_file = Path(config_path)
        
        if not config_file.exists():
            raise FileNotFoundError(f"配置文件不存在: {config_path}")
        
        with open(config_file, 'r', encoding='utf-8') as f:
            if config_file.suffix.lower() in ['.yaml', '.yml']:
                config = yaml.safe_load(f)
            elif config_file.suffix.lower() == '.json':
                config = json.load(f)
            else:
                raise ValueError(f"不支持的配置文件格式: {config_file.suffix}")
        
        # 解析配置
        self._parse_config(config)
        self.logger.info(f"配置文件已加载: {config_path}")
    
    def _parse_config(self, config: Dict[str, Any]):
        """解析配置"""
        variables_config = config.get('variables', {})
        
        for var_name, var_config in variables_config.items():
            # 解析变量类型
            var_type_str = var_config.get('type', 'string')
            var_type = VariableType(var_type_str)
            
            # 解析约束
            constraint_config = var_config.get('constraint', {})
            constraint = VariableConstraint(
                min_length=constraint_config.get('min_length'),
                max_length=constraint_config.get('max_length'),
                min_value=constraint_config.get('min_value'),
                max_value=constraint_config.get('max_value'),
                pattern=constraint_config.get('pattern'),
                allowed_values=constraint_config.get('allowed_values'),
                forbidden_values=constraint_config.get('forbidden_values'),
                required=constraint_config.get('required', True)
            )
            
            # 解析验证规则
            validation_rules = []
            rules_config = var_config.get('validation_rules', [])
            for rule_config in rules_config:
                rule_name = rule_config.get('name')
                if rule_name in self.custom_validators:
                    rule = ValidationRule(
                        name=rule_name,
                        validator=self.custom_validators[rule_name],
                        message=rule_config.get('message', f'{rule_name}验证失败'),
                        level=ValidationLevel(rule_config.get('level', 'error')),
                        enabled=rule_config.get('enabled', True)
                    )
                    validation_rules.append(rule)
            
            # 解析环境
            environments = []
            env_config = var_config.get('environments', [])
            for env_str in env_config:
                environments.append(EnvironmentType(env_str))
            
            # 创建变量
            variable = EnvironmentVariable(
                name=var_name,
                var_type=var_type,
                description=var_config.get('description', ''),
                default_value=var_config.get('default_value'),
                constraint=constraint,
                validation_rules=validation_rules,
                environments=environments,
                is_sensitive=var_config.get('is_sensitive', False)
            )
            
            self.add_variable(variable)
    
    def generate_report(self, report: ValidationReport, output_format: str = "json") -> str:
        """生成验证报告"""
        if output_format.lower() == "json":
            return self._generate_json_report(report)
        elif output_format.lower() == "html":
            return self._generate_html_report(report)
        elif output_format.lower() == "markdown":
            return self._generate_markdown_report(report)
        else:
            raise ValueError(f"不支持的报告格式: {output_format}")
    
    def _generate_json_report(self, report: ValidationReport) -> str:
        """生成JSON报告"""
        report_data = {
            'summary': {
                'total_variables': report.total_variables,
                'valid_variables': report.valid_variables,
                'invalid_variables': report.invalid_variables,
                'warnings_count': report.warnings_count,
                'errors_count': report.errors_count,
                'fatal_count': report.fatal_count,
                'execution_time': report.execution_time,
                'timestamp': report.timestamp.isoformat(),
                'environment': report.environment.value
            },
            'results': []
        }
        
        for result in report.results:
            result_data = {
                'variable_name': result.variable_name,
                'is_valid': result.is_valid,
                'value': result.value,
                'errors': result.errors,
                'warnings': result.warnings,
                'info': result.info
            }
            report_data['results'].append(result_data)
        
        return json.dumps(report_data, indent=2, ensure_ascii=False)
    
    def _generate_html_report(self, report: ValidationReport) -> str:
        """生成HTML报告"""
        html_template = """
<!DOCTYPE html>
<html>
<head>
    <title>环境变量验证报告</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .header { background-color: #f5f5f5; padding: 20px; border-radius: 5px; }
        .summary { margin: 20px 0; }
        .success { color: #28a745; }
        .error { color: #dc3545; }
        .warning { color: #ffc107; }
        .info { color: #17a2b8; }
        .variable { border: 1px solid #ddd; margin: 10px 0; padding: 15px; border-radius: 5px; }
        .valid { border-left: 5px solid #28a745; }
        .invalid { border-left: 5px solid #dc3545; }
        .code { background-color: #f5f5f5; padding: 10px; font-family: monospace; margin: 10px 0; }
    </style>
</head>
<body>
    <div class="header">
        <h1>环境变量验证报告</h1>
        <p>环境: {environment}</p>
        <p>验证时间: {timestamp}</p>
        <p>执行时间: {execution_time:.2f}秒</p>
    </div>
    
    <div class="summary">
        <h2>验证摘要</h2>
        <p>总变量数: <span class="info">{total_variables}</span></p>
        <p>有效变量: <span class="success">{valid_variables}</span></p>
        <p>无效变量: <span class="error">{invalid_variables}</span></p>
        <p>警告数: <span class="warning">{warnings_count}</span></p>
        <p>错误数: <span class="error">{errors_count}</span></p>
        <p>致命错误: <span class="error">{fatal_count}</span></p>
    </div>
    
    <div class="variables">
        <h2>变量详情</h2>
        {variable_list}
    </div>
</body>
</html>
        """
        
        variable_html = ""
        for result in report.results:
            css_class = "valid" if result.is_valid else "invalid"
            
            errors_html = ""
            if result.errors:
                errors_html = "<h4>错误:</h4><ul>"
                for error in result.errors:
                    errors_html += f"<li class='error'>{error}</li>"
                errors_html += "</ul>"
            
            warnings_html = ""
            if result.warnings:
                warnings_html = "<h4>警告:</h4><ul>"
                for warning in result.warnings:
                    warnings_html += f"<li class='warning'>{warning}</li>"
                warnings_html += "</ul>"
            
            info_html = ""
            if result.info:
                info_html = "<h4>信息:</h4><ul>"
                for info_item in result.info:
                    info_html += f"<li class='info'>{info_item}</li>"
                info_html += "</ul>"
            
            variable_html += f"""
        <div class="variable {css_class}">
            <h3>{result.variable_name}</h3>
            <p><strong>状态:</strong> {'通过' if result.is_valid else '失败'}</p>
            <p><strong>值:</strong> <span class="code">{result.value or '未设置'}</span></p>
            {errors_html}
            {warnings_html}
            {info_html}
        </div>
            """
        
        return html_template.format(
            env
