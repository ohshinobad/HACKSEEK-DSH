---
disable-model-invocation: true
name: hs-ai-skills-tools-version-manager-skill
description: "版本管理器技能｜当管理版本时，分析版本号，优化发布流程，解决依赖冲突。验证版本规范，设计发布策略，和最佳实践。"
metadata:
  tags: "版本管理器技能,ai-skills,tools,version-manager,skill,md,当管理版本时,分析版本号,优化发布流程,解决依赖冲突,验证版本规范,设计发布策略,和最佳实践"
  category: "ai-skills"
---

# 版本管理器技能

## 概述

版本管理是软件开发生命周期的重要组成部分，合理的版本策略能够清晰传达变更内容、管理依赖关系、支持向后兼容。不当的版本管理会导致用户困惑、依赖冲突、升级困难。

**核心原则**: 好的版本管理应该语义清晰、向后兼容、自动化程度高、发布流程规范。坏的版本管理会导致版本混乱、依赖地狱、升级风险。

## 何时使用

**始终:**
- 发布新版本时
- 规划破坏性变更时
- 确定发布类型时
- 更新依赖时
- 沟通变更时
- 版本回滚时

**触发短语:**
- "这个版本号正确吗？"
- "下一个版本是什么？"
- "检查semver"
- "验证版本"
- "版本发布策略"
- "依赖版本冲突"

## 版本管理器技能功能

### 版本号管理
- 语义化版本(SemVer)
- 版本号验证
- 版本比较
- 版本范围解析
- 预发布版本
- 构建元数据

### 发布策略
- 自动版本递增
- 变更日志生成
- 发布标签管理
- 版本回滚
- 分支策略
- 发布流程

### 依赖管理
- 版本冲突检测
- 依赖更新策略
- 安全漏洞检查
- 兼容性分析
- 锁定文件管理
- 传递依赖分析

### 自动化流程
- CI/CD集成
- 自动发布
- 版本检查
- 发布验证
- 回滚机制
- 监控告警

## 常见问题

**❌ 版本号不规范**
- 不遵循语义化版本
- 版本号格式错误
- 缺少版本信息
- 预发布版本混乱

**❌ 发布流程混乱**
- 缺少发布计划
- 变更日志缺失
- 发布验证不足
- 回滚机制缺失

**❌ 依赖管理问题**
- 版本冲突频繁
- 依赖更新滞后
- 安全漏洞未修复
- 兼容性问题

**❌ 沟通不足**
- 变更内容不清晰
- 影响范围未说明
- 升级指南缺失
- 用户通知不及时

## 代码示例

### 语义化版本管理

