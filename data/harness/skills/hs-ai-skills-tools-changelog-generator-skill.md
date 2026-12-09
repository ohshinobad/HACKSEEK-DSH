---
disable-model-invocation: true
name: hs-ai-skills-tools-changelog-generator-skill
description: "变更日志生成器技能｜当生成变更日志时，创建发布说明，记录变更。从版本控制历史自动生成变更日志。"
metadata:
  tags: "变更日志生成器技能,ai-skills,tools,changelog-generator,skill,md,当生成变更日志时,创建发布说明,记录变更,从版本控制历史自动生成变更日志"
  category: "ai-skills"
---

# 变更日志生成器技能

## 概述

变更是历史。从提交自动记录它们。手动变更日志不完整且与代码不同步。

**核心原则**: 生成的历史是准确的历史。好的变更管理应该自动化、完整、及时、用户友好。坏的变更管理会导致信息丢失、用户困惑、维护困难。

## 何时使用

**始终:**
- 发布前
- 记录变更时
- 发布发布说明时
- 跟踪版本历史时
- 创建用户友好文档时

**触发短语:**
- "生成变更日志"
- "创建发布说明"
- "有什么变更？"
- "记录这些变更"

## 变更日志生成器技能功能

### 自动生成
- Git提交分析
- 提交分类整理
- 版本对比分析
- 变更摘要生成
- 时间线构建
- 贡献者统计

### 格式化输出
- 多种格式支持
- 模板自定义
- 样式配置
- 本地化支持
- Markdown输出
- HTML输出

### 发布管理
- 版本标记管理
- 发布说明生成
- 变更影响分析
- 向后兼容性检查
- 迁移指南生成
- 重要变更突出

### 内容分析
- 提交消息解析
- 变更类型识别
- 影响范围分析
- 破坏性变更检测
- 新功能识别
- 问题修复统计

## 常见变更日志问题

**❌ 信息缺失**
- 提交消息不规范
- 变更描述不完整
- 缺少用户影响说明
- 版本信息不准确

**❌ 格式混乱**
- 时间线不清晰
- 分类不明确
- 样式不一致
- 语言不统一

**❌ 内容错误**
- 遗漏重要变更
- 错误的版本号
- 过时的信息
- 重复的条目

**❌ 维护困难**
- 手动更新耗时
- 格式不统一
- 多语言支持差
- 历史记录丢失

## 代码示例

### 变更日志生成器

