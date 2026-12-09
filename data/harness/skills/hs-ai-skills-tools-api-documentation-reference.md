---
disable-model-invocation: true
name: hs-ai-skills-tools-api-documentation-reference
description: "API文档生成器参考文档｜# API文档生成器参考文档"
metadata:
  tags: "api文档生成器参考文档,ai-skills,tools,api-documentation,reference,md"
  category: "ai-skills"
---

# API文档生成器参考文档

## API文档生成器概述

### 什么是API文档生成器
API文档生成器是一个自动化工具，用于从源代码、配置文件或现有文档中提取API信息，并生成结构化的API文档。它支持多种API类型（REST、GraphQL、gRPC等），能够自动分析代码结构、提取注释信息，并生成符合OpenAPI、RAML等标准的文档。

### 主要功能
- **源代码分析**: 自动扫描和分析源代码中的API定义
- **注释提取**: 提取Javadoc、Python docstring、JSDoc等注释信息
- **多格式支持**: 支持OpenAPI/Swagger、RAML、API Blueprint等格式
- **模板定制**: 提供可定制的文档模板和样式
- **多语言支持**: 支持多种编程语言的API文档生成
- **版本管理**: 支持API版本控制和变更追踪
- **安全配置**: 支持认证、授权等安全信息配置

## 源代码分析

