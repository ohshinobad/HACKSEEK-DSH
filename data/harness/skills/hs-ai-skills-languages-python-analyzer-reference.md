---
disable-model-invocation: true
name: hs-ai-skills-languages-python-analyzer-reference
description: "Python代码分析器参考文档｜# Python代码分析器参考文档"
metadata:
  tags: "python代码分析器参考文档,ai-skills,languages,python-analyzer,reference,md"
  category: "ai-skills"
---

# Python代码分析器参考文档

## 代码分析概述

### 什么是代码分析
代码分析是通过自动化工具对源代码进行检查、评估和优化的过程，旨在提高代码质量、安全性和性能。

### 分析维度
- **代码质量**: 编码规范、可读性、可维护性
- **安全性**: 漏洞检测、安全编码规范、依赖安全
- **性能**: 算法效率、资源使用、性能瓶颈
- **架构**: 设计模式、模块依赖、代码结构
- **测试**: 测试覆盖率、测试质量、测试策略

### 分析工具生态
- **静态分析**: 不运行代码，直接分析源代码
- **动态分析**: 运行时分析代码行为
- **混合分析**: 结合静态和动态分析
- **交互式分析**: IDE集成实时分析

## 代码质量分析

### 静态代码分析工具

#### Pylint配置
```python
# .pylintrc
[MASTER]
# 指定Python版本
python-version = 3.9

# 指定检查的文件或目录
ignore-paths = ^(\.git|\.venv|venv|__pycache__|build|dist)$

[MESSAGES CONTROL]
# 启用的检查器
enable = all
# 禁用的检查器
disable = 
    raw-checker-failed,
    bad-inline-option,
    locally-disabled,
    suppressed-message,
    useless-suppression,
    too-many-public-methods,
    too-few-public-methods,
    too-many-instance-attributes,
    too-many-arguments,
    too-many-locals,
    too-many-branches,
    too-many-statements,
    too-many-lines

# 设置最低评分
fail-under = 8.0

[BASIC]
# 命名规范
variable-name-rgx = ^[a-z_][a-z0-9_]{2,30}$
const-name-rgx = ^[A-Z_][A-Z0-9_]{2,30}$
class-name-rgx = ^[A-Z_][a-zA-Z0-9]+$
function-name-rgx = ^[a-z_][a-z0-9_]{2,30}$

[DESIGN]
# 复杂度限制
max-args = 7
max-locals = 15
max-returns = 6
max-branches = 12
max-statements = 50
max-parents = 7
max-attributes = 7
min-public-methods = 2
max-public-methods = 20

[FORMAT]
# 格式化设置
max-line-length = 88
indent-string = '    '
```

#### Flake8配置
```ini
# .flake8
[flake8]
max-line-length = 88
extend-ignore = 
    E203,  # whitespace before ':'
    E501,  # line too long (handled by black)
    W503,  # line break before binary operator
    C901,  # too complex (handled by mccabe)

exclude = 
    .git,
    __pycache__,
    .venv,
    venv,
    build,
    dist,
    *.egg-info

per-file-ignores =
    __init__.py:F401  # imported but unused
    tests/*:S101  # assert usage in tests

# McCabe复杂度检查
max-complexity = 10
```

#### Black配置
```toml
# pyproject.toml
[tool.black]
line-length = 88
target-version = ['py39']
include = '\.pyi?$'
extend-exclude = '''
/(
  # directories
  \.eggs
  | \.git
  | \.hg
  | \.mypy_cache
  | \.tox
  | \.venv
  | build
  | dist
)/
'''
```

### 代码复杂度分析

