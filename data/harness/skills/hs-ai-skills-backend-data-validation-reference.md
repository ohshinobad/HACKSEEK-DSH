---
disable-model-invocation: true
name: hs-ai-skills-backend-data-validation-reference
description: "数据验证参考文档｜# 数据验证参考文档"
metadata:
  tags: "数据验证参考文档,ai-skills,backend,data-validation,reference,md"
  category: "ai-skills"
---

# 数据验证参考文档

## 数据验证概述

### 什么是数据验证
数据验证是一种确保数据完整性、准确性和安全性的技术手段，通过定义和执行各种验证规则来检查输入数据是否符合预期的格式、类型和业务逻辑要求。该技能涵盖了多种数据类型验证、复杂对象验证、自定义验证规则、错误处理、性能优化和安全防护等功能，帮助开发者构建可靠、高效、安全的数据验证系统。

### 主要功能
- **多类型数据验证**: 支持字符串、数值、日期、布尔值、数组、对象等多种数据类型验证
- **验证规则引擎**: 提供条件验证、跨字段验证、自定义验证等灵活的验证规则
- **错误处理机制**: 包含详细的错误消息、多级错误分类和异常处理
- **性能优化**: 支持并发验证、缓存策略、快速失败等性能优化技术
- **安全防护**: 提供SQL注入、XSS攻击等安全威胁检测和防护

## 数据验证引擎核心