```python
#!/usr/bin/env python3
import re
from typing import Optional, Tuple, List
from dataclasses import dataclass
from enum import Enum

class VersionPart(Enum):
    """版本部分"""
    MAJOR = "major"
    MINOR = "minor"
    PATCH = "patch"
    PRERELEASE = "prerelease"
    BUILD = "build"

@dataclass
class SemanticVersion:
    """语义化版本"""
    major: int
    minor: int
    patch: int
    prerelease: Optional[str] = None
    build: Optional[str] = None
    
    def __str__(self) -> str:
        version = f"{self.major}.{self.minor}.{self.patch}"
        if self.prerelease:
            version += f"-{self.prerelease}"
        if self.build:
            version += f"+{self.build}"
        return version
    
    @classmethod
    def parse(cls, version_string: str) -> 'SemanticVersion':
        """解析版本字符串"""
        # 语义化版本正则表达式
        pattern = r'^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-((?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*)(?:\.(?:0|[1-9]\d*|\d*[a-zA-Z-][0-9a-zA-Z-]*))*))?(?:\+([0-9a-zA-Z-]+(?:\.[0-9a-zA-Z-]+)*))?$'
        
        match = re.match(pattern, version_string)
        if not match:
            raise ValueError(f"无效的语义化版本: {version_string}")
        
        major = int(match.group(1))
        minor = int(match.group(2))
        patch = int(match.group(3))
        prerelease = match.group(4)
        build = match.group(5)
        
        return cls(major, minor, patch, prerelease, build)
    
    def bump(self, part: VersionPart) -> 'SemanticVersion':
        """版本递增"""
        if part == VersionPart.MAJOR:
            return SemanticVersion(self.major + 1, 0, 0)
        elif part == VersionPart.MINOR:
            return SemanticVersion(self.major, self.minor + 1, 0)
        elif part == VersionPart.PATCH:
            return SemanticVersion(self.major, self.minor, self.patch + 1)
        elif part == VersionPart.PRERELEASE:
            # 预发布版本逻辑
            if self.prerelease:
                # 解析预发布版本号
                prerelease_parts = self.prerelease.split('.')
                if prerelease_parts[-1].isdigit():
                    # 数字递增
                    prerelease_parts[-1] = str(int(prerelease_parts[-1]) + 1)
                    new_prerelease = '.'.join(prerelease_parts)
                else:
                    # 添加数字后缀
                    new_prerelease = f"{self.prerelease}.1"
            else:
                # 新的预发布版本
                new_prerelease = "alpha.1"
            
            return SemanticVersion(self.major, self.minor, self.patch, new_prerelease, self.build)
        else:
            raise ValueError(f"不支持的版本部分: {part}")
    
    def is_prerelease(self) -> bool:
        """是否为预发布版本"""
        return self.prerelease is not None
    
    def is_compatible_with(self, other: 'SemanticVersion') -> bool:
        """检查兼容性（^版本范围）"""
        if self.major != other.major:
            return False
        if self.minor > other.minor:
            return False
        if self.minor == other.minor and self.patch > other.patch:
            return False
        return True
    
    def compare(self, other: 'SemanticVersion') -> int:
        """版本比较"""
        # 比较主版本
        if self.major != other.major:
            return 1 if self.major > other.major else -1
        
        # 比较次版本
        if self.minor != other.minor:
            return 1 if self.minor > other.minor else -1
        
        # 比较修订版本
        if self.patch != other.patch:
            return 1 if self.patch > other.patch else -1
        
        # 比较预发布版本
        if self.prerelease is None and other.prerelease is None:
            return 0
        elif self.prerelease is None:
            return 1  # 正式版本 > 预发布版本
        elif other.prerelease is None:
            return -1  # 预发布版本 < 正式版本
        else:
            return self._compare_prerelease(self.prerelease, other.prerelease)
    
    def _compare_prerelease(self, prerelease1: str, prerelease2: str) -> int:
        """比较预发布版本"""
        parts1 = prerelease1.split('.')
        parts2 = prerelease2.split('.')
        
        # 逐个比较
        for p1, p2 in zip(parts1, parts2):
            # 数字比较
            if p1.isdigit() and p2.isdigit():
                n1, n2 = int(p1), int(p2)
                if n1 != n2:
                    return 1 if n1 > n2 else -1
            # 字符串比较
            elif p1.isdigit():
                return -1  # 数字 < 字符串
            elif p2.isdigit():
                return 1   # 字符串 > 数字
            else:
                if p1 != p2:
                    return 1 if p1 > p2 else -1
        
        # 长度比较
        if len(parts1) != len(parts2):
            return 1 if len(parts1) > len(parts2) else -1
        
        return 0

class VersionManager:
    """版本管理器"""
    
    def __init__(self):
        self.current_version: Optional[SemanticVersion] = None
        self.version_history: List[SemanticVersion] = []
    
    def load_version(self, version_string: str) -> None:
        """加载当前版本"""
        self.current_version = SemanticVersion.parse(version_string)
        self.version_history.append(self.current_version)
    
    def bump_version(self, part: VersionPart, prerelease_type: Optional[str] = None) -> SemanticVersion:
        """递增版本"""
        if not self.current_version:
            raise ValueError("未加载当前版本")
        
        new_version = self.current_version.bump(part)
        
        # 处理预发布版本类型
        if part == VersionPart.PRERELEASE and prerelease_type:
            if prerelease_type in ['alpha', 'beta', 'rc']:
                new_version.prerelease = f"{prerelease_type}.1"
            else:
                raise ValueError(f"不支持的预发布类型: {prerelease_type}")
        
        self.current_version = new_version
        self.version_history.append(new_version)
        
        return new_version
    
    def validate_version(self, version_string: str) -> bool:
        """验证版本格式"""
        try:
            SemanticVersion.parse(version_string)
            return True
        except ValueError:
            return False
    
    def get_version_range(self, range_string: str) -> List[SemanticVersion]:
        """解析版本范围"""
        # 支持的版本范围格式
        # ^1.2.3, ~1.2.3, >=1.2.3, <=1.2.3, >1.2.3, <1.2.3
        # 1.2.3 - 1.5.0, 1.2.3 || 1.3.0
        
        versions = []
        
        # 解析不同的范围格式
        if range_string.startswith('^'):
            # 兼容版本范围
            base_version = SemanticVersion.parse(range_string[1:])
            for version in self.version_history:
                if version.is_compatible_with(base_version) and version >= base_version:
                    versions.append(version)
        
        elif range_string.startswith('~'):
            # 波浪版本范围
            base_version = SemanticVersion.parse(range_string[1:])
            for version in self.version_history:
                if (version.major == base_version.major and 
                    version.minor == base_version.minor and 
                    version >= base_version):
                    versions.append(version)
        
        elif range_string.startswith('>='):
            # 大于等于
            min_version = SemanticVersion.parse(range_string[2:])
            versions = [v for v in self.version_history if v >= min_version]
        
        elif range_string.startswith('<='):
            # 小于等于
            max_version = SemanticVersion.parse(range_string[2:])
            versions = [v for v in self.version_history if v <= max_version]
        
        elif range_string.startswith('>'):
            # 大于
            min_version = SemanticVersion.parse(range_string[1:])
            versions = [v for v in self.version_history if v > min_version]
        
        elif range_string.startswith('<'):
            # 小于
            max_version = SemanticVersion.parse(range_string[1:])
            versions = [v for v in self.version_history if v < max_version]
        
        elif ' - ' in range_string:
            # 范围版本
            min_str, max_str = range_string.split(' - ')
            min_version = SemanticVersion.parse(min_str.strip())
            max_version = SemanticVersion.parse(max_str.strip())
            versions = [v for v in self.version_history if min_version <= v <= max_version]
        
        elif ' || ' in range_string:
            # 或条件
            for part in range_string.split(' || '):
                versions.extend(self.get_version_range(part.strip()))
        
        else:
            # 精确版本
            try:
                exact_version = SemanticVersion.parse(range_string)
                if exact_version in self.version_history:
                    versions.append(exact_version)
            except ValueError:
                pass
        
        return sorted(set(versions), key=lambda v: (v.major, v.minor, v.patch))
    
    def suggest_next_version(self, changes: List[str]) -> SemanticVersion:
        """建议下一个版本"""
        if not self.current_version:
            raise ValueError("未加载当前版本")
        
        # 分析变更类型
        has_breaking = any('breaking' in change.lower() or '!' in change for change in changes)
        has_features = any('feat' in change.lower() for change in changes)
        has_fixes = any('fix' in change.lower() for change in changes)
        
        if has_breaking:
            return self.current_version.bump(VersionPart.MAJOR)
        elif has_features:
            return self.current_version.bump(VersionPart.MINOR)
        elif has_fixes:
            return self.current_version.bump(VersionPart.PATCH)
        else:
            return self.current_version.bump(VersionPart.PATCH)

# 使用示例
if __name__ == "__main__":
    manager = VersionManager()
    
    # 加载当前版本
    manager.load_version("1.2.3")
    print(f"当前版本: {manager.current_version}")
    
    # 版本递增
    patch_version = manager.bump_version(VersionPart.PATCH)
    print(f"补丁版本: {patch_version}")
    
    minor_version = manager.bump_version(VersionPart.MINOR)
    print(f"次版本: {minor_version}")
    
    major_version = manager.bump_version(VersionPart.MAJOR)
    print(f"主版本: {major_version}")
    
    # 预发布版本
    alpha_version = manager.bump_version(VersionPart.PRERELEASE, "alpha")
    print(f"Alpha版本: {alpha_version}")
    
    # 版本比较
    v1 = SemanticVersion.parse("1.2.3")
    v2 = SemanticVersion.parse("1.2.4")
    print(f"版本比较: {v1} vs {v2} = {v1.compare(v2)}")
    
    # 版本范围
    versions = manager.get_version_range("^1.2.0")
    print(f"兼容版本: {[str(v) for v in versions]}")
```