#### 圈复杂度分析
```python
# 复杂度示例 - 高复杂度
def process_order(order, user, payment_method, shipping_method, discount_code):
    complexity = 0
    
    # 条件1
    if not order:
        return None
    complexity += 1
    
    # 条件2
    if not user:
        return None
    complexity += 1
    
    # 条件3
    if not payment_method:
        return None
    complexity += 1
    
    # 条件4
    if not shipping_method:
        return None
    complexity += 1
    
    # 条件5
    if discount_code:
        if discount_code.startswith('SUMMER'):
            if user.is_vip:
                discount = 0.2
            else:
                discount = 0.1
        elif discount_code.startswith('WINTER'):
            if order.total > 1000:
                discount = 0.15
            else:
                discount = 0.05
        else:
            discount = 0.0
        complexity += 3  # 嵌套条件
    
    # 条件6
    if payment_method.type == 'credit_card':
        if payment_method.expired:
            return None
        complexity += 1
    
    # 条件7
    if shipping_method.international:
        if not user.address.international:
            return None
        complexity += 1
    
    # 总复杂度: 1 + 1 + 1 + 1 + 3 + 1 + 1 = 9 (过高)
    
    return process_payment(order, user, payment_method, shipping_method, discount)

# 重构后 - 低复杂度
def process_order(order, user, payment_method, shipping_method, discount_code):
    if not validate_order_data(order, user, payment_method, shipping_method):
        return None
    
    discount = calculate_discount(discount_code, user, order)
    
    if not validate_payment_method(payment_method):
        return None
    
    if not validate_shipping_method(shipping_method, user):
        return None
    
    return process_payment(order, user, payment_method, shipping_method, discount)

def validate_order_data(order, user, payment_method, shipping_method):
    return all([order, user, payment_method, shipping_method])

def calculate_discount(discount_code, user, order):
    if not discount_code:
        return 0.0
    
    discount_calculator = DiscountCalculator()
    return discount_calculator.calculate(discount_code, user, order)

def validate_payment_method(payment_method):
    if payment_method.type == 'credit_card':
        return not payment_method.expired
    return True

def validate_shipping_method(shipping_method, user):
    if shipping_method.international:
        return user.address.international
    return True
```

#### 认知复杂度分析
```python
# 认知复杂度示例 - 高认知复杂度
def validate_user_input(data):
    result = True
    
    # 条件1
    if not data:
        result = False
    
    # 条件2
    if 'email' not in data:
        result = False
    elif '@' not in data['email']:
        result = False
    elif '.' not in data['email'].split('@')[1]:
        result = False
    
    # 条件3
    if 'age' not in data:
        result = False
    elif not isinstance(data['age'], int):
        result = False
    elif data['age'] < 18 or data['age'] > 120:
        result = False
    
    # 条件4
    if 'name' not in data:
        result = False
    elif len(data['name']) < 2:
        result = False
    elif not data['name'].replace(' ', '').isalpha():
        result = False
    
    # 条件5
    if 'phone' in data:
        if not data['phone'].isdigit():
            result = False
        elif len(data['phone']) != 10:
            result = False
    
    return result

# 重构后 - 低认知复杂度
class UserInputValidator:
    def __init__(self):
        self.validators = [
            self._validate_email,
            self._validate_age,
            self._validate_name,
            self._validate_phone
        ]
    
    def validate(self, data):
        if not data:
            return False
        
        return all(validator(data) for validator in self.validators)
    
    def _validate_email(self, data):
        if 'email' not in data:
            return False
        
        email = data['email']
        return '@' in email and '.' in email.split('@')[1]
    
    def _validate_age(self, data):
        if 'age' not in data:
            return False
        
        age = data['age']
        return isinstance(age, int) and 18 <= age <= 120
    
    def _validate_name(self, data):
        if 'name' not in data:
            return False
        
        name = data['name']
        return len(name) >= 2 and name.replace(' ', '').isalpha()
    
    def _validate_phone(self, data):
        if 'phone' not in data:
            return True
        
        phone = data['phone']
        return phone.isdigit() and len(phone) == 10
```

## 安全分析

### 安全漏洞扫描

#### Bandit配置
```yaml
# .bandit
[bandit]
exclude_dirs = tests,docs,build
skips = B101,B601

[bandit.assert_used]
skips = ['*_test.py', 'test_*.py']

[bandit.call_checks]
blacklist_calls = subprocess.Popen,subprocess.call,subprocess.run

[bandit.imports]
skips = hashlib,uuid
```

