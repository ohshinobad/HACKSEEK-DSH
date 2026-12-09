---
disable-model-invocation: true
name: hs-ai-skills-tools-dependency-analyzer-reference
description: "依赖分析器参考文档｜# 依赖分析器参考文档"
metadata:
  tags: "依赖分析器参考文档,ai-skills,tools,dependency-analyzer,reference,md"
  category: "ai-skills"
---

# 依赖分析器参考文档

## 依赖分析器概述

### 什么是依赖分析器
依赖分析器是一个专门用于分析项目依赖关系的工具，能够扫描、解析和评估项目中的各种依赖包，包括直接依赖和间接依赖。该工具支持多种编程语言和包管理器，提供安全漏洞扫描、许可证合规检查、版本兼容性分析、依赖质量评估等功能，帮助开发者维护健康、安全、合规的依赖生态系统。

### 主要功能
- **多语言支持**: 支持JavaScript、Python、Java、.NET、Go、Rust等多种编程语言
- **依赖树分析**: 构建完整的依赖关系树，包括直接和间接依赖
- **安全漏洞扫描**: 基于CVE、NVD等数据库检测已知安全漏洞
- **许可证合规检查**: 分析依赖包的许可证，确保符合公司和法律要求
- **版本管理**: 检测过时依赖、版本冲突和兼容性问题
- **质量评估**: 评估依赖包的维护状态、流行度和代码质量
- **报告生成**: 生成详细的分析报告和建议

## 依赖解析引擎

