---
disable-model-invocation: true
name: hs-ai-skills-tools-security-scanner-skill
description: "安全扫描器技能｜当扫描代码安全问题时，检测漏洞，分析安全。识别代码中的安全问题和漏洞。"
metadata:
  tags: "安全扫描器技能,ai-skills,tools,security-scanner,skill,md,当扫描代码安全问题时,检测漏洞,分析安全,识别代码中的安全问题和漏洞"
  category: "ai-skills"
---

# 安全扫描器技能

## 概述

安全漏洞是静默的。代码看起来正常但包含漏洞。部署前必须扫描。未扫描的代码是负债。

**核心原则**: 假设代码有漏洞，直到证明安全。好的安全防护应该主动、全面、持续、自动化。坏的安全防护会导致数据泄露、系统被攻击、用户损失。

## 何时使用

**始终:**
- 生产部署前
- 代码处理用户数据时
- 检查常见漏洞时
- 代码审查期间
- 依赖更新后

**触发短语:**
- "扫描安全问题"
- "这安全吗？"
- "检查漏洞"
- "查找安全错误"

## 安全扫描器技能功能

### 代码扫描
- 静态代码分析
- 动态代码分析
- 依赖漏洞检测
- 配置安全检查
- 密钥泄露检测
- 恶意代码识别

### 漏洞检测
- SQL注入检测
- XSS攻击检测
- CSRF漏洞检测
- 路径遍历检测
- 命令注入检测
- 缓冲区溢出检测

### 安全配置
- 权限配置检查
- 网络安全配置
- 数据库安全配置
- 服务器安全配置
- 容器安全配置
- 云服务安全配置

### 合规检查
- 安全标准检查
- 行业合规检查
- 数据保护检查
- 隐私政策检查
- 审计日志检查
- 安全认证检查

## 常见安全问题

**❌ 注入攻击**
- SQL注入漏洞
- NoSQL注入
- 命令注入
- 代码注入
- 模板注入

**❌ 认证问题**
- 弱密码策略
- 会话管理不当
- 多因素认证缺失
- 权限提升漏洞
- 身份验证绕过

**❌ 数据泄露**
- 敏感数据暴露
- 日志信息泄露
- 错误信息泄露
- 调试信息泄露
- 配置文件泄露

**❌ 加密问题**
- 弱加密算法
- 硬编码密钥
- 不安全的随机数
- 传输加密缺失
- 存储加密缺失

## 代码示例

### 安全扫描器

