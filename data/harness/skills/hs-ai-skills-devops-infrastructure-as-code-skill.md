---
disable-model-invocation: true
name: hs-ai-skills-devops-infrastructure-as-code-skill
description: "基础设施即代码技能｜当设计基础设施即代码时，管理云资源，自动化部署，版本控制基础设施。验证Terraform配置，优化CloudFormation模板，和最佳实践。"
metadata:
  tags: "基础设施即代码技能,ai-skills,devops,infrastructure-as-code,skill,md,当设计基础设施即代码时,管理云资源,自动化部署,版本控制基础设施,验证terraform配置,优化cloudformation模板,和最佳实践"
  category: "ai-skills"
---

# 基础设施即代码技能

## 概述
基础设施即代码（IaC）是现代DevOps实践的核心。手动管理基础设施容易出错且不可重复，而IaC提供了自动化、版本控制和一致性。在实施IaC前需要理解核心概念和最佳实践。

**核心原则**: 好的IaC应该声明式、幂等性、可测试、可重用。坏的IaC会导致资源浪费、配置漂移和安全风险。

## 何时使用

**始终:**
- 设计云基础设施时
- 自动化资源部署时
- 版本控制基础设施时
- 实现环境一致性时
- 管理多环境配置时
- 优化资源成本时

**触发短语:**
- "基础设施即代码"
- "Terraform配置"
- "CloudFormation模板"
- "Ansible自动化"
- "Kubernetes清单"
- "基础设施自动化"

## 基础设施即代码功能

### 资源管理
- 云资源声明式定义
- 资源依赖关系管理
- 资源生命周期控制
- 资源标签和分类
- 资源成本优化

### 配置管理
- 环境配置标准化
- 配置参数化
- 配置验证和测试
- 配置版本控制
- 配置漂移检测

### 自动化部署
- 基础设施自动部署
- 滚动更新和回滚
- 蓝绿部署支持
- 金丝雀发布
- 灾难恢复自动化

### 监控合规
- 资源状态监控
- 合规性检查
- 安全策略验证
- 成本监控分析
- 性能指标收集

## 常见IaC问题

### 配置漂移问题
```
问题:
手动修改导致配置不一致

错误示例:
- 直接在控制台修改资源
- 跳过IaC直接操作
- 忘记更新配置文件
- 环境间配置差异

解决方案:
1. 禁用控制台直接访问
2. 实施配置漂移检测
3. 建立变更审批流程
4. 定期同步配置状态
```

### 资源依赖混乱
```
问题:
资源依赖关系不清晰

错误示例:
- 循环依赖
- 隐式依赖
- 依赖顺序错误
- 缺少依赖声明

解决方案:
1. 明确声明依赖关系
2. 使用依赖图分析
3. 分层设计资源
4. 避免循环依赖
```

### 状态管理问题
```
问题:
状态文件管理不当

错误示例:
- 状态文件丢失
- 状态文件冲突
- 敏感信息泄露
- 状态文件未备份

解决方案:
1. 使用远程状态存储
2. 实施状态锁定机制
3. 加密敏感状态信息
4. 定期备份状态文件
```

### 安全配置问题
```
问题:
安全策略配置不当

错误示例:
- 过度开放权限
- 硬编码密钥
- 网络配置错误
- 缺少安全扫描

解决方案:
1. 实施最小权限原则
2. 使用密钥管理服务
3. 配置网络安全组
4. 集成安全扫描工具
```

## 代码实现示例

