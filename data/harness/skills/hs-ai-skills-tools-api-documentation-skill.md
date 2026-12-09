---
disable-model-invocation: true
name: hs-ai-skills-tools-api-documentation-skill
description: "API文档生成与管理技能｜当生成API文档时，分析文档结构，优化文档质量，解决版本同步。验证文档架构，设计自动化流程，和最佳实践。"
metadata:
  tags: "api文档生成与管理技能,ai-skills,tools,api-documentation,skill,md,当生成api文档时,分析文档结构,优化文档质量,解决版本同步,验证文档架构,设计自动化流程,和最佳实践"
  category: "ai-skills"
---

# API文档生成与管理技能

## 概述

API文档是接口开发的重要组成部分，高质量的文档能够提高开发效率、降低沟通成本、提升用户体验。不当的文档管理会导致信息过时、维护困难、协作效率低下。

**核心原则**: 好的API文档应该准确完整、易于理解、及时更新、自动化生成。坏的文档会导致使用困难、错误频发、维护成本高。

## 何时使用

**始终:**
- 开发RESTful API时
- 设计GraphQL接口时
- 维护微服务架构时
- 对接第三方接口时
- 版本发布管理时
- 团队协作开发时

**触发短语:**
- "如何生成API文档？"
- "文档自动更新"
- "OpenAPI规范"
- "Swagger配置"
- "文档版本管理"
- "接口文档同步"

## API文档生成与管理技能功能

### 文档生成
- OpenAPI/Swagger规范
- 自动化文档生成
- 注解驱动文档
- 代码示例生成
- 交互式文档界面
- 多格式导出

### 文档管理
- 版本控制集成
- 多环境文档
- 文档同步机制
- 变更日志管理
- 权限控制
- 文档发布流程

### 质量保证
- 文档完整性检查
- 示例代码验证
- 接口一致性验证
- 文档格式规范
- 自动化测试
- 质量报告

### 用户体验
- 交互式API测试
- 代码示例生成
- SDK自动生成
- 错误响应说明
- 认证授权指南
- 快速入门教程

## 常见问题

**❌ 文档信息过时**
- 代码变更未同步文档
- 版本发布未更新文档
- 示例代码错误
- 参数说明不准确

**❌ 文档质量差**
- 缺少关键信息
- 描述不清晰
- 示例代码不完整
- 错误处理说明不足

**❌ 维护成本高**
- 手动更新文档
- 多格式同步困难
- 版本管理混乱
- 团队协作低效

**❌ 用户体验差**
- 文档查找困难
- 缺少交互功能
- 示例代码不可用
- 学习曲线陡峭

## 代码示例

### OpenAPI 3.0规范配置

