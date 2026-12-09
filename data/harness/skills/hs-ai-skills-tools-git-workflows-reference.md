---
disable-model-invocation: true
name: hs-ai-skills-tools-git-workflows-reference
description: "Git工作流配置器参考文档｜# Git工作流配置器参考文档"
metadata:
  tags: "git工作流配置器参考文档,ai-skills,tools,git-workflows,reference,md"
  category: "ai-skills"
---

# Git工作流配置器参考文档

## Git工作流配置器概述

### 什么是Git工作流配置器
Git工作流配置器是一个专门用于设计、配置和管理Git工作流的工具。该工具支持多种主流工作流模式（Git Flow、GitHub Flow、GitLab Flow等），提供分支策略、代码审查、发布管理、团队协作等完整功能，帮助开发团队建立规范、高效的版本控制流程。

### 主要功能
- **工作流设计**: 支持多种工作流模式和自定义工作流
- **分支管理**: 完整的分支策略和保护规则
- **代码审查**: 自动化代码审查流程和质量检查
- **发布管理**: 版本控制、发布策略和自动化发布
- **团队协作**: 权限管理和协作规则
- **质量保证**: 代码质量标准和测试策略

## 工作流引擎

### 工作流配置器
```python
# git_workflow_engine.py
import os
import json
import yaml
from typing import Dict, List, Any, Optional, Callable
from dataclasses import dataclass, asdict, field
from enum import Enum
from pathlib import Path
import logging
from datetime import datetime

class WorkflowType(Enum):
    GIT_FLOW = "git_flow"
    GITHUB_FLOW = "github_flow"
    GITLAB_FLOW = "gitlab_flow"
    TRUNK_BASED = "trunk_based"
    FEATURE_BRANCH = "feature_branch"
    CUSTOM = "custom"

class MergeStrategy(Enum):
    MERGE_COMMIT = "merge_commit"
    SQUASH_MERGE = "squash_merge"
    REBASE_MERGE = "rebase_merge"
    CUSTOM = "custom"

class ProtectionLevel(Enum):
    NONE = "none"
    BASIC = "basic"
    STANDARD = "standard"
    STRICT = "strict"

@dataclass
class BranchConfig:
    name: str
    source_branch: str
    protection_level: ProtectionLevel
    merge_strategy: MergeStrategy
    auto_merge: bool = False
    required_reviewers: int = 1
    required_checks: List[str] = field(default_factory=list)
    force_push_allowed: bool = False
    delete_after_merge: bool = False

@dataclass
class ReviewConfig:
    required_reviewers: int = 1
    require_owner_review: bool = False
    require_code_owner_review: bool = False
    dismiss_stale_reviews: bool = True
    require_up_to_date: bool = True
    auto_assign_reviewers: bool = False
    reviewer_selection: str = "random"  # random, rotate, skill_based
    review_timeout_hours: int = 72

@dataclass
class ReleaseConfig:
    version_scheme: str = "semver"  # semver, custom
    auto_tag: bool = True
    tag_format: str = "v{version}"
    changelog_auto_generate: bool = True
    release_branch_pattern: str = "release/*"
    hotfix_branch_pattern: str = "hotfix/*"
    release_checks: List[str] = field(default_factory=list)

@dataclass
class WorkflowConfig:
    name: str
    workflow_type: WorkflowType
    main_branch: str = "main"
    develop_branch: str = "develop"
    branches: Dict[str, BranchConfig] = field(default_factory=dict)
    review_config: ReviewConfig = field(default_factory=ReviewConfig)
    release_config: ReleaseConfig = field(default_factory=ReleaseConfig)
    custom_rules: Dict[str, Any] = field(default_factory=dict)

class GitWorkflowEngine:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.workflows: Dict[str, WorkflowConfig] = {}
        self.templates = self._load_workflow_templates()
    
    def _load_workflow_templates(self) -> Dict[WorkflowType, WorkflowConfig]:
        """加载工作流模板"""
        return {
            WorkflowType.GIT_FLOW: self._create_git_flow_template(),
            WorkflowType.GITHUB_FLOW: self._create_github_flow_template(),
            WorkflowType.GITLAB_FLOW: self._create_gitlab_flow_template(),
            WorkflowType.TRUNK_BASED: self._create_trunk_based_template(),
            WorkflowType.FEATURE_BRANCH: self._create_feature_branch_template()
        }
    
    def _create_git_flow_template(self) -> WorkflowConfig:
        """创建Git Flow模板"""
        branches = {
            "main": BranchConfig(
                name="main",
                source_branch="",
                protection_level=ProtectionLevel.STRICT,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=2,
                required_checks=["ci/build", "ci/test"],
                force_push_allowed=False,
                delete_after_merge=False
            ),
            "develop": BranchConfig(
                name="develop",
                source_branch="main",
                protection_level=ProtectionLevel.STANDARD,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build"],
                force_push_allowed=False,
                delete_after_merge=False
            ),
            "feature": BranchConfig(
                name="feature/*",
                source_branch="develop",
                protection_level=ProtectionLevel.BASIC,
                merge_strategy=MergeStrategy.SQUASH_MERGE,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build"],
                force_push_allowed=True,
                delete_after_merge=True
            ),
            "release": BranchConfig(
                name="release/*",
                source_branch="develop",
                protection_level=ProtectionLevel.STANDARD,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=2,
                required_checks=["ci/build", "ci/test", "ci/security"],
                force_push_allowed=False,
                delete_after_merge=True
            ),
            "hotfix": BranchConfig(
                name="hotfix/*",
                source_branch="main",
                protection_level=ProtectionLevel.STRICT,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=2,
                required_checks=["ci/build", "ci/test", "ci/security"],
                force_push_allowed=False,
                delete_after_merge=True
            )
        }
        
        return WorkflowConfig(
            name="Git Flow",
            workflow_type=WorkflowType.GIT_FLOW,
            main_branch="main",
            develop_branch="develop",
            branches=branches,
            review_config=ReviewConfig(
                required_reviewers=2,
                require_owner_review=True,
                dismiss_stale_reviews=True,
                require_up_to_date=True
            ),
            release_config=ReleaseConfig(
                version_scheme="semver",
                auto_tag=True,
                changelog_auto_generate=True
            )
        )
    
    def _create_github_flow_template(self) -> WorkflowConfig:
        """创建GitHub Flow模板"""
        branches = {
            "main": BranchConfig(
                name="main",
                source_branch="",
                protection_level=ProtectionLevel.STRICT,
                merge_strategy=MergeStrategy.SQUASH_MERGE,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build", "ci/test"],
                force_push_allowed=False,
                delete_after_merge=False
            ),
            "feature": BranchConfig(
                name="feature/*",
                source_branch="main",
                protection_level=ProtectionLevel.BASIC,
                merge_strategy=MergeStrategy.SQUASH_MERGE,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build"],
                force_push_allowed=True,
                delete_after_merge=True
            )
        }
        
        return WorkflowConfig(
            name="GitHub Flow",
            workflow_type=WorkflowType.GITHUB_FLOW,
            main_branch="main",
            branches=branches,
            review_config=ReviewConfig(
                required_reviewers=1,
                dismiss_stale_reviews=True,
                require_up_to_date=True
            ),
            release_config=ReleaseConfig(
                version_scheme="semver",
                auto_tag=True
            )
        )
    
    def _create_gitlab_flow_template(self) -> WorkflowConfig:
        """创建GitLab Flow模板"""
        branches = {
            "main": BranchConfig(
                name="main",
                source_branch="",
                protection_level=ProtectionLevel.STRICT,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=2,
                required_checks=["ci/build", "ci/test"],
                force_push_allowed=False,
                delete_after_merge=False
            ),
            "develop": BranchConfig(
                name="develop",
                source_branch="main",
                protection_level=ProtectionLevel.STANDARD,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build"],
                force_push_allowed=False,
                delete_after_merge=False
            ),
            "feature": BranchConfig(
                name="feature/*",
                source_branch="develop",
                protection_level=ProtectionLevel.BASIC,
                merge_strategy=MergeStrategy.SQUASH_MERGE,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build"],
                force_push_allowed=True,
                delete_after_merge=True
            ),
            "production": BranchConfig(
                name="production",
                source_branch="main",
                protection_level=ProtectionLevel.STRICT,
                merge_strategy=MergeStrategy.MERGE_COMMIT,
                auto_merge=False,
                required_reviewers=2,
                required_checks=["ci/build", "ci/test", "ci/security"],
                force_push_allowed=False,
                delete_after_merge=False
            )
        }
        
        return WorkflowConfig(
            name="GitLab Flow",
            workflow_type=WorkflowType.GITLAB_FLOW,
            main_branch="main",
            develop_branch="develop",
            branches=branches,
            review_config=ReviewConfig(
                required_reviewers=2,
                require_owner_review=True,
                dismiss_stale_reviews=True
            ),
            release_config=ReleaseConfig(
                version_scheme="semver",
                auto_tag=True,
                changelog_auto_generate=True
            )
        )
    
    def _create_trunk_based_template(self) -> WorkflowConfig:
        """创建Trunk Based模板"""
        branches = {
            "main": BranchConfig(
                name="main",
                source_branch="",
                protection_level=ProtectionLevel.STANDARD,
                merge_strategy=MergeStrategy.REBASE_MERGE,
                auto_merge=True,
                required_reviewers=1,
                required_checks=["ci/build", "ci/test"],
                force_push_allowed=False,
                delete_after_merge=False
            )
        }
        
        return WorkflowConfig(
            name="Trunk Based Development",
            workflow_type=WorkflowType.TRUNK_BASED,
            main_branch="main",
            branches=branches,
            review_config=ReviewConfig(
                required_reviewers=1,
                dismiss_stale_reviews=True,
                require_up_to_date=True,
                review_timeout_hours=24
            ),
            release_config=ReleaseConfig(
                version_scheme="semver",
                auto_tag=True
            )
        )
    
    def _create_feature_branch_template(self) -> WorkflowConfig:
        """创建Feature Branch模板"""
        branches = {
            "main": BranchConfig(
                name="main",
                source_branch="",
                protection_level=ProtectionLevel.STANDARD,
                merge_strategy=MergeStrategy.SQUASH_MERGE,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build", "ci/test"],
                force_push_allowed=False,
                delete_after_merge=False
            ),
            "feature": BranchConfig(
                name="feature/*",
                source_branch="main",
                protection_level=ProtectionLevel.BASIC,
                merge_strategy=MergeStrategy.SQUASH_MERGE,
                auto_merge=False,
                required_reviewers=1,
                required_checks=["ci/build"],
                force_push_allowed=True,
                delete_after_merge=True
            )
        }
        
        return WorkflowConfig(
            name="Feature Branch Workflow",
            workflow_type=WorkflowType.FEATURE_BRANCH,
            main_branch="main",
            branches=branches,
            review_config=ReviewConfig(
                required_reviewers=1,
                dismiss_stale_reviews=True
            ),
            release_config=ReleaseConfig(
                version_scheme="semver",
                auto_tag=True
            )
        )
    
    def create_workflow(self, name: str, workflow_type: WorkflowType, 
                       customizations: Optional[Dict[str, Any]] = None) -> WorkflowConfig:
        """创建工作流"""
        if workflow_type not in self.templates:
            raise ValueError(f"不支持的工作流类型: {workflow_type}")
        
        # 复制模板
        workflow = self.templates[workflow_type]
        workflow_dict = asdict(workflow)
        workflow_dict['name'] = name
        
        # 应用自定义配置
        if customizations:
            self._apply_customizations(workflow_dict, customizations)
        
        # 创建工作流配置
        new_workflow = WorkflowConfig(**workflow_dict)
        self.workflows[name] = new_workflow
        
        self.logger.info(f"创建工作流: {name} ({workflow_type.value})")
        return new_workflow
    
    def _apply_customizations(self, workflow_dict: Dict[str, Any], 
                            customizations: Dict[str, Any]):
        """应用自定义配置"""
        for key, value in customizations.items():
            if key in workflow_dict:
                if isinstance(value, dict) and isinstance(workflow_dict[key], dict):
                    workflow_dict[key].update(value)
                else:
                    workflow_dict[key] = value
    
    def get_workflow(self, name: str) -> Optional[WorkflowConfig]:
        """获取工作流配置"""
        return self.workflows.get(name)
    
    def update_workflow(self, name: str, updates: Dict[str, Any]) -> bool:
        """更新工作流配置"""
        if name not in self.workflows:
            return False
        
        workflow = self.workflows[name]
        workflow_dict = asdict(workflow)
        self._apply_customizations(workflow_dict, updates)
        
        # 重新创建工作流对象
        updated_workflow = WorkflowConfig(**workflow_dict)
        self.workflows[name] = updated_workflow
        
        self.logger.info(f"更新工作流: {name}")
        return True
    
    def delete_workflow(self, name: str) -> bool:
        """删除工作流"""
        if name in self.workflows:
            del self.workflows[name]
            self.logger.info(f"删除工作流: {name}")
            return True
        return False
    
    def validate_workflow(self, workflow: WorkflowConfig) -> List[str]:
        """验证工作流配置"""
        errors = []
        
        # 验证分支配置
        for branch_name, branch_config in workflow.branches.items():
            if not branch_config.name:
                errors.append(f"分支 {branch_name} 名称不能为空")
            
            if branch_config.required_reviewers < 0:
                errors.append(f"分支 {branch_name} 审查者数量不能为负数")
            
            if branch_config.protection_level == ProtectionLevel.NONE and branch_config.required_reviewers > 0:
                errors.append(f"分支 {branch_name} 保护级别为None但设置了审查者要求")
        
        # 验证审查配置
        if workflow.review_config.required_reviewers < 0:
            errors.append("审查配置中审查者数量不能为负数")
        
        if workflow.review_config.review_timeout_hours < 0:
            errors.append("审查配置中超时时间不能为负数")
        
        # 验证发布配置
        if workflow.release_config.version_scheme not in ["semver", "custom"]:
            errors.append("发布配置中版本方案必须是semver或custom")
        
        return errors
    
    def generate_workflow_config(self, workflow_name: str, 
                               output_path: str = "workflow_config.yaml") -> str:
        """生成工作流配置文件"""
        if workflow_name not in self.workflows:
            raise ValueError(f"工作流不存在: {workflow_name}")
        
        workflow = self.workflows[workflow_name]
        
        # 验证配置
        errors = self.validate_workflow(workflow)
        if errors:
            raise ValueError(f"工作流配置无效: {', '.join(errors)}")
        
        # 转换为可序列化的字典
        config_dict = asdict(workflow)
        config_dict['workflow_type'] = workflow.workflow_type.value
        config_dict['branches'] = {
            name: asdict(branch) for name, branch in workflow.branches.items()
        }
        config_dict['branches'] = {
            name: {
                **branch,
                'protection_level': branch['protection_level'].value,
                'merge_strategy': branch['merge_strategy'].value
            }
            for name, branch in config_dict['branches'].items()
        }
        config_dict['review_config'] = asdict(workflow.review_config)
        config_dict['release_config'] = asdict(workflow.release_config)
        
        # 生成YAML配置
        yaml_content = yaml.dump(config_dict, default_flow_style=False, 
                               allow_unicode=True, sort_keys=False)
        
        # 保存文件
        with open(output_path, 'w', encoding='utf-8') as f:
            f.write(yaml_content)
        
        self.logger.info(f"工作流配置已生成: {output_path}")
        return yaml_content
    
    def load_workflow_from_file(self, config_path: str) -> WorkflowConfig:
        """从文件加载工作流配置"""
        with open(config_path, 'r', encoding='utf-8') as f:
            config_dict = yaml.safe_load(f)
        
        # 转换枚举类型
        config_dict['workflow_type'] = WorkflowType(config_dict['workflow_type'])
        
        for branch_name, branch_config in config_dict['branches'].items():
            branch_config['protection_level'] = ProtectionLevel(branch_config['protection_level'])
            branch_config['merge_strategy'] = MergeStrategy(branch_config['merge_strategy'])
        
        # 创建工作流配置
        workflow = WorkflowConfig(**config_dict)
        self.workflows[workflow.name] = workflow
        
        self.logger.info(f"从文件加载工作流: {workflow.name}")
        return workflow
    
    def list_workflows(self) -> List[str]:
        """列出所有工作流"""
        return list(self.workflows.keys())
    
    def get_workflow_summary(self, workflow_name: str) -> Dict[str, Any]:
        """获取工作流摘要"""
        workflow = self.get_workflow(workflow_name)
        if not workflow:
            return {}
        
        return {
            "name": workflow.name,
            "type": workflow.workflow_type.value,
            "main_branch": workflow.main_branch,
            "develop_branch": workflow.develop_branch,
            "branch_count": len(workflow.branches),
            "required_reviewers": workflow.review_config.required_reviewers,
            "auto_tag": workflow.release_config.auto_tag,
            "version_scheme": workflow.release_config.version_scheme
        }

# 使用示例
engine = GitWorkflowEngine()

# 创建Git Flow工作流
git_flow = engine.create_workflow(
    name="my-project-git-flow",
    workflow_type=WorkflowType.GIT_FLOW,
    customizations={
        "main_branch": "main",
        "develop_branch": "develop",
        "review_config": {
            "required_reviewers": 2,
            "require_owner_review": True
        }
    }
)

# 创建GitHub Flow工作流
github_flow = engine.create_workflow(
    name="my-project-github-flow",
    workflow_type=WorkflowType.GITHUB_FLOW,
    customizations={
        "review_config": {
            "required_reviewers": 1,
            "auto_assign_reviewers": True
        }
    }
)

# 生成配置文件
engine.generate_workflow_confi