#### 安全漏洞示例
```python
# SQL注入漏洞
import sqlite3

# 不安全的代码
def get_user(user_id):
    conn = sqlite3.connect('database.db')
    cursor = conn.cursor()
    # SQL注入风险
    query = f"SELECT * FROM users WHERE id = {user_id}"
    cursor.execute(query)
    return cursor.fetchone()

# 安全的代码
def get_user_safe(user_id):
    conn = sqlite3.connect('database.db')
    cursor = conn.cursor()
    # 使用参数化查询
    query = "SELECT * FROM users WHERE id = ?"
    cursor.execute(query, (user_id,))
    return cursor.fetchone()

# 硬编码密钥漏洞
import os

# 不安全的代码
def send_email(to, subject, body):
    api_key = "sk-1234567890abcdef"  # 硬编码密钥
    # 发送邮件逻辑
    pass

# 安全的代码
def send_email_safe(to, subject, body):
    api_key = os.getenv('EMAIL_API_KEY')
    if not api_key:
        raise ValueError("Email API key not configured")
    # 发送邮件逻辑
    pass

# 不安全的反序列化
import pickle

# 不安全的代码
def load_user_data(data):
    # 反序列化漏洞风险
    user = pickle.loads(data)
    return user

# 安全的代码
import json

def load_user_data_safe(data):
    # 使用JSON反序列化
    user = json.loads(data)
    return user
```

#### 安全检查规则
```python
# 自定义安全检查规则
import ast
import bandit
from bandit.core import issue

class HardcodedPasswordCheck(bandit.plugins.BasePlugin):
    def __init__(self):
        self.patterns = [
            r'password\s*=\s*["\'][^"\']+["\']',
            r'secret\s*=\s*["\'][^"\']+["\']',
            r'key\s*=\s*["\'][^"\']+["\']',
            r'token\s*=\s*["\'][^"\']+["\']',
        ]
    
    def test(self, context, node):
        if isinstance(node, ast.Assign):
            for target in node.targets:
                if isinstance(target, ast.Name):
                    var_name = target.id.lower()
                    if any(pattern in var_name for pattern in ['password', 'secret', 'key', 'token']):
                        if isinstance(node.value, ast.Constant):
                            value = node.value.value
                            if isinstance(value, str) and len(value) > 0:
                                return bandit.Issue(
                                    severity=bandit.HIGH,
                                    confidence=bandit.MEDIUM,
                                    text=f"Hardcoded {var_name} detected",
                                    lineno=node.lineno
                                )
        return None
```

### 依赖安全分析

#### Safety配置
```python
# requirements.txt
requests==2.28.1
django==4.1.0
numpy==1.21.0
```

```bash
# 运行安全扫描
safety check --json --output safety-report.json

# 检查特定文件
safety check --file requirements.txt

# 忽略特定漏洞
safety check --ignore 12345,67890
```

#### 依赖安全检查脚本
```python
#!/usr/bin/env python3
import subprocess
import json
import sys
from pathlib import Path

class DependencySecurityChecker:
    def __init__(self, requirements_file="requirements.txt"):
        self.requirements_file = Path(requirements_file)
        self.vulnerabilities = []
    
    def check_safety(self):
        """使用safety检查依赖漏洞"""
        try:
            result = subprocess.run(
                ["safety", "check", "--json", "--file", str(self.requirements_file)],
                capture_output=True,
                text=True,
                check=True
            )
            self.vulnerabilities = json.loads(result.stdout)
            return len(self.vulnerabilities) == 0
        except subprocess.CalledProcessError as e:
            print(f"Safety check failed: {e}")
            return False
        except json.JSONDecodeError as e:
            print(f"Failed to parse safety output: {e}")
            return False
    
    def check_bandit(self):
        """使用bandit检查代码安全问题"""
        try:
            result = subprocess.run(
                ["bandit", "-r", ".", "-f", "json"],
                capture_output=True,
                text=True,
                check=True
            )
            bandit_results = json.loads(result.stdout)
            return bandit_results
        except subprocess.CalledProcessError as e:
            print(f"Bandit check failed: {e}")
            return None
    
    def generate_report(self):
        """生成安全报告"""
        report = {
            "dependencies": {
                "file": str(self.requirements_file),
                "vulnerabilities": self.vulnerabilities,
                "total": len(self.vulnerabilities)
            },
            "code_security": self.check_bandit()
        }
        
        return report
    
    def print_summary(self):
        """打印安全检查摘要"""
        if not self.requirements_file.exists():
            print(f"Requirements file {self.requirements_file} not found")
            return
        
        print("=== Dependency Security Check ===")
        if self.check_safety():
            print("✅ No vulnerabilities found")
        else:
            print(f"❌ Found {len(self.vulnerabilities)} vulnerabilities")
            for vuln in self.vulnerabilities:
                print(f"  - {vuln['package']}=={vuln['version']}: {vuln['advisory']}")
        
        print("\n=== Code Security Check ===")
        bandit_results = self.check_bandit()
        if bandit_results:
            issues = bandit_results.get("results", [])
            if not issues:
                print("✅ No security issues found")
            else:
                print(f"❌ Found {len(issues)} security issues")
                for issue in issues[:5]:  # 只显示前5个
                    print(f"  - {issue['test_name']}: {issue['issue_text']}")

if __name__ == "__main__":
    checker = DependencySecurityChecker()
    checker.print_summary()
    
    # 生成详细报告
    report = checker.generate_report()
    with open("security-report.json", "w") as f:
        json.dump(report, f, indent=2)
```

