---
disable-model-invocation: true
name: hs-ai-skills-tools-file-analyzer-reference
description: "文件分析器参考文档｜# 文件分析器参考文档"
metadata:
  tags: "文件分析器参考文档,ai-skills,tools,file-analyzer,reference,md"
  category: "ai-skills"
---

# 文件分析器参考文档

## 文件分析器概述

### 什么是文件分析器
文件分析器是一个用于分析文件内容、结构、属性和元数据的工具。它可以处理各种类型的文件，包括代码文件、配置文件、文档文件、二进制文件等，提供全面的文件分析功能。

### 主要功能
- **文件类型检测**: 自动识别文件类型和编码格式
- **代码分析**: 语法分析、结构分析、质量分析
- **文本分析**: 内容统计、语言检测、关键词分析
- **二进制分析**: 文件格式检测、十六进制分析、签名验证
- **性能分析**: 文件大小分析、时间分析、依赖关系分析
- **报告生成**: 生成详细的分析报告和可视化图表

## 文件类型检测

### 基于扩展名的检测
```python
# file_type_detector.py
import os
import mimetypes
from typing import Optional, Dict, List

class FileTypeDetector:
    def __init__(self):
        # 文件扩展名映射
        self.extension_map = {
            # 代码文件
            '.java': 'java',
            '.py': 'python',
            '.js': 'javascript',
            '.ts': 'typescript',
            '.cpp': 'cpp',
            '.c': 'c',
            '.h': 'c_header',
            '.hpp': 'cpp_header',
            '.cs': 'csharp',
            '.go': 'go',
            '.rs': 'rust',
            '.php': 'php',
            '.rb': 'ruby',
            '.swift': 'swift',
            '.kt': 'kotlin',
            '.scala': 'scala',
            
            # 配置文件
            '.json': 'json',
            '.yaml': 'yaml',
            '.yml': 'yaml',
            '.xml': 'xml',
            '.properties': 'properties',
            '.ini': 'ini',
            '.toml': 'toml',
            '.conf': 'config',
            '.cfg': 'config',
            
            # 文档文件
            '.md': 'markdown',
            '.txt': 'text',
            '.pdf': 'pdf',
            '.doc': 'word',
            '.docx': 'word',
            '.xls': 'excel',
            '.xlsx': 'excel',
            '.ppt': 'powerpoint',
            '.pptx': 'powerpoint',
            
            # 二进制文件
            '.exe': 'executable',
            '.dll': 'dll',
            '.so': 'shared_library',
            '.jpg': 'image',
            '.jpeg': 'image',
            '.png': 'image',
            '.gif': 'image',
            '.bmp': 'image',
            '.mp3': 'audio',
            '.wav': 'audio',
            '.mp4': 'video',
            '.avi': 'video',
            '.zip': 'archive',
            '.rar': 'archive',
            '.7z': 'archive',
            '.tar': 'archive',
            '.gz': 'archive'
        }
    
    def detect_by_extension(self, file_path: str) -> Optional[str]:
        """基于文件扩展名检测文件类型"""
        _, ext = os.path.splitext(file_path.lower())
        return self.extension_map.get(ext)
    
    def detect_by_mime_type(self, file_path: str) -> Optional[str]:
        """基于MIME类型检测文件类型"""
        mime_type, _ = mimetypes.guess_type(file_path)
        if mime_type:
            return mime_type.split('/')[0]
        return None
    
    def detect_file_type(self, file_path: str) -> Dict[str, str]:
        """综合检测文件类型"""
        file_info = {}
        
        # 基于扩展名检测
        extension_type = self.detect_by_extension(file_path)
        if extension_type:
            file_info['extension_type'] = extension_type
        
        # 基于MIME类型检测
        mime_type = self.detect_by_mime_type(file_path)
        if mime_type:
            file_info['mime_type'] = mime_type
        
        # 文件基本信息
        if os.path.exists(file_path):
            file_info['file_size'] = os.path.getsize(file_path)
            file_info['file_name'] = os.path.basename(file_path)
            file_info['file_extension'] = os.path.splitext(file_path)[1]
        
        return file_info

# 使用示例
detector = FileTypeDetector()

# 检测代码文件
code_files = ['example.java', 'script.py', 'app.js', 'config.json']
for file_path in code_files:
    file_info = detector.detect_file_type(file_path)
    print(f"文件: {file_path}")
    print(f"类型信息: {file_info}")
    print("-" * 40)
```