### Terraform分析器
```python
import json
import re
import os
from pathlib import Path
from typing import List, Dict, Any, Optional, Set
from dataclasses import dataclass
from enum import Enum
import hcl2

class ResourceType(Enum):
    """资源类型"""
    COMPUTE = "compute"
    NETWORK = "network"
    STORAGE = "storage"
    DATABASE = "database"
    SECURITY = "security"
    MONITORING = "monitoring"

class Severity(Enum):
    """问题严重程度"""
    CRITICAL = "critical"
    HIGH = "high"
    MEDIUM = "medium"
    LOW = "low"

@dataclass
class TerraformResource:
    """Terraform资源"""
    type: str
    name: str
    config: Dict[str, Any]
    dependencies: Set[str]
    issues: List[str]

@dataclass
class TerraformIssue:
    """Terraform问题"""
    severity: Severity
    type: str
    resource: str
    message: str
    suggestion: str
    line: Optional[int] = None

class TerraformAnalyzer:
    def __init__(self, workspace_path: str):
        self.workspace_path = Path(workspace_path)
        self.resources: List[TerraformResource] = []
        self.issues: List[TerraformIssue] = []
        self.variables: Dict[str, Any] = {}
        self.outputs: Dict[str, Any] = {}
        
    def analyze_infrastructure(self) -> Dict[str, Any]:
        """分析基础设施代码"""
        try:
            # 扫描Terraform文件
            self._scan_terraform_files()
            
            # 解析资源配置
            self._parse_resources()
            
            # 分析资源依赖
            self._analyze_dependencies()
            
            # 检查安全配置
            self._check_security()
            
            # 检查最佳实践
            self._check_best_practices()
            
            # 分析成本优化
            self._analyze_cost_optimization()
            
            # 生成分析报告
            return self._generate_report()
            
        except Exception as e:
            return {'error': f'分析失败: {e}'}
    
    def _scan_terraform_files(self) -> None:
        """扫描Terraform文件"""
        tf_files = []
        
        # 扫描.tf文件
        tf_files.extend(self.workspace_path.glob('*.tf'))
        tf_files.extend(self.workspace_path.glob('**/*.tf'))
        
        if not tf_files:
            self.issues.append(TerraformIssue(
                severity=Severity.HIGH,
                type='structure',
                resource='',
                message='未找到Terraform配置文件',
                suggestion='创建main.tf、variables.tf等配置文件'
            ))
        
        for tf_file in tf_files:
            self._parse_terraform_file(tf_file)
    
    def _parse_terraform_file(self, tf_file: Path) -> None:
        """解析Terraform文件"""
        try:
            with open(tf_file, 'r', encoding='utf-8') as f:
                content = f.read()
            
            # 解析HCL内容
            try:
                parsed = hcl2.loads(content)
            except Exception as e:
                self.issues.append(TerraformIssue(
                    severity=Severity.CRITICAL,
                    type='syntax',
                    resource=str(tf_file),
                    message=f'HCL语法错误: {e}',
                    suggestion='检查HCL语法和缩进'
                ))
                return
            
            # 解析不同区块
            if 'resource' in parsed:
                self._parse_resource_block(parsed['resource'], str(tf_file))
            
            if 'variable' in parsed:
                self._parse_variable_block(parsed['variable'])
            
            if 'output' in parsed:
                self._parse_output_block(parsed['output'])
            
            if 'provider' in parsed:
                self._parse_provider_block(parsed['provider'])
            
            if 'module' in parsed:
                self._parse_module_block(parsed['module'], str(tf_file))
        
        except Exception as e:
            self.issues.append(TerraformIssue(
                severity=Severity.MEDIUM,
                type='file_error',
                resource=str(tf_file),
                message=f'文件解析失败: {e}',
                suggestion='检查文件格式和编码'
            ))
    
    def _parse_resource_block(self, resources: Dict[str, Any], file_path: str) -> None:
        """解析资源区块"""
        for resource_type, resource_configs in resources.items():
            for resource_name, resource_config in resource_configs.items():
                resource = TerraformResource(
                    type=resource_type,
                    name=resource_name,
                    config=resource_config,
                    dependencies=set(),
                    issues=[]
                )
                
                # 分析资源配置
                self._analyze_resource_config(resource)
                
                self.resources.append(resource)
    
    def _parse_variable_block(self, variables: Dict[str, Any]) -> None:
        """解析变量区块"""
        for var_name, var_config in variables.items():
            self.variables[var_name] = var_config
    
    def _parse_output_block(self, outputs: Dict[str, Any]) -> None:
        """解析输出区块"""
        for output_name, output_config in outputs.items():
            self.outputs[output_name] = output_config
    
    def _parse_provider_block(self, providers: Dict[str, Any]) -> None:
        """解析提供商区块"""
        # 分析提供商配置
        for provider_name, provider_config in providers.items():
            self._analyze_provider_config(provider_name, provider_config)
    
    def _parse_module_block(self, modules: Dict[str, Any], file_path: str) -> None:
        """解析模块区块"""
        for module_name, module_config in modules.items():
            self._analyze_module_config(module_name, module_config, file_path)
    
    def _analyze_resource_config(self, resource: TerraformResource) -> None:
        """分析资源配置"""
        resource_type = resource.type
        config = resource.config
        
        # 安全检查
        self._check_resource_security(resource)
        
        # 最佳实践检查
        self._check_resource_best_practices(resource)
        
        # 依赖关系检查
        self._extract_resource_dependencies(resource)
        
        # 成本优化检查
        self._check_resource_cost_optimization(resource)
    
    def _check_resource_security(self, resource: TerraformResource) -> None:
        """检查资源安全配置"""
        resource_type = resource.type
        config = resource.config
        
        # 检查网络安全
        if resource_type in ['aws_security_group', 'azurerm_network_security_group']:
            self._check_security_group_security(resource)
        
        # 检查存储安全
        elif resource_type in ['aws_s3_bucket', 'azurerm_storage_account']:
            self._check_storage_security(resource)
        
        # 检查计算安全
        elif resource_type in ['aws_instance', 'azurerm_virtual_machine']:
            self._check_compute_security(resource)
        
        # 检查数据库安全
        elif resource_type in ['aws_rds_instance', 'azurerm_sql_database']:
            self._check_database_security(resource)
    
    def _check_security_group_security(self, resource: TerraformResource) -> None:
        """检查安全组安全配置"""
        config = resource.config
        
        # 检查是否开放所有端口
        if 'ingress' in config:
            for rule in config['ingress']:
                if rule.get('cidr_blocks') == ['0.0.0.0/0']:
                    from_port = rule.get('from_port', 0)
                    to_port = rule.get('to_port', 65535)
                    
                    if from_port == 0 and to_port == 65535:
                        resource.issues.append('开放所有端口到公网')
                        self.issues.append(TerraformIssue(
                            severity=Severity.CRITICAL,
                            type='security',
                            resource=resource.name,
                            message='安全组开放所有端口到公网',
                            suggestion='限制端口范围和源IP'
                        ))
                    elif from_port == 22 or from_port == 3389:
                        resource.issues.append('管理端口开放到公网')
                        self.issues.append(TerraformIssue(
                            severity=Severity.HIGH,
                            type='security',
                            resource=resource.name,
                            message='管理端口开放到公网',
                            suggestion='限制SSH/RDP访问源IP'
                        ))
        
        # 检查是否缺少出站规则
        if 'egress' not in config:
            resource.issues.append('缺少出站规则')
            self.issues.append(TerraformIssue(
                severity=Severity.MEDIUM,
                type='security',
                resource=resource.name,
                message='安全组缺少出站规则',
                suggestion='明确配置出站流量规则'
            ))
    
    def _check_storage_security(self, resource: TerraformResource) -> None:
        """检查存储安全配置"""
        config = resource.config
        
        # 检查S3桶公共访问
        if resource.type == 'aws_s3_bucket':
            if 'acl' in config and config['acl'] in ['public-read', 'public-read-write']:
                resource.issues.append('S3桶设置为公共访问')
                self.issues.append(TerraformIssue(
                    severity=Severity.CRITICAL,
                    type='security',
                    resource=resource.name,
                    message='S3桶设置为公共访问',
                    suggestion='使用私有访问或预签名URL'
                ))
            
            # 检查加密配置
            if 'server_side_encryption_configuration' not in config:
                resource.issues.append('S3桶未启用加密')
                self.issues.append(TerraformIssue(
                    severity=Severity.MEDIUM,
                    type='security',
                    resource=resource.name,
                    message='S3桶未启用服务器端加密',
                    suggestion='启用S3默认加密'
                ))
            
            # 检查版本控制
            if 'versioning' not in config:
                resource.issues.append('S3桶未启用版本控制')
                self.issues.append(TerraformIssue(
                    severity=Severity.LOW,
                    type='reliability',
                    resource=resource.name,
                    message='S3桶未启用版本控制',
                    suggestion='启用S3版本防止意外删除'
                ))
    
    def _check_compute_security(self, resource: TerraformResource) -> None:
        """检查计算资源安全配置"""
        config = resource.config
        
        # 检查AMI/镜像
        if resource.type == 'aws_instance':
            if 'ami' in config:
                ami = config['ami']
                if isinstance(ami, str) and not ami.startswith('ami-'):
                    resource.issues.append('使用非标准AMI')
                    self.issues.append(TerraformIssue(
                        severity=Severity.MEDIUM,
                        type='security',
                        resource=resource.name,
                        message='使用非标准AMI',
                        suggestion='使用官方或经过验证的AMI'
                    ))
        
        # 检查密钥对
        if 'key_name' in config:
            key_name = config['key_name']
            if isinstance(key_name, str) and 'default' in key_name.lower():
                resource.issues.append('使用默认密钥对')
                self.issues.append(TerraformIssue(
                    severity=Severity.MEDIUM,
                    type='security',
                    resource=resource.name,
                    message='使用默认密钥对',
                    suggestion '创建专用的SSH密钥对'
                ))
    
    def _check_database_security(self, resource: TerraformResource) -> None:
        """检查数据库安全配置"""
        config = resource.config
        
        # 检查存储加密
        if 'storage_encrypted' not in config or not config['storage_encrypted']:
            resource.issues.append('数据库未启用存储加密')
            self.issues.append(TerraformIssue(
                severity=Severity.HIGH,
                type='security',
                resource=resource.name,
                message='数据库未启用存储加密',
                suggestion='启用数据库存储加密'
            ))
        
        # 检查备份配置
        if 'backup_retention_period' not in config or config['backup_retention_period'] == 0:
            resource.issues.append('数据库未启用备份')
            self.issues.append(TerraformIssue(
                severity=Severity.MEDIUM,
                type='reliability',
                resource=resource.name,
                message='数据库未启用自动备份',
                suggestion='配置自动备份策略'
            ))
        
        # 检查公开访问
        if 'publicly_accessible' in config and config['publicly_accessible']:
            resource.issues.append('数据库公开访问')
            self.issues.append(TerraformIssue(
                severity=Severity.CRITICAL,
                type='security',
                resource=resource.name,
                message='数据库允许公开访问',
                suggestion='禁用数据库公开访问'
            ))
    
    def _check_resource_best_practices(self, resource: TerraformResource) -> None:
        """检查资源最佳实践"""
        resource_type = resource.type
        config = resource.config
        
        # 检查标签
        if 'tags' not in config:
            resource.issues.append('资源缺少标签')
            self.issues.append(TerraformIssue(
                severity=Severity.LOW,
                type='best_practice',
                resource=resource.name,
                message='资源缺少标签',
                suggestion='添加Name、Environment等标签'
            ))
        else:
            tags = config['tags']
            if isinstance(tags, dict):
                if 'Name' not in tags:
                    resource.issues.append('资源缺少Name标签')
                    self.issues.append(TerraformIssue(
                        severity=Severity.LOW,
                        type='best_practice',
                        resource=resource.name,
                        message='资源缺少Name标签',
                        suggestion='添加Name标签便于识别'
                    ))
        
        # 检查资源命名
        if not re.match(r'^[a-z0-9_-]+$', resource.name):
            resource.issues.append('资源命名不规范')
            self.issues.append(TerraformIssue(
                severity=Severity.LOW,
                type='best_practice',
                resource=resource.name,
                message='资源命名不规范',
                suggestion='使用小写字母、数字、下划线和连字符'
            ))
    
    def _extract_resource_dependencies(self, resource: TerraformResource) -> None:
        """提取资源依赖关系"""
        config = resource.config
        
        # 查找资源引用
        content = str(config)
        
        # 查找${resource.type.resource_name.attr}模式
        dependency_pattern = r'\$\{([^}]+)\}'
        matches = re.findall(dependency_pattern, content)
        
        for match in matches:
            parts = match.split('.')
            if len(parts) >= 2 and parts[0] in ['resource', 'data', 'module']:
                if parts[0] == 'resource' and len(parts) >= 3:
                    ref_type = parts[1]
                    ref_name = parts[2]
                    resource.dependencies.add(f"{ref_type}.{ref_name}")
        
        # 查找implicit依赖
        self._find_implicit_dependencies(resource)
    
    def _find_implicit_dependencies(self, resource: TerraformResource) -> None:
        """查找隐式依赖"""
        resource_type = resource.type
        config = resource.config
        
        # 常见的隐式依赖关系
        implicit_deps = {
            'aws_instance': ['aws_subnet', 'aws_security_group', 'aws_key_pair'],
            'aws_rds_instance': ['aws_subnet', 'aws_security_group'],
            'aws_ebs_volume': ['aws_instance'],
            'aws_lb': ['aws_subnet', 'aws_security_group']
        }
        
        if resource_type in implicit_deps:
            for dep_type in implicit_deps[resource_type]:
                # 检查是否存在该类型的资源
                for other_resource in self.resources:
                    if other_resource.type == dep_type:
                        resource.dependencies.add(f"{dep_type}.{other_resource.name}")
    
    def _check_resource_cost_optimization(self, resource: TerraformResource) -> None:
        """检查资源成本优化"""
        resource_type = resource.type
        config = resource.config
        
        # 检查实例类型优化
        if resource_type == 'aws_instance':
            instance_type = config.get('instance_type', '')
            if instance_type in ['t2.micro', 't2.small']:
                resource.issues.append('使用较老的实例类型')
                self.issues.append(TerraformIssue(
                    severity=Severity.LOW,
                    type='cost',
                    resource=resource.name,
                    message='使用较老的实例类型',
                    suggestion='考虑升级到t3或更新类型'
                ))
        
        # 检查存储优化
        elif resource_type == 'aws_ebs_volume':
            volume_type = config.get('type', 'gp2')
            if volume_type == 'gp2':
                resource.issues.append('使用较老的存储类型')
                self.issues.append(TerraformIssue(
                    severity=Severity.LOW,
                    type='cost',
                    resource=resource.name,
                    message='使用gp2存储类型',
                    suggestion='考虑升级到gp3存储类型'
                ))
    
    def _analyze_dependencies(self) -> None:
        """分析资源依赖关系"""
        # 检查循环依赖
        self._check_circular_dependencies()
        
        # 检查依赖顺序
        self._check_dependency_order()
        
        # 检查缺失依赖
        self._check_missing_dependencies()
    
    def _check_circular_dependencies(self) -> None:
        """检查循环依赖"""
        # 构建依赖图
        dependency_graph = {}
        for resource in self.resources:
            dependency_graph[resource.name] = resource.dependencies
        
        # 检测循环
        visited = set()
        rec_stack = set()
        
        def has_cycle(node):
            visited.add(node)
            rec_stack.add(node)
            
            for neighbor in dependency_graph.get(node, []):
                if neighbor not in visited:
                    if has_cycle(neighbor):
                        return True
                elif neighbor in rec_stack:
                    return True
            
            rec_stack.remove(node)
            return False
        
        for resource in self.resources:
            if resource.name not in visited:
                if has_cycle(resource.name):
                    self.issues.append(TerraformIssue(
                        severity=Severity.HIGH,
                        type='dependency',
                        resource=resource.name,
                        message='检测到循环依赖',
                        suggestion='重新设计资源依赖关系'
                    ))
    
    def _check_dependency_order(self) -> None:
        """检查依赖顺序"""
        # 这里可以实现依赖顺序检查逻辑
        pass
    
    def _check_missing_dependencies(self) -> None:
        """检查缺失依赖"""
        for resource in self.resources:
            for dep in resource.dependencies:
                dep_parts = dep.split('.')
             
