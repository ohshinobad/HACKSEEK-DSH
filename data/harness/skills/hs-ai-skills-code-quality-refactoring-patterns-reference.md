---
disable-model-invocation: true
name: hs-ai-skills-code-quality-refactoring-patterns-reference
description: "重构模式参考文档｜# 重构模式参考文档"
metadata:
  tags: "重构模式参考文档,ai-skills,code-quality,refactoring-patterns,reference,md"
  category: "ai-skills"
---

# 重构模式参考文档

## 重构模式概述

### 什么是重构
重构是在不改变代码外部行为的前提下，通过改善代码内部结构来提高代码质量的过程。重构的目的是使代码更容易理解、修改和维护，同时消除代码异味，改善设计，提高开发效率。

### 重构价值
- **提高代码质量**: 改善代码结构、可读性和可维护性
- **降低维护成本**: 减少代码复杂度，简化维护工作
- **提升开发效率**: 更好的代码结构加速新功能开发
- **减少技术债务**: 消除代码异味，改善系统设计
- **增强团队协作**: 统一的代码风格和结构

### 重构原则
- **小步重构**: 每次重构只做小的改动
- **频繁测试**: 每次重构后都要运行测试
- **保持功能**: 重构不能改变外部行为
- **渐进式**: 逐步改善，避免大规模改动
- **有目的**: 每次重构都有明确的目标

## 重构模式核心实现

