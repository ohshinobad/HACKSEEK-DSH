---
disable-model-invocation: true
name: hs-ai-skills-devops-infrastructure-analyzer-skill
description: "基础设施分析器技能｜当分析基础设施时，检查系统架构，优化资源配置，审查安全策略。验证基础设施配置，分析性能瓶颈，和最佳实践。"
metadata:
  tags: "基础设施分析器技能,ai-skills,devops,infrastructure-analyzer,skill,md,当分析基础设施时,检查系统架构,优化资源配置,审查安全策略,验证基础设施配置,分析性能瓶颈,和最佳实践"
  category: "ai-skills"
---

# 基础设施分析器技能

## 概述
好的基础设施可以扩展。糟糕的基础设施在扩展时会崩溃。在问题级联之前分析。需要建立完善的基础设施分析和优化机制。

**核心原则**: 好的基础设施可以扩展。糟糕的基础设施在扩展时会崩溃。在问题级联之前分析。

## 何时使用

**始终:**
- 规划基础设施
- 为增长扩展
- 性能瓶颈调查
- 灾难恢复规划
- 成本优化分析
- 安全架构审查

**触发短语:**
- "分析基础设施架构"
- "优化资源配置"
- "检查基础设施安全"
- "基础设施性能问题"
- "灾难恢复计划"
- "基础设施成本分析"

## 基础设施分析功能

### 架构分析
- 系统拓扑检查
- 组件依赖分析
- 扩展性评估
- 可用性分析
- 容错能力检查

### 性能分析
- 资源使用监控
- 瓶颈识别
- 负载均衡分析
- 网络性能检查
- 存储性能评估

### 安全分析
- 安全配置检查
- 访问控制审查
- 网络安全分析
- 数据保护检查
- 合规性验证

## 常见基础设施问题

### 单点故障
```
问题:
系统存在单点故障风险

后果:
- 服务中断
- 数据丢失
- 业务影响
- 声誉损失

解决方案:
- 实现高可用架构
- 添加冗余组件
- 设置故障转移
- 建立监控告警
```

### 资源配置不当
```
问题:
资源配置不合理

后果:
- 性能瓶颈
- 资源浪费
- 成本增加
- 扩展困难

解决方案:
- 容量规划
- 自动扩缩容
- 资源监控
- 成本优化
```

### 安全配置缺陷
```
问题:
安全配置存在漏洞

后果:
- 数据泄露
- 系统入侵
- 合规违规
- 法律风险

解决方案:
- 安全审计
- 配置加固
- 访问控制
- 监控告警
```

## 基础设施优化策略

### 高可用设计
```
冗余架构:
- 多区域部署
- 负载均衡
- 故障转移
- 健康检查

容错机制:
- 断路器模式
- 重试机制
- 降级策略
- 熔断保护
```

### 性能优化
```
资源优化:
- 垂直扩展
- 水平扩展
- 缓存策略
- CDN加速

网络优化:
- 带宽规划
- 延迟优化
- 负载分布
- 流量管理
```

## 代码实现示例

