---
disable-model-invocation: true
name: hs-ai-skills-tools-markdown-validator-skill
description: "Markdown验证器技能｜当验证Markdown文件时，检查文档，查找损坏链接，改进文档。发布前验证Markdown。"
metadata:
  tags: "markdown验证器技能,ai-skills,tools,markdown-validator,skill,md,当验证markdown文件时,检查文档,查找损坏链接,改进文档,发布前验证markdown"
  category: "ai-skills"
---

# Markdown验证器技能

## 概述

文档会静默损坏。损坏的链接、无效语法和缺失文件使文档不可用。发布前必须验证。

**核心原则**: 文档即代码。需要验证。好的文档管理应该完整、准确、可访问、易维护。坏的文档管理会导致信息混乱、用户体验差、维护困难。

## 何时使用

**始终:**
- 发布文档前
- 检查损坏链接时
- 验证语法时
- 提交前
- 测试文档渲染时

**触发短语:**
- "检查这个README"
- "查找损坏链接"
- "验证文档"
- "这个Markdown正确吗？"

## Markdown验证器技能功能

### 语法验证
- Markdown语法检查
- 标题层级验证
- 代码块格式检查
- 列表结构验证
- 表格格式检查
- 链接语法验证

### 链接检查
- 内部链接验证
- 外部链接测试
- 图片引用检查
- 锚点链接验证
- 相对路径检查
- 文件存在性验证

### 内容质量
- 文档完整性检查
- 拼写错误检测
- 语法问题识别
- 格式一致性检查
- TOC生成验证
- 元数据验证

### 渲染测试
- 多平台渲染测试
- 样式一致性检查
- 图片显示验证
- 代码高亮检查
- 数学公式验证
- 导出格式测试

## 常见Markdown问题

**❌ 损坏链接**
- 链接到不存在的文件
- 错误的相对路径
- 重命名文件的旧引用
- 外部链接失效

**❌ 语法错误**
- 不当的标题层级(H4后接H2)
- 未匹配的括号/括号
- 无效的代码块围栏
- 错误的列表缩进

**❌ 内容问题**
- 引用不存在的图片
- 不完整的章节
- 遗留的TODO注释
- 重复内容

**❌ 格式问题**
- 不一致的标题风格
- 错误的表格格式
- 混乱的列表结构
- 缺失的空行

## 代码示例

### Markdown验证器