### 验证管理器
```python
# data_validation.py
import re
import json
import logging
import threading
from typing import Dict, List, Any, Optional, Union, Callable, Type
from dataclasses import dataclass, field
from enum import Enum
from datetime import datetime, date, time
from abc import ABC, abstractmethod
import hashlib
import time

class ValidationType(Enum):
    STRING = "string"
    INTEGER = "integer"
    FLOAT = "float"
    BOOLEAN = "boolean"
    DATE = "date"
    TIME = "time"
    DATETIME = "datetime"
    ARRAY = "array"
    OBJECT = "object"
    FILE = "file"
    EMAIL = "email"
    PHONE = "phone"
    URL = "url"

class ValidationLevel(Enum):
    ERROR = "error"
    WARNING = "warning"
    INFO = "info"

class ValidationOperator(Enum):
    EQUAL = "=="
    NOT_EQUAL = "!="
    GREATER = ">"
    GREATER_EQUAL = ">="
    LESS = "<"
    LESS_EQUAL = "<="
    CONTAINS = "contains"
    NOT_CONTAINS = "not_contains"
    REGEX = "regex"
    IN = "in"
    NOT_IN = "not_in"

@dataclass
class ValidationRule:
    name: str
    field: str
    type: ValidationType
    required: bool = True
    conditions: List[Dict[str, Any]] = field(default_factory=list)
    custom_validator: Optional[Callable] = None
    error_message: str = "验证失败"
    error_level: ValidationLevel = ValidationLevel.ERROR
    priority: int = 0

@dataclass
class ValidationError:
    field: str
    rule: str
    message: str
    level: ValidationLevel
    value: Any = None
    timestamp: datetime = field(default_factory=datetime.now)

@dataclass
class ValidationResult:
    is_valid: bool
    errors: List[ValidationError] = field(default_factory=list)
    warnings: List[ValidationError] = field(default_factory=list)
    info: List[ValidationError] = field(default_factory=list)
    execution_time: float = 0.0
    validated_fields: List[str] = field(default_factory=list)

@dataclass
class ValidationConfig:
    # 基础配置
    strict_mode: bool = True
    fast_fail: bool = False
    parallel_validation: bool = True
    max_workers: int = 4
    
    # 缓存配置
    enable_cache: bool = True
    cache_size: int = 1000
    cache_ttl: int = 300
    
    # 安全配置
    enable_security_checks: bool = True
    sql_injection_check: bool = True
    xss_check: bool = True
    
    # 性能配置
    timeout: float = 30.0
    batch_size: int = 100
    
    # 日志配置
    enable_logging: bool = True
    log_level: str = "INFO"

class Validator(ABC):
    """验证器抽象基类"""
    
    @abstractmethod
    def validate(self, value: Any, rule: ValidationRule) -> Optional[ValidationError]:
        pass

class StringValidator(Validator):
    """字符串验证器"""
    
    def validate(self, value: Any, rule: ValidationRule) -> Optional[ValidationError]:
        if not isinstance(value, str):
            return ValidationError(
                field=rule.field,
                rule=rule.name,
                message=f"{rule.field}必须是字符串类型",
                level=ValidationLevel.ERROR,
                value=value
            )
        
        # 长度验证
        for condition in rule.conditions:
            if condition.get('type') == 'length':
                min_length = condition.get('min_length')
                max_length = condition.get('max_length')
                exact_length = condition.get('exact_length')
                
                if exact_length is not None and len(value) != exact_length:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}长度必须为{exact_length}个字符",
                        level=rule.error_level,
                        value=value
                    )
                
                if min_length is not None and len(value) < min_length:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}长度不能少于{min_length}个字符",
                        level=rule.error_level,
                        value=value
                    )
                
                if max_length is not None and len(value) > max_length:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}长度不能超过{max_length}个字符",
                        level=rule.error_level,
                        value=value
                    )
        
        # 格式验证
        for condition in rule.conditions:
            if condition.get('type') == 'format':
                format_type = condition.get('format_type')
                custom_pattern = condition.get('custom_pattern')
                
                if format_type == 'email':
                    pattern = r'^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$'
                elif format_type == 'phone':
                    pattern = r'^1[3-9]\d{9}$'
                elif format_type == 'url':
                    pattern = r'^https?://[^\s/$.?#].[^\s]*$'
                elif custom_pattern:
                    pattern = custom_pattern
                else:
                    continue
                
                if not re.match(pattern, value):
                    format_name = {
                        'email': '邮箱',
                        'phone': '手机号',
                        'url': 'URL'
                    }.get(format_type, '指定格式')
                    
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}必须是有效的{format_name}格式",
                        level=rule.error_level,
                        value=value
                    )
        
        # 字符限制验证
        for condition in rule.conditions:
            if condition.get('type') == 'character_set':
                allowed_chars = condition.get('allowed_chars')
                disallowed_chars = condition.get('disallowed_chars')
                
                if allowed_chars:
                    for char in value:
                        if char not in allowed_chars:
                            return ValidationError(
                                field=rule.field,
                                rule=rule.name,
                                message=f"{rule.field}包含不允许的字符: {char}",
                                level=rule.error_level,
                                value=value
                            )
                
                if disallowed_chars:
                    for char in value:
                        if char in disallowed_chars:
                            return ValidationError(
                                field=rule.field,
                                rule=rule.name,
                                message=f"{rule.field}包含禁止的字符: {char}",
                                level=rule.error_level,
                                value=value
                            )
        
        return None

class NumberValidator(Validator):
    """数值验证器"""
    
    def validate(self, value: Any, rule: ValidationRule) -> Optional[ValidationError]:
        # 类型检查
        if rule.type == ValidationType.INTEGER:
            if not isinstance(value, int) or isinstance(value, bool):
                return ValidationError(
                    field=rule.field,
                    rule=rule.name,
                    message=f"{rule.field}必须是整数类型",
                    level=ValidationLevel.ERROR,
                    value=value
                )
        elif rule.type == ValidationType.FLOAT:
            if not isinstance(value, (int, float)) or isinstance(value, bool):
                return ValidationError(
                    field=rule.field,
                    rule=rule.name,
                    message=f"{rule.field}必须是数值类型",
                    level=ValidationLevel.ERROR,
                    value=value
                )
        
        # 范围验证
        for condition in rule.conditions:
            if condition.get('type') == 'range':
                min_value = condition.get('min_value')
                max_value = condition.get('max_value')
                include_min = condition.get('include_min', True)
                include_max = condition.get('include_max', True)
                
                if min_value is not None:
                    if include_min:
                        if value < min_value:
                            return ValidationError(
                                field=rule.field,
                                rule=rule.name,
                                message=f"{rule.field}不能小于{min_value}",
                                level=rule.error_level,
                                value=value
                            )
                    else:
                        if value <= min_value:
                            return ValidationError(
                                field=rule.field,
                                rule=rule.name,
                                message=f"{rule.field}必须大于{min_value}",
                                level=rule.error_level,
                                value=value
                            )
                
                if max_value is not None:
                    if include_max:
                        if value > max_value:
                            return ValidationError(
                                field=rule.field,
                                rule=rule.name,
                                message=f"{rule.field}不能大于{max_value}",
                                level=rule.error_level,
                                value=value
                            )
                    else:
                        if value >= max_value:
                            return ValidationError(
                                field=rule.field,
                                rule=rule.name,
                                message=f"{rule.field}必须小于{max_value}",
                                level=rule.error_level,
                                value=value
                            )
        
        # 精度验证（浮点数）
        if rule.type == ValidationType.FLOAT:
            for condition in rule.conditions:
                if condition.get('type') == 'precision':
                    decimal_places = condition.get('decimal_places')
                    if decimal_places is not None:
                        str_value = str(value)
                        if '.' in str_value:
                            actual_decimal_places = len(str_value.split('.')[1])
                            if actual_decimal_places > decimal_places:
                                return ValidationError(
                                    field=rule.field,
                                    rule=rule.name,
                                    message=f"{rule.field}小数位数不能超过{decimal_places}位",
                                    level=rule.error_level,
                                    value=value
                                )
        
        return None

class DateValidator(Validator):
    """日期验证器"""
    
    def validate(self, value: Any, rule: ValidationRule) -> Optional[ValidationError]:
        # 类型检查和转换
        if isinstance(value, str):
            # 格式验证
            for condition in rule.conditions:
                if condition.get('type') == 'format':
                    format_type = condition.get('format_type')
                    custom_format = condition.get('custom_format')
                    
                    if format_type == 'YYYY-MM-DD':
                        date_format = '%Y-%m-%d'
                    elif format_type == 'DD/MM/YYYY':
                        date_format = '%d/%m/%Y'
                    elif format_type == 'MM/DD/YYYY':
                        date_format = '%m/%d/%Y'
                    elif custom_format:
                        date_format = custom_format
                    else:
                        date_format = '%Y-%m-%d'
                    
                    try:
                        value = datetime.strptime(value, date_format).date()
                    except ValueError:
                        return ValidationError(
                            field=rule.field,
                            rule=rule.name,
                            message=f"{rule.field}日期格式不正确，应为{format_type}",
                            level=rule.error_level,
                            value=value
                        )
                    break
            else:
                # 默认格式
                try:
                    value = datetime.strptime(value, '%Y-%m-%d').date()
                except ValueError:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}必须是有效的日期格式(YYYY-MM-DD)",
                        level=ValidationLevel.ERROR,
                        value=value
                    )
        
        if not isinstance(value, (date, datetime)):
            return ValidationError(
                field=rule.field,
                rule=rule.name,
                message=f"{rule.field}必须是日期类型",
                level=ValidationLevel.ERROR,
                value=value
            )
        
        # 范围验证
        for condition in rule.conditions:
            if condition.get('type') == 'date_range':
                min_date = condition.get('min_date')
                max_date = condition.get('max_date')
                
                if min_date:
                    if isinstance(min_date, str):
                        min_date = datetime.strptime(min_date, '%Y-%m-%d').date()
                    
                    if value < min_date:
                        return ValidationError(
                            field=rule.field,
                            rule=rule.name,
                            message=f"{rule.field}不能早于{min_date}",
                            level=rule.error_level,
                            value=value
                        )
                
                if max_date:
                    if isinstance(max_date, str):
                        max_date = datetime.strptime(max_date, '%Y-%m-%d').date()
                    
                    if value > max_date:
                        return ValidationError(
                            field=rule.field,
                            rule=rule.name,
                            message=f"{rule.field}不能晚于{max_date}",
                            level=rule.error_level,
                            value=value
                        )
        
        return None

class ArrayValidator(Validator):
    """数组验证器"""
    
    def validate(self, value: Any, rule: ValidationRule) -> Optional[ValidationError]:
        if not isinstance(value, (list, tuple)):
            return ValidationError(
                field=rule.field,
                rule=rule.name,
                message=f"{rule.field}必须是数组类型",
                level=ValidationLevel.ERROR,
                value=value
            )
        
        # 长度验证
        for condition in rule.conditions:
            if condition.get('type') == 'length':
                min_length = condition.get('min_length')
                max_length = condition.get('max_length')
                exact_length = condition.get('exact_length')
                
                if exact_length is not None and len(value) != exact_length:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}必须包含{exact_length}个元素",
                        level=rule.error_level,
                        value=value
                    )
                
                if min_length is not None and len(value) < min_length:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}至少需要{min_length}个元素",
                        level=rule.error_level,
                        value=value
                    )
                
                if max_length is not None and len(value) > max_length:
                    return ValidationError(
                        field=rule.field,
                        rule=rule.name,
                        message=f"{rule.field}最多只能有{max_length}个元素",
                        level=rule.error_level,
                        value=value
                    )
        
        # 唯一性验证
        for condition in rule.conditions:
            if condition.get('type') == 'uniqueness':
                unique_field = condition.get('unique_field')
                
                if unique_field:
                    # 检查对象数组中指定字段的唯一性
                    seen_values = set()
                    for item in value:
                        if isinstance(item, dict) and unique_field in item:
                            field_value = item[unique_field]
                            if field_value in seen_values:
                                return ValidationError(
                                    field=rule.field,
                                    rule=rule.name,
                                    message=f"{rule.field}中{unique_field}字段值必须唯一",
                                    level=rule.error_level,
                                    value=value
                                )
                            seen_values.add(field_value)
                else:
                    # 检查数组元素的唯一性
                    if len(set(value)) != len(value):
                        return ValidationError(
                            field=rule.field,
                            rule=rule.name,
                            message=f"{rule.field}中的元素必须唯一",
                            level=rule.error_level,
                            value=value
                        )
        
        return None

class ObjectValidator(Validator):
    """对象验证器"""
    
    def validate(self, value: Any, rule: ValidationRule) -> Optional[ValidationError]:
        if not isinstance(value, dict):
            return ValidationError(
                field=rule.field,
                rule=rule.name,
                message=f"{rule.field}必须是对象类型",
                level=ValidationLevel.ERROR,
                value=value
            )
        
        # 必需字段验证
        for condition in rule.conditions:
            if condition.get('type') == 'required_fields':
                required_fields = condition.get('fields', [])
                for field in required_fields:
                    if field not in value:
                        return ValidationError(
                            field=rule.field,
                            rule=rule.name,
                            message=f"{rule.field}缺少必需字段: {field}",
                            level=rule.error_level,
                            value=value
                        )
        
        # 禁止字段验证
        for condition in rule.conditions:
            if condition.get('type') == 'forbidden_fields':
                forbidden_fields = condition.get('fields', [])
                for field in forbidden_fields:
                    if field in value:
                        return ValidationError(
                            field=rule.field,
                            rule=rule.name,
                            message=f"{rule.field}包含禁止字段: {field}",
                            level=rule.error
