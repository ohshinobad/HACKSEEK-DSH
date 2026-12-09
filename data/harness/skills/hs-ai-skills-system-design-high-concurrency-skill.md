---
disable-model-invocation: true
name: hs-ai-skills-system-design-high-concurrency-skill
description: "高并发系统设计技能｜当设计高并发系统时，分析并发模式，优化系统性能，解决资源竞争。验证并发架构，设计扩展策略，和最佳实践。"
metadata:
  tags: "高并发系统设计技能,ai-skills,system-design,high-concurrency,skill,md,当设计高并发系统时,分析并发模式,优化系统性能,解决资源竞争,验证并发架构,设计扩展策略,和最佳实践"
  category: "ai-skills"
---

# 高并发系统设计技能

## 概述
高并发系统设计是处理大量并发请求的技术，通过合理的架构设计和优化策略，确保系统在高负载下仍能保持良好的性能和稳定性。高并发设计涉及线程池、缓存、消息队列、数据库优化等多个方面，需要综合考虑性能、可用性和扩展性。

**核心原则**: 好的高并发设计应该水平扩展、异步处理、缓存优先、降级容错。坏的设计会导致性能瓶颈、系统崩溃、用户体验差。

## 何时使用

**始终:**
- 设计高流量网站时
- 处理大量并发请求时
- 优化系统性能时
- 构建分布式系统时
- 设计秒杀系统时
- 处理突发流量时

**触发短语:**
- "如何设计高并发系统？"
- "系统性能优化方案"
- "并发处理策略"
- "负载均衡设计"
- "缓存架构设计"
- "异步处理实现"

## 高并发系统设计技能功能

### 并发控制
- 线程池管理
- 信号量控制
- 限流策略
- 熔断机制
- 降级策略

### 性能优化
- 缓存策略
- 数据库优化
- 连接池管理
- 异步处理
- 批量操作

### 扩展设计
- 水平扩展
- 负载均衡
- 服务拆分
- 数据分片
- 微服务架构

### 监控运维
- 性能监控
- 容量规划
- 故障恢复
- 自动扩容
- 告警机制

## 常见问题

### 性能瓶颈
- **问题**: 响应时间过长
- **原因**: 数据库查询慢，锁竞争，资源不足
- **解决**: 优化数据库，使用缓存，增加资源

- **问题**: 吞吐量低
- **原因**: 单点瓶颈，同步处理，资源浪费
- **解决**: 分布式架构，异步处理，资源池化

### 并发问题
- **问题**: 线程安全问题
- **原因**: 共享资源，竞态条件，死锁
- **解决**: 无锁设计，线程本地存储，分布式锁

- **问题**: 资源竞争
- **原因**: 连接池耗尽，内存不足，CPU过载
- **解决**: 资源池化，限流控制，自动扩容

### 扩展性问题
- **问题**: 无法水平扩展
- **原因**: 状态存储，单点依赖，紧耦合
- **解决**: 无状态设计，分布式存储，服务解耦

## 代码示例

