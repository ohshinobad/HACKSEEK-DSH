---
disable-model-invocation: true
name: hs-ai-skills-frameworks-fastapi-setup-skill
description: "FastAPI高性能API技能｜当开发FastAPI应用时，分析路由设计，优化异步处理，解决性能问题。验证API架构，设计高性能服务，和最佳实践。"
metadata:
  tags: "fastapi高性能api技能,ai-skills,frameworks,fastapi-setup,skill,md,当开发fastapi应用时,分析路由设计,优化异步处理,解决性能问题,验证api架构,设计高性能服务,和最佳实践"
  category: "ai-skills"
---

# FastAPI高性能API技能

## 概述
FastAPI是Python最现代化的高性能Web框架。不当的FastAPI配置会导致性能问题、安全漏洞和维护困难。在开发FastAPI应用前需要仔细分析架构需求。

**核心原则**: 好的FastAPI应用应该高性能、类型安全、自动文档化、易于测试。坏的FastAPI应用会导致性能瓶颈、类型错误和维护困难。

## 何时使用

**始终:**
- 开发高性能API时
- 构建微服务架构时
- 实现异步处理时
- 配置自动文档时
- 处理数据验证时

**触发短语:**
- "FastAPI高性能API"
- "Python异步Web框架"
- "API性能优化"
- "类型安全API"
- "FastAPI路由设计"
- "异步API开发"

## FastAPI高性能API功能

### 路由系统
- RESTful路由设计
- 路径参数验证
- 查询参数处理
- 请求体验证
- 响应模型定义

### 异步处理
- 异步路由处理
- 并发请求管理
- 异步数据库操作
- 后台任务处理
- WebSocket支持

### 数据验证
- Pydantic模型验证
- 类型注解支持
- 自定义验证器
- 数据序列化
- 错误处理机制

### 自动文档
- OpenAPI规范生成
- Swagger UI集成
- ReDoc文档界面
- 交互式API测试
- 文档自定义配置

## 常见FastAPI问题

### 性能瓶颈
```
问题:
API响应慢，并发能力差

错误示例:
- 同步阻塞操作
- 数据库连接未复用
- 缺乏缓存机制
- 内存泄漏问题

解决方案:
1. 使用异步操作避免阻塞
2. 配置数据库连接池
3. 添加适当的缓存策略
4. 实施内存监控和清理
```

### 数据验证问题
```
问题:
数据验证不严格，类型错误频发

错误示例:
- 缺少输入验证
- 类型注解不完整
- 验证规则不合理
- 错误信息不清晰

解决方案:
1. 完善Pydantic模型定义
2. 添加严格的类型注解
3. 实施自定义验证规则
4. 提供清晰的错误信息
```

### 文档生成问题
```
问题:
API文档不完整，用户体验差

错误示例:
- 缺少响应模型
- 参数描述缺失
- 示例数据不完整
- 文档配置错误

解决方案:
1. 完善响应模型定义
2. 添加详细的参数描述
3. 提供完整的示例数据
4. 正确配置文档选项
```

## 代码实现示例