```yaml
# openapi.yaml
openapi: 3.0.3
info:
  title: 用户管理API
  description: 用户注册、登录、信息管理等功能的RESTful API
  version: 1.0.0
  contact:
    name: API支持团队
    email: api-support@example.com
  license:
    name: MIT
    url: https://opensource.org/licenses/MIT

servers:
  - url: https://api.example.com/v1
    description: 生产环境
  - url: https://staging-api.example.com/v1
    description: 测试环境
  - url: http://localhost:3000/v1
    description: 开发环境

tags:
  - name: 用户管理
    description: 用户相关操作
  - name: 认证授权
    description: 登录注册相关

paths:
  /users:
    get:
      tags:
        - 用户管理
      summary: 获取用户列表
      description: 分页获取用户列表，支持搜索和过滤
      operationId: getUsers
      parameters:
        - name: page
          in: query
          description: 页码
          required: false
          schema:
            type: integer
            minimum: 1
            default: 1
        - name: limit
          in: query
          description: 每页数量
          required: false
          schema:
            type: integer
            minimum: 1
            maximum: 100
            default: 20
        - name: search
          in: query
          description: 搜索关键词
          required: false
          schema:
            type: string
      responses:
        '200':
          description: 成功返回用户列表
          content:
            application/json:
              schema:
                type: object
                properties:
                  data:
                    type: array
                    items:
                      $ref: '#/components/schemas/User'
                  pagination:
                    $ref: '#/components/schemas/Pagination'
        '400':
          $ref: '#/components/responses/BadRequest'
        '401':
          $ref: '#/components/responses/Unauthorized'

    post:
      tags:
        - 用户管理
      summary: 创建新用户
      description: 创建新的用户账户
      operationId: createUser
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/CreateUserRequest'
      responses:
        '201':
          description: 用户创建成功
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/User'
        '400':
          $ref: '#/components/responses/BadRequest'
        '409':
          description: 用户已存在
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Error'

  /users/{userId}:
    get:
      tags:
        - 用户管理
      summary: 获取用户详情
      description: 根据用户ID获取详细信息
      operationId: getUserById
      parameters:
        - name: userId
          in: path
          required: true
          description: 用户ID
          schema:
            type: integer
            format: int64
      responses:
        '200':
          description: 成功返回用户信息
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/User'
        '404':
          $ref: '#/components/responses/NotFound'

    put:
      tags:
        - 用户管理
      summary: 更新用户信息
      description: 更新指定用户的信息
      operationId: updateUser
      parameters:
        - name: userId
          in: path
          required: true
          description: 用户ID
          schema:
            type: integer
            format: int64
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/UpdateUserRequest'
      responses:
        '200':
          description: 更新成功
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/User'
        '400':
          $ref: '#/components/responses/BadRequest'
        '404':
          $ref: '#/components/responses/NotFound'

  /auth/login:
    post:
      tags:
        - 认证授权
      summary: 用户登录
      description: 用户登录获取访问令牌
      operationId: login
      requestBody:
        required: true
        content:
          application/json:
            schema:
              $ref: '#/components/schemas/LoginRequest'
      responses:
        '200':
          description: 登录成功
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/LoginResponse'
        '401':
          description: 登录失败
          content:
            application/json:
              schema:
                $ref: '#/components/schemas/Error'

components:
  schemas:
    User:
      type: object
      properties:
        id:
          type: integer
          format: int64
          description: 用户ID
          example: 12345
        username:
          type: string
          description: 用户名
          example: johndoe
        email:
          type: string
          format: email
          description: 邮箱地址
          example: john@example.com
        fullName:
          type: string
          description: 全名
          example: John Doe
        avatar:
          type: string
          format: uri
          description: 头像URL
          example: https://example.com/avatars/john.jpg
        createdAt:
          type: string
          format: date-time
          description: 创建时间
        updatedAt:
          type: string
          format: date-time
          description: 更新时间
      required:
        - id
        - username
        - email
        - fullName

    CreateUserRequest:
      type: object
      properties:
        username:
          type: string
          minLength: 3
          maxLength: 50
          description: 用户名
          example: johndoe
        email:
          type: string
          format: email
          description: 邮箱地址
          example: john@example.com
        password:
          type: string
          minLength: 8
          description: 密码
          example: securePassword123
        fullName:
          type: string
          maxLength: 100
          description: 全名
          example: John Doe
      required:
        - username
        - email
        - password
        - fullName

    UpdateUserRequest:
      type: object
      properties:
        email:
          type: string
          format: email
          description: 邮箱地址
          example: john.new@example.com
        fullName:
          type: string
          maxLength: 100
          description: 全名
          example: John Smith
        avatar:
          type: string
          format: uri
          description: 头像URL
          example: https://example.com/avatars/john-new.jpg

    LoginRequest:
      type: object
      properties:
        username:
          type: string
          description: 用户名或邮箱
          example: johndoe
        password:
          type: string
          description: 密码
          example: securePassword123
      required:
        - username
        - password

    LoginResponse:
      type: object
      properties:
        accessToken:
          type: string
          description: 访问令牌
          example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
        refreshToken:
          type: string
          description: 刷新令牌
          example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
        expiresIn:
          type: integer
          description: 令牌过期时间(秒)
          example: 3600
        user:
          $ref: '#/components/schemas/User'

    Pagination:
      type: object
      properties:
        page:
          type: integer
          description: 当前页码
          example: 1
        limit:
          type: integer
          description: 每页数量
          example: 20
        total:
          type: integer
          description: 总记录数
          example: 100
        totalPages:
          type: integer
          description: 总页数
          example: 5

    Error:
      type: object
      properties:
        code:
          type: string
          description: 错误代码
          example: VALIDATION_ERROR
        message:
          type: string
          description: 错误信息
          example: 请求参数验证失败
        details:
          type: array
          items:
            type: object
            properties:
              field:
                type: string
                description: 错误字段
              message:
                type: string
                description: 字段错误信息
      required:
        - code
        - message

  responses:
    BadRequest:
      description: 请求参数错误
      content:
        application/json:
          schema:
            $ref: '#/components/schemas/Error'
    
    Unauthorized:
      description: 未授权访问
      content:
        application/json:
          schema:
            $ref: '#/components/schemas/Error'
    
    NotFound:
      description: 资源不存在
      content:
        application/json:
          schema:
            $ref: '#/components/schemas/Error'

  securitySchemes:
    BearerAuth:
      type: http
      scheme: bearer
      bearerFormat: JWT

security:
  - BearerAuth: []
```

