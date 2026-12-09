---
disable-model-invocation: true
name: hs-ai-skills-tools-security-scanner-reference
description: "安全扫描器参考文档｜# 安全扫描器参考文档"
metadata:
  tags: "安全扫描器参考文档,ai-skills,tools,security-scanner,reference,md"
  category: "ai-skills"
---

# 安全扫描器参考文档

## 安全扫描器概述

### 什么是安全扫描器
安全扫描器是一个综合性的安全检测工具，用于发现和评估应用程序、系统、网络和基础设施中的安全漏洞。该工具支持静态代码分析、动态应用测试、依赖安全扫描、配置安全检查等多种扫描方式，提供全面的安全评估、漏洞管理和合规检查功能，帮助开发团队构建安全可靠的软件系统。

### 主要功能
- **多维度扫描**: 支持代码、依赖、配置、网络、运行时等多维度安全扫描
- **漏洞检测**: 基于多种检测引擎和规则库发现已知和未知漏洞
- **风险评估**: 提供漏洞严重性评估和风险等级划分
- **合规检查**: 支持多种安全标准和合规框架检查
- **报告生成**: 生成详细的安全报告和修复建议
- **集成能力**: 与CI/CD流程和第三方安全工具无缝集成

## 静态代码分析引擎

### 代码安全扫描器
```python
# static_code_scanner.py
import os
import re
import ast
import json
from typing import Dict, List, Any, Optional, Set, Tuple
from dataclasses import dataclass, asdict
from enum import Enum
from pathlib import Path
import logging

class VulnerabilityType(Enum):
    SQL_INJECTION = "sql_injection"
    XSS = "xss"
    CSRF = "csrf"
    COMMAND_INJECTION = "command_injection"
    FILE_INCLUSION = "file_inclusion"
    CODE_INJECTION = "code_injection"
    HARDCODED_CREDENTIALS = "hardcoded_credentials"
    WEAK_CRYPTOGRAPHY = "weak_cryptography"
    INSECURE_RANDOM = "insecure_random"
    BUFFER_OVERFLOW = "buffer_overflow"
    RACE_CONDITION = "race_condition"
    RESOURCE_LEAK = "resource_leak"

class SeverityLevel(Enum):
    CRITICAL = "critical"
    HIGH = "high"
    MEDIUM = "medium"
    LOW = "low"
    INFO = "info"

@dataclass
class Vulnerability:
    id: str
    type: VulnerabilityType
    severity: SeverityLevel
    title: str
    description: str
    file_path: str
    line_number: int
    column_number: int
    code_snippet: str
    cwe_id: Optional[str] = None
    owasp_category: Optional[str] = None
    remediation: Optional[str] = None
    references: List[str] = None

@dataclass
class ScanResult:
    total_files: int
    scanned_files: int
    vulnerabilities: List[Vulnerability]
    scan_time: float
    summary: Dict[str, int]

class StaticCodeScanner:
    def __init__(self):
        self.rules = self._load_security_rules()
        self.logger = logging.getLogger(__name__)
        self.file_extensions = {
            '.py', '.js', '.ts', '.java', '.cs', '.go', '.rs', '.php', '.rb'
        }
    
    def _load_security_rules(self) -> Dict[VulnerabilityType, List[Dict[str, Any]]]:
        """加载安全规则"""
        return {
            VulnerabilityType.SQL_INJECTION: [
                {
                    'pattern': r'\b(execute|query|raw)\s*\(\s*["\'].*?\+.*?["\']',
                    'description': '可能的SQL注入漏洞',
                    'severity': SeverityLevel.HIGH,
                    'cwe_id': 'CWE-89',
                    'owasp_category': 'A03:2021 – Injection'
                },
                {
                    'pattern': r'\b(exec|execute|sp_executesql)\s*\(\s*["\'].*?\+',
                    'description': '动态SQL执行',
                    'severity': SeverityLevel.CRITICAL,
                    'cwe_id': 'CWE-89',
                    'owasp_category': 'A03:2021 – Injection'
                }
            ],
            VulnerabilityType.XSS: [
                {
                    'pattern': r'\b(document\.write|innerHTML|outerHTML)\s*\(\s*.*?\+',
                    'description': '可能的XSS漏洞',
                    'severity': SeverityLevel.HIGH,
                    'cwe_id': 'CWE-79',
                    'owasp_category': 'A03:2021 – Injection'
                },
                {
                    'pattern': r'\b(eval|Function|setTimeout|setInterval)\s*\(\s*.*?\+',
                    'description': '动态代码执行',
                    'severity': SeverityLevel.CRITICAL,
                    'cwe_id': 'CWE-94',
                    'owasp_category': 'A03:2021 – Injection'
                }
            ],
            VulnerabilityType.HARDCODED_CREDENTIALS: [
                {
                    'pattern': r'\b(password|passwd|pwd|secret|key|token|api_key)\s*=\s*["\'][^"\']{3,}["\']',
                    'description': '硬编码凭证',
                    'severity': SeverityLevel.HIGH,
                    'cwe_id': 'CWE-798',
                    'owasp_category': 'A07:2021 – Identification and Authentication Failures'
                },
                {
                    'pattern': r'\b(username|user|login)\s*=\s*["\'][^"\']{3,}["\']',
                    'description': '硬编码用户名',
                    'severity': SeverityLevel.MEDIUM,
                    'cwe_id': 'CWE-798',
                    'owasp_category': 'A07:2021 – Identification and Authentication Failures'
                }
            ],
            VulnerabilityType.WEAK_CRYPTOGRAPHY: [
                {
                    'pattern': r'\b(md5|sha1|crc32)\s*\(',
                    'description': '弱加密算法',
                    'severity': SeverityLevel.MEDIUM,
                    'cwe_id': 'CWE-327',
                    'owasp_category': 'A02:2021 – Cryptographic Failures'
                },
                {
                    'pattern': r'\b(des|rc4|rc5)\s*\(',
                    'description': '不安全的加密算法',
                    'severity': SeverityLevel.HIGH,
                    'cwe_id': 'CWE-327',
                    'owasp_category': 'A02:2021 – Cryptographic Failures'
                }
            ],
            VulnerabilityType.FILE_INCLUSION: [
                {
                    'pattern': r'\b(include|require|include_once|require_once)\s*\(\s*.*?\$',
                    'description': '文件包含漏洞',
                    'severity': SeverityLevel.HIGH,
                    'cwe_id': 'CWE-98',
                    'owasp_category': 'A01:2021 – Broken Access Control'
                }
            ]
        }
    
    def scan_directory(self, directory_path: str, 
                      file_patterns: List[str] = None,
                      exclude_patterns: List[str] = None) -> ScanResult:
        """扫描目录"""
        start_time = time.time()
        
        directory = Path(directory_path)
        all_files = list(directory.rglob('*'))
        
        # 过滤文件
        source_files = self._filter_files(all_files, file_patterns, exclude_patterns)
        
        vulnerabilities = []
        
        for file_path in source_files:
            try:
                file_vulnerabilities = self.scan_file(file_path)
                vulnerabilities.extend(file_vulnerabilities)
            except Exception as e:
                self.logger.error(f"扫描文件失败 {file_path}: {e}")
        
        scan_time = time.time() - start_time
        
        # 生成摘要
        summary = self._generate_summary(vulnerabilities)
        
        return ScanResult(
            total_files=len(all_files),
            scanned_files=len(source_files),
            vulnerabilities=vulnerabilities,
            scan_time=scan_time,
            summary=summary
        )
    
    def scan_file(self, file_path: str) -> List[Vulnerability]:
        """扫描单个文件"""
        vulnerabilities = []
        
        try:
            with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
                content = f.read()
                lines = content.splitlines()
            
            file_extension = Path(file_path).suffix.lower()
            
            # 根据文件类型选择扫描器
            if file_extension == '.py':
                vulnerabilities.extend(self._scan_python_file(file_path, lines))
            elif file_extension in ['.js', '.ts']:
                vulnerabilities.extend(self._scan_javascript_file(file_path, lines))
            elif file_extension == '.java':
                vulnerabilities.extend(self._scan_java_file(file_path, lines))
            elif file_extension == '.cs':
                vulnerabilities.extend(self._scan_csharp_file(file_path, lines))
            else:
                vulnerabilities.extend(self._scan_generic_file(file_path, lines))
        
        except Exception as e:
            self.logger.error(f"读取文件失败 {file_path}: {e}")
        
        return vulnerabilities
    
    def _filter_files(self, files: List[Path], 
                     include_patterns: List[str] = None,
                     exclude_patterns: List[str] = None) -> List[Path]:
        """过滤文件"""
        filtered_files = []
        
        for file_path in files:
            if not file_path.is_file():
                continue
            
            # 检查文件扩展名
            if file_path.suffix.lower() not in self.file_extensions:
                continue
            
            # 检查包含模式
            if include_patterns:
                if not any(file_path.match(pattern) for pattern in include_patterns):
                    continue
            
            # 检查排除模式
            if exclude_patterns:
                if any(file_path.match(pattern) for pattern in exclude_patterns):
                    continue
            
            filtered_files.append(file_path)
        
        return filtered_files
    
    def _scan_python_file(self, file_path: str, lines: List[str]) -> List[Vulnerability]:
        """扫描Python文件"""
        vulnerabilities = []
        
        try:
            # 解析AST
            tree = ast.parse('\n'.join(lines))
            
            # AST分析
            vulnerabilities.extend(self._analyze_python_ast(file_path, tree, lines))
            
        except SyntaxError:
            # 如果解析失败，使用正则表达式扫描
            vulnerabilities.extend(self._scan_generic_file(file_path, lines))
        
        return vulnerabilities
    
    def _analyze_python_ast(self, file_path: str, tree: ast.AST, lines: List[str]) -> List[Vulnerability]:
        """分析Python AST"""
        vulnerabilities = []
        
        class SecurityVisitor(ast.NodeVisitor):
            def visit_Call(self, node):
                # 检查危险的函数调用
                if isinstance(node.func, ast.Name):
                    func_name = node.func.id
                    
                    # SQL注入检查
                    if func_name in ['execute', 'executemany', 'query']:
                        if self._check_sql_injection(node):
                            vulnerabilities.append(Vulnerability(
                                id=f"SQL_INJECTION_{node.lineno}",
                                type=VulnerabilityType.SQL_INJECTION,
                                severity=SeverityLevel.HIGH,
                                title="可能的SQL注入漏洞",
                                description="检测到可能的SQL注入漏洞",
                                file_path=file_path,
                                line_number=node.lineno,
                                column_number=node.col_offset,
                                code_snippet=lines[node.lineno - 1] if node.lineno <= len(lines) else "",
                                cwe_id="CWE-89",
                                owasp_category="A03:2021 – Injection"
                            ))
                    
                    # 危险函数调用
                    elif func_name in ['eval', 'exec', 'compile']:
                        vulnerabilities.append(Vulnerability(
                            id=f"CODE_INJECTION_{node.lineno}",
                            type=VulnerabilityType.CODE_INJECTION,
                            severity=SeverityLevel.CRITICAL,
                            title="危险的代码执行",
                            description=f"检测到危险的函数调用: {func_name}",
                            file_path=file_path,
                            line_number=node.lineno,
                            column_number=node.col_offset,
                            code_snippet=lines[node.lineno - 1] if node.lineno <= len(lines) else "",
                            cwe_id="CWE-94",
                            owasp_category="A03:2021 – Injection"
                        ))
                
                self.generic_visit(node)
            
            def _check_sql_injection(self, node):
                """检查SQL注入"""
                # 简化的检查逻辑
                if node.args:
                    for arg in node.args:
                        if isinstance(arg, ast.BinOp) and isinstance(arg.op, ast.Add):
                            if isinstance(arg.left, ast.Str) or isinstance(arg.right, ast.Str):
                                return True
                return False
        
        visitor = SecurityVisitor()
        visitor.visit(tree)
        
        return vulnerabilities
    
    def _scan_javascript_file(self, file_path: str, lines: List[str]) -> List[Vulnerability]:
        """扫描JavaScript文件"""
        vulnerabilities = []
        
        for line_num, line in enumerate(lines, 1):
            # XSS检查
            xss_patterns = [
                r'document\.write\s*\(',
                r'innerHTML\s*=',
                r'eval\s*\(',
                r'Function\s*\(',
                r'setTimeout\s*\(',
                r'setInterval\s*\('
            ]
            
            for pattern in xss_patterns:
                if re.search(pattern, line, re.IGNORECASE):
                    vulnerabilities.append(Vulnerability(
                        id=f"XSS_{line_num}",
                        type=VulnerabilityType.XSS,
                        severity=SeverityLevel.HIGH,
                        title="可能的XSS漏洞",
                        description="检测到可能的跨站脚本攻击漏洞",
                        file_path=file_path,
                        line_number=line_num,
                        column_number=0,
                        code_snippet=line.strip(),
                        cwe_id="CWE-79",
                        owasp_category="A03:2021 – Injection"
                    ))
                    break
        
        return vulnerabilities
    
    def _scan_java_file(self, file_path: str, lines: List[str]) -> List[Vulnerability]:
        """扫描Java文件"""
        vulnerabilities = []
        
        for line_num, line in enumerate(lines, 1):
            # SQL注入检查
            if re.search(r'executeQuery\s*\(\s*.*?\+', line, re.IGNORECASE):
                vulnerabilities.append(Vulnerability(
                    id=f"SQL_INJECTION_{line_num}",
                    type=VulnerabilityType.SQL_INJECTION,
                    severity=SeverityLevel.HIGH,
                    title="可能的SQL注入漏洞",
                    description="检测到可能的SQL注入漏洞",
                    file_path=file_path,
                    line_number=line_num,
                    column_number=0,
                    code_snippet=line.strip(),
                    cwe_id="CWE-89",
                    owasp_category="A03:2021 – Injection"
                ))
            
            # 硬编码凭证检查
            if re.search(r'(password|passwd|pwd)\s*=\s*"[^"]{3,}"', line, re.IGNORECASE):
                vulnerabilities.append(Vulnerability(
                    id=f"HARDCODED_CREDENTIALS_{line_num}",
                    type=VulnerabilityType.HARDCODED_CREDENTIALS,
                    severity=SeverityLevel.HIGH,
                    title="硬编码凭证",
                    description="检测到硬编码的密码或凭证",
                    file_path=file_path,
                    line_number=line_num,
                    column_number=0,
                    code_snippet=line.strip(),
                    cwe_id="CWE-798",
                    owasp_category="A07:2021 – Identification and Authentication Failures"
                ))
        
        return vulnerabilities
    
    def _scan_csharp_file(self, file_path: str, lines: List[str]) -> List[Vulnerability]:
        """扫描C#文件"""
        vulnerabilities = []
        
        for line_num, line in enumerate(lines, 1):
            # SQL注入检查
            if re.search(r'ExecuteReader\s*\(\s*.*?\+', line, re.IGNORECASE):
                vulnerabilities.append(Vulnerability(
                    id=f"SQL_INJECTION_{line_num}",
                    type=VulnerabilityType.SQL_INJECTION,
                    severity=SeverityLevel.HIGH,
                    title="可能的SQL注入漏洞",
                    description="检测到可能的SQL注入漏洞",
                    file_path=file_path,
                    line_number=line_num,
                    column_number=0,
                    code_snippet=line.strip(),
                    cwe_id="CWE-89",
                    owasp_category="A03:2021 – Injection"
                ))
        
        return vulnerabilities
    
    def _scan_generic_file(self, file_path: str, lines: List[str]) -> List[Vulnerability]:
        """扫描通用文件"""
        vulnerabilities = []
        
        for line_num, line in enumerate(lines, 1):
            # 应用所有规则
            for vuln_type, rules in self.rules.items():
                for rule in rules:
                    if re.search(rule['pattern'], line, re.IGNORECASE):
                        vulnerabilities.append(Vulnerability(
                            id=f"{vuln_type.value.upper()}_{line_num}",
                            type=vuln_type,
                            severity=rule['severity'],
                            title=rule['description'],
                            description=rule['description'],
                            file_path=file_path,
                            line_number=line_num,
                            column_number=0,
                            code_snippet=line.strip(),
                            cwe_id=rule.get('cwe_id'),
                            owasp_category=rule.get('owasp_category')
                        ))
                        break
        
        return vulnerabilities
    
    def _generate_summary(self, vulnerabilities: List[Vulnerability]) -> Dict[str, int]:
        """生成扫描摘要"""
        summary = {
            'total': len(vulnerabilities),
            'critical': 0,
            'high': 0,
            'medium': 0,
            'low': 0,
            'info': 0
        }
        
        for vuln in vulnerabilities:
            severity = vuln.severity.value
            if severity in summary:
                summary[severity] += 1
        
        return summary
    
    def generate_report(self, scan_result: ScanResult, output_format: str = "json") -> str:
        """生成扫描报告"""
        if output_format.lower() == "json":
            return self._generate_json_report(scan_result)
        elif output_format.lower() == "html":
            return self._generate_html_report(scan_result)
        else:
            raise ValueError(f"不支持的报告格式: {output_format}")
    
    def _generate_json_report(self, scan_result: ScanResult) -> str:
        """生成JSON报告"""
        report_data = {
            'scan_info': {
                'total_files': scan_result.total_files,
                'scanned_files': scan_result.scanned_files,
                'scan_time': scan_result.scan_time,
                'timestamp': datetime.now().isoformat()
            },
            'summary': scan_result.summary,
            'vulnerabilities': [
                {
                    'id': vuln.id,
                    'type': vuln.type.value,
                    'severity': vuln.severity.value,
                    'title': vuln.title,
                    'description': vuln.description,
                    'file_path': vuln.file_path,
                    'line_number': vuln.line_number,
                    'column_number': vuln.column_number,
                    'code_snippet': vuln.code_snippet,
                    'cwe_id': vuln.cwe_id,
                    'owasp_category': vuln.owasp_category,
                    'remediation': vuln.remediation,
                    'references': vuln.references or []
                }
                for vuln in scan_result.vulnerabilities
            ]
        }
        
        return json.dumps(report_data, indent=2, ensure_ascii=False)
    
    def _generate_html_report(self, scan_result: ScanResult) -> str:
        """生成HTML报告"""
        html_template = """
<!DOCTYPE html>
<html>
<head>
    <title>安全扫描报告</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .header { background-color: #f5f5f5; padding: 20px; border-radius: 5px; }
        .summary { margin: 20px 0; }
        .vulnerability { border: 1px solid #ddd; margin: 10px 0; padding: 15px; border-radius: 5px; }
        .critical { border-left: 5px solid #d32f2f; }
        .high { border-left: 5px solid #f57c00; }
        .medium { border-left: 5px solid 
