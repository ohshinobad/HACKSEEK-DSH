---
disable-model-invocation: true
name: hs-ai-skills-tools-api-tester-reference
description: "API测试器参考文档｜# API测试器参考文档"
metadata:
  tags: "api测试器参考文档,ai-skills,tools,api-tester,reference,md"
  category: "ai-skills"
---

# API测试器参考文档

## API测试器概述

### 什么是API测试器
API测试器是一个专门用于测试API接口的工具，支持多种API协议（REST、GraphQL、gRPC等），提供功能测试、性能测试、安全测试等多种测试类型。该工具支持测试用例管理、数据驱动测试、断言验证、报告生成等功能，帮助开发者和测试人员确保API的质量和可靠性。

### 主要功能
- **多协议支持**: 支持REST、GraphQL、gRPC、WebSocket等API协议
- **多种测试类型**: 功能测试、性能测试、安全测试、集成测试
- **测试用例管理**: 创建、组织、执行测试用例
- **断言验证**: 状态码、响应头、响应体、响应时间断言
- **数据驱动测试**: 支持CSV、Excel、数据库等数据源
- **性能测试**: 负载测试、压力测试、容量测试
- **安全测试**: 认证测试、输入验证、数据保护测试
- **报告生成**: 多格式测试报告和统计分析

## 核心测试引擎

### HTTP测试引擎
```python
# http_test_engine.py
import requests
import json
import time
from typing import Dict, List, Any, Optional, Union
from dataclasses import dataclass
from enum import Enum
import concurrent.futures
import threading

class HttpMethod(Enum):
    GET = "GET"
    POST = "POST"
    PUT = "PUT"
    DELETE = "DELETE"
    PATCH = "PATCH"
    HEAD = "HEAD"
    OPTIONS = "OPTIONS"

@dataclass
class TestRequest:
    method: HttpMethod
    url: str
    headers: Optional[Dict[str, str]] = None
    params: Optional[Dict[str, Any]] = None
    data: Optional[Union[Dict, str, bytes]] = None
    json: Optional[Dict[str, Any]] = None
    files: Optional[Dict[str, Any]] = None
    timeout: Optional[tuple] = None
    auth: Optional[tuple] = None
    verify: bool = True

@dataclass
class TestResponse:
    status_code: int
    headers: Dict[str, str]
    content: bytes
    text: str
    json_data: Optional[Dict[str, Any]]
    elapsed: float
    success: bool
    error: Optional[str] = None

class HTTPTestEngine:
    def __init__(self):
        self.session = requests.Session()
        self.session.headers.update({
            'User-Agent': 'API-Tester/1.0'
        })
    
    def execute_request(self, test_request: TestRequest) -> TestResponse:
        """执行HTTP请求"""
        try:
            start_time = time.time()
            
            # 准备请求参数
            request_kwargs = {
                'method': test_request.method.value,
                'url': test_request.url,
                'headers': test_request.headers,
                'params': test_request.params,
                'timeout': test_request.timeout,
                'verify': test_request.verify
            }
            
            # 根据数据类型设置请求体
            if test_request.json:
                request_kwargs['json'] = test_request.json
            elif test_request.data:
                request_kwargs['data'] = test_request.data
            elif test_request.files:
                request_kwargs['files'] = test_request.files
            
            if test_request.auth:
                request_kwargs['auth'] = test_request.auth
            
            # 执行请求
            response = self.session.request(**request_kwargs)
            elapsed_time = time.time() - start_time
            
            # 解析响应
            json_data = None
            try:
                json_data = response.json()
            except:
                pass
            
            return TestResponse(
                status_code=response.status_code,
                headers=dict(response.headers),
                content=response.content,
                text=response.text,
                json_data=json_data,
                elapsed=elapsed_time,
                success=True
            )
            
        except requests.exceptions.Timeout:
            return TestResponse(
                status_code=0,
                headers={},
                content=b'',
                text='',
                json_data=None,
                elapsed=0,
                success=False,
                error='Request timeout'
            )
        except requests.exceptions.ConnectionError:
            return TestResponse(
                status_code=0,
                headers={},
                content=b'',
                text='',
                json_data=None,
                elapsed=0,
                success=False,
                error='Connection error'
            )
        except Exception as e:
            return TestResponse(
                status_code=0,
                headers={},
                content=b'',
                text='',
                json_data=None,
                elapsed=0,
                success=False,
                error=str(e)
            )
    
    def execute_batch_requests(self, requests_list: List[TestRequest], 
                             max_workers: int = 10) -> List[TestResponse]:
        """批量执行HTTP请求"""
        responses = []
        
        with concurrent.futures.ThreadPoolExecutor(max_workers=max_workers) as executor:
            future_to_request = {
                executor.submit(self.execute_request, req): req 
                for req in requests_list
            }
            
            for future in concurrent.futures.as_completed(future_to_request):
                response = future.result()
                responses.append(response)
        
        return responses
    
    def set_global_headers(self, headers: Dict[str, str]):
        """设置全局请求头"""
        self.session.headers.update(headers)
    
    def set_auth(self, auth_type: str, **kwargs):
        """设置认证"""
        if auth_type == 'basic':
            self.session.auth = (kwargs.get('username'), kwargs.get('password'))
        elif auth_type == 'bearer':
            self.session.headers['Authorization'] = f"Bearer {kwargs.get('token')}"
        elif auth_type == 'api_key':
            key_name = kwargs.get('key_name', 'X-API-Key')
            key_value = kwargs.get('key_value')
            key_location = kwargs.get('key_location', 'header')
            
            if key_location == 'header':
                self.session.headers[key_name] = key_value
            elif key_location == 'query':
                # 查询参数需要在每个请求中设置
                pass
    
    def close(self):
        """关闭会话"""
        self.session.close()

# 使用示例
engine = HTTPTestEngine()

# 设置认证
engine.set_auth('bearer', token='your_bearer_token')

# 创建测试请求
request = TestRequest(
    method=HttpMethod.GET,
    url='https://api.example.com/users',
    params={'page': 1, 'limit': 10},
    headers={'Accept': 'application/json'},
    timeout=(10, 30)
)

# 执行请求
response = engine.execute_request(request)

print(f"状态码: {response.status_code}")
print(f"响应时间: {response.elapsed:.2f}秒")
print(f"响应内容: {response.text}")
```