### 基于文件内容的检测
```python
# content_detector.py
import re
import chardet
from typing import Optional, Dict, List

class ContentDetector:
    def __init__(self):
        # 语言特征模式
        self.language_patterns = {
            'java': [
                r'public\s+class\s+\w+',
                r'import\s+java\.',
                r'public\s+static\s+void\s+main',
                r'package\s+\w+'
            ],
            'python': [
                r'import\s+\w+',
                r'from\s+\w+\s+import',
                r'def\s+\w+\s*\(',
                r'if\s+__name__\s*==\s*["\']__main__["\']'
            ],
            'javascript': [
                r'function\s+\w+\s*\(',
                r'const\s+\w+\s*=',
                r'let\s+\w+\s*=',
                r'var\s+\w+\s*=',
                r'console\.log'
            ],
            'html': [
                r'<!DOCTYPE\s+html>',
                r'<html[^>]*>',
                r'<head[^>]*>',
                r'<body[^>]*>',
                r'<script[^>]*>'
            ],
            'css': [
                r'\.?\w+\s*\{[^}]*\}',
                r'@media\s+[^{]*\{',
                r'@import\s+',
                r'@font-face\s*'
            ],
            'json': [
                r'^\s*\{[^}]*\}\s*$',
                r'^\s*\[[^\]]*\]\s*$',
                r'"\w+"\s*:',
                r'\[\s*\{.*?\}\s*\]'
            ],
            'xml': [
                r'<\?xml\s+version',
                r'<[^>]+>[^<]*<\/[^>]+>',
                r'<[^>]*\/>',
                r'<!\[CDATA\[.*?\]\]>'
            ],
            'yaml': [
                r'^\w+\s*:\s*',
                r'^\s*-\s+\w+',
                r'^\s*\w+\s*:',
                r'^\s*#\s+'
            ]
        }
        
        # 二进制文件特征
        self.binary_signatures = {
            'png': b'\x89PNG\r\n\x1a\n',
            'jpg': b'\xff\xd8\xff',
            'gif': b'GIF87a|GIF89a',
            'pdf': b'%PDF-',
            'zip': b'PK\x03\x04',
            'exe': b'MZ\x90\x00',
            'class': b'\xca\xfe\xba\xbe'
        }
    
    def detect_encoding(self, file_path: str) -> Dict[str, any]:
        """检测文件编码"""
        try:
            with open(file_path, 'rb') as f:
                raw_data = f.read(8192)  # 读取前8KB
            
            result = chardet.detect(raw_data)
            return {
                'encoding': result.get('encoding'),
                'confidence': result.get('confidence'),
                'language': result.get('language')
            }
        except Exception as e:
            return {'error': str(e)}
    
    def detect_language_by_content(self, file_path: str) -> Dict[str, any]:
        """基于文件内容检测编程语言"""
        try:
            # 检测编码
            encoding_info = self.detect_encoding(file_path)
            encoding = encoding_info.get('encoding', 'utf-8')
            
            # 读取文件内容
            with open(file_path, 'r', encoding=encoding, errors='ignore') as f:
                content = f.read()
            
            # 计算每种语言的匹配分数
            language_scores = {}
            
            for language, patterns in self.language_patterns.items():
                score = 0
                for pattern in patterns:
                    matches = re.findall(pattern, content, re.IGNORECASE | re.MULTILINE)
                    score += len(matches)
                
                if score > 0:
                    language_scores[language] = score
            
            # 找出最可能的语言
            if language_scores:
                best_language = max(language_scores, key=language_scores.get)
                confidence = language_scores[best_language] / len(content.split('\n'))
                
                return {
                    'detected_language': best_language,
                    'confidence': min(confidence, 1.0),
                    'all_scores': language_scores,
                    'encoding_info': encoding_info
                }
            
            return {'detected_language': None, 'confidence': 0.0}
            
        except Exception as e:
            return {'error': str(e)}
    
    def detect_binary_type(self, file_path: str) -> Optional[str]:
        """检测二进制文件类型"""
        try:
            with open(file_path, 'rb') as f:
                header = f.read(32)  # 读取文件头
            
            for file_type, signature in self.binary_signatures.items():
                if header.startswith(signature):
                    return file_type
            
            return None
            
        except Exception as e:
            return None
    
    def is_binary_file(self, file_path: str) -> bool:
        """判断是否为二进制文件"""
        try:
            with open(file_path, 'rb') as f:
                chunk = f.read(1024)
                return b'\x00' in chunk
        except:
            return True

# 使用示例
detector = ContentDetector()

# 检测代码文件语言
code_files = ['example.java', 'script.py', 'index.html', 'data.json']
for file_path in code_files:
    print(f"分析文件: {file_path}")
    
    # 检测语言
    lang_result = detector.detect_language_by_content(file_path)
    print(f"检测结果: {lang_result}")
    
    # 检测编码
    encoding_result = detector.detect_encoding(file_path)
    print(f"编码信息: {encoding_result}")
    
    print("-" * 50)
```

## 代码分析

