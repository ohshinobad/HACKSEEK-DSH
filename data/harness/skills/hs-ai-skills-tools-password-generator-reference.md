---
disable-model-invocation: true
name: hs-ai-skills-tools-password-generator-reference
description: "密码生成器参考文档｜# 密码生成器参考文档"
metadata:
  tags: "密码生成器参考文档,ai-skills,tools,password-generator,reference,md"
  category: "ai-skills"
---

# 密码生成器参考文档

## 密码生成器概述

### 什么是密码生成器
密码生成器是一个专门用于创建安全、随机、高强度密码的工具。该工具支持多种密码规则、安全级别、字符类型和生成模式，提供密码质量评估、安全检查、批量生成和记忆辅助等功能，帮助用户创建符合安全标准的密码，保护账户和数据安全。

### 主要功能
- **多规则支持**: 支持长度、字符类型、字符分布、排除规则等多种密码规则
- **安全级别**: 提供低、中、高、极高四个安全级别，适应不同安全需求
- **质量评估**: 实时评估密码强度，提供质量评分和改进建议
- **批量生成**: 支持批量密码生成，提高效率
- **记忆辅助**: 提供易记密码生成和记忆提示功能

## 密码生成引擎

### 核心生成器
```python
# password_generator.py
import os
import random
import secrets
import string
import hashlib
import hmac
import json
import re
from typing import Dict, List, Any, Optional, Union, Tuple
from dataclasses import dataclass, asdict, field
from enum import Enum
from pathlib import Path
import logging
from datetime import datetime
import statistics

class SecurityLevel(Enum):
    LOW = "low"
    MEDIUM = "medium"
    HIGH = "high"
    VERY_HIGH = "very_high"

class CharType(Enum):
    LOWERCASE = "lowercase"
    UPPERCASE = "uppercase"
    DIGITS = "digits"
    SPECIAL = "special"

class GenerationType(Enum):
    RANDOM = "random"
    MEMORABLE = "memorable"
    PATTERN = "pattern"
    PRONOUNCEABLE = "pronounceable"

@dataclass
class PasswordConfig:
    # 基础配置
    length: int = 12
    min_length: int = 8
    max_length: int = 32
    security_level: SecurityLevel = SecurityLevel.MEDIUM
    
    # 字符类型
    include_lowercase: bool = True
    include_uppercase: bool = True
    include_digits: bool = True
    include_special: bool = True
    
    # 字符集
    lowercase_chars: str = string.ascii_lowercase
    uppercase_chars: str = string.ascii_uppercase
    digit_chars: str = string.digits
    special_chars: str = "!@#$%^&*()_+-=[]{}|;:,.<>?"
    
    # 排除字符
    exclude_chars: str = ""
    exclude_similar: bool = True
    exclude_ambiguous: bool = False
    
    # 强制包含
    force_lowercase: int = 1
    force_uppercase: int = 1
    force_digits: int = 1
    force_special: int = 1
    
    # 高级配置
    no_repeating: bool = True
    no_sequential: bool = True
    no_keyboard_patterns: bool = True
    
    # 生成配置
    generation_type: GenerationType = GenerationType.RANDOM
    random_source: str = "secrets"  # secrets, random, custom
    seed: Optional[str] = None
    
    # 输出配置
    output_format: str = "text"  # text, json, csv
    include_metadata: bool = False

@dataclass
class PasswordResult:
    password: str
    strength_score: float
    quality_level: str
    entropy: float
    character_distribution: Dict[str, int]
    issues: List[str] = field(default_factory=list)
    suggestions: List[str] = field(default_factory=list)
    metadata: Dict[str, Any] = field(default_factory=dict)

class PasswordGenerator:
    def __init__(self, config: PasswordConfig):
        self.config = config
        self.logger = logging.getLogger(__name__)
        self.quality_checker = PasswordQualityChecker()
        self.pattern_detector = PatternDetector()
        
        # 初始化字符集
        self._init_charsets()
        
        # 初始化随机数生成器
        self._init_random_generator()
    
    def _init_charsets(self):
        """初始化字符集"""
        # 处理排除字符
        self.lowercase_set = self._remove_excluded_chars(
            self.config.lowercase_chars, self.config.exclude_chars
        )
        self.uppercase_set = self._remove_excluded_chars(
            self.config.uppercase_chars, self.config.exclude_chars
        )
        self.digit_set = self._remove_excluded_chars(
            self.config.digit_chars, self.config.exclude_chars
        )
        self.special_set = self._remove_excluded_chars(
            self.config.special_chars, self.config.exclude_chars
        )
        
        # 处理相似字符
        if self.config.exclude_similar:
            similar_chars = "0Ol1I"
            for char in similar_chars:
                self.lowercase_set = self.lowercase_set.replace(char, "")
                self.uppercase_set = self.uppercase_set.replace(char, "")
                self.digit_set = self.digit_set.replace(char, "")
        
        # 构建完整字符集
        self.full_charset = ""
        if self.config.include_lowercase:
            self.full_charset += self.lowercase_set
        if self.config.include_uppercase:
            self.full_charset += self.uppercase_set
        if self.config.include_digits:
            self.full_charset += self.digit_set
        if self.config.include_special:
            self.full_charset += self.special_set
    
    def _remove_excluded_chars(self, charset: str, excluded: str) -> str:
        """移除排除的字符"""
        return ''.join(char for char in charset if char not in excluded)
    
    def _init_random_generator(self):
        """初始化随机数生成器"""
        if self.config.random_source == "secrets":
            self.random_func = secrets.choice
            self.random_bytes = secrets.token_bytes
        elif self.config.random_source == "random":
            self.random_func = random.choice
            self.random_bytes = os.urandom
        else:
            self.random_func = secrets.choice
            self.random_bytes = secrets.token_bytes
        
        # 设置种子
        if self.config.seed:
            random.seed(self.config.seed)
    
    def generate_password(self) -> PasswordResult:
        """生成密码"""
        try:
            # 根据生成类型生成密码
            if self.config.generation_type == GenerationType.RANDOM:
                password = self._generate_random_password()
            elif self.config.generation_type == GenerationType.MEMORABLE:
                password = self._generate_memorable_password()
            elif self.config.generation_type == GenerationType.PATTERN:
                password = self._generate_pattern_password()
            elif self.config.generation_type == GenerationType.PRONOUNCEABLE:
                password = self._generate_pronounceable_password()
            else:
                password = self._generate_random_password()
            
            # 验证密码
            password = self._validate_and_fix_password(password)
            
            # 评估质量
            quality_result = self.quality_checker.evaluate_password(password)
            
            # 检测模式
            patterns = self.pattern_detector.detect_patterns(password)
            
            # 构建结果
            result = PasswordResult(
                password=password,
                strength_score=quality_result.score,
                quality_level=quality_result.level,
                entropy=self._calculate_entropy(password),
                character_distribution=self._analyze_character_distribution(password),
                issues=quality_result.issues + patterns,
                suggestions=quality_result.suggestions,
                metadata={
                    "generation_time": datetime.now().isoformat(),
                    "config_hash": self._hash_config(),
                    "charset_size": len(self.full_charset)
                }
            )
            
            return result
            
        except Exception as e:
            self.logger.error(f"生成密码失败: {e}")
            raise
    
    def _generate_random_password(self) -> str:
        """生成随机密码"""
        password = []
        
        # 强制包含指定类型的字符
        if self.config.force_lowercase > 0:
            password.extend(self._random_chars(self.lowercase_set, self.config.force_lowercase))
        if self.config.force_uppercase > 0:
            password.extend(self._random_chars(self.uppercase_set, self.config.force_uppercase))
        if self.config.force_digits > 0:
            password.extend(self._random_chars(self.digit_set, self.config.force_digits))
        if self.config.force_special > 0:
            password.extend(self._random_chars(self.special_set, self.config.force_special))
        
        # 填充剩余长度
        remaining_length = self.config.length - len(password)
        if remaining_length > 0:
            password.extend(self._random_chars(self.full_charset, remaining_length))
        
        # 打乱顺序
        random.shuffle(password)
        
        return ''.join(password)
    
    def _generate_memorable_password(self) -> str:
        """生成易记密码"""
        # 使用单词组合生成易记密码
        words = self._get_random_words(3)
        
        # 添加数字和特殊字符
        password_parts = []
        for i, word in enumerate(words):
            password_parts.append(word)
            if i < len(words) - 1:
                # 在单词之间添加分隔符
                if self.config.include_digits:
                    password_parts.append(str(random.randint(0, 99)))
                if self.config.include_special:
                    password_parts.append(random.choice(self.special_set))
        
        password = ''.join(password_parts)
        
        # 调整长度
        if len(password) > self.config.length:
            password = password[:self.config.length]
        elif len(password) < self.config.length:
            # 添加随机字符填充
            needed = self.config.length - len(password)
            password += self._random_chars(self.full_charset, needed)
        
        return password
    
    def _generate_pattern_password(self) -> str:
        """生成模式密码"""
        # 定义密码模式，如：LlDdSs (大写字母+小写字母+数字+数字+特殊字符+小写字母)
        patterns = [
            "LlDdSs",  # 大写+小写+数字+数字+特殊+小写
            "DdLlSs",  # 数字+数字+大写+小写+特殊+小写
            "SsLlDd",  # 特殊+小写+大写+小写+数字+数字
            "LlSsDd",  # 大写+小写+特殊+小写+数字+数字
        ]
        
        pattern = random.choice(patterns)
        password = []
        
        for char_type in pattern:
            if char_type == 'L':
                password.append(random.choice(self.uppercase_set))
            elif char_type == 'l':
                password.append(random.choice(self.lowercase_set))
            elif char_type == 'D':
                password.append(random.choice(self.digit_set))
            elif char_type == 'S':
                password.append(random.choice(self.special_set))
        
        # 如果需要更长的密码，重复模式
        while len(password) < self.config.length:
            extra_pattern = random.choice(patterns)
            for char_type in extra_pattern:
                if len(password) >= self.config.length:
                    break
                
                if char_type == 'L':
                    password.append(random.choice(self.uppercase_set))
                elif char_type == 'l':
                    password.append(random.choice(self.lowercase_set))
                elif char_type == 'D':
                    password.append(random.choice(self.digit_set))
                elif char_type == 'S':
                    password.append(random.choice(self.special_set))
        
        return ''.join(password[:self.config.length])
    
    def _generate_pronounceable_password(self) -> str:
        """生成可发音密码"""
        # 使用音节生成可发音密码
        consonants = "bcdfghjklmnpqrstvwxyz"
        vowels = "aeiou"
        
        password = ""
        syllable_count = max(3, self.config.length // 3)
        
        for i in range(syllable_count):
            # 生成音节：辅音+元音 或 元音+辅音
            if random.choice([True, False]):
                syllable = random.choice(consonants) + random.choice(vowels)
            else:
                syllable = random.choice(vowels) + random.choice(consonants)
            
            # 随机大小写
            if self.config.include_uppercase and random.choice([True, False]):
                syllable = syllable.capitalize()
            
            password += syllable
            
            # 添加数字或特殊字符
            if i < syllable_count - 1 and random.choice([True, False]):
                if self.config.include_digits and random.choice([True, False]):
                    password += str(random.randint(0, 9))
                elif self.config.include_special:
                    password += random.choice(self.special_set)
        
        # 调整长度
        if len(password) > self.config.length:
            password = password[:self.config.length]
        elif len(password) < self.config.length:
            needed = self.config.length - len(password)
            password += self._random_chars(self.full_charset, needed)
        
        return password
    
    def _random_chars(self, charset: str, count: int) -> List[str]:
        """生成随机字符列表"""
        if not charset:
            return []
        
        chars = []
        for _ in range(count):
            chars.append(self.random_func(charset))
        
        return chars
    
    def _get_random_words(self, count: int) -> List[str]:
        """获取随机单词"""
        # 简化的单词列表
        word_list = [
            "apple", "banana", "orange", "grape", "lemon",
            "computer", "keyboard", "mouse", "screen", "monitor",
            "happy", "smile", "laugh", "joy", "fun",
            "mountain", "river", "ocean", "forest", "desert",
            "coffee", "water", "juice", "milk", "tea"
        ]
        
        return [random.choice(word_list).capitalize() for _ in range(count)]
    
    def _validate_and_fix_password(self, password: str) -> str:
        """验证并修复密码"""
        # 检查长度
        if len(password) < self.config.min_length:
            needed = self.config.min_length - len(password)
            password += self._random_chars(self.full_charset, needed)
        elif len(password) > self.config.max_length:
            password = password[:self.config.max_length]
        
        # 检查强制包含
        char_counts = self._analyze_character_distribution(password)
        
        # 添加缺失的字符类型
        if (self.config.force_lowercase > 0 and 
            char_counts.get('lowercase', 0) < self.config.force_lowercase):
            needed = self.config.force_lowercase - char_counts.get('lowercase', 0)
            password += self._random_chars(self.lowercase_set, needed)
        
        if (self.config.force_uppercase > 0 and 
            char_counts.get('uppercase', 0) < self.config.force_uppercase):
            needed = self.config.force_uppercase - char_counts.get('uppercase', 0)
            password += self._random_chars(self.uppercase_set, needed)
        
        if (self.config.force_digits > 0 and 
            char_counts.get('digits', 0) < self.config.force_digits):
            needed = self.config.force_digits - char_counts.get('digits', 0)
            password += self._random_chars(self.digit_set, needed)
        
        if (self.config.force_special > 0 and 
            char_counts.get('special', 0) < self.config.force_special):
            needed = self.config.force_special - char_counts.get('special', 0)
            password += self._random_chars(self.special_set, needed)
        
        # 检查重复字符
        if self.config.no_repeating:
            password = self._remove_repeating_chars(password)
        
        # 检查序列字符
        if self.config.no_sequential:
            password = self._remove_sequential_chars(password)
        
        # 检查键盘模式
        if self.config.no_keyboard_patterns:
            password = self._remove_keyboard_patterns(password)
        
        # 调整最终长度
        if len(password) != self.config.length:
            if len(password) > self.config.length:
                password = password[:self.config.length]
            else:
                needed = self.config.length - len(password)
                password += self._random_chars(self.full_charset, needed)
        
        return password
    
    def _remove_repeating_chars(self, password: str) -> str:
        """移除重复字符"""
        result = []
        prev_char = None
        
        for char in password:
            if char != prev_char:
                result.append(char)
            prev_char = char
        
        return ''.join(result)
    
    def _remove_sequential_chars(self, password: str) -> str:
        """移除序列字符"""
        # 检查连续的数字或字母
        for i in range(len(password) - 2):
            if (password[i].isdigit() and password[i+1].isdigit() and password[i+2].isdigit()):
                # 检查是否为连续数字
                try:
                    n1, n2, n3 = int(password[i]), int(password[i+1]), int(password[i+2])
                    if (n2 == n1 + 1 and n3 == n2 + 1) or (n2 == n1 - 1 and n3 == n2 - 1):
                        # 替换中间的字符
                        password = password[:i+1] + random.choice(self.digit_set) + password[i+2:]
                except ValueError:
                    pass
        
        return password
    
    def _remove_keyboard_patterns(self, password: str) -> str:
        """移除键盘模式"""
        # 定义键盘序列
        keyboard_patterns = [
            "qwerty", "asdf", "zxcv", "123", "456", "789",
            "qwe", "asd", "zxc", "123", "456", "789"
        ]
        
        password_lower = password.lower()
        
        for pattern in keyboard_patterns:
            if pattern in password_lower:
                # 替换模式中的字符
                start_idx = password_lower.find(pattern)
                replacement = self._random_chars(self.full_charset, len(pattern))
                password = password[:start_idx] + ''.join(replacement) + password[start_idx+len(pattern):]
                password_lower = password.lower()
        
        return password
    
    def _calculate_entropy(self, password: str) -> float:
        """计算密码熵"""
        charset_size = len(self.full_charset)
        if charset_size == 0:
            return 0.0
        
        entropy = len(password) * (charset_size.bit_length() - 1)
        return entropy
    
    def _analyze_character_distribution(self, password: str) -> Dict[str, int]:
        """分析字符分布"""
        distribution = {
            'lowercase': 0,
            'uppercase': 0,
            'digits': 0,
            'special': 0
        }
        
        for char in password:
            if char in self.lowercase_set:
                distribution['lowercase'] += 1
            elif char in self.uppercase_set:
                distribution['uppercase'] += 1
            elif char in self.digit_set:
                distribution['digits'] += 1
            elif char in self.special_set:
                distribution['special'] += 1
        
        return distribution
    
    def _hash_config(self) -> str:
        """计算配置哈希"""
        config_str = json.dumps(asdict(self.config), sort_keys=True)
        return hashlib.sha256(config_str.encode()).hexdigest()
    
    def generate_batch(self, count: int) -> List[PasswordResult]:
        """批量生成密码"""
        results = []
        
        for i in range(count):
            try:
                result = self.generate_password()
                results.append(result)
            except Exception as e:
                self.logger.error(f"批量生成第{i+1}个密码失败: {e}")
                # 添加失败结果
                results.append(PasswordResult(
                    password="",
                    strength_score=0.0,
                    quality_level="failed",
                    entropy=0.0,
                    character_distribution={},
                    issues=[f"生成失败: {e}"],
                    suggestions=[],
                    metadata={"error": str(e)}
                ))
        
        return results

class PasswordQualityChecker:
    def __init__(self):
        self.logger = logging.getLogger(__name__)
        self.common_passwords = self._load_common_passwords()
    
    def _load_common_passwords(self) -> set:
        """加载常见密码列表"""
        # 简化的常见密码列表
        return {
            "password", "123456", "12345678", "qwerty", "abc123",
            "password123", "admin", "letmein", "welcome", "monkey",
            "1234567890", "password1", "123123", "dragon", "master"
        }
    
    def evaluate_password(self, password: str) -> 'QualityResult':
        """评估密码质量"""
        score = 0
        issues = []
        suggestions = []
        
        # 长度评分
        length_score = self._evaluate_length(password)
        score += length_score[0]
        if length_score[1]:
            issues.extend(length_score[1])
        if length_score[2]:
            suggestions.extend(length_score[2])
        
        # 字符多样性评分
        diversity_score = self._evaluate_character_diversity(password)
        score += diversity_score[0]
        if diversity_score[1]:
           
