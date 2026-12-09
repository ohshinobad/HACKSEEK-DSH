---
disable-model-invocation: true
name: hs-ai-skills-tools-log-analyzer-reference
description: "日志分析器参考文档｜# 日志分析器参考文档"
metadata:
  tags: "日志分析器参考文档,ai-skills,tools,log-analyzer,reference,md"
  category: "ai-skills"
---

# 日志分析器参考文档

## 日志分析器概述

### 什么是日志分析器
日志分析器是一个专门用于处理、解析和分析各种格式日志数据的工具。该工具支持多种日志源（文件、网络、数据库、API），提供强大的解析引擎、实时分析、异常检测、性能监控和安全分析等功能。通过智能化的日志处理，帮助运维人员快速定位问题、监控系统状态、优化性能和保障安全。

### 主要功能
- **多源支持**: 支持文件、网络、数据库、API等多种日志源
- **格式解析**: 支持Apache、Nginx、JSON、XML等多种日志格式
- **实时分析**: 实时处理日志数据，提供即时分析结果
- **异常检测**: 智能检测异常模式、错误趋势和性能问题
- **安全监控**: 检测安全威胁、攻击行为和异常访问
- **性能分析**: 分析响应时间、吞吐量和资源使用情况
- **可视化展示**: 提供丰富的图表和仪表板展示
- **告警通知**: 支持多种告警方式和通知渠道

## 日志解析引擎