### FastAPI应用分析器
```python
import ast
import os
import json
from typing import List, Dict, Any, Optional, Set
from dataclasses import dataclass
from pathlib import Path
import importlib.util
import sys

@dataclass
class FastAPIRoute:
    """FastAPI路由信息"""
    path: str
    method: str
    function_name: str
    file: str
    line: int
    issues: List[str]

@dataclass
class FastAPIModel:
    """FastAPI模型信息"""
    name: str
    file: str
    line: int
    fields: List[str]
    issues: List[str]

@dataclass
class FastAPIIssue:
    """FastAPI问题"""
    severity: str  # critical, high, medium, low
    type: str
    file: str
    message: str
    suggestion: str
    line: Optional[int] = None

class FastAPIAnalyzer:
    def __init__(self, app_path: str):
        self.app_path = Path(app_path)
        self.routes: List[FastAPIRoute] = []
        self.models: List[FastAPIModel] = []
        self.issues: List[FastAPIIssue] = []
        
    def analyze_application(self) -> Dict[str, Any]:
        """分析FastAPI应用"""
        try:
            # 扫描Python文件
            python_files = self.find_python_files()
            
            for file_path in python_files:
                self.analyze_python_file(file_path)
            
            # 分析依赖配置
            self.analyze_dependencies()
            
            # 分析配置文件
            self.analyze_configuration()
            
            # 生成分析报告
            return self.generate_report()
            
        except Exception as e:
            return {'error': f'分析失败: {e}'}
    
    def find_python_files(self) -> List[Path]:
        """查找Python文件"""
        python_files = []
        
        for root, dirs, files in os.walk(self.app_path):
            # 跳过虚拟环境和缓存目录
            dirs[:] = [d for d in dirs if not d.startswith('.') and d not in ['venv', 'env', '__pycache__', 'node_modules']]
            
            for file in files:
                if file.endswith('.py'):
                    python_files.append(Path(root) / file)
        
        return python_files
    
    def analyze_python_file(self, file_path: Path) -> None:
        """分析Python文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            # 解析AST
            tree = ast.parse(content)
            
            # 查找FastAPI应用
            fastapi_apps = self.find_fastapi_apps(tree, str(file_path))
            
            # 分析路由
            self.analyze_routes(tree, str(file_path), fastapi_apps)
            
            # 分析模型
            self.analyze_models(tree, str(file_path))
            
            # 分析代码质量
            self.analyze_code_quality(tree, str(file_path))
            
        except Exception as e:
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='analysis',
                file=str(file_path),
                message=f'文件分析失败: {e}',
                suggestion='检查文件语法和编码'
            ))
    
    def find_fastapi_apps(self, tree: ast.AST, file_path: str) -> List[str]:
        """查找FastAPI应用实例"""
        fastapi_apps = []
        
        for node in ast.walk(tree):
            if isinstance(node, ast.Assign):
                for target in node.targets:
                    if isinstance(target, ast.Name):
                        # 检查是否是FastAPI实例
                        if (isinstance(node.value, ast.Call) and 
                            isinstance(node.value.func, ast.Name) and 
                            node.value.func.id == 'FastAPI'):
                            fastapi_apps.append(target.id)
                        elif (isinstance(node.value, ast.Call) and 
                              isinstance(node.value.func, ast.Attribute) and 
                              node.value.func.attr == 'FastAPI'):
                            fastapi_apps.append(target.id)
        
        return fastapi_apps
    
    def analyze_routes(self, tree: ast.AST, file_path: str, fastapi_apps: List[str]) -> None:
        """分析路由定义"""
        for node in ast.walk(tree):
            if isinstance(node, ast.Call):
                # 检查路由装饰器
                if (isinstance(node.func, ast.Attribute) and 
                    node.func.attr in ['get', 'post', 'put', 'delete', 'patch', 'options', 'head']):
                    
                    # 获取路由信息
                    route_info = self.extract_route_info(node, file_path, fastapi_apps)
                    if route_info:
                        self.routes.append(route_info)
                        self.validate_route(route_info)
    
    def extract_route_info(self, node: ast.Call, file_path: str, fastapi_apps: List[str]) -> Optional[FastAPIRoute]:
        """提取路由信息"""
        try:
            # 获取HTTP方法
            method = node.func.attr.upper()
            
            # 获取路径
            path = '/'
            if node.args and isinstance(node.args[0], ast.Str):
                path = node.args[0].s
            elif node.args and isinstance(node.args[0], ast.Constant):
                path = node.args[0].value
            
            # 查找装饰的函数
            function_name = None
            line = node.lineno
            
            # 向上查找装饰的函数定义
            parent = self.find_parent_function(node)
            if parent and isinstance(parent, ast.FunctionDef):
                function_name = parent.name
            
            if function_name:
                return FastAPIRoute(
                    path=path,
                    method=method,
                    function_name=function_name,
                    file=file_path,
                    line=line,
                    issues=[]
                )
        
        except Exception:
            pass
        
        return None
    
    def find_parent_function(self, node: ast.AST) -> Optional[ast.AST]:
        """查找父级函数定义"""
        # 这是一个简化的实现，实际需要更复杂的AST遍历
        return None
    
    def validate_route(self, route: FastAPIRoute) -> None:
        """验证路由设计"""
        # 检查RESTful规范
        if not self.is_restful_path(route.path):
            route.issues.append('路径不符合RESTful规范')
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='design',
                file=route.file,
                message=f'路由路径不符合RESTful规范: {route.method} {route.path}',
                suggestion='使用名词复数形式，避免动词',
                line=route.line
            ))
        
        # 检查参数验证
        if self.has_parameters(route.path) and not self.has_validation(route.function_name):
            route.issues.append('缺少参数验证')
            self.issues.append(FastAPIIssue(
                severity='high',
                type='validation',
                file=route.file,
                message=f'路由缺少参数验证: {route.method} {route.path}',
                suggestion='添加Pydantic模型进行参数验证',
                line=route.line
            ))
    
    def is_restful_path(self, path: str) -> bool:
        """检查路径是否符合RESTful规范"""
        # 检查是否包含动词
        verbs = ['get', 'post', 'put', 'delete', 'patch', 'create', 'update', 'remove']
        path_parts = path.strip('/').split('/')
        
        for part in path_parts:
            if part.lower() in verbs:
                return False
        
        return True
    
    def has_parameters(self, path: str) -> bool:
        """检查路径是否包含参数"""
        return '{' in path and '}' in path
    
    def has_validation(self, function_name: str) -> bool:
        """检查函数是否有验证逻辑"""
        # 简化实现，实际需要分析函数体
        return False
    
    def analyze_models(self, tree: ast.AST, file_path: str) -> None:
        """分析Pydantic模型"""
        for node in ast.walk(tree):
            if isinstance(node, ast.ClassDef):
                # 检查是否是Pydantic模型
                if self.is_pydantic_model(node):
                    model_info = self.parse_pydantic_model(node, file_path)
                    if model_info:
                        self.models.append(model_info)
                        self.validate_model(model_info)
    
    def is_pydantic_model(self, node: ast.ClassDef) -> bool:
        """检查是否是Pydantic模型"""
        if not node.bases:
            return False
        
        for base in node.bases:
            if isinstance(base, ast.Name) and base.id == 'BaseModel':
                return True
            elif isinstance(base, ast.Attribute) and base.attr == 'BaseModel':
                return True
        
        return False
    
    def parse_pydantic_model(self, node: ast.ClassDef, file_path: str) -> Optional[FastAPIModel]:
        """解析Pydantic模型"""
        if not node.name:
            return None
        
        model_info = FastAPIModel(
            name=node.name,
            file=file_path,
            line=node.lineno,
            fields=[],
            issues=[]
        )
        
        # 解析字段
        for item in node.body:
            if isinstance(item, ast.AnnAssign) and isinstance(item.target, ast.Name):
                model_info.fields.append(item.target.id)
        
        return model_info
    
    def validate_model(self, model: FastAPIModel) -> None:
        """验证Pydantic模型"""
        # 检查字段类型注解
        if len(model.fields) == 0:
            model.issues.append('模型没有字段')
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='model',
                file=model.file,
                message=f'模型没有字段: {model.name}',
                suggestion='添加必要的字段定义',
                line=model.line
            ))
        
        # 检查模型命名规范
        if not model.name.endswith('Model') and not model.name.endswith('DTO'):
            model.issues.append('模型命名不规范')
            self.issues.append(FastAPIIssue(
                severity='low',
                type='naming',
                file=model.file,
                message=f'模型命名不规范: {model.name}',
                suggestion='使用Model或DTO后缀',
                line=model.line
            ))
    
    def analyze_code_quality(self, tree: ast.AST, file_path: str) -> None:
        """分析代码质量"""
        # 检查函数复杂度
        for node in ast.walk(tree):
            if isinstance(node, ast.FunctionDef):
                complexity = self.calculate_complexity(node)
                if complexity > 10:
                    self.issues.append(FastAPIIssue(
                        severity='medium',
                        type='quality',
                        file=file_path,
                        message=f'函数复杂度过高: {node.name} (复杂度: {complexity})',
                        suggestion='拆分复杂函数为多个小函数',
                        line=node.lineno
                    ))
        
        # 检查异步使用
        self.check_async_usage(tree, file_path)
    
    def calculate_complexity(self, node: ast.FunctionDef) -> int:
        """计算函数复杂度"""
        complexity = 1
        
        for child in ast.walk(node):
            if isinstance(child, (ast.If, ast.For, ast.While, ast.Try)):
                complexity += 1
            elif isinstance(child, ast.BoolOp):
                complexity += len(child.values) - 1
        
        return complexity
    
    def check_async_usage(self, tree: ast.AST, file_path: str) -> None:
        """检查异步使用"""
        has_async_def = False
        has_await = False
        
        for node in ast.walk(tree):
            if isinstance(node, ast.AsyncFunctionDef):
                has_async_def = True
            elif isinstance(node, ast.Await):
                has_await = True
        
        if has_async_def and not has_await:
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='async',
                file=file_path,
                message='异步函数中没有使用await',
                suggestion='在异步函数中使用await关键字'
            ))
    
    def analyze_dependencies(self) -> None:
        """分析依赖配置"""
        requirements_path = self.app_path / 'requirements.txt'
        pyproject_path = self.app_path / 'pyproject.toml'
        
        if requirements_path.exists():
            self.analyze_requirements_txt(requirements_path)
        elif pyproject_path.exists():
            self.analyze_pyproject_toml(pyproject_path)
        else:
            self.issues.append(FastAPIIssue(
                severity='high',
                type='dependency',
                file='requirements',
                message='缺少依赖配置文件',
                suggestion='创建requirements.txt或pyproject.toml文件'
            ))
    
    def analyze_requirements_txt(self, requirements_path: Path) -> None:
        """分析requirements.txt"""
        try:
            with open(requirements_path, 'r', encoding='utf-8') as f:
                requirements = f.read().strip().split('\n')
            
            # 检查必要依赖
            required_deps = ['fastapi', 'uvicorn']
            performance_deps = ['pydantic', 'python-multipart']
            
            for dep in required_deps:
                if not any(dep.lower() in req.lower() for req in requirements):
                    self.issues.append(FastAPIIssue(
                        severity='high',
                        type='dependency',
                        file=str(requirements_path),
                        message=f'缺少必要依赖: {dep}',
                        suggestion=f'添加{dep}到requirements.txt'
                    ))
            
            for dep in performance_deps:
                if not any(dep.lower() in req.lower() for req in requirements):
                    self.issues.append(FastAPIIssue(
                        severity='medium',
                        type='dependency',
                        file=str(requirements_path),
                        message=f'建议添加依赖: {dep}',
                        suggestion=f'添加{dep}提升性能'
                    ))
        
        except Exception as e:
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='analysis',
                file=str(requirements_path),
                message=f'requirements.txt分析失败: {e}',
                suggestion='检查文件格式和编码'
            ))
    
    def analyze_pyproject_toml(self, pyproject_path: Path) -> None:
        """分析pyproject.toml"""
        try:
            with open(pyproject_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            # 简单检查是否包含FastAPI
            if 'fastapi' not in content.lower():
                self.issues.append(FastAPIIssue(
                    severity='high',
                    type='dependency',
                    file=str(pyproject_path),
                    message='缺少FastAPI依赖',
                    suggestion='添加FastAPI到依赖列表'
                ))
        
        except Exception as e:
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='analysis',
                file=str(pyproject_path),
                message=f'pyproject.toml分析失败: {e}',
                suggestion='检查文件格式和编码'
            ))
    
    def analyze_configuration(self) -> None:
        """分析配置文件"""
        # 检查是否有主应用文件
        main_files = ['main.py', 'app.py', 'server.py']
        has_main_file = False
        
        for main_file in main_files:
            if (self.app_path / main_file).exists():
                has_main_file = True
                break
        
        if not has_main_file:
            self.issues.append(FastAPIIssue(
                severity='medium',
                type='structure',
                file='structure',
                message='缺少主应用文件',
                suggestion='创建main.py或app.py文件'
            ))
    
    def generate_report(self) -> Dict[str, Any]:
        """生成分析报告"""
        summary = {
            'total_issues': len(self.issues),
            'critical_issues': len([i for i in self.issues if i.severity == 'critical']),
            'high_issues': len([i for i in self.issues if i.severity == 'high']),
            'medium_issues': len([i for i in self.issues if i.severity == 'medium']),
            'low_issues': len([i for i in self.issues if i.severity == 'low']),
            'total_routes': len(self.routes),
            'total_models': len(self.models)
        }
        
        recommendations = self.generate_recommendations()
        
        return {
            'summary': summary,
            'routes': [self.route_to_dict(r) for r in self.routes],
            'models': [self.model_to_dict(m) for m in self.models],
            'issues': [self.issue_to_dict(i) for i in self.issues],
            'recommendations': recommendations,
            'health_score': self.calculate_health_score(summary)
        }
    
    def route_to_dict(self, route: FastAPIRoute) -> Dict[str, Any]:
        """将路由转换为字典"""
        return {
            'path': route.path,
            'method': route.method,
            'function_name': route.function_name,
            'file': route.file,
            'line': route.line,
            'issues': route.issues
        }
    
    def model_to_dict(self, model: FastAPIModel) -> Dict[str, Any]:
        """将模型转换为字典"""
        return {
            'name': model.name,
            'file': model.file,
            'line': model.line,
            'fields': model.fields,
            'issues': model.issues
        }
    
    def issue_to_dict(self, issue: FastAPIIssue) -> Dict[str, Any]:
        """将问题转换为字典"""
        return {
            'severity': issue.severity,
            'type': issue.type,
            'file': issue.file,
            'message': issue.message,
            'suggestion': issue.suggestion,
            'line': issue.line
        }
    
    def generate_recommendations(self) -> List[Dict[str, str]]:
        """生成优化建议"""
        recommendations = []
        
        # 基于问题类型生成建议
        issue_types = {}
        for issue in self.issues:
            issue_types[issue.type] = issue_types.get(issue.type, 0) + 1
        
        if issue_types.get('validation', 0) > 0:
            recommendations.append({
                'priority': 'high',
                'type': 'validation',
                'message': f'发现{issue_types["validation"]}个验证问题',
                suggestion: '完善Pydantic模型验证'
            })
        
        if issue_types.get('performance', 0) > 0:
            recommendations.append({
                'priority': 'medium',
                'type': 'performance',
                'message': f'发现{issue_types["performance"]}个性能问题',
                suggestion: '优化异步处理和数据库连接'
            })
        
        if issue_types.get('design', 0) > 0:
            recommendations.append({
                'priority': 'medium',
                'type': 'design',
                'message': f'发现{issue_types["design"]}个设计问题',
                suggestion: '遵循RESTful API设计原则'
            })
        
        return recommendations
    
    def calculate_health_score(self, summary: Dict[str, int]) -> int:
        """计算健康评分"""
        score = 100
        
        score -= summary
