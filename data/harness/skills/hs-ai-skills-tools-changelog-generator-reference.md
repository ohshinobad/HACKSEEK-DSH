---
disable-model-invocation: true
name: hs-ai-skills-tools-changelog-generator-reference
description: "变更日志生成器参考文档｜# 变更日志生成器参考文档"
metadata:
  tags: "变更日志生成器参考文档,ai-skills,tools,changelog-generator,reference,md"
  category: "ai-skills"
---

# 变更日志生成器参考文档

## 变更日志生成器概述

### 什么是变更日志生成器
变更日志生成器是一个自动化工具，用于从版本控制系统（如Git）的提交历史中提取、分类和格式化变更信息，生成结构化的变更日志文档。该工具支持多种提交格式规范（如Conventional Commits），提供灵活的模板系统和自定义分类规则，帮助项目维护者快速生成专业、一致的变更日志。

### 主要功能
- **Git集成**: 自动从Git仓库提取提交信息、标签和分支信息
- **提交解析**: 支持Conventional Commits等多种提交格式规范
- **智能分类**: 根据提交类型自动分类变更（新功能、修复、文档等）
- **模板系统**: 支持Markdown、HTML、JSON等多种输出格式
- **版本管理**: 支持语义化版本管理和版本范围过滤
- **自定义规则**: 灵活的过滤、排序和分组规则
- **多语言支持**: 支持国际化和本地化配置
- **自动化发布**: 支持自动发布到GitHub Release等平台

## Git集成