## 性能分析

### CPU性能分析

#### cProfile使用
```python
import cProfile
import pstats
import io
from functools import wraps

def profile_function(func):
    """函数性能分析装饰器"""
    @wraps(func)
    def wrapper(*args, **kwargs):
        pr = cProfile.Profile()
        pr.enable()
        result = func(*args, **kwargs)
        pr.disable()
        
        # 输出分析结果
        s = io.StringIO()
        ps = pstats.Stats(pr, stream=s).sort_stats('cumulative')
        ps.print_stats(10)  # 显示前10个最耗时的函数
        
        print(f"Profile for {func.__name__}:")
        print(s.getvalue())
        
        return result
    return wrapper

# 使用示例
@profile_function
def fibonacci(n):
    if n <= 1:
        return n
    return fibonacci(n-1) + fibonacci(n-2)

# 批量性能分析
def profile_multiple_functions():
    """分析多个函数的性能"""
    functions_to_profile = [
        (fibonacci, 30),
        (sum, list(range(1000000))),
        (sorted, list(range(10000, 0, -1)))
    ]
    
    for func, args in functions_to_profile:
        if isinstance(args, (list, tuple)):
            result = func(*args)
        else:
            result = func(args)
        print(f"{func.__name__} result: {result}")
```

#### 行级性能分析
```python
# line_profiler使用
# 安装: pip install line_profiler

# 在函数上添加 @profile 装饰器
@profile
def process_data(data):
    """处理数据的函数"""
    result = []
    for i, item in enumerate(data):
        # 处理每个项目
        processed = item * 2
        result.append(processed)
    
    # 排序结果
    result.sort()
    
    # 计算总和
    total = sum(result)
    
    return total

# 运行行级分析
# kernprof -l -v script.py
```

### 内存分析

#### memory_profiler使用
```python
import memory_profiler
import psutil
import os

@memory_profiler.profile
def memory_intensive_function():
    """内存密集型函数"""
    data = []
    for i in range(100000):
        data.append([0] * 1000)  # 创建大量数据
    return len(data)

# 内存使用监控
class MemoryMonitor:
    def __init__(self):
        self.process = psutil.Process(os.getpid())
    
    def get_memory_usage(self):
        """获取当前内存使用情况"""
        memory_info = self.process.memory_info()
        return {
            'rss': memory_info.rss / 1024 / 1024,  # MB
            'vms': memory_info.vms / 1024 / 1024,  # MB
            'percent': self.process.memory_percent()
        }
    
    def monitor_function(self, func):
        """监控函数的内存使用"""
        def wrapper(*args, **kwargs):
            start_memory = self.get_memory_usage()
            result = func(*args, **kwargs)
            end_memory = self.get_memory_usage()
            
            print(f"Memory usage for {func.__name__}:")
            print(f"  Start: {start_memory['rss']:.2f} MB")
            print(f"  End: {end_memory['rss']:.2f} MB")
            print(f"  Peak: {end_memory['rss'] - start_memory['rss']:.2f} MB")
            
            return result
        return wrapper

# 使用示例
monitor = MemoryMonitor()

@monitor.monitor_function
def create_large_list():
    return [i for i in range(1000000)]
```

### 算法复杂度分析

