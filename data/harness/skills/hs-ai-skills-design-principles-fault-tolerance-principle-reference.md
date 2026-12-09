---
disable-model-invocation: true
name: hs-ai-skills-design-principles-fault-tolerance-principle-reference
description: "容错性原则 - 参考实现｜# 容错性原则 - 参考实现"
metadata:
  tags: "容错性原则,参考实现,ai-skills,design-principles,fault-tolerance-principle,reference,md"
  category: "ai-skills"
---

# 容错性原则 - 参考实现

> 完整的容错模式参考实现，涵盖熔断器、舱壁隔离、重试退避、超时控制和优雅降级。

---

## 核心原理与设计

### 容错性原则概述

容错性原则（Fault Tolerance Principle）要求系统在部分组件故障时仍能继续提供服务。核心思想：

1. **故障是必然的** — 网络会断、服务会挂、磁盘会满，设计时必须假设故障会发生
2. **快速失败优于长时间等待** — 及时发现并响应故障，避免资源浪费
3. **隔离故障传播** — 一个组件的故障不应导致整个系统不可用
4. **优雅降级** — 在能力受限时提供有限但可用的服务

### 核心容错模式

```
┌─────────────────────────────────────────────────┐
│                    客户端请求                      │
├─────────────────────────────────────────────────┤
│  ┌───────────┐  ┌───────────┐  ┌─────────────┐ │
│  │  超时控制   │  │  重试退避   │  │  熔断器      │ │
│  │ (Timeout)  │  │  (Retry)  │  │ (Circuit    │ │
│  │           │  │           │  │  Breaker)   │ │
│  └───────────┘  └───────────┘  └─────────────┘ │
│  ┌───────────┐  ┌───────────┐  ┌─────────────┐ │
│  │  舱壁隔离   │  │  降级方案   │  │  负载脱落    │ │
│  │ (Bulkhead)│  │ (Fallback)│  │ (Load      │ │
│  │           │  │           │  │  Shedding)  │ │
│  └───────────┘  └───────────┘  └─────────────┘ │
├─────────────────────────────────────────────────┤
│                    外部依赖                       │
└─────────────────────────────────────────────────┘
```

### 模式之间的协作关系

```
请求 → 舱壁(限流) → 熔断器(判断) → 超时(限时) → 重试(恢复) → 调用
                                                            ↓
                                                         失败?
                                                            ↓
                                                       降级(兜底)
```

---

## Java 参考实现

### 熔断器实现 (Circuit Breaker)

```java
import java.time.Duration;
import java.time.Instant;
import java.util.concurrent.atomic.AtomicInteger;
import java.util.concurrent.atomic.AtomicReference;
import java.util.function.Supplier;

/**
 * 熔断器实现
 *
 * 状态转换: CLOSED → OPEN → HALF_OPEN → CLOSED
 *          (正常)   (熔断)  (试探)      (恢复)
 */
public class CircuitBreaker {

    public enum State { CLOSED, OPEN, HALF_OPEN }

    private final String name;
    private final int failureThreshold;
    private final int successThreshold;
    private final Duration openTimeout;

    private final AtomicReference<State> state = new AtomicReference<>(State.CLOSED);
    private final AtomicInteger failureCount = new AtomicInteger(0);
    private final AtomicInteger successCount = new AtomicInteger(0);
    private volatile Instant openedAt;

    public CircuitBreaker(String name, int failureThreshold,
                          int successThreshold, Duration openTimeout) {
        this.name = name;
        this.failureThreshold = failureThreshold;
        this.successThreshold = successThreshold;
        this.openTimeout = openTimeout;
    }

    public <T> T execute(Supplier<T> action, Supplier<T> fallback) {
        if (!allowRequest()) {
            System.out.printf("[熔断器:%s] 状态=OPEN，执行降级%n", name);
            return fallback.get();
        }

        try {
            T result = action.get();
            onSuccess();
            return result;
        } catch (Exception e) {
            onFailure();
            if (state.get() == State.OPEN) {
                System.out.printf("[熔断器:%s] 失败次数达阈值，熔断器打开%n", name);
                return fallback.get();
            }
            throw e;
        }
    }

    private boolean allowRequest() {
        State currentState = state.get();
        if (currentState == State.CLOSED) {
            return true;
        }
        if (currentState == State.OPEN) {
            // 检查是否超过等待时间，可以进入半开状态
            if (Instant.now().isAfter(openedAt.plus(openTimeout))) {
                if (state.compareAndSet(State.OPEN, State.HALF_OPEN)) {
                    successCount.set(0);
                    System.out.printf("[熔断器:%s] 进入半开状态%n", name);
                }
                return true;
            }
            return false;
        }
        // HALF_OPEN: 允许有限请求通过
        return true;
    }

    private void onSuccess() {
        if (state.get() == State.HALF_OPEN) {
            int count = successCount.incrementAndGet();
            if (count >= successThreshold) {
                state.set(State.CLOSED);
                failureCount.set(0);
                System.out.printf("[熔断器:%s] 恢复正常，熔断器关闭%n", name);
            }
        } else {
            failureCount.set(0);
        }
    }

    private void onFailure() {
        int count = failureCount.incrementAndGet();
        if (state.get() == State.HALF_OPEN) {
            state.set(State.OPEN);
            openedAt = Instant.now();
        } else if (count >= failureThreshold) {
            state.set(State.OPEN);
            openedAt = Instant.now();
        }
    }

    public State getState() { return state.get(); }
    public int getFailureCount() { return failureCount.get(); }
}
```