### 断言验证引擎
```python
# assertion_engine.py
import re
import json
from typing import Dict, List, Any, Optional, Union
from dataclasses import dataclass
from enum import Enum
import jsonpath

class AssertionType(Enum):
    STATUS_CODE = "status_code"
    HEADER = "header"
    BODY = "body"
    RESPONSE_TIME = "response_time"
    JSON_PATH = "json_path"

class MatchType(Enum):
    EXACT = "exact"
    CONTAINS = "contains"
    REGEX = "regex"
    EXISTS = "exists"
    NOT_EXISTS = "not_exists"
    GREATER_THAN = "greater_than"
    LESS_THAN = "less_than"
    EQUALS = "equals"
    NOT_EQUALS = "not_equals"

@dataclass
class Assertion:
    assertion_type: AssertionType
    match_type: MatchType
    expected_value: Any
    actual_value: Any
    path: Optional[str] = None
    description: Optional[str] = None
    passed: bool = False
    error_message: Optional[str] = None

class AssertionEngine:
    def __init__(self):
        self.assertions = []
    
    def add_status_code_assertion(self, expected_code: Union[int, List[int]], 
                                 match_type: MatchType = MatchType.EXACT) -> Assertion:
        """添加状态码断言"""
        assertion = Assertion(
            assertion_type=AssertionType.STATUS_CODE,
            match_type=match_type,
            expected_value=expected_code,
            actual_value=None,
            description=f"状态码应为 {expected_code}"
        )
        self.assertions.append(assertion)
        return assertion
    
    def add_header_assertion(self, header_name: str, expected_value: str,
                           match_type: MatchType = MatchType.EXACT) -> Assertion:
        """添加响应头断言"""
        assertion = Assertion(
            assertion_type=AssertionType.HEADER,
            match_type=match_type,
            expected_value=expected_value,
            actual_value=None,
            path=header_name,
            description=f"响应头 {header_name} 应为 {expected_value}"
        )
        self.assertions.append(assertion)
        return assertion
    
    def add_body_assertion(self, expected_value: Any, 
                          match_type: MatchType = MatchType.CONTAINS) -> Assertion:
        """添加响应体断言"""
        assertion = Assertion(
            assertion_type=AssertionType.BODY,
            match_type=match_type,
            expected_value=expected_value,
            actual_value=None,
            description=f"响应体应包含 {expected_value}"
        )
        self.assertions.append(assertion)
        return assertion
    
    def add_json_path_assertion(self, json_path: str, expected_value: Any,
                               match_type: MatchType = MatchType.EXACT) -> Assertion:
        """添加JSON路径断言"""
        assertion = Assertion(
            assertion_type=AssertionType.JSON_PATH,
            match_type=match_type,
            expected_value=expected_value,
            actual_value=None,
            path=json_path,
            description=f"JSON路径 {json_path} 应为 {expected_value}"
        )
        self.assertions.append(assertion)
        return assertion
    
    def add_response_time_assertion(self, max_time: float,
                                  match_type: MatchType = MatchType.LESS_THAN) -> Assertion:
        """添加响应时间断言"""
        assertion = Assertion(
            assertion_type=AssertionType.RESPONSE_TIME,
            match_type=match_type,
            expected_value=max_time,
            actual_value=None,
            description=f"响应时间应小于 {max_time} 秒"
        )
        self.assertions.append(assertion)
        return assertion
    
    def validate_assertions(self, response: 'TestResponse') -> List[Assertion]:
        """验证所有断言"""
        results = []
        
        for assertion in self.assertions:
            try:
                if assertion.assertion_type == AssertionType.STATUS_CODE:
                    assertion.actual_value = response.status_code
                    assertion.passed = self._validate_value(
                        assertion.actual_value,
                        assertion.expected_value,
                        assertion.match_type
                    )
                
                elif assertion.assertion_type == AssertionType.HEADER:
                    actual_value = response.headers.get(assertion.path, '')
                    assertion.actual_value = actual_value
                    assertion.passed = self._validate_value(
                        actual_value,
                        assertion.expected_value,
                        assertion.match_type
                    )
                
                elif assertion.assertion_type == AssertionType.BODY:
                    actual_value = response.text
                    assertion.actual_value = actual_value
                    assertion.passed = self._validate_value(
                        actual_value,
                        assertion.expected_value,
                        assertion.match_type
                    )
                
                elif assertion.assertion_type == AssertionType.JSON_PATH:
                    if response.json_data:
                        actual_value = self._extract_json_path(response.json_data, assertion.path)
                        assertion.actual_value = actual_value
                        assertion.passed = self._validate_value(
                            actual_value,
                            assertion.expected_value,
                            assertion.match_type
                        )
                    else:
                        assertion.passed = False
                        assertion.error_message = "响应不是有效的JSON"
                
                elif assertion.assertion_type == AssertionType.RESPONSE_TIME:
                    assertion.actual_value = response.elapsed
                    assertion.passed = self._validate_value(
                        response.elapsed,
                        assertion.expected_value,
                        assertion.match_type
                    )
                
                if not assertion.passed and not assertion.error_message:
                    assertion.error_message = self._generate_error_message(assertion)
                
            except Exception as e:
                assertion.passed = False
                assertion.error_message = f"断言验证失败: {str(e)}"
            
            results.append(assertion)
        
        return results
    
    def _validate_value(self, actual: Any, expected: Any, match_type: MatchType) -> bool:
        """验证值"""
        if match_type == MatchType.EXACT:
            return actual == expected
        elif match_type == MatchType.CONTAINS:
            return str(expected) in str(actual)
        elif match_type == MatchType.REGEX:
            return bool(re.search(str(expected), str(actual)))
        elif match_type == MatchType.EXISTS:
            return actual is not None and actual != ''
        elif match_type == MatchType.NOT_EXISTS:
            return actual is None or actual == ''
        elif match_type == MatchType.GREATER_THAN:
            return float(actual) > float(expected)
        elif match_type == MatchType.LESS_THAN:
            return float(actual) < float(expected)
        elif match_type == MatchType.EQUALS:
            return str(actual) == str(expected)
        elif match_type == MatchType.NOT_EQUALS:
            return str(actual) != str(expected)
        
        return False
    
    def _extract_json_path(self, json_data: Dict[str, Any], path: str) -> Any:
        """提取JSON路径值"""
        try:
            return jsonpath.jsonpath(json_data, path)[0]
        except:
            return None
    
    def _generate_error_message(self, assertion: Assertion) -> str:
        """生成错误消息"""
        return f"期望 {assertion.expected_value}，实际 {assertion.actual_value}"
    
    def clear_assertions(self):
        """清空断言"""
        self.assertions.clear()

# 使用示例
engine = AssertionEngine()

# 添加断言
engine.add_status_code_assertion(200)
engine.add_header_assertion('Content-Type', 'application/json')
engine.add_json_path_assertion('$.users[0].name', 'John Doe')
engine.add_response_time_assertion(1.0)

# 假设有一个响应对象
# response = TestResponse(...)
# results = engine.validate_assertions(response)
# 
# for assertion in results:
#     print(f"断言: {assertion.description}")
#     print(f"结果: {'通过' if assertion.passed else '失败'}")
#     if not assertion.passed:
#         print(f"错误: {assertion.error_message}")
```