```python
#!/usr/bin/env python3
import re
import os
import requests
import yaml
from pathlib import Path
from typing import Dict, List, Optional, Tuple, Set
from dataclasses import dataclass
from enum import Enum
from urllib.parse import urljoin, urlparse
import time

class ValidationLevel(Enum):
    """验证级别"""
    ERROR = "error"
    WARNING = "warning"
    INFO = "info"

@dataclass
class ValidationIssue:
    """验证问题"""
    level: ValidationLevel
    line_number: int
    column: int
    message: str
    suggestion: Optional[str] = None
    rule: Optional[str] = None

@dataclass
class LinkInfo:
    """链接信息"""
    text: str
    url: str
    line_number: int
    column: int
    link_type: str  # internal, external, image, anchor

class MarkdownValidator:
    """Markdown验证器"""
    
    def __init__(self, file_path: str, base_path: Optional[str] = None):
        self.file_path = Path(file_path)
        self.base_path = Path(base_path) if base_path else self.file_path.parent
        self.content = ""
        self.lines = []
        self.issues: List[ValidationIssue] = []
        self.links: List[LinkInfo] = []
        self.headers: List[Tuple[str, int, int]] = []  # (text, level, line_number)
        
        # 验证规则
        self.validation_rules = {
            'heading_hierarchy': self._validate_heading_hierarchy,
            'link_format': self._validate_link_format,
            'code_blocks': self._validate_code_blocks,
            'list_structure': self._validate_list_structure,
            'table_format': self._validate_table_format,
            'image_references': self._validate_image_references
        }
    
    def validate(self) -> List[ValidationIssue]:
        """执行验证"""
        self.issues.clear()
        
        # 读取文件
        if not self._read_file():
            return self.issues
        
        # 解析内容
        self._parse_content()
        
        # 执行各种验证
        for rule_name, rule_func in self.validation_rules.items():
            try:
                rule_func()
            except Exception as e:
                self.issues.append(ValidationIssue(
                    level=ValidationLevel.ERROR,
                    line_number=1,
                    column=1,
                    message=f"验证规则 {rule_name} 执行失败: {e}",
                    rule=rule_name
                ))
        
        # 检查链接
        self._check_links()
        
        return self.issues
    
    def _read_file(self) -> bool:
        """读取文件"""
        try:
            with open(self.file_path, 'r', encoding='utf-8') as f:
                self.content = f.read()
                self.lines = self.content.splitlines()
            return True
        except FileNotFoundError:
            self.issues.append(ValidationIssue(
                level=ValidationLevel.ERROR,
                line_number=1,
                column=1,
                message=f"文件不存在: {self.file_path}"
            ))
            return False
        except UnicodeDecodeError:
            self.issues.append(ValidationIssue(
                level=ValidationLevel.ERROR,
                line_number=1,
                column=1,
                message="文件编码错误，请使用UTF-8编码"
            ))
            return False
    
    def _parse_content(self):
        """解析内容"""
        for line_num, line in enumerate(self.lines, 1):
            # 解析标题
            self._parse_headers(line, line_num)
            
            # 解析链接
            self._parse_links(line, line_num)
    
    def _parse_headers(self, line: str, line_num: int):
        """解析标题"""
        # 匹配Markdown标题
        header_match = re.match(r'^(#{1,6})\s+(.+)$', line)
        if header_match:
            level = len(header_match.group(1))
            text = header_match.group(2).strip()
            self.headers.append((text, level, line_num))
    
    def _parse_links(self, line: str, line_num: int):
        """解析链接"""
        # 匹配链接格式: [text](url)
        link_pattern = r'\[([^\]]+)\]\(([^)]+)\)'
        for match in re.finditer(link_pattern, line):
            text = match.group(1)
            url = match.group(2)
            column = match.start() + 1
            
            # 判断链接类型
            link_type = self._determine_link_type(url)
            
            self.links.append(LinkInfo(
                text=text,
                url=url,
                line_number=line_num,
                column=column,
                link_type=link_type
            ))
        
        # 匹配图片格式: ![alt](url)
        image_pattern = r'!\[([^\]]*)\]\(([^)]+)\)'
        for match in re.finditer(image_pattern, line):
            alt = match.group(1)
            url = match.group(2)
            column = match.start() + 1
            
            self.links.append(LinkInfo(
                text=alt,
                url=url,
                line_number=line_num,
                column=column,
                link_type='image'
            ))
    
    def _determine_link_type(self, url: str) -> str:
        """确定链接类型"""
        if url.startswith('#'):
            return 'anchor'
        elif url.startswith('http://') or url.startswith('https://'):
            return 'external'
        elif url.startswith('mailto:'):
            return 'email'
        elif url.startswith('/') or './' in url or '../' in url:
            return 'internal'
        else:
            return 'internal'
    
    def _validate_heading_hierarchy(self):
        """验证标题层级"""
        prev_level = 0
        
        for text, level, line_num in self.headers:
            if prev_level > 0:
                # 检查层级跳跃
                if level > prev_level + 1:
                    self.issues.append(ValidationIssue(
                        level=ValidationLevel.WARNING,
                        line_number=line_num,
                        column=1,
                        message=f"标题层级跳跃: H{prev_level} 后直接接 H{level}",
                        suggestion=f"建议使用 H{prev_level + 1} 或更小的跳跃",
                        rule='heading_hierarchy'
                    ))
            
            prev_level = level
    
    def _validate_link_format(self):
        """验证链接格式"""
        for line_num, line in enumerate(self.lines, 1):
            # 检查未匹配的括号
            open_brackets = line.count('[')
            close_brackets = line.count(']')
            open_parens = line.count('(')
            close_parens = line.count(')')
            
            if open_brackets != close_brackets:
                self.issues.append(ValidationIssue(
                    level=ValidationLevel.ERROR,
                    line_number=line_num,
                    column=1,
                    message="方括号不匹配",
                    suggestion="检查链接语法",
                    rule='link_format'
                ))
            
            if open_parens != close_parens:
                self.issues.append(ValidationIssue(
                    level=ValidationLevel.ERROR,
                    line_number=line_num,
                    column=1,
                    message="圆括号不匹配",
                    suggestion="检查链接语法",
                    rule='link_format'
                ))
            
            # 检查空链接文本
            empty_link_pattern = r'\[\]\(([^)]+)\)'
            if re.search(empty_link_pattern, line):
                self.issues.append(ValidationIssue(
                    level=ValidationLevel.WARNING,
                    line_number=line_num,
                    column=1,
                    message="链接文本为空",
                    suggestion="添加有意义的链接文本",
                    rule='link_format'
                ))
    
    def _validate_code_blocks(self):
        """验证代码块"""
        in_code_block = False
        code_block_start = 0
        code_fence = ''
        
        for line_num, line in enumerate(self.lines, 1):
            # 检查代码块围栏
            fence_match = re.match(r'^(`{3,}|~{3,})\s*(.*)$', line)
            if fence_match:
                current_fence = fence_match.group(1)
                language = fence_match.group(2)
                
                if not in_code_block:
                    # 开始代码块
                    in_code_block = True
                    code_block_start = line_num
                    code_fence = current_fence
                elif current_fence == code_fence:
                    # 结束代码块
                    in_code_block = False
                    code_fence = ''
                else:
                    # 不匹配的围栏
                    self.issues.append(ValidationIssue(
                        level=ValidationLevel.ERROR,
                        line_number=line_num,
                        column=1,
                        message="代码块围栏不匹配",
                        suggestion="使用相同数量和类型的围栏字符",
                        rule='code_blocks'
                    ))
        
        # 检查未关闭的代码块
        if in_code_block:
            self.issues.append(ValidationIssue(
                level=ValidationLevel.ERROR,
                line_number=code_block_start,
                column=1,
                message="代码块未关闭",
                suggestion="在文件末尾添加关闭围栏",
                rule='code_blocks'
            ))
    
    def _validate_list_structure(self):
        """验证列表结构"""
        list_stack = []  # 存储列表层级信息
        
        for line_num, line in enumerate(self.lines, 1):
            stripped = line.lstrip()
            
            # 检查列表项
            list_match = re.match(r'^(\s*)([-*+]|\d+\.)\s+', stripped)
            if list_match:
                indent = len(list_match.group(1))
                marker = list_match.group(2)
                
                # 检查缩进一致性
                if list_stack:
                    last_indent, last_marker = list_stack[-1]
                    
                    # 有序列表和无序列表混用
                    if (marker.isdigit() and not last_marker.isdigit()) or \
                       (not marker.isdigit() and last_marker.isdigit()):
                        self.issues.append(ValidationIssue(
                            level=ValidationLevel.WARNING,
                            line_number=line_num,
                            column=indent + 1,
                            message="有序列表和无序列表混用",
                            suggestion="保持列表类型一致",
                            rule='list_structure'
                        ))
                
                list_stack.append((indent, marker))
            elif stripped and not line.startswith('#') and not line.startswith('>'):
                # 非列表行，清空栈
                list_stack.clear()
    
    def _validate_table_format(self):
        """验证表格格式"""
        in_table = False
        table_start = 0
        column_count = 0
        
        for line_num, line in enumerate(self.lines, 1):
            # 检查表格行
            if '|' in line:
                if not in_table:
                    # 表格开始
                    in_table = True
                    table_start = line_num
                    column_count = line.count('|') - 1  # 减去两端的|
                else:
                    # 表格继续
                    current_columns = line.count('|') - 1
                    if current_columns != column_count:
                        self.issues.append(ValidationIssue(
                            level=ValidationLevel.ERROR,
                            line_number=line_num,
                            column=1,
                            message=f"表格列数不一致: 期望 {column_count} 列，实际 {current_columns} 列",
                            suggestion="确保每行的列数相同",
                            rule='table_format'
                        ))
            else:
                # 表格结束
                if in_table:
                    in_table = False
                    column_count = 0
    
    def _validate_image_references(self):
        """验证图片引用"""
        for link in self.links:
            if link.link_type == 'image':
                # 检查图片文件是否存在
                if not link.url.startswith('http://') and not link.url.startswith('https://'):
                    image_path = self.base_path / link.url
                    if not image_path.exists():
                        self.issues.append(ValidationIssue(
                            level=ValidationLevel.ERROR,
                            line_number=link.line_number,
                            column=link.column,
                            message=f"图片文件不存在: {link.url}",
                            suggestion="检查图片路径或添加图片文件",
                            rule='image_references'
                        ))
    
    def _check_links(self):
        """检查链接"""
        for link in self.links:
            if link.link_type == 'internal':
                self._check_internal_link(link)
            elif link.link_type == 'external':
                self._check_external_link(link)
            elif link.link_type == 'anchor':
                self._check_anchor_link(link)
    
    def _check_internal_link(self, link: LinkInfo):
        """检查内部链接"""
        # 解析相对路径
        if link.url.startswith('./'):
            target_path = self.base_path / link.url[2:]
        elif link.url.startswith('../'):
            target_path = self.base_path / link.url
        else:
            target_path = self.base_path / link.url
        
        # 检查文件是否存在
        if not target_path.exists():
            self.issues.append(ValidationIssue(
                level=ValidationLevel.ERROR,
                line_number=link.line_number,
                column=link.column,
                message=f"内部链接目标不存在: {link.url}",
                suggestion="检查文件路径或创建目标文件",
                rule='link_check'
            ))
    
    def _check_external_link(self, link: LinkInfo):
        """检查外部链接"""
        try:
            # 发送HEAD请求检查链接
            response = requests.head(link.url, timeout=10, allow_redirects=True)
            if response.status_code >= 400:
                self.issues.append(ValidationIssue(
                    level=ValidationLevel.WARNING,
                    line_number=link.line_number,
                    column=link.column,
                    message=f"外部链接可能失效: {link.url} (状态码: {response.status_code})",
                    suggestion="检查链接是否正确或更新链接",
                    rule='link_check'
                ))
        except requests.RequestException:
            self.issues.append(ValidationIssue(
                level=ValidationLevel.WARNING,
                line_number=link.line_number,
                column=link.column,
                message=f"无法检查外部链接: {link.url}",
                suggestion="手动检查链接有效性",
                rule='link_check'
            ))
    
    def _check_anchor_link(self, link: LinkInfo):
        """检查锚点链接"""
        anchor = link.url[1:]  # 移除#
        
        # 查找对应的标题
        found = False
        for text, level, line_num in self.headers:
            # 生成锚点ID (GitHub风格)
            anchor_id = text.lower()
            anchor_id = re.sub(r'[^\w\s-]', '', anchor_id)
            anchor_id = re.sub(r'[-\s]+', '-', anchor_id)
            
            if anchor_id == anchor:
                found = True
                break
        
        if not found:
            self.issues.append(ValidationIssue(
                level=ValidationLevel.WARNING,
                line_number=link.line_number,
                column=link.column,
                message=f"锚点链接目标不存在: {link.url}",
                suggestion="检查标题文本或更新锚点",
                rule='link_check'
            ))
    
    def generate_report(self) -> Dict:
        """生成验证报告"""
        # 执行验证
        self.validate()
        
        # 统计信息
        error_count = len([i for i in self.issues if i.level == ValidationLevel.ERROR])
        warning_count = len([i for i in self.issues if i.level == ValidationLevel.WARNING])
        info_count = len([i for i in self.issues if i.level == ValidationLevel.INFO])
        
        # 按规则分组
        issues_by_rule = {}
        for issue in self.issues:
            rule = issue.rule or 'other'
            if rule not in issues_by_rule:
                issues_by_rule[rule] = []
            issues_by_rule[rule].append(issue)
        
        return {
            'file_path': str(self.file_path),
            'summary': {
                'total_issues': len(self.issues),
                'error_count': error_count,
                'warning_count': warning_count,
                'info_count': info_count,
                'links_checked': len(self.links),
                'headers_found': len(self.headers)
            },
            'issues': [
                {
                    'level': issue.level.value,
                    'line_number': issue.line_number,
                    'column': issue.column,
                    'message': issue.message,
                    'suggestion': issue.suggestion,
                    'rule': issue.rule
                }
                for issue in self.issues
            ],
            'issues_by_rule': {
                rule: [
                    {
                        'line_number': issue.line_number,
                        'column': issue.column,
                        'message': issue.message,
                        'suggestion': issue.suggestion
                    }
                    for issue in issues
                ]
                for rule, issues in issues_by_rule.items()
            },
            'links': [
                {
                    'text': link.text,
                    'url': link.url,
                    'line_number': link.line_number,
                    'type': link.link_type
                }
                for link in self.links
            ],
            'headers': [
                {
                    'text': text,
                    'level': level,
                    'line_number': line_num
                }
                for text, level, line_num in self.headers
            ]
        }