```python
#!/usr/bin/env python3
import re
import json
import subprocess
from pathlib import Path
from typing import Dict, List, Optional, Tuple, Set
from dataclasses import dataclass
from datetime import datetime
from enum import Enum

class ChangeType(Enum):
    """变更类型"""
    ADDED = "added"
    CHANGED = "changed"
    DEPRECATED = "deprecated"
    REMOVED = "removed"
    FIXED = "fixed"
    SECURITY = "security"

@dataclass
class CommitInfo:
    """提交信息"""
    hash: str
    message: str
    author: str
    date: datetime
    files: List[str]
    change_type: Optional[ChangeType] = None

@dataclass
class VersionInfo:
    """版本信息"""
    version: str
    date: datetime
    commits: List[CommitInfo]
    tag_hash: str

@dataclass
class ChangelogEntry:
    """变更日志条目"""
    change_type: ChangeType
    description: str
    scope: Optional[str] = None
    breaking: bool = False
    issues: List[str] = None

class ChangelogGenerator:
    """变更日志生成器"""
    
    def __init__(self, repo_path: str = "."):
        self.repo_path = Path(repo_path)
        self.commits: List[CommitInfo] = []
        self.versions: List[VersionInfo] = []
        self.config = self._load_config()
        
        # 提交消息模式
        self.commit_patterns = {
            ChangeType.ADDED: [
                r'^(?:feat|add|new)(?:\(.+\))?\s*:\s*(.+)',
                r'^add(?:ed)?\s+(.+)',
                r'^new\s+(.+)'
            ],
            ChangeType.CHANGED: [
                r'^(?:change|update|modify)(?:\(.+\))?\s*:\s*(.+)',
                r'^update(?:d)?\s+(.+)',
                r'^modify\s+(.+)'
            ],
            ChangeType.DEPRECATED: [
                r'^(?:deprecate|deprecation)(?:\(.+\))?\s*:\s*(.+)',
                r'^deprecate(?:d)?\s+(.+)'
            ],
            ChangeType.REMOVED: [
                r'^(?:remove|delete|del)(?:\(.+\))?\s*:\s*(.+)',
                r'^remove(?:d)?\s+(.+)',
                r'^delete(?:d)?\s+(.+)'
            ],
            ChangeType.FIXED: [
                r'^(?:fix|bugfix)(?:\(.+\))?\s*:\s*(.+)',
                r'^fix(?:ed)?\s+(.+)',
                r'^bugfix\s+(.+)',
                r'^hotfix\s+(.+)'
            ],
            ChangeType.SECURITY: [
                r'^(?:security|sec)(?:\(.+\))?\s*:\s*(.+)',
                r'^security\s+(.+)',
                r'^fix\s+security\s+(.+)'
            ]
        }
    
    def _load_config(self) -> Dict:
        """加载配置"""
        config_file = self.repo_path / "changelog-config.json"
        
        if config_file.exists():
            try:
                with open(config_file, 'r', encoding='utf-8') as f:
                    return json.load(f)
            except:
                pass
        
        # 默认配置
        return {
            "commit_types": {
                "added": "新增",
                "changed": "变更", 
                "deprecated": "废弃",
                "removed": "移除",
                "fixed": "修复",
                "security": "安全"
            },
            "scopes": {
                "api": "API",
                "ui": "用户界面",
                "docs": "文档",
                "test": "测试",
                "build": "构建",
                "deps": "依赖"
            },
            "ignore_patterns": [
                r'^Merge.*',
                r'^Revert.*',
                r'^chore.*',
                r'^style.*',
                r'^refactor.*',
                r'^test.*',
                r'^ci.*',
                r'^docs.*'
            ]
        }
    
    def generate_changelog(self, from_version: Optional[str] = None, 
                          to_version: Optional[str] = None,
                          output_format: str = "markdown") -> str:
        """生成变更日志"""
        # 获取提交历史
        self._fetch_commits(from_version, to_version)
        
        # 分析提交
        self._analyze_commits()
        
        # 获取版本信息
        self._fetch_versions()
        
        # 生成变更日志
        if output_format == "markdown":
            return self._generate_markdown()
        elif output_format == "html":
            return self._generate_html()
        elif output_format == "json":
            return self._generate_json()
        else:
            raise ValueError(f"不支持的格式: {output_format}")
    
    def _fetch_commits(self, from_version: Optional[str], to_version: Optional[str]):
        """获取提交历史"""
        try:
            # 构建git log命令
            cmd = ["git", "log", "--pretty=format:%H|%s|%an|%ai", "--date=iso"]
            
            if from_version and to_version:
                cmd.extend([f"{from_version}..{to_version}"])
            elif from_version:
                cmd.extend([f"{from_version}..HEAD"])
            elif to_version:
                cmd.extend([f"HEAD..{to_version}"])
            
            # 执行命令
            result = subprocess.run(cmd, cwd=self.repo_path, 
                                  capture_output=True, text=True, check=True)
            
            # 解析提交
            self.commits = []
            for line in result.stdout.strip().split('\n'):
                if line:
                    parts = line.split('|')
                    if len(parts) >= 4:
                        commit_hash = parts[0]
                        message = '|'.join(parts[1:-2])
                        author = parts[-2]
                        date_str = parts[-1]
                        
                        try:
                            date = datetime.fromisoformat(date_str.replace(' ', 'T'))
                            
                            # 获取修改的文件
                            files = self._get_commit_files(commit_hash)
                            
                            commit = CommitInfo(
                                hash=commit_hash,
                                message=message,
                                author=author,
                                date=date,
                                files=files
                            )
                            self.commits.append(commit)
                        except ValueError:
                            continue
        
        except subprocess.CalledProcessError as e:
            raise RuntimeError(f"获取提交历史失败: {e}")
    
    def _get_commit_files(self, commit_hash: str) -> List[str]:
        """获取提交修改的文件"""
        try:
            cmd = ["git", "show", "--name-only", "--format=", commit_hash]
            result = subprocess.run(cmd, cwd=self.repo_path,
                                  capture_output=True, text=True, check=True)
            
            files = [f.strip() for f in result.stdout.strip().split('\n') if f.strip()]
            return files
        except subprocess.CalledProcessError:
            return []
    
    def _analyze_commits(self):
        """分析提交"""
        for commit in self.commits:
            # 跳过忽略的提交
            if self._should_ignore_commit(commit.message):
                continue
            
            # 识别变更类型
            commit.change_type = self._identify_change_type(commit.message)
    
    def _should_ignore_commit(self, message: str) -> bool:
        """判断是否应该忽略提交"""
        for pattern in self.config.get("ignore_patterns", []):
            if re.match(pattern, message, re.IGNORECASE):
                return True
        return False
    
    def _identify_change_type(self, message: str) -> Optional[ChangeType]:
        """识别变更类型"""
        for change_type, patterns in self.commit_patterns.items():
            for pattern in patterns:
                match = re.match(pattern, message, re.IGNORECASE)
                if match:
                    return change_type
        return None
    
    def _fetch_versions(self):
        """获取版本信息"""
        try:
            # 获取所有标签
            cmd = ["git", "tag", "--sort=-version:refname"]
            result = subprocess.run(cmd, cwd=self.repo_path,
                                  capture_output=True, text=True, check=True)
            
            tags = result.stdout.strip().split('\n') if result.stdout.strip() else []
            
            # 为每个标签创建版本信息
            self.versions = []
            for tag in tags:
                if tag:
                    try:
                        # 获取标签信息
                        tag_info = self._get_tag_info(tag)
                        if tag_info:
                            self.versions.append(tag_info)
                    except:
                        continue
        
        except subprocess.CalledProcessError:
            # 如果没有标签，创建一个默认版本
            if self.commits:
                latest_date = max(commit.date for commit in self.commits)
                version = VersionInfo(
                    version="HEAD",
                    date=latest_date,
                    commits=self.commits,
                    tag_hash=""
                )
                self.versions.append(version)
    
    def _get_tag_info(self, tag: str) -> Optional[VersionInfo]:
        """获取标签信息"""
        try:
            # 获取标签提交哈希
            cmd = ["git", "rev-list", "-n", "1", tag]
            result = subprocess.run(cmd, cwd=self.repo_path,
                                  capture_output=True, text=True, check=True)
            tag_hash = result.stdout.strip()
            
            # 获取标签日期
            cmd = ["git", "log", "-1", "--format=%ai", tag]
            result = subprocess.run(cmd, cwd=self.repo_path,
                                  capture_output=True, text=True, check=True)
            date_str = result.stdout.strip()
            date = datetime.fromisoformat(date_str.replace(' ', 'T'))
            
            # 获取该标签到下一个标签之间的提交
            commits = self._get_commits_between_tags(tag)
            
            return VersionInfo(
                version=tag,
                date=date,
                commits=commits,
                tag_hash=tag_hash
            )
        
        except subprocess.CalledProcessError:
            return None
    
    def _get_commits_between_tags(self, tag: str) -> List[CommitInfo]:
        """获取标签之间的提交"""
        try:
            # 获取从标签到HEAD的提交
            cmd = ["git", "log", f"{tag}..HEAD", "--pretty=format:%H"]
            result = subprocess.run(cmd, cwd=self.repo_path,
                                  capture_output=True, text=True, check=True)
            
            commit_hashes = result.stdout.strip().split('\n') if result.stdout.strip() else []
            
            # 过滤出这些提交
            commits = []
            for commit in self.commits:
                if commit.hash in commit_hashes:
                    commits.append(commit)
            
            return commits
        except subprocess.CalledProcessError:
            return []
    
    def _generate_markdown(self) -> str:
        """生成Markdown格式变更日志"""
        lines = []
        
        # 标题
        lines.append("# 变更日志")
        lines.append("")
        
        # 按版本分组
        for version in self.versions:
            if not version.commits:
                continue
            
            # 版本标题
            lines.append(f"## [{version.version}] - {version.date.strftime('%Y-%m-%d')}")
            lines.append("")
            
            # 按变更类型分组
            changes_by_type = {}
            for commit in version.commits:
                if commit.change_type:
                    change_type = commit.change_type
                    if change_type not in changes_by_type:
                        changes_by_type[change_type] = []
                    changes_by_type[change_type].append(commit)
            
            # 输出各类型的变更
            for change_type in ChangeType:
                if change_type in changes_by_type:
                    commits = changes_by_type[change_type]
                    if commits:
                        # 类型标题
                        type_name = self.config["commit_types"].get(change_type.value, change_type.value)
                        lines.append(f"### {type_name}")
                        lines.append("")
                        
                        # 变更列表
                        for commit in commits:
                            description = self._extract_description(commit.message)
                            lines.append(f"- {description}")
                        
                        lines.append("")
        
        return "\n".join(lines)
    
    def _generate_html(self) -> str:
        """生成HTML格式变更日志"""
        lines = []
        
        # HTML头部
        lines.append("<!DOCTYPE html>")
        lines.append("<html>")
        lines.append("<head>")
        lines.append("<meta charset='utf-8'>")
        lines.append("<title>变更日志</title>")
        lines.append("<style>")
        lines.append("body { font-family: Arial, sans-serif; margin: 40px; }")
        lines.append("h1 { color: #333; }")
        lines.append("h2 { color: #666; border-bottom: 2px solid #eee; }")
        lines.append("h3 { color: #999; }")
        lines.append("ul { margin: 10px 0; }")
        lines.append("li { margin: 5px 0; }")
        lines.append("</style>")
        lines.append("</head>")
        lines.append("<body>")
        
        # 标题
        lines.append("<h1>变更日志</h1>")
        
        # 按版本分组
        for version in self.versions:
            if not version.commits:
                continue
            
            # 版本标题
            lines.append(f"<h2>[{version.version}] - {version.date.strftime('%Y-%m-%d')}</h2>")
            
            # 按变更类型分组
            changes_by_type = {}
            for commit in version.commits:
                if commit.change_type:
                    change_type = commit.change_type
                    if change_type not in changes_by_type:
                        changes_by_type[change_type] = []
                    changes_by_type[change_type].append(commit)
            
            # 输出各类型的变更
            for change_type in ChangeType:
                if change_type in changes_by_type:
                    commits = changes_by_type[change_type]
                    if commits:
                        # 类型标题
                        type_name = self.config["commit_types"].get(change_type.value, change_type.value)
                        lines.append(f"<h3>{type_name}</h3>")
                        lines.append("<ul>")
                        
                        # 变更列表
                        for commit in commits:
                            description = self._extract_description(commit.message)
                            lines.append(f"<li>{description}</li>")
                        
                        lines.append("</ul>")
        
        # HTML尾部
        lines.append("</body>")
        lines.append("</html>")
        
        return "\n".join(lines)
    
    def _generate_json(self) -> str:
        """生成JSON格式变更日志"""
        data = {
            "title": "变更日志",
            "generated_at": datetime.now().isoformat(),
            "versions": []
        }
        
        for version in self.versions:
            if not version.commits:
                continue
            
            version_data = {
                "version": version.version,
                "date": version.date.isoformat(),
                "changes": []
            }
            
            # 按变更类型分组
            changes_by_type = {}
            for commit in version.commits:
                if commit.change_type:
                    change_type = commit.change_type
                    if change_type not in changes_by_type:
                        changes_by_type[change_type] = []
                    changes_by_type[change_type].append(commit)
            
            # 添加各类型的变更
            for change_type in ChangeType:
                if change_type in changes_by_type:
                    commits = changes_by_type[change_type]
                    for commit in commits:
                        description = self._extract_description(commit.message)
                        version_data["changes"].append({
                            "type": change_type.value,
                            "description": description,
                            "commit": commit.hash,
                            "author": commit.author,
                            "date": commit.date.isoformat()
                        })
            
            data["versions"].append(version_data)
        
        return json.dumps(data, indent=2, ensure_ascii=False)
    
    def _extract_description(self, message: str) -> str:
        """提取变更描述"""
        # 尝试从各种提交格式中提取描述
        patterns = [
            r'^(?:feat|fix|docs|style|refactor|test|chore|perf|ci|build|revert)(?:\(.+\))?\s*:\s*(.+)',
            r'^(?:add|change|update|modify|remove|delete|deprecate|fix|security)(?:\(.+\))?\s*:\s*(.+)',
            r'^(?:added|changed|updated|modified|removed|deleted|deprecated|fixed|security)\s+(.+)'
        ]
        
        for pattern in patterns:
            match = re.match(pattern, message, re.IGNORECASE)
            if match:
                return match.group(1).strip()
        
        # 如果没有匹配，返回原消息
        return message.strip()
    
    def generate_release_notes(self, version: str) -> str:
        """生成发布说明"""
        # 查找指定版本
        target_version = None
        for v in self.versions:
            if v.version == version:
                target_version = v
                break
        
        if not target_version:
            raise ValueError(f"版本 {version} 不存在")
        
        lines = []
        lines.append(f"# {version} 发布说明")
        lines.append("")
        lines.append(f"发布日期: {target_version.date.strftime('%Y-%m-%d')}")
        lines.append("")
        
        # 统计信息
        total_commits = len(target_version.commits)
        lines.append(f"## 统计")
        lines.append(f"- 总提交数: {total_commits}")
        
        # 贡献者
        contributors = set(commit.author for commit in target_version.commits)
        lines.append(f"- 贡献者: {', '.join(contributors)}")
        lines.append("")
        
        # 主要变更
        lines.append("## 主要变更")
        lines.append("")
        
        # 按类型分组
        changes_by_type = {}
        for commit in target_version.commits:
            if commit.change_type:
                change_type = commit.change_type
                if change_type not in changes_by_type:
                    changes_by_type[change_type] = []
                changes_by_type[change_type].append(commit)
        
        # 输出变更
        for change_type in [ChangeType.ADDED, ChangeType.CHANGED, ChangeType.FIXED]:
            if change_type in changes_by_type:
                commits = changes_by_type[change_type]
                if commits:
                    type_name = self.config["commit_types"].get(change_type.value, change_type.value)
                    lines.append(f"### {type_name}")
                    lines.append("")
                    
                    for commit in commits:
                        description = self._extract_description(commit.message)
                        lines.append(f"- {description}")
                    
                    lines.append("")
        
        # 破坏性变更
        breaking_changes = []
        for commit in target_version.commits:
            if "BREAKING" in
