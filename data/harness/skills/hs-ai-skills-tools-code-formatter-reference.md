---
disable-model-invocation: true
name: hs-ai-skills-tools-code-formatter-reference
description: "代码格式化器参考文档｜# 代码格式化器参考文档"
metadata:
  tags: "代码格式化器参考文档,ai-skills,tools,code-formatter,reference,md"
  category: "ai-skills"
---

# 代码格式化器参考文档

## 代码格式化器概述

### 什么是代码格式化器
代码格式化器是一个自动化工具，用于按照预定义的规则和标准统一格式化源代码。该工具支持多种编程语言，提供灵活的配置选项，能够自动处理缩进、空格、换行、引号、分号等格式问题，确保代码风格的一致性和可读性。

### 主要功能
- **多语言支持**: 支持JavaScript、TypeScript、Python、Java、C#、Go等多种编程语言
- **格式化引擎**: 集成Prettier、Black、ESLint等主流格式化工具
- **自定义规则**: 支持自定义格式化规则和代码风格
- **批量处理**: 支持单文件、目录、项目级别的批量格式化
- **验证检查**: 格式化前后的验证和质量检查
- **IDE集成**: 与主流IDE和编辑器的无缝集成
- **CI/CD集成**: 支持持续集成和持续部署流程
- **报告生成**: 详细的格式化报告和统计信息

## 格式化引擎