### 线程池配置和管理
```java
// 高并发线程池配置
@Configuration
public class ThreadPoolConfig {
    
    @Bean("taskExecutor")
    public ThreadPoolTaskExecutor taskExecutor() {
        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        
        // 核心线程数 = CPU核心数
        executor.setCorePoolSize(Runtime.getRuntime().availableProcessors());
        
        // 最大线程数 = CPU核心数 * 2
        executor.setMaxPoolSize(Runtime.getRuntime().availableProcessors() * 2);
        
        // 队列容量
        executor.setQueueCapacity(1000);
        
        // 线程名前缀
        executor.setThreadNamePrefix("high-concurrency-");
        
        // 拒绝策略：调用者运行
        executor.setRejectedExecutionHandler(new ThreadPoolExecutor.CallerRunsPolicy());
        
        // 线程空闲时间
        executor.setKeepAliveSeconds(60);
        
        // 允许核心线程超时
        executor.setAllowCoreThreadTimeOut(true);
        
        // 等待所有任务完成后再关闭线程池
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(60);
        
        executor.initialize();
        return executor;
    }
    
    @Bean("ioExecutor")
    public ThreadPoolTaskExecutor ioExecutor() {
        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        
        // IO密集型任务：线程数可以设置更高
        executor.setCorePoolSize(50);
        executor.setMaxPoolSize(200);
        executor.setQueueCapacity(5000);
        executor.setThreadNamePrefix("io-intensive-");
        executor.setRejectedExecutionHandler(new ThreadPoolExecutor.CallerRunsPolicy());
        executor.setKeepAliveSeconds(30);
        executor.setAllowCoreThreadTimeOut(true);
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(30);
        
        executor.initialize();
        return executor;
    }
    
    @Bean("cpuExecutor")
    public ThreadPoolTaskExecutor cpuExecutor() {
        ThreadPoolTaskExecutor executor = new ThreadPoolTaskExecutor();
        
        // CPU密集型任务：线程数等于CPU核心数
        int cpuCount = Runtime.getRuntime().availableProcessors();
        executor.setCorePoolSize(cpuCount);
        executor.setMaxPoolSize(cpuCount);
        executor.setQueueCapacity(100);
        executor.setThreadNamePrefix("cpu-intensive-");
        executor.setRejectedExecutionHandler(new ThreadPoolExecutor.CallerRunsPolicy());
        executor.setKeepAliveSeconds(60);
        executor.setAllowCoreThreadTimeOut(true);
        executor.setWaitForTasksToCompleteOnShutdown(true);
        executor.setAwaitTerminationSeconds(60);
        
        executor.initialize();
        return executor;
    }
}

// 高并发任务执行器
@Service
public class HighConcurrencyTaskExecutor {
    
    private final ThreadPoolTaskExecutor taskExecutor;
    private final ThreadPoolTaskExecutor ioExecutor;
    private final ThreadPoolTaskExecutor cpuExecutor;
    private final MeterRegistry meterRegistry;
    
    public HighConcurrencyTaskExecutor(ThreadPoolTaskExecutor taskExecutor,
                                       ThreadPoolTaskExecutor ioExecutor,
                                       ThreadPoolTaskExecutor cpuExecutor,
                                       MeterRegistry meterRegistry) {
        this.taskExecutor = taskExecutor;
        this.ioExecutor = ioExecutor;
        this.cpuExecutor = cpuExecutor;
        this.meterRegistry = meterRegistry;
    }
    
    // 执行CPU密集型任务
    public CompletableFuture<Object> executeCpuIntensiveTask(Callable<Object> task) {
        Timer.Sample sample = Timer.start(meterRegistry);
        
        return CompletableFuture.supplyAsync(() -> {
            try {
                return task.call();
            } catch (Exception e) {
                throw new RuntimeException(e);
            }
        }, cpuExecutor).whenComplete((result, throwable) -> {
            sample.stop(Timer.builder("cpu.task.execution").register(meterRegistry));
            if (throwable != null) {
                meterRegistry.counter("cpu.task.error").increment();
            }
        });
    }
    
    // 执行IO密集型任务
    public CompletableFuture<Object> executeIOIntensiveTask(Callable<Object> task) {
        Timer.Sample sample = Timer.start(meterRegistry);
        
        return CompletableFuture.supplyAsync(() -> {
            try {
                return task.call();
            } catch (Exception e) {
                throw new RuntimeException(e);
            }
        }, ioExecutor).whenComplete((result, throwable) -> {
            sample.stop(Timer.builder("io.task.execution").register(meterRegistry));
            if (throwable != null) {
                meterRegistry.counter("io.task.error").increment();
            }
        });
    }
    
    // 执行普通任务
    public CompletableFuture<Object> executeGeneralTask(Callable<Object> task) {
        Timer.Sample sample = Timer.start(meterRegistry);
        
        return CompletableFuture.supplyAsync(() -> {
            try {
                return task.call();
            } catch (Exception e) {
                throw new RuntimeException(e);
            }
        }, taskExecutor).whenComplete((result, throwable) -> {
            sample.stop(Timer.builder("general.task.execution").register(meterRegistry));
            if (throwable != null) {
                meterRegistry.counter("general.task.error").increment();
            }
        });
    }
    
    // 批量执行任务
    public CompletableFuture<List<Object>> executeBatchTasks(List<Callable<Object>> tasks, 
                                                         Executor executor) {
        List<CompletableFuture<Object>> futures = tasks.stream()
            .map(task -> CompletableFuture.supplyAsync(() -> {
                try {
                    return task.call();
                } catch (Exception e) {
                    throw new RuntimeException(e);
                }
            }, executor))
            .collect(Collectors.toList());
        
        return CompletableFuture.allOf(futures.toArray(new CompletableFuture[0]))
            .thenApply(v -> futures.stream()
                .map(CompletableFuture::join)
                .collect(Collectors.toList()));
    }
    
    // 获取线程池状态
    public Map<String, Object> getThreadPoolStatus() {
        Map<String, Object> status = new HashMap<>();
        
        status.put("taskExecutor", getExecutorStatus(taskExecutor));
        status.put("ioExecutor", getExecutorStatus(ioExecutor));
        status.put("cpuExecutor", getExecutorStatus(cpuExecutor));
        
        return status;
    }
    
    private Map<String, Object> getExecutorStatus(ThreadPoolTaskExecutor executor) {
        Map<String, Object> status = new HashMap<>();
        
        ThreadPoolExecutor threadPoolExecutor = executor.getThreadPoolExecutor();
        
        status.put("corePoolSize", threadPoolExecutor.getCorePoolSize());
        status.put("maximumPoolSize", threadPoolExecutor.getMaximumPoolSize());
        status.put("activeCount", threadPoolExecutor.getActiveCount());
        status.put("poolSize", threadPoolExecutor.getPoolSize());
        status.put("queueSize", threadPoolExecutor.getQueue().size());
        status.put("completedTaskCount", threadPoolExecutor.getCompletedTaskCount());
        status.put("taskCount", threadPoolExecutor.getTaskCount());
        
        return status;
    }
}
```