#### 时间复杂度分析
```python
import time
import random
import matplotlib.pyplot as plt
from functools import wraps

def time_complexity_analysis(func, sizes, trials=3):
    """分析函数的时间复杂度"""
    times = []
    
    for size in sizes:
        trial_times = []
        
        for _ in range(trials):
            # 生成测试数据
            data = random.sample(range(size * 10), size)
            
            # 测量执行时间
            start_time = time.perf_counter()
            func(data)
            end_time = time.perf_counter()
            
            trial_times.append(end_time - start_time)
        
        avg_time = sum(trial_times) / len(trial_times)
        times.append(avg_time)
    
    return sizes, times

# 测试不同算法的复杂度
def linear_search(arr, target):
    """线性搜索 - O(n)"""
    for i, item in enumerate(arr):
        if item == target:
            return i
    return -1

def binary_search(arr, target):
    """二分搜索 - O(log n)"""
    left, right = 0, len(arr) - 1
    arr.sort()  # 确保数组已排序
    
    while left <= right:
        mid = (left + right) // 2
        if arr[mid] == target:
            return mid
        elif arr[mid] < target:
            left = mid + 1
        else:
            right = mid - 1
    
    return -1

def bubble_sort(arr):
    """冒泡排序 - O(n²)"""
    n = len(arr)
    for i in range(n):
        for j in range(0, n - i - 1):
            if arr[j] > arr[j + 1]:
                arr[j], arr[j + 1] = arr[j + 1], arr[j]
    return arr

# 复杂度分析示例
def analyze_algorithms():
    sizes = [100, 500, 1000, 2000, 5000]
    
    # 分析线性搜索
    linear_sizes, linear_times = time_complexity_analysis(
        lambda arr: linear_search(arr, arr[-1] if arr else -1),
        sizes
    )
    
    # 分析二分搜索
    binary_sizes, binary_times = time_complexity_analysis(
        lambda arr: binary_search(arr, arr[-1] if arr else -1),
        sizes
    )
    
    # 绘制结果
    plt.figure(figsize=(12, 8))
    
    plt.subplot(2, 2, 1)
    plt.plot(linear_sizes, linear_times, 'b-o', label='Linear Search')
    plt.xlabel('Input Size')
    plt.ylabel('Time (seconds)')
    plt.title('Linear Search Complexity')
    plt.legend()
    
    plt.subplot(2, 2, 2)
    plt.plot(binary_sizes, binary_times, 'r-o', label='Binary Search')
    plt.xlabel('Input Size')
    plt.ylabel('Time (seconds)')
    plt.title('Binary Search Complexity')
    plt.legend()
    
    plt.tight_layout()
    plt.show()
```

## 依赖分析

### 依赖关系分析

#### 模块依赖分析
```python
import ast
import importlib.util
from pathlib import Path
from collections import defaultdict, deque
import networkx as nx
import matplotlib.pyplot as plt

class DependencyAnalyzer:
    def __init__(self, project_root):
        self.project_root = Path(project_root)
        self.dependencies = defaultdict(set)
        self.import_graph = nx.DiGraph()
    
    def analyze_file(self, file_path):
        """分析单个Python文件的依赖"""
        with open(file_path, 'r', encoding='utf-8') as f:
            content = f.read()
        
        try:
            tree = ast.parse(content)
        except SyntaxError:
            return set()
        
        imports = set()
        
        for node in ast.walk(tree):
            if isinstance(node, ast.Import):
                for alias in node.names:
                    imports.add(alias.name)
            elif isinstance(node, ast.ImportFrom):
                if node.module:
                    imports.add(node.module)
        
        return imports
    
    def analyze_project(self):
        """分析整个项目的依赖关系"""
        python_files = list(self.project_root.rglob('*.py'))
        
        for file_path in python_files:
            if '__pycache__' in str(file_path):
                continue
            
            relative_path = file_path.relative_to(self.project_root)
            module_name = str(relative_path.with_suffix('')).replace('/', '.')
            
            imports = self.analyze_file(file_path)
            self.dependencies[module_name] = imports
            
            # 添加到依赖图
            self.import_graph.add_node(module_name)
            for imp in imports:
                self.import_graph.add_edge(module_name, imp)
        
        return self.dependencies
    
    def find_circular_dependencies(self):
        """查找循环依赖"""
        try:
            cycles = list(nx.simple_cycles(self.impo