### Git仓库分析器
```python
# git_analyzer.py
import git
import re
from typing import Dict, List, Any, Optional, Tuple
from dataclasses import dataclass
from datetime import datetime
from enum import Enum

class CommitType(Enum):
    FEAT = "feat"
    FIX = "fix"
    DOCS = "docs"
    STYLE = "style"
    REFACTOR = "refactor"
    TEST = "test"
    CHORE = "chore"
    PERF = "perf"
    CI = "ci"
    BUILD = "build"
    SECURITY = "security"

@dataclass
class CommitInfo:
    hash: str
    short_hash: str
    message: str
    body: str
    author_name: str
    author_email: str
    author_date: datetime
    commit_date: datetime
    type: Optional[CommitType]
    scope: Optional[str]
    breaking: bool
    issues: List[str]

@dataclass
class TagInfo:
    name: str
    commit_hash: str
    date: datetime
    message: str

class GitAnalyzer:
    def __init__(self, repo_path: str = "."):
        self.repo_path = repo_path
        self.repo = None
        self.conventional_pattern = re.compile(
            r'^(?P<type>\w+)(\((?P<scope>.+)\))?(?P<breaking>!)?:\s*(?P<description>.+)$'
        )
        self.issue_pattern = re.compile(r'(?i)(?:fix|fixes|fixed|close|closes|closed|resolve|resolves|resolved)\s+(?:#|issue\s+)(\d+)')
    
    def open_repository(self) -> bool:
        """打开Git仓库"""
        try:
            self.repo = git.Repo(self.repo_path)
            return True
        except Exception as e:
            print(f"打开Git仓库失败: {e}")
            return False
    
    def get_commits_between_tags(self, from_tag: str = None, to_tag: str = None) -> List[CommitInfo]:
        """获取两个标签之间的提交"""
        try:
            if from_tag and to_tag:
                # 获取两个标签之间的提交
                from_commit = self.repo.tags[from_tag].commit
                to_commit = self.repo.tags[to_tag].commit
                commits = list(self.repo.iter_commits(f"{from_commit}..{to_commit}"))
            elif from_tag:
                # 从指定标签到最新提交
                from_commit = self.repo.tags[from_tag].commit
                commits = list(self.repo.iter_commits(f"{from_commit}..HEAD"))
            elif to_tag:
                # 从开始到指定标签
                to_commit = self.repo.tags[to_tag].commit
                commits = list(self.repo.iter_commits(to_commit))
            else:
                # 所有提交
                commits = list(self.repo.iter_commits())
            
            return [self._parse_commit(commit) for commit in commits]
        
        except Exception as e:
            print(f"获取提交失败: {e}")
            return []
    
    def get_commits_since_date(self, since_date: datetime) -> List[CommitInfo]:
        """获取指定日期之后的提交"""
        try:
            commits = list(self.repo.iter_commits(since=since_date))
            return [self._parse_commit(commit) for commit in commits]
        
        except Exception as e:
            print(f"获取提交失败: {e}")
            return []
    
    def get_all_tags(self) -> List[TagInfo]:
        """获取所有标签"""
        try:
            tags = []
            for tag in self.repo.tags:
                tag_info = TagInfo(
                    name=tag.name,
                    commit_hash=tag.commit.hexsha,
                    date=datetime.fromtimestamp(tag.commit.committed_date),
                    message=tag.tag.message if tag.tag else tag.name
                )
                tags.append(tag_info)
            
            # 按日期排序
            tags.sort(key=lambda x: x.date, reverse=True)
            return tags
        
        except Exception as e:
            print(f"获取标签失败: {e}")
            return []
    
    def get_latest_tag(self) -> Optional[TagInfo]:
        """获取最新标签"""
        tags = self.get_all_tags()
        return tags[0] if tags else None
    
    def _parse_commit(self, commit) -> CommitInfo:
        """解析提交信息"""
        # 基本信息
        commit_info = CommitInfo(
            hash=commit.hexsha,
            short_hash=commit.hexsha[:7],
            message=commit.message.strip(),
            body=commit.message.strip(),
            author_name=commit.author.name,
            author_email=commit.author.email,
            author_date=datetime.fromtimestamp(commit.authored_date),
            commit_date=datetime.fromtimestamp(commit.committed_date),
            type=None,
            scope=None,
            breaking=False,
            issues=[]
        )
        
        # 解析Conventional Commits格式
        self._parse_conventional_commit(commit_info)
        
        # 提取问题引用
        self._extract_issues(commit_info)
        
        return commit_info
    
    def _parse_conventional_commit(self, commit_info: CommitInfo):
        """解析Conventional Commits格式"""
        lines = commit_info.message.split('\n')
        first_line = lines[0] if lines else ""
        
        match = self.conventional_pattern.match(first_line)
        if match:
            groups = match.groupdict()
            
            # 提交类型
            type_str = groups.get('type', '').lower()
            try:
                commit_info.type = CommitType(type_str)
            except ValueError:
                # 自定义类型
                commit_info.type = type_str
            
            # 提交范围
            commit_info.scope = groups.get('scope')
            
            # 破坏性变更
            commit_info.breaking = bool(groups.get('breaking'))
        
        # 检查body中的破坏性变更
        if not commit_info.breaking and commit_info.body:
            breaking_pattern = re.compile(r'^BREAKING CHANGE:\s*(.+)$', re.MULTILINE)
            if breaking_pattern.search(commit_info.body):
                commit_info.breaking = True
    
    def _extract_issues(self, commit_info: CommitInfo):
        """提取问题引用"""
        issues = self.issue_pattern.findall(commit_info.message)
        commit_info.issues = list(set(issues))  # 去重
    
    def get_file_changes(self, commit_hash: str) -> Dict[str, Any]:
        """获取文件变更信息"""
        try:
            commit = self.repo.commit(commit_hash)
            
            changes = {
                'added': [],
                'modified': [],
                'deleted': [],
                'renamed': []
            }
            
            for item in commit.diff(commit.parents[0] if commit.parents else None):
                if item.new_file:
                    changes['added'].append(item.a_path)
                elif item.deleted_file:
                    changes['deleted'].append(item.a_path)
                elif item.renamed_file:
                    changes['renamed'].append((item.a_path, item.b_path))
                else:
                    changes['modified'].append(item.a_path)
            
            return changes
        
        except Exception as e:
            print(f"获取文件变更失败: {e}")
            return {}
    
    def get_contributors(self, since_date: datetime = None) -> List[Dict[str, Any]]:
        """获取贡献者信息"""
        try:
            commits = list(self.repo.iter_commits(since=since_date) if since_date else self.repo.iter_commits())
            
            contributors = {}
            for commit in commits:
                author = commit.author
                if author.name not in contributors:
                    contributors[author.name] = {
                        'name': author.name,
                        'email': author.email,
                        'commits': 0,
                        'first_commit': datetime.fromtimestamp(commit.authored_date),
                        'last_commit': datetime.fromtimestamp(commit.authored_date)
                    }
                
                contributors[author.name]['commits'] += 1
                
                commit_date = datetime.fromtimestamp(commit.authored_date)
                if commit_date < contributors[author.name]['first_commit']:
                    contributors[author.name]['first_commit'] = commit_date
                if commit_date > contributors[author.name]['last_commit']:
                    contributors[author.name]['last_commit'] = commit_date
            
            return list(contributors.values())
        
        except Exception as e:
            print(f"获取贡献者失败: {e}")
            return []

# 使用示例
analyzer = GitAnalyzer("/path/to/your/repo")

if analyzer.open_repository():
    # 获取最新标签
    latest_tag = analyzer.get_latest_tag()
    print(f"最新标签: {latest_tag.name if latest_tag else 'None'}")
    
    # 获取两个标签之间的提交
    commits = analyzer.get_commits_between_tags("v1.0.0", "v1.1.0")
    print(f"找到 {len(commits)} 个提交")
    
    # 显示前几个提交
    for i, commit in enumerate(commits[:5]):
        print(f"\n提交 {i+1}:")
        print(f"  哈希: {commit.short_hash}")
        print(f"  类型: {commit.type}")
        print(f"  范围: {commit.scope}")
        print(f"  描述: {commit.message}")
        print(f"  作者: {commit.author_name}")
        print(f"  日期: {commit.commit_date}")
        print(f"  破坏性: {commit.breaking}")
        print(f"  问题: {commit.issues}")
    
    # 获取贡献者
    contributors = analyzer.get_contributors()
    print(f"\n贡献者数量: {len(contributors)}")
```