### 舱壁隔离实现 (Bulkhead with Thread Pools)

```java
import java.util.concurrent.*;
import java.util.function.Supplier;

/**
 * 舱壁隔离 — 使用独立线程池隔离不同依赖的调用
 */
public class Bulkhead<T> {

    private final String name;
    private final ExecutorService executor;
    private final Semaphore semaphore;
    private final Duration timeout;

    public Bulkhead(String name, int maxConcurrency, int queueSize, Duration timeout) {
        this.name = name;
        this.timeout = timeout;
        this.semaphore = new Semaphore(maxConcurrency);
        this.executor = new ThreadPoolExecutor(
            maxConcurrency,                          // 核心线程数
            maxConcurrency,                          // 最大线程数
            60L, TimeUnit.SECONDS,                   // 空闲超时
            new ArrayBlockingQueue<>(queueSize),     // 有界队列
            new ThreadPoolExecutor.AbortPolicy()     // 队列满时拒绝
        );
    }

    public T execute(Callable<T> task, Supplier<T> fallback) {
        if (!semaphore.tryAcquire()) {
            System.out.printf("[舱壁:%s] 并发数已满，执行降级%n", name);
            return fallback.get();
        }

        try {
            Future<T> future = executor.submit(task);
            return future.get(timeout.toMillis(), TimeUnit.MILLISECONDS);
        } catch (TimeoutException e) {
            System.out.printf("[舱壁:%s] 执行超时，执行降级%n", name);
            return fallback.get();
        } catch (RejectedExecutionException e) {
            System.out.printf("[舱壁:%s] 线程池已满，执行降级%n", name);
            return fallback.get();
        } catch (ExecutionException e) {
            throw new RuntimeException("舱壁内部执行异常", e.getCause());
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
            return fallback.get();
        } finally {
            semaphore.release();
        }
    }

    public void shutdown() {
        executor.shutdown();
    }
}
```

### 重试与退避实现 (Retry with Backoff)