### 通用依赖解析器
```python
# dependency_resolver.py
import json
import xml.etree.ElementTree as ET
import toml
import yaml
from typing import Dict, List, Any, Optional, Set, Tuple
from dataclasses import dataclass, asdict
from enum import Enum
from pathlib import Path
import re
import requests
from urllib.parse import urljoin

class PackageManager(Enum):
    NPM = "npm"
    YARN = "yarn"
    PNPM = "pnpm"
    PIP = "pip"
    POETRY = "poetry"
    MAVEN = "maven"
    GRADLE = "gradle"
    NUGET = "nuget"
    CARGO = "cargo"
    COMPOSER = "composer"
    BUNDLER = "bundler"

class DependencyType(Enum):
    DEPENDENCIES = "dependencies"
    DEV_DEPENDENCIES = "devDependencies"
    PEER_DEPENDENCIES = "peerDependencies"
    OPTIONAL_DEPENDENCIES = "optionalDependencies"
    BUNDLED_DEPENDENCIES = "bundledDependencies"

@dataclass
class Dependency:
    name: str
    version: str
    version_spec: str
    type: DependencyType
    resolved_version: Optional[str] = None
    integrity: Optional[str] = None
    dev: bool = False
    optional: bool = False
    bundled: bool = False
    license: Optional[str] = None
    description: Optional[str] = None
    homepage: Optional[str] = None
    repository: Optional[str] = None
    author: Optional[str] = None
    keywords: List[str] = None
    size: Optional[int] = None
    vulnerabilities: List[Dict[str, Any]] = None

@dataclass
class DependencyTree:
    name: str
    version: str
    dependencies: List['DependencyTree']
    metadata: Dict[str, Any]

class DependencyResolver:
    def __init__(self):
        self.resolvers = {
            PackageManager.NPM: NPMResolver(),
            PackageManager.YARN: YarnResolver(),
            PackageManager.PIP: PipResolver(),
            PackageManager.POETRY: PoetryResolver(),
            PackageManager.MAVEN: MavenResolver(),
            PackageManager.GRADLE: GradleResolver(),
            PackageManager.NUGET: NuGetResolver(),
            PackageManager.CARGO: CargoResolver(),
            PackageManager.COMPOSER: ComposerResolver(),
            PackageManager.BUNDLER: BundlerResolver()
        }
    
    def resolve_dependencies(self, project_path: str, 
                           package_manager: PackageManager) -> DependencyTree:
        """解析项目依赖"""
        resolver = self.resolvers.get(package_manager)
        if not resolver:
            raise ValueError(f"不支持的包管理器: {package_manager}")
        
        return resolver.resolve(project_path)
    
    def get_dependency_info(self, package_name: str, package_manager: PackageManager,
                          version: str = None) -> Optional[Dependency]:
        """获取依赖包信息"""
        resolver = self.resolvers.get(package_manager)
        if not resolver:
            return None
        
        return resolver.get_package_info(package_name, version)
    
    def detect_package_manager(self, project_path: str) -> Optional[PackageManager]:
        """自动检测包管理器"""
        project_dir = Path(project_path)
        
        # 检测Node.js包管理器
        if (project_dir / "package.json").exists():
            if (project_dir / "yarn.lock").exists():
                return PackageManager.YARN
            elif (project_dir / "pnpm-lock.yaml").exists():
                return PackageManager.PNPM
            else:
                return PackageManager.NPM
        
        # 检测Python包管理器
        if (project_dir / "pyproject.toml").exists():
            return PackageManager.POETRY
        elif (project_dir / "Pipfile").exists():
            return PackageManager.PIP
        elif (project_dir / "requirements.txt").exists():
            return PackageManager.PIP
        
        # 检测Java包管理器
        if (project_dir / "pom.xml").exists():
            return PackageManager.MAVEN
        elif (project_dir / "build.gradle").exists():
            return PackageManager.GRADLE
        
        # 检测.NET包管理器
        if (project_dir / "packages.config").exists() or (project_dir / "*.csproj").exists():
            return PackageManager.NUGET
        
        # 检测Rust包管理器
        if (project_dir / "Cargo.toml").exists():
            return PackageManager.CARGO
        
        # 检测PHP包管理器
        if (project_dir / "composer.json").exists():
            return PackageManager.COMPOSER
        
        # 检测Ruby包管理器
        if (project_dir / "Gemfile").exists():
            return PackageManager.BUNDLER
        
        return None

# 基础解析器抽象类
class BaseResolver:
    def resolve(self, project_path: str) -> DependencyTree:
        """解析依赖树"""
        raise NotImplementedError
    
    def get_package_info(self, package_name: str, version: str = None) -> Optional[Dependency]:
        """获取包信息"""
        raise NotImplementedError
    
    def parse_version_spec(self, version_spec: str) -> str:
        """解析版本规范"""
        return version_spec

class NPMResolver(BaseResolver):
    def __init__(self):
        self.registry_url = "https://registry.npmjs.org"
    
    def resolve(self, project_path: str) -> DependencyTree:
        """解析NPM依赖"""
        project_dir = Path(project_path)
        package_json_path = project_dir / "package.json"
        
        if not package_json_path.exists():
            raise FileNotFoundError("package.json文件不存在")
        
        # 读取package.json
        with open(package_json_path, 'r', encoding='utf-8') as f:
            package_data = json.load(f)
        
        # 构建依赖树
        root_name = package_data.get('name', 'root')
        root_version = package_data.get('version', '1.0.0')
        
        dependencies = []
        
        # 解析生产依赖
        deps = package_data.get('dependencies', {})
        for name, version_spec in deps.items():
            dep_info = self.get_package_info(name, version_spec)
            if dep_info:
                dependencies.append(self._build_dependency_tree(dep_info))
        
        # 解析开发依赖
        dev_deps = package_data.get('devDependencies', {})
        for name, version_spec in dev_deps.items():
            dep_info = self.get_package_info(name, version_spec)
            if dep_info:
                dep_info.dev = True
                dependencies.append(self._build_dependency_tree(dep_info))
        
        return DependencyTree(
            name=root_name,
            version=root_version,
            dependencies=dependencies,
            metadata={
                "package_manager": "npm",
                "package_json": package_data
            }
        )
    
    def get_package_info(self, package_name: str, version_spec: str = None) -> Optional[Dependency]:
        """获取NPM包信息"""
        try:
            url = f"{self.registry_url}/{package_name}"
            response = requests.get(url, timeout=10)
            response.raise_for_status()
            
            data = response.json()
            
            # 解析版本
            resolved_version = self._resolve_version(data, version_spec)
            
            # 获取特定版本信息
            version_data = data.get('versions', {}).get(resolved_version, {})
            
            return Dependency(
                name=package_name,
                version=resolved_version,
                version_spec=version_spec or "*",
                type=DependencyType.DEPENDENCIES,
                license=version_data.get('license'),
                description=version_data.get('description'),
                homepage=version_data.get('homepage'),
                repository=self._extract_repository(version_data.get('repository')),
                author=self._extract_author(version_data.get('author')),
                keywords=version_data.get('keywords', []),
                size=data.get('dist', {}).get('unpackedSize')
            )
        
        except Exception as e:
            print(f"获取包信息失败 {package_name}: {e}")
            return None
    
    def _resolve_version(self, package_data: Dict[str, Any], version_spec: str) -> str:
        """解析版本"""
        if not version_spec or version_spec == "*":
            # 获取最新版本
            return package_data.get('dist-tags', {}).get('latest', 'latest')
        
        # 简化版本解析（实际需要更复杂的语义化版本解析）
        versions = list(package_data.get('versions', {}).keys())
        
        # 这里应该实现完整的语义化版本匹配
        # 简化实现：查找匹配的版本
        for version in versions:
            if self._match_version(version, version_spec):
                return version
        
        return versions[-1] if versions else "latest"
    
    def _match_version(self, version: str, spec: str) -> bool:
        """版本匹配"""
        # 简化版本匹配逻辑
        if spec.startswith("^"):
            # 兼容次版本
            major = spec[1:].split('.')[0]
            return version.startswith(major)
        elif spec.startswith("~"):
            # 兼容补丁版本
            major_minor = spec[1:].rsplit('.', 1)[0]
            return version.startswith(major_minor)
        elif spec.startswith(">="):
            # 大于等于
            return version >= spec[2:]
        else:
            # 精确匹配
            return version == spec
    
    def _build_dependency_tree(self, dependency: Dependency) -> DependencyTree:
        """构建依赖树"""
        # 这里应该递归解析子依赖
        # 简化实现，只返回单层
        return DependencyTree(
            name=dependency.name,
            version=dependency.version,
            dependencies=[],
            metadata={"dependency": dependency}
        )
    
    def _extract_repository(self, repo_info: Any) -> Optional[str]:
        """提取仓库信息"""
        if isinstance(repo_info, dict):
            return repo_info.get('url')
        elif isinstance(repo_info, str):
            return repo_info
        return None
    
    def _extract_author(self, author_info: Any) -> Optional[str]:
        """提取作者信息"""
        if isinstance(author_info, dict):
            return author_info.get('name')
        elif isinstance(author_info, str):
            return author_info
        return None

class PipResolver(BaseResolver):
    def __init__(self):
        self.pypi_url = "https://pypi.org/pypi"
    
    def resolve(self, project_path: str) -> DependencyTree:
        """解析Pip依赖"""
        project_dir = Path(project_path)
        
        # 检查requirements.txt
        requirements_txt = project_dir / "requirements.txt"
        if requirements_txt.exists():
            return self._parse_requirements_txt(requirements_txt)
        
        # 检查pyproject.toml
        pyproject_toml = project_dir / "pyproject.toml"
        if pyproject_toml.exists():
            return self._parse_pyproject_toml(pyproject_toml)
        
        # 检查Pipfile
        pipfile = project_dir / "Pipfile"
        if pipfile.exists():
            return self._parse_pipfile(pipfile)
        
        raise FileNotFoundError("未找到Python依赖文件")
    
    def _parse_requirements_txt(self, requirements_file: Path) -> DependencyTree:
        """解析requirements.txt"""
        dependencies = []
        
        with open(requirements_file, 'r', encoding='utf-8') as f:
            for line in f:
                line = line.strip()
                if line and not line.startswith('#'):
                    # 解析包名和版本
                    package_info = self._parse_requirement_line(line)
                    if package_info:
                        dep_info = self.get_package_info(package_info['name'], package_info['version'])
                        if dep_info:
                            dependencies.append(self._build_dependency_tree(dep_info))
        
        return DependencyTree(
            name="root",
            version="1.0.0",
            dependencies=dependencies,
            metadata={"package_manager": "pip", "requirements_file": str(requirements_file)}
        )
    
    def _parse_requirement_line(self, line: str) -> Optional[Dict[str, str]]:
        """解析requirements.txt行"""
        # 简化的解析逻辑
        if '==' in line:
            name, version = line.split('==', 1)
            return {"name": name.strip(), "version": version.strip()}
        elif '>=' in line:
            name, version = line.split('>=', 1)
            return {"name": name.strip(), "version": f">={version.strip()}"}
        elif '<=' in line:
            name, version = line.split('<=', 1)
            return {"name": name.strip(), "version": f"<={version.strip()}"}
        elif '>' in line:
            name, version = line.split('>', 1)
            return {"name": name.strip(), "version": f">{version.strip()}"}
        elif '<' in line:
            name, version = line.split('<', 1)
            return {"name": name.strip(), "version": f"<{version.strip()}"}
        else:
            return {"name": line.strip(), "version": "*"}
    
    def _parse_pyproject_toml(self, pyproject_file: Path) -> DependencyTree:
        """解析pyproject.toml"""
        with open(pyproject_file, 'r', encoding='utf-8') as f:
            data = toml.load(f)
        
        dependencies = []
        
        # 解析project.dependencies
        project_deps = data.get('project', {}).get('dependencies', [])
        for dep_spec in project_deps:
            package_info = self._parse_requirement_line(dep_spec)
            if package_info:
                dep_info = self.get_package_info(package_info['name'], package_info['version'])
                if dep_info:
                    dependencies.append(self._build_dependency_tree(dep_info))
        
        # 解析project.optional-dependencies
        optional_deps = data.get('project', {}).get('optional-dependencies', {})
        for group_name, deps in optional_deps.items():
            for dep_spec in deps:
                package_info = self._parse_requirement_line(dep_spec)
                if package_info:
                    dep_info = self.get_package_info(package_info['name'], package_info['version'])
                    if dep_info:
                        dep_info.optional = True
                        dependencies.append(self._build_dependency_tree(dep_info))
        
        return DependencyTree(
            name=data.get('project', {}).get('name', 'root'),
            version=data.get('project', {}).get('version', '1.0.0'),
            dependencies=dependencies,
            metadata={"package_manager": "poetry", "pyproject_toml": data}
        )
    
    def _parse_pipfile(self, pipfile: Path) -> DependencyTree:
        """解析Pipfile"""
        import toml
        
        with open(pipfile, 'r', encoding='utf-8') as f:
            data = toml.load(f)
        
        dependencies = []
        
        # 解析packages
        packages = data.get('packages', {})
        for name, version_spec in packages.items():
            if isinstance(version_spec, str):
                package_info = {"name": name, "version": version_spec}
            elif isinstance(version_spec, dict):
                package_info = {"name": name, "version": version_spec.get('version', '*')}
            else:
                continue
            
            dep_info = self.get_package_info(package_info['name'], package_info['version'])
            if dep_info:
                dependencies.append(self._build_dependency_tree(dep_info))
        
        # 解析dev-packages
        dev_packages = data.get('dev-packages', {})
        for name, version_spec in dev_packages.items():
            if isinstance(version_spec, str):
                package_info = {"name": name, "version": version_spec}
            elif isinstance(version_spec, dict):
                package_info = {"name": name, "version": version_spec.get('version', '*')}
            else:
                continue
            
            dep_info = self.get_package_info(package_info['name'], package_info['version'])
            if dep_info:
                dep_info.dev = True
                dependencies.append(self._build_dependency_tree(dep_info))
        
        return DependencyTree(
            name=data.get('source', {}).get('url', 'root'),
            version="1.0.0",
            dependencies=dependencies,
            metadata={"package_manager": "pipenv", "pipfile": data}
        )
    
    def get_package_info(self, package_name: str, version_spec: str = None) -> Optional[Dependency]:
        """获取PyPI包信息"""
        try:
            url = f"{self.pypi_url}/{package_name}/json"
            response = requests.get(url, timeout=10)
            response.raise_for_status()
            
            data = response.json()
            
            # 解析版本
            resolved_version = self._resolve_version(data, version_spec)
            
            # 获取特定版本信息
            version_data = data.get('releases', {}).get(resolved_version, [{}])[0]
            latest_info = data.get('info', {})
            
            return Dependency(
                name=package_name,
                version=resolved_version,
                version_spec=version_spec or "*",
                type=DependencyType.DEPENDENCIES,
                license=latest_info.get('license'),
                description=latest_info.get('summary'),
                homepage=latest_info.get('home_page'),
                repository=latest_info.get('project_url'),
                author=latest_info.get('author'),
                keywords=latest_info.get('keywords', []),
                size=version_data.get('size')
            )
        
        except Exception as e:
            print(f"获取包信息失败 {package_name}: {e}")
            return None
    
    def _resolve_version(self, package_data: Dict[str, Any], version_spec: str) -> str:
        """解析版本"""
        if not version_spec or version_spec == "*":
            return package_data.get('info', {}).get('version', 'latest')
        
        # 简化版本解析
        versions = list(package_data.get('releases', {}).keys())
        
        # 实现版本匹配逻辑
        for version in versions:
            if self._match_version(version, version_spec):
                return version
        
        return versions[-1] if versions else "latest"
    
    def _match_version(self, version: str, spec: str) -> bool:
        """版本匹配"""
        # 实现Python版本匹配逻辑
        if spec.startswith(">="):
            return version >= spec[2:]
        elif spec.startswith("<="):
            return version <= spec[2:]
        elif spec.startswith(">"):
            return version > spec[1:]
        elif spec.startswith("<"):
            return version < spec[1:]
        elif spec.startswith("=="):
            return version == spec[2:]
        elif spec.startswith("!="):
            return version != spec[2:]
        else:
            return version == spec
    
    def _build_dependency_tree(self, dependency: Dependency) -> DependencyTree:
        """构建依赖树"""
        return DependencyTree(
            name=dependency.name,
            version=dependency.version,
            dependencies=[],
            metadata={"dependency": dependency}
        )

# 其他解析器实现类似...

# 使用示例
resolver = DependencyResolver()

# 自动检测包管理器
package_manager = resolver.detect_package_manager("./my-project")
print(f"检测到包管理器: {package_manager}")

if package_manager:
    # 解析依赖
    dependency_tree = resolver.resolve_dependencies("./my-project", package_manager)
    
    print(f"项目根: {dependency_tree.name} v{dependency_tree.version}")
    print(f"依赖数量: {len(dependency_tree.dependencies)}")
    
    # 获取特定包信息
    package_info = resolver.get_dependency_info("react", PackageManager.NPM)
    if package_info:
        print(f"React信息: {package_info.description}")
        print(f"许可证: {package_info.license}")
```

## 安全漏洞扫描

### 漏洞扫描引擎
```python
# vulnerability_scanner.py
import requests
import json
from typing import Dict, List, Any, Optional, Set
from dataclasses import dataclass
fro