## 提交解析

### Conventional Commits解析器
```python
# commit_parser.py
import re
from typing import Dict, List, Any, Optional, Tuple
from dataclasses import dataclass
from enum import Enum

class ConventionalType(Enum):
    FEAT = "feat"
    FIX = "fix"
    DOCS = "docs"
    STYLE = "style"
    REFACTOR = "refactor"
    PERF = "perf"
    TEST = "test"
    BUILD = "build"
    CI = "ci"
    CHORE = "chore"
    REVERT = "revert"

@dataclass
class ParsedCommit:
    type: str
    scope: Optional[str]
    breaking: bool
    description: str
    body: str
    footer: Dict[str, str]
    issues: List[str]
    raw_message: str

class ConventionalCommitsParser:
    def __init__(self):
        # 主模式匹配
        self.header_pattern = re.compile(
            r'^(?P<type>\w+)(?:\((?P<scope>[^)]+)\))?(?P<breaking>!)?:\s*(?P<description>[^\n]+)'
        )
        
        # 破坏性变更模式
        self.breaking_pattern = re.compile(
            r'^BREAKING[ -]CHANGE:\s*(?P<description>.+)$',
            re.MULTILINE
        )
        
        # 页脚模式
        self.footer_pattern = re.compile(
            r'^(?P<token>[A-Z][A-Za-z-]+)(?:\s+#(?P<value>\d+))?\s*:\s*(?P<description>.+)$',
            re.MULTILINE
        )
        
        # 问题引用模式
        self.issue_pattern = re.compile(
            r'(?i)(?:clos(?:e|es|ed)|fix(?:es|ed)?|resolv(?:e|es|ed))\s+(?:#|issue\s+)(?P<issue>\d+)'
        )
        
        # 类型映射
        self.type_mapping = {
            'feature': ConventionalType.FEAT,
            'feat': ConventionalType.FEAT,
            'fix': ConventionalType.FIX,
            'docs': ConventionalType.DOCS,
            'doc': ConventionalType.DOCS,
            'style': ConventionalType.STYLE,
            'refactor': ConventionalType.REFACTOR,
            'perf': ConventionalType.PERF,
            'test': ConventionalType.TEST,
            'tests': ConventionalType.TEST,
            'build': ConventionalType.BUILD,
            'ci': ConventionalType.CI,
            'chore': ConventionalType.CHORE,
            'revert': ConventionalType.REVERT
        }
    
    def parse(self, message: str) -> ParsedCommit:
        """解析Conventional Commits格式的提交信息"""
        lines = message.strip().split('\n')
        
        # 解析头部
        header_line = lines[0] if lines else ""
        header_match = self.header_pattern.match(header_line)
        
        if not header_match:
            # 非Conventional Commits格式
            return ParsedCommit(
                type="other",
                scope=None,
                breaking=False,
                description=header_line,
                body="\n".join(lines[1:]) if len(lines) > 1 else "",
                footer={},
                issues=[],
                raw_message=message
            )
        
        groups = header_match.groupdict()
        
        # 提取类型
        raw_type = groups.get('type', '').lower()
        type_value = self.type_mapping.get(raw_type, raw_type)
        
        # 提取范围
        scope = groups.get('scope')
        
        # 提取破坏性变更标记
        breaking = bool(groups.get('breaking'))
        
        # 提取描述
        description = groups.get('description', '')
        
        # 解析主体和页脚
        body_text = "\n".join(lines[1:]) if len(lines) > 1 else ""
        body, footer = self._parse_body_and_footer(body_text)
        
        # 检查破坏性变更
        breaking_changes = self.breaking_pattern.findall(body_text)
        if breaking_changes:
            breaking = True
            footer['BREAKING CHANGE'] = '\n'.join(breaking_changes)
        
        # 提取问题引用
        issues = self._extract_issues(message)
        
        return ParsedCommit(
            type=type_value.value if isinstance(type_value, ConventionalType) else type_value,
            scope=scope,
            breaking=breaking,
            description=description,
            body=body,
            footer=footer,
            issues=issues,
            raw_message=message
        )
    
    def _parse_body_and_footer(self, text: str) -> Tuple[str, Dict[str, str]]:
        """解析主体和页脚"""
        if not text:
            return "", {}
        
        # 分割主体和页脚
        lines = text.split('\n')
        body_lines = []
        footer_lines = []
        
        in_footer = False
        for line in lines:
            line = line.strip()
            if not line:
                if in_footer:
                    continue
                else:
                    body_lines.append(line)
                    continue
            
            # 检查是否是页脚
            if self.footer_pattern.match(line):
                in_footer = True
                footer_lines.append(line)
            elif in_footer:
                footer_lines.append(line)
            else:
                body_lines.append(line)
        
        body = '\n'.join(body_lines).strip()
        footer_text = '\n'.join(footer_lines)
        
        # 解析页脚
        footer = {}
        if footer_text:
            footer_matches = self.footer_pattern.finditer(footer_text)
            for match in footer_matches:
                token = match.group('token')
                value = match.group('value') or ""
                description = match.group('description')
                
                if value:
                    footer[f"{token} #{value}"] = description
                else:
                    footer[token] = description
        
        return body, footer
    
    def _extract_issues(self, message: str) -> List[str]:
        """提取问题引用"""
        issues = []
        matches = self.issue_pattern.finditer(message)
        for match in matches:
            issue = match.group('issue')
            if issue and issue not in issues:
                issues.append(issue)
        return issues
    
    def validate(self, message: str) -> Dict[str, Any]:
        """验证提交信息格式"""
        parsed = self.parse(message)
        errors = []
        warnings = []
        
        # 检查基本格式
        if parsed.type == "other":
            errors.append("提交类型不符合Conventional Commits规范")
        
        # 检查描述长度
        if len(parsed.description) > 72:
            warnings.append("描述长度超过72个字符")
        
        # 检查描述格式
        if parsed.description and parsed.description[0].islower():
            warnings.append("描述应该以大写字母开头")
        
        # 检查描述结尾
        if parsed.description and parsed.description.endswith('.'):
            warnings.append("描述不应该以句号结尾")
        
        # 检查主体格式
        if parsed.body:
            body_lines = parsed.body.split('\n')
            for i, line in enumerate(body_lines):
                if line and len(line) > 100:
                    warnings.append(f"主体第{i+1}行超过100个字符")
        
        # 检查破坏性变更
        if parsed.breaking and "BREAKING CHANGE" not in parsed.footer:
            warnings.append("破坏性变更应该在页脚中包含BREAKING CHANGE说明")
        
        return {
            'valid': len(errors) == 0,
            'errors': errors,
            'warnings': warnings,
            'parsed': parsed
        }
    
    def suggest_improvements(self, message: str) -> List[str]:
        """建议改进"""
        result = self.validate(message)
        suggestions = []
        
        if result['errors']:
            suggestions.extend(["错误: " + error for error in result['errors']])
        
        if result['warnings']:
            suggestions.extend(["建议: " + warning for warning in result['warnings']])
        
        parsed = result['parsed']
        
        # 类型建议
        if parsed.type == "other":
            suggestions.append("建议使用标准类型: feat, fix, docs, style, refactor, test, chore")
        
        # 范围建议
        if not parsed.scope and parsed.type in ['feat', 'fix']:
            suggestions.append("建议为功能添加范围说明，如 feat(auth): 添加用户登录功能")
        
        # 主体建议
        if not parsed.body and parsed.breaking:
            suggestions.append("破坏性变更应该在主体中详细说明影响和迁移指南")
        
        return suggestions

# 使用示例
parser = ConventionalCommitsParser()

# 示例提交信息
commits = [
    "feat(auth): add user login functionality",
    "fix: resolve memory leak in data processing",
    "docs: update API documentation",
    "feat!: breaking change to user interface",
    "fix(api): handle null values in user service\n\nCloses #123",
    "refactor: simplify code structure\n\nBREAKING CHANGE: removed deprecated methods"
]

for commit in commits:
    print(f"\n解析提交: {commit}")
    
    parsed = parser.parse(commit)
    print(f"  类型: {parsed.type}")
    print(f"  范围: {parsed.scope}")
    print(f"  描述: {parsed.description}")
    print(f"  破坏性: {parsed.breaking}")
    print(f"  问题: {parsed.issues}")
    print(f"  页脚: {parsed.footer}")
    
    # 验证
    validation = parser.validate(commit)
    print(f"  有效: {validation['valid']}")
    
    if validation['errors'] or validation['warnings']:
        suggestions = parser.suggest_improvements(commit)
        for suggestion in suggestions:
            print(f"  {suggestion}")
```