### 自动化版本发布

```bash
#!/bin/bash
# version-release.sh - 自动化版本发布脚本

set -e

# 配置
PROJECT_NAME="myapp"
VERSION_FILE="version.txt"
CHANGELOG_FILE="CHANGELOG.md"
GIT_REMOTE="origin"

# 颜色输出
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m'

log_info() {
    echo -e "${GREEN}[INFO]${NC} $1"
}

log_warn() {
    echo -e "${YELLOW}[WARN]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

log_step() {
    echo -e "${BLUE}[STEP]${NC} $1"
}

# 获取当前版本
get_current_version() {
    if [ -f "$VERSION_FILE" ]; then
        cat "$VERSION_FILE"
    else
        log_error "版本文件不存在: $VERSION_FILE"
        exit 1
    fi
}

# 验证版本格式
validate_version() {
    local version=$1
    # 语义化版本正则表达式
    if [[ ! $version =~ ^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*)?(\+[0-9A-Za-z-]+(\.[0-9A-Za-z-]+)*)?$ ]]; then
        log_error "无效的版本格式: $version"
        exit 1
    fi
}

# 递增版本
bump_version() {
    local current_version=$1
    local bump_type=$2
    
    IFS='.' read -ra VERSION_PARTS <<< "$current_version"
    major=${VERSION_PARTS[0]}
    minor=${VERSION_PARTS[1]}
    patch=${VERSION_PARTS[2]}
    
    case $bump_type in
        "major")
            major=$((major + 1))
            minor=0
            patch=0
            ;;
        "minor")
            minor=$((minor + 1))
            patch=0
            ;;
        "patch")
            patch=$((patch + 1))
            ;;
        *)
            log_error "不支持的版本递增类型: $bump_type"
            exit 1
            ;;
    esac
    
    echo "${major}.${minor}.${patch}"
}

# 生成变更日志
generate_changelog() {
    local current_version=$1
    local new_version=$2
    
    log_step "生成变更日志..."
    
    # 获取上一个版本标签
    local previous_tag=$(git describe --tags --abbrev=0 2>/dev/null || echo "")
    
    # 生成变更日志内容
    local changelog_content="# 更新日志\n\n"
    
    if [ -n "$previous_tag" ]; then
        changelog_content+="## [$new_version] - $(date +%Y-%m-%d)\n\n"
        
        # 获取提交信息
        local commits=$(git log --pretty=format:"- %s (%h)" $previous_tag..HEAD)
        
        if [ -n "$commits" ]; then
            # 分类提交
            local features=$(echo "$commits" | grep -i "feat\|feature" || true)
            local fixes=$(echo "$commits" | grep -i "fix\|bug" || true)
            local breaking=$(echo "$commits" | grep -i "breaking\|!" || true)
            local others=$(echo "$commits" | grep -iv "feat\|feature\|fix\|bug\|breaking\|!" || true)
            
            if [ -n "$features" ]; then
                changelog_content+="### 新功能\n\n$features\n\n"
            fi
            
            if [ -n "$fixes" ]; then
                changelog_content+="### 修复\n\n$fixes\n\n"
            fi
            
            if [ -n "$breaking" ]; then
                changelog_content+="### 破坏性变更\n\n$breaking\n\n"
            fi
            
            if [ -n "$others" ]; then
                changelog_content+="### 其他\n\n$others\n\n"
            fi
        fi
    else
        changelog_content+="## [$new_version] - $(date +%Y-%m-%d)\n\n"
        changelog_content+="### 初始发布\n\n"
    fi
    
    # 更新变更日志文件
    if [ -f "$CHANGELOG_FILE" ]; then
        # 保留现有内容，添加新版本
        temp_file=$(mktemp)
        echo -e "$changelog_content" > "$temp_file"
        tail -n +2 "$CHANGELOG_FILE" >> "$temp_file"
        mv "$temp_file" "$CHANGELOG_FILE"
    else
        echo -e "$changelog_content" > "$CHANGELOG_FILE"
    fi
    
    log_info "变更日志已更新: $CHANGELOG_FILE"
}

# 运行测试
run_tests() {
    log_step "运行测试..."
    
    # 根据项目类型运行不同的测试
    if [ -f "package.json" ]; then
        npm test
    elif [ -f "requirements.txt" ] || [ -f "pyproject.toml" ]; then
        python -m pytest
    elif [ -f "pom.xml" ]; then
        mvn test
    elif [ -f "build.gradle" ]; then
        ./gradlew test
    else
        log_warn "未找到测试配置，跳过测试"
    fi
    
    log_info "测试通过"
}

# 构建项目
build_project() {
    log_step "构建项目..."
    
    # 根据项目类型运行不同的构建
    if [ -f "package.json" ]; then
        npm run build
    elif [ -f "requirements.txt" ] || [ -f "pyproject.toml" ]; then
        python -m build
    elif [ -f "pom.xml" ]; then
        mvn package
    elif [ -f "build.gradle" ]; then
        ./gradlew build
    else
        log_warn "未找到构建配置，跳过构建"
    fi
    
    log_info "构建完成"
}

# 创建Git标签
create_tag() {
    local version=$1
    
    log_step "创建Git标签..."
    
    # 创建标签
    git tag -a "v$version" -m "Release version $version"
    
    # 推送标签
    git push $GIT_REMOTE "v$version"
    
    log_info "标签已创建并推送: v$version"
}

# 发布到仓库
publish_to_registry() {
    log_step "发布到仓库..."
    
    # 根据项目类型发布到不同的仓库
    if [ -f "package.json" ]; then
        npm publish
    elif [ -f "pyproject.toml" ]; then
        python -m twine upload dist/*
    elif [ -f "pom.xml" ]; then
        mvn deploy
    else
        log_warn "未找到发布配置，跳过发布"
    fi
    
    log_info "发布完成"
}

# 更新版本文件
update_version_file() {
    local new_version=$1
    
    echo "$new_version" > "$VERSION_FILE"
    log_info "版本文件已更新: $new_version"
}

# 主函数
main() {
    local bump_type=${1:-patch}
    local skip_tests=${2:-false}
    local skip_build=${3:-false}
    local skip_publish=${4:-false}
    
    log_info "开始版本发布流程..."
    
    # 检查工作目录是否干净
    if [ -n "$(git status --porcelain)" ]; then
        log_error "工作目录不干净，请先提交或暂存更改"
        exit 1
    fi
    
    # 获取当前版本
    local current_version=$(get_current_version)
    log_info "当前版本: $current_version"
    
    # 验证当前版本
    validate_version "$current_version"
    
    # 递增版本
    local new_version=$(bump_version "$current_version" "$bump_type")
    log_info "新版本: $new_version"
    
    # 更新版本文件
    update_version_file "$new_version"
    
    # 提交版本文件
    git add "$VERSION_FILE"
    git commit -m "chore: bump version to $new_version"
    
    # 运行测试
    if [ "$skip_tests" != "true" ]; then
        run_tests
    else
        log_warn "跳过测试"
    fi
    
    # 构建项目
    if [ "$skip_build" != "true" ]; then
        build_project
    else
        log_warn "跳过构建"
    fi
    
    # 生成变更日志
    generate_changelog "$current_version" "$new_version"
    
    # 提交变更日志
    git add "$CHANGELOG_FILE"
    git commit -m "docs: update changelog for $new_version"
    
    # 推送更改
    git push $GIT_REMOTE main
    
    # 创建标签
    create_tag "$new_version"
    
    # 发布到仓库
    if [ "$skip_publish" != "true" ]; then
        publish_to_registry
    else
        log_warn "跳过发布"
    fi
    
    log_info "版本发布完成: $new_version"
}

# 显示帮助信息
show_help() {
    echo "用法: $0 [bump_type] [skip_tests] [skip_build] [skip_publish]"
    echo ""
    echo "参数:"
    echo "  bump_type    版本递增类型 (major|minor|patch)，默认: patch"
    echo "  skip_tests   是否跳过测试 (true|false)，默认: false"
    echo "  skip_build   是否跳过构建 (true|false)，默认: false"
    echo "  skip_publish 是否跳过发布 (true|false)，默认: false"
    echo ""
    echo "示例:"
    echo "  $0 patch false false false  # 发布补丁版本"
    echo "  $0 minor true false true   # 发布次版本，跳过测试和发布"
    echo "  $0 major false true false  # 发布主版本，跳过构建"
}

# 脚本入口
if [ "$1" = "--help" ] || [ "$1" = "-h" ]; then
    show_help
    exit 0
fi

main "$@"
```