### Spring Boot + Swagger集成

```java
// SwaggerConfig.java
import io.swagger.v3.oas.models.OpenAPI;
import io.swagger.v3.oas.models.info.Contact;
import io.swagger.v3.oas.models.info.Info;
import io.swagger.v3.oas.models.info.License;
import io.swagger.v3.oas.models.servers.Server;
import io.swagger.v3.oas.models.security.SecurityRequirement;
import io.swagger.v3.oas.models.security.SecurityScheme;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;

import java.util.List;

@Configuration
public class SwaggerConfig {
    
    @Bean
    public OpenAPI customOpenAPI() {
        return new OpenAPI()
                .info(new Info()
                        .title("用户管理API")
                        .description("用户注册、登录、信息管理等功能的RESTful API")
                        .version("1.0.0")
                        .contact(new Contact()
                                .name("API支持团队")
                                .email("api-support@example.com"))
                        .license(new License()
                                .name("MIT")
                                .url("https://opensource.org/licenses/MIT")))
                .servers(List.of(
                        new Server().url("https://api.example.com/v1").description("生产环境"),
                        new Server().url("https://staging-api.example.com/v1").description("测试环境"),
                        new Server().url("http://localhost:3000/v1").description("开发环境")
                ))
                .addSecurityItem(new SecurityRequirement().addList("BearerAuth"))
                .components(new io.swagger.v3.oas.models.Components()
                        .addSecuritySchemes("BearerAuth", new SecurityScheme()
                                .type(SecurityScheme.Type.HTTP)
                                .scheme("bearer")
                                .bearerFormat("JWT")));
    }
}

// UserController.java
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.media.Content;
import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.responses.ApiResponse;
import io.swagger.v3.oas.annotations.responses.ApiResponses;
import io.swagger.v3.oas.annotations.security.SecurityRequirement;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import javax.validation.Valid;
import java.util.List;

@RestController
@RequestMapping("/api/v1/users")
@SecurityRequirement(name = "BearerAuth")
public class UserController {
    
    private final UserService userService;
    
    public UserController(UserService userService) {
        this.userService = userService;
    }
    
    @GetMapping
    @Operation(
            summary = "获取用户列表",
            description = "分页获取用户列表，支持搜索和过滤"
    )
    @ApiResponses(value = {
            @ApiResponse(
                    responseCode = "200",
                    description = "成功返回用户列表",
                    content = @Content(
                            mediaType = "application/json",
                            schema = @Schema(implementation = UserListResponse.class)
                    )
            ),
            @ApiResponse(
                    responseCode = "400",
                    description = "请求参数错误",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            ),
            @ApiResponse(
                    responseCode = "401",
                    description = "未授权访问",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            )
    })
    public ResponseEntity<UserListResponse> getUsers(
            @Parameter(description = "页码", example = "1")
            @RequestParam(defaultValue = "1") int page,
            
            @Parameter(description = "每页数量", example = "20")
            @RequestParam(defaultValue = "20") int limit,
            
            @Parameter(description = "搜索关键词", example = "john")
            @RequestParam(required = false) String search
    ) {
        UserListResponse response = userService.getUsers(page, limit, search);
        return ResponseEntity.ok(response);
    }
    
    @PostMapping
    @Operation(
            summary = "创建新用户",
            description = "创建新的用户账户"
    )
    @ApiResponses(value = {
            @ApiResponse(
                    responseCode = "201",
                    description = "用户创建成功",
                    content = @Content(schema = @Schema(implementation = User.class))
            ),
            @ApiResponse(
                    responseCode = "400",
                    description = "请求参数错误",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            ),
            @ApiResponse(
                    responseCode = "409",
                    description = "用户已存在",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            )
    })
    public ResponseEntity<User> createUser(
            @Parameter(description = "用户信息", required = true)
            @Valid @RequestBody CreateUserRequest request
    ) {
        User user = userService.createUser(request);
        return ResponseEntity.status(201).body(user);
    }
    
    @GetMapping("/{userId}")
    @Operation(
            summary = "获取用户详情",
            description = "根据用户ID获取详细信息"
    )
    @ApiResponses(value = {
            @ApiResponse(
                    responseCode = "200",
                    description = "成功返回用户信息",
                    content = @Content(schema = @Schema(implementation = User.class))
            ),
            @ApiResponse(
                    responseCode = "404",
                    description = "用户不存在",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            )
    })
    public ResponseEntity<User> getUserById(
            @Parameter(description = "用户ID", required = true, example = "12345")
            @PathVariable Long userId
    ) {
        User user = userService.getUserById(userId);
        return ResponseEntity.ok(user);
    }
    
    @PutMapping("/{userId}")
    @Operation(
            summary = "更新用户信息",
            description = "更新指定用户的信息"
    )
    @ApiResponses(value = {
            @ApiResponse(
                    responseCode = "200",
                    description = "更新成功",
                    content = @Content(schema = @Schema(implementation = User.class))
            ),
            @ApiResponse(
                    responseCode = "400",
                    description = "请求参数错误",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            ),
            @ApiResponse(
                    responseCode = "404",
                    description = "用户不存在",
                    content = @Content(schema = @Schema(implementation = ErrorResponse.class))
            )
    })
    public ResponseEntity<User> updateUser(
            @Parameter(description = "用户ID", required = true, example = "12345")
            @PathVariable Long userId,
            
            @Parameter(description = "更新信息", required = true)
            @Valid @RequestBody UpdateUserRequest request
    ) {
        User user = userService.updateUser(userId, request);
        return ResponseEntity.ok(user);
    }
}

// DTO类
import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "用户信息")
public class User {
    @Schema(description = "用户ID", example = "12345")
    private Long id;
    
    @Schema(description = "用户名", example = "johndoe")
    private String username;
    
    @Schema(description = "邮箱地址", example = "john@example.com")
    private String email;
    
    @Schema(description = "全名", example = "John Doe")
    private String fullName;
    
    @Schema(description = "头像URL", example = "https://example.com/avatars/john.jpg")
    private String avatar;
    
    @Schema(description = "创建时间")
    private LocalDateTime createdAt;
    
    @Schema(description = "更新时间")
    private LocalDateTime updatedAt;
    
    // getters and setters
}

@Schema(description = "创建用户请求")
public class CreateUserRequest {
    @Schema(description = "用户名", required = true, minLength = 3, maxLength = 50, example = "johndoe")
    private String username;
    
    @Schema(description = "邮箱地址", required = true, format = "email", example = "john@example.com")
    private String email;
    
    @Schema(description = "密码", required = true, minLength = 8, example = "securePassword123")
    private String password;
    
    @Schema(description = "全名", required = true, maxLength = 100, example = "John Doe")
    private String fullName;
    
    // getters and setters
}
```

### 自动化文档生成脚本

```python
#!/usr/bin/env python3
import json
import yaml
import requests
from typing import Dict, List, Any
from pathlib import Path

class APIDocumentationGenerator:
    def __init__(self, config_file: str = "api-docs-config.json"):
        self.config = self.load_config(config_file)
        self.output_dir = Path(self.config.get("output_dir", "docs"))
        self.output_dir.mkdir(exist_ok=True)
    
    def load_config(self, config_file: str) -> Dict:
        """加载配置文件"""
        try:
            with open(config_file, 'r') as f:
                return json.load(f)
        except FileNotFoundError:
            return self.create_default_config(config_file)
    
    def create_default_config(self, config_file: str) -> Dict:
        """创建默认配置"""
        default_config = {
            "output_dir": "docs",
            "formats": ["html", "markdown", "pdf"],
            "api_sources": [
                {
                    "name": "User API",
                    "url": "http://localhost:3000/api-docs",
                    "format": "openapi"
                }
            ],
            "templates": {
                "html": "templates/api-docs.html",
                "markdown": "templates/api-docs.md"
            },
            "validation": {
                "check_examples": True,
                "validate_schemas": True,
                "check