## 测试用例管理

### 测试用例管理器
```python
# test_case_manager.py
import json
import uuid
from typing import Dict, List, Any, Optional
from dataclasses import dataclass, asdict
from datetime import datetime
import os

@dataclass
class TestCase:
    id: str
    name: str
    description: str
    method: str
    url: str
    headers: Dict[str, str]
    params: Dict[str, Any]
    body: Optional[Dict[str, Any]]
    assertions: List[Dict[str, Any]]
    tags: List[str]
    priority: str
    enabled: bool
    created_at: str
    updated_at: str

@dataclass
class TestSuite:
    id: str
    name: str
    description: str
    test_cases: List[str]  # 测试用例ID列表
    setup: Optional[Dict[str, Any]]
    teardown: Optional[Dict[str, Any]]
    tags: List[str]
    created_at: str
    updated_at: str

class TestCaseManager:
    def __init__(self, storage_path: str = "./test_data"):
        self.storage_path = storage_path
        self.test_cases_file = os.path.join(storage_path, "test_cases.json")
        self.test_suites_file = os.path.join(storage_path, "test_suites.json")
        
        # 确保存储目录存在
        os.makedirs(storage_path, exist_ok=True)
        
        # 加载现有数据
        self.test_cases = self._load_test_cases()
        self.test_suites = self._load_test_suites()
    
    def create_test_case(self, name: str, description: str, method: str, url: str,
                        headers: Dict[str, str] = None, params: Dict[str, Any] = None,
                        body: Dict[str, Any] = None, assertions: List[Dict[str, Any]] = None,
                        tags: List[str] = None, priority: str = "medium") -> TestCase:
        """创建测试用例"""
        test_case = TestCase(
            id=str(uuid.uuid4()),
            name=name,
            description=description,
            method=method,
            url=url,
            headers=headers or {},
            params=params or {},
            body=body,
            assertions=assertions or [],
            tags=tags or [],
            priority=priority,
            enabled=True,
            created_at=datetime.now().isoformat(),
            updated_at=datetime.now().isoformat()
        )
        
        self.test_cases[test_case.id] = test_case
        self._save_test_cases()
        
        return test_case
    
    def update_test_case(self, test_case_id: str, **kwargs) -> Optional[TestCase]:
        """更新测试用例"""
        if test_case_id not in self.test_cases:
            return None
        
        test_case = self.test_cases[test_case_id]
        
        # 更新字段
        for key, value in kwargs.items():
            if hasattr(test_case, key):
                setattr(test_case, key, value)
        
        test_case.updated_at = datetime.now().isoformat()
        
        self._save_test_cases()
        
        return test_case
    
    def delete_test_case(self, test_case_id: str) -> bool:
        """删除测试用例"""
        if test_case_id not in self.test_cases:
            return False
        
        del self.test_cases[test_case_id]
        
        # 从测试套件中移除
        for suite in self.test_suites.values():
            if test_case_id in suite.test_cases:
                suite.test_cases.remove(test_case_id)
        
        self._save_test_cases()
        self._save_test_suites()
        
        return True
    
    def get_test_case(self, test_case_id: str) -> Optional[TestCase]:
        """获取测试用例"""
        return self.test_cases.get(test_case_id)
    
    def list_test_cases(self, tags: List[str] = None, priority: str = None,
                       enabled_only: bool = False) -> List[TestCase]:
        """列出测试用例"""
        test_cases = list(self.test_cases.values())
        
        # 过滤条件
        if tags:
            test_cases = [tc for tc in test_cases if any(tag in tc.tags for tag in tags)]
        
        if priority:
            test_cases = [tc for tc in test_cases if tc.priority == priority]
        
        if enabled_only:
            test_cases = [tc for tc in test_cases if tc.enabled]
        
        return test_cases
    
    def create_test_suite(self, name: str, description: str,
                         test_case_ids: List[str] = None,
                         setup: Dict[str, Any] = None,
                         teardown: Dict[str, Any] = None,
                         tags: List[str] = None) -> TestSuite:
        """创建测试套件"""
        test_suite = TestSuite(
            id=str(uuid.uuid4()),
            name=name,
            description=description,
            test_cases=test_case_ids or [],
            setup=setup,
            teardown=teardown,
            tags=tags or [],
            created_at=datetime.now().isoformat(),
            updated_at=datetime.now().isoformat()
        )
        
        self.test_suites[test_suite.id] = test_suite
        self._save_test_suites()
        
        return test_suite
    
    def add_test_case_to_suite(self, suite_id: str, test_case_id: str) -> bool:
        """向测试套件添加测试用例"""
        if suite_id not in self.test_suites or test_case_id not in self.test_cases:
            return False
        
        suite = self.test_suites[suite_id]
        if test_case_id not in suite.test_cases:
            suite.test_cases.append(test_case_id)
            suite.up