## 模板系统

### 模板引擎
```python
# template_engine.py
from jinja2 import Environment, FileSystemLoader, Template
from typing import Dict, List, Any, Optional
from dataclasses import dataclass
import os
import json
from datetime import datetime

@dataclass
class TemplateData:
    project_name: str
    project_description: str
    version: str
    release_date: datetime
    commits: List[Dict[str, Any]]
    categories: Dict[str, List[Dict[str, Any]]]
    contributors: List[Dict[str, Any]]
    stats: Dict[str, Any]

class TemplateEngine:
    def __init__(self, template_dir: str = "templates"):
        self.template_dir = template_dir
        self.env = Environment(
            loader=FileSystemLoader(template_dir),
            autoescape=True,
            trim_blocks=True,
            lstrip_blocks=True
        )
        
        # 注册自定义过滤器
        self._register_filters()
    
    def _register_filters(self):
        """注册自定义过滤器"""
        self.env.filters['short_hash'] = lambda x: x[:7] if len(x) > 7 else x
        self.env.filters['format_date'] = self._format_date
        self.env.filters['pluralize'] = self._pluralize
        self.env.filters['truncate'] = self._truncate
        self.env.filters['commit_url'] = self._generate_commit_url
        self.env.filters['issue_url'] = self._generate_issue_url
        self.env.filters['compare_url'] = self._generate_compare_url
    
    def render_template(self, template_name: str, data: TemplateData, 
                        output_path: str, **kwargs) -> bool:
        """渲染模板"""
     
