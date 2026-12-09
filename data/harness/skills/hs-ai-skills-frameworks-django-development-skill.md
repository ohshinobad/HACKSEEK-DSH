---
disable-model-invocation: true
name: hs-ai-skills-frameworks-django-development-skill
description: "Django Web框架技能｜当开发Django应用时，分析项目结构，优化ORM查询，解决性能问题。验证MVC架构，设计企业级Web应用，和最佳实践。"
metadata:
  tags: "django,web框架技能,ai-skills,frameworks,django-development,skill,md,当开发django应用时,分析项目结构,优化orm查询,解决性能问题,验证mvc架构,设计企业级web应用,和最佳实践"
  category: "ai-skills"
---

# Django Web框架技能

## 概述
Django是Python最强大的Web框架。不当的Django配置会导致性能问题、安全漏洞和维护困难。在开发Django应用前需要仔细分析项目需求。

**核心原则**: 好的Django应用应该遵循MTV模式、高效ORM、安全配置、易于扩展。坏的Django应用会导致性能瓶颈、安全风险和维护困难。

## 何时使用

**始终:**
- 开发企业级Web应用时
- 构建内容管理系统时
- 实现用户认证系统时
- 配置数据库ORM时
- 处理表单验证时

**触发短语:**
- "Django Web框架"
- "Python Web开发"
- "ORM查询优化"
- "MVC架构设计"
- "Django项目结构"
- "企业级Web应用"

## Django Web框架功能

### MTV架构
- 模型层设计
- 视图层处理
- 模板层渲染
- URL路由配置
- 中间件系统

### ORM系统
- 模型定义
- 查询优化
- 关系映射
- 数据迁移
- 原生SQL支持

### 用户认证
- 用户模型
- 权限系统
- 角色管理
- 会话管理
- 密码安全

### 管理后台
- 自动管理界面
- 自定义管理
- 批量操作
- 搜索过滤
- 导入导出

## 常见Django问题

### ORM性能问题
```
问题:
数据库查询慢，N+1查询问题

错误示例:
- 缺少select_related/prefetch_related
- 循环查询数据库
- 未使用数据库索引
- 复杂聚合查询

解决方案:
1. 使用select_related优化外键查询
2. 使用prefetch_related优化多对多查询
3. 添加适当的数据库索引
4. 使用缓存机制
```

### 安全配置问题
```
问题:
安全漏洞，数据泄露风险

错误示例:
- 调试模式在生产环境开启
- CSRF保护未启用
- SQL注入风险
- XSS攻击漏洞

解决方案:
1. 生产环境关闭DEBUG模式
2. 启用CSRF保护中间件
3. 使用ORM防止SQL注入
4. 模板自动转义防止XSS
```

### 项目结构问题
```
问题:
代码组织混乱，维护困难

错误示例:
- 应用职责不清晰
- 配置文件混乱
- 静态文件管理不当
- 模板结构不合理

解决方案:
1. 合理划分应用职责
2. 分环境配置管理
3. 统一静态文件处理
4. 优化模板继承结构
```

## 代码实现示例

