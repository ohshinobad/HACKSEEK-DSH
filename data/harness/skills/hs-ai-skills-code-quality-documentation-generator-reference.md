---
disable-model-invocation: true
name: hs-ai-skills-code-quality-documentation-generator-reference
description: "文档生成参考文档｜# 文档生成参考文档"
metadata:
  tags: "文档生成参考文档,ai-skills,code-quality,documentation-generator,reference,md"
  category: "ai-skills"
---

# 文档生成参考文档

## 文档生成概述

### 什么是文档生成
文档生成是通过自动化工具从源代码、注释和配置文件中提取信息，按照预定义模板和规则生成结构化文档的过程。它能够保持文档与代码的同步性，减少手工维护文档的工作量，提高文档的质量和一致性。

### 核心价值
- **自动化维护**: 代码变更时自动更新文档
- **一致性保证**: 统一的文档格式和风格
- **完整性覆盖**: 自动提取所有API和类信息
- **多格式支持**: 生成HTML、PDF、Markdown等多种格式
- **多语言支持**: 支持中文、英文等多种语言
- **版本同步**: 文档版本与代码版本保持同步

### 文档类型
- **API文档**: 函数、类、接口的详细说明
- **用户文档**: 使用指南和教程
- **开发者文档**: 架构设计和开发规范
- **部署文档**: 安装配置和运维指南
- **技术文档**: 技术原理和最佳实践

## 文档生成核心实现