### 限流和熔断机制
```java
// 限流器配置
@Configuration
public class RateLimiterConfig {
    
    @Bean
    public RateLimiter apiRateLimiter() {
        // 每秒1000个请求
        return RateLimiter.create(1000.0);
    }
    
    @Bean
    public RateLimiter databaseRateLimiter() {
        // 每秒500个请求
        return RateLimiter.create(500.0);
    }
    
    @Bean
    public Semaphore concurrentSemaphore() {
        // 最大100个并发
        return new Semaphore(100);
    }
    
    @Bean
    public Map<String, RateLimiter> endpointRateLimiters() {
        Map<String, RateLimiter> limiters = new HashMap<>();
        
        // 不同端点的不同限流策略
        limiters.put("/api/users", RateLimiter.create(100.0));     // 每秒100个
        limiters.put("/api/orders", RateLimiter.create(50.0));     // 每秒50个
        limiters.put("/api/products", RateLimiter.create(200.0));   // 每秒200个
        
        return limiters;
    }
}

// 熔断器配置
@Configuration
public class CircuitBreakerConfig {
    
    @Bean
    public CircuitBreaker apiCircuitBreaker() {
        CircuitBreakerConfig config = CircuitBreakerConfig.custom()
            .failureRateThreshold(50)                    // 失败率阈值50%
            .waitDurationInOpenState(Duration.ofSeconds(30))  // 熔断30秒
            .slidingWindowType(SlidingWindowType.COUNT_BASED)
            .slidingWindowSize(10)                    // 滑动窗口大小
            .minimumNumberOfCalls(5)                   // 最少调用次数
            .build();
        
        return CircuitBreaker.of("apiCircuitBreaker", config);
    }
    
    @Bean
    public CircuitBreaker databaseCircuitBreaker() {
        CircuitBreakerConfig config = CircuitBreakerConfig.custom()
            .failureRateThreshold(30)                    // 失败率阈值30%
            .waitDurationInOpenState(Duration.ofSeconds(60))  // 熔断60秒
            .slidingWindowType(SlidingWindowType.TIME_BASED)
            .slidingWindowSize(Duration.ofMinutes(1))    // 滑动窗口1分钟
            .minimumNumberOfCalls(10)                  // 最少调用次数
            .build();
        
        return CircuitBreaker.of("databaseCircuitBreaker", config);
    }
}

// 高并发控制器
@RestController
@RequestMapping("/api/high-concurrency")
public class HighConcurrencyController {
    
    private final RateLimiter apiRateLimiter;
    private final RateLimiter databaseRateLimiter;
    private final Map<String, RateLimiter> endpointRateLimiters;
    private final Semaphore concurrentSemaphore;
    private final CircuitBreaker apiCircuitBreaker;
    private final CircuitBreaker databaseCircuitBreaker;
    private final HighConcurrencyTaskExecutor taskExecutor;
    
    public HighConcurrencyController(RateLimiter apiRateLimiter,
                                     RateLimiter databaseRateLimiter,
                                     Map<String, RateLimiter> endpointRateLimiters,
                                     Semaphore concurrentSemaphore,
                                     CircuitBreaker apiCircuitBreaker,
                                     CircuitBreaker databaseCircuitBreaker,
                                     HighConcurrencyTaskExecutor taskExecutor) {
        this.apiRateLimiter = apiRateLimiter;
        this.databaseRateLimiter = databaseRateLimiter;
        this.endpointRateLimiters = endpointRateLimiters;
        this.concurrentSemaphore = concurrentSemaphore;
        this.apiCircuitBreaker = apiCircuitBreaker;
        this.databaseCircuitBreaker = databaseCircuitBreaker;
        this.taskExecutor = taskExecutor;
    }
    
    // 高并发用户查询
    @GetMapping("/users/{id}")
    public CompletableFuture<ResponseEntity<User>> getUser(@PathVariable String id) {
        // 端点限流
        RateLimiter endpointLimiter = endpointRateLimiters.get("/api/users");
        if (endpointLimiter != null && !endpointLimiter.tryAcquire()) {
            return CompletableFuture.completedFuture(
                ResponseEntity.status(HttpStatus.TOO_MANY_REQUESTS).build());
        }
        
        // 全局限流
        if (!apiRateLimiter.tryAcquire()) {
            return CompletableFuture.completedFuture(
                ResponseEntity.status(HttpStatus.TOO_MANY_REQUESTS).build());
        }
        
        // 并发控制
        if (!concurrentSemaphore.tryAcquire()) {
            return CompletableFuture.completedFuture(
                ResponseEntity.status(HttpStatus.SERVICE_UNAVAILABLE).build());
        }
        
        try {
            // 使用熔断器执行查询
            Supplier<User> supplier = CircuitBreaker.decorateSupplier(
                databaseCircuitBreaker, () -> findUserById(id));
            
            User user = supplier.get();
            
            return CompletableFuture.completedFuture(
                ResponseEntity.ok(user));
                
        } catch (Exception e) {
            return CompletableFuture.completedFuture(
                ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).build());
        } finally {
            concurrentSemaphore.release();
        }
    }
    
    // 批量用户查询
    @PostMapping("/users/batch")
    public CompletableFuture<ResponseEntity<List<User>>> getUsersBatch(@RequestBody List<String> userIds) {
        // 检查请求数量限制
        if (userIds.size() > 100) {
            return CompletableFuture.completedFuture(
                ResponseEntity.badRequest().build());
        }
        
        // 数据库限流
        if (!databaseRateLimiter.tryAcquire(userIds.size())) {
            return CompletableFuture.completedFuture(
                ResponseEntity.status(HttpStatus.TOO_MANY_REQUESTS).build());
        }
        
        // 并发查询
        List<Callable<User>> tasks = userIds.stream()
            .map(id -> (Callable<User>) () -> findUserById(id))
            .collect(Collectors.toList());
        
        return taskExecutor.executeBatchTasks(tasks, taskExecutor.getTaskExecutor())
            .thenApply(users -> ResponseEntity.ok(users))
            .exceptionally(throwable -> 
                ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR).build());
    }
    
    // 异步任务处理
    @PostMapping("/tasks")
    public CompletableFuture<ResponseEntity<String>> submitTask(@RequestBody TaskRequest request) {
        // 限流检查
        if (!apiRateLimiter.tryAcquire()) {
            return CompletableFuture.completedFuture(
                ResponseEntity.status(HttpStatus.TOO_MANY_REQUESTS).build());
        }
        
        // 异步执行任务
        return taskExecutor.executeIOIntensiveTask(() -> processTask(request))
            .thenApply(result -> ResponseEntity.ok("Task completed: " + result))
            .exceptionally(throwable -> 
                ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR)
                    .body("Task failed: " + throwable.getMessage()));
    }
    
    // 系统状态监控
    @GetMapping("/status")
    public ResponseEntity<Map<String, Object>> getSystemStatus() {
        Map<String, Object> status = new HashMap<>();
        
        // 线程池状态
        status.put("threadPools", taskExecutor.getThreadPoolStatus());
        
        // 限流器状态
        status.put("rateLimiters", Map.of(
            "apiRateLimiter", apiRateLimiter.getRate(),
            "databaseRateLimiter", databaseRateLimiter.getRate()
        ));
        
        // 熔断器状态
        status.put("circuitBreakers", Map.of(
            "apiCircuitBreaker", apiCircuitBreaker.getState(),
            "databaseCircuitBreaker", databaseCircuitBreaker.getState()
        ));
        
        // 信号量状态
        status.put("semaphore", Map.of(
            "availablePermits", concurrentSemaphore.availablePermits(),
            "queueLength", concurrentSemaphore.getQueueLength()
        ));
        
        return ResponseEntity.ok(status);
    }
    
    private User findUserById(String id) {
        // 模拟数据库查询
        try {
            Thread.sleep(10); // 模拟查询延迟
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
        
        User user = new User();
        user.setId(id);
        user.setName("User-" + id);
        user.setEmail("user-" + id + "@example.com");
        
        return user;
    }
    
    private Object processTask(TaskRequest request) {
        // 模拟任务处理
        try {
            Thread.sleep(100); // 模拟处理时间
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
        
        return "Processed: " + request.getData();
    }
}
```