### 通用格式化引擎
```python
# formatter_engine.py
import os
import subprocess
from typing import Dict, List, Any, Optional, Union
from dataclasses import dataclass
from enum import Enum
from pathlib import Path
import json
import yaml

class Language(Enum):
    JAVASCRIPT = "javascript"
    TYPESCRIPT = "typescript"
    PYTHON = "python"
    JAVA = "java"
    CSHARP = "csharp"
    GO = "go"
    RUST = "rust"
    CPP = "cpp"
    PHP = "php"
    RUBY = "ruby"

class FormatterType(Enum):
    PRETTIER = "prettier"
    BLACK = "black"
    AUTOPEP8 = "autopep8"
    YAPF = "yapf"
    ESLINT = "eslint"
    GOOGLE_JAVA_FORMAT = "google_java_format"
    DOTNET_FORMAT = "dotnet_format"
    GOFMT = "gofmt"
    RUSTFMT = "rustfmt"
    CLANG_FORMAT = "clang_format"

@dataclass
class FormatResult:
    success: bool
    file_path: str
    original_content: str
    formatted_content: str
    changes_made: bool
    error_message: Optional[str] = None
    warnings: List[str] = None

@dataclass
class FormatterConfig:
    language: Language
    formatter_type: FormatterType
    config_file: Optional[str] = None
    options: Dict[str, Any] = None
    file_extensions: List[str] = None
    ignore_patterns: List[str] = None

class FormatterEngine:
    def __init__(self):
        self.formatters = {}
        self.configs = {}
        self._setup_default_formatters()
    
    def _setup_default_formatters(self):
        """设置默认格式化器"""
        self.formatters = {
            FormatterType.PRETTIER: PrettierFormatter(),
            FormatterType.BLACK: BlackFormatter(),
            FormatterType.AUTOPEP8: Autopep8Formatter(),
            FormatterType.YAPF: YAPFFormatter(),
            FormatterType.ESLINT: ESLintFormatter(),
            FormatterType.GOOGLE_JAVA_FORMAT: GoogleJavaFormatter(),
            FormatterType.DOTNET_FORMAT: DotnetFormatter(),
            FormatterType.GOFMT: GofmtFormatter(),
            FormatterType.RUSTFMT: RustfmtFormatter(),
            FormatterType.CLANG_FORMAT: ClangFormatter()
        }
    
    def register_formatter(self, formatter_type: FormatterType, formatter):
        """注册格式化器"""
        self.formatters[formatter_type] = formatter
    
    def format_file(self, file_path: str, config: FormatterConfig) -> FormatResult:
        """格式化单个文件"""
        try:
            # 检查文件是否存在
            if not os.path.exists(file_path):
                return FormatResult(
                    success=False,
                    file_path=file_path,
                    original_content="",
                    formatted_content="",
                    changes_made=False,
                    error_message=f"文件不存在: {file_path}"
                )
            
            # 读取文件内容
            with open(file_path, 'r', encoding='utf-8') as f:
                original_content = f.read()
            
            # 获取格式化器
            formatter = self.formatters.get(config.formatter_type)
            if not formatter:
                return FormatResult(
                    success=False,
                    file_path=file_path,
                    original_content=original_content,
                    formatted_content="",
                    changes_made=False,
                    error_message=f"不支持的格式化器: {config.formatter_type}"
                )
            
            # 格式化文件
            result = formatter.format(file_path, original_content, config)
            
            return result
            
        except Exception as e:
            return FormatResult(
                success=False,
                file_path=file_path,
                original_content="",
                formatted_content="",
                changes_made=False,
                error_message=str(e)
            )
    
    def format_directory(self, directory_path: str, config: FormatterConfig, 
                        recursive: bool = True) -> List[FormatResult]:
        """格式化目录"""
        results = []
        
        # 获取文件列表
        files = self._get_files_to_format(directory_path, config, recursive)
        
        for file_path in files:
            result = self.format_file(file_path, config)
            results.append(result)
        
        return results
    
    def _get_files_to_format(self, directory_path: str, config: FormatterConfig, 
                           recursive: bool) -> List[str]:
        """获取需要格式化的文件列表"""
        files = []
        directory = Path(directory_path)
        
        # 遍历目录
        pattern = "**/*" if recursive else "*"
        for file_path in directory.glob(pattern):
            if file_path.is_file():
                # 检查文件扩展名
                if config.file_extensions:
                    if file_path.suffix not in config.file_extensions:
                        continue
                
                # 检查忽略模式
                if config.ignore_patterns:
                    if any(file_path.match(pattern) for pattern in config.ignore_patterns):
                        continue
                
                files.append(str(file_path))
        
        return files
    
    def check_format(self, file_path: str, config: FormatterConfig) -> bool:
        """检查文件格式是否正确"""
        result = self.format_file(file_path, config)
        return result.success and not result.changes_made
    
    def load_config(self, config_file: str) -> Dict[str, Any]:
        """加载配置文件"""
        try:
            with open(config_file, 'r', encoding='utf-8') as f:
                if config_file.endswith('.json'):
                    return json.load(f)
                elif config_file.endswith(('.yml', '.yaml')):
                    return yaml.safe_load(f)
                else:
                    raise ValueError(f"不支持的配置文件格式: {config_file}")
        except Exception as e:
            print(f"加载配置文件失败: {e}")
            return {}

# 基础格式化器抽象类
class BaseFormatter:
    def format(self, file_path: str, content: str, config: FormatterConfig) -> FormatResult:
        """格式化文件内容"""
        raise NotImplementedError
    
    def check_available(self) -> bool:
        """检查格式化工具是否可用"""
        raise NotImplementedError

class PrettierFormatter(BaseFormatter):
    def __init__(self):
        self.command = "prettier"
    
    def format(self, file_path: str, content: str, config: FormatterConfig) -> FormatResult:
        """使用Prettier格式化"""
        try:
            # 构建命令
            cmd = [self.command]
            
            # 添加配置文件
            if config.config_file:
                cmd.extend(['--config', config.config_file])
            
            # 添加选项
            if config.options:
                for key, value in config.options.items():
                    if isinstance(value, bool) and value:
                        cmd.append(f"--{key}")
                    elif not isinstance(value, bool):
                        cmd.extend([f"--{key}", str(value)])
            
            cmd.append(file_path)
            
            # 执行命令
            result = subprocess.run(cmd, capture_output=True, text=True, encoding='utf-8')
            
            if result.returncode == 0:
                formatted_content = result.stdout
                
                return FormatResult(
                    success=True,
                    file_path=file_path,
                    original_content=content,
                    formatted_content=formatted_content,
                    changes_made=content != formatted_content
                )
            else:
                return FormatResult(
                    success=False,
                    file_path=file_path,
                    original_content=content,
                    formatted_content="",
                    changes_made=False,
                    error_message=result.stderr
                )
        
        except Exception as e:
            return FormatResult(
                success=False,
                file_path=file_path,
                original_content=content,
                formatted_content="",
                changes_made=False,
                error_message=str(e)
            )
    
    def check_available(self) -> bool:
        """检查Prettier是否可用"""
        try:
            result = subprocess.run([self.command, '--version'], 
                                  capture_output=True, text=True)
            return result.returncode == 0
        except FileNotFoundError:
            return False

class BlackFormatter(BaseFormatter):
    def __init__(self):
        self.command = "black"
    
    def format(self, file_path: str, content: str, config: FormatterConfig) -> FormatResult:
        """使用Black格式化"""
        try:
            # 构建命令
            cmd = [self.command]
            
            # 添加配置文件
            if config.config_file:
                cmd.extend(['--config', config.config_file])
            
            # 添加选项
            if config.options:
                for key, value in config.options.items():
                    if isinstance(value, bool) and value:
                        cmd.append(f"--{key.replace('_', '-')}")
                    elif not isinstance(value, bool):
                        cmd.extend([f"--{key.replace('_', '-')}", str(value)])
            
            cmd.append(file_path)
            
            # 执行命令
            result = subprocess.run(cmd, capture_output=True, text=True, encoding='utf-8')
            
            if result.returncode == 0:
                # Black直接修改文件，需要读取格式化后的内容
                with open(file_path, 'r', encoding='utf-8') as f:
                    formatted_content = f.read()
                
                return FormatResult(
                    success=True,
                    file_path=file_path,
                    original_content=content,
                    formatted_content=formatted_content,
                    changes_made=content != formatted_content
                )
            else:
                return FormatResult(
                    success=False,
                    file_path=file_path,
                    original_content=content,
                    formatted_content="",
                    changes_made=False,
                    error_message=result.stderr
                )
        
        except Exception as e:
            return FormatResult(
                success=False,
                file_path=file_path,
                original_content=content,
                formatted_content="",
                changes_made=False,
                error_message=str(e)
            )
    
    def check_available(self) -> bool:
        """检查Black是否可用"""
        try:
            result = subprocess.run([self.command, '--version'], 
                                  capture_output=True, text=True)
            return result.returncode == 0
        except FileNotFoundError:
            return False

# 其他格式化器实现类似...
class Autopep8Formatter(BaseFormatter):
    def __init__(self):
        self.command = "autopep8"
    
    def format(self, file_path: str, content: str, config: FormatterConfig) -> FormatResult:
        """使用autopep8格式化"""
        try:
            cmd = [self.command]
            
            if config.options:
                for key, value in config.options.items():
                    if isinstance(value, bool) and value:
                        cmd.append(f"--{key}")
                    elif not isinstance(value, bool):
                        cmd.extend([f"--{key}", str(value)])
            
            cmd.append(file_path)
            
            result = subprocess.run(cmd, capture_output=True, text=True, encoding='utf-8')
            
            if result.returncode == 0:
                formatted_content = result.stdout
                
                return FormatResult(
                    success=True,
                    file_path=file_path,
                    original_content=content,
                    formatted_content=formatted_content,
                    changes_made=content != formatted_content
                )
            else:
                return FormatResult(
                    success=False,
                    file_path=file_path,
                    original_content=content,
                    formatted_content="",
                    changes_made=False,
                    error_message=result.stderr
                )
        
        except Exception as e:
            return FormatResult(
                success=False,
                file_path=file_path,
                original_content=content,
                formatted_content="",
                changes_made=False,
                error_message=str(e)
            )
    
    def check_available(self) -> bool:
        try:
            result = subprocess.run([self.command, '--version'], 
                                  capture_output=True, text=True)
            return result.returncode == 0
        except FileNotFoundError:
            return False

# 使用示例
engine = FormatterEngine()

# JavaScript/TypeScript配置
js_config = FormatterConfig(
    language=Language.JAVASCRIPT,
    formatter_type=FormatterType.PRETTIER,
    config_file=".prettierrc.json",
    options={
        "printWidth": 80,
        "tabWidth": 2,
        "useTabs": False,
        "semi": True,
        "singleQuote": True,
        "trailingComma": "es5"
    },
    file_extensions=[".js", ".jsx", ".ts", ".tsx"],
    ignore_patterns=["*.min.js", "node_modules/**"]
)

# Python配置
python_config = FormatterConfig(
    language=Language.PYTHON,
    formatter_type=FormatterType.BLACK,
    config_file="pyproject.toml",
    options={
        "line_length": 88,
        "target_version": ["py38"]
    },
    file_extensions=[".py"],
    ignore_patterns=["__pycache__/**", "*.pyc"]
)

# 格式化单个文件
result = engine.format_file("example.js", js_config)
print(f"格式化结果: {result.success}")
print(f"是否有变更: {result.changes_made}")

# 格式化目录
results = engine.format_directory("src", js_config)
for result in results:
    if result.changes_made:
        print(f"已格式化: {result.file_path}")
```