### Java代码分析器
```python
# java_analyzer.py
import re
import os
import ast
from typing import Dict, List, Any, Optional, Tuple
from dataclasses import dataclass
from enum import Enum

class HttpMethod(Enum):
    GET = "GET"
    POST = "POST"
    PUT = "PUT"
    DELETE = "DELETE"
    PATCH = "PATCH"
    HEAD = "HEAD"
    OPTIONS = "OPTIONS"

@dataclass
class ApiEndpoint:
    path: str
    method: HttpMethod
    description: str
    parameters: List[Dict[str, Any]]
    request_body: Optional[Dict[str, Any]]
    responses: Dict[str, Any]
    tags: List[str]

@dataclass
class ApiModel:
    name: str
    type: str
    properties: Dict[str, Any]
    description: str
    example: Optional[Dict[str, Any]]

class JavaCodeAnalyzer:
    def __init__(self):
        self.annotation_patterns = {
            'rest_controller': re.compile(r'@RestController|@Controller'),
            'request_mapping': re.compile(r'@RequestMapping\((.*?)\)'),
            'get_mapping': re.compile(r'@GetMapping\((.*?)\)'),
            'post_mapping': re.compile(r'@PostMapping\((.*?)\)'),
            'put_mapping': re.compile(r'@PutMapping\((.*?)\)'),
            'delete_mapping': re.compile(r'@DeleteMapping\((.*?)\)'),
            'patch_mapping': re.compile(r'@PatchMapping\((.*?)\)'),
            'request_param': re.compile(r'@RequestParam\((.*?)\)'),
            'path_variable': re.compile(r'@PathVariable\((.*?)\)'),
            'request_body': re.compile(r'@RequestBody\((.*?)\)'),
            'response_body': re.compile(r'@ResponseBody'),
            'api_operation': re.compile(r'@ApiOperation\((.*?)\)'),
            'api_param': re.compile(r'@ApiParam\((.*?)\)')
        }
        
        self.type_mapping = {
            'String': 'string',
            'Integer': 'integer',
            'Long': 'integer',
            'Double': 'number',
            'Float': 'number',
            'Boolean': 'boolean',
            'Date': 'date',
            'LocalDateTime': 'datetime',
            'List': 'array',
            'Map': 'object'
        }
    
    def analyze_java_files(self, project_path: str) -> Dict[str, Any]:
        """分析Java项目文件"""
        api_info = {
            'endpoints': [],
            'models': [],
            'base_path': '',
            'info': {}
        }
        
        # 扫描Java文件
        java_files = self._find_java_files(project_path)
        
        for java_file in java_files:
            try:
                with open(java_file, 'r', encoding='utf-8') as f:
                    content = f.read()
                
                file_analysis = self._analyze_java_file(content, java_file)
                
                # 合并分析结果
                api_info['endpoints'].extend(file_analysis.get('endpoints', []))
                api_info['models'].extend(file_analysis.get('models', []))
                
            except Exception as e:
                print(f"分析文件 {java_file} 失败: {e}")
        
        return api_info
    
    def _find_java_files(self, project_path: str) -> List[str]:
        """查找Java文件"""
        java_files = []
        
        for root, dirs, files in os.walk(project_path):
            # 跳过测试目录和构建目录
            dirs[:] = [d for d in dirs if not d.startswith('.') and d not in ['target', 'build', 'test']]
            
            for file in files:
                if file.endswith('.java'):
                    java_files.append(os.path.join(root, file))
        
        return java_files
    
    def _analyze_java_file(self, content: str, file_path: str) -> Dict[str, Any]:
        """分析单个Java文件"""
        analysis = {
            'endpoints': [],
            'models': [],
            'base_path': ''
        }
        
        lines = content.split('\n')
        current_class = None
        class_annotations = []
        class_methods = []
        
        # 解析类级别信息
        for i, line in enumerate(lines):
            # 检查类注解
            if self.annotation_patterns['rest_controller'].search(line):
                class_annotations.append('RestController')
            
            # 检查RequestMapping在类级别
            mapping_match = self.annotation_patterns['request_mapping'].search(line)
            if mapping_match:
                base_path = self._extract_path_from_annotation(mapping_match.group(1))
                analysis['base_path'] = base_path
            
            # 检查类定义
            if 'class ' in line and '{' in line:
                class_match = re.search(r'class\s+(\w+)', line)
                if class_match:
                    current_class = class_match.group(1)
        
        # 解析方法
        method_start = None
        method_lines = []
        
        for i, line in enumerate(lines):
            if '{' in line and any(mapping in line for mapping in ['@GetMapping', '@PostMapping', '@PutMapping', '@DeleteMapping', '@PatchMapping']):
                method_start = i
                method_lines = [line]
            elif method_start is not None:
                method_lines.append(line)
                if '}' in line and i > method_start + 1:
                    # 方法结束，分析方法
                    method_analysis = self._analyze_method(method_lines, current_class, analysis['base_path'])
                    if method_analysis:
                        analysis['endpoints'].append(method_analysis)
                    
                    method_start = None
                    method_lines = []
        
        # 分析模型类
        if current_class and not any('Controller' in anno for anno in class_annotations):
            model_analysis = self._analyze_model_class(content, current_class)
            if model_analysis:
                analysis['models'].append(model_analysis)
        
        return analysis
    
    def _extract_path_from_annotation(self, annotation_content: str) -> str:
        """从注解中提取路径"""
        # 简化的路径提取逻辑
        path_match = re.search(r'value\s*=\s*["\']([^"\']+)["\']', annotation_content)
        if path_match:
            return path_match.group(1)
        
        # 如果没有value属性，尝试直接提取
        direct_match = re.search(r'["\']([^"\']+)["\']', annotation_content)
        if direct_match:
            return direct_match.group(1)
        
        return ''
    
    def _analyze_method(self, method_lines: List[str], class_name: str, base_path: str) -> Optional[Dict[str, Any]]:
        """分析方法"""
        if not method_lines:
            return None
        
        method_content = '\n'.join(method_lines)
        
        # 确定HTTP方法
        method_type = None
        path = ''
        
        for line in method_lines:
            if '@GetMapping' in line:
                method_type = HttpMethod.GET
                path = self._extract_path_from_annotation(line)
            elif '@PostMapping' in line:
                method_type = HttpMethod.POST
                path = self._extract_path_from_annotation(line)
            elif '@PutMapping' in line:
                method_type = HttpMethod.PUT
                path = self._extract_path_from_annotation(line)
            elif '@DeleteMapping' in line:
                method_type = HttpMethod.DELETE
                path = self._extract_path_from_annotation(line)
            elif '@PatchMapping' in line:
                method_type = HttpMethod.PATCH
                path = self._extract_path_from_annotation(line)
        
        if not method_type:
            return None
        
        # 提取方法签名
        method_signature = None
        for line in method_lines:
            if 'public ' in line or 'private ' in line or 'protected ' in line:
                method_signature = line.strip()
                break
        
        if not method_signature:
            return None
        
        # 提取方法名和参数
        method_match = re.search(r'(\w+)\s*\((.*?)\)', method_signature)
        if not method_match:
            return None
        
        method_name = method_match.group(1)
        params_str = method_match.group(2)
        
        # 分析参数
        parameters = []
        request_body = None
        
        if params_str.strip() and params_str.strip() != 'void':
            param_list = [p.strip() for p in params_str.split(',')]
            
            for param in param_list:
                if param:
                    param_analysis = self._analyze_parameter(param, method_lines)
                    if param_analysis:
                        if param_analysis.get('in') == 'body':
                            request_body = param_analysis
                        else:
                            parameters.append(param_analysis)
        
        # 提取注释
        description = self._extract_method_description(method_lines)
        
        # 构建完整路径
        full_path = base_path + path
        
        return {
            'path': full_path,
            'method': method_type.value,
            'operation_id': method_name,
            'summary': description,
            'description': description,
            'parameters': parameters,
            'request_body': request_body,
            'responses': {
                '200': {
                    'description': 'Success'
                }
            },
            'tags': [class_name] if class_name else []
        }
    
    def _analyze_parameter(self, param_str: str, method_lines: List[str]) -> Optional[Dict[str, Any]]:
        """分析参数"""
        # 解析参数类型和名称
        param_parts = param_str.split()
        if len(param_parts) < 2:
            return None
        
        param_type = param_parts[-2]
        param_name = param_parts[-1].rstrip(';')
        
        # 检查参数注解
        param_location = 'query'
        required = False
        
        for line in method_lines:
            if '@RequestParam' in line and param_name in line:
                param_location = 'query'
                required_match = re.search(r'required\s*=\s*(true|false)', line)
                if required_match:
                    required = required_match.group(1) == 'true'
            elif '@PathVariable' in line and param_name in line:
                param_location = 'path'
                required = True
            elif '@RequestBody' in line and param_name in line:
                param_location = 'body'
                required = True
        
        # 映射类型
        schema_type = self.type_mapping.get(param_type, 'string')
        
        return {
            'name': param_name,
            'in': param_location,
            'required': required,
            'schema': {
                'type': schema_type
            }
        }
    
    def _extract_method_description(self, method_lines: List[str]) -> str:
        """提取方法描述"""
        description = ''
        
        # 查找方法上方的注释
        for i, line in enumerate(method_lines):
            if '@' in line and any(mapping in line for mapping in ['@GetMapping', '@PostMapping', '@PutMapping', '@DeleteMapping', '@PatchMapping']):
                # 向上查找注释
                for j in range(i-1, -1, -1):
                    prev_line = method_lines[j].strip()
                    if prev_line.startswith('/**') or prev_line.startswith('/*'):
                        # 找到注释开始
                        comment_lines = []
                        for k in range(j, len(method_lines)):
                            comment_line = method_lines[k].strip()
                            if '*/' in comment_line:
                                comment_lines.append(comment_line.replace('*/', ''))
                                break
                            comment_lines.append(comment_line.replace('*', '').replace('/', '').strip())
                        
                        description = ' '.join([line for line in comment_lines if line])
                        break
                break
        
        return description
    
    def _analyze_model_class(self, content: str, class_name: str) -> Optional[Dict[str, Any]]:
        """分析模型类"""
        # 简化的模型分析
        properties = {}
        
        lines = content.split('\n')
        in_class = False
        
        for line in lines:
            if 'class ' in line and class_name in line:
                in_class = True
                continue
            
            if in_class and '}' in line:
                break
            
            if in_class and 'private ' in line and ';' in line:
                # 提取属性
                prop_match = re.search(r'private\s+(\w+)\s+(\w+)', line)
                if prop_match:
                    prop_type = prop_match.group(1)
                    prop_name = prop_match.group(2)
                    
                    schema_type = self.type_mapping.get(prop_type, 'string')
                    
                    properties[prop_name] = {
                        'type': schema_type
                    }
        
        if properties:
            return {
                'name': class_name,
                'type': 'object',
                'properties': properties,
                'description': f'{class_name} model'
            }
        
        return None

# 使用示例
analyzer = JavaCodeAnalyzer()

# 分析Java项目
try:
    api_info = analyzer.analyze_java_files('/path/to/java/project')
    
    print(f"发现 {len(api_info['endpoints'])} 个API端点")
    print(f"发现 {len(api_info['models'])} 个数据模型")
    
    for endpoint in api_info['endpoints'][:3]:  # 显示前3个端点
        print(f"端点: {endpoint['method']} {endpoint['path']}")
        print(f"描述: {endpoint['summary']}")
        print(f"参数数量: {len(endpoint['parameters'])}")
        print("-" * 50)
    
except Exception as e:
    print(f"分析失败: {e}")
```

