---
disable-model-invocation: true
name: hs-ai-skills-cloud-native-docker-containerization-reference
description: "Docker容器化参考文档｜# Docker容器化参考文档"
metadata:
  tags: "docker容器化参考文档,ai-skills,cloud-native,docker-containerization,reference,md"
  category: "ai-skills"
---

# Docker容器化参考文档

## Docker容器化概述

### 什么是Docker容器化
Docker容器化是一种轻量级的虚拟化技术，通过将应用程序及其依赖项打包到容器中，实现应用的快速部署、扩展和管理。Docker容器基于操作系统级别的虚拟化，共享主机内核，相比传统虚拟机具有更小的资源开销和更快的启动速度。容器化技术已成为现代云原生应用开发的核心基础设施。

### 主要优势
- **环境一致性**: 确保开发、测试、生产环境的一致性
- **快速部署**: 容器启动时间通常在秒级，大大提升部署效率
- **资源隔离**: 提供CPU、内存、网络、存储等资源的隔离
- **可移植性**: 容器可以在任何支持Docker的环境中运行
- **版本管理**: 支持镜像的版本控制和回滚
- **微服务支持**: 天然适合微服务架构的部署和管理

## Docker容器化核心

### Docker容器引擎
```python
# docker_containerizer.py
import os
import json
import yaml
import time
import uuid
import logging
import threading
import queue
import hashlib
import subprocess
import docker
from typing import Dict, List, Any, Optional, Union, Callable, Type
from dataclasses import dataclass, field, asdict
from enum import Enum
from datetime import datetime, timedelta
from collections import defaultdict, Counter
from concurrent.futures import ThreadPoolExecutor
import requests
import tarfile
import tempfile
import shutil

class ContainerStatus(Enum):
    """容器状态枚举"""
    CREATED = "created"
    RUNNING = "running"
    PAUSED = "paused"
    RESTARTING = "restarting"
    REMOVING = "removing"
    EXITED = "exited"
    DEAD = "dead"

class BuildStrategy(Enum):
    """构建策略枚举"""
    SINGLE_STAGE = "single_stage"
    MULTI_STAGE = "multi_stage"
    PARALLEL = "parallel"
    CUSTOM = "custom"

@dataclass
class ContainerImage:
    """容器镜像"""
    image_id: str
    name: str
    tag: str
    size_bytes: int
    created_at: datetime
    author: str = ""
    architecture: str = "amd64"
    os: str = "linux"
    layers: List[str] = field(default_factory=list)
    labels: Dict[str, str] = field(default_factory=dict)
    environment: Dict[str, str] = field(default_factory=dict)
    exposed_ports: List[str] = field(default_factory=list)
    volumes: List[str] = field(default_factory=list)
    working_dir: str = ""
    cmd: List[str] = field(default_factory=list)
    entrypoint: List[str] = field(default_factory=list)

@dataclass
class ContainerConfig:
    """容器配置"""
    container_id: str
    name: str
    image: str
    status: ContainerStatus
    created_at: datetime
    started_at: Optional[datetime]
    ports: Dict[str, Any] = field(default_factory=dict)
    volumes: Dict[str, Any] = field(default_factory=dict)
    environment: Dict[str, str] = field(default_factory=dict)
    restart_policy: str = "no"
    network_mode: str = "bridge"
    cpu_limit: Optional[float] = None
    memory_limit: Optional[str] = None
    labels: Dict[str, str] = field(default_factory=dict)
    health_check: Optional[Dict[str, Any]] = None

@dataclass
class BuildContext:
    """构建上下文"""
    context_id: str
    dockerfile_path: str
    build_context_path: str
    build_args: Dict[str, str] = field(default_factory=dict)
    labels: Dict[str, str] = field(default_factory=dict)
    tags: List[str] = field(default_factory=list)
    target: Optional[str] = None
    no_cache: bool = False
    pull: bool = False
    rm: bool = True

@dataclass
class NetworkConfig:
    """网络配置"""
    network_id: str
    name: str
    driver: str = "bridge"
    subnet: Optional[str] = None
    gateway: Optional[str] = None
    ip_range: Optional[str] = None
    internal: bool = False
    enable_ipv6: bool = False
    labels: Dict[str, str] = field(default_factory=dict)

class DockerfileGenerator:
    """Dockerfile生成器"""
    
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.instructions = []
    
    def add_from(self, base_image: str, as_name: str = None):
        """添加FROM指令"""
        instruction = f"FROM {base_image}"
        if as_name:
            instruction += f" AS {as_name}"
        self.instructions.append(instruction)
    
    def add_workdir(self, path: str):
        """添加WORKDIR指令"""
        self.instructions.append(f"WORKDIR {path}")
    
    def add_copy(self, source: str, destination: str, from_stage: str = None):
        """添加COPY指令"""
        instruction = f"COPY {source} {destination}"
        if from_stage:
            instruction = f"COPY --from={from_stage} {source} {destination}"
        self.instructions.append(instruction)
    
    def add_add(self, source: str, destination: str):
        """添加ADD指令"""
        self.instructions.append(f"ADD {source} {destination}")
    
    def add_run(self, command: Union[str, List[str]], shell: bool = True):
        """添加RUN指令"""
        if isinstance(command, list):
            command_str = " && ".join(command)
        else:
            command_str = command
        
        if shell:
            self.instructions.append(f"RUN {command_str}")
        else:
            self.instructions.append(f"RUN {command_str}")
    
    def add_env(self, key: str, value: str):
        """添加ENV指令"""
        self.instructions.append(f"ENV {key}={value}")
    
    def add_expose(self, port: Union[int, str]):
        """添加EXPOSE指令"""
        self.instructions.append(f"EXPOSE {port}")
    
    def add_user(self, user: str):
        """添加USER指令"""
        self.instructions.append(f"USER {user}")
    
    def add_volume(self, path: str):
        """添加VOLUME指令"""
        self.instructions.append(f"VOLUME {path}")
    
    def add_cmd(self, command: Union[str, List[str]]):
        """添加CMD指令"""
        if isinstance(command, list):
            cmd_str = json.dumps(command)
        else:
            cmd_str = f'"{command}"'
        self.instructions.append(f"CMD {cmd_str}")
    
    def add_entrypoint(self, command: Union[str, List[str]]):
        """添加ENTRYPOINT指令"""
        if isinstance(command, list):
            entrypoint_str = json.dumps(command)
        else:
            entrypoint_str = f'"{command}"'
        self.instructions.append(f"ENTRYPOINT {entrypoint_str}")
    
    def add_label(self, key: str, value: str):
        """添加LABEL指令"""
        self.instructions.append(f"LABEL {key}={value}")
    
    def add_arg(self, key: str, default_value: str = None):
        """添加ARG指令"""
        if default_value:
            self.instructions.append(f"ARG {key}={default_value}")
        else:
            self.instructions.append(f"ARG {key}")
    
    def add_healthcheck(self, command: str, interval: str = None, timeout: str = None, 
                       retries: int = None, start_period: str = None):
        """添加HEALTHCHECK指令"""
        instruction = f"HEALTHCHECK CMD {command}"
        
        options = []
        if interval:
            options.append(f"--interval={interval}")
        if timeout:
            options.append(f"--timeout={timeout}")
        if retries:
            options.append(f"--retries={retries}")
        if start_period:
            options.append(f"--start-period={start_period}")
        
        if options:
            instruction = f"HEALTHCHECK {' '.join(options)} CMD {command}"
        
        self.instructions.append(instruction)
    
    def generate_dockerfile(self) -> str:
        """生成Dockerfile内容"""
        return "\n".join(self.instructions)
    
    def save_dockerfile(self, file_path: str):
        """保存Dockerfile到文件"""
        dockerfile_content = self.generate_dockerfile()
        
        with open(file_path, 'w') as f:
            f.write(dockerfile_content)
        
        self.logger.info(f"Dockerfile已保存到: {file_path}")

class DockerBuilder:
    """Docker构建器"""
    
    def __init__(self, docker_client=None):
        self.docker_client = docker_client or docker.from_env()
        self.logger = logging.getLogger(__name__)
    
    def build_image(self, build_context: BuildContext) -> ContainerImage:
        """构建镜像"""
        try:
            self.logger.info(f"开始构建镜像: {build_context.tags}")
            
            # 准备构建参数
            build_params = {
                'path': build_context.build_context_path,
                'dockerfile': build_context.dockerfile_path,
                'tag': ','.join(build_context.tags),
                'buildargs': build_context.build_args,
                'labels': build_context.labels,
                'nocache': build_context.no_cache,
                'pull': build_context.pull,
                'rm': build_context.rm
            }
            
            if build_context.target:
                build_params['target'] = build_context.target
            
            # 构建镜像
            image, build_logs = self.docker_client.images.build(**build_params)
            
            # 解析构建日志
            for log in build_logs:
                if 'stream' in log:
                    self.logger.info(log['stream'].strip())
            
            # 创建镜像对象
            container_image = ContainerImage(
                image_id=image.id,
                name=image.tags[0] if image.tags else "",
                tag=image.tags[0].split(':')[-1] if image.tags else "",
                size_bytes=image.attrs['Size'],
                created_at=datetime.strptime(image.attrs['Created'][:-4], '%Y-%m-%dT%H:%M:%S'),
                author=image.attrs.get('Author', ''),
                architecture=image.attrs.get('Architecture', 'amd64'),
                os=image.attrs.get('Os', 'linux'),
                layers=[layer['Id'] for layer in image.attrs.get('RootFS', {}).get('Layers', [])],
                labels=image.attrs.get('Config', {}).get('Labels', {}),
                environment=image.attrs.get('Config', {}).get('Env', []),
                exposed_ports=list(image.attrs.get('Config', {}).get('ExposedPorts', {}).keys()),
                volumes=list(image.attrs.get('Config', {}).get('Volumes', {}).keys()),
                working_dir=image.attrs.get('Config', {}).get('WorkingDir', ''),
                cmd=image.attrs.get('Config', {}).get('Cmd', []),
                entrypoint=image.attrs.get('Config', {}).get('Entrypoint', [])
            )
            
            self.logger.info(f"镜像构建完成: {container_image.name}")
            return container_image
        
        except Exception as e:
            self.logger.error(f"构建镜像失败: {e}")
            raise
    
    def build_multi_architecture(self, build_context: BuildContext, platforms: List[str]) -> List[ContainerImage]:
        """构建多架构镜像"""
        images = []
        
        try:
            for platform in platforms:
                self.logger.info(f"构建 {platform} 架构镜像")
                
                # 设置平台特定的构建参数
                platform_build_context = BuildContext(
                    context_id=str(uuid.uuid4()),
                    dockerfile_path=build_context.dockerfile_path,
                    build_context_path=build_context.build_context_path,
                    build_args=build_context.build_args.copy(),
                    labels=build_context.labels.copy(),
                    tags=[f"{tag}-{platform}" for tag in build_context.tags],
                    target=build_context.target,
                    no_cache=build_context.no_cache,
                    pull=build_context.pull,
                    rm=build_context.rm
                )
                
                # 添加平台特定的构建参数
                platform_build_context.build_args['TARGETPLATFORM'] = platform
                
                # 构建镜像
                image = self.build_image(platform_build_context)
                images.append(image)
            
            self.logger.info(f"多架构镜像构建完成，共 {len(images)} 个")
            return images
        
        except Exception as e:
            self.logger.error(f"构建多架构镜像失败: {e}")
            raise
    
    def push_image(self, image: ContainerImage, registry: str = None) -> bool:
        """推送镜像"""
        try:
            self.logger.info(f"推送镜像: {image.name}")
            
            # 构建完整的镜像名称
            full_image_name = image.name
            if registry:
                full_image_name = f"{registry}/{image.name}"
            
            # 推送镜像
            push_logs = self.docker_client.images.push(full_image_name, tag=image.tag)
            
            # 解析推送日志
            for log in push_logs:
                if 'status' in log:
                    self.logger.info(log['status'])
            
            self.logger.info(f"镜像推送完成: {full_image_name}")
            return True
        
        except Exception as e:
            self.logger.error(f"推送镜像失败: {e}")
            return False
    
    def pull_image(self, image_name: str, tag: str = "latest") -> ContainerImage:
        """拉取镜像"""
        try:
            self.logger.info(f"拉取镜像: {image_name}:{tag}")
            
            # 拉取镜像
            image = self.docker_client.images.pull(image_name, tag=tag)
            
            # 创建镜像对象
            container_image = ContainerImage(
                image_id=image.id,
                name=f"{image_name}:{tag}",
                tag=tag,
                size_bytes=image.attrs['Size'],
                created_at=datetime.strptime(image.attrs['Created'][:-4], '%Y-%m-%dT%H:%M:%S'),
                author=image.attrs.get('Author', ''),
                architecture=image.attrs.get('Architecture', 'amd64'),
                os=image.attrs.get('Os', 'linux'),
                layers=[layer['Id'] for layer in image.attrs.get('RootFS', {}).get('Layers', [])],
                labels=image.attrs.get('Config', {}).get('Labels', {}),
                environment=image.attrs.get('Config', {}).get('Env', []),
                exposed_ports=list(image.attrs.get('Config', {}).get('ExposedPorts', {}).keys()),
                volumes=list(image.attrs.get('Config', {}).get('Volumes', {}).keys()),
                working_dir=image.attrs.get('Config', {}).get('WorkingDir', ''),
                cmd=image.attrs.get('Config', {}).get('Cmd', []),
                entrypoint=image.attrs.get('Config', {}).get('Entrypoint', [])
            )
            
            self.logger.info(f"镜像拉取完成: {image_name}:{tag}")
            return container_image
        
        except Exception as e:
            self.logger.error(f"拉取镜像失败: {e}")
            raise

class ContainerManager:
    """容器管理器"""
    
    def __init__(self, docker_client=None):
        self.docker_client = docker_client or docker.from_env()
        self.logger = logging.getLogger(__name__)
        self.containers = {}
    
    def create_container(self, image: str, name: str, **kwargs) -> ContainerConfig:
        """创建容器"""
        try:
            self.logger.info(f"创建容器: {name}")
            
            # 准备容器参数
            container_params = {
                'image': image,
                'name': name,
                'detach': True,
                'environment': kwargs.get('environment', {}),
                'ports': kwargs.get('ports', {}),
                'volumes': kwargs.get('volumes', {}),
                'restart_policy': kwargs.get('restart_policy', {'Name': 'no'}),
                'network_mode': kwargs.get('network_mode', 'bridge'),
                'labels': kwargs.get('labels', {})
            }
            
            # 添加资源限制
            if kwargs.get('cpu_limit'):
                container_params['nano_cpus'] = int(kwargs['cpu_limit'] * 1e9)
            
            if kwargs.get('memory_limit'):
                container_params['mem_limit'] = kwargs['memory_limit']
            
            # 添加健康检查
            if kwargs.get('health_check'):
                container_params['healthcheck'] = kwargs['health_check']
            
            # 创建容器
            container = self.docker_client.containers.create(**container_params)
            
            # 创建容器配置对象
            container_config = ContainerConfig(
                container_id=container.id,
                name=name,
                image=image,
                status=ContainerStatus.CREATED,
                created_at=datetime.now(),
                started_at=None,
                ports=container_params['ports'],
                volumes=container_params['volumes'],
                environment=container_params['environment'],
                restart_policy=container_params['restart_policy']['Name'],
                network_mode=container_params['network_mode'],
                cpu_limit=kwargs.get('cpu_limit'),
                memory_limit=kwargs.get('memory_limit'),
                labels=container_params['labels'],
                health_check=kwargs.get('health_check')
            )
            
            self.containers[container.id] = container_config
            self.logger.info(f"容器创建完成: {name}")
            
            return container_config
        
        except Exception as e:
            self.logger.error(f"创建容器失败: {e}")
            raise
    
    def start_container(self, container_id: str) -> bool:
        """启动容器"""
        try:
            container = self.docker_client.containers.get(container_id)
            container.start()
            
            # 更新容器状态
            if container_id in self.containers:
                self.containers[container_id].status = ContainerStatus.RUNNING
                self.containers[container_id].started_at = datetime.now()
            
            self.logger.info(f"容器启动成功: {container_id}")
            return True
        
        except Exception as e:
            self.logger.error(f"启动容器失败: {e}")
            return False
    
    def stop_container(self, container_id: str, timeout: int = 10) -> bool:
        """停止容器"""
        try:
            container = self.docker_client.containers.get(container_id)
            container.stop(timeout=timeout)
            
            # 更新容器状态
            if container_id in self.containers:
                self.containers[container_id].status = ContainerStatus.EXITED
            
            self.logger.info(f"容器停止成功: {container_id}")
            return True
        
        except Exception as e:
            self.logger.error(f"停止容器失败: {e}")
            return False
    
    def restart_container(self, container_id: str, timeout: int = 10) -> bool:
        """重启容器"""
        try:
            container = self.docker_client.containers.get(container_id)
            container.restart(timeout=timeout)
            
            # 更新容器状态
            if container_id in self.containers:
                self.containers[container_id].status = ContainerStatus.RUNNING
                self.containers[container_id].started_at = datetime.now()
            
            self.logger.info(f"容器重启成功: {container_id}")
            return True
        
        except Exception as e:
            self.logger.error(f"重启容器失败: {e}")
            return False
    
    def remove_container(self, container_id: str, force: bool = False) -> bool:
        """删除容器"""
        try:
            container = self.docker_client.containers.get(container_id)
            container.remove(force=force)
            
            # 从内存中移除
            if container_id in self.containers:
                del self.containers[container_id]
            
            self.logger.info(f"容器删除成功: {container_id}")
            return True
        
        except Exception as e:
            self.logger.error(f"删除容器失败: {e}")
            return False
    
    def get_container_logs(self, container_id: str, tail: int = 100, follow: bool = False) -> str:
        """获取容器日志"""
        try:
            container = self.docker_client.containers.get(container_id)
            logs = container.logs(tail=tail, follow=follow)
            return logs.decode('utf-8')
        
        except Exception as e:
            self.logger.error(f"获取容器日志失败: {e}")
            return ""
    
    def get_container_stats(self, container_id: str) -> Dict[str, Any]:
        """获取容器统计信息"""
        try:
            container = self.docker_client.containers.get(container_id)
            stats = container.stats(stream=False)
            
            # 解析统计信息
            cpu_stats = stats.get('cpu_stats', {})
            precpu_stats = stats.get('precpu_stats', {})
            memory_stats = stats.get('memory_stats', {})
            
            # 计算CPU使用率
            cpu_delta = cpu_stats.get('cpu_usage', {}).get('total_usage', 0) - \
                       precpu_stats.get('cpu_usage', {}).get('total_usage', 0)
            system_cpu_delta =