### 通用日志解析器
```python
# log_parser.py
import re
import json
import xml.etree.ElementTree as ET
from typing import Dict, List, Any, Optional, Union, Iterator
from dataclasses import dataclass, asdict
from enum import Enum
from datetime import datetime
import logging
from pathlib import Path

class LogFormat(Enum):
    APACHE_COMMON = "apache_common"
    APACHE_COMBINED = "apache_combined"
    NGINX = "nginx"
    JSON = "json"
    XML = "xml"
    SYSLOG = "syslog"
    CUSTOM = "custom"

class LogLevel(Enum):
    DEBUG = "DEBUG"
    INFO = "INFO"
    WARN = "WARN"
    ERROR = "ERROR"
    FATAL = "FATAL"
    UNKNOWN = "UNKNOWN"

@dataclass
class LogEntry:
    timestamp: datetime
    level: LogLevel
    message: str
    source: str
    raw_line: str
    ip_address: Optional[str] = None
    user: Optional[str] = None
    session_id: Optional[str] = None
    request_id: Optional[str] = None
    status_code: Optional[int] = None
    response_time: Optional[float] = None
    user_agent: Optional[str] = None
    referer: Optional[str] = None
    additional_fields: Dict[str, Any] = None

@dataclass
class ParseResult:
    success: bool
    entry: Optional[LogEntry] = None
    error_message: Optional[str] = None

class LogParser:
    def __init__(self):
        self.parsers = {
            LogFormat.APACHE_COMMON: ApacheCommonParser(),
            LogFormat.APACHE_COMBINED: ApacheCombinedParser(),
            LogFormat.NGINX: NginxParser(),
            LogFormat.JSON: JsonParser(),
            LogFormat.XML: XmlParser(),
            LogFormat.SYSLOG: SyslogParser(),
            LogFormat.CUSTOM: CustomParser()
        }
        self.logger = logging.getLogger(__name__)
    
    def parse_line(self, line: str, log_format: LogFormat) -> ParseResult:
        """解析单行日志"""
        parser = self.parsers.get(log_format)
        if not parser:
            return ParseResult(
                success=False,
                error_message=f"不支持的日志格式: {log_format}"
            )
        
        return parser.parse(line)
    
    def parse_file(self, file_path: str, log_format: LogFormat) -> Iterator[ParseResult]:
        """解析日志文件"""
        try:
            with open(file_path, 'r', encoding='utf-8') as f:
                for line_num, line in enumerate(f, 1):
                    line = line.strip()
                    if not line:
                        continue
                    
                    result = self.parse_line(line, log_format)
                    if result.success:
                        yield result
                    else:
                        self.logger.warning(f"解析失败 行{line_num}: {result.error_message}")
        
        except Exception as e:
            self.logger.error(f"读取文件失败 {file_path}: {e}")
            yield ParseResult(success=False, error_message=str(e))
    
    def auto_detect_format(self, sample_lines: List[str]) -> LogFormat:
        """自动检测日志格式"""
        format_scores = {}
        
        for log_format in LogFormat:
            parser = self.parsers.get(log_format)
            if parser:
                score = parser.calculate_confidence(sample_lines)
                format_scores[log_format] = score
        
        # 返回得分最高的格式
        if format_scores:
            best_format = max(format_scores, key=format_scores.get)
            if format_scores[best_format] > 0.5:  # 置信度阈值
                return best_format
        
        return LogFormat.CUSTOM

# 基础解析器抽象类
class BaseParser:
    def parse(self, line: str) -> ParseResult:
        """解析日志行"""
        raise NotImplementedError
    
    def calculate_confidence(self, sample_lines: List[str]) -> float:
        """计算格式置信度"""
        raise NotImplementedError
    
    def parse_timestamp(self, timestamp_str: str) -> Optional[datetime]:
        """解析时间戳"""
        timestamp_formats = [
            "%d/%b/%Y:%H:%M:%S %z",  # Apache格式
            "%Y-%m-%d %H:%M:%S",     # 标准格式
            "%Y-%m-%dT%H:%M:%S",     # ISO格式
            "%Y-%m-%dT%H:%M:%SZ",    # ISO格式UTC
            "%b %d %H:%M:%S",        # Syslog格式
        ]
        
        for fmt in timestamp_formats:
            try:
                return datetime.strptime(timestamp_str, fmt)
            except ValueError:
                continue
        
        # 尝试Unix时间戳
        try:
            timestamp = float(timestamp_str)
            return datetime.fromtimestamp(timestamp)
        except ValueError:
            pass
        
        return None
    
    def parse_log_level(self, level_str: str) -> LogLevel:
        """解析日志级别"""
        level_str = level_str.upper()
        
        level_mapping = {
            "DEBUG": LogLevel.DEBUG,
            "INFO": LogLevel.INFO,
            "WARN": LogLevel.WARN,
            "WARNING": LogLevel.WARN,
            "ERROR": LogLevel.ERROR,
            "ERR": LogLevel.ERROR,
            "FATAL": LogLevel.FATAL,
            "CRITICAL": LogLevel.FATAL,
            "CRIT": LogLevel.FATAL
        }
        
        return level_mapping.get(level_str, LogLevel.UNKNOWN)

class ApacheCommonParser(BaseParser):
    """Apache通用日志格式解析器"""
    
    # Apache Common Log Format: %h %l %u %t "%r" %>s %b
    PATTERN = re.compile(
        r'(?P<ip>\S+) '
        r'(?P<ident>\S+) '
        r'(?P<authuser>\S+) '
        r'\[(?P<timestamp>[^\]]+)\] '
        r'"(?P<request>[^"]*)" '
        r'(?P<status>\d+) '
        r'(?P<size>\S+)'
    )
    
    def parse(self, line: str) -> ParseResult:
        """解析Apache通用日志格式"""
        match = self.PATTERN.match(line)
        if not match:
            return ParseResult(
                success=False,
                error_message="不匹配Apache通用日志格式"
            )
        
        groups = match.groupdict()
        
        # 解析时间戳
        timestamp = self.parse_timestamp(groups['timestamp'])
        if not timestamp:
            return ParseResult(
                success=False,
                error_message=f"无法解析时间戳: {groups['timestamp']}"
            )
        
        # 解析状态码
        try:
            status_code = int(groups['status'])
        except ValueError:
            status_code = None
        
        # 解析请求大小
        try:
            size = int(groups['size']) if groups['size'] != '-' else 0
        except ValueError:
            size = None
        
        # 解析请求信息
        request_parts = groups['request'].split()
        method = request_parts[0] if len(request_parts) > 0 else ""
        path = request_parts[1] if len(request_parts) > 1 else ""
        protocol = request_parts[2] if len(request_parts) > 2 else ""
        
        # 确定日志级别
        level = self._determine_level_from_status(status_code)
        
        entry = LogEntry(
            timestamp=timestamp,
            level=level,
            message=f"{method} {path} {protocol}",
            source="apache",
            raw_line=line,
            ip_address=groups['ip'],
            user=groups['authuser'] if groups['authuser'] != '-' else None,
            status_code=status_code,
            additional_fields={
                "method": method,
                "path": path,
                "protocol": protocol,
                "size": size,
                "ident": groups['ident']
            }
        )
        
        return ParseResult(success=True, entry=entry)
    
    def _determine_level_from_status(self, status_code: Optional[int]) -> LogLevel:
        """根据状态码确定日志级别"""
        if status_code is None:
            return LogLevel.UNKNOWN
        elif status_code >= 500:
            return LogLevel.ERROR
        elif status_code >= 400:
            return LogLevel.WARN
        else:
            return LogLevel.INFO
    
    def calculate_confidence(self, sample_lines: List[str]) -> float:
        """计算格式置信度"""
        matched_lines = 0
        for line in sample_lines:
            if self.PATTERN.match(line):
                matched_lines += 1
        
        return matched_lines / len(sample_lines) if sample_lines else 0

class ApacheCombinedParser(BaseParser):
    """Apache组合日志格式解析器"""
    
    # Apache Combined Log Format: %h %l %u %t "%r" %>s %b "%{Referer}i" "%{User-agent}i"
    PATTERN = re.compile(
        r'(?P<ip>\S+) '
        r'(?P<ident>\S+) '
        r'(?P<authuser>\S+) '
        r'\[(?P<timestamp>[^\]]+)\] '
        r'"(?P<request>[^"]*)" '
        r'(?P<status>\d+) '
        r'(?P<size>\S+) '
        r'"(?P<referer>[^"]*)" '
        r'"(?P<user_agent>[^"]*)"'
    )
    
    def parse(self, line: str) -> ParseResult:
        """解析Apache组合日志格式"""
        match = self.PATTERN.match(line)
        if not match:
            return ParseResult(
                success=False,
                error_message="不匹配Apache组合日志格式"
            )
        
        groups = match.groupdict()
        
        # 解析时间戳
        timestamp = self.parse_timestamp(groups['timestamp'])
        if not timestamp:
            return ParseResult(
                success=False,
                error_message=f"无法解析时间戳: {groups['timestamp']}"
            )
        
        # 解析状态码
        try:
            status_code = int(groups['status'])
        except ValueError:
            status_code = None
        
        # 解析请求信息
        request_parts = groups['request'].split()
        method = request_parts[0] if len(request_parts) > 0 else ""
        path = request_parts[1] if len(request_parts) > 1 else ""
        protocol = request_parts[2] if len(request_parts) > 2 else ""
        
        # 确定日志级别
        level = self._determine_level_from_status(status_code)
        
        entry = LogEntry(
            timestamp=timestamp,
            level=level,
            message=f"{method} {path} {protocol}",
            source="apache",
            raw_line=line,
            ip_address=groups['ip'],
            user=groups['authuser'] if groups['authuser'] != '-' else None,
            status_code=status_code,
            referer=groups['referer'] if groups['referer'] != '-' else None,
            user_agent=groups['user_agent'],
            additional_fields={
                "method": method,
                "path": path,
                "protocol": protocol,
                "ident": groups['ident']
            }
        )
        
        return ParseResult(success=True, entry=entry)
    
    def _determine_level_from_status(self, status_code: Optional[int]) -> LogLevel:
        """根据状态码确定日志级别"""
        if status_code is None:
            return LogLevel.UNKNOWN
        elif status_code >= 500:
            return LogLevel.ERROR
        elif status_code >= 400:
            return LogLevel.WARN
        else:
            return LogLevel.INFO
    
    def calculate_confidence(self, sample_lines: List[str]) -> float:
        """计算格式置信度"""
        matched_lines = 0
        for line in sample_lines:
            if self.PATTERN.match(line):
                matched_lines += 1
        
        return matched_lines / len(sample_lines) if sample_lines else 0

class NginxParser(BaseParser):
    """Nginx日志格式解析器"""
    
    # 默认Nginx格式: $remote_addr - $remote_user [$time_local] "$request" $status $body_bytes_sent "$http_referer" "$http_user_agent"
    PATTERN = re.compile(
        r'(?P<ip>\S+) '
        r'- '
        r'(?P<authuser>\S+) '
        r'\[(?P<timestamp>[^\]]+)\] '
        r'"(?P<request>[^"]*)" '
        r'(?P<status>\d+) '
        r'(?P<size>\d+) '
        r'"(?P<referer>[^"]*)" '
        r'"(?P<user_agent>[^"]*)"'
    )
    
    def parse(self, line: str) -> ParseResult:
        """解析Nginx日志格式"""
        match = self.PATTERN.match(line)
        if not match:
            return ParseResult(
                success=False,
                error_message="不匹配Nginx日志格式"
            )
        
        groups = match.groupdict()
        
        # 解析时间戳
        timestamp = self.parse_timestamp(groups['timestamp'])
        if not timestamp:
            return ParseResult(
                success=False,
                error_message=f"无法解析时间戳: {groups['timestamp']}"
            )
        
        # 解析状态码
        try:
            status_code = int(groups['status'])
        except ValueError:
            status_code = None
        
        # 解析请求信息
        request_parts = groups['request'].split()
        method = request_parts[0] if len(request_parts) > 0 else ""
        path = request_parts[1] if len(request_parts) > 1 else ""
        protocol = request_parts[2] if len(request_parts) > 2 else ""
        
        # 确定日志级别
        level = self._determine_level_from_status(status_code)
        
        entry = LogEntry(
            timestamp=timestamp,
            level=level,
            message=f"{method} {path} {protocol}",
            source="nginx",
            raw_line=line,
            ip_address=groups['ip'],
            user=groups['authuser'] if groups['authuser'] != '-' else None,
            status_code=status_code,
            referer=groups['referer'] if groups['referer'] != '-' else None,
            user_agent=groups['user_agent'],
            additional_fields={
                "method": method,
                "path": path,
                "protocol": protocol,
                "size": int(groups['size'])
            }
        )
        
        return ParseResult(success=True, entry=entry)
    
    def _determine_level_from_status(self, status_code: Optional[int]) -> LogLevel:
        """根据状态码确定日志级别"""
        if status_code is None:
            return LogLevel.UNKNOWN
        elif status_code >= 500:
            return LogLevel.ERROR
        elif status_code >= 400:
            return LogLevel.WARN
        else:
            return LogLevel.INFO
    
    def calculate_confidence(self, sample_lines: List[str]) -> float:
        """计算格式置信度"""
        matched_lines = 0
        for line in sample_lines:
            if self.PATTERN.match(line):
                matched_lines += 1
        
        return matched_lines / len(sample_lines) if sample_lines else 0

class JsonParser(BaseParser):
    """JSON格式日志解析器"""
    
    def parse(self, line: str) -> ParseResult:
        """解析JSON格式日志"""
        try:
            data = json.loads(line)
        except json.JSONDecodeError as e:
            return ParseResult(
                success=False,
                error_message=f"JSON解析失败: {e}"
            )
        
        # 解析时间戳
        timestamp = None
        timestamp_fields = ['timestamp', 'time', '@timestamp', 'datetime', 'date']
        for field in timestamp_fields:
            if field in data:
                timestamp = self.parse_timestamp(str(data[field]))
                if timestamp:
                    break
        
        if not timestamp:
            timestamp = datetime.now()
        
        # 解析日志级别
        level = LogLevel.INFO
        level_fields = ['level', 'severity', 'priority', 'loglevel']
        for field in level_fields:
            if field in data:
                level = self.parse_log_level(str(data[field]))
                break
        
        # 解析消息
        message = ""
        message_fields = ['message', 'msg', 'text', 'content']
        for field in message_fields:
            if field in data:
                message = str(data[field])
                break
        
        # 解析其他字段
        ip_address = data.get('ip') or data.get('remote_addr') or data.get('client_ip')
        user = data.get('user') or data.get('username') or data.get('authuser')
        session_id = data.get('session_id') or data.get('session')
        request_id = data.get('request_id') or data.get('trace_id')
        status_code = data.get('status') or data.get('status_code')
        response_time = data.get('response_time') or data.get('duration')
        user_agent = data.get('user_agent') or data.get('ua')
        referer = data.get('referer') or data.get('referrer')
        
        # 转换数据类型
        if status_code:
            try:
                status_code = int(status_code)
            except ValueError:
                status_code = None
        
        if response_time:
            try:
                response_time = float(response_time)
            except ValueError:
                response_time = None
        
        entry = LogEntry(
            timestamp=timestamp,
            level=level,
            message=message,
            source=data.get('source', 'json'),
            raw_line=line,
            ip_address=ip_address,
            user=user,
            session_id=session_id,
            request_id=request_id,
            status_code=status_code,
            response_time=response_time,
            user_agent=user_agent,
            referer=referer,
            additional_fields=data
        )
        
        return ParseResult(success=True, entry=entry)
    
    def calculate_confidence(self, sample_lines: List[str]) -> float:
        """计算格式置信度"""
        valid_json_count = 0
        for line in sample_lines:
            try:
                json.loads(line)
                valid_json_count += 1
            except json.JSONDecodeError:
                continue
        
        return valid_json_count / len(sample_lines) if sample_lines else 0

class XmlParser(BaseParser):
    """XML格式日志解析器"""
    
    def parse(self, line: str) -> ParseResult:
        """解析XML格式日志"""
        try:
            root = ET.fromstring(line)
        except ET.ParseError as e:
            return ParseResult(
                success=False,
                error_message=f"XML解析失败: {e}"
            )
        
        # 解析时间戳
        timestamp = None
        timestamp_elements = root.findall('.//timestamp') + root.findall('.//time')
        for elem in timestamp_elements:
            if elem.text:
                timestamp = self.parse_timestamp(elem.text)
                if timestamp:
                    break
        
        if not timestamp:
            timestamp = datetime.now()
        
        # 解析日志级别
        level = LogLevel.INFO
        level_elements = root.findall('.//level') + root.findall('.//severity')
        for elem in level_elements:
            if elem.text:
                level = self.parse_log_level(elem.text)
                break
        
        # 解析消息
        message = ""
        message_elements = root.findall('.//message') + root.findall('.//msg')
        for elem in message_elements:
            if elem.text:
                message = elem.text
                break
        
        # 解析其他字段
        ip_address = None
        ip_elements = root.findall('.//ip') + root.findall('.//remote_addr')
        for elem in ip_elements:
            if elem.text:
                ip_address = elem.text
                break
        
        entry = LogEntry(
            timestamp=timestamp,
            level=level,
            message=message,
            source=root.tag or 'xml',
            raw_line=line,
            ip_address=ip_address,
            additional_fields=self._xml_to_dict(root)
        )
        
        return ParseResult(success=True, entry=entry)
    
    def _xml_to_dict(self, element: ET.Element) -> Dict[str, Any]:
        """将XML元素转换为字典"""
        result = {}
        
        # 添加属性
        if element.attrib:
            result.update(element.attrib)
        
        # 添加子元素
        for child in element:
            if child.tag in result:
                if not isinstance(result[child.tag], list):
                    result[child.tag] = [result[child.tag]]
                result[child.tag].append(self._xml_to_dict(child))
            else:
                if len(child) == 0:
                    result[child.tag] = child.text
                else:
                    result[