### Django项目分析器
```python
import os
import re
import ast
from pathlib import Path
from typing import List, Dict, Any, Optional, Set
from dataclasses import dataclass
import importlib.util

@dataclass
class DjangoApp:
    """Django应用信息"""
    name: str
    path: str
    models: List[str]
    views: List[str]
    urls: List[str]
    issues: List[str]

@dataclass
class DjangoModel:
    """Django模型信息"""
    name: str
    file: str
    fields: List[str]
    relationships: List[str]
    issues: List[str]

@dataclass
class DjangoIssue:
    """Django问题"""
    severity: str  # critical, high, medium, low
    type: str
    file: str
    message: str
    suggestion: str
    line: Optional[int] = None

class DjangoAnalyzer:
    def __init__(self, project_path: str):
        self.project_path = Path(project_path)
        self.apps: List[DjangoApp] = []
        self.models: List[DjangoModel] = []
        self.issues: List[DjangoIssue] = []
        
    def analyze_project(self) -> Dict[str, Any]:
        """分析Django项目"""
        try:
            # 检查Django项目结构
            self.check_project_structure()
            
            # 分析配置文件
            self.analyze_settings()
            
            # 扫描应用
            self.scan_apps()
            
            # 分析模型
            self.analyze_models()
            
            # 分析视图
            self.analyze_views()
            
            # 分析URL配置
            self.analyze_urls()
            
            # 生成分析报告
            return self.generate_report()
            
        except Exception as e:
            return {'error': f'分析失败: {e}'}
    
    def check_project_structure(self) -> None:
        """检查Django项目结构"""
        # 检查manage.py
        manage_py = self.project_path / 'manage.py'
        if not manage_py.exists():
            self.issues.append(DjangoIssue(
                severity='critical',
                type='structure',
                file='manage.py',
                message='缺少manage.py文件',
                suggestion='创建Django标准项目结构'
            ))
        
        # 检查settings.py
        settings_py = self.project_path / 'settings.py'
        if not settings_py.exists():
            # 检查settings目录
            settings_dir = self.project_path / 'settings'
            if not settings_dir.exists():
                self.issues.append(DjangoIssue(
                    severity='critical',
                    type='structure',
                    file='settings.py',
                    message='缺少settings.py文件',
                    suggestion='创建Django配置文件'
                ))
    
    def analyze_settings(self) -> None:
        """分析settings配置"""
        settings_files = []
        
        # 查找settings.py或settings目录
        settings_py = self.project_path / 'settings.py'
        if settings_py.exists():
            settings_files.append(settings_py)
        else:
            settings_dir = self.project_path / 'settings'
            if settings_dir.exists():
                for file in settings_dir.glob('*.py'):
                    if file.name.startswith('__'):
                        continue
                    settings_files.append(file)
        
        for settings_file in settings_files:
            self.analyze_settings_file(settings_file)
    
    def analyze_settings_file(self, settings_file: Path) -> None:
        """分析单个settings文件"""
        try:
            with open(settings_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            # 检查DEBUG配置
            if 'DEBUG = True' in content:
                self.issues.append(DjangoIssue(
                    severity='high',
                    type='security',
                    file=str(settings_file),
                    message='DEBUG模式在生产环境中开启',
                    suggestion='生产环境应设置DEBUG = False'
                ))
            
            # 检查SECRET_KEY
            if 'SECRET_KEY' in content and not content.startswith('#'):
                # 检查是否硬编码
                if 'SECRET_KEY' in content and '=' in content.split('SECRET_KEY')[1].split('\n')[0]:
                    self.issues.append(DjangoIssue(
                        severity='high',
                        type='security',
                        file=str(settings_file),
                        message='SECRET_KEY硬编码在配置文件中',
                        suggestion='使用环境变量管理SECRET_KEY'
                    ))
            
            # 检查数据库配置
            if 'DATABASES' not in content:
                self.issues.append(DjangoIssue(
                    severity='high',
                    type='database',
                    file=str(settings_file),
                    message='缺少数据库配置',
                    suggestion='配置数据库连接'
                ))
            
            # 检查中间件配置
            required_middlewares = [
                'django.middleware.security.SecurityMiddleware',
                'django.contrib.sessions.middleware.SessionMiddleware',
                'django.middleware.common.CommonMiddleware',
                'django.middleware.csrf.CsrfViewMiddleware',
                'django.contrib.auth.middleware.AuthenticationMiddleware',
                'django.contrib.messages.middleware.MessageMiddleware'
            ]
            
            for middleware in required_middlewares:
                if middleware not in content:
                    self.issues.append(DjangoIssue(
                        severity='medium',
                        type='middleware',
                        file=str(settings_file),
                        message=f'缺少重要中间件: {middleware}',
                        suggestion='添加Django标准中间件'
                    ))
            
            # 检查INSTALLED_APPS
            if 'INSTALLED_APPS' not in content:
                self.issues.append(DjangoIssue(
                    severity='high',
                    type='apps',
                    file=str(settings_file),
                    message='缺少INSTALLED_APPS配置',
                    suggestion='配置已安装的应用'
                ))
        
        except Exception as e:
            self.issues.append(DjangoIssue(
                severity='medium',
                type='analysis',
                file=str(settings_file),
                message=f'settings文件分析失败: {e}',
                suggestion='检查文件语法和编码'
            ))
    
    def scan_apps(self) -> None:
        """扫描Django应用"""
        # 查找应用目录
        for item in self.project_path.iterdir():
            if item.is_dir() and not item.name.startswith('.') and item.name != '__pycache__':
                # 检查是否是Django应用
                if self.is_django_app(item):
                    app_info = self.analyze_app(item)
                    if app_info:
                        self.apps.append(app_info)
    
    def is_django_app(self, app_path: Path) -> bool:
        """检查是否是Django应用"""
        # 检查是否有__init__.py
        init_file = app_path / '__init__.py'
        if not init_file.exists():
            return False
        
        # 检查是否有models.py, views.py, urls.py
        required_files = ['models.py', 'views.py']
        for file_name in required_files:
            if not (app_path / file_name).exists():
                return False
        
        return True
    
    def analyze_app(self, app_path: Path) -> Optional[DjangoApp]:
        """分析Django应用"""
        app_name = app_path.name
        
        app_info = DjangoApp(
            name=app_name,
            path=str(app_path),
            models=[],
            views=[],
            urls=[],
            issues=[]
        )
        
        # 分析models.py
        models_file = app_path / 'models.py'
        if models_file.exists():
            app_info.models = self.extract_model_names(models_file)
        
        # 分析views.py
        views_file = app_path / 'views.py'
        if views_file.exists():
            app_info.views = self.extract_view_names(views_file)
        
        # 分析urls.py
        urls_file = app_path / 'urls.py'
        if urls_file.exists():
            app_info.urls = self.extract_url_patterns(urls_file)
        
        # 验证应用结构
        self.validate_app(app_info)
        
        return app_info
    
    def extract_model_names(self, models_file: Path) -> List[str]:
        """提取模型名称"""
        try:
            with open(models_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            # 简单的类名提取
            model_names = []
            tree = ast.parse(content)
            
            for node in ast.walk(tree):
                if isinstance(node, ast.ClassDef):
                    # 检查是否继承自models.Model
                    if self.is_django_model(node):
                        model_names.append(node.name)
            
            return model_names
        
        except Exception:
            return []
    
    def is_django_model(self, node: ast.ClassDef) -> bool:
        """检查是否是Django模型"""
        if not node.bases:
            return False
        
        for base in node.bases:
            if isinstance(base, ast.Name) and base.id == 'Model':
                return True
            elif isinstance(base, ast.Attribute):
                if base.attr == 'Model':
                    return True
        
        return False
    
    def extract_view_names(self, views_file: Path) -> List[str]:
        """提取视图名称"""
        try:
            with open(views_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            view_names = []
            tree = ast.parse(content)
            
            for node in ast.walk(tree):
                if isinstance(node, ast.FunctionDef):
                    # 检查是否是视图函数
                    if self.is_django_view(node):
                        view_names.append(node.name)
                elif isinstance(node, ast.ClassDef):
                    # 检查是否是视图类
                    if self.is_django_class_view(node):
                        view_names.append(node.name)
            
            return view_names
        
        except Exception:
            return []
    
    def is_django_view(self, node: ast.FunctionDef) -> bool:
        """检查是否是Django视图函数"""
        # 简化实现，检查是否有request参数
        if node.args.args and len(node.args.args) >= 1:
            first_arg = node.args.args[0]
            if isinstance(first_arg, ast.arg) and first_arg.arg == 'request':
                return True
        return False
    
    def is_django_class_view(self, node: ast.ClassDef) -> bool:
        """检查是否是Django类视图"""
        if not node.bases:
            return False
        
        for base in node.bases:
            if isinstance(base, ast.Name):
                # 检查常见的Django视图基类
                view_bases = ['View', 'TemplateView', 'ListView', 'DetailView', 'CreateView', 'UpdateView', 'DeleteView']
                if base.id in view_bases:
                    return True
            elif isinstance(base, ast.Attribute):
                if base.attr in view_bases:
                    return True
        
        return False
    
    def extract_url_patterns(self, urls_file: Path) -> List[str]:
        """提取URL模式"""
        try:
            with open(urls_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            url_patterns = []
            
            # 简单的正则匹配
            path_pattern = r'path\([\'"]([^\'"]+)[\'"]'
            re_pattern = r'url\([\'"]r?([^\'"]+)[\'"]'
            
            paths = re.findall(path_pattern, content)
            urls = re.findall(re_pattern, content)
            
            url_patterns.extend(paths)
            url_patterns.extend(urls)
            
            return url_patterns
        
        except Exception:
            return []
    
    def validate_app(self, app: DjangoApp) -> None:
        """验证应用结构"""
        # 检查模型数量
        if len(app.models) == 0:
            app.issues.append('应用没有定义模型')
            self.issues.append(DjangoIssue(
                severity='medium',
                type='model',
                file=app.path,
                message=f'应用{app.name}没有定义模型',
                suggestion='考虑是否需要数据模型'
            ))
        
        # 检查视图数量
        if len(app.views) == 0:
            app.issues.append('应用没有定义视图')
            self.issues.append(DjangoIssue(
                severity='medium',
                type='view',
                file=app.path,
                message=f'应用{app.name}没有定义视图',
                suggestion='添加视图处理请求'
            ))
        
        # 检查URL配置
        if len(app.urls) == 0:
            app.issues.append('应用没有URL配置')
            self.issues.append(DjangoIssue(
                severity='medium',
                type='url',
                file=app.path,
                message=f'应用{app.name}没有URL配置',
                suggestion='添加URL路由配置'
            ))
    
    def analyze_models(self) -> None:
        """分析模型定义"""
        for app in self.apps:
            models_file = Path(app.path) / 'models.py'
            if models_file.exists():
                self.analyze_model_file(models_file, app.name)
    
    def analyze_model_file(self, models_file: Path, app_name: str) -> None:
        """分析模型文件"""
        try:
            with open(models_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            tree = ast.parse(content)
            
            for node in ast.walk(tree):
                if isinstance(node, ast.ClassDef) and self.is_django_model(node):
                    model_info = self.parse_django_model(node, str(models_file))
                    if model_info:
                        self.models.append(model_info)
                        self.validate_model(model_info)
        
        except Exception as e:
            self.issues.append(DjangoIssue(
                severity='medium',
                type='analysis',
                file=str(models_file),
                message=f'模型文件分析失败: {e}',
                suggestion='检查文件语法和编码'
            ))
    
    def parse_django_model(self, node: ast.ClassDef, file_path: str) -> Optional[DjangoModel]:
        """解析Django模型"""
        if not node.name:
            return None
        
        model_info = DjangoModel(
            name=node.name,
            file=file_path,
            fields=[],
            relationships=[],
            issues=[]
        )
        
        # 解析字段
        for item in node.body:
            if isinstance(item, ast.Assign):
                for target in item.targets:
                    if isinstance(target, ast.Name):
                        field_name = target.id
                        model_info.fields.append(field_name)
                        
                        # 检查是否是关系字段
                        if self.is_relationship_field(item):
                            model_info.relationships.append(field_name)
        
        return model_info
    
    def is_relationship_field(self, node: ast.Assign) -> bool:
        """检查是否是关系字段"""
        if not node.value:
            return False
        
        # 检查常见的Django关系字段
        relationship_fields = [
            'ForeignKey', 'OneToOneField', 'ManyToManyField', 'ManyToManyRel'
        ]
        
        if isinstance(node.value, ast.Call):
            if isinstance(node.value.func, ast.Name):
                return node.value.func.id in relationship_fields
            elif isinstance(node.value.func, ast.Attribute):
                return node.value.func.attr in relationship_fields
        
        return False
    
    def validate_model(self, model: DjangoModel) -> None:
        """验证模型定义"""
        # 检查字段数量
        if len(model.fields) == 0:
            model.issues.append('模型没有字段')
            self.issues.append(DjangoIssue(
                severity='medium',
                type='model',
                file=model.file,
                message=f'模型{model.name}没有字段',
                suggestion='添加必要的字段定义',
                line=None
            ))
        
        # 检查是否缺少主键
        if 'id' not in model.fields and 'pk' not in model.fields:
            # 检查是否有显式主键
            has_primary_key = False
            for field in model.fields:
                if field.lower() in ['id', 'pk', 'uuid']:
                    has_primary_key = True
                    break
            
            if not has_primary_key:
                model.issues.append('模型缺少主键字段')
                self.issues.append(DjangoIssue(
                    severity='low',
                    type='model',
                    file=model.file,
                    message=f'模型{model.name}缺少主键字段',
                    suggestion='Django会自动添加id字段，或显式定义主键'
                ))
    
    def analyze_views(self) -> None:
        """分析视图定义"""
        for app in self.apps:
            views_file = Path(app.path) / 'views.py'
            if views_file.exists():
                self.analyze_view_file(views_file, app.name)
    
    def analyze_view_file(self, views_file: Path, app_name: str) -> None:
        """分析视图文件"""
        try:
            with open(views_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            tree = ast.parse(content)
            
            for node in ast.walk(tree):
                if isinstance(node, ast.FunctionDef) and self.is_django_view(node):
                    self.validate_view_function(node, str(views_file))
                elif isinstance(node, ast.ClassDef) and self.is_django_class_view(node):
                    self.validate_class_view(node, str(views_file))
        
        except Exception as e:
            self.issues.append(DjangoIssue(
                severity='medium',
                type='analysis',
                file=str(views_file),
                message=f'视图文件分析失败: {e}',
                suggestion='检查文件语法和编码'
            ))
    
    def validate_view_function(self, node: ast.FunctionDef, file_path: str) -> None:
        """验证视图函数"""
        # 检查返回值
        has_return = False
        for child in ast.walk(node):
            if isinstance(child, ast.Return):
                has_return = True
                break
        
        if not has_return:
            self.issues.append(DjangoIssue(
                severity='medium',
                type='view',
                file=file_path,
                message=f'视图函数{node.name}缺少返回值',
                suggestion='视图函数必须返回HttpResponse或渲染模板',
                line=node.lineno
            ))
    
    def validate_class_view(self, node: ast.ClassDef, file_path: str) -> None:
        """验证类视图"""
        # 检查是否继承自正确的基类
        has_valid_base = False
        for base in node.bases:
            if isinstance(base, ast.Name) and base.id == 'View':
                has_valid_base = True
                break
            elif isinstance(base, ast.Attribute) and base.attr == 'View':
                has_valid_base = True
                break
        
        if 