```java
import java.time.Duration;
import java.util.concurrent.ThreadLocalRandom;
import java.util.function.Predicate;
import java.util.function.Supplier;

/**
 * 重试机制 — 支持指数退避和随机抖动
 */
public class Retry {

    private final int maxAttempts;
    private final Duration baseDelay;
    private final Duration maxDelay;
    private final Predicate<Exception> retryableCheck;

    public Retry(int maxAttempts, Duration baseDelay, Duration maxDelay,
                 Predicate<Exception> retryableCheck) {
        this.maxAttempts = maxAttempts;
        this.baseDelay = baseDelay;
        this.maxDelay = maxDelay;
        this.retryableCheck = retryableCheck;
    }

    public <T> T execute(Supplier<T> action) {
        Exception lastException = null;

        for (int attempt = 1; attempt <= maxAttempts; attempt++) {
            try {
                T result = action.get();
                if (attempt > 1) {
                    System.out.printf("[重试] 第%d次尝试成功%n", attempt);
                }
                return result;
            } catch (Exception e) {
                lastException = e;

                if (!retryableCheck.test(e)) {
                    throw new RuntimeException("不可重试的异常", e);
                }

                if (attempt < maxAttempts) {
                    Duration delay = calculateDelay(attempt);
                    System.out.printf("[重试] 第%d次失败，%dms后重试: %s%n",
                        attempt, delay.toMillis(), e.getMessage());
                    sleep(delay);
                }
            }
        }

        throw new RuntimeException(
            String.format("重试%d次后仍然失败", maxAttempts), lastException);
    }

    private Duration calculateDelay(int attempt) {
        // 指数退避: baseDelay * 2^(attempt-1)
        long exponentialMs = baseDelay.toMillis() * (1L << (attempt - 1));
        long cappedMs = Math.min(exponentialMs, maxDelay.toMillis());
        // 添加随机抖动: [0, cappedMs]
        long jitter = ThreadLocalRandom.current().nextLong(0, cappedMs + 1);
        return Duration.ofMillis(jitter);
    }

    private void sleep(Duration duration) {
        try {
            Thread.sleep(duration.toMillis());
        } catch (InterruptedException e) {
            Thread.currentThread().interrupt();
        }
    }

    // 构建器模式
    public static Builder builder() { return new Builder(); }

    public static class Builder {
        private int maxAttempts = 3;
        private Duration baseDelay = Duration.ofMillis(200);
        private Duration maxDelay = Duration.ofSeconds(5);
        private Predicate<Exception> retryableCheck = e -> true;

        public Builder maxAttempts(int n) { this.maxAttempts = n; return this; }
        public Builder baseDelay(Duration d) { this.baseDelay = d; return this; }
        public Builder maxDelay(Duration d) { this.maxDelay = d; return this; }
        public Builder retryOn(Predicate<Exception> check) {
            this.retryableCheck = check; return this;
        }

        public Retry build() {
            return new Retry(maxAttempts, baseDelay, maxDelay, retryableCheck);
        }
    }
}
```

### 完整的弹性服务示例：无保护 vs 全保护

```java
// ❌ 无保护版本 — 任何故障都会导致整个服务不可用
public class FragileOrderService {

    private final PaymentClient paymentClient;
    private final InventoryClient inventoryClient;
    private final NotificationClient notificationClient;

    public OrderResult createOrder(Order order) {
        // 没有超时：paymentClient卡住 → 线程阻塞
        PaymentResult payment = paymentClient.charge(order.getAmount());

        // 没有重试：网络抖动 → 直接失败
        InventoryResult inventory = inventoryClient.reserve(order.getItems());

        // 没有隔离：notificationClient慢 → 影响所有订单
        notificationClient.sendConfirmation(order.getUserId());

        return new OrderResult(order.getId(), "SUCCESS");
    }
}
```