```python
#!/usr/bin/env python3
import re
import ast
import json
import hashlib
import subprocess
from pathlib import Path
from typing import Dict, List, Optional, Tuple, Set
from dataclasses import dataclass
from enum import Enum
from datetime import datetime

class SeverityLevel(Enum):
    """严重级别"""
    CRITICAL = "critical"
    HIGH = "high"
    MEDIUM = "medium"
    LOW = "low"
    INFO = "info"

class VulnerabilityType(Enum):
    """漏洞类型"""
    SQL_INJECTION = "sql_injection"
    XSS = "xss"
    CSRF = "csrf"
    PATH_TRAVERSAL = "path_traversal"
    COMMAND_INJECTION = "command_injection"
    HARDCODED_SECRET = "hardcoded_secret"
    WEAK_CRYPTO = "weak_crypto"
    INSECURE_RANDOM = "insecure_random"
    AUTH_ISSUE = "auth_issue"
    DATA_EXPOSURE = "data_exposure"

@dataclass
class Vulnerability:
    """漏洞信息"""
    type: VulnerabilityType
    severity: SeverityLevel
    file_path: str
    line_number: int
    column: int
    description: str
    code_snippet: str
    recommendation: str
    cwe_id: Optional[str] = None
    cvss_score: Optional[float] = None

@dataclass
class SecurityReport:
    """安全报告"""
    scan_time: datetime
    total_files: int
    scanned_files: int
    vulnerabilities: List[Vulnerability]
    summary: Dict[str, int]

class SecurityScanner:
    """安全扫描器"""
    
    def __init__(self, scan_path: str = "."):
        self.scan_path = Path(scan_path)
        self.vulnerabilities: List[Vulnerability] = []
        self.scanned_files = 0
        
        # 安全模式
        self.security_patterns = {
            VulnerabilityType.SQL_INJECTION: [
                r'execute\s*\(\s*["\'].*\+.*["\']',
                r'query\s*\(\s*["\'].*\+.*["\']',
                r'format\s*\(\s*["\'].*\%.*["\']',
                r'\.execute\s*\(\s*f[\'"][^\'"]*\{[^}]*\}[^\'"]*[\'"]',
                r'select\s+.*\s+from\s+.*\s+where\s+.*\+',
                r'insert\s+into\s+.*\s+values\s*\(.*\+',
                r'update\s+.*\s+set\s+.*\+.*\s+where',
                r'delete\s+from\s+.*\s+where\s+.*\+'
            ],
            VulnerabilityType.XSS: [
                r'innerHTML\s*=.*\+',
                r'outerHTML\s*=.*\+',
                r'document\.write\s*\(\s*.*\+',
                r'eval\s*\(\s*.*\+',
                r'setTimeout\s*\(\s*.*\+',
                r'setInterval\s*\(\s*.*\+',
                r'<script[^>]*>.*</script>',
                r'on\w+\s*=\s*["\'][^"\']*["\']',
                r'href\s*=\s*["\']javascript:',
                r'src\s*=\s*["\'][^"\']*["\']'
            ],
            VulnerabilityType.COMMAND_INJECTION: [
                r'system\s*\(\s*.*\+',
                r'exec\s*\(\s*.*\+',
                r'subprocess\.call\s*\(\s*.*\+',
                r'os\.system\s*\(\s*.*\+',
                r'eval\s*\(\s*.*\+',
                r'shell_exec\s*\(\s*.*\+',
                r'passthru\s*\(\s*.*\+',
                r'popen\s*\(\s*.*\+'
            ],
            VulnerabilityType.HARDCODED_SECRET: [
                r'password\s*=\s*["\'][^"\']{8,}["\']',
                r'secret\s*=\s*["\'][^"\']{16,}["\']',
                r'key\s*=\s*["\'][^"\']{16,}["\']',
                r'token\s*=\s*["\'][^"\']{16,}["\']',
                r'api_key\s*=\s*["\'][^"\']{16,}["\']',
                r'private_key\s*=\s*["\'][^"\']{16,}["\']',
                r'access_token\s*=\s*["\'][^"\']{16,}["\']',
                r'auth\s*=\s*["\'][^"\']{16,}["\']'
            ],
            VulnerabilityType.WEAK_CRYPTO: [
                r'md5\s*\(',
                r'sha1\s*\(',
                r'hashlib\.md5',
                r'hashlib\.sha1',
                r'Crypto\.Cipher\.DES',
                r'Crypto\.Cipher\.RC4',
                r'openssl_encrypt\s*\([^,]*,\s*["\']DES["\']',
                r'openssl_encrypt\s*\([^,]*,\s*["\']RC4["\']'
            ],
            VulnerabilityType.INSECURE_RANDOM: [
                r'random\.random\s*\(',
                r'math\.random\s*\(',
                r'random\.randint\s*\(',
                r'random\.randrange\s*\(',
                r'time\.time\s*\(',
                r'os\.getpid\s*\(',
                r'hash\s*\([^)]*\)\s*\%[^)]*\)'
            ],
            VulnerabilityType.PATH_TRAVERSAL: [
                r'open\s*\(\s*.*\+',
                r'file\s*\(\s*.*\+',
                r'read_file\s*\(\s*.*\+',
                r'write_file\s*\(\s*.*\+',
                r'\.\.\/',
                r'\.\.\\',
                r'path\s*\.\s*join\s*\([^)]*\+[^)]*\)',
                r'os\.path\.join\s*\([^)]*\+[^)]*\)'
            ]
        }
        
        # CWE映射
        self.cwe_mapping = {
            VulnerabilityType.SQL_INJECTION: "CWE-89",
            VulnerabilityType.XSS: "CWE-79",
            VulnerabilityType.CSRF: "CWE-352",
            VulnerabilityType.PATH_TRAVERSAL: "CWE-22",
            VulnerabilityType.COMMAND_INJECTION: "CWE-78",
            VulnerabilityType.HARDCODED_SECRET: "CWE-798",
            VulnerabilityType.WEAK_CRYPTO: "CWE-327",
            VulnerabilityType.INSECURE_RANDOM: "CWE-338",
            VulnerabilityType.AUTH_ISSUE: "CWE-287",
            VulnerabilityType.DATA_EXPOSURE: "CWE-200"
        }
        
        # CVSS评分
        self.cvss_scores = {
            SeverityLevel.CRITICAL: 9.0,
            SeverityLevel.HIGH: 7.0,
            SeverityLevel.MEDIUM: 5.0,
            SeverityLevel.LOW: 3.0,
            SeverityLevel.INFO: 1.0
        }
    
    def scan(self, file_patterns: Optional[List[str]] = None) -> SecurityReport:
        """执行安全扫描"""
        start_time = datetime.now()
        
        # 获取要扫描的文件
        files_to_scan = self._get_files_to_scan(file_patterns)
        
        # 扫描每个文件
        for file_path in files_to_scan:
            self._scan_file(file_path)
        
        # 生成报告
        report = SecurityReport(
            scan_time=start_time,
            total_files=len(files_to_scan),
            scanned_files=self.scanned_files,
            vulnerabilities=self.vulnerabilities,
            summary=self._generate_summary()
        )
        
        return report
    
    def _get_files_to_scan(self, patterns: Optional[List[str]]) -> List[Path]:
        """获取要扫描的文件"""
        if not patterns:
            patterns = ["*.py", "*.js", "*.java", "*.php", "*.rb", "*.go", "*.cs"]
        
        files = []
        for pattern in patterns:
            files.extend(self.scan_path.rglob(pattern))
        
        # 排除不需要扫描的目录
        exclude_dirs = {".git", "node_modules", "__pycache__", ".venv", "venv", "dist", "build"}
        files = [f for f in files if not any(exclude_dir in f.parts for exclude_dir in exclude_dirs)]
        
        return files
    
    def _scan_file(self, file_path: Path):
        """扫描单个文件"""
        try:
            with open(file_path, 'r', encoding='utf-8', errors='ignore') as f:
                content = f.read()
                lines = content.splitlines()
            
            self.scanned_files += 1
            
            # 根据文件类型选择扫描方法
            if file_path.suffix == '.py':
                self._scan_python_file(file_path, lines)
            elif file_path.suffix == '.js':
                self._scan_javascript_file(file_path, lines)
            elif file_path.suffix == '.java':
                self._scan_java_file(file_path, lines)
            else:
                self._scan_generic_file(file_path, lines)
        
        except Exception as e:
            print(f"扫描文件 {file_path} 时出错: {e}")
    
    def _scan_python_file(self, file_path: Path, lines: List[str]):
        """扫描Python文件"""
        try:
            # 解析AST
            tree = ast.parse('\n'.join(lines))
            
            # 扫描AST节点
            for node in ast.walk(tree):
                if isinstance(node, ast.Call):
                    self._check_python_function_call(file_path, node, lines)
                elif isinstance(node, ast.Import):
                    self._check_python_import(file_path, node, lines)
                elif isinstance(node, ast.Assign):
                    self._check_python_assignment(file_path, node, lines)
        
        except SyntaxError:
            # 如果解析失败，使用文本扫描
            self._scan_generic_file(file_path, lines)
    
    def _check_python_function_call(self, file_path: Path, node: ast.Call, lines: List[str]):
        """检查Python函数调用"""
        # 检查危险的函数调用
        dangerous_functions = {
            'eval': VulnerabilityType.COMMAND_INJECTION,
            'exec': VulnerabilityType.COMMAND_INJECTION,
            'system': VulnerabilityType.COMMAND_INJECTION,
            'subprocess.call': VulnerabilityType.COMMAND_INJECTION,
            'subprocess.run': VulnerabilityType.COMMAND_INJECTION,
            'os.system': VulnerabilityType.COMMAND_INJECTION,
            'hashlib.md5': VulnerabilityType.WEAK_CRYPTO,
            'hashlib.sha1': VulnerabilityType.WEAK_CRYPTO,
            'random.random': VulnerabilityType.INSECURE_RANDOM,
            'random.randint': VulnerabilityType.INSECURE_RANDOM
        }
        
        if isinstance(node.func, ast.Name):
            func_name = node.func.id
            if func_name in dangerous_functions:
                vuln_type = dangerous_functions[func_name]
                line_num = node.lineno - 1
                if line_num < len(lines):
                    self._add_vulnerability(
                        vuln_type,
                        file_path,
                        line_num + 1,
                        1,
                        f"使用了危险的函数: {func_name}",
                        lines[line_num],
                        f"避免使用 {func_name}，使用更安全的替代方案"
                    )
        
        elif isinstance(node.func, ast.Attribute):
            if isinstance(node.func.value, ast.Name):
                module_name = node.func.value.id
                func_name = node.func.attr
                full_name = f"{module_name}.{func_name}"
                
                if full_name in dangerous_functions:
                    vuln_type = dangerous_functions[full_name]
                    line_num = node.lineno - 1
                    if line_num < len(lines):
                        self._add_vulnerability(
                            vuln_type,
                            file_path,
                            line_num + 1,
                            1,
                            f"使用了危险的函数: {full_name}",
                            lines[line_num],
                            f"避免使用 {full_name}，使用更安全的替代方案"
                        )
    
    def _check_python_import(self, file_path: Path, node: ast.Import, lines: List[str]):
        """检查Python导入"""
        dangerous_modules = {
            'pickle': 'pickle模块可能执行恶意代码',
            'cPickle': 'cPickle模块可能执行恶意代码',
            'subprocess': 'subprocess模块可能被用于命令注入',
            'os': 'os模块可能被用于命令注入'
        }
        
        for alias in node.names:
            if alias.name in dangerous_modules:
                line_num = node.lineno - 1
                if line_num < len(lines):
                    self._add_vulnerability(
                        VulnerabilityType.COMMAND_INJECTION,
                        file_path,
                        line_num + 1,
                        1,
                        f"导入了危险的模块: {alias.name}",
                        lines[line_num],
                        f"谨慎使用 {alias.name} 模块，确保输入验证"
                    )
    
    def _check_python_assignment(self, file_path: Path, node: ast.Assign, lines: List[str]):
        """检查Python赋值"""
        # 检查硬编码密钥
        if isinstance(node.value, ast.Constant):
            value = str(node.value)
            if len(value) > 16 and any(keyword in str(node.targets[0]).lower() 
                                   for keyword in ['password', 'secret', 'key', 'token']):
                line_num = node.lineno - 1
                if line_num < len(lines):
                    self._add_vulnerability(
                        VulnerabilityType.HARDCODED_SECRET,
                        file_path,
                        line_num + 1,
                        1,
                        f"检测到硬编码的敏感信息",
                        lines[line_num],
                        "使用环境变量或配置文件存储敏感信息"
                    )
    
    def _scan_javascript_file(self, file_path: Path, lines: List[str]):
        """扫描JavaScript文件"""
        for line_num, line in enumerate(lines):
            # 检查XSS漏洞
            xss_patterns = [
                r'innerHTML\s*=',
                r'outerHTML\s*=',
                r'document\.write\s*\(',
                r'eval\s*\(',
                r'setTimeout\s*\([^,]*\+',
                r'setInterval\s*\([^,]*\+'
            ]
            
            for pattern in xss_patterns:
                if re.search(pattern, line, re.IGNORECASE):
                    self._add_vulnerability(
                        VulnerabilityType.XSS,
                        file_path,
                        line_num + 1,
                        1,
                        "检测到潜在的XSS漏洞",
                        line,
                        "使用textContent替代innerHTML，或使用安全的DOM操作方法"
                    )
            
            # 检查硬编码密钥
            secret_patterns = [
                r'password\s*=\s*["\'][^"\']{8,}["\']',
                r'secret\s*=\s*["\'][^"\']{16,}["\']',
                r'key\s*=\s*["\'][^"\']{16,}["\']',
                r'token\s*=\s*["\'][^"\']{16,}["\']'
            ]
            
            for pattern in secret_patterns:
                if re.search(pattern, line, re.IGNORECASE):
                    self._add_vulnerability(
                        VulnerabilityType.HARDCODED_SECRET,
                        file_path,
                        line_num + 1,
                        1,
                        "检测到硬编码的敏感信息",
                        line,
                        "使用环境变量或配置文件存储敏感信息"
                    )
    
    def _scan_java_file(self, file_path: Path, lines: List[str]):
        """扫描Java文件"""
        for line_num, line in enumerate(lines):
            # 检查SQL注入
            sql_patterns = [
                r'Statement\.execute\s*\(',
                r'createStatement\s*\(\s*\)',
                r'executeQuery\s*\([^)]*\+',
                r'executeUpdate\s*\([^)]*\+'
            ]
            
            for pattern in sql_patterns:
                if re.search(pattern, line, re.IGNORECASE):
                    self._add_vulnerability(
                        VulnerabilityType.SQL_INJECTION,
                        file_path,
                        line_num + 1,
                        1,
                        "检测到潜在的SQL注入漏洞",
                        line,
                        "使用PreparedStatement替代Statement，使用参数化查询"
                    )
            
            # 检查弱加密
            crypto_patterns = [
                r'MessageDigest\.getInstance\s*\(\s*["\']MD5["\']',
                r'MessageDigest\.getInstance\s*\(\s*["\']SHA1["\']',
                r'Cipher\.getInstance\s*\(\s*["\']DES["\']',
                r'Cipher\.getInstance\s*\(\s*["\']RC4["\']'
            ]
            
            for pattern in crypto_patterns:
                if re.search(pattern, line, re.IGNORECASE):
                    self._add_vulnerability(
                        VulnerabilityType.WEAK_CRYPTO,
                        file_path,
                        line_num + 1,
                        1,
                        "检测到弱加密算法",
                        line,
                        "使用强加密算法如AES-256、SHA-256等"
                    )
    
    def _scan_generic_file(self, file_path: Path, lines: List[str]):
        """通用文件扫描"""
        for line_num, line in enumerate(lines):
            # 扫描所有模式
            for vuln_type, patterns in self.security_patterns.items():
                for pattern in patterns:
                    if re.search(pattern, line, re.IGNORECASE):
                        self._add_vulnerability(
                            vuln_type,
                            file_path,
                            line_num + 1,
                            1,
                            f"检测到潜在的安全问题: {vuln_type.value}",
                            line,
                            self._get_recommendation(vuln_type)
                        )
    
    def _add_vulnerability(self, vuln_type: VulnerabilityType, file_path: Path, 
                          line_num: int, column: int, description: str, 
                          code_snippet: str, recommendation: str):
        """添加漏洞"""
        severity = self._determine_severity(vuln_type)
        cwe_id = self.cwe_mapping.get(vuln_type)
        cvss_score = self.cvss_scores.get(severity)
        
        vulnerability = Vulnerability(
            type=vuln_type,
            severity=severity,
            file_path=str(file_path),
            line_number=line_num,
            column=column,
            description=description,
            code_snippet=code_snippet,
            recommendation=recommendation,
            cwe_id=cwe_id,
            cvss_score=cvss_score
        )
        
        self.vulnerabilities.append(vulnerability)
    
    def _determine_severity(self, vuln_type: VulnerabilityType) -> SeverityLevel:
        """确定漏洞严重性"""
        severity_mapping = {
            VulnerabilityType.SQL_INJECTION: SeverityLevel.CRITICAL,
            VulnerabilityType.XSS: SeverityLevel.HIGH,
            VulnerabilityType.COMMAND_INJECTION: SeverityLevel.CRITICAL,
            VulnerabilityType.HARDCODED_SECRET: SeverityLevel.HIGH,
            VulnerabilityType.WEAK_CRYPTO: SeverityLevel.MEDIUM,
            VulnerabilityType.INSECURE_RANDOM: SeverityLevel.MEDIUM,
            VulnerabilityType.PATH_TRAVERSAL: SeverityLevel.HIGH,
            VulnerabilityType.CSRF: SeverityLevel.MEDIUM,
            VulnerabilityType.AUTH_ISSUE: SeverityLevel.HIGH,
            VulnerabilityType.DATA_EXPOSURE: SeverityLevel.MEDIUM
        }
        
        return severity_mapping.get(vuln_type, SeverityLevel.MEDIUM)
    
    def _get_recommendation(self, vuln_type: VulnerabilityType) -> str:
        """获取修复建议"""
        recommendations = {
            VulnerabilityType.SQL_INJECTION: "使用参数化查询或ORM框架，避免字符串拼接SQL",
            VulnerabilityType.XSS: "对用户输入进行HTML编码，使用安全的DOM操作方法",
            VulnerabilityType.COMMAND_INJECTION: "避免直接执行用户输入，使用白名单验证",
            VulnerabilityType.HARDCODED_SECRET: "使用环境变量或密钥管理服务存储敏感信息",
            VulnerabilityType.WEAK_CRYPTO: "使用强加密算法如AES-256、SHA-256等",
            VulnerabilityType.INSECURE_RANDOM: "使用密码学安全的随机数生成器",
            VulnerabilityType.PATH_TRAVERSAL: "验证用户输入，使用白名单限制文件访问",
            VulnerabilityType.CSRF: "使用CSRF令牌，验证请求来源",
            VulnerabilityType.AUTH_ISSUE: "实施强身份认证机制，使用多因素认证",
            VulnerabilityType.DATA_EXPOSURE: "避免在日志和错误信息中暴露敏感数据"
        }
        
        return recommendations.get(vuln_type, "请参考安全最佳实践进行修复")
    
    def _generate_summary(self) -> Dict[str, int]:
        """生成漏洞摘要"""
        summary = {
            "total": len(self.vulnerabilities),
            "critical": 0,
            "high": 0,
            "medium": 0,
            "low": 0,
            "info": 0
        }
        
        for vuln in self.vulnerabilit
