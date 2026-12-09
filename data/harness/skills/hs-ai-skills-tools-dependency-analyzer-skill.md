---
disable-model-invocation: true
name: hs-ai-skills-tools-dependency-analyzer-skill
description: "依赖分析器技能｜当分析依赖时，检查漏洞，查找未使用的包，管理版本。分析和优化依赖。"
metadata:
  tags: "依赖分析器技能,ai-skills,tools,dependency-analyzer,skill,md,当分析依赖时,检查漏洞,查找未使用的包,管理版本,分析和优化依赖"
  category: "ai-skills"
---

# 依赖分析器技能

## 概述

依赖是项目的风险来源。漏洞、过时版本和未使用的包会逐渐累积。在部署前必须进行分析。

**核心原则**: 了解你的依赖。好的依赖管理应该安全、精简、及时更新、版本可控。坏的依赖管理会导致安全风险、技术债务、维护困难。

## 何时使用

**始终:**
- 生产部署前
- 检查安全更新时
- 查找未使用包时
- 检测冲突时
- 管理技术债务时

**触发短语:**
- "检查漏洞"
- "查找未使用依赖"
- "更新依赖"
- "检测冲突"
- "检查过时包"

## 依赖分析器技能功能

### 安全性检查
- 漏洞扫描
- 安全建议
- 风险评估
- 补丁建议
- 许可证检查
- 供应链安全

### 依赖优化
- 未使用包检测
- 版本更新建议
- 冲突解决
- 依赖树分析
- 包大小优化
- 替代方案建议

### 版本管理
- 版本兼容性检查
- 语义化版本分析
- 更新策略制定
- 锁定文件验证
- 发布周期管理
- 回滚计划

### 质量评估
- 包质量评分
- 维护状态检查
- 社区活跃度
- 文档完整性
- 测试覆盖率
- 性能影响

## 常见问题

**❌ 安全漏洞**
- 使用已知漏洞的包
- 未及时更新安全补丁
- 恶意依赖注入
- 许可证合规问题

**❌ 依赖冗余**
- 未使用的包堆积
- 重复功能依赖
- 过度依赖
- 传递依赖过多

**❌ 版本冲突**
- 版本不兼容
- 依赖树冲突
- 锁定文件不一致
- 更新困难

**❌ 维护困难**
- 依赖版本过时
- 维护者不活跃
- 文档缺失
- 社区支持不足

## 代码示例

### 依赖分析器

