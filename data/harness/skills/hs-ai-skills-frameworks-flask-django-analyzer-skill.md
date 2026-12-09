---
disable-model-invocation: true
name: hs-ai-skills-frameworks-flask-django-analyzer-skill
description: "Flask/Django分析器技能｜当审查Flask/Django代码、规划项目结构、调试框架问题或优化框架性能时，分析Flask/Django Web框架的最佳实践和架构模式。"
metadata:
  tags: "flask,django分析器技能,ai-skills,frameworks,flask-django-analyzer,skill,md,当审查flask,django代码,规划项目结构,调试框架问题或优化框架性能时,分析flask,django,web框架的最佳实践和架构模式"
  category: "ai-skills"
---

# Flask/Django分析器技能

## 概述
Web框架实现快速开发，但不良模式会创建维护噩梦。

**核心原则**: Web框架实现快速开发，但不良模式会创建维护噩梦。

## 何时使用

**始终:**
- 审查Flask/Django代码
- 规划Flask/Django项目结构
- 调试框架问题
- 优化框架性能
- 架构设计评审
- 安全性分析

**触发短语:**
- "分析Flask代码"
- "Django项目架构"
- "Web框架最佳实践"
- "Flask/Django性能优化"
- "框架安全检查"
- "项目结构规划"

## Flask/Django分析功能

### 代码质量
- MVC/MVT模式检查
- 蓝图/应用结构分析
- 模型设计验证
- 视图函数审查
- 模板使用检查

### 性能分析
- 数据库查询优化
- 缓存策略分析
- 中间件性能检查
- 静态文件优化
- 会话管理评估

### 安全检查
- CSRF保护验证
- SQL注入防护
- XSS漏洞检测
- 认证授权检查
- 敏感数据保护

## 常见Flask/Django问题

### 架构问题
```
问题:
项目结构混乱，违反框架设计原则

错误示例:
- 所有代码放在一个文件
- 模型与视图耦合
- 缺少模块化设计
- 业务逻辑分散

解决方案:
1. 遵循MVC/MVT架构
2. 使用蓝图/应用分离
3. 创建清晰的模块结构
4. 实现关注点分离
```

### 数据库问题
```
问题:
数据库设计不当，查询效率低下

错误示例:
- 缺少索引优化
- N+1查询问题
- 事务管理不当
- 数据模型设计不合理

解决方案:
1. 优化数据库索引
2. 使用select_related/prefetch_related
3. 合理管理事务
4. 规范数据模型设计
```

### 安全问题
```
问题:
Web应用存在安全漏洞

错误示例:
- 缺少CSRF保护
- SQL注入风险
- XSS攻击漏洞
- 认证机制不完善

解决方案:
1. 启用CSRF保护
2. 使用ORM防止SQL注入
3. 模板自动转义
4. 实现完善的认证系统
```

## 代码实现示例