### 代码分析引擎
```python
# documentation_generator.py
import ast
import inspect
import importlib
import os
import re
import json
import yaml
import time
import logging
import threading
from typing import Dict, List, Any, Optional, Union, Callable, Type, Tuple
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime
from collections import defaultdict
from pathlib import Path
import importlib.util
import types

class DocumentationType(Enum):
    """文档类型枚举"""
    API = "api"
    USER = "user"
    DEVELOPER = "developer"
    DEPLOYMENT = "deployment"
    TECHNICAL = "technical"
    COMPREHENSIVE = "comprehensive"

class OutputFormat(Enum):
    """输出格式枚举"""
    HTML = "html"
    MARKDOWN = "markdown"
    PDF = "pdf"
    WORD = "word"
    LATEX = "latex"
    CUSTOM = "custom"

class ElementType(Enum):
    """代码元素类型枚举"""
    MODULE = "module"
    CLASS = "class"
    FUNCTION = "function"
    METHOD = "method"
    VARIABLE = "variable"
    IMPORT = "import"
    DECORATOR = "decorator"

@dataclass
class DocumentationElement:
    """文档元素"""
    name: str
    element_type: ElementType
    file_path: str
    line_number: int
    docstring: Optional[str] = None
    signature: Optional[str] = None
    parameters: List[Dict[str, Any]] = field(default_factory=list)
    returns: Optional[Dict[str, Any]] = None
    raises: List[Dict[str, Any]] = field(default_factory=list)
    examples: List[str] = field(default_factory=list)
    see_also: List[str] = field(default_factory=list)
    deprecated: bool = False
    since_version: Optional[str] = None
    tags: List[str] = field(default_factory=list)

@dataclass
class DocumentationPage:
    """文档页面"""
    title: str
    content: str
    file_path: str
    elements: List[DocumentationElement]
    toc_items: List[Dict[str, Any]] = field(default_factory=list)
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class DocumentationProject:
    """文档项目"""
    name: str
    version: str
    description: str
    author: str
    pages: List[DocumentationPage]
    index_page: Optional[DocumentationPage] = None
    navigation: List[Dict[str, Any]] = field(default_factory=list)
    metadata: Dict[str, Any] = field(default_factory=dict)

class CodeAnalyzer:
    """代码分析器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.elements = []
        self.imports = defaultdict(set)
        self.type_hints = {}
    
    def analyze_file(self, file_path: str) -> List[DocumentationElement]:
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
                elif isinstance(node, ast.Assign):
                    elements.extend(self._analyze_variables(node, file_path))
                elif isinstance(node, ast.Import):
                    self._analyze_import(node)
                elif isinstance(node, ast.ImportFrom):
                    self._analyze_import_from(node)
            
            return elements
        
        except Exception as e:
            self.logger.error(f"分析文件失败 {file_path}: {e}")
            return []
    
    def analyze_directory(self, directory_path: str) -> Dict[str, List[DocumentationElement]]:
        """分析目录中的所有Python文件"""
        all_elements = {}
        
        for root, dirs, files in os.walk(directory_path):
            # 跳过__pycache__目录
            if '__pycache__' in dirs:
                dirs.remove('__pycache__')
            
            for file in files:
                if file.endswith('.py') and not file.startswith('test_'):
                    file_path = os.path.join(root, file)
                    module_name = Path(file_path).stem
                    elements = self.analyze_file(file_path)
                    all_elements[module_name] = elements
        
        return all_elements
    
    def _analyze_function(self, node: ast.FunctionDef, file_path: str) -> DocumentationElement:
        """分析函数"""
        # 提取参数信息
        parameters = []
        for arg in node.args.args:
            param_info = {
                'name': arg.arg,
                'annotation': ast.unparse(arg.annotation) if arg.annotation else None,
                'default': None,
                'type': 'positional'
            }
            parameters.append(param_info)
        
        # 提取返回类型
        returns = None
        if node.returns:
            returns = {
                'type': ast.unparse(node.returns),
                'description': None
            }
        
        # 提取文档字符串
        docstring = ast.get_docstring(node)
        
        # 解析文档字符串
        doc_info = self._parse_docstring(docstring) if docstring else {}
        
        element = DocumentationElement(
            name=node.name,
            element_type=ElementType.FUNCTION,
            file_path=file_path,
            line_number=node.lineno,
            docstring=docstring,
            signature=self._get_function_signature(node),
            parameters=parameters,
            returns=returns,
            raises=doc_info.get('raises', []),
            examples=doc_info.get('examples', []),
            see_also=doc_info.get('see_also', []),
            deprecated=doc_info.get('deprecated', False),
            since_version=doc_info.get('since'),
            tags=doc_info.get('tags', [])
        )
        
        return element
    
    def _analyze_class(self, node: ast.ClassDef, file_path: str) -> DocumentationElement:
        """分析类"""
        # 提取类文档字符串
        docstring = ast.get_docstring(node)
        doc_info = self._parse_docstring(docstring) if docstring else {}
        
        # 提取类方法
        methods = []
        for item in node.body:
            if isinstance(item, ast.FunctionDef):
                method = self._analyze_function(item, file_path)
                method.element_type = ElementType.METHOD
                methods.append(method)
        
        # 提取基类
        base_classes = []
        for base in node.bases:
            if isinstance(base, ast.Name):
                base_classes.append(base.id)
            elif isinstance(base, ast.Attribute):
                base_classes.append(ast.unparse(base))
        
        element = DocumentationElement(
            name=node.name,
            element_type=ElementType.CLASS,
            file_path=file_path,
            line_number=node.lineno,
            docstring=docstring,
            signature=f"class {node.name}({', '.join(base_classes)})",
            parameters=[],
            returns=None,
            raises=doc_info.get('raises', []),
            examples=doc_info.get('examples', []),
            see_also=doc_info.get('see_also', []),
            deprecated=doc_info.get('deprecated', False),
            since_version=doc_info.get('since'),
            tags=doc_info.get('tags', [])
        )
        
        return element
    
    def _analyze_variables(self, node: ast.Assign, file_path: str) -> List[DocumentationElement]:
        """分析变量"""
        elements = []
        
        for target in node.targets:
            if isinstance(target, ast.Name):
                element = DocumentationElement(
                    name=target.id,
                    element_type=ElementType.VARIABLE,
                    file_path=file_path,
                    line_number=node.lineno,
                    docstring=None,
                    signature=f"{target.id} = {ast.unparse(node.value)}",
                    parameters=[],
                    returns=None
                )
                elements.append(element)
        
        return elements
    
    def _analyze_import(self, node: ast.Import):
        """分析import语句"""
        for alias in node.names:
            self.imports[alias.name].add('import')
    
    def _analyze_import_from(self, node: ast.ImportFrom):
        """分析from...import语句"""
        if node.module:
            for alias in node.names:
                self.imports[f"{node.module}.{alias.name}"].add('import_from')
    
    def _get_function_signature(self, node: ast.FunctionDef) -> str:
        """获取函数签名"""
        args = []
        
        # 位置参数
        for arg in node.args.args:
            arg_str = arg.arg
            if arg.annotation:
                arg_str += f": {ast.unparse(arg.annotation)}"
            args.append(arg_str)
        
        # 默认参数
        for i, default in enumerate(node.args.defaults):
            if i < len(args):
                args[-(i+1)] += f" = {ast.unparse(default)}"
        
        # 可变参数
        if node.args.vararg:
            vararg_str = f"*{node.args.vararg.arg}"
            if node.args.vararg.annotation:
                vararg_str += f": {ast.unparse(node.args.vararg.annotation)}"
            args.append(vararg_str)
        
        # 关键字参数
        if node.args.kwarg:
            kwarg_str = f"**{node.args.kwarg.arg}"
            if node.args.kwarg.annotation:
                kwarg_str += f": {ast.unparse(node.args.kwarg.annotation)}"
            args.append(kwarg_str)
        
        return f"{node.name}({', '.join(args)})"
    
    def _parse_docstring(self, docstring: str) -> Dict[str, Any]:
        """解析文档字符串"""
        doc_info = {
            'description': '',
            'parameters': [],
            'returns': None,
            'raises': [],
            'examples': [],
            'see_also': [],
            'deprecated': False,
            'since': None,
            'tags': []
        }
        
        if not docstring:
            return doc_info
        
        lines = docstring.split('\n')
        current_section = 'description'
        current_content = []
        
        for line in lines:
            line = line.strip()
            
            # 检查是否是段落标题
            if line.startswith(':') or line.lower() in ['parameters:', 'returns:', 'raises:', 'examples:', 'see also:', 'deprecated:', 'since:', 'tags:']:
                # 保存之前的内容
                if current_content:
                    content = '\n'.join(current_content).strip()
                    if current_section == 'description':
                        doc_info['description'] = content
                    elif current_section == 'examples':
                        doc_info['examples'].append(content)
                    elif current_section == 'see also':
                        doc_info['see_also'].extend([item.strip() for item in content.split(',')])
                    elif current_section == 'tags':
                        doc_info['tags'].extend([item.strip() for item in content.split(',')])
                
                current_content = []
                
                # 确定新段落
                if line.startswith(':param'):
                    current_section = 'parameters'
                    param_match = re.match(r':param\s+(\w+):\s*(.*)', line)
                    if param_match:
                        param_name = param_match.group(1)
                        param_desc = param_match.group(2)
                        doc_info['parameters'].append({'name': param_name, 'description': param_desc})
                elif line.startswith(':type'):
                    # 参数类型信息
                    pass
                elif line.startswith(':return'):
                    current_section = 'returns'
                    return_match = re.match(r':return:\s*(.*)', line)
                    if return_match:
                        doc_info['returns'] = {'description': return_match.group(1)}
                elif line.startswith(':rtype'):
                    # 返回类型信息
                    pass
                elif line.startswith(':raises'):
                    current_section = 'raises'
                    raise_match = re.match(r':raises\s+(\w+):\s*(.*)', line)
                    if raise_match:
                        exception_type = raise_match.group(1)
                        exception_desc = raise_match.group(2)
                        doc_info['raises'].append({'type': exception_type, 'description': exception_desc})
                elif line.lower().startswith('examples:'):
                    current_section = 'examples'
                elif line.lower().startswith('see also:'):
                    current_section = 'see also'
                elif line.lower().startswith('deprecated:'):
                    current_section = 'deprecated'
                    doc_info['deprecated'] = True
                elif line.lower().startswith('since:'):
                    current_section = 'since'
                    since_match = re.match(r'since:\s*(.*)', line, re.IGNORECASE)
                    if since_match:
                        doc_info['since'] = since_match.group(1)
                elif line.lower().startswith('tags:'):
                    current_section = 'tags'
                else:
                    current_section = 'description'
                    current_content.append(line)
            else:
                current_content.append(line)
        
        # 处理最后的内容
        if current_content:
            content = '\n'.join(current_content).strip()
            if current_section == 'description':
                doc_info['description'] = content
            elif current_section == 'examples':
                doc_info['examples'].append(content)
            elif current_section == 'see also':
                doc_info['see_also'].extend([item.strip() for item in content.split(',')])
            elif current_section == 'tags':
                doc_info['tags'].extend([item.strip() for item in content.split(',')])
        
        return doc_info

class TemplateEngine:
    """模板引擎"""
    
    def __init__(self, template_path: Optional[str] = None):
        self.logger = logging.getLogger(__name__)
        self.template_path = template_path
        self.templates = {}
        self._load_templates()
    
    def _load_templates(self):
        """加载模板"""
        # 默认模板
        self.templates['page'] = """
<!DOCTYPE html>
<html lang="{{ lang }}">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>{{ title }} - {{ project_name }}</title>
    <link rel="stylesheet" href="{{ css_path }}">
</head>
<body>
    <header>
        <h1>{{ project_name }}</h1>
        <nav>
            {% for item in navigation %}
            <a href="{{ item.url }}">{{ item.title }}</a>
            {% endfor %}
        </nav>
    </header>
    <main>
        <h2>{{ title }}</h2>
        {{ content }}
    </main>
    <footer>
        <p>Generated on {{ generation_time }}</p>
    </footer>
</body>
</html>
        """
        
        self.templates['api_page'] = """
# {{ title }}

{{ description }}

## Functions

{% for function in functions %}
### {{ function.name }}

```python
{{ function.signature }}
```

{{ function.description }}

**Parameters:**
{% for param in function.parameters %}
- `{{ param.name }}` ({{ param.annotation or 'any' }}): {{ param.description or 'No description' }}
{% endfor %}

**Returns:**
{{ returns.description or 'No description' }}

{% if function.raises %}
**Raises:**
{% for exc in function.raises %}
- `{{ exc.type }}`: {{ exc.description }}
{% endfor %}
{% endif %}

{% if function.examples %}
**Examples:**
{% for example in function.examples %}
```python
{{ example }}
```
{% endfor %}
{% endif %}

{% endfor %}

## Classes

{% for class in classes %}
### {{ class.name }}

```python
{{ class.signature }}
```

{{ class.description }}

{% if class.methods %}
**Methods:**
{% for method in class.methods %}
- `{{ method.name }}`: {{ method.description or 'No description' }}
{% endfor %}
{% endif %}

{% if class.examples %}
**Examples:**
{% for example in class.examples %}
```python
{{ example }}
```
{% endfor %}
{% endif %}

{% endfor %}
        """
        
        self.templates['index'] = """
# {{ project_name }}

{{ description }}

## Table of Contents

{% for page in pages %}
- [{{ page.title }}]({{ page.file_path }})
{% endfor %}

## API Reference

{% for module in modules %}
### {{ module.name }}

{% for element in module.elements %}
- [`{{ element.name }}`](#{{ element.name }}): {{ element.description or 'No description' }}
{% endfor %}

{% endfor %}
        """
    
    def render_template(self, template_name: str, context: Dict[str, Any]) -> str:
        """渲染模板"""
        template = self.templates.get(template_name)
        if not template:
            raise ValueError(f"模板 '{template_name}' 不存在")
        
        # 简单的模板渲染
        rendered = template
        
        # 替换简单变量
        for key, value in context.items():
            if isinstance(value, str):
                rendered = rendered.replace(f"{{{{ {key} }}}}", value)
            elif isinstance(value, (list, dict)):
                # 处理复杂结构
                rendered = self._render_complex_structure(rendered, key, value)
        
        return rendered
    
    def _render_complex_structure(self, template: str, key: str, value: Any) -> str:
        """渲染复杂结构"""
        if isinstance(value, list):
            # 处理列表
            pattern = rf"{{%\s*for\s+\w+\s+in\s+{key}\s*%}}(.*?){{%\s*endfor\s*%}}"
            matches = re.finditer(pattern, template, re.DOTALL)
            
            for match in matches:
                loop_content = match.group(1)
                rendered_items = []
                
                for item in value:
                    item_content = loop_content
                    if isinstance(item, dict):
                        for item_key, item_value in item.items():
                            if isinstance(item_value, str):
                                item_content = item_content.replace(f"{{{{ {item_key} }}}}", item_value)
                    elif isinstance(item, str):
                        item_content = item_content.replace(f"{{{{ item }}}}", item)
                    
                    rendered_items.append(item_content)
                
                template = template.replace(match.group(0), '\n'.join(rendered_items))
        
        return template

class DocumentationGenerator:
    """文档生成器主类"""
    
    def __init__(self, project_name: str, output_dir: str = "docs"):
        self.logger = logging.getLogger(__name__)
        self.project_name = project_name
        self.output_dir = output_dir
        self.analyzer = CodeAnalyzer()
        self.template_engine = TemplateEngine()
        
        # 确保输出目录存在
        os.makedirs(output_dir, exist_ok=True)
    
    def generate_documentation(self, source_dir: str, 
                              doc_type: DocumentationType = DocumentationType.API,
                              output_format: OutputFormat = OutputFormat.HTML) -> DocumentationProject:
        """生成文档"""
        self.logger.info(f"开始生成文档: {self.project_name}")
        
        # 分析源代码
        all_elements = self.analyzer.analyze_directory(source_dir)
        
        # 创建文档项目
        project = DocumentationProject(
            name=self.project_name,
            version="1.0.0",
            description=f"
