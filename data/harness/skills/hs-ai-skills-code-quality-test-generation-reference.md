---
disable-model-invocation: true
name: hs-ai-skills-code-quality-test-generation-reference
description: "测试生成参考文档｜# 测试生成参考文档"
metadata:
  tags: "测试生成参考文档,ai-skills,code-quality,test-generation,reference,md"
  category: "ai-skills"
---

# 测试生成参考文档

## 测试生成概述

### 什么是测试生成
测试生成是利用自动化工具和技术，基于源代码、需求文档或API规范自动生成测试用例的过程。它通过分析代码结构、业务逻辑和数据流，创建全面的测试套件，提高测试覆盖率和测试效率，减少手工编写测试的工作量。

### 核心功能
- **代码分析**: 深度分析源代码结构，识别函数、类和模块
- **测试用例生成**: 基于代码分析结果自动生成单元测试、集成测试和端到端测试
- **测试数据生成**: 智能生成测试所需的输入数据和预期结果
- **覆盖率分析**: 计算和优化代码覆盖率，确保测试的完整性
- **断言生成**: 自动生成合适的断言语句，验证测试结果
- **测试报告**: 生成详细的测试报告和覆盖率报告

## 测试生成核心实现

### 代码分析引擎
```python
# test_generation.py
import ast
import inspect
import importlib
import sys
import os
import re
import json
import hashlib
import time
import logging
import threading
import queue
from typing import Dict, List, Any, Optional, Union, Callable, Type, Tuple
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime
from collections import defaultdict, Counter
from pathlib import Path
import importlib.util
import types

class CodeElementType(Enum):
    """代码元素类型枚举"""
    FUNCTION = "function"
    CLASS = "class"
    METHOD = "method"
    MODULE = "module"
    VARIABLE = "variable"
    IMPORT = "import"

class TestType(Enum):
    """测试类型枚举"""
    UNIT = "unit"
    INTEGRATION = "integration"
    END_TO_END = "end_to_end"
    PERFORMANCE = "performance"
    SECURITY = "security"

class DataType(Enum):
    """数据类型枚举"""
    INTEGER = "integer"
    FLOAT = "float"
    STRING = "string"
    BOOLEAN = "boolean"
    LIST = "list"
    DICT = "dict"
    TUPLE = "tuple"
    SET = "set"
    NONE = "none"
    CUSTOM = "custom"

@dataclass
class CodeElement:
    """代码元素"""
    name: str
    element_type: CodeElementType
    file_path: str
    line_number: int
    docstring: Optional[str] = None
    parameters: List[Dict[str, Any]] = field(default_factory=list)
    return_type: Optional[str] = None
    decorators: List[str] = field(default_factory=list)
    complexity: int = 0
    dependencies: List[str] = field(default_factory=list)

@dataclass
class TestCase:
    """测试用例"""
    name: str
    test_type: TestType
    target_function: str
    target_class: Optional[str]
    input_data: Dict[str, Any]
    expected_output: Any
    test_code: str
    assertions: List[str]
    setup_code: Optional[str] = None
    teardown_code: Optional[str] = None
    tags: List[str] = field(default_factory=list)

@dataclass
class TestSuite:
    """测试套件"""
    name: str
    file_path: str
    test_cases: List[TestCase]
    imports: List[str]
    setup_code: Optional[str] = None
    teardown_code: Optional[str] = None
    coverage_target: float = 0.8

class CodeAnalyzer:
    """代码分析器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.elements = []
        self.dependencies = defaultdict(set)
        self.complexity_cache = {}
    
    def analyze_file(self, file_path: str) -> List[CodeElement]:
        """分析Python文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            tree = ast.parse(content)
            elements = []
            
            # 分析模块级别的元素
            for node in ast.walk(tree):
                if isinstance(node, ast.FunctionDef):
                    element = self._analyze_function(node, file_path)
                    elements.append(element)
                elif isinstance(node, ast.ClassDef):
                    element = self._analyze_class(node, file_path)
                    elements.append(element)
                elif isinstance(node, ast.Import):
                    self._analyze_import(node)
                elif isinstance(node, ast.ImportFrom):
                    self._analyze_import_from(node)
            
            return elements
        
        except Exception as e:
            self.logger.error(f"分析文件失败 {file_path}: {e}")
            return []
    
    def analyze_directory(self, directory_path: str) -> List[CodeElement]:
        """分析目录中的所有Python文件"""
        elements = []
        
        for root, dirs, files in os.walk(directory_path):
            # 跳过__pycache__目录
            if '__pycache__' in dirs:
                dirs.remove('__pycache__')
            
            for file in files:
                if file.endswith('.py') and not file.startswith('test_'):
                    file_path = os.path.join(root, file)
                    file_elements = self.analyze_file(file_path)
                    elements.extend(file_elements)
        
        return elements
    
    def _analyze_function(self, node: ast.FunctionDef, file_path: str) -> CodeElement:
        """分析函数"""
        parameters = []
        
        # 分析参数
        for arg in node.args.args:
            param_info = {
                'name': arg.arg,
                'annotation': ast.unparse(arg.annotation) if arg.annotation else None,
                'default': None
            }
            parameters.append(param_info)
        
        # 分析返回类型
        return_type = ast.unparse(node.returns) if node.returns else None
        
        # 分析装饰器
        decorators = []
        for decorator in node.decorator_list:
            decorators.append(ast.unparse(decorator))
        
        # 计算复杂度
        complexity = self._calculate_complexity(node)
        
        element = CodeElement(
            name=node.name,
            element_type=CodeElementType.FUNCTION,
            file_path=file_path,
            line_number=node.lineno,
            docstring=ast.get_docstring(node),
            parameters=parameters,
            return_type=return_type,
            decorators=decorators,
            complexity=complexity
        )
        
        return element
    
    def _analyze_class(self, node: ast.ClassDef, file_path: str) -> CodeElement:
        """分析类"""
        methods = []
        
        # 分析类方法
        for item in node.body:
            if isinstance(item, ast.FunctionDef):
                method = self._analyze_function(item, file_path)
                method.element_type = CodeElementType.METHOD
                methods.append(method)
        
        # 计算类复杂度
        complexity = sum(method.complexity for method in methods)
        
        # 分析装饰器
        decorators = []
        for decorator in node.decorator_list:
            decorators.append(ast.unparse(decorator))
        
        element = CodeElement(
            name=node.name,
            element_type=CodeElementType.CLASS,
            file_path=file_path,
            line_number=node.lineno,
            docstring=ast.get_docstring(node),
            decorators=decorators,
            complexity=complexity
        )
        
        return element
    
    def _analyze_import(self, node: ast.Import):
        """分析import语句"""
        for alias in node.names:
            self.dependencies[alias.name].add('import')
    
    def _analyze_import_from(self, node: ast.ImportFrom):
        """分析from...import语句"""
        if node.module:
            for alias in node.names:
                self.dependencies[f"{node.module}.{alias.name}"].add('import_from')
    
    def _calculate_complexity(self, node: ast.AST) -> int:
        """计算圈复杂度"""
        complexity = 1  # 基础复杂度
        
        for child in ast.walk(node):
            if isinstance(child, (ast.If, ast.While, ast.For, ast.With)):
                complexity += 1
            elif isinstance(child, ast.ExceptHandler):
                complexity += 1
            elif isinstance(child, ast.BoolOp):
                complexity += len(child.values) - 1
            elif isinstance(child, ast.IfExp):
                complexity += 1
        
        return complexity

class TestDataGenerator:
    """测试数据生成器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.type_generators = {
            DataType.INTEGER: self._generate_integer,
            DataType.FLOAT: self._generate_float,
            DataType.STRING: self._generate_string,
            DataType.BOOLEAN: self._generate_boolean,
            DataType.LIST: self._generate_list,
            DataType.DICT: self._generate_dict,
            DataType.TUPLE: self._generate_tuple,
            DataType.SET: self._generate_set,
            DataType.NONE: lambda: None
        }
    
    def generate_test_data(self, parameters: List[Dict[str, Any]], 
                          strategy: str = "boundary") -> Dict[str, Any]:
        """生成测试数据"""
        test_data_sets = []
        
        if strategy == "boundary":
            test_data_sets = self._generate_boundary_data(parameters)
        elif strategy == "equivalence":
            test_data_sets = self._generate_equivalence_data(parameters)
        elif strategy == "random":
            test_data_sets = self._generate_random_data(parameters, count=10)
        elif strategy == "comprehensive":
            test_data_sets = self._generate_comprehensive_data(parameters)
        
        return test_data_sets
    
    def infer_data_type(self, annotation: Optional[str]) -> DataType:
        """推断数据类型"""
        if not annotation:
            return DataType.STRING
        
        annotation = annotation.lower()
        
        if 'int' in annotation:
            return DataType.INTEGER
        elif 'float' in annotation or 'double' in annotation:
            return DataType.FLOAT
        elif 'bool' in annotation:
            return DataType.BOOLEAN
        elif 'list' in annotation:
            return DataType.LIST
        elif 'dict' in annotation:
            return DataType.DICT
        elif 'tuple' in annotation:
            return DataType.TUPLE
        elif 'set' in annotation:
            return DataType.SET
        elif 'none' in annotation or 'null' in annotation:
            return DataType.NONE
        else:
            return DataType.STRING
    
    def _generate_boundary_data(self, parameters: List[Dict[str, Any]]) -> List[Dict[str, Any]]:
        """生成边界值测试数据"""
        test_data_sets = []
        
        # 为每个参数生成边界值
        boundary_values = {}
        for param in parameters:
            param_name = param['name']
            data_type = self.infer_data_type(param['annotation'])
            
            if data_type == DataType.INTEGER:
                boundary_values[param_name] = [0, 1, -1, 100, -100, 999, -999]
            elif data_type == DataType.FLOAT:
                boundary_values[param_name] = [0.0, 0.1, -0.1, 99.9, -99.9]
            elif data_type == DataType.STRING:
                boundary_values[param_name] = ["", "a", "a"*50, "测试字符串", "123", "abc123"]
            elif data_type == DataType.BOOLEAN:
                boundary_values[param_name] = [True, False]
            else:
                boundary_values[param_name] = [self._generate_default_value(data_type)]
        
        # 生成组合测试数据
        test_data_sets.append({param['name']: boundary_values[param['name']][0] for param in parameters})
        test_data_sets.append({param['name']: boundary_values[param['name'][-1] for param in parameters})
        
        return test_data_sets
    
    def _generate_equivalence_data(self, parameters: List[Dict[str, Any]]) -> List[Dict[str, Any]]:
        """生成等价类测试数据"""
        test_data_sets = []
        
        for param in parameters:
            param_name = param['name']
            data_type = self.infer_data_type(param['annotation'])
            
            if data_type == DataType.INTEGER:
                test_data_sets.append({param_name: 5})    # 正常值
                test_data_sets.append({param_name: -5})   # 负值
                test_data_sets.append({param_name: 0})    # 零值
            elif data_type == DataType.STRING:
                test_data_sets.append({param_name: "normal_string"})
                test_data_sets.append({param_name: ""})   # 空字符串
                test_data_sets.append({param_name: "123"}) # 数字字符串
            else:
                test_data_sets.append({param_name: self._generate_default_value(data_type)})
        
        return test_data_sets
    
    def _generate_random_data(self, parameters: List[Dict[str, Any]], count: int = 10) -> List[Dict[str, Any]]:
        """生成随机测试数据"""
        import random
        
        test_data_sets = []
        
        for _ in range(count):
            test_data = {}
            for param in parameters:
                param_name = param['name']
                data_type = self.infer_data_type(param['annotation'])
                test_data[param_name] = self._generate_random_value(data_type)
            
            test_data_sets.append(test_data)
        
        return test_data_sets
    
    def _generate_comprehensive_data(self, parameters: List[Dict[str, Any]]) -> List[Dict[str, Any]]:
        """生成全面的测试数据"""
        test_data_sets = []
        
        # 合并边界值、等价类和随机数据
        test_data_sets.extend(self._generate_boundary_data(parameters))
        test_data_sets.extend(self._generate_equivalence_data(parameters))
        test_data_sets.extend(self._generate_random_data(parameters, count=5))
        
        return test_data_sets
    
    def _generate_integer(self) -> int:
        """生成整数"""
        import random
        return random.randint(-1000, 1000)
    
    def _generate_float(self) -> float:
        """生成浮点数"""
        import random
        return round(random.uniform(-1000.0, 1000.0), 2)
    
    def _generate_string(self) -> str:
        """生成字符串"""
        import random
        import string
        length = random.randint(1, 20)
        return ''.join(random.choices(string.ascii_letters + string.digits, k=length))
    
    def _generate_boolean(self) -> bool:
        """生成布尔值"""
        import random
        return random.choice([True, False])
    
    def _generate_list(self) -> list:
        """生成列表"""
        import random
        length = random.randint(0, 5)
        return [self._generate_random_value(DataType.STRING) for _ in range(length)]
    
    def _generate_dict(self) -> dict:
        """生成字典"""
        import random
        return {
            'key1': self._generate_random_value(DataType.STRING),
            'key2': self._generate_random_value(DataType.INTEGER),
            'key3': self._generate_random_value(DataType.BOOLEAN)
        }
    
    def _generate_tuple(self) -> tuple:
        """生成元组"""
        return (
            self._generate_random_value(DataType.STRING),
            self._generate_random_value(DataType.INTEGER)
        )
    
    def _generate_set(self) -> set:
        """生成集合"""
        return {self._generate_random_value(DataType.STRING) for _ in range(3)}
    
    def _generate_random_value(self, data_type: DataType) -> Any:
        """生成随机值"""
        generator = self.type_generators.get(data_type, self._generate_string)
        return generator()
    
    def _generate_default_value(self, data_type: DataType) -> Any:
        """生成默认值"""
        defaults = {
            DataType.INTEGER: 0,
            DataType.FLOAT: 0.0,
            DataType.STRING: "test",
            DataType.BOOLEAN: True,
            DataType.LIST: [],
            DataType.DICT: {},
            DataType.TUPLE: (),
            DataType.SET: set(),
            DataType.NONE: None
        }
        return defaults.get(data_type, "test")

class TestCodeGenerator:
    """测试代码生成器"""
    
    def __init__(self, target_language: str = "python", test_framework: str = "pytest"):
        self.logger = logging.getLogger(__name__)
        self.target_language = target_language
        self.test_framework = test_framework
        self.data_generator = TestDataGenerator()
    
    def generate_test_case(self, element: CodeElement, 
                          test_data: Dict[str, Any]) -> TestCase:
        """生成单个测试用例"""
        test_name = f"test_{element.name}"
        
        if element.element_type == CodeElementType.METHOD:
            test_name = f"test_{element.name}_{element.name}"
        
        # 生成测试代码
        test_code = self._generate_test_code(element, test_data)
        
        # 生成断言
        assertions = self._generate_assertions(element, test_data)
        
        test_case = TestCase(
            name=test_name,
            test_type=TestType.UNIT,
            target_function=element.name,
            target_class=None,
            input_data=test_data,
            expected_output=None,  # 需要实际执行后确定
            test_code=test_code,
            assertions=assertions
        )
        
        return test_case
    
    def generate_test_suite(self, elements: List[CodeElement], 
                           module_name: str) -> TestSuite:
        """生成测试套件"""
        test_cases = []
        imports = []
        
        for element in elements:
            if element.element_type in [CodeElementType.FUNCTION, CodeElementType.METHOD]:
                # 生成测试数据
                test_data_sets = self.data_generator.generate_test_data(element.parameters)
                
                # 为每个测试数据集生成测试用例
                for i, test_data in enumerate(test_data_sets):
                    test_case = self.generate_test_case(element, test_data)
                    test_case.name = f"{test_case.name}_{i}"
                    test_cases.append(test_case)
        
        # 生成导入语句
        imports = self._generate_imports(elements, module_name)
        
        # 生成setup和teardown代码
        setup_code = self._generate_setup_code(elements)
        teardown_code = self._generate_teardown_code(elements)
        
        test_suite = TestSuite(
            name=f"test_{module_name}",
            file_path=f"test_{module_name}.py",
            test_cases=test_cases,
            imports=imports,
            setup_code=setup_code,
            teardown_code=teardown_code
        )
        
        return test_suite
    
    def _generate_test_code(self, element: CodeElement, test_data: Dict[str, Any]) -> str:
        """生成测试代码"""
        code_lines = []
        
        # 准备输入参数
        args = []
        for param in element.parameters:
            param_name = param['name']
            if param_name in test_data:
                value = test_data[param_name]
                args.append(f"{param_name}={repr(value)}")
        
        # 生成函数调用
        if element.element_type == CodeElementType.METHOD:
            # 方法调用需要实例化对象
            class_name = element.name.split('_')[0]  # 假设方法名包含类名
            call_code = f"obj.{element.name}({', '.join(args)})"
            code_lines.append(f"obj = {class_name}()")
        else:
            # 函数调用
            call_code = f"{element.name}({', '.join(args)})"
        
        code_lines.append(f"result = {call_code}")
        
        return '\n'.join(code_lines)
    
    def _generate_assertions(self, element: CodeElement, test_data: Dict[str, Any]) -> List[str]:
        """生成断言语句"""
        assertions = []
        
        # 基本断言：检查结果不为None
        assertions.append("assert result is not None")
        
        # 根据返回类型生成特定断言
        if element.return_type:
            return_type = element.return_type.lower()
            
            if 'int' in return_type:
                assertions.append("assert isinstance(result, int)")
            elif 'float' in return_type:
                assertions.append("assert isinstance(result, float)")
            elif 'str' in return_type:
                assertions.append("assert isinstance(result, str)")
            elif 'bool' in return_type:
                assertions.append("assert isinstance(result, bool)")
            elif 'list' in return_type:
                assertions.append("assert isinstance(result, list)")
            elif 'dict' in return_type:
                assertions.append("assert isinstance(result, dict)")
        
        return assertions
    
    def _generate_imports(self, elements: List[CodeElement], module_name: str) -> List[str]:
        """生成导入语句"""
        imports = []
        
        # 导入测试框架
        if self.test_framework == "pytest":
            imports.append("import pytest")
        
        # 导入被测试的模块
        imports.append(f"import {module_name}")
        
        return imports
    
    def _generate_setup_code(self, elements: List[CodeElement]) -> str:
  