```java
// ✅ 全保护版本 — 具备完整的容错能力
public class ResilientOrderService {

    private final PaymentClient paymentClient;
    private final InventoryClient inventoryClient;
    private final NotificationClient notificationClient;

    // 每个依赖独立的熔断器
    private final CircuitBreaker paymentBreaker =
        new CircuitBreaker("payment", 5, 3, Duration.ofSeconds(30));
    private final CircuitBreaker inventoryBreaker =
        new CircuitBreaker("inventory", 3, 2, Duration.ofSeconds(15));
    private final CircuitBreaker notificationBreaker =
        new CircuitBreaker("notification", 3, 1, Duration.ofSeconds(10));

    // 每个依赖独立的舱壁
    private final Bulkhead<PaymentResult> paymentBulkhead =
        new Bulkhead<>("payment", 10, 20, Duration.ofSeconds(5));
    private final Bulkhead<InventoryResult> inventoryBulkhead =
        new Bulkhead<>("inventory", 8, 15, Duration.ofSeconds(3));

    // 重试策略
    private final Retry paymentRetry = Retry.builder()
        .maxAttempts(3)
        .baseDelay(Duration.ofMillis(500))
        .maxDelay(Duration.ofSeconds(5))
        .retryOn(e -> e instanceof java.net.SocketTimeoutException
                   || e instanceof java.io.IOException)
        .build();

    public OrderResult createOrder(Order order) {
        // 支付：舱壁 → 熔断器 → 重试 → 超时 → 降级
        PaymentResult payment = paymentBulkhead.execute(
            () -> paymentBreaker.execute(
                () -> paymentRetry.execute(
                    () -> paymentClient.chargeWithTimeout(
                        order.getAmount(), Duration.ofSeconds(5))),
                () -> PaymentResult.pending("支付排队中，稍后确认")
            ),
            () -> PaymentResult.pending("系统繁忙，支付稍后处理")
        );

        // 库存：舱壁 → 熔断器 → 超时 → 降级
        InventoryResult inventory = inventoryBulkhead.execute(
            () -> inventoryBreaker.execute(
                () -> inventoryClient.reserveWithTimeout(
                    order.getItems(), Duration.ofSeconds(3)),
                () -> InventoryResult.fromCache(order.getItems())
            ),
            () -> InventoryResult.fromCache(order.getItems())
        );

        // 通知：非关键路径，异步 + 熔断 + 静默降级
        CompletableFuture.runAsync(() -> {
            notificationBreaker.execute(
                () -> {
                    notificationClient.sendConfirmation(order.getUserId());
                    return null;
                },
                () -> null  // 通知失败不影响订单
            );
        });

        return new OrderResult(order.getId(),
            payment.isPending() ? "PENDING" : "SUCCESS");
    }
}
```

---

## Python 参考实现

### 熔断器装饰器 (Circuit Breaker Decorator)

```python
import time
import threading
from enum import Enum
from functools import wraps
from typing import Callable, Optional, TypeVar, Any

T = TypeVar('T')


class CircuitState(Enum):
    CLOSED = "CLOSED"
    OPEN = "OPEN"
    HALF_OPEN = "HALF_OPEN"


class CircuitOpenError(Exception):
    """熔断器打开时抛出的异常"""
    pass


class CircuitBreaker:
    """
    熔断器实现

    用法:
        breaker = CircuitBreaker("payment", failure_threshold=5)

        @breaker
        def call_payment(amount):
            return payment_client.charge(amount)
    """

    def __init__(
        self,
        name: str,
        failure_threshold: int = 5,
        success_threshold: int = 3,
        open_timeout: float = 30.0,
        fallback: Optional[Callable] = None,
    ):
        self.name = name
        self.failure_threshold = failure_threshold
        self.success_threshold = success_threshold
        self.open_timeout = open_timeout
        self.fallback = fallback

        self._state = CircuitState.CLOSED
        self._failure_count = 0
        self._success_count = 0
        self._opened_at: float = 0
        self._lock = threading.Lock()

    @property
    def state(self) -> CircuitState:
        with self._lock:
            if self._state == CircuitState.OPEN:
                if time.time() - self._opened_at >= self.open_timeout:
                    self._state = CircuitState.HALF_OPEN
                    self._success_count = 0
            return self._state

    def __call__(self, func: Callable) -> Callable:
        @wraps(func)
        def wrapper(*args, **kwargs):
            return self.execute(lambda: func(*args, **kwargs))
        wrapper.circuit_breaker = self
        return wrapper

    def execute(self, action: Callable[[], T]) -> T:
        current_state = self.state

        if current_state == CircuitState.OPEN:
            if self.fallback:
                return self.fallback()
            raise CircuitOpenError(
                f"熔断器 [{self.name}] 已打开，"
                f"将在 {self.open_timeout}s 后尝试恢复"
            )

        try:
            result = action()
            self._on_success()
            return result
        except Exception as e:
            self._on_failure()
            if self.state == CircuitState.OPEN and self.fallback:
                return self.fallback()
            raise

    def _on_success(self):
        with self._lock:
            if self._state == CircuitState.HALF_OPEN:
                self._success_count += 1
                if self._success_count >= self.success_threshold:
                    self._state = CircuitState.CLOSED
                    self._failure_count = 0
                    print(f"[熔断器:{self.name}] 恢复正常")
            else:
                self._failure_count = 0

    def _on_failure(self):
        with self._lock:
            self._failure_count += 1
            if self._state == CircuitState.HALF_OPEN:
                self._state = CircuitState.OPEN
                self._opened_at = time.time()
            elif self._failure_count >= self.failure_threshold:
                self._state = CircuitState.OPEN
                self._opened_at = time.time()
                print(f"[熔断器:{self.name}] 打开! 失败次数={self._failure_count}")


# 使用示例
payment_breaker = CircuitBreaker(
    "payment",
    failure_threshold=5,
    success_threshold=3,
    open_timeout=30.0,
    fallback=lambda: {"status": "pending", "message": "支付排队中"},
)

@payment_breaker
def charge_payment(amount: float) -> dict:
    """带熔断器保护的支付调用"""
    return payment_client.charge(amount)
```

