---
disable-model-invocation: true
name: hs-ai-skills-database-backup-recovery-skill
description: "备份与恢复技能｜当处理数据备份时，设计备份策略，实现自动备份，验证数据完整性。管理存储空间，制定恢复计划，和灾难恢复。"
metadata:
  tags: "备份与恢复技能,ai-skills,database,backup-recovery,skill,md,当处理数据备份时,设计备份策略,实现自动备份,验证数据完整性,管理存储空间,制定恢复计划,和灾难恢复"
  category: "ai-skills"
---

# 备份与恢复技能

## 概述
数据备份是数据安全的核心保障。不当的备份策略会导致数据丢失、恢复困难、业务中断。需要完善的备份策略和恢复机制。

**核心原则**: 好的备份策略应该数据完整、恢复快速、操作简单、成本合理。坏的备份策略会备份不完整、恢复失败、操作复杂、成本过高。

## 何时使用

**始终:**
- 生产环境数据保护
- 开发环境数据安全
- 数据迁移前准备
- 系统升级前保障
- 灾难恢复预案
- 合规性要求

**触发短语:**
- "备份与恢复"
- "数据备份策略"
- "自动备份实现"
- "数据恢复方案"
- "灾难恢复计划"
- "备份验证测试"

## 备份恢复功能

### 备份策略
- 全量备份
- 增量备份
- 差异备份
- 实时备份
- 定时备份

### 存储管理
- 本地存储
- 云端存储
- 混合存储
- 压缩存储
- 加密存储

### 恢复机制
- 完整恢复
- 部分恢复
- 时间点恢复
- 紧急恢复
- 自动恢复

### 监控告警
- 备份状态监控
- 存储空间监控
- 恢复测试监控
- 异常告警通知
- 性能指标监控

## 常见备份恢复问题

### 备份不完整
```
问题:
备份数据不完整，恢复时缺少关键数据

错误示例:
- 备份范围不全面
- 备份频率过低
- 备份验证不充分
- 备份存储空间不足

解决方案:
1. 制定全面的备份策略
2. 增加备份频率
3. 实施备份验证机制
4. 扩展存储空间
```

### 恢复失败
```
问题:
数据恢复失败，无法正常恢复业务

错误示例:
- 备份数据损坏
- 恢复流程不正确
- 恢复环境不匹配
- 缺少恢复测试

解决方案:
1. 定期验证备份完整性
2. 标准化恢复流程
3. 保持环境一致性
4. 定期进行恢复演练
```

### 性能问题
```
问题:
备份恢复性能差，影响业务正常运行

错误示例:
- 备份时间过长
- 恢复时间过长
- 占用系统资源过多
- 网络带宽不足

解决方案:
1. 优化备份策略
2. 使用增量备份
3. 合理安排备份时间
4. 优化网络配置
```

### 存储成本高
```
问题:
备份存储成本过高，超出预算

错误示例:
- 存储冗余过多
- 未使用压缩
- 存储层级不合理
- 数据保留策略不当

解决方案:
1. 实施存储分层
2. 使用数据压缩
3. 制定保留策略
4. 优化存储配置
```

## 代码实现示例