### Python代码分析器
```python
# python_analyzer.py
import ast
import re
import os
from typing import Dict, List, Any, Optional, Tuple
from dataclasses import dataclass

class PythonCodeAnalyzer:
    def __init__(self):
        self.framework_patterns = {
            'flask': [
                r'@app\.route\(',
                r'@bp\.route\(',
                r'@api\.route\(',
                r'flask'
            ],
            'django': [
                r'@api_view\(',
                r'@action\(',
                r'@detail_route\(',
                r'django'
            ],
            'fastapi': [
                r'@app\.get\(',
                r'@app\.post\(',
                r'@app\.put\(',
                r'@app\.delete\(',
                r'@router\.get\(',
                r'@router\.post\(',
                r'fastapi'
            ]
        }
        
        self.type_mapping = {
            'str': 'string',
            'int': 'integer',
            'float': 'number',
            'bool': 'boolean',
            'list': 'array',
            'dict': 'object',
            'datetime': 'datetime',
            'date': 'date'
        }
    
    def analyze_python_files(self, project_path: str) -> Dict[str, Any]:
        """分析Python项目文件"""
        api_info = {
            'endpoints': [],
            'models': [],
            'framework': None,
            'info': {}
        }
        
        # 检测框架
        api_info['framework'] = self._detect_framework(project_path)
        
        # 扫描Python文件
        python_files = self._find_python_files(project_path)
        
        for python_file in python_files:
            try:
                with open(python_file, 'r', encoding='utf-8') as f:
                    content = f.read()
                
                file_analysis = self._analyze_python_file(content, python_file, api_info['framework'])
                
                # 合并分析结果
                api_info['endpoints'].extend(file_analysis.get('endpoints', []))
                api_info['models'].extend(file_analysis.get('models', []))
                
            except Exception as e:
                print(f"分析文件 {python_file} 失败: {e}")
        
        return api_info
    
    def _detect_framework(self, project_path: str) -> Optional[str]:
        """检测Web框架"""
        for root, dirs, files in os.walk(project_path):
            for file in files:
                if file.endswith('.py'):
                    try:
                        with open(os.path.join(root, file), 'r', encoding='utf-8') as f:
                            content = f.read()
                        
                        for framework, patterns in self.framework_patterns.items():
                            for pattern in patterns:
                                if re.search(pattern, content, re.IGNORECASE):
                                    return framework
                    except:
                        continue
        
        return None
    
    def _find_python_files(self, project_path: str) -> List[str]:
        """查找Python文件"""
        python_files = []
        
        for root, dirs, files in os.walk(project_path):
            # 跳过虚拟环境和缓存目录
            dirs[:] = [d for d in dirs if not d.startswith('.') and d not in ['venv', 'env', '__pycache__', 'node_modules']]
            
            for file in files:
                if file.endswith('.py'):
                    python_files.append(os.path.join(root, file))
        
        return python_files
    
    def _analyze_python_file(self, content: str, file_path: str, framework: Optional[str]) -> Dict[str, Any]:
        """分析单个Python文件"""
        analysis = {
            'endpoints': [],
            'models': []
        }
        
        try:
            tree = ast.parse(content)
            
            if framework == 'flask':
                analysis = self._analyze_flask_file(tree, content)
            elif framework == 'django':
                analysis = self._analyze_django_file(tree, content)
            elif framework == 'fastapi':
                analysis = self._analyze_fastapi_file(tree, content)
            else:
                # 通用分析
                analysis = self._analyze_generic_file(tree, content)
                
        except SyntaxError as e:
            print(f"语法错误在文件 {file_path}: {e}")
        
        return analysis
    
    def _analyze_flask_file(self, tree: ast.AST, content: str) -> Dict[str, Any]:
        """分析Flask文件"""
        analysis = {
            'endpoints': [],
            'models': []
        }
        
        for node in ast.walk(tree):
            if isinstance(node, ast.FunctionDef):
                # 检查函数装饰器
                for decorator in node.decorator_list:
                    if isinstance(decorator, ast.Call):
                        if isinstance(decorator.func, ast.Attribute):
                            if decorator.func.attr == 'route':
                                endpoint = self._analyze_flask_route(node, decorator)
                                if endpoint:
                                    analysis['endpoints'].append(endpoint)
        
        return analysis
    
    def _analyze_flask_route(self, node: ast.FunctionDef, decorator: ast.Call) -> Optional[Dict[str, Any]]:
        """分析Flask路由"""
        # 获取路由路径
        path = '/'
        methods = ['GET']
        
        if decorator.args:
            path_arg = decorator.args[0]
            if isinstance(path_arg, ast.Str):
                path = path_arg.s
            elif isinstance(path_arg, ast.Constant):
                path = path_arg.value
        
        # 检查methods参数
        for keyword in decorator.keywords:
            if keyword.arg == 'methods':
                if isinstance(keyword.value, ast.List):
                    methods = []
                    for elt in keyword.value.elts:
                        if isinstance(elt, ast.Str):
                            methods.append(elt.s)
 