### 基础设施配置分析器
```python
import json
import yaml
from typing import Dict, List, Any, Optional
from dataclasses import dataclass
from enum import Enum
import boto3
import requests

class InfrastructureType(Enum):
    AWS = "aws"
    AZURE = "azure"
    GCP = "gcp"
    ON_PREMISE = "on_premise"
    HYBRID = "hybrid"

@dataclass
class InfrastructureComponent:
    """基础设施组件"""
    name: str
    type: str
    region: str
    configuration: Dict[str, Any]
    dependencies: List[str]
    metrics: Dict[str, Any]

@dataclass
class SecurityIssue:
    """安全问题"""
    severity: str
    component: str
    description: str
    recommendation: str

class InfrastructureAnalyzer:
    """基础设施分析器"""
    
    def __init__(self, infrastructure_type: InfrastructureType):
        self.infrastructure_type = infrastructure_type
        self.components = []
        self.security_issues = []
        self.performance_metrics = {}
        self.cost_analysis = {}
        
    def analyze_infrastructure(self, config_path: str = None) -> Dict[str, Any]:
        """分析基础设施"""
        # 加载配置
        if config_path:
            config = self._load_configuration(config_path)
        else:
            config = self._fetch_cloud_configuration()
        
        # 分析组件
        self.components = self._extract_components(config)
        
        # 分析依赖关系
        dependency_analysis = self._analyze_dependencies(self.components)
        
        # 分析安全性
        security_analysis = self._analyze_security(self.components)
        
        # 分析性能
        performance_analysis = self._analyze_performance(self.components)
        
        # 分析成本
        cost_analysis = self._analyze_costs(self.components)
        
        # 分析可用性
        availability_analysis = self._analyze_availability(self.components)
        
        return {
            'infrastructure_type': self.infrastructure_type.value,
            'components_count': len(self.components),
            'dependency_analysis': dependency_analysis,
            'security_analysis': security_analysis,
            'performance_analysis': performance_analysis,
            'cost_analysis': cost_analysis,
            'availability_analysis': availability_analysis,
            'recommendations': self._generate_recommendations()
        }
    
    def _load_configuration(self, config_path: str) -> Dict[str, Any]:
        """加载配置文件"""
        try:
            with open(config_path, 'r', encoding='utf-8') as f:
                if config_path.endswith('.yaml') or config_path.endswith('.yml'):
                    return yaml.safe_load(f)
                elif config_path.endswith('.json'):
                    return json.load(f)
                else:
                    raise ValueError("不支持的配置文件格式")
        except Exception as e:
            print(f"加载配置文件失败: {str(e)}")
            return {}
    
    def _fetch_cloud_configuration(self) -> Dict[str, Any]:
        """从云服务获取配置"""
        if self.infrastructure_type == InfrastructureType.AWS:
            return self._fetch_aws_configuration()
        elif self.infrastructure_type == InfrastructureType.AZURE:
            return self._fetch_azure_configuration()
        elif self.infrastructure_type == InfrastructureType.GCP:
            return self._fetch_gcp_configuration()
        else:
            return {}
    
    def _fetch_aws_configuration(self) -> Dict[str, Any]:
        """获取AWS配置"""
        try:
            session = boto3.Session()
            ec2 = session.client('ec2')
            rds = session.client('rds')
            elb = session.client('elbv2')
            
            config = {
                'ec2_instances': self._get_ec2_instances(ec2),
                'rds_instances': self._get_rds_instances(rds),
                'load_balancers': self._get_load_balancers(elb),
                'vpcs': self._get_vpcs(ec2)
            }
            
            return config
        except Exception as e:
            print(f"获取AWS配置失败: {str(e)}")
            return {}
    
    def _get_ec2_instances(self, ec2_client) -> List[Dict[str, Any]]:
        """获取EC2实例"""
        instances = []
        try:
            response = ec2_client.describe_instances()
            for reservation in response['Reservations']:
                for instance in reservation['Instances']:
                    instances.append({
                        'id': instance['InstanceId'],
                        'type': instance['InstanceType'],
                        'state': instance['State']['Name'],
                        'region': instance['Placement']['AvailabilityZone'],
                        'security_groups': [sg['GroupId'] for sg in instance['SecurityGroups']],
                        'tags': {tag['Key']: tag['Value'] for tag in instance.get('Tags', [])}
                    })
        except Exception as e:
            print(f"获取EC2实例失败: {str(e)}")
        
        return instances
    
    def _get_rds_instances(self, rds_client) -> List[Dict[str, Any]]:
        """获取RDS实例"""
        instances = []
        try:
            response = rds_client.describe_db_instances()
            for instance in response['DBInstances']:
                instances.append({
                    'id': instance['DBInstanceIdentifier'],
                    'engine': instance['Engine'],
                    'status': instance['DBInstanceStatus'],
                    'instance_class': instance['DBInstanceClass'],
                    'multi_az': instance.get('MultiAZ', False),
                    'storage_type': instance.get('StorageType', 'standard')
                })
        except Exception as e:
            print(f"获取RDS实例失败: {str(e)}")
        
        return instances
    
    def _get_load_balancers(self, elb_client) -> List[Dict[str, Any]]:
        """获取负载均衡器"""
        load_balancers = []
        try:
            response = elb_client.describe_load_balancers()
            for lb in response['LoadBalancers']:
                load_balancers.append({
                    'name': lb['LoadBalancerArn'],
                    'type': lb['Type'],
                    'state': lb['State']['Code'],
                    'scheme': lb['Scheme'],
                    'vpc_id': lb['VpcId']
                })
        except Exception as e:
            print(f"获取负载均衡器失败: {str(e)}")
        
        return load_balancers
    
    def _get_vpcs(self, ec2_client) -> List[Dict[str, Any]]:
        """获取VPC"""
        vpcs = []
        try:
            response = ec2_client.describe_vpcs()
            for vpc in response['Vpcs']:
                vpcs.append({
                    'id': vpc['VpcId'],
                    'cidr': vpc['CidrBlock'],
                    'state': vpc['State'],
                    'is_default': vpc['IsDefault']
                })
        except Exception as e:
            print(f"获取VPC失败: {str(e)}")
        
        return vpcs
    
    def _extract_components(self, config: Dict[str, Any]) -> List[InfrastructureComponent]:
        """提取基础设施组件"""
        components = []
        
        # 提取EC2实例
        for instance in config.get('ec2_instances', []):
            component = InfrastructureComponent(
                name=instance['id'],
                type='EC2',
                region=instance['region'],
                configuration=instance,
                dependencies=self._extract_instance_dependencies(instance),
                metrics={}
            )
            components.append(component)
        
        # 提取RDS实例
        for instance in config.get('rds_instances', []):
            component = InfrastructureComponent(
                name=instance['id'],
                type='RDS',
                region=instance.get('region', 'unknown'),
                configuration=instance,
                dependencies=[],
                metrics={}
            )
            components.append(component)
        
        # 提取负载均衡器
        for lb in config.get('load_balancers', []):
            component = InfrastructureComponent(
                name=lb['name'],
                type='LoadBalancer',
                region=lb.get('region', 'unknown'),
                configuration=lb,
                dependencies=[],
                metrics={}
            )
            components.append(component)
        
        return components
    
    def _extract_instance_dependencies(self, instance: Dict[str, Any]) -> List[str]:
        """提取实例依赖关系"""
        dependencies = []
        
        # 检查安全组依赖
        for sg_id in instance.get('security_groups', []):
            dependencies.append(f"SecurityGroup:{sg_id}")
        
        # 检查子网依赖
        if 'SubnetId' in instance:
            dependencies.append(f"Subnet:{instance['SubnetId']}")
        
        return dependencies
    
    def _analyze_dependencies(self, components: List[InfrastructureComponent]) -> Dict[str, Any]:
        """分析依赖关系"""
        dependency_graph = {}
        single_points_of_failure = []
        circular_dependencies = []
        
        # 构建依赖图
        for component in components:
            dependency_graph[component.name] = component.dependencies
        
        # 检查单点故障
        dependency_counts = {}
        for dependencies in dependency_graph.values():
            for dep in dependencies:
                dependency_counts[dep] = dependency_counts.get(dep, 0) + 1
        
        # 找出被多个组件依赖的关键组件
        for dep, count in dependency_counts.items():
            if count > 3:  # 被3个以上组件依赖
                single_points_of_failure.append({
                    'component': dep,
                    'dependent_count': count,
                    'risk_level': 'high'
                })
        
        # 检查循环依赖（简化版）
        visited = set()
        recursion_stack = set()
        
        def has_circular_dependency(component: str) -> bool:
            if component in recursion_stack:
                return True
            if component in visited:
                return False
            
            visited.add(component)
            recursion_stack.add(component)
            
            for dep in dependency_graph.get(component, []):
                if has_circular_dependency(dep):
                    return True
            
            recursion_stack.remove(component)
            return False
        
        for component in dependency_graph:
            if has_circular_dependency(component):
                circular_dependencies.append(component)
        
        return {
            'dependency_graph': dependency_graph,
            'single_points_of_failure': single_points_of_failure,
            'circular_dependencies': circular_dependencies,
            'total_dependencies': len(dependency_counts)
        }
    
    def _analyze_security(self, components: List[InfrastructureComponent]) -> Dict[str, Any]:
        """分析安全性"""
        security_issues = []
        
        for component in components:
            if component.type == 'EC2':
                issues = self._analyze_ec2_security(component)
                security_issues.extend(issues)
            elif component.type == 'RDS':
                issues = self._analyze_rds_security(component)
                security_issues.extend(issues)
        
        # 按严重程度分类
        critical_issues = [issue for issue in security_issues if issue.severity == 'critical']
        high_issues = [issue for issue in security_issues if issue.severity == 'high']
        medium_issues = [issue for issue in security_issues if issue.severity == 'medium']
        low_issues = [issue for issue in security_issues if issue.severity == 'low']
        
        return {
            'total_issues': len(security_issues),
            'critical_issues': len(critical_issues),
            'high_issues': len(high_issues),
            'medium_issues': len(medium_issues),
            'low_issues': len(low_issues),
            'issues_by_component': self._group_issues_by_component(security_issues),
            'security_score': self._calculate_security_score(security_issues)
        }
    
    def _analyze_ec2_security(self, component: InfrastructureComponent) -> List[SecurityIssue]:
        """分析EC2安全性"""
        issues = []
        config = component.configuration
        
        # 检查安全组配置
        security_groups = config.get('security_groups', [])
        if len(security_groups) == 0:
            issues.append(SecurityIssue(
                severity='high',
                component=component.name,
                description='EC2实例没有配置安全组',
                recommendation='为实例配置适当的安全组'
            ))
        
        # 检查公开端口
        if config.get('public_ip'):
            issues.append(SecurityIssue(
                severity='medium',
                component=component.name,
                description='EC2实例具有公开IP地址',
                recommendation='确保只有必要的服务公开访问'
            ))
        
        # 检查IAM角色
        if not config.get('iam_instance_profile'):
            issues.append(SecurityIssue(
                severity='medium',
                component=component.name,
                description='EC2实例没有配置IAM角色',
                recommendation='为实例配置适当的IAM角色以限制权限'
            ))
        
        return issues
    
    def _analyze_rds_security(self, component: InfrastructureComponent) -> List[SecurityIssue]:
        """分析RDS安全性"""
        issues = []
        config = component.configuration
        
        # 检查多可用区
        if not config.get('multi_az', False):
            issues.append(SecurityIssue(
                severity='high',
                component=component.name,
                description='RDS实例未启用多可用区',
                recommendation='启用多可用区以提高可用性'
            ))
        
        # 检查加密
        if not config.get('storage_encrypted', False):
            issues.append(SecurityIssue(
                severity='high',
                component=component.name,
                description='RDS实例未启用存储加密',
                recommendation='启用存储加密以保护数据'
            ))
        
        # 检查公开访问
        if config.get('publicly_accessible', False):
            issues.append(SecurityIssue(
                severity='critical',
                component=component.name,
                description='RDS实例允许公开访问',
                recommendation='禁用公开访问，只允许VPC内部访问'
            ))
        
        return issues
    
    def _analyze_performance(self, components: List[InfrastructureComponent]) -> Dict[str, Any]:
        """分析性能"""
        performance_issues = []
        bottlenecks = []
        
        for component in components:
            if component.type == 'EC2':
                issues = self._analyze_ec2_performance(component)
                performance_issues.extend(issues)
            elif component.type == 'RDS':
                issues = self._analyze_rds_performance(component)
                performance_issues.extend(issues)
        
        # 识别性能瓶颈
        bottleneck_types = {}
        for issue in performance_issues:
            issue_type = issue.description.split(':')[0]
            bottleneck_types[issue_type] = bottleneck_types.get(issue_type, 0) + 1
        
        return {
            'total_issues': len(performance_issues),
            'bottleneck_types': bottleneck_types,
            'performance_score': self._calculate_performance_score(performance_issues),
            'recommendations': [issue.recommendation for issue in performance_issues]
        }
    
    def _analyze_ec2_performance(self, component: InfrastructureComponent) -> List[SecurityIssue]:
        """分析EC2性能"""
        issues = []
        config = component.configuration
        
        # 检查实例类型
        instance_type = config.get('type', '')
        if instance_type.startswith('t2.'):
            issues.append(SecurityIssue(
                severity='medium',
                component=component.name,
                description='EC2实例类型: 使用了突发性能实例',
                recommendation='考虑使用更稳定的实例类型以保证性能'
            ))
        
        # 检查状态
        state = config.get('state', '')
        if state != 'running':
            issues.append(SecurityIssue(
                severity='low',
                component=component.name,
                description=f'EC2实例状态: {state}',
                recommendation='确保实例处于运行状态'
            ))
        
        return issues
    
    def _analyze_rds_performance(self, component: InfrastructureComponent) -> List[SecurityIssue]:
        """分析RDS性能"""
        issues = []
        config = component.configuration
        
        # 检查实例类型
        instance_class = config.get('instance_class', '')
        if instance_class in ['db.t2.micro', 'db.t2.small']:
            issues.append(SecurityIssue(
                severity='medium',
                component=component.name,
                description='RDS实例类型: 使用了小规格实例',
                recommendation='根据工作负载选择合适的实例规格'
            ))
        
        # 检查存储类型
        storage_type = config.get('storage_type', 'standard')
        if storage_type == 'standard':
            issues.append(SecurityIssue(
                severity='medium',
                component=component.name,
                description='RDS存储类型: 使用了标准存储',
                recommendation='考虑使用SSD存储以提高I/O性能'
            ))
        
        return issues
    
    def _analyze_costs(self, components: List[InfrastructureComponent]) -> Dict[str, Any]:
        """分析成本"""
        cost_breakdown = {}
        total_estimated_cost = 0
        
        for component in components:
            if component.type == 'EC2':
                cost = self._estimate_ec2_cost(component)
            elif component.type == 'RDS':
                cost = self._estimate_rds_cost(component)
            else:
                cost = 0
            
            cost_breakdown[component.name] = cost
            total_estimated_cost += cost
        
        # 成本优化建议
        optimization_suggestions = self._generate_cost_optimization_suggestions(components)
        
        return {
            'total_estimated_cost': total_estimated_cost,
            'cost_breakdown': cost_breakdown,
            'optimization_suggestions': optimization_suggestions,
            'cost_efficiency_score': self._calculate_cost_efficiency(components)
        }
    
    def _estimate_ec2_cost(self, component: InfrastructureComponent) -> float:
        """估算EC2成本"""
        instance_type = component.configuration.get('type', '')
        # 简化的成本估算，实际应该使用AWS定价API
        cost_map = {
            't2.micro': 0.0116,
            't2.small': 0.023,
            't2.medium': 0.046,
            't3.micro': 0.0104,
            't3.small': 0.0208,
            't3.medium': 0.0416,
            'm5.large': 0.096,
            'm5.xlarge': 0.192,
            'c5.large': 0.085,
            'c5.xlarge': 0.17
        }
        
        return cost_map.get(instance_type, 0.1) * 24 * 30  # 月成本估算
    
    def _estimate_rds_cost(self, component: InfrastructureComponent) -> float:
        """估算RDS成本"""
        instance_class = component.configuration.get('instance_class', '')
        # 简化的成本估算
        