### Flask代码分析器
```python
import ast
import os
import re
from typing import List, Dict, Any, Optional, Tuple
from dataclasses import dataclass
from collections import defaultdict

@dataclass
class FlaskIssue:
    """Flask代码问题"""
    file_path: str
    line_number: int
    column: int
    severity: str  # error, warning, info
    message: str
    rule_id: str
    suggestion: Optional[str] = None

@dataclass
class RouteMetrics:
    """路由指标"""
    endpoint: str
    methods: List[str]
    line_number: int
    has_auth: bool
    has_validation: bool
    complexity: int
    docstring: bool

@dataclass
class ModelMetrics:
    """模型指标"""
    name: str
    fields_count: int
    relationships_count: int
    has_indexes: bool
    has_validators: bool
    docstring: bool

class FlaskAnalyzer:
    def __init__(self, project_root: str):
        self.project_root = project_root
        self.issues: List[FlaskIssue] = []
        self.route_metrics: List[RouteMetrics] = []
        self.model_metrics: List[ModelMetrics] = []
        self.config_files: List[str] = []
        self.template_files: List[str] = []
        
    def analyze_project(self) -> Dict[str, Any]:
        """分析整个Flask项目"""
        results = {
            'project_structure': self.analyze_project_structure(),
            'routes': self.analyze_routes(),
            'models': self.analyze_models(),
            'templates': self.analyze_templates(),
            'config': self.analyze_config(),
            'security': self.analyze_security(),
            'performance': self.analyze_performance(),
            'issues': self.issues,
            'summary': self.generate_summary()
        }
        
        return results
    
    def analyze_project_structure(self) -> Dict[str, Any]:
        """分析项目结构"""
        structure = {
            'has_app_factory': False,
            'has_blueprints': False,
            'has_config_separation': False,
            'has_tests': False,
            'has_docs': False,
            'directory_structure': {},
            'issues': []
        }
        
        # 检查目录结构
        for root, dirs, files in os.walk(self.project_root):
            rel_path = os.path.relpath(root, self.project_root)
            structure['directory_structure'][rel_path] = {
                'dirs': dirs,
                'files': files
            }
            
            # 检查关键文件和目录
            if 'app.py' in files or '__init__.py' in files:
                with open(os.path.join(root, 'app.py' if 'app.py' in files else '__init__.py'), 'r') as f:
                    content = f.read()
                    if 'create_app' in content:
                        structure['has_app_factory'] = True
            
            if 'blueprints' in dirs or any('blueprint' in f.lower() for f in files):
                structure['has_blueprints'] = True
            
            if 'config.py' in files or 'settings.py' in files:
                structure['has_config_separation'] = True
            
            if 'tests' in dirs or 'test' in dirs:
                structure['has_tests'] = True
            
            if 'docs' in dirs or 'doc' in dirs:
                structure['has_docs'] = True
        
        # 生成结构建议
        if not structure['has_app_factory']:
            structure['issues'].append({
                'type': 'structure',
                'message': '建议使用应用工厂模式',
                'suggestion': '创建create_app函数实现应用工厂'
            })
        
        if not structure['has_blueprints']:
            structure['issues'].append({
                'type': 'structure',
                'message': '建议使用蓝图组织代码',
                'suggestion': '将功能模块拆分为蓝图'
            })
        
        return structure
    
    def analyze_routes(self) -> Dict[str, Any]:
        """分析路由定义"""
        route_files = self.find_files(['app.py', '__init__.py', 'views.py', 'routes.py'])
        
        for file_path in route_files:
            self.analyze_route_file(file_path)
        
        return {
            'total_routes': len(self.route_metrics),
            'routes': self.route_metrics,
            'issues': [issue for issue in self.issues if issue.rule_id.startswith('route_')]
        }
    
    def analyze_route_file(self, file_path: str) -> None:
        """分析单个路由文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            tree = ast.parse(content, filename=file_path)
            
            for node in ast.walk(tree):
                if isinstance(node, ast.FunctionDef):
                    # 检查是否是路由函数
                    decorators = [d for d in node.decorator_list 
                                if isinstance(d, ast.Call) and 
                                isinstance(d.func, ast.Name) and 
                                d.func.id in ['route', 'api_route']]
                    
                    if decorators:
                        self.analyze_route_function(node, file_path, decorators)
                        
        except Exception as e:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=0,
                column=0,
                severity='error',
                message=f'解析路由文件失败: {e}',
                rule_id='parse_error'
            ))
    
    def analyze_route_function(self, node: ast.FunctionDef, file_path: str, decorators: List[ast.Call]) -> None:
        """分析路由函数"""
        # 获取路由信息
        route_info = self.extract_route_info(decorators[0])
        
        # 检查认证
        has_auth = self.check_route_auth(node)
        
        # 检查参数验证
        has_validation = self.check_route_validation(node)
        
        # 计算复杂度
        complexity = self.calculate_complexity(node)
        
        # 检查文档字符串
        has_docstring = ast.get_docstring(node) is not None
        
        metrics = RouteMetrics(
            endpoint=route_info.get('path', '/'),
            methods=route_info.get('methods', ['GET']),
            line_number=node.lineno,
            has_auth=has_auth,
            has_validation=has_validation,
            complexity=complexity,
            docstring=has_docstring
        )
        
        self.route_metrics.append(metrics)
        
        # 检查问题
        if not has_auth and any(method in ['POST', 'PUT', 'DELETE'] for method in metrics.methods):
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=node.lineno,
                column=0,
                severity='warning',
                message=f'路由{metrics.endpoint}缺少认证保护',
                rule_id='route_missing_auth',
                suggestion='添加认证装饰器'
            ))
        
        if not has_validation and any(method in ['POST', 'PUT', 'PATCH'] for method in metrics.methods):
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=node.lineno,
                column=0,
                severity='info',
                message=f'路由{metrics.endpoint}缺少参数验证',
                rule_id='route_missing_validation',
                suggestion='添加请求参数验证'
            ))
        
        if complexity > 10:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=node.lineno,
                column=0,
                severity='warning',
                message=f'路由函数{node.name}复杂度过高({complexity})',
                rule_id='route_high_complexity',
                suggestion='拆分复杂逻辑到服务层'
            ))
    
    def extract_route_info(self, decorator: ast.Call) -> Dict[str, Any]:
        """提取路由信息"""
        info = {'path': '/', 'methods': ['GET']}
        
        if decorator.args:
            if isinstance(decorator.args[0], ast.Str):
                info['path'] = decorator.args[0].s
            elif isinstance(decorator.args[0], ast.Constant):
                info['path'] = decorator.args[0].value
        
        # 检查methods参数
        for keyword in decorator.keywords:
            if keyword.arg == 'methods':
                if isinstance(keyword.value, ast.List):
                    methods = []
                    for elt in keyword.value.elts:
                        if isinstance(elt, ast.Str):
                            methods.append(elt.s)
                        elif isinstance(elt, ast.Constant):
                            methods.append(elt.value)
                    info['methods'] = methods
        
        return info
    
    def check_route_auth(self, node: ast.FunctionDef) -> bool:
        """检查路由认证"""
        # 检查装饰器中的认证
        auth_decorators = []
        
        for decorator in node.decorator_list:
            if isinstance(decorator, ast.Name):
                if decorator.id in ['login_required', 'auth_required', 'jwt_required']:
                    auth_decorators.append(decorator.id)
            elif isinstance(decorator, ast.Call):
                if isinstance(decorator.func, ast.Name):
                    if decorator.func.id in ['login_required', 'auth_required', 'jwt_required']:
                        auth_decorators.append(decorator.func.id)
        
        return len(auth_decorators) > 0
    
    def check_route_validation(self, node: ast.FunctionDef) -> bool:
        """检查参数验证"""
        # 简化实现：检查是否使用验证库
        validation_patterns = [
            'request.form.get',
            'request.json.get',
            'request.args.get',
            'validate',
            'schema',
            'marshmallow',
            'pydantic'
        ]
        
        for child in ast.walk(node):
            if isinstance(child, ast.Call):
                if isinstance(child.func, ast.Attribute):
                    if any(pattern in child.func.attr for pattern in validation_patterns):
                        return True
                elif isinstance(child.func, ast.Name):
                    if child.func.id in validation_patterns:
                        return True
        
        return False
    
    def analyze_models(self) -> Dict[str, Any]:
        """分析数据模型"""
        model_files = self.find_files(['models.py', 'model.py'])
        
        for file_path in model_files:
            self.analyze_model_file(file_path)
        
        return {
            'total_models': len(self.model_metrics),
            'models': self.model_metrics,
            'issues': [issue for issue in self.issues if issue.rule_id.startswith('model_')]
        }
    
    def analyze_model_file(self, file_path: str) -> None:
        """分析模型文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            tree = ast.parse(content, filename=file_path)
            
            for node in ast.walk(tree):
                if isinstance(node, ast.ClassDef):
                    # 检查是否是模型类
                    if self.is_model_class(node):
                        self.analyze_model_class(node, file_path)
                        
        except Exception as e:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=0,
                column=0,
                severity='error',
                message=f'解析模型文件失败: {e}',
                rule_id='parse_error'
            ))
    
    def is_model_class(self, node: ast.ClassDef) -> bool:
        """检查是否是模型类"""
        # 检查基类
        for base in node.bases:
            if isinstance(base, ast.Name):
                if base.id in ['db.Model', 'Model', 'SQLAlchemyModel']:
                    return True
            elif isinstance(base, ast.Attribute):
                if base.attr == 'Model':
                    return True
        
        # 检查类装饰器
        for decorator in node.decorator_list:
            if isinstance(decorator, ast.Name):
                if decorator.id == 'dataclass':
                    return True
        
        return False
    
    def analyze_model_class(self, node: ast.ClassDef, file_path: str) -> None:
        """分析模型类"""
        fields_count = 0
        relationships_count = 0
        has_indexes = False
        has_validators = False
        
        for item in node.body:
            if isinstance(item, ast.Assign):
                for target in item.targets:
                    if isinstance(target, ast.Name):
                        # 检查字段类型
                        if isinstance(item.value, ast.Call):
                            if isinstance(item.value.func, ast.Name):
                                if item.value.func.id in ['Column', 'Field', 'String', 'Integer']:
                                    fields_count += 1
                                    
                                    # 检查索引
                                    for keyword in item.value.keywords:
                                        if keyword.arg == 'index' and keyword.value.value is True:
                                            has_indexes = True
                            
                            elif isinstance(item.value.func, ast.Attribute):
                                if item.value.func.attr in ['Column', 'Field', 'relationship']:
                                    if item.value.func.attr == 'relationship':
                                        relationships_count += 1
                                    else:
                                        fields_count += 1
        
        # 检查文档字符串
        has_docstring = ast.get_docstring(node) is not None
        
        metrics = ModelMetrics(
            name=node.name,
            fields_count=fields_count,
            relationships_count=relationships_count,
            has_indexes=has_indexes,
            has_validators=has_validators,
            docstring=has_docstring
        )
        
        self.model_metrics.append(metrics)
        
        # 检查问题
        if fields_count > 20:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=node.lineno,
                column=0,
                severity='warning',
                message=f'模型{node.name}字段过多({fields_count})',
                rule_id='model_too_many_fields',
                suggestion='考虑拆分模型或使用继承'
            ))
        
        if not has_docstring:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=node.lineno,
                column=0,
                severity='info',
                message=f'模型{node.name}缺少文档字符串',
                rule_id='model_missing_docstring',
                suggestion='添加模型文档说明'
            ))
    
    def analyze_templates(self) -> Dict[str, Any]:
        """分析模板文件"""
        template_dirs = ['templates', 'template']
        
        for template_dir in template_dirs:
            template_path = os.path.join(self.project_root, template_dir)
            if os.path.exists(template_path):
                self.analyze_template_directory(template_path)
        
        return {
            'template_files': len(self.template_files),
            'issues': [issue for issue in self.issues if issue.rule_id.startswith('template_')]
        }
    
    def analyze_template_directory(self, template_dir: str) -> None:
        """分析模板目录"""
        for root, dirs, files in os.walk(template_dir):
            for file in files:
                if file.endswith(('.html', '.htm', '.jinja', '.j2')):
                    file_path = os.path.join(root, file)
                    self.analyze_template_file(file_path)
    
    def analyze_template_file(self, file_path: str) -> None:
        """分析模板文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            self.template_files.append(file_path)
            
            # 检查模板问题
            self.check_template_security(file_path, content)
            self.check_template_structure(file_path, content)
            
        except Exception as e:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=0,
                column=0,
                severity='error',
                message=f'解析模板文件失败: {e}',
                rule_id='template_parse_error'
            ))
    
    def check_template_security(self, file_path: str, content: str) -> None:
        """检查模板安全问题"""
        lines = content.split('\n')
        
        for line_num, line in enumerate(lines, 1):
            # 检查XSS风险
            if '|safe' in line and '{{' in line:
                self.issues.append(FlaskIssue(
                    file_path=file_path,
                    line_number=line_num,
                    column=line.find('|safe'),
                    severity='warning',
                    message='使用|safe可能导致XSS攻击',
                    rule_id='template_xss_risk',
                    suggestion='确保内容安全或使用其他过滤方法'
                ))
            
            # 检查未转义输出
            if '{{' in line and '}}' in line and '|safe' not in line and 'url_for' not in line:
                # 这是一个简化的检查，实际需要更复杂的解析
                pass
    
    def check_template_structure(self, file_path: str, content: str) -> None:
        """检查模板结构"""
        lines = content.split('\n')
        
        # 检查是否继承基础模板
        has_extends = any('extends' in line for line in lines)
        
        if not has_extends and file_path.endswith('.html'):
            # 检查是否是基础模板
            is_base_template = any('block' in line for line in lines)
            
            if not is_base_template:
                self.issues.append(FlaskIssue(
                    file_path=file_path,
                    line_number=1,
                    column=0,
                    severity='info',
                    message='建议使用模板继承',
                    rule_id='template_missing_extends',
                    suggestion='创建基础模板并使用extends继承'
                ))
    
    def analyze_config(self) -> Dict[str, Any]:
        """分析配置文件"""
        config_files = self.find_files(['config.py', 'settings.py', 'app.py', '__init__.py'])
        
        for file_path in config_files:
            self.analyze_config_file(file_path)
        
        return {
            'config_files': len(self.config_files),
            'issues': [issue for issue in self.issues if issue.rule_id.startswith('config_')]
        }
    
    def analyze_config_file(self, file_path: str) -> None:
        """分析配置文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            # 检查配置问题
            self.check_config_security(file_path, content)
            self.check_config_structure(file_path, content)
            
        except Exception as e:
            self.issues.append(FlaskIssue(
                file_path=file_path,
                line_number=0,
                column=0,
                severity='error',
                message=f'解析配置文件失败: {e}',
                rule_id='config_parse_error'
          