### 缓存架构实现
```java
// 多级缓存配置
@Configuration
public class MultiLevelCacheConfig {
    
    @Bean
    public CacheManager caffeineCacheManager() {
        CaffeineCacheManager cacheManager = new CaffeineCacheManager();
        cacheManager.setCaffeine(Caffeine.newBuilder()
            .maximumSize(10000)
            .expireAfterWrite(10, TimeUnit.MINUTES)
            .recordStats());
        
        return cacheManager;
    }
    
    @Bean
    public RedisTemplate<String, Object> redisTemplate(RedisConnectionFactory connectionFactory) {
        RedisTemplate<String, Object> template = new RedisTemplate<>();
        template.setConnectionFactory(connectionFactory);
        template.setKeySerializer(new StringRedisSerializer());
        template.setValueSerializer(new GenericJackson2JsonRedisSerializer());
        template.setHashKeySerializer(new StringRedisSerializer());
        template.setHashValueSerializer(new GenericJackson2JsonRedisSerializer());
        template.afterPropertiesSet();
        
        return template;
    }
    
    @Bean
    public CacheManager redisCacheManager(RedisTemplate<String, Object> redisTemplate) {
        RedisCacheWriter cacheWriter = RedisCacheWriter.nonLockingRedisCacheWriter(redisTemplate.getConnectionFactory());
        RedisCacheConfiguration cacheConfig = RedisCacheConfiguration.defaultCacheConfig()
            .entryTtl(Duration.ofMinutes(30))
            .serializeKeysWith(RedisSerializationContext.SerializationPair.fromSerializer(new StringRedisSerializer()))
            .serializeValuesWith(RedisSerializationContext.SerializationPair.fromSerializer(new GenericJackson2JsonRedisSerializer()));
        
        return new RedisCacheManager(cacheWriter, cacheConfig);
    }
}

// 多级缓存服务
@Service
public class MultiLevelCacheService {
    
    private final CacheManager caffeineCacheManager;
    private final CacheManager redisCacheManager;
    private final RedisTemplate<String, Object> redisTemplate;
    private final MeterRegistry meterRegistry;
    
    public MultiLevelCacheService(CacheManager caffeineCacheManager,
                                  CacheManager redisCacheManager,
                                  RedisTemplate<String, Object> redisTemplate,
                                  MeterRegistry meterRegistry) {
        this.caffeineCacheManager = caffeineCacheManager;
        this.redisCacheManager = redisCacheManager;
        this.redisTemplate = redisTemplate;
        this.meterRegistry = meterRegistry;
    }
    
    // 获取数据（多级缓存）
    public <T> T get(String key, Class<T> type, Supplier<T> dataLoader) {
        Timer.Sample sample = Timer.start(meterRegistry);
        
        try {
            // L1缓存：本地缓存
            T value = getFromCaffeine(key, type);
            if (value != null) {
                meterRegistry.counter("cache.hit", Tags.of("level", "caffeine")).increment();
                return value;
            }
            
            // L2缓存：Redis缓存
            value = getFromRedis(key, type);
            if (value != null) {
                // 回填到L1缓存
                putToCaffeine(key, value);
                meterRegistry.counter("cache.hit", Tags.of("level", "redis")).increment();
                return value;
            }
            
            // 缓存未命中，从数据源加载
       