### 重试与退避 (Retry with Backoff)

```python
import time
import random
from functools import wraps
from typing import Callable, Type, Tuple, Optional

def retry_with_backoff(
    max_attempts: int = 3,
    base_delay: float = 0.2,
    max_delay: float = 5.0,
    retryable_exceptions: Tuple[Type[Exception], ...] = (Exception,),
    fallback: Optional[Callable] = None,
):
    """
    重试装饰器，支持指数退避和随机抖动

    用法:
        @retry_with_backoff(max_attempts=3, retryable_exceptions=(TimeoutError, ConnectionError))
        def call_api():
            return requests.get(url, timeout=3)
    """
    def decorator(func: Callable) -> Callable:
        @wraps(func)
        def wrapper(*args, **kwargs):
            last_exception = None

            for attempt in range(1, max_attempts + 1):
                try:
                    result = func(*args, **kwargs)
                    if attempt > 1:
                        print(f"[重试] {func.__name__} 第{attempt}次尝试成功")
                    return result
                except retryable_exceptions as e:
                    last_exception = e
                    if attempt < max_attempts:
                        delay = _calculate_delay(attempt, base_delay, max_delay)
                        print(
                            f"[重试] {func.__name__} 第{attempt}次失败, "
                            f"{delay:.2f}s后重试: {e}"
                        )
                        time.sleep(delay)
                except Exception as e:
                    # 不可重试的异常，直接抛出
                    raise

            if fallback:
                print(f"[重试] {func.__name__} {max_attempts}次均失败，执行降级")
                return fallback(*args, **kwargs)

            raise RuntimeError(
                f"{func.__name__} 重试{max_attempts}次后失败"
            ) from last_exception

        return wrapper
    return decorator


def _calculate_delay(attempt: int, base_delay: float, max_delay: float) -> float:
    """指数退避 + 随机抖动"""
    exponential = base_delay * (2 ** (attempt - 1))
    capped = min(exponential, max_delay)
    jitter = random.uniform(0, capped)
    return jitter


# 使用示例
@retry_with_backoff(
    max_attempts=3,
    base_delay=0.5,
    max_delay=5.0,
    retryable_exceptions=(TimeoutError, ConnectionError, OSError),
    fallback=lambda user_id: {"recommendations": get_popular_items()},
)
def get_recommendations(user_id: str) -> dict:
    """获取推荐，带重试和降级"""
    response = requests.get(
        f"{RECOMMENDATION_URL}/users/{user_id}/recommendations",
        timeout=2,
    )
    response.raise_for_status()
    return response.json()
```

### 超时包装器 (Timeout Wrapper)

```python
import asyncio
from typing import TypeVar, Optional, Callable, Awaitable
from concurrent.futures import ThreadPoolExecutor, TimeoutError as FuturesTimeout

T = TypeVar('T')

# --- 同步版本 ---

_executor = ThreadPoolExecutor(max_workers=20)

def call_with_timeout(
    func: Callable[..., T],
    timeout_seconds: float,
    *args,
    fallback: Optional[T] = None,
    **kwargs,
) -> T:
    """
    为同步函数添加超时控制

    用法:
        result = call_with_timeout(
            payment_client.charge, 3.0, amount=100,
            fallback=PaymentResult.pending()
        )
    """
    future = _executor.submit(func, *args, **kwargs)
    try:
        return future.result(timeout=timeout_seconds)
    except FuturesTimeout:
        future.cancel()
       