### 备份管理器
```python
import os
import json
import time
import hashlib
import zipfile
import shutil
from typing import Dict, Any, List, Optional, Tuple
from dataclasses import dataclass
from enum import Enum
from datetime import datetime, timedelta

class BackupType(Enum):
    """备份类型"""
    FULL = "full"
    INCREMENTAL = "incremental"
    DIFFERENTIAL = "differential"

class StorageType(Enum):
    """存储类型"""
    LOCAL = "local"
    CLOUD = "cloud"
    HYBRID = "hybrid"

class CompressionType(Enum):
    """压缩类型"""
    NONE = "none"
    ZIP = "zip"
    GZIP = "gzip"
    TAR = "tar"

@dataclass
class BackupConfig:
    """备份配置"""
    name: str
    source_path: str
    backup_type: BackupType
    storage_type: StorageType
    compression: CompressionType
    encryption: bool
    schedule: str
    retention_days: int
    max_backups: int

@dataclass
class BackupResult:
    """备份结果"""
    success: bool
    backup_id: str
    backup_type: BackupType
    file_count: int
    total_size: int
    compressed_size: int
    duration: float
    timestamp: datetime
    errors: List[str]

@dataclass
class RecoveryResult:
    """恢复结果"""
    success: bool
    backup_id: str
    recovered_files: List[str]
    failed_files: List[str]
    total_size: int
    duration: float
    timestamp: datetime
    errors: List[str]

class BackupManager:
    def __init__(self, config_dir: str = "./backup_configs"):
        self.config_dir = config_dir
        self.backup_history: List[BackupResult] = []
        self.storage_managers = {}
        self.encryption_key = None
        
    def create_backup_config(self, config: BackupConfig) -> bool:
        """创建备份配置"""
        try:
            config_file = os.path.join(self.config_dir, f"{config.name}.json")
            
            config_data = {
                'name': config.name,
                'source_path': config.source_path,
                'backup_type': config.backup_type.value,
                'storage_type': config.storage_type.value,
                'compression': config.compression.value,
                'encryption': config.encryption,
                'schedule': config.schedule,
                'retention_days': config.retention_days,
                'max_backups': config.max_backups
            }
            
            with open(config_file, 'w', encoding='utf-8') as f:
                json.dump(config_data, f, indent=2, ensure_ascii=False)
            
            return True
        except Exception as e:
            print(f"创建备份配置失败: {e}")
            return False
    
    def perform_backup(self, config_name: str) -> BackupResult:
        """执行备份"""
        config = self._load_backup_config(config_name)
        if not config:
            return BackupResult(
                success=False,
                backup_id="",
                backup_type=BackupType.FULL,
                file_count=0,
                total_size=0,
                compressed_size=0,
                duration=0,
                timestamp=datetime.now(),
                errors=["配置文件不存在"]
            )
        
        start_time = time.time()
        backup_id = self._generate_backup_id(config_name)
        
        try:
            # 创建备份目录
            backup_dir = self._create_backup_directory(config_name, backup_id)
            
            # 执行备份
            if config.backup_type == BackupType.FULL:
                result = self._perform_full_backup(config, backup_dir, backup_id)
            elif config.backup_type == BackupType.INCREMENTAL:
                result = self._perform_incremental_backup(config, backup_dir, backup_id)
            elif config.backup_type == BackupType.DIFFERENTIAL:
                result = self._perform_differential_backup(config, backup_dir, backup_id)
            else:
                raise ValueError(f"不支持的备份类型: {config.backup_type}")
            
            # 压缩备份
            if config.compression != CompressionType.NONE:
                result = self._compress_backup(result, config.compression)
            
            # 加密备份
            if config.encryption:
                result = self._encrypt_backup(result)
            
            # 存储备份
            storage_manager = self._get_storage_manager(config.storage_type)
            stored_success = storage_manager.store_backup(backup_dir, backup_id)
            
            if not stored_success:
                result.success = False
                result.errors.append("存储备份失败")
            
            # 记录备份历史
            result.duration = time.time() - start_time
            self.backup_history.append(result)
            
            # 清理过期备份
            self._cleanup_old_backups(config)
            
            return result
            
        except Exception as e:
            return BackupResult(
                success=False,
                backup_id=backup_id,
                backup_type=config.backup_type,
                file_count=0,
                total_size=0,
                compressed_size=0,
                duration=time.time() - start_time,
                timestamp=datetime.now(),
                errors=[str(e)]
            )
    
    def _perform_full_backup(self, config: BackupConfig, backup_dir: str, backup_id: str) -> BackupResult:
        """执行全量备份"""
        file_count = 0
        total_size = 0
        errors = []
        
        try:
            for root, dirs, files in os.walk(config.source_path):
                for file in files:
                    source_file = os.path.join(root, file)
                    relative_path = os.path.relpath(source_file, config.source_path)
                    backup_file = os.path.join(backup_dir, relative_path)
                    
                    # 创建目标目录
                    os.makedirs(os.path.dirname(backup_file), exist_ok=True)
                    
                    try:
                        # 复制文件
                        shutil.copy2(source_file, backup_file)
                        file_count += 1
                        total_size += os.path.getsize(source_file)
                    except Exception as e:
                        errors.append(f"复制文件失败 {source_file}: {e}")
            
            return BackupResult(
                success=len(errors) == 0,
                backup_id=backup_id,
                backup_type=BackupType.FULL,
                file_count=file_count,
                total_size=total_size,
                compressed_size=total_size,
                duration=0,
                timestamp=datetime.now(),
                errors=errors
            )
            
        except Exception as e:
            return BackupResult(
                success=False,
                backup_id=backup_id,
                backup_type=BackupType.FULL,
                file_count=file_count,
                total_size=total_size,
                compressed_size=total_size,
                duration=0,
                timestamp=datetime.now(),
                errors=[str(e)]
            )
    
    def _perform_incremental_backup(self, config: BackupConfig, backup_dir: str, backup_id: str) -> BackupResult:
        """执行增量备份"""
        # 获取上次备份时间
        last_backup_time = self._get_last_backup_time(config.name)
        
        file_count = 0
        total_size = 0
        errors = []
        
        try:
            for root, dirs, files in os.walk(config.source_path):
                for file in files:
                    source_file = os.path.join(root, file)
                    
                    # 检查文件修改时间
                    file_mtime = os.path.getmtime(source_file)
                    if file_mtime <= last_backup_time:
                        continue
                    
                    relative_path = os.path.relpath(source_file, config.source_path)
                    backup_file = os.path.join(backup_dir, relative_path)
                    
                    # 创建目标目录
                    os.makedirs(os.path.dirname(backup_file), exist_ok=True)
                    
                    try:
                        # 复制文件
                        shutil.copy2(source_file, backup_file)
                        file_count += 1
                        total_size += os.path.getsize(source_file)
                    except Exception as e:
                        errors.append(f"复制文件失败 {source_file}: {e}")
            
            return BackupResult(
                success=len(errors) == 0,
                backup_id=backup_id,
                backup_type=BackupType.INCREMENTAL,
                file_count=file_count,
                total_size=total_size,
                compressed_size=total_size,
                duration=0,
                timestamp=datetime.now(),
                errors=errors
            )
            
        except Exception as e:
            return BackupResult(
                success=False,
                backup_id=backup_id,
                backup_type=BackupType.INCREMENTAL,
                file_count=file_count,
                total_size=total_size,
                compressed_size=total_size,
                duration=0,
                timestamp=datetime.now(),
                errors=[str(e)]
            )
    
    def _perform_differential_backup(self, config: BackupConfig, backup_dir: str, backup_id: str) -> BackupResult:
        """执行差异备份"""
        # 获取上次全量备份时间
        last_full_backup_time = self._get_last_full_backup_time(config.name)
        
        file_count = 0
        total_size = 0
        errors = []
        
        try:
            for root, dirs, files in os.walk(config.source_path):
                for file in files:
                    source_file = os.path.join(root, file)
                    
                    # 检查文件修改时间
                    file_mtime = os.path.getmtime(source_file)
                    if file_mtime <= last_full_backup_time:
                        continue
                    
                    relative_path = os.path.relpath(source_file, config.source_path)
                    backup_file = os.path.join(backup_dir, relative_path)
                    
                    # 创建目标目录
                    os.makedirs(os.path.dirname(backup_file), exist_ok=True)
                    
                    try:
                        # 复制文件
                        shutil.copy2(source_file, backup_file)
                        file_count += 1
                        total_size += os.path.getsize(source_file)
                    except Exception as e:
                        errors.append(f"复制文件失败 {source_file}: {e}")
            
            return BackupResult(
                success=len(errors) == 0,
                backup_id=backup_id,
                backup_type=BackupType.DIFFERENTIAL,
                file_count=file_count,
                total_size=total_size,
                compressed_size=total_size,
                duration=0,
                timestamp=datetime.now(),
                errors=errors
            )
            
        except Exception as e:
            return BackupResult(
                success=False,
                backup_id=backup_id,
                backup_type=BackupType.DIFFERENTIAL,
                file_count=file_count,
                total_size=total_size,
                compressed_size=total_size,
                duration=0,
                timestamp=datetime.now(),
                errors=[str(e)]
            )
    
    def recover_data(self, backup_id: str, target_path: str) -> RecoveryResult:
        """恢复数据"""
        start_time = time.time()
        
        try:
            # 查找备份记录
            backup_record = self._find_backup_record(backup_id)
            if not backup_record:
                return RecoveryResult(
                    success=False,
                    backup_id=backup_id,
                    recovered_files=[],
                    failed_files=[],
                    total_size=0,
                    duration=0,
                    timestamp=datetime.now(),
                    errors=["备份记录不存在"]
                )
            
            # 获取存储管理器
            storage_manager = self._get_storage_manager_for_backup(backup_id)
            
            # 下载备份
            temp_backup_dir = f"./temp_recovery_{backup_id}"
            download_success = storage_manager.download_backup(backup_id, temp_backup_dir)
            
            if not download_success:
                return RecoveryResult(
                    success=False,
                    backup_id=backup_id,
                    recovered_files=[],
                    failed_files=[],
                    total_size=0,
                    duration=0,
                    timestamp=datetime.now(),
                    errors=["下载备份失败"]
                )
            
            # 解压缩备份
            if backup_record.compressed_size < backup_record.total_size:
                temp_backup_dir = self._decompress_backup(temp_backup_dir)
            
            # 解密备份
            if backup_record.errors and "加密" in str(backup_record.errors):
                temp_backup_dir = self._decrypt_backup(temp_backup_dir)
            
            # 恢复文件
            recovered_files = []
            failed_files = []
            total_size = 0
            
            for root, dirs, files in os.walk(temp_backup_dir):
                for file in files:
                    source_file = os.path.join(root, file)
                    relative_path = os.path.relpath(source_file, temp_backup_dir)
                    target_file = os.path.join(target_path, relative_path)
                    
                    # 创建目标目录
                    os.makedirs(os.path.dirname(target_file), exist_ok=True)
                    
                    try:
                        # 复制文件
                        shutil.copy2(source_file, target_file)
                        recovered_files.append(relative_path)
                        total_size += os.path.getsize(source_file)
                    except Exception as e:
                        failed_files.append(f"{relative_path}: {e}")
            
            # 清理临时文件
            shutil.rmtree(temp_backup_dir, ignore_errors=True)
            
            return RecoveryResult(
                success=len(failed_files) == 0,
                backup_id=backup_id,
                recovered_files=recovered_files,
                failed_files=failed_files,
                total_size=total_size,
                duration=time.time() - start_time,
                timestamp=datetime.now(),
                errors=failed_files
            )
            
        except Exception as e:
            return RecoveryResult(
                success=False,
                backup_id=backup_id,
                recovered_files=[],
                failed_files=[],
                total_size=0,
                duration=time.time() - start_time,
                timestamp=datetime.now(),
                errors=[str(e)]
            )
    
    def verify_backup(self, backup_id: str) -> Dict[str, Any]:
        """验证备份完整性"""
        try:
            backup_record = self._find_backup_record(backup_id)
            if not backup_record:
                return {
                    'valid': False,
                    'errors': ['备份记录不存在']
                }
            
            # 计算备份文件哈希
            storage_manager = self._get_storage_manager_for_backup(backup_id)
            temp_dir = f"./temp_verify_{backup_id}"
            
            download_success = storage_manager.download_backup(backup_id, temp_dir)
            if not download_success:
                return {
                    'valid': False,
                    'errors': ['下载备份失败']
                }
            
            # 计算文件哈希
            file_hashes = {}
            for root, dirs, files in os.walk(temp_dir):
                for file in files:
                    file_path = os.path.join(root, file)
                    relative_path = os.path.relpath(file_path, temp_dir)
                    
                    with open(file_path, 'rb') as f:
                        file_hash = hashlib.md5(f.read()).hexdigest()
                        file_hashes[relative_path] = file_hash
            
            # 清理临时文件
            shutil.rmtree(temp_dir, ignore_errors=True)
            
            return {
                'valid': True,
                'file_count': len(file_hashes),
                'file_hashes': file_hashes,
                'backup_record': backup_record
            }
            
        except Exception as e:
            return {
                'valid': False,
                'errors': [str(e)]
            }
    
    def get_backup_statistics(self) -> Dict[str, Any]:
        """获取备份统计信息"""
        if not self.backup_history:
            return {
                'total_backups': 0,
                'successful_backups': 0,
                'failed_backups': 0,
                'total_size': 0,
                'average_duration': 0,
                'backup_types': {}
            }
        
        successful_backups = [b for b in self.backup_history if b.success]
        failed_backups = [b for b in self.backup_history if not b.success]
        
        total_size = sum(b.total_size for b in successful_backups)
        total_duration = sum(b.duration for b in successful_backups)
        
        backup_types = {}
        for backup in self.backup_history:
            backup_type = backup.backup_type.value
            backup_types[backup_type] = backup_types.get(backup_type, 0) + 1
        
        return {
            'total_backups': len(self.backup_history),
            'successful_backups': len(successful_backups),
            'failed_backups': len(failed_backups),
            'total_size': total_size,
            'average_duration': total_duration / len(successful_backups) if successful_backups else 0,
            'backup_types': backup_types,
            'latest_backup': self.backup_history[-1] if self.backup_history else None
        }
    
    def _load_backup_config(self, config_name: str) -> Optional[BackupConfig]:
        """加载备份配置"""
        config_file = os.path.join(self.config_dir, f"{config_name}.json")
        
        if not os.path.exists(config_file):
            return None
        
        try:
            with open(config_file, 'r', encoding='utf-8') as f:
                config_data = json.load(f)
            
            return BackupConfig(
                name=config_data['name'],
                source_path=config_data['source_path'],
                backup_type=BackupType(config_data['backup_type']),
                storage_type=StorageType(config_data['storage_type']),
                compression=CompressionType(config_data['compression']),
                encryption=config_data['encryption'],
                schedule=config_data['schedule'],
                retention_days=config_data['retention_days'],
                max_bac
