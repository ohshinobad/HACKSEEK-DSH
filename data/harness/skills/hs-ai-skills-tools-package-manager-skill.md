---
disable-model-invocation: true
name: hs-ai-skills-tools-package-manager-skill
description: "包管理器技能｜当管理软件包、处理依赖关系、版本控制、包发布或自动化包管理时，提供完整的包管理和依赖解决方案。"
metadata:
  tags: "包管理器技能,ai-skills,tools,package-manager,skill,md,当管理软件包,处理依赖关系,版本控制,包发布或自动化包管理时,提供完整的包管理和依赖解决方案"
  category: "ai-skills"
---

# 包管理器技能

## 概述
包管理器是软件开发中的核心工具，负责自动化安装、配置、升级和移除软件包。它处理依赖关系、版本冲突、安全更新和包发布等复杂任务，是现代软件开发工作流的重要组成部分。

**核心原则**: 依赖管理、版本控制、自动化、安全性、可重现性。

## 何时使用

**始终:**
- 安装项目依赖
- 管理包版本
- 解决依赖冲突
- 发布软件包
- 更新依赖项
- 清理无用包
- 检查安全漏洞
- 创建虚拟环境

**触发短语:**
- "包管理器使用"
- "依赖管理最佳实践"
- "版本控制策略"
- "包发布流程"
- "依赖冲突解决"
- "虚拟环境管理"
- "包安全检查"
- "自动化依赖管理"

## 主流包管理器

### Python生态
- **pip**: Python官方包管理器
- **conda**: 跨平台包和环境管理
- **poetry**: 现代Python依赖管理
- **pipenv**: 虚拟环境和依赖管理

### Node.js生态
- **npm**: Node.js包管理器
- **yarn**: Facebook开发的包管理器
- **pnpm**: 快速、节省磁盘空间的包管理器

### 其他语言
- **Maven**: Java项目管理和构建
- **Gradle**: Groovy-based构建工具
- **Cargo**: Rust包管理器
- **Composer**: PHP依赖管理

## 常见包管理问题

### 依赖冲突
```
问题:
不同包需要同一依赖的不同版本

症状:
- 安装失败
- 版本冲突错误
- 运行时异常
- 构建中断

解决方案:
- 使用依赖解析工具
- 指定兼容版本范围
- 更新到兼容版本
- 使用虚拟环境隔离
- 锁定依赖版本
```

### 版本漂移
```
问题:
依赖版本随时间变化导致不一致

症状:
- 不同环境行为不同
- 生产环境出现问题
- 难以重现bug
- 构建不稳定

解决方案:
- 使用版本锁定文件
- 指定精确版本号
- 定期更新依赖
- 使用CI/CD检查
- 文档化版本策略
```

### 安全漏洞
```
问题:
依赖包存在已知安全漏洞

症状:
- 安全扫描报告
- 潜在攻击风险
- 合规性问题
- 数据泄露风险

解决方案:
- 定期安全扫描
- 及时更新有漏洞的包
- 使用漏洞数据库
- 监控安全公告
- 实施安全策略
```

## 代码实现示例