### 代码分析引擎
```python
# refactoring_patterns.py
import ast
import os
import re
import json
import time
import logging
import difflib
import subprocess
from typing import Dict, List, Any, Optional, Union, Callable, Type, Tuple
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime
from collections import defaultdict, Counter
from pathlib import Path
import git

class RefactoringType(Enum):
    """重构类型枚举"""
    EXTRACT_METHOD = "extract_method"
    EXTRACT_CLASS = "extract_class"
    INLINE_METHOD = "inline_method"
    MOVE_METHOD = "move_method"
    RENAME = "rename"
    INTRODUCE_PARAMETER = "introduce_parameter"
    REMOVE_PARAMETER = "remove_parameter"

class CodeSmellType(Enum):
    """代码异味类型枚举"""
    LONG_METHOD = "long_method"
    LARGE_CLASS = "large_class"
    LONG_PARAMETER_LIST = "long_parameter_list"
    DUPLICATE_CODE = "duplicate_code"
    FEATURE_ENVY = "feature_envy"
    DATA_CLUMPS = "data_clumps"
    PRIMITIVE_OBSSESSION = "primitive_obsession"
    SWITCH_STATEMENT = "switch_statement"

@dataclass
class CodeSmell:
    """代码异味"""
    smell_type: CodeSmellType
    file_path: str
    line_number: int
    description: str
    severity: str  # low, medium, high, critical
    suggestion: str
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class RefactoringOpportunity:
    """重构机会"""
    refactoring_type: RefactoringType
    file_path: str
    line_number: int
    description: str
    confidence: float  # 0.0 - 1.0
    effort: str  # low, medium, high
    benefit: str  # low, medium, high
    metadata: Dict[str, Any] = field(default_factory=dict)

@dataclass
class RefactoringPlan:
    """重构计划"""
    project_name: str
    opportunities: List[RefactoringOpportunity]
    code_smells: List[CodeSmell]
    priority_order: List[int]  # opportunities的索引顺序
    estimated_effort: str
    estimated_benefit: str
    risks: List[str]
    metadata: Dict[str, Any] = field(default_factory=dict)

class CodeAnalyzer:
    """代码分析器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.code_smells = []
        self.refactoring_opportunities = []
        self.metrics = {}
    
    def analyze_file(self, file_path: str) -> Dict[str, Any]:
        """分析Python文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                content = f.read()
            
            tree = ast.parse(content)
            
            # 分析代码异味
            file_smells = self._detect_code_smells(tree, file_path, content)
            self.code_smells.extend(file_smells)
            
            # 分析重构机会
            file_opportunities = self._detect_refactoring_opportunities(tree, file_path, content)
            self.refactoring_opportunities.extend(file_opportunities)
            
            # 计算代码指标
            file_metrics = self._calculate_metrics(tree, content)
            
            return {
                'file_path': file_path,
                'code_smells': file_smells,
                'refactoring_opportunities': file_opportunities,
                'metrics': file_metrics
            }
        
        except Exception as e:
            self.logger.error(f"分析文件失败 {file_path}: {e}")
            return {}
    
    def analyze_directory(self, directory_path: str) -> Dict[str, Any]:
        """分析目录中的所有Python文件"""
        all_results = {}
        
        for root, dirs, files in os.walk(directory_path):
            # 跳过__pycache__目录
            if '__pycache__' in dirs:
                dirs.remove('__pycache__')
            
            for file in files:
                if file.endswith('.py') and not file.startswith('test_'):
                    file_path = os.path.join(root, file)
                    result = self.analyze_file(file_path)
                    if result:
                        all_results[file_path] = result
        
        return all_results
    
    def _detect_code_smells(self, tree: ast.AST, file_path: str, content: str) -> List[CodeSmell]:
        """检测代码异味"""
        smells = []
        lines = content.split('\n')
        
        for node in ast.walk(tree):
            if isinstance(node, ast.FunctionDef):
                # 检测长方法
                smell = self._detect_long_method(node, file_path, lines)
                if smell:
                    smells.append(smell)
                
                # 检测长参数列表
                smell = self._detect_long_parameter_list(node, file_path)
                if smell:
                    smells.append(smell)
                
                # 检测重复代码
                smells.extend(self._detect_duplicate_code(node, file_path, content))
            
            elif isinstance(node, ast.ClassDef):
                # 检测大类
                smell = self._detect_large_class(node, file_path, lines)
                if smell:
                    smells.append(smell)
        
        return smells
    
    def _detect_long_method(self, node: ast.FunctionDef, file_path: str, lines: List[str]) -> Optional[CodeSmell]:
        """检测长方法"""
        if node.end_lineno and node.lineno:
            method_lines = node.end_lineno - node.lineno + 1
            
            if method_lines > 20:  # 超过20行认为是长方法
                severity = "critical" if method_lines > 50 else "high" if method_lines > 30 else "medium"
                
                return CodeSmell(
                    smell_type=CodeSmellType.LONG_METHOD,
                    file_path=file_path,
                    line_number=node.lineno,
                    description=f"方法 '{node.name}' 过长 ({method_lines} 行)",
                    severity=severity,
                    suggestion=f"考虑将方法 '{node.name}' 拆分为多个小方法",
                    metadata={'method_name': node.name, 'line_count': method_lines}
                )
        
        return None
    
    def _detect_long_parameter_list(self, node: ast.FunctionDef, file_path: str) -> Optional[CodeSmell]:
        """检测长参数列表"""
        param_count = len(node.args.args)
        
        if param_count > 5:  # 超过5个参数认为是长参数列表
            severity = "critical" if param_count > 8 else "high" if param_count > 6 else "medium"
            
            return CodeSmell(
                smell_type=CodeSmellType.LONG_PARAMETER_LIST,
                file_path=file_path,
                line_number=node.lineno,
                description=f"方法 '{node.name}' 参数过多 ({param_count} 个)",
                severity=severity,
                suggestion=f"考虑将参数封装为对象或使用参数对象模式",
                metadata={'method_name': node.name, 'parameter_count': param_count}
            )
        
        return None
    
    def _detect_large_class(self, node: ast.ClassDef, file_path: str, lines: List[str]) -> Optional[CodeSmell]:
        """检测大类"""
        if node.end_lineno and node.lineno:
            class_lines = node.end_lineno - node.lineno + 1
            method_count = len([n for n in node.body if isinstance(n, ast.FunctionDef)])
            
            if class_lines > 100 or method_count > 15:  # 超过100行或15个方法
                severity = "critical" if class_lines > 200 or method_count > 25 else "high"
                
                return CodeSmell(
                    smell_type=CodeSmellType.LARGE_CLASS,
                    file_path=file_path,
                    line_number=node.lineno,
                    description=f"类 '{node.name}' 过大 ({class_lines} 行, {method_count} 个方法)",
                    severity=severity,
                    suggestion=f"考虑将类 '{node.name}' 拆分为多个职责单一的类",
                    metadata={'class_name': node.name, 'line_count': class_lines, 'method_count': method_count}
                )
        
        return None
    
    def _detect_duplicate_code(self, node: ast.FunctionDef, file_path: str, content: str) -> List[CodeSmell]:
        """检测重复代码"""
        smells = []
        
        # 简单的重复代码检测：检查相似的代码块
        if node.body and len(node.body) > 3:
            # 提取方法体的字符串表示
            method_body_lines = []
            for stmt in node.body:
                if hasattr(stmt, 'lineno') and hasattr(stmt, 'end_lineno'):
                    method_body_lines.extend(content.split('\n')[stmt.lineno-1:stmt.end_lineno])
            
            if method_body_lines:
                method_body = '\n'.join(method_body_lines)
                
                # 在整个文件中搜索相似的代码块
                similar_blocks = self._find_similar_code_blocks(method_body, content, node.lineno)
                
                for similarity, start_line in similar_blocks:
                    if similarity > 0.8:  # 相似度超过80%
                        smells.append(CodeSmell(
                            smell_type=CodeSmellType.DUPLICATE_CODE,
                            file_path=file_path,
                            line_number=node.lineno,
                            description=f"方法 '{node.name}' 存在重复代码 (相似度: {similarity:.2f})",
                            severity="medium",
                            suggestion=f"考虑提取公共方法或使用模板方法模式",
                            metadata={'method_name': node.name, 'similarity': similarity, 'similar_line': start_line}
                        ))
        
        return smells
    
    def _find_similar_code_blocks(self, target_block: str, content: str, exclude_line: int) -> List[Tuple[float, int]]:
        """查找相似的代码块"""
        similar_blocks = []
        lines = content.split('\n')
        
        for i, line in enumerate(lines):
            if i + 1 == exclude_line:  # 跳过目标代码块所在的行
                continue
            
            # 简单的相似度检测
            similarity = difflib.SequenceMatcher(None, target_block, line).ratio()
            if similarity > 0.5:
                similar_blocks.append((similarity, i + 1))
        
        # 按相似度排序
        similar_blocks.sort(key=lambda x: x[0], reverse=True)
        
        return similar_blocks[:5]  # 返回前5个最相似的代码块
    
    def _detect_refactoring_opportunities(self, tree: ast.AST, file_path: str, content: str) -> List[RefactoringOpportunity]:
        """检测重构机会"""
        opportunities = []
        
        for node in ast.walk(tree):
            if isinstance(node, ast.FunctionDef):
                # 检测提取方法的机会
                opportunity = self._detect_extract_method_opportunity(node, file_path, content)
                if opportunity:
                    opportunities.append(opportunity)
                
                # 检测内联方法的机会
                opportunity = self._detect_inline_method_opportunity(node, file_path, content)
                if opportunity:
                    opportunities.append(opportunity)
            
            elif isinstance(node, ast.ClassDef):
                # 检测提取类的机会
                opportunity = self._detect_extract_class_opportunity(node, file_path, content)
                if opportunity:
                    opportunities.append(opportunity)
        
        return opportunities
    
    def _detect_extract_method_opportunity(self, node: ast.FunctionDef, file_path: str, content: str) -> Optional[RefactoringOpportunity]:
        """检测提取方法的机会"""
        if node.end_lineno and node.lineno:
            method_lines = node.end_lineno - node.lineno + 1
            
            # 长方法有机会提取
            if method_lines > 15:
                confidence = min(0.9, method_lines / 50.0)
                effort = "high" if method_lines > 30 else "medium"
                benefit = "high" if method_lines > 25 else "medium"
                
                return RefactoringOpportunity(
                    refactoring_type=RefactoringType.EXTRACT_METHOD,
                    file_path=file_path,
                    line_number=node.lineno,
                    description=f"方法 '{node.name}' 可以提取为多个小方法",
                    confidence=confidence,
                    effort=effort,
                    benefit=benefit,
                    metadata={'method_name': node.name, 'line_count': method_lines}
                )
        
        return None
    
    def _detect_inline_method_opportunity(self, node: ast.FunctionDef, file_path: str, content: str) -> Optional[RefactoringOpportunity]:
        """检测内联方法的机会"""
        if node.end_lineno and node.lineno:
            method_lines = node.end_lineno - node.lineno + 1
            
            # 简单方法有机会内联
            if method_lines <= 3 and len(node.args.args) <= 2:
                confidence = 0.7
                effort = "low"
                benefit = "low"
                
                return RefactoringOpportunity(
                    refactoring_type=RefactoringType.INLINE_METHOD,
                    file_path=file_path,
                    line_number=node.lineno,
                    description=f"简单方法 '{node.name}' 可以内联",
                    confidence=confidence,
                    effort=effort,
                    benefit=benefit,
                    metadata={'method_name': node.name, 'line_count': method_lines}
                )
        
        return None
    
    def _detect_extract_class_opportunity(self, node: ast.ClassDef, file_path: str, content: str) -> Optional[RefactoringOpportunity]:
        """检测提取类的机会"""
        if node.end_lineno and node.lineno:
            class_lines = node.end_lineno - node.lineno + 1
            method_count = len([n for n in node.body if isinstance(n, ast.FunctionDef)])
            
            # 大类有机会拆分
            if class_lines > 80 or method_count > 12:
                confidence = min(0.9, (class_lines / 200.0 + method_count / 30.0) / 2.0)
                effort = "high" if class_lines > 150 or method_count > 20 else "medium"
                benefit = "high" if class_lines > 100 or method_count > 15 else "medium"
                
                return RefactoringOpportunity(
                    refactoring_type=RefactoringType.EXTRACT_CLASS,
                    file_path=file_path,
                    line_number=node.lineno,
                    description=f"大类 '{node.name}' 可以拆分为多个小类",
                    confidence=confidence,
                    effort=effort,
                    benefit=benefit,
                    metadata={'class_name': node.name, 'line_count': class_lines, 'method_count': method_count}
                )
        
        return None
    
    def _calculate_metrics(self, tree: ast.AST, content: str) -> Dict[str, Any]:
        """计算代码指标"""
        lines = content.split('\n')
        total_lines = len(lines)
        code_lines = len([line for line in lines if line.strip() and not line.strip().startswith('#')])
        comment_lines = len([line for line in lines if line.strip().startswith('#')])
        blank_lines = total_lines - code_lines - comment_lines
        
        # 计算复杂度指标
        complexity = self._calculate_cyclomatic_complexity(tree)
        
        # 统计类和方法数量
        classes = [n for n in ast.walk(tree) if isinstance(n, ast.ClassDef)]
        functions = [n for n in ast.walk(tree) if isinstance(n, ast.FunctionDef)]
        
        return {
            'total_lines': total_lines,
            'code_lines': code_lines,
            'comment_lines': comment_lines,
            'blank_lines': blank_lines,
            'comment_ratio': comment_lines / code_lines if code_lines > 0 else 0,
            'cyclomatic_complexity': complexity,
            'class_count': len(classes),
            'function_count': len(functions),
            'avg_function_length': code_lines / len(functions) if functions else 0
        }
    
    def _calculate_cyclomatic_complexity(self, tree: ast.AST) -> int:
        """计算圈复杂度"""
        complexity = 1  # 基础复杂度
        
        for node in ast.walk(tree):
            if isinstance(node, (ast.If, ast.While, ast.For, ast.With)):
                complexity += 1
            elif isinstance(node, ast.ExceptHandler):
                complexity += 1
            elif isinstance(node, ast.BoolOp):
                complexity += len(node.values) - 1
        
        return complexity

class RefactoringEngine:
    """重构引擎"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.refactoring_history = []
    
    def apply_refactoring(self, file_path: str, refactoring_type: RefactoringType, 
                         line_number: int, **kwargs) -> Dict[str, Any]:
        """应用重构"""
        try:
            # 读取原文件内容
            with open(file_path, 'r', encoding='utf-8') as f:
                original_content = f.read()
            
            # 解析AST
            tree = ast.parse(original_content)
            
            # 根据重构类型执行相应的重构操作
            if refactoring_type == RefactoringType.EXTRACT_METHOD:
                new_content = self._extract_method(original_content, tree, line_number, **kwargs)
            elif refactoring_type == RefactoringType.INLINE_METHOD:
                new_content = self._inline_method(original_content, tree, line_number, **kwargs)
            elif refactoring_type == RefactoringType.EXTRACT_CLASS:
                new_content = self._extract_class(original_content, tree, line_number, **kwargs)
            elif refactoring_type == RefactoringType.RENAME:
                new_content = self._rename(original_content, tree, line_number, **kwargs)
            else:
                raise ValueError(f"不支持的重构类型: {refactoring_type}")
            
            # 备份原文件
            backup_path = f"{file_path}.backup"
            with open(backup_path, 'w', encoding='utf-8') as f:
                f.write(original_content)
            
            # 写入新内容
            with open(file_path, 'w', encoding='utf-8') as f:
                f.write(new_content)
            
            # 记录重构历史
            refactoring_record = {
                'timestamp': time.time(),
                'file_path': file_path,
                'refactoring_type': refactoring_type.value,
                'line_number': line_number,
                'backup_path': backup_path,
                'kwargs': kwargs
            }
            self.refactoring_history.append(refactoring_record)
            
            self.logger.info(f"成功应用重构 {refactoring_type.value} 到 {file_path}:{line_number}")
            
            return {
                'success': True,
                'backup_path': backup_path,
                'changes': self._calculate_changes(original_content, new_content)
            }
        
        except Exception as e:
            self.logger.error(f"重构失败 {file_path}:{line_number}: {e}")
            return {
                'success': False,
                'error': str(e)
            }
    
    def _extract_method(self, content: str, tree: ast.AST, line_number: int, **kwargs) -> str:
        """提取方法"""
        # 这里是简化的实现，实际需要更复杂的AST操作
        lines = content.split('\n')
        
        # 找到目标方法
        target_method = None
        for node in ast.walk(tree):
            if isinstance(node, ast.FunctionDef) and node.lineno == line_number:
                target_method = node
                break
        
        if not target_method:
            raise ValueError(f"在行 {line_number} 未找到方法")
        
        # 简单的提取方法示例：将方法的前几行提取为新方法
        if target_method.body and len(target_method.body) > 5:
            # 提取前3行作为新方法
            extract_lines = []
            for i in range(min(3, len(target_method.body))):
                stmt = target_method.body[i]
                if hasattr(stmt, 'lineno') and hasattr(stmt, 'end_lineno'):
                    extract_lines.extend(lines[stmt.lineno-1:stmt.end_lineno])
            
            # 生成新方法名
            new_method_name = f"extracted_{target_method.name}"
            
      
