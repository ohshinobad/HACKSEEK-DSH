---
disable-model-invocation: true
name: hs-ai-skills-tools-package-manager-reference
description: "包管理器参考文档｜# 包管理器参考文档"
metadata:
  tags: "包管理器参考文档,ai-skills,tools,package-manager,reference,md"
  category: "ai-skills"
---

# 包管理器参考文档

## 包管理器概述

### 什么是包管理器
包管理器是一个专门用于管理软件包依赖、版本控制、构建发布和生命周期管理的工具。该工具支持多种包管理器（npm、yarn、pip、maven等），提供依赖分析、安全扫描、版本管理、构建优化和发布管理等功能，帮助开发团队高效管理项目依赖、确保安全合规和优化构建流程。

### 主要功能
- **多包管理器支持**: 支持npm、yarn、pip、maven、gradle、go modules、cargo等
- **依赖管理**: 依赖分析、版本控制、冲突解决和自动更新
- **安全管理**: 漏洞检测、安全策略、合规检查和许可证管理
- **构建优化**: 缓存策略、并行构建、性能优化和环境管理
- **发布管理**: 版本发布、包发布、平台集成和自动化流程

## 包管理引擎

### 核心包管理器
```python
# package_manager.py
import os
import json
import yaml
import subprocess
import re
from typing import Dict, List, Any, Optional, Union, Tuple
from dataclasses import dataclass, asdict, field
from enum import Enum
from pathlib import Path
import logging
from datetime import datetime
import hashlib
import requests
from concurrent.futures import ThreadPoolExecutor, as_completed

class PackageManagerType(Enum):
    NPM = "npm"
    YARN = "yarn"
    PNPM = "pnpm"
    PIP = "pip"
    PIPENV = "pipenv"
    POETRY = "poetry"
    MAVEN = "maven"
    GRADLE = "gradle"
    GO_MOD = "go_mod"
    CARGO = "cargo"

class DependencyType(Enum):
    PRODUCTION = "production"
    DEVELOPMENT = "development"
    OPTIONAL = "optional"
    PEER = "peer"
    BUNDLED = "bundled"

class SecurityLevel(Enum):
    CRITICAL = "critical"
    HIGH = "high"
    MEDIUM = "medium"
    LOW = "low"
    INFO = "info"

@dataclass
class PackageInfo:
    name: str
    version: str
    description: str = ""
    author: str = ""
    license: str = ""
    homepage: str = ""
    repository: str = ""
    keywords: List[str] = field(default_factory=list)
    dependencies: Dict[str, str] = field(default_factory=dict)
    dev_dependencies: Dict[str, str] = field(default_factory=dict)
    peer_dependencies: Dict[str, str] = field(default_factory=dict)
    optional_dependencies: Dict[str, str] = field(default_factory=dict)
    scripts: Dict[str, str] = field(default_factory=dict)
    engines: Dict[str, str] = field(default_factory=dict)
    files: List[str] = field(default_factory=list)
    main: str = ""
    types: str = ""

@dataclass
class VulnerabilityInfo:
    package_name: str
    vulnerability_id: str
    severity: SecurityLevel
    title: str
    description: str
    cve_id: Optional[str] = None
    cvss_score: Optional[float] = None
    patched_versions: List[str] = field(default_factory=list)
    unaffected_versions: List[str] = field(default_factory=list)
    references: List[str] = field(default_factory=list)
    published_date: Optional[str] = None
    updated_date: Optional[str] = None

@dataclass
class DependencyAnalysis:
    total_packages: int
    production_packages: int
    development_packages: int
    optional_packages: int
    peer_packages: int
    total_size: int
    vulnerabilities: List[VulnerabilityInfo] = field(default_factory=list)
    outdated_packages: List[Dict[str, Any]] = field(default_factory=list)
    duplicate_packages: List[Dict[str, Any]] = field(default_factory=list)
    unused_packages: List[str] = field(default_factory=list)
    license_issues: List[Dict[str, Any]] = field(default_factory=list)

@dataclass
class PackageManagerConfig:
    project_path: str
    package_manager: PackageManagerType
    registry_url: str = ""
    cache_enabled: bool = True
    cache_path: str = ""
    parallel_install: bool = True
    max_workers: int = 4
    security_scan: bool = True
    auto_update: bool = False
    update_strategy: str = "patch"  # patch, minor, major
    lock_file: bool = True
    audit_level: SecurityLevel = SecurityLevel.MEDIUM

class PackageManager:
    def __init__(self, config: PackageManagerConfig):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.project_path = Path(config.project_path)
        self.cache = {}
        self.vulnerability_db = VulnerabilityDatabase()
        
        # 验证项目路径
        if not self.project_path.exists():
            raise ValueError(f"项目路径不存在: {config.project_path}")
    
    def analyze_dependencies(self) -> DependencyAnalysis:
        """分析依赖"""
        self.logger.info(f"开始分析项目依赖: {self.config.project_path}")
        
        # 获取包信息
        package_info = self._get_package_info()
        
        # 分析依赖树
        dependency_tree = self._analyze_dependency_tree()
        
        # 检查漏洞
        vulnerabilities = []
        if self.config.security_scan:
            vulnerabilities = self._scan_vulnerabilities(dependency_tree)
        
        # 检查过时包
        outdated_packages = self._check_outdated_packages(dependency_tree)
        
        # 检查重复包
        duplicate_packages = self._check_duplicate_packages(dependency_tree)
        
        # 检查未使用包
        unused_packages = self._check_unused_packages(dependency_tree)
        
        # 检查许可证
        license_issues = self._check_licenses(dependency_tree)
        
        # 计算统计信息
        total_packages = len(dependency_tree)
        production_packages = len(package_info.dependencies)
        development_packages = len(package_info.dev_dependencies)
        optional_packages = len(package_info.optional_dependencies)
        peer_packages = len(package_info.peer_dependencies)
        
        # 计算总大小
        total_size = self._calculate_package_size(dependency_tree)
        
        return DependencyAnalysis(
            total_packages=total_packages,
            production_packages=production_packages,
            development_packages=development_packages,
            optional_packages=optional_packages,
            peer_packages=peer_packages,
            total_size=total_size,
            vulnerabilities=vulnerabilities,
            outdated_packages=outdated_packages,
            duplicate_packages=duplicate_packages,
            unused_packages=unused_packages,
            license_issues=license_issues
        )
    
    def _get_package_info(self) -> PackageInfo:
        """获取包信息"""
        if self.config.package_manager == PackageManagerType.NPM:
            return self._get_npm_package_info()
        elif self.config.package_manager == PackageManagerType.YARN:
            return self._get_yarn_package_info()
        elif self.config.package_manager == PackageManagerType.PIP:
            return self._get_pip_package_info()
        elif self.config.package_manager == PackageManagerType.MAVEN:
            return self._get_maven_package_info()
        else:
            raise ValueError(f"不支持的包管理器: {self.config.package_manager}")
    
    def _get_npm_package_info(self) -> PackageInfo:
        """获取npm包信息"""
        package_json_path = self.project_path / "package.json"
        
        if not package_json_path.exists():
            raise FileNotFoundError("package.json文件不存在")
        
        with open(package_json_path, 'r', encoding='utf-8') as f:
            package_data = json.load(f)
        
        return PackageInfo(
            name=package_data.get('name', ''),
            version=package_data.get('version', ''),
            description=package_data.get('description', ''),
            author=package_data.get('author', ''),
            license=package_data.get('license', ''),
            homepage=package_data.get('homepage', ''),
            repository=package_data.get('repository', {}).get('url', '') if isinstance(package_data.get('repository'), dict) else package_data.get('repository', ''),
            keywords=package_data.get('keywords', []),
            dependencies=package_data.get('dependencies', {}),
            dev_dependencies=package_data.get('devDependencies', {}),
            peer_dependencies=package_data.get('peerDependencies', {}),
            optional_dependencies=package_data.get('optionalDependencies', {}),
            scripts=package_data.get('scripts', {}),
            engines=package_data.get('engines', {}),
            files=package_data.get('files', []),
            main=package_data.get('main', ''),
            types=package_data.get('types', '')
        )
    
    def _get_yarn_package_info(self) -> PackageInfo:
        """获取yarn包信息"""
        # Yarn使用相同的package.json格式
        return self._get_npm_package_info()
    
    def _get_pip_package_info(self) -> PackageInfo:
        """获取pip包信息"""
        requirements_path = self.project_path / "requirements.txt"
        setup_py_path = self.project_path / "setup.py"
        
        dependencies = {}
        dev_dependencies = {}
        
        # 读取requirements.txt
        if requirements_path.exists():
            with open(requirements_path, 'r', encoding='utf-8') as f:
                for line in f:
                    line = line.strip()
                    if line and not line.startswith('#'):
                        # 解析依赖格式: package>=1.0.0
                        parts = re.split(r'[<>=!]', line, 1)
                        if parts:
                            package_name = parts[0].strip()
                            version_spec = line[len(package_name):].strip()
                            dependencies[package_name] = version_spec or "*"
        
        # 读取setup.py
        if setup_py_path.exists():
            # 简化的setup.py解析
            with open(setup_py_path, 'r', encoding='utf-8') as f:
                content = f.read()
                # 提取install_requires
                install_requires_match = re.search(r'install_requires\s*=\s*\[(.*?)\]', content, re.DOTALL)
                if install_requires_match:
                    requires_str = install_requires_match.group(1)
                    for req in re.findall(r'["\']([^"\']+)["\']', requires_str):
                        parts = re.split(r'[<>=!]', req, 1)
                        if parts:
                            package_name = parts[0].strip()
                            version_spec = req[len(package_name):].strip()
                            dependencies[package_name] = version_spec or "*"
        
        return PackageInfo(
            name=self.project_path.name,
            version="1.0.0",
            dependencies=dependencies,
            dev_dependencies=dev_dependencies
        )
    
    def _get_maven_package_info(self) -> PackageInfo:
        """获取maven包信息"""
        pom_path = self.project_path / "pom.xml"
        
        if not pom_path.exists():
            raise FileNotFoundError("pom.xml文件不存在")
        
        # 简化的pom.xml解析
        with open(pom_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        # 提取项目信息
        name_match = re.search(r'<name>(.*?)</name>', content)
        version_match = re.search(r'<version>(.*?)</version>', content)
        description_match = re.search(r'<description>(.*?)</description>', content)
        
        # 提取依赖
        dependencies = {}
        dep_matches = re.findall(r'<dependency>.*?<groupId>(.*?)</groupId>.*?<artifactId>(.*?)</artifactId>.*?<version>(.*?)</version>.*?</dependency>', content, re.DOTALL)
        
        for group_id, artifact_id, version in dep_matches:
            package_name = f"{group_id}:{artifact_id}"
            dependencies[package_name] = version
        
        return PackageInfo(
            name=name_match.group(1) if name_match else self.project_path.name,
            version=version_match.group(1) if version_match else "1.0.0",
            description=description_match.group(1) if description_match else "",
            dependencies=dependencies
        )
    
    def _analyze_dependency_tree(self) -> Dict[str, Any]:
        """分析依赖树"""
        if self.config.package_manager == PackageManagerType.NPM:
            return self._analyze_npm_dependency_tree()
        elif self.config.package_manager == PackageManagerType.YARN:
            return self._analyze_yarn_dependency_tree()
        elif self.config.package_manager == PackageManagerType.PIP:
            return self._analyze_pip_dependency_tree()
        elif self.config.package_manager == PackageManagerType.MAVEN:
            return self._analyze_maven_dependency_tree()
        else:
            raise ValueError(f"不支持的包管理器: {self.config.package_manager}")
    
    def _analyze_npm_dependency_tree(self) -> Dict[str, Any]:
        """分析npm依赖树"""
        try:
            # 使用npm ls命令获取依赖树
            result = subprocess.run(
                ['npm', 'ls', '--json', '--depth=0'],
                cwd=self.project_path,
                capture_output=True,
                text=True,
                timeout=30
            )
            
            if result.returncode != 0:
                self.logger.error(f"npm ls失败: {result.stderr}")
                return {}
            
            tree_data = json.loads(result.stdout)
            return tree_data
            
        except subprocess.TimeoutExpired:
            self.logger.error("npm ls超时")
            return {}
        except json.JSONDecodeError as e:
            self.logger.error(f"解析npm ls输出失败: {e}")
            return {}
    
    def _analyze_yarn_dependency_tree(self) -> Dict[str, Any]:
        """分析yarn依赖树"""
        try:
            # 使用yarn list命令获取依赖树
            result = subprocess.run(
                ['yarn', 'list', '--json', '--depth=0'],
                cwd=self.project_path,
                capture_output=True,
                text=True,
                timeout=30
            )
            
            if result.returncode != 0:
                self.logger.error(f"yarn list失败: {result.stderr}")
                return {}
            
            # 解析yarn JSON输出
            lines = result.stdout.strip().split('\n')
            tree_data = {}
            
            for line in lines:
                try:
                    data = json.loads(line)
                    if 'data' in data:
                        tree_data.update(data['data'])
                except json.JSONDecodeError:
                    continue
            
            return tree_data
            
        except subprocess.TimeoutExpired:
            self.logger.error("yarn list超时")
            return {}
    
    def _analyze_pip_dependency_tree(self) -> Dict[str, Any]:
        """分析pip依赖树"""
        try:
            # 使用pip list命令获取已安装包
            result = subprocess.run(
                ['pip', 'list', '--format=json'],
                cwd=self.project_path,
                capture_output=True,
                text=True,
                timeout=30
            )
            
            if result.returncode != 0:
                self.logger.error(f"pip list失败: {result.stderr}")
                return {}
            
            packages = json.loads(result.stdout)
            tree_data = {
                'packages': {pkg['name']: pkg for pkg in packages}
            }
            
            return tree_data
            
        except subprocess.TimeoutExpired:
            self.logger.error("pip list超时")
            return {}
    
    def _analyze_maven_dependency_tree(self) -> Dict[str, Any]:
        """分析maven依赖树"""
        try:
            # 使用mvn dependency:tree命令获取依赖树
            result = subprocess.run(
                ['mvn', 'dependency:tree', '-DoutputType=json'],
                cwd=self.project_path,
                capture_output=True,
                text=True,
                timeout=60
            )
            
            if result.returncode != 0:
                self.logger.error(f"mvn dependency:tree失败: {result.stderr}")
                return {}
            
            # 解析Maven依赖树输出
            # 这里需要根据实际输出格式进行解析
            tree_data = {'dependencies': []}
            
            lines = result.stdout.strip().split('\n')
            for line in lines:
                if '+' in line or '\\' in line:
                    # 解析依赖行
                    dep_match = re.search(r'([^-]+)--\s+(.+):(.+):(.+):(.+)', line)
                    if dep_match:
                        scope, group_id, artifact_id, packaging, version = dep_match.groups()
                        tree_data['dependencies'].append({
                            'groupId': group_id.strip(),
                            'artifactId': artifact_id.strip(),
                            'version': version.strip(),
                            'scope': scope.strip()
                        })
            
            return tree_data
            
        except subprocess.TimeoutExpired:
            self.logger.error("mvn dependency:tree超时")
            return {}
    
    def _scan_vulnerabilities(self, dependency_tree: Dict[str, Any]) -> List[VulnerabilityInfo]:
        """扫描漏洞"""
        vulnerabilities = []
        
        # 提取所有包名和版本
        packages = self._extract_packages_from_tree(dependency_tree)
        
        # 并发检查漏洞
        with ThreadPoolExecutor(max_workers=self.config.max_workers) as executor:
            future_to_package = {
                executor.submit(self.vulnerability_db.check_vulnerability, name, version): (name, version)
                for name, version in packages.items()
            }
            
            for future in as_completed(future_to_package):
                name, version = future_to_package[future]
                try:
                    vulns = future.result()
                    vulnerabilities.extend(vulns)
                except Exception as e:
                    self.logger.error(f"检查包漏洞失败 {name}@{version}: {e}")
        
        return vulnerabilities
    
    def _extract_packages_from_tree(self, tree: Dict[str, Any]) -> Dict[str, str]:
        """从依赖树中提取包信息"""
        packages = {}
        
        if self.config.package_manager in [PackageManagerType.NPM, PackageManagerType.YARN]:
            # npm/yarn格式
            if 'dependencies' in tree:
                for name, info in tree['dependencies'].items():
                    packages[name] = info.get('version', 'unknown')
        
        elif self.config.package_manager == PackageManagerType.PIP:
            # pip格式
            if 'packages' in tree:
                for name, info in tree['packages'].items():
                    packages[name] = info.get('version', 'unknown')
        
        elif self.config.package_manager == PackageManagerType.MAVEN:
            # Maven格式
            if 'dependencies' in tree:
                for dep in tree['dependencies']:
                    name = f"{dep['groupId']}:{dep['artifactId']}"
                    packages[name] = dep.get('version', 'unknown')
        
        return packages
    
    def _check_outdated_packages(self, dependency_tree: Dict[str, Any]) -> List[Dict[str, Any]]:
        """检查过时包"""
        outdated = []
        
        try:
            if self.config.package_manager == PackageManagerType.NPM:
                result = subprocess.run(
                    ['npm', 'outdated', '--json'],
                    cwd=self.project_path,
                    capture_output=True,
                    text=True,
                    timeout=30
                )
                
                if result.returncode == 0:
                    outdated_data = json.loads(result.stdout)
                    for name, info in outdated_data.items():
                        outdated.append({
                            'name': name,
                            'current': info['current'],
                            'wanted': info['wanted'],
                            'latest': info['latest'],
                            'type': info.get('type', 'dependencies')
                        })
            
            elif self.config.package_manager == PackageManagerType.PIP:
                result = subprocess.run(
                    ['pip', 'list', '--outdated', '--format=json'],
                    cwd=self.project_path,
                    capture_output=True,
                    text=True,
                    timeout=30
                )
                
                if result.returncode == 0:
                    outdated_data = json.loads(result.stdout)
                    for pkg in outdated_data:
                        outdated.append({
                            'name': pkg['name'],
                            'current': pkg['version'],
                            'latest': pkg['latest_version'],
       