## 语言特定格式化器

### JavaScript/TypeScript格式化器
```python
# js_formatter.py
import json
from typing import Dict, Any, Optional
from formatter_engine import BaseFormatter, FormatResult, FormatterConfig

class JavaScriptFormatter:
    def __init__(self):
        self.prettier_config = {
            "printWidth": 80,
            "tabWidth": 2,
            "useTabs": False,
            "semi": True,
            "singleQuote": False,
            "quoteProps": "as-needed",
            "trailingComma": "es5",
            "bracketSpacing": True,
            "bracketSameLine": False,
            "arrowParens": "avoid",
            "endOfLine": "lf"
        }
        
        self.eslint_config = {
            "env": {
                "browser": True,
                "es2021": True,
                "node": True
            },
            "extends": [
                "eslint:recommended",
                "@typescript-eslint/recommended"
            ],
            "parser": "@typescript-eslint/parser",
            "parserOptions": {
                "ecmaVersion": 12,
                "sourceType": "module"
            },
            "plugins": ["@typescript-eslint"],
            "rules": {
                "indent": ["error", 2],
                "linebreak-style": ["error", "unix"],
                "quotes": ["error", "double"],
                "semi": ["error", "always"]
            }
        }
    
    def generate_prettier_config(self, output_path: str = ".prettierrc.json"):
        """生成Prettier配置文件"""
        with open(output_path, 'w', encoding='utf-8') as f:
            json.dump(self.prettier_config, f, indent=2)
    
    def generate_eslint_config(self, output_path: str = ".eslintrc.json"):
        """生成ESLint配置文件"""
        with open(output_path, 'w', encoding='utf-8') as f:
            json.dump(self.eslint_config, f, indent=2)
    
    def update_prettier_config(self, updates: Dict[str, Any]):
        """更新Prettier配置"""
        self.prettier_config.update(updates)
    
    def update_eslint_config(self, updates: Dict[str, Any]):
        """更新ESLint配置"""
        self.eslint_config.update(updates)
    
    def format_with_prettier(self, file_path: str, config: FormatterConfig) -> FormatResult:
        """使用Prettier格式化"""
        # 这里调用PrettierFormatter
        pass
    
    def format_with_eslint(self, file_path: str, config: FormatterConfig) -> FormatResult:
        """使用ESLint格式化"""
        # 这里调用ESLintFormatter
        pass
    
    def validate_typescript(self, file_path: str) -> Dict[str, Any]:
        """验证TypeScript代码"""
        try:
            import subprocess
            
            cmd = ["npx", "tsc", "--noEmit", "--strict", file_path]
            result = subprocess.run(cmd, capture_output=True, text=True)
            
            return {
                "success": result.returncode == 0,
                "errors": result.stderr if result.returncode != 0 else "",
                "warnings": result.stdout if result.returncode == 0 else ""
            }
        
        except Exception as e:
            return {
                "success": False,
                "errors": str(e),
                "warnings": ""
            }

# 使用示例
js_formatter = JavaScriptFormatter()

# 生成配置文件
js_formatter.generate_prettier_config()
js_formatter.generate_eslint_config()

# 更新配置
js_formatter.update_prettier_config({
    "printWidth": 100,
    "singleQuote": True
})

# 验证TypeScript
validation_result = js_formatter.validate_typescript("example.ts")
print(f"TypeScript验证: {validation_result['success']}")
```