# 使用示例
if __name__ == "__main__":
    import argparse
    
    parser = argparse.ArgumentParser(description='Markdown验证器')
    parser.add_argument('file', help='Markdown文件路径')
    parser.add_argument('--base-path', help='基础路径（用于相对链接解析）')
    parser.add_argument('--output', help='输出报告文件')
    parser.add_argument('--format', choices=['json', 'text'], default='text', help='输出格式')
    parser.add_argument('--check-external', action='store_true', help='检查外部链接')
    
    args = parser.parse_args()
    
    validator = MarkdownValidator(args.file, args.base_path)
    
    try:
        report = validator.generate_report()
        
        if args.format == 'json':
            if args.output:
                with open(args.output, 'w', encoding='utf-8') as f:
                    json.dump(report, f, indent=2, ensure_ascii=False)
                print(f"报告已保存到: {args.output}")
            else:
                print(json.dumps(report, indent=2, ensure_ascii=False))
        else:
            # 文本格式输出
            print("=" * 50)
            print("Markdown验证报告")
            print("=" * 50)
            print(f"文件: {report['file_path']}")
            
            # 摘要
            summary = report['summary']
            print(f"总问题数: {summary['total_issues']}")
            print(f"错误数: {summary['error_count']}")
            print(f"警告数: {s