```python
#!/usr/bin/env python3
import json
import re
import subprocess
import requests
from pathlib import Path
from typing import Dict, List, Optional, Set, Tuple
from dataclasses import dataclass
from enum import Enum
import semver
import toml
import yaml

class VulnerabilityLevel(Enum):
    """漏洞等级"""
    LOW = "low"
    MEDIUM = "medium"
    HIGH = "high"
    CRITICAL = "critical"

class PackageManager(Enum):
    """包管理器类型"""
    NPM = "npm"
    PIP = "pip"
    MAVEN = "maven"
    GRADLE = "gradle"
    YARN = "yarn"

@dataclass
class Dependency:
    """依赖信息"""
    name: str
    version: str
    dev: bool = False
    optional: bool = False
    direct: bool = True
    licenses: List[str] = None
    size: int = 0
    last_updated: str = ""

@dataclass
class Vulnerability:
    """漏洞信息"""
    package: str
    severity: VulnerabilityLevel
    title: str
    description: str
    patched_versions: List[str]
    cve_id: Optional[str] = None
    references: List[str] = None

@dataclass
class DependencyIssue:
    """依赖问题"""
    type: str
    severity: str
    package: str
    description: str
    suggestion: str
    details: Dict = None

class DependencyAnalyzer:
    """依赖分析器"""
    
    def __init__(self, project_path: str = "."):
        self.project_path = Path(project_path)
        self.dependencies: Dict[str, Dependency] = {}
        self.vulnerabilities: List[Vulnerability] = []
        self.issues: List[DependencyIssue] = []
        self.package_manager = self._detect_package_manager()
    
    def _detect_package_manager(self) -> PackageManager:
        """检测包管理器类型"""
        if (self.project_path / "package.json").exists():
            if (self.project_path / "yarn.lock").exists():
                return PackageManager.YARN
            return PackageManager.NPM
        elif (self.project_path / "requirements.txt").exists() or (self.project_path / "pyproject.toml").exists():
            return PackageManager.PIP
        elif (self.project_path / "pom.xml").exists():
            return PackageManager.MAVEN
        elif (self.project_path / "build.gradle").exists():
            return PackageManager.GRADLE
        else:
            return PackageManager.NPM  # 默认
    
    def parse_dependencies(self) -> Dict[str, Dependency]:
        """解析依赖文件"""
        if self.package_manager == PackageManager.NPM:
            return self._parse_npm_dependencies()
        elif self.package_manager == PackageManager.PIP:
            return self._parse_pip_dependencies()
        elif self.package_manager == PackageManager.MAVEN:
            return self._parse_maven_dependencies()
        elif self.package_manager == PackageManager.GRADLE:
            return self._parse_gradle_dependencies()
        else:
            return {}
    
    def _parse_npm_dependencies(self) -> Dict[str, Dependency]:
        """解析npm依赖"""
        package_json_path = self.project_path / "package.json"
        
        try:
            with open(package_json_path, 'r', encoding='utf-8') as f:
                package_data = json.load(f)
            
            dependencies = {}
            
            # 解析生产依赖
            for name, version in package_data.get('dependencies', {}).items():
                dependencies[name] = Dependency(
                    name=name,
                    version=version,
                    dev=False,
                    direct=True
                )
            
            # 解析开发依赖
            for name, version in package_data.get('devDependencies', {}).items():
                dependencies[name] = Dependency(
                    name=name,
                    version=version,
                    dev=True,
                    direct=True
                )
            
            # 解析可选依赖
            for name, version in package_data.get('optionalDependencies', {}).items():
                if name in dependencies:
                    dependencies[name].optional = True
                else:
                    dependencies[name] = Dependency(
                        name=name,
                        version=version,
                        dev=False,
                        optional=True,
                        direct=True
                    )
            
            return dependencies
        
        except (FileNotFoundError, json.JSONDecodeError) as e:
            print(f"解析package.json失败: {e}")
            return {}
    
    def _parse_pip_dependencies(self) -> Dict[str, Dependency]:
        """解析pip依赖"""
        dependencies = {}
        
        # 解析requirements.txt
        req_file = self.project_path / "requirements.txt"
        if req_file.exists():
            try:
                with open(req_file, 'r', encoding='utf-8') as f:
                    for line in f:
                        line = line.strip()
                        if line and not line.startswith('#'):
                            # 解析包名和版本
                            match = re.match(r'^([a-zA-Z0-9\-_.]+)([><=!]+.*)?$', line)
                            if match:
                                name = match.group(1)
                                version = match.group(2) or "*"
                                dependencies[name] = Dependency(
                                    name=name,
                                    version=version,
                                    dev=False,
                                    direct=True
                                )
            except Exception as e:
                print(f"解析requirements.txt失败: {e}")
        
        # 解析pyproject.toml
        pyproject_file = self.project_path / "pyproject.toml"
        if pyproject_file.exists():
            try:
                with open(pyproject_file, 'r', encoding='utf-8') as f:
                    pyproject_data = toml.load(f)
                
                # 解析项目依赖
                deps = pyproject_data.get('project', {}).get('dependencies', [])
                for dep in deps:
                    match = re.match(r'^([a-zA-Z0-9\-_.]+)([><=!]+.*)?$', dep)
                    if match:
                        name = match.group(1)
                        version = match.group(2) or "*"
                        dependencies[name] = Dependency(
                            name=name,
                            version=version,
                            dev=False,
                            direct=True
                        )
                
                # 解析可选依赖
                optional_deps = pyproject_data.get('project', {}).get('optional-dependencies', {})
                for group, deps in optional_deps.items():
                    for dep in deps:
                        match = re.match(r'^([a-zA-Z0-9\-_.]+)([><=!]+.*)?$', dep)
                        if match:
                            name = match.group(1)
                            version = match.group(2) or "*"
                            if name in dependencies:
                                dependencies[name].optional = True
                            else:
                                dependencies[name] = Dependency(
                                    name=name,
                                    version=version,
                                    dev=False,
                                    optional=True,
                                    direct=True
                                )
            except Exception as e:
                print(f"解析pyproject.toml失败: {e}")
        
        return dependencies
    
    def _parse_maven_dependencies(self) -> Dict[str, Dependency]:
        """解析Maven依赖"""
        pom_file = self.project_path / "pom.xml"
        
        try:
            import xml.etree.ElementTree as ET
            tree = ET.parse(pom_file)
            root = tree.getroot()
            
            dependencies = {}
            
            # 处理命名空间
            namespace = {'maven': 'http://maven.apache.org/POM/4.0.0'}
            
            for dep in root.findall('.//maven:dependency', namespace):
                group_id = dep.find('maven:groupId', namespace)
                artifact_id = dep.find('maven:artifactId', namespace)
                version = dep.find('maven:version', namespace)
                scope = dep.find('maven:scope', namespace)
                
                if group_id is not None and artifact_id is not None:
                    name = f"{group_id.text}:{artifact_id.text}"
                    version_str = version.text if version is not None else "*"
                    is_dev = scope is not None and scope.text == 'test'
                    
                    dependencies[name] = Dependency(
                        name=name,
                        version=version_str,
                        dev=is_dev,
                        direct=True
                    )
            
            return dependencies
        
        except Exception as e:
            print(f"解析pom.xml失败: {e}")
            return {}
    
    def _parse_gradle_dependencies(self) -> Dict[str, Dependency]:
        """解析Gradle依赖"""
        build_file = self.project_path / "build.gradle"
        
        try:
            with open(build_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            dependencies = {}
            
            # 解析依赖声明
            # 简单的正则匹配，实际项目中可能需要更复杂的解析
            patterns = [
                r'implementation\s+[\'"]([^:]+):([^:]+):([^\'"]+)[\'"]',
                r'api\s+[\'"]([^:]+):([^:]+):([^\'"]+)[\'"]',
                r'testImplementation\s+[\'"]([^:]+):([^:]+):([^\'"]+)[\'"]',
                r'compile\s+[\'"]([^:]+):([^:]+):([^\'"]+)[\'"]',
                r'testCompile\s+[\'"]([^:]+):([^:]+):([^\'"]+)[\'"]'
            ]
            
            for pattern in patterns:
                matches = re.finditer(pattern, content)
                for match in matches:
                    group_id, artifact_id, version = match.groups()
                    name = f"{group_id}:{artifact_id}"
                    is_dev = 'test' in pattern
                    
                    dependencies[name] = Dependency(
                        name=name,
                        version=version,
                        dev=is_dev,
                        direct=True
                    )
            
            return dependencies
        
        except Exception as e:
            print(f"解析build.gradle失败: {e}")
            return {}
    
    def check_vulnerabilities(self) -> List[Vulnerability]:
        """检查安全漏洞"""
        vulnerabilities = []
        
        for dep_name, dependency in self.dependencies.items():
            # 这里应该调用实际的漏洞数据库API
            # 例如: npm audit, pip audit, OWASP Dependency-Check等
            # 这里是模拟实现
            mock_vulns = self._get_mock_vulnerabilities(dep_name, dependency.version)
            vulnerabilities.extend(mock_vulns)
        
        self.vulnerabilities = vulnerabilities
        return vulnerabilities
    
    def _get_mock_vulnerabilities(self, package: str, version: str) -> List[Vulnerability]:
        """获取模拟漏洞数据"""
        # 实际实现中应该调用真实的漏洞数据库
        mock_vulns = []
        
        # 模拟一些常见漏洞
        if package.lower() in ['lodash', 'request', 'moment']:
            mock_vulns.append(Vulnerability(
                package=package,
                severity=VulnerabilityLevel.HIGH,
                title="原型污染漏洞",
                description="包中存在原型污染漏洞，可能导致安全风险",
                patched_versions=[">=4.17.21"],
                cve_id="CVE-2021-23337"
            ))
        
        if package.lower() in ['axios', 'express']:
            mock_vulns.append(Vulnerability(
                package=package,
                severity=VulnerabilityLevel.MEDIUM,
                title="SSRF漏洞",
                description="服务器端请求伪造漏洞",
                patched_versions=[">=0.21.1"],
                cve_id="CVE-2021-3749"
            ))
        
        return mock_vulns
    
    def find_unused_dependencies(self) -> List[str]:
        """查找未使用的依赖"""
        unused = []
        
        if self.package_manager == PackageManager.NPM:
            unused = self._find_unused_npm()
        elif self.package_manager == PackageManager.PIP:
            unused = self._find_unused_pip()
        
        return unused
    
    def _find_unused_npm(self) -> List[str]:
        """查找npm未使用依赖"""
        # 这里应该使用实际的代码分析
        # 例如: depcheck工具
        # 简化实现
        unused = []
        
        for dep_name, dependency in self.dependencies.items():
            if not dependency.dev:
                # 检查代码中是否使用了这个依赖
                if not self._is_npm_dep_used(dep_name):
                    unused.append(dep_name)
        
        return unused
    
    def _is_npm_dep_used(self, dep_name: str) -> bool:
        """检查npm依赖是否被使用"""
        # 简化实现，实际应该扫描代码文件
        source_files = []
        
        # 查找源代码文件
        for pattern in ['**/*.js', '**/*.ts', '**/*.jsx', '**/*.tsx']:
            source_files.extend(self.project_path.glob(pattern))
        
        for file_path in source_files:
            try:
                with open(file_path, 'r', encoding='utf-8') as f:
                    content = f.read()
                
                # 检查import/require语句
                patterns = [
                    f'import.*from.*[\'"]{dep_name}[\'"]',
                    f'require\([\'"]{dep_name}[\'"]\)',
                    f'import.*[\'"]{dep_name}[\'"]'
                ]
                
                for pattern in patterns:
                    if re.search(pattern, content):
                        return True
            
            except Exception:
                continue
        
        return False
    
    def _find_unused_pip(self) -> List[str]:
        """查找pip未使用依赖"""
        # 类似npm的实现
        unused = []
        
        for dep_name, dependency in self.dependencies.items():
            if not dependency.dev:
                if not self._is_pip_dep_used(dep_name):
                    unused.append(dep_name)
        
        return unused
    
    def _is_pip_dep_used(self, dep_name: str) -> bool:
        """检查pip依赖是否被使用"""
        source_files = []
        
        # 查找Python源代码文件
        for pattern in ['**/*.py']:
            source_files.extend(self.project_path.glob(pattern))
        
        for file_path in source_files:
            try:
                with open(file_path, 'r', encoding='utf-8') as f:
                    content = f.read()
                
                # 检查import语句
                patterns = [
                    f'import {dep_name}',
                    f'from {dep_name} import',
                    f'import {dep_name.replace("-", "_")}',
                    f'from {dep_name.replace("-", "_")} import'
                ]
                
                for pattern in patterns:
                    if re.search(pattern, content):
                        return True
            
            except Exception:
                continue
        
        return False
    
    def check_outdated_dependencies(self) -> Dict[str, Dict]:
        """检查过时依赖"""
        outdated = {}
        
        for dep_name, dependency in self.dependencies.items():
            latest_version = self._get_latest_version(dep_name)
            if latest_version and self._is_outdated(dependency.version, latest_version):
                outdated[dep_name] = {
                    'current': dependency.version,
                    'latest': latest_version,
                    'type': self._get_update_type(dependency.version, latest_version)
                }
        
        return outdated
    
    def _get_latest_version(self, package: str) -> Optional[str]:
        """获取最新版本"""
        # 实际实现应该调用npm registry, PyPI等API
        # 这里是模拟实现
        return "1.2.3"
    
    def _is_outdated(self, current: str, latest: str) -> bool:
        """检查是否过时"""
        try:
            # 简化的版本比较
            current_clean = current.replace('^', '').replace('~', '').replace('>=', '').replace('<=', '')
            latest_clean = latest.replace('^', '').replace('~', '').replace('>=', '').replace('<=', '')
            
            return current_clean != latest_clean
        except:
            return False
    
    def _get_update_type(self, current: str, latest: str) -> str:
        """获取更新类型"""
        try:
            current_clean = current.replace('^', '').replace('~', '').replace('>=', '').replace('<=', '')
            latest_clean = latest.replace('^', '').replace('~', '').replace('>=', '').replace('<=', '')
            
            current_parts = current_clean.split('.')
            latest_parts = latest_clean.split('.')
            
            if len(current_parts) >= 1 and len(latest_parts) >= 1:
                if current_parts[0] != latest_parts[0]:
                    return "major"
                elif len(current_parts) >= 2 and current_parts[1] != latest_parts[1]:
                    return "minor"
                else:
                    return "patch"
            
            return "patch"
        except:
            return "patch"
    
    def analyze_dependency_tree(self) -> Dict:
        """分析依赖树"""
        # 这里应该解析实际的依赖树文件
        # 例如: npm ls, pip show等
        return {
            'total_dependencies': len(self.dependencies),
            'direct_dependencies': len([d for d in self.dependencies.values() if d.direct]),
            'transitive_dependencies': len([d for d in self.dependencies.values() if not d.direct]),
            'dev_dependencies': len([d for d in self.dependencies.values() if d.dev]),
            'optional_dependencies': len([d for d in self.dependencies.values() if d.optional])
        }
    
    def generate_report(self) -> Dict:
        """生成分析报告"""
        # 解析依赖
        self.dependencies = self.parse_dependencies()
        
        # 执行各项检查
        vulnerabilities = self.check_vulnerabilities()
        unused_deps = self.find_unused_dependencies()
        outdated_deps = self.check_outdated_dependencies()
        tree_analysis = self.analyze_dependency_tree()
        
        # 统计信息
        total_vulns = len(vulnerabilities)
        critical_vulns = len([v for v in vulnerabilities if v.severity == VulnerabilityLevel.CRITICAL])
        high_vulns = len([v for v in vulnerabilities if v.severity == VulnerabilityLevel.HIGH])
        medium_vulns = len([v for v in vulnerabilities if v.severity == VulnerabilityLevel.MEDIUM])
        low_vulns = len([v for v in vulnerabilities if v.severity == VulnerabilityLevel.LOW])
        
        return {
            'summary': {
                'total_dependencies': len(self.dependencies),
                'total_vulnerabilities': total_vulns,
                'critical_vulnerabilities': critical_vulns,
                'high_vulnerabilities': high_vulns,
                'medium_vulnerabilities': medium_vulns,
                'low_vulnerabilities': low_vulns,
                'unused_dependencies': len(unused_deps),
                'outdated_dependencies': len(outdated_deps)
            },
            'vulnerabilities': [
                {
                    'package': vuln.package,
                    'severity': vuln.severity.value,
                    'title': vuln.title,
                    'd