### 依赖版本管理

```python
#!/usr/bin/env python3
import json
import re
import subprocess
from typing import Dict, List, Optional, Tuple
from dataclasses import dataclass
from pathlib import Path
import requests

@dataclass
class Dependency:
    """依赖信息"""
    name: str
    current_version: str
    latest_version: Optional[str] = None
    vulnerability_count: int = 0
    outdated: bool = False
    security_alert: bool = False

class DependencyManager:
    """依赖管理器"""
    
    def __init__(self, project_path: str = "."):
        self.project_path = Path(project_path)
        self.dependencies: Dict[str, Dependency] = {}
    
    def scan_dependencies(self) -> Dict[str, Dependency]:
        """扫描项目依赖"""
        log_info("扫描项目依赖...")
        
        # 扫描不同类型的依赖文件
        if (self.project_path / "package.json").exists():
            self._scan_npm_dependencies()
        
        if (self.project_path / "requirements.txt").exists():
            self._scan_python_dependencies()
        
        if (self.project_path / "pyproject.toml").exists():
            self._scan_poetry_dependencies()
        
        if (self.project_path / "pom.xml").exists():
            self._scan_maven_dependencies()
        
        if (self.project_path / "build.gradle").exists():
            self._scan_gradle_dependencies()
        
        log_info(f"发现 {len(self.dependencies)} 个依赖")
        return self.dependencies
    
    def _scan_npm_dependencies(self):
        """扫描NPM依赖"""
        package_json_path = self.project_path / "package.json"
        
        with open(package_json_path, 'r') as f:
       