### 语法分析器
```python
# code_analyzer.py
import ast
import re
from typing import Dict, List, Any, Optional
from collections import defaultdict

class CodeAnalyzer:
    def __init__(self):
        self.language_analyzers = {
            'python': self._analyze_python,
            'java': self._analyze_java,
            'javascript': self._analyze_javascript
        }
    
    def analyze_code(self, file_path: str, language: str) -> Dict[str, Any]:
        """分析代码文件"""
        if language not in self.language_analyzers:
            return {'error': f'不支持的语言: {language}'}
        
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            return self.language_analyzers[language](content)
            
        except Exception as e:
            return {'error': str(e)}
    
    def _analyze_python(self, content: str) -> Dict[str, Any]:
        """分析Python代码"""
        try:
            tree = ast.parse(content)
            
            analysis = {
                'language': 'python',
                'functions': [],
                'classes': [],
                'imports': [],
                'complexity': 0,
                'lines_of_code': len(content.split('\n')),
                'comments': self._extract_python_comments(content),
                'docstrings': self._extract_python_docstrings(tree)
            }
            
            # 分析函数和类
            for node in ast.walk(tree):
                if isinstance(node, ast.FunctionDef):
                    func_info = {
                        'name': node.name,
                        'line': node.lineno,
                        'args': [arg.arg for arg in node.args.args],
                        'decorators': [ast.unparse(d) for d in node.decorator_list] if hasattr(ast, 'unparse') else [],
                        'complexity': self._calculate_complexity(node)
                    }
                    analysis['functions'].append(func_info)
                    analysis['complexity'] += func_info['complexity']
                
                elif isinstance(node, ast.ClassDef):
                    class_info = {
                        'name': node.name,
                        'line': node.lineno,
                        'methods': [],
                        'base_classes': [base.id for base in node.bases if isinstance(base, ast.Name)],
                        'decorators': [ast.unparse(d) for d in node.decorator_list] if hasattr(ast, 'unparse') else []
                    }
                    
                    # 分析类方法
                    for item in node.body:
                        if isinstance(item, ast.FunctionDef):
                            method_info = {
                                'name': item.name,
                                'line': item.lineno,
                                'args': [arg.arg for arg in item.args.args],
                                'complexity': self._calculate_complexity(item)
                            }
                            class_info['methods'].append(method_info)
                            analysis['complexity'] += method_info['complexity']
                    
                    analysis['classes'].append(class_info)
                
                elif isinstance(node, (ast.Import, ast.ImportFrom)):
                    if isinstance(node, ast.Import):
                        for alias in node.names:
                            analysis['imports'].append({
                                'module': alias.name,
                                'alias': alias.asname,
                                'line': node.lineno
                            })
                    else:
                        analysis['imports'].append({
                            'module': node.module,
                            'names': [alias.name for alias in node.names],
                            'line': node.lineno
                        })
            
            return analysis
            
        except SyntaxError as e:
            return {'error': f'语法错误: {e}'}
    
    def _analyze_java(self, content: str) -> Dict[str, Any]:
        """分析Java代码"""
        analysis = {
            'language': 'java',
            'package': None,
            'imports': [],
            'classes': [],
            'methods': [],
            'lines_of_code': len(content.split('\n')),
            'comments': self._extract_java_comments(content)
        }
        
        # 提取包名
        package_match = re.search(r'package\s+([\w.]+);', content)
        if package_match:
            analysis['package'] = package_match.group(1)
        
        # 提取导入
        import_matches = re.findall(r'import\s+([\w.]+);', content)
        analysis['imports'] = import_matches
        
        # 提取类
        class_pattern = r'(?:public|private|protected)?\s*(?:abstract|final)?\s*class\s+(\w+)(?:\s+extends\s+(\w+))?(?:\s+implements\s+([\w,\s]+))?'
        class_matches = re.finditer(class_pattern, content)
        
        for match in class_matches:
            class_info = {
                'name': match.group(1),
                'extends': match.group(2),
                'implements': [c.strip() for c in match.group(3).split(',')] if match.group(3) else [],
                'line': content[:match.start()].count('\n') + 1
            }
            analysis['classes'].append(class_info)
        
        # 提取方法
        method_pattern = r'(?:public|private|protected)?\s*(?:static)?\s*(?:final)?\s*(?:\w+)\s+(\w+)\s*\([^)]*\)\s*(?:throws\s+[\w,\s]+)?\s*\{'
        method_matches = re.finditer(method_pattern, content)
        
        for match in method_matches:
            method_info = {
                'name': match.group(1),
                'line': content[:match.start()].count('\n') + 1
            }
            analysis['methods'].append(method_info)
        
        return analysis
    
    def _analyze_javascript(self, content: str) -> Dict[str, Any]:
        """分析JavaScript代码"""
        analysis = {
            'language': 'javascript',
            'functions': [],
            'variables': [],
            'lines_of_code': len(content.split('\n')),
            'comments': self._extract_js_comments(content)
        }
        
        # 提取函数
        function_patterns = [
            r'function\s+(\w+)\s*\([^)]*\)',
            r'const\s+(\w+)\s*=\s*\([^)]*\)\s*=>',
            r'let\s+(\w+)\s*=\s*\([^)]*\)\s*=>',
            r'var\s+(\w+)\s*=\s*function\s*\([^)]*\)',
            r'(\w+)\s*:\s*function\s*\([^)]*\)'
        ]
        
        for pattern in function_patterns:
            matches = re.finditer(pattern, content)
            for match in matches:
                func_info = {
                    'name': match.group(1),
                    'line': content[:match.start()].count('\n') + 1
                }
                analysis['functions'].append(func_info)
        
        # 提取变量
        variable_patterns = [
            r'const\s+(\w+)\s*=',
            r'let\s+(\w+)\s*=',
            r'var\s+(\w+)\s*='
        ]
        
        for pattern in variable_patterns:
            matches = re.finditer(pattern, content)
            for match in matches:
                var_info = {
                    'name': match.group(1),
                    'line': content[:match.start()].count('\n') + 1
                }
                analysis['variables'].append(var_info)
        
        return analysis
    
    def _extract_python_comments(self, content: str) -> List[str]:
        """提取Python注释"""
        comments = []
        
        # 单行注释
        single_line_comments = re.findall(r'#\s*(.*)', content)
        comments.extend(single_line_comments)
        
        # 多行注释 (docstring)
        docstring_pattern = r'"""(.*?)"""'
        docstrings = re.findall(docstring_pattern, content, re.DOTALL)
        comments.extend(docstrings)
        
        return comments
    
    def _extract_python_docstrings(self, tree: ast.AST) -> List[str]:
        """提取Python文档字符串"""
        docstrings = []
        
        for node in ast.walk(tree):
            if isinstance(node, (ast.FunctionDef, ast.ClassDef, ast.Module)):
                if (node.body and isinstance(node.body[0], ast.Expr) and 
                    isinstance(node.body[0].value, ast.Str)):
                    docstrings.append(node.body[0].value.s)
                elif (node.body and isinstance(node.body[0], ast.Expr) and 
                      isinstance(node.body[0].value, ast.Constant) and 
                      isinstance(node.body[0].value.value, str)):
                    docstrings.append(node.body[0].value.value)
        
        return docstrings
    
    def _extract_java_comments(self, content: str) -> List[str]:
        """提取Java注释"""
        comments = []
        
        # 单行注释
        single_line_comments = re.findall(r'//\s*(.*)', content)
        comments.extend(single_line_comments)
        
        # 多行注释
        multi_line_pattern = r'/\*(.*?)\*/'
        multi_line_comments = re.findall(multi_line_pattern, content, re.DOTALL)
        comments.extend(multi_line_comments)
        
        return comments
    
    def _extract_js_comments(self, content: str) -> List[str]:
        """提取JavaScript注释"""
        comments = []
        
        # 单行注释
        single_line_comments = re.findall(r'//\s*(.*)', content)
        comments.extend(single_line_comments)
        
        # 多行注释
        multi_line_pattern = r'/\*(.*?)\*/'
        multi_line_comments = re.findall(multi_line_pattern, content, re.DOTALL)
        comments.extend(multi_line_comments)
        
        return comments
    
    def _calculate_complexity(self, node: ast.AST) -> int:
        """计算圈复杂度"""
        complexity = 1  # 基础复杂度
        
        for child in ast.walk(node):
            if isinstance(child, (ast.If, ast.While, ast.For, ast.AsyncFor)):
                complexity += 1
            elif isinstance(child, ast.ExceptHandler):
                complexity += 1
            elif isinstance(child, ast.With, ast.AsyncWith):
                complexity += 1
            elif isinstance(child, ast.BoolOp):
                complexity += len(child.values) - 1
        
        return complexity

# 使用示例
analyzer = CodeAnalyzer()

# 分析Python代码
python_analysis = analyzer.analyze_code('example.py', 'python')
print("Python代码分析结果:")
print(python_analysis)

# 分析Java代码
java_analysis = analyzer.analyze_code('Example.java', 'java')
print("\nJava代码分析结果:")
print(java_analysis)

# 分析JavaScript代码
js_analysis = analyzer.analyze_code('script.js', 'javascript')
print("\nJavaScript代码分析结果:")
print(js_analysis)
```

### 代码质量分析
```python
# code_quality_analyzer.py
import re
from typing import Dict, List, Any, Tuple
from collections import defaultdict

class CodeQualityAnalyzer:
    def __init__(self):
        self.quality_rules = {
            'naming_conventions': self._check_naming_conventions,
            'code_duplication': self._check_code_duplication,
            'method_length': self._check_meth