### Python格式化器
```python
# python_formatter.py
import toml
from typing import Dict, Any, Optional
from formatter_engine import BaseFormatter, FormatResult, FormatterConfig

class PythonFormatter:
    def __init__(self):
        self.black_config = {
            "line-length": 88,
            "target-version": ["py38", "py39", "py310"],
            "include": "\\.pyi?$",
            "extend-exclude": """
/(
  # directories
  \\.eggs
  | \\.git
  | \\.hg
  | \\.mypy_cache
  | \\.tox
  | \\.venv
  | build
  | dist
)/
"""
        }
        
        self.isort_config = {
            "profile": "black",
            "multi_line_output": 3,
            "include_trailing_comma": True,
            "force_grid_wrap": 0,
            "use_parentheses": True,
            "ensure_newline_before_comments": True,
            "line_length": 88
        }
        
        self.flake8_config = {
            "max-line-length": 88,
            "extend-ignore": ["E203", "W503"],
            "exclude": [
                ".git",
                "__pycache__",
                "build",
                "dist"
            ]
        }
    
    def generate_black_config(self, output_path: str = "pyproject.toml"):
        """生成Black配置文件"""
        config = {
            "tool": {
                "black": self.black_config
            }
        }
        
        with open(output_path, 'w', encoding='utf-8') as f:
            toml.dump(config, f)
    
    def generate_isort_config(self, output_path: str = "pyproject.toml"):
        """生成isort配置文件"""
        config = {
            "tool": {
                "isort": self.isort_config
            }
        }
        
        with open(output_path, 'a', encoding='utf-8') as f:
            toml.dump(config, f)
    
    def generate_flake8_config(self, output_path: str = ".flake8"):
        """生成flake8配置文件"""
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write("[flake8]\n")
            for key,