### 通用包管理器
```python
import os
import json
import subprocess
import re
from typing import Dict, List, Optional, Tuple, Union
from dataclasses import dataclass
from enum import Enum
from pathlib import Path
import hashlib
import requests
from datetime import datetime

class PackageManagerType(Enum):
    PIP = "pip"
    NPM = "npm"
    YARN = "yarn"
    CONDA = "conda"
    POETRY = "poetry"
    MAVEN = "maven"
    GRADLE = "gradle"

class DependencyType(Enum):
    PRODUCTION = "production"
    DEVELOPMENT = "development"
    OPTIONAL = "optional"
    PEER = "peer"

@dataclass
class Package:
    """包信息"""
    name: str
    version: str
    description: str = ""
    homepage: str = ""
    license: str = ""
    dependencies: Dict[str, str] = None
    dev_dependencies: Dict[str, str] = None
    installed_version: Optional[str] = None
    latest_version: Optional[str] = None
    vulnerable: bool = False
    vulnerabilities: List[Dict] = None
    
    def __post_init__(self):
        if self.dependencies is None:
            self.dependencies = {}
        if self.dev_dependencies is None:
            self.dev_dependencies = {}
        if self.vulnerabilities is None:
            self.vulnerabilities = []

@dataclass
class DependencyConflict:
    """依赖冲突"""
    package: str
    required_version: str
    conflicting_version: str
    conflict_type: str
    resolution_suggestions: List[str]

class UniversalPackageManager:
    """通用包管理器"""
    
    def __init__(self, project_path: str = "."):
        self.project_path = Path(project_path)
        self.package_manager_type = self._detect_package_manager()
        self.installed_packages: Dict[str, Package] = {}
        self.dependency_graph: Dict[str, List[str]] = {}
        self.conflicts: List[DependencyConflict] = []
        
    def _detect_package_manager(self) -> PackageManagerType:
        """检测项目使用的包管理器"""
        files = list(self.project_path.iterdir())
        
        # Python包管理器检测
        if any(f.name in ['requirements.txt', 'setup.py', 'pyproject.toml'] for f in files):
            if 'poetry.lock' in [f.name for f in files]:
                return PackageManagerType.POETRY
            elif 'environment.yml' in [f.name for f in files]:
                return PackageManagerType.CONDA
            else:
                return PackageManagerType.PIP
        
        # Node.js包管理器检测
        if any(f.name in ['package.json', 'yarn.lock', 'package-lock.json'] for f in files):
            if 'yarn.lock' in [f.name for f in files]:
                return PackageManagerType.YARN
            else:
                return PackageManagerType.NPM
        
        # Java包管理器检测
        if any(f.name in ['pom.xml', 'build.gradle', 'build.gradle.kts'] for f in files):
            if 'pom.xml' in [f.name for f in files]:
                return PackageManagerType.MAVEN
            else:
                return PackageManagerType.GRADLE
        
        return PackageManagerType.PIP  # 默认
    
    def install_package(self, package_name: str, version: str = "",
                        save_type: DependencyType = DependencyType.PRODUCTION,
                        global_install: bool = False) -> bool:
        """安装包"""
        try:
            if self.package_manager_type == PackageManagerType.PIP:
                return self._pip_install(package_name, version, save_type, global_install)
            elif self.package_manager_type == PackageManagerType.NPM:
                return self._npm_install(package_name, version, save_type, global_install)
            elif self.package_manager_type == PackageManagerType.YARN:
                return self._yarn_install(package_name, version, save_type, global_install)
            elif self.package_manager_type == PackageManagerType.POETRY:
                return self._poetry_install(package_name, version, save_type)
            elif self.package_manager_type == PackageManagerType.CONDA:
                return self._conda_install(package_name, version)
            else:
                print(f"暂不支持 {self.package_manager_type.value} 包管理器")
                return False
        except Exception as e:
            print(f"安装包失败: {str(e)}")
            return False
    
    def _pip_install(self, package_name: str, version: str,
                    save_type: DependencyType, global_install: bool) -> bool:
        """使用pip安装包"""
        # 构建包名和版本
        full_package = f"{package_name}=={version}" if version else package_name
        
        # 构建命令
        cmd = ["pip", "install"]
        
        if global_install:
            cmd.append("--global")
        else:
            # 保存到requirements文件
            if save_type == DependencyType.PRODUCTION:
                cmd.extend(["--requirement", "requirements.txt"])
            elif save_type == DependencyType.DEVELOPMENT:
                cmd.extend(["--requirement", "requirements-dev.txt"])
        
        cmd.append(full_package)
        
        # 执行安装
        result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
        
        if result.returncode == 0:
            # 更新requirements文件
            if not global_install and save_type != DependencyType.OPTIONAL:
                self._update_requirements_txt(package_name, version, save_type)
            return True
        else:
            print(f"pip安装失败: {result.stderr}")
            return False
    
    def _npm_install(self, package_name: str, version: str,
                    save_type: DependencyType, global_install: bool) -> bool:
        """使用npm安装包"""
        cmd = ["npm", "install"]
        
        if global_install:
            cmd.append("--global")
        else:
            if save_type == DependencyType.PRODUCTION:
                cmd.append("--save")
            elif save_type == DependencyType.DEVELOPMENT:
                cmd.append("--save-dev")
            elif save_type == DependencyType.OPTIONAL:
                cmd.append("--save-optional")
        
        full_package = f"{package_name}@{version}" if version else package_name
        cmd.append(full_package)
        
        result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
        
        return result.returncode == 0
    
    def _yarn_install(self, package_name: str, version: str,
                     save_type: DependencyType, global_install: bool) -> bool:
        """使用yarn安装包"""
        cmd = ["yarn", "add"]
        
        if global_install:
            cmd.append("--global")
        else:
            if save_type == DependencyType.DEVELOPMENT:
                cmd.append("--dev")
            elif save_type == DependencyType.OPTIONAL:
                cmd.append("--optional")
            elif save_type == DependencyType.PEER:
                cmd.append("--peer")
        
        full_package = f"{package_name}@{version}" if version else package_name
        cmd.append(full_package)
        
        result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
        
        return result.returncode == 0
    
    def _poetry_install(self, package_name: str, version: str,
                       save_type: DependencyType) -> bool:
        """使用poetry安装包"""
        cmd = ["poetry", "add"]
        
        if save_type == DependencyType.DEVELOPMENT:
            cmd.append("--group=dev")
        
        full_package = f"{package_name}=={version}" if version else package_name
        cmd.append(full_package)
        
        result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
        
        return result.returncode == 0
    
    def _conda_install(self, package_name: str, version: str) -> bool:
        """使用conda安装包"""
        cmd = ["conda", "install", "-y"]
        
        if version:
            full_package = f"{package_name}={version}"
        else:
            full_package = package_name
        
        cmd.append(full_package)
        
        result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
        
        return result.returncode == 0
    
    def uninstall_package(self, package_name: str, global_install: bool = False) -> bool:
        """卸载包"""
        try:
            if self.package_manager_type == PackageManagerType.PIP:
                cmd = ["pip", "uninstall", "-y", package_name]
                if global_install:
                    cmd.append("--global")
            elif self.package_manager_type == PackageManagerType.NPM:
                cmd = ["npm", "uninstall", package_name]
                if global_install:
                    cmd.append("--global")
            elif self.package_manager_type == PackageManagerType.YARN:
                cmd = ["yarn", "remove", package_name]
                if global_install:
                    cmd.append("--global")
            elif self.package_manager_type == PackageManagerType.POETRY:
                cmd = ["poetry", "remove", package_name]
            elif self.package_manager_type == PackageManagerType.CONDA:
                cmd = ["conda", "remove", "-y", package_name]
            else:
                return False
            
            result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
            return result.returncode == 0
        except Exception as e:
            print(f"卸载包失败: {str(e)}")
            return False
    
    def update_package(self, package_name: str = "", check_only: bool = False) -> bool:
        """更新包"""
        try:
            if self.package_manager_type == PackageManagerType.PIP:
                if package_name:
                    cmd = ["pip", "install", "--upgrade", package_name]
                else:
                    cmd = ["pip", "list", "--outdated"] if check_only else ["pip", "install", "--upgrade"]
            elif self.package_manager_type == PackageManagerType.NPM:
                cmd = ["npm", "update"] if not check_only else ["npm", "outdated"]
            elif self.package_manager_type == PackageManagerType.YARN:
                cmd = ["yarn", "upgrade"] if not check_only else ["yarn", "outdated"]
            elif self.package_manager_type == PackageManagerType.POETRY:
                cmd = ["poetry", "update"] if not check_only else ["poetry", "show", "--outdated"]
            elif self.package_manager_type == PackageManagerType.CONDA:
                cmd = ["conda", "update", "--all"] if not check_only else ["conda", "update", "--dry-run", "--all"]
            else:
                return False
            
            result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
            
            if check_only:
                print("过时包列表:")
                print(result.stdout)
            
            return result.returncode == 0
        except Exception as e:
            print(f"更新包失败: {str(e)}")
            return False
    
    def list_installed_packages(self, global_install: bool = False) -> Dict[str, Package]:
        """列出已安装的包"""
        try:
            if self.package_manager_type == PackageManagerType.PIP:
                return self._pip_list(global_install)
            elif self.package_manager_type == PackageManagerType.NPM:
                return self._npm_list(global_install)
            elif self.package_manager_type == PackageManagerType.YARN:
                return self._yarn_list(global_install)
            elif self.package_manager_type == PackageManagerType.POETRY:
                return self._poetry_list()
            elif self.package_manager_type == PackageManagerType.CONDA:
                return self._conda_list()
            else:
                return {}
        except Exception as e:
            print(f"列出包失败: {str(e)}")
            return {}
    
    def _pip_list(self, global_install: bool) -> Dict[str, Package]:
        """使用pip列出包"""
        cmd = ["pip", "list", "--format=json"]
        if global_install:
            cmd.append("--global")
        
        result = subprocess.run(cmd, capture_output=True, text=True)
        
        if result.returncode == 0:
            packages_data = json.loads(result.stdout)
            packages = {}
            
            for pkg_data in packages_data:
                package = Package(
                    name=pkg_data['name'],
                    version=pkg_data['version'],
                    installed_version=pkg_data['version']
                )
                packages[pkg_data['name']] = package
            
            return packages
        
        return {}
    
    def _npm_list(self, global_install: bool) -> Dict[str, Package]:
        """使用npm列出包"""
        cmd = ["npm", "list", "--json", "--depth=0"]
        if global_install:
            cmd.append("--global")
        
        result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
        
        if result.returncode == 0:
            data = json.loads(result.stdout)
            packages = {}
            
            if 'dependencies' in data:
                for name, info in data['dependencies'].items():
                    package = Package(
                        name=name,
                        version=info.get('version', 'unknown'),
                        installed_version=info.get('version', 'unknown')
                    )
                    packages[name] = package
            
            return packages
        
        return {}
    
    def check_vulnerabilities(self) -> List[Dict]:
        """检查安全漏洞"""
        try:
            if self.package_manager_type == PackageManagerType.NPM:
                cmd = ["npm", "audit", "--json"]
            elif self.package_manager_type == PackageManagerType.YARN:
                cmd = ["yarn", "audit", "--json"]
            elif self.package_manager_type == PackageManagerType.POETRY:
                cmd = ["poetry", "audit"]
            else:
                # pip使用safety检查
                cmd = ["safety", "check", "--json"]
            
            result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
            
            if result.returncode == 0:
                if self.package_manager_type in [PackageManagerType.NPM, PackageManagerType.YARN]:
                    data = json.loads(result.stdout)
                    return data.get('vulnerabilities', [])
                else:
                    # safety输出格式不同
                    return []
            else:
                return []
        except Exception as e:
            print(f"检查漏洞失败: {str(e)}")
            return []
    
    def resolve_conflicts(self) -> List[DependencyConflict]:
        """解决依赖冲突"""
        conflicts = []
        
        # 获取依赖图
        self._build_dependency_graph()
        
        # 检测版本冲突
        for package, dependents in self.dependency_graph.items():
            versions = set()
            
            for dependent in dependents:
                # 简化版本检测逻辑
                pkg_info = self.installed_packages.get(dependent)
                if pkg_info and package in pkg_info.dependencies:
                    versions.add(pkg_info.dependencies[package])
            
            if len(versions) > 1:
                conflict = DependencyConflict(
                    package=package,
                    required_version=list(versions)[0],
                    conflicting_version=list(versions)[1],
                    conflict_type="version_conflict",
                    resolution_suggestions=[
                        f"统一{package}版本到最新兼容版本",
                        f"使用包管理器的冲突解决功能",
                        f"考虑升级或降级相关依赖"
                    ]
                )
                conflicts.append(conflict)
        
        self.conflicts = conflicts
        return conflicts
    
    def _build_dependency_graph(self):
        """构建依赖图"""
        self.dependency_graph.clear()
        
        for name, package in self.installed_packages.items():
            for dep_name, dep_version in package.dependencies.items():
                if dep_name not in self.dependency_graph:
                    self.dependency_graph[dep_name] = []
                self.dependency_graph[dep_name].append(name)
    
    def generate_lock_file(self) -> bool:
        """生成锁定文件"""
        try:
            if self.package_manager_type == PackageManagerType.NPM:
                cmd = ["npm", "install", "--package-lock-only"]
            elif self.package_manager_type == PackageManagerType.YARN:
                cmd = ["yarn", "install", "--frozen-lockfile"]
            elif self.package_manager_type == PackageManagerType.POETRY:
                cmd = ["poetry", "lock"]
            elif self.package_manager_type == PackageManagerType.PIP:
                cmd = ["pip", "freeze", "> requirements.txt"]
            else:
                return False
            
            result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
            return result.returncode == 0
        except Exception as e:
            print(f"生成锁定文件失败: {str(e)}")
            return False
    
    def clean_packages(self, dry_run: bool = True) -> List[str]:
        """清理无用包"""
        removed_packages = []
        
        try:
            if self.package_manager_type == PackageManagerType.PIP:
                cmd = ["pip", "autoremove"]
                if dry_run:
                    cmd.append("--dry-run")
            elif self.package_manager_type == PackageManagerType.NPM:
                cmd = ["npm", "prune"]
                if dry_run:
                    cmd.append("--dry-run")
            elif self.package_manager_type == PackageManagerType.YARN:
                cmd = ["yarn", "autoclean"]
                if dry_run:
                    cmd.append("--dry-run")
            else:
                return removed_packages
            
            result = subprocess.run(cmd, capture_output=True, text=True, cwd=self.project_path)
            
            if result.returncode == 0:
                # 解析输出获取移除的包列表
                lines = result.stdout.split('\n')
                for line in lines:
                    if 'would remove' in line.lower() or 'removed' in line.lower():
                        # 简化解析，实际应该更精确
                        removed_packages.append(line.strip())
            
            return removed_packages
        except Exception as e:
            print(f"清理包失败: {str(e)}")
            return removed_packages
    
    def _update_requirements_txt(self, package_name: str, version: str,
                                 save_type: DependencyType):
        """更新requirements.txt文件"""
        if save_type == DependencyType.DEVELOPMENT:
            filename = "requirements-dev.txt"
        else:
            filename = "requirements.txt"
        
        filepath = self.project_path / filename
        
        # 读取现有内容
        existing_lines = []
        if filepath.exists(
