---
disable-model-invocation: true
name: hs-ai-skills-tools-docker-compose-reference
description: "Docker Compose配置器参考文档｜# Docker Compose配置器参考文档"
metadata:
  tags: "docker,compose配置器参考文档,ai-skills,tools,docker-compose,reference,md"
  category: "ai-skills"
---

# Docker Compose配置器参考文档

## Docker Compose配置器概述

### 什么是Docker Compose配置器
Docker Compose配置器是一个专门用于生成和管理Docker Compose配置文件的工具。该工具支持多种服务类型（Web应用、数据库、缓存、消息队列等），提供可视化配置界面、模板系统、环境管理、服务编排等功能，帮助开发者快速构建、部署和管理容器化应用程序。

### 主要功能
- **多服务支持**: 支持Web应用、数据库、缓存、消息队列等多种服务类型
- **可视化配置**: 提供直观的表单界面配置Docker Compose文件
- **模板系统**: 内置常用服务模板，快速生成配置
- **环境管理**: 支持多环境配置和部署
- **服务编排**: 提供服务依赖、扩展和负载均衡配置
- **安全配置**: 内置安全最佳实践和合规检查
- **资源管理**: 支持CPU、内存、磁盘等资源限制配置

## Docker Compose配置生成器

### 配置文件生成器
```python
# docker_compose_generator.py
import yaml
import json
from typing import Dict, List, Any, Optional, Union
from dataclasses import dataclass, asdict
from enum import Enum
from pathlib import Path
import logging

class ServiceType(Enum):
    WEB = "web"
    DATABASE = "database"
    CACHE = "cache"
    QUEUE = "queue"
    MONITORING = "monitoring"
    CUSTOM = "custom"

class NetworkMode(Enum):
    BRIDGE = "bridge"
    HOST = "host"
    NONE = "none"
    OVERLAY = "overlay"
    SERVICE = "service"
    CONTAINER = "container"

class RestartPolicy(Enum):
    NO = "no"
    ALWAYS = "always"
    ON_FAILURE = "on-failure"
    UNLESS_STOPPED = "unless-stopped"

@dataclass
class PortMapping:
    container_port: int
    host_port: Optional[int] = None
    protocol: str = "tcp"
    mode: Optional[str] = None

@dataclass
class VolumeMapping:
    source: str
    target: str
    type: str = "bind"  # bind, volume, tmpfs
    read_only: bool = False
    consistency: Optional[str] = None

@dataclass
class EnvironmentVariable:
    name: str
    value: str
    is_secret: bool = False

@dataclass
class HealthCheck:
    test: List[str]
    interval: Optional[str] = None
    timeout: Optional[str] = None
    retries: Optional[int] = None
    start_period: Optional[str] = None

@dataclass
class ResourceLimit:
    cpu_limit: Optional[str] = None
    cpu_reservation: Optional[str] = None
    memory_limit: Optional[str] = None
    memory_reservation: Optional[str] = None

@dataclass
class Service:
    name: str
    image: Optional[str] = None
    build: Optional[Dict[str, Any]] = None
    ports: List[PortMapping] = None
    volumes: List[VolumeMapping] = None
    environment: List[EnvironmentVariable] = None
    networks: List[str] = None
    depends_on: List[str] = None
    restart: RestartPolicy = RestartPolicy.NO
    health_check: Optional[HealthCheck] = None
    resources: Optional[ResourceLimit] = None
    user: Optional[str] = None
    working_dir: Optional[str] = None
    command: Optional[Union[str, List[str]]] = None
    entrypoint: Optional[Union[str, List[str]]] = None

@dataclass
class Network:
    name: str
    driver: str = "bridge"
    driver_opts: Dict[str, Any] = None
    ipam: Dict[str, Any] = None
    external: bool = False
    internal: bool = False

@dataclass
class Volume:
    name: str
    driver: str = "local"
    driver_opts: Dict[str, Any] = None
    external: bool = False
    labels: Dict[str, str] = None

@dataclass
class DockerComposeConfig:
    version: str = "3.8"
    services: List[Service] = None
    networks: Dict[str, Network] = None
    volumes: Dict[str, Volume] = None
    configs: Dict[str, Any] = None
    secrets: Dict[str, Any] = None

class DockerComposeGenerator:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.templates = self._load_templates()
    
    def _load_templates(self) -> Dict[ServiceType, Dict[str, Any]]:
        """加载服务模板"""
        return {
            ServiceType.WEB: {
                "nginx": {
                    "image": "nginx:latest",
                    "ports": [PortMapping(container_port=80, host_port=80)],
                    "volumes": [VolumeMapping(source="./nginx.conf", target="/etc/nginx/nginx.conf")],
                    "restart": RestartPolicy.UNLESS_STOPPED
                },
                "apache": {
                    "image": "httpd:latest",
                    "ports": [PortMapping(container_port=80, host_port=80)],
                    "volumes": [VolumeMapping(source="./html", target="/usr/local/apache2/htdocs")],
                    "restart": RestartPolicy.UNLESS_STOPPED
                },
                "node": {
                    "image": "node:16-alpine",
                    "ports": [PortMapping(container_port=3000, host_port=3000)],
                    "working_dir": "/app",
                    "volumes": [VolumeMapping(source="./app", target="/app")],
                    "command": "npm start",
                    "restart": RestartPolicy.UNLESS_STOPPED
                }
            },
            ServiceType.DATABASE: {
                "mysql": {
                    "image": "mysql:8.0",
                    "environment": [
                        EnvironmentVariable("MYSQL_ROOT_PASSWORD", "rootpassword"),
                        EnvironmentVariable("MYSQL_DATABASE", "myapp"),
                        EnvironmentVariable("MYSQL_USER", "user"),
                        EnvironmentVariable("MYSQL_PASSWORD", "password")
                    ],
                    "ports": [PortMapping(container_port=3306, host_port=3306)],
                    "volumes": [VolumeMapping(source="mysql_data", target="/var/lib/mysql", type="volume")],
                    "restart": RestartPolicy.UNLESS_STOPPED
                },
                "postgresql": {
                    "image": "postgres:13",
                    "environment": [
                        EnvironmentVariable("POSTGRES_DB", "myapp"),
                        EnvironmentVariable("POSTGRES_USER", "user"),
                        EnvironmentVariable("POSTGRES_PASSWORD", "password")
                    ],
                    "ports": [PortMapping(container_port=5432, host_port=5432)],
                    "volumes": [VolumeMapping(source="postgres_data", target="/var/lib/postgresql/data", type="volume")],
                    "restart": RestartPolicy.UNLESS_STOPPED
                },
                "mongodb": {
                    "image": "mongo:5.0",
                    "environment": [
                        EnvironmentVariable("MONGO_INITDB_ROOT_USERNAME", "admin"),
                        EnvironmentVariable("MONGO_INITDB_ROOT_PASSWORD", "password")
                    ],
                    "ports": [PortMapping(container_port=27017, host_port=27017)],
                    "volumes": [VolumeMapping(source="mongo_data", target="/data/db", type="volume")],
                    "restart": RestartPolicy.UNLESS_STOPPED
                }
            },
            ServiceType.CACHE: {
                "redis": {
                    "image": "redis:7-alpine",
                    "ports": [PortMapping(container_port=6379, host_port=6379)],
                    "volumes": [VolumeMapping(source="redis_data", target="/data", type="volume")],
                    "command": "redis-server --appendonly yes",
                    "restart": RestartPolicy.UNLESS_STOPPED
                },
                "memcached": {
                    "image": "memcached:1.6-alpine",
                    "ports": [PortMapping(container_port=11211, host_port=11211)],
                    "command": "memcached -m 64",
                    "restart": RestartPolicy.UNLESS_STOPPED
                }
            },
            ServiceType.QUEUE: {
                "rabbitmq": {
                    "image": "rabbitmq:3.9-management",
                    "environment": [
                        EnvironmentVariable("RABBITMQ_DEFAULT_USER", "admin"),
                        EnvironmentVariable("RABBITMQ_DEFAULT_PASS", "password")
                    ],
                    "ports": [
                        PortMapping(container_port=5672, host_port=5672),
                        PortMapping(container_port=15672, host_port=15672)
                    ],
                    "volumes": [VolumeMapping(source="rabbitmq_data", target="/var/lib/rabbitmq", type="volume")],
                    "restart": RestartPolicy.UNLESS_STOPPED
                },
                "kafka": {
                    "image": "confluentinc/cp-kafka:latest",
                    "environment": [
                        EnvironmentVariable("KAFKA_ZOOKEEPER_CONNECT", "zookeeper:2181"),
                        EnvironmentVariable("KAFKA_ADVERTISED_LISTENERS", "PLAINTEXT://localhost:9092"),
                        EnvironmentVariable("KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR", "1")
                    ],
                    "ports": [PortMapping(container_port=9092, host_port=9092)],
                    "depends_on": ["zookeeper"],
                    "restart": RestartPolicy.UNLESS_STOPPED
                }
            }
        }
    
    def create_service(self, service_type: ServiceType, template_name: str, 
                       service_name: str, **kwargs) -> Service:
        """创建服务"""
        if service_type not in self.templates:
            raise ValueError(f"不支持的服务类型: {service_type}")
        
        templates = self.templates[service_type]
        if template_name not in templates:
            raise ValueError(f"不存在的模板: {template_name}")
        
        template = templates[template_name]
        
        # 创建服务对象
        service = Service(
            name=service_name,
            image=template.get("image"),
            ports=template.get("ports", []),
            volumes=template.get("volumes", []),
            environment=template.get("environment", []),
            restart=template.get("restart", RestartPolicy.NO),
            **kwargs
        )
        
        return service
    
    def add_custom_service(self, service: Service):
        """添加自定义服务"""
        return service
    
    def create_network(self, name: str, driver: str = "bridge", 
                      external: bool = False, **kwargs) -> Network:
        """创建网络"""
        return Network(
            name=name,
            driver=driver,
            external=external,
            **kwargs
        )
    
    def create_volume(self, name: str, driver: str = "local", 
                     external: bool = False, **kwargs) -> Volume:
        """创建数据卷"""
        return Volume(
            name=name,
            driver=driver,
            external=external,
            **kwargs
        )
    
    def generate_compose_file(self, config: DockerComposeConfig, 
                            output_path: str = "docker-compose.yml") -> str:
        """生成Docker Compose文件"""
        compose_dict = {
            "version": config.version,
            "services": {}
        }
        
        # 转换服务
        for service in config.services or []:
            service_dict = self._service_to_dict(service)
            compose_dict["services"][service.name] = service_dict
        
        # 转换网络
        if config.networks:
            compose_dict["networks"] = {}
            for name, network in config.networks.items():
                network_dict = self._network_to_dict(network)
                compose_dict["networks"][name] = network_dict
        
        # 转换数据卷
        if config.volumes:
            compose_dict["volumes"] = {}
            for name, volume in config.volumes.items():
                volume_dict = self._volume_to_dict(volume)
                compose_dict["volumes"][name] = volume_dict
        
        # 生成YAML
        yaml_content = yaml.dump(compose_dict, default_flow_style=False, 
                               allow_unicode=True, sort_keys=False)
        
        # 保存文件
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write(yaml_content)
        
        self.logger.info(f"Docker Compose文件已生成: {output_path}")
        return yaml_content
    
    def _service_to_dict(self, service: Service) -> Dict[str, Any]:
        """将服务对象转换为字典"""
        service_dict = {}
        
        if service.image:
            service_dict["image"] = service.image
        
        if service.build:
            service_dict["build"] = service.build
        
        if service.ports:
            service_dict["ports"] = []
            for port in service.ports:
                port_mapping = f"{port.container_port}"
                if port.host_port:
                    port_mapping = f"{port.host_port}:{port_mapping}"
                if port.protocol != "tcp":
                    port_mapping += f"/{port.protocol}"
                if port.mode:
                    port_mapping += f":{port.mode}"
                service_dict["ports"].append(port_mapping)
        
        if service.volumes:
            service_dict["volumes"] = []
            for volume in service.volumes:
                volume_mapping = f"{volume.source}:{volume.target}"
                if volume.read_only:
                    volume_mapping += ":ro"
                service_dict["volumes"].append(volume_mapping)
        
        if service.environment:
            service_dict["environment"] = {}
            for env in service.environment:
                service_dict["environment"][env.name] = env.value
        
        if service.networks:
            service_dict["networks"] = service.networks
        
        if service.depends_on:
            service_dict["depends_on"] = service.depends_on
        
        if service.restart != RestartPolicy.NO:
            service_dict["restart"] = service.restart.value
        
        if service.health_check:
            health_dict = {
                "test": service.health_check.test
            }
            if service.health_check.interval:
                health_dict["interval"] = service.health_check.interval
            if service.health_check.timeout:
                health_dict["timeout"] = service.health_check.timeout
            if service.health_check.retries:
                health_dict["retries"] = service.health_check.retries
            if service.health_check.start_period:
                health_dict["start_period"] = service.health_check.start_period
            service_dict["healthcheck"] = health_dict
        
        if service.resources:
            deploy_dict = {}
            resources_dict = {}
            
            if service.resources.cpu_limit or service.resources.memory_limit:
                limits_dict = {}
                if service.resources.cpu_limit:
                    limits_dict["cpus"] = service.resources.cpu_limit
                if service.resources.memory_limit:
                    limits_dict["memory"] = service.resources.memory_limit
                resources_dict["limits"] = limits_dict
            
            if service.resources.cpu_reservation or service.resources.memory_reservation:
                reservations_dict = {}
                if service.resources.cpu_reservation:
                    reservations_dict["cpus"] = service.resources.cpu_reservation
                if service.resources.memory_reservation:
                    reservations_dict["memory"] = service.resources.memory_reservation
                resources_dict["reservations"] = reservations_dict
            
            if resources_dict:
                deploy_dict["resources"] = resources_dict
            
            if deploy_dict:
                service_dict["deploy"] = deploy_dict
        
        if service.user:
            service_dict["user"] = service.user
        
        if service.working_dir:
            service_dict["working_dir"] = service.working_dir
        
        if service.command:
            service_dict["command"] = service.command
        
        if service.entrypoint:
            service_dict["entrypoint"] = service.entrypoint
        
        return service_dict
    
    def _network_to_dict(self, network: Network) -> Dict[str, Any]:
        """将网络对象转换为字典"""
        network_dict = {
            "driver": network.driver
        }
        
        if network.driver_opts:
            network_dict["driver_opts"] = network.driver_opts
        
        if network.ipam:
            network_dict["ipam"] = network.ipam
        
        if network.external:
            network_dict["external"] = {"name": network.name}
        
        if network.internal:
            network_dict["internal"] = True
        
        return network_dict
    
    def _volume_to_dict(self, volume: Volume) -> Dict[str, Any]:
        """将数据卷对象转换为字典"""
        volume_dict = {
            "driver": volume.driver
        }
        
        if volume.driver_opts:
            volume_dict["driver_opts"] = volume.driver_opts
        
        if volume.external:
            volume_dict["external"] = {"name": volume.name}
        
        if volume.labels:
            volume_dict["labels"] = volume.labels
        
        return volume_dict
    
    def validate_config(self, config: DockerComposeConfig) -> List[str]:
        """验证配置"""
        errors = []
        
        # 验证服务
        service_names = set()
        for service in config.services or []:
            if not service.name:
                errors.append("服务名称不能为空")
                continue
            
            if service.name in service_names:
                errors.append(f"重复的服务名称: {service.name}")
            service_names.add(service.name)
            
            if not service.image and not service.build:
                errors.append(f"服务 {service.name} 必须指定image或build")
        
        # 验证依赖关系
        for service in config.services or []:
            if service.depends_on:
                for dep in service.depends_on:
                    if dep not in service_names:
                        errors.append(f"服务 {service.name} 依赖的服务 {dep} 不存在")
        
        # 验证网络
        for name, network in (config.networks or {}).items():
            if name != network.name and not network.external:
                errors.append(f"网络名称不一致: {name} vs {network.name}")
        
        # 验证数据卷
        for name, volume in (config.volumes or {}).items():
            if name != volume.name and not volume.external:
                errors.append(f"数据卷名称不一致: {name} vs {volume.name}")
        
        return errors

# 使用示例
generator = DockerComposeGenerator()

# 创建Web服务
web_service = generator.create_service(
    service_type=ServiceType.WEB,
    template_name="nginx",
    service_name="web"
)

# 创建数据库服务
db_service = generator.create_service(
    service_type=ServiceType.DATABASE,
    template_name="mysql",
    service_name="database"
)

# 创建缓存服务
cache_service = generator.create_service(
    service_type=ServiceType.CACHE,
    template_name="redis",
    service_name="cache"
)

# 创建自定义服务
custom_service = Service(
    name="app",
    build={"context": "./app", "dockerfile": "Dockerfile"},
    ports=[PortMapping(container_port=8000, host_port=8000)],
    volumes=[VolumeMapping(source="./app", target="/app")],
    environment=[
        EnvironmentVariable("DEBUG", "true"),
        EnvironmentVariable("DATABASE_URL", "mysql://user:password@database:3306/myapp")
    ],
    depends_on=["database", "cache"],
    restart=RestartPolicy.UNLESS_STOPPED,
    health_check=HealthCheck(
        test=["CMD", "curl", "-f", "http://localhost:8000/health"],
        interval="30s",
        timeout="10s",
        retries=3
    ),
    resources=ResourceLimit(
        cpu_limit="0.5",
        memory_limit="512M"
    )
)

# 创建网络
app_network = generator.create_network("app-network")
db_network = generator.create_network("db-network", driver="bridge")

# 创建数据卷
mysql_data = generator.create_volume("mysql_data")
redis_data = generator.create_volume("redis_data")

# 生成配置
config = DockerComposeConfig(
    version="3.8",
    services=[web_service, db_service, cache_service, custom_service],
    networks={
        "app-network": app_network,
        "db-network": db_network
    },
    volumes={
        "mysql_data": mysql_data,
        "redis_data": redis_data
    }
)

# 验证配置
errors = generator.validate_config(config)
if errors:
    print("配置错误:")
    for error in errors:
        print(f"  - {error}")
else:
    print("配置验证通过")

# 生成Docker Compose文件
generator.generate_compose_file(config, "docker-compose.yml")
print("Docker Compose文件已生成")
```

## 环境
