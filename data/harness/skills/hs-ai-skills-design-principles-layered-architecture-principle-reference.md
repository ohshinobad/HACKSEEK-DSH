---
disable-model-invocation: true
name: hs-ai-skills-design-principles-layered-architecture-principle-reference
description: "分层架构原则 - 参考实现｜# 分层架构原则 - 参考实现"
metadata:
  tags: "分层架构原则,参考实现,ai-skills,design-principles,layered-architecture-principle,reference,md"
  category: "ai-skills"
---

# 分层架构原则 - 参考实现

## 核心原理

分层架构将系统按职责划分为独立的层，每层只依赖其直接下层，**上层定义需求，下层提供实现**。这是管理大型系统复杂性的基础模式。

### 关键设计要点

| 要点 | 说明 | 应用场景 |
|------|------|---------|
| 单向依赖 | 上层依赖下层，下层不得反向依赖 | 所有层间交互 |
| 职责单一 | 每层只处理一类关注点 | 层划分决策 |
| 接口隔离 | 层间通过接口通信，非具体实现 | 层边界设计 |
| DTO 隔离 | 每层使用自己的数据结构 | 数据传递 |

---

## 完整场景：订单管理系统（四层架构）

```
请求流转：

HTTP Request
    ↓
┌─────────────────────────┐
│ Controller (表现层)       │  接收请求、参数校验、返回响应
│ OrderController          │
└────────────┬────────────┘
             ↓
┌─────────────────────────┐
│ AppService (应用服务层)   │  用例编排、事务管理、DTO 转换
│ OrderAppService          │
└────────────┬────────────┘
             ↓
┌─────────────────────────┐
│ Domain (领域层)           │  业务规则、领域模型、值对象
│ Order, OrderItem, Money  │
└────────────┬────────────┘
             ↓
┌─────────────────────────┐
│ Repository (基础设施层)   │  数据持久化、外部服务调用
│ OrderRepositoryImpl      │
└─────────────────────────┘
```

---

## Java 完整参考实现

### ❌ 反面示例：Controller 直接操作数据库

```java
// ❌ 所有逻辑集中在 Controller，无分层可言
@RestController
@RequestMapping("/api/orders")
public class OrderController {

    @Autowired
    private JdbcTemplate jdbcTemplate;

    @PostMapping
    public ResponseEntity<Map<String, Object>> createOrder(@RequestBody Map<String, Object> body) {
        String customerId = (String) body.get("customerId");
        List<Map<String, Object>> items = (List<Map<String, Object>>) body.get("items");

        // 业务逻辑在 Controller 中
        BigDecimal total = BigDecimal.ZERO;
        for (Map<String, Object> item : items) {
            int qty = (int) item.get("quantity");
            BigDecimal price = new BigDecimal(item.get("price").toString());
            total = total.add(price.multiply(BigDecimal.valueOf(qty)));
        }

        // 折扣逻辑也在 Controller 中
        if (total.compareTo(new BigDecimal("1000")) > 0) {
            total = total.multiply(new BigDecimal("0.9")); // 九折
        }

        // 直接执行 SQL
        String orderId = UUID.randomUUID().toString();
        jdbcTemplate.update(
            "INSERT INTO orders (id, customer_id, total, status) VALUES (?, ?, ?, ?)",
            orderId, customerId, total, "CREATED"
        );

        for (Map<String, Object> item : items) {
            jdbcTemplate.update(
                "INSERT INTO order_items (order_id, product_id, quantity, price) VALUES (?, ?, ?, ?)",
                orderId, item.get("productId"), item.get("quantity"), item.get("price")
            );
        }

        // 直接返回内部数据结构
        Map<String, Object> result = new HashMap<>();
        result.put("orderId", orderId);
        result.put("total", total);
        result.put("status", "CREATED");
        return ResponseEntity.ok(result);
    }

    @GetMapping("/{id}")
    public ResponseEntity<Map<String, Object>> getOrder(@PathVariable String id) {
        Map<String, Object> order = jdbcTemplate.queryForMap(
            "SELECT * FROM orders WHERE id = ?", id
        );
        return ResponseEntity.ok(order); // 数据库行直接暴露
    }
}
```

**问题：** 参数校验、业务逻辑、SQL、响应格式化全部混在一个方法中，无法测试、无法复用。

---

### ✅ 正面示例：标准四层架构

#### 1. 领域层 (Domain)

```java
// === 值对象 ===
public class OrderId {
    private final String value;

    public OrderId(String value) {
        if (value == null || value.isBlank()) {
            throw new IllegalArgumentException("订单ID不能为空");
        }
        this.value = value;
    }

    public String getValue() { return value; }

    public static OrderId generate() {
        return new OrderId(UUID.randomUUID().toString());
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof OrderId)) return false;
        return value.equals(((OrderId) o).value);
    }

    @Override
    public int hashCode() { return value.hashCode(); }
}

public class Money {
    private final BigDecimal amount;

    public Money(BigDecimal amount) {
        if (amount == null || amount.compareTo(BigDecimal.ZERO) < 0) {
            throw new IllegalArgumentException("金额不能为负");
        }
        this.amount = amount.setScale(2, RoundingMode.HALF_UP);
    }

    public BigDecimal getValue() { return amount; }

    public Money add(Money other) {
        return new Money(this.amount.add(other.amount));
    }

    public Money multiply(int quantity) {
        return new Money(this.amount.multiply(BigDecimal.valueOf(quantity)));
    }

    public Money applyDiscount(BigDecimal rate) {
        return new Money(this.amount.multiply(rate));
    }

    public boolean isGreaterThan(Money other) {
        return this.amount.compareTo(other.amount) > 0;
    }

    public static Money ZERO = new Money(BigDecimal.ZERO);
}

// === 领域实体 ===
public class OrderItem {
    private final String productId;
    private final int quantity;
    private final Money unitPrice;

    public OrderItem(String productId, int quantity, Money unitPrice) {
        if (quantity <= 0) throw new IllegalArgumentException("数量必须大于0");
        this.productId = productId;
        this.quantity = quantity;
        this.unitPrice = unitPrice;
    }

    public Money getSubtotal() {
        return unitPrice.multiply(quantity);
    }

    public String getProductId() { return productId; }
    public int getQuantity() { return quantity; }
    public Money getUnitPrice() { return unitPrice; }
}

// === 聚合根 ===
public class Order {
    private final OrderId id;
    private final String customerId;
    private final List<OrderItem> items;
    private OrderStatus status;
    private Money totalAmount;
    private final LocalDateTime createdAt;

    private static final Money DISCOUNT_THRESHOLD = new Money(new BigDecimal("1000"));
    private static final BigDecimal DISCOUNT_RATE = new BigDecimal("0.9");

    private Order(OrderId id, String customerId, List<OrderItem> items) {
        this.id = id;
        this.customerId = customerId;
        this.items = new ArrayList<>(items);
        this.status = OrderStatus.CREATED;
        this.createdAt = LocalDateTime.now();
        this.totalAmount = calculateTotal();
    }

    // 工厂方法
    public static Order create(String customerId, List<OrderItem> items) {
        if (items == null || items.isEmpty()) {
            throw new DomainException("订单至少需要一个订单项");
        }
        return new Order(OrderId.generate(), customerId, items);
    }

    // 业务规则：计算总价并应用折扣
    private Money calculateTotal() {
        Money subtotal = items.stream()
            .map(OrderItem::getSubtotal)
            .reduce(Money.ZERO, Money::add);

        if (subtotal.isGreaterThan(DISCOUNT_THRESHOLD)) {
            return subtotal.applyDiscount(DISCOUNT_RATE);
        }
        return subtotal;
    }

    // 业务操作
    public void confirm() {
        if (status != OrderStatus.CREATED) {
            throw new DomainException("只有新建订单可以确认");
        }
        this.status = OrderStatus.CONFIRMED;
    }

    public void cancel() {
        if (status == OrderStatus.SHIPPED || status == OrderStatus.DELIVERED) {
            throw new DomainException("已发货或已送达的订单无法取消");
        }
        this.status = OrderStatus.CANCELLED;
    }

    // getter
    public OrderId getId() { return id; }
    public String getCustomerId() { return customerId; }
    public List<OrderItem> getItems() { return Collections.unmodifiableList(items); }
    public OrderStatus getStatus() { return status; }
    public Money getTotalAmount() { return totalAmount; }
    public LocalDateTime getCreatedAt() { return createdAt; }
}

public enum OrderStatus {
    CREATED, CONFIRMED, SHIPPED, DELIVERED, CANCELLED
}

public class DomainException extends RuntimeException {
    public DomainException(String message) { super(message); }
}

// === 仓储接口（领域层定义，基础设施层实现）===
public interface OrderRepository {
    void save(Order order);
    Optional<Order> findById(OrderId id);
    List<Order> findByCustomerId(String customerId);
}
```

#### 2. 应用服务层 (Application Service)

```java
// === 命令对象 ===
public class CreateOrderCommand {
    private final String customerId;
    private final List<OrderItemInfo> items;

    public CreateOrderCommand(String customerId, List<OrderItemInfo> items) {
        this.customerId = customerId;
        this.items = List.copyOf(items);
    }

    public String getCustomerId() { return customerId; }
    public List<OrderItemInfo> getItems() { return items; }
}

public class OrderItemInfo {
    private final String productId;
    private final int quantity;
    private final BigDecimal price;

    public OrderItemInfo(String productId, int quantity, BigDecimal price) {
        this.productId = productId;
        this.quantity = quantity;
        this.price = price;
    }

    public String getProductId() { return productId; }
    public int getQuantity() { return quantity; }
    public BigDecimal getPrice() { return price; }
}

// === 响应 DTO ===
public class OrderDTO {
    private String orderId;
    private String customerId;
    private String status;
    private BigDecimal totalAmount;
    private List<OrderItemDTO> items;
    private String createdAt;

    public static OrderDTO fromDomain(Order order) {
        OrderDTO dto = new OrderDTO();
        dto.orderId = order.getId().getValue();
        dto.customerId = order.getCustomerId();
        dto.status = order.getStatus().name();
        dto.totalAmount = order.getTotalAmount().getValue();
        dto.items = order.getItems().stream()
            .map(OrderItemDTO::fromDomain)
            .collect(Collectors.toList());
        dto.createdAt = order.getCreatedAt().toString();
        return dto;
    }

    // getter/setter 省略
}

public class OrderItemDTO {
    private String productId;
    private int quantity;
    private BigDecimal unitPrice;
    private BigDecimal subtotal;

    public static OrderItemDTO fromDomain(OrderItem item) {
        OrderItemDTO dto = new OrderItemDTO();
        dto.productId = item.getProductId();
        dto.quantity = item.getQuantity();
        dto.unitPrice = item.getUnitPrice().getValue();
        dto.subtotal = item.getSubtotal().getValue();
        return dto;
    }
}

// === 应用服务 ===
@Service
public class OrderAppService {
    private final OrderRepository orderRepository;
    private final EventPublisher eventPublisher;

    public OrderAppService(OrderRepository orderRepository, EventPublisher eventPublisher) {
        this.orderRepository = orderRepository;
        this.eventPublisher = eventPublisher;
    }

    @Transactional
    public OrderDTO createOrder(CreateOrderCommand command) {
        // 1. 转换为领域对象
        List<OrderItem> items = command.getItems().stream()
            .map(info -> new OrderItem(
                info.getProductId(),
                info.getQuantity(),
                new Money(info.getPrice())
            ))
            .collect(Collectors.toList());

        // 2. 调用领域逻辑
        Order order = Order.create(command.getCustomerId(), items);

        // 3. 持久化
        orderRepository.save(order);

        // 4. 发布领域事件
        eventPublisher.publish(new OrderCreatedEvent(order.getId().getValue()));

        // 5. 返回 DTO
        return OrderDTO.fromDomain(order);
    }

    @Transactional(readOnly = true)
    public OrderDTO getOrder(String orderId) {
        Order order = orderRepository.findById(new OrderId(orderId))
            .orElseThrow(() -> new OrderNotFoundException(orderId));
        return OrderDTO.fromDomain(order);
    }

    @Transactional
    public OrderDTO confirmOrder(String orderId) {
        Order order = orderRepository.findById(new OrderId(orderId))
            .orElseThrow(() -> new OrderNotFoundException(orderId));
        order.confirm();
        orderRepository.save(order);
        return OrderDTO.fromDomain(order);
    }

    @Transactional
    public OrderDTO cancelOrder(String orderId) {
        Order order = orderRepository.findById(new OrderId(orderId))
            .orElseThrow(() -> new OrderNotFoundException(orderId));
        order.cancel();
        orderRepository.save(order);
        eventPublisher.publish(new OrderCancelledEvent(orderId));
        return OrderDTO.fromDomain(order);
    }
}
```

#### 3. 表现层 (Controller)

```java
@RestController
@RequestMapping("/api/orders")
public class OrderController {
    private final OrderAppService orderAppService;

    public OrderController(OrderAppService orderAppService) {
        this.orderAppService = orderAppService;
    }

    @PostMapping
    public ResponseEntity<OrderDTO> createOrder(@Valid @RequestBody CreateOrderRequest request) {
        CreateOrderCommand command = new CreateOrderCommand(
            request.getCustomerId(),
            request.getItems().stream()
                .map(item -> new OrderItemInfo(
                    item.getProductId(),
                    item.getQuantity(),
                    item.getPrice()
                ))
                .collect(Collectors.toList())
        );
        OrderDTO result = orderAppService.createOrder(command);
        return ResponseEntity.status(HttpStatus.CREATED).body(result);
    }

    @GetMapping("/{id}")
    public ResponseEntity<OrderDTO> getOrder(@PathVariable String id) {
        return ResponseEntity.ok(orderAppService.getOrder(id));
    }

    @PostMapping("/{id}/confirm")
    public ResponseEntity<OrderDTO> confirmOrder(@PathVariable String id) {
        return ResponseEntity.ok(orderAppService.confirmOrder(id));
    }

    @PostMapping("/{id}/cancel")
    public ResponseEntity<OrderDTO> cancelOrder(@PathVariable String id) {
        return ResponseEntity.ok(orderAppService.cancelOrder(id));
    }

    @ExceptionHandler(OrderNotFoundException.class)
    public ResponseEntity<ErrorResponse> handleNotFound(OrderNotFoundException e) {
        return ResponseEntity.status(HttpStatus.NOT_FOUND)
            .body(new ErrorResponse("ORDER_NOT_FOUND", e.getMessage()));
    }

    @ExceptionHandler(DomainException.class)
    public ResponseEntity<ErrorResponse> handleDomainError(DomainException e) {
        return ResponseEntity.status(HttpStatus.BAD_REQUEST)
            .body(new ErrorResponse("DOMAIN_ERROR", e.getMessage()));
    }
}
```

#### 4. 基础设施层 (Repository)

```java
@Repository
public class JpaOrderRepository implements OrderRepository {
    private final OrderJpaRepository jpaRepository;
    private final OrderItemJpaRepository itemJpaRepository;

    public JpaOrderRepository(OrderJpaRepository jpaRepository,
                              OrderItemJpaRepository itemJpaRepository) {
        this.jpaRepository = jpaRepository;
        this.itemJpaRepository = itemJpaRepository;
    }

    @Override
    public void save(Order order) {
        OrderEntity entity = toEntity(order);
        jpaRepository.save(entity);
        List<OrderItemEntity> itemEntities = order.getItems().stream()
            .map(item -> toItemEntity(order.getId(), item))
            .collect(Collectors.toList());
        itemJpaRepository.saveAll(itemEntities);
    }

    @Override
    public Optional<Order> findById(OrderId id) {
        return jpaRepository.findById(id.getValue())
            .map(this::toDomain);
    }

    @Override
    public List<Order> findByCustomerId(String customerId) {
        return jpaRepository.findByCustomerId(customerId).stream()
            .map(this::toDomain)
            .collect(Collectors.toList());
    }

    private OrderEntity toEntity(Order order) {
        OrderEntity entity = new OrderEntity();
        entity.setId(order.getId().getValue());
        entity.setCustomerId(order.getCustomerId());
        entity.setTotalAmount(order.getTotalAmount().getValue());
        entity.setStatus(order.getStatus().name());
        entity.setCreatedAt(order.getCreatedAt());
        return entity;
    }

    private Order toDomain(OrderEntity entity) {
        List<OrderItemEntity> itemEntities = itemJpaRepository.findByOrderId(entity.getId());
        List<OrderItem> items = itemEntities.stream()
            .map(ie -> new OrderItem(
                ie.getProductId(),
                ie.getQuantity(),
                new Money(ie.getUnitPrice())
            ))
            .collect(Collectors.toList());
        return Order.reconstitute(
            new OrderId(entity.getId()),
            entity.getCustomerId(),
            items,
            OrderStatus.valueOf(entity.getStatus()),
            entity.getCreatedAt()
        );
    }
}
```

---

## Python 完整参考实现

### 领域层

```python
from __future__ import annotations
from dataclasses import dataclass, field
from decimal import Decimal
from datetime import datetime
from enum import Enum
from typing import List, Optional
from uuid import uuid4


class OrderStatus(Enum):
    CREATED = "CREATED"
    CONFIRMED = "CONFIRMED"
    SHIPPED = "SHIPPED"
    DELIVERED = "DELIVERED"
    CANCELLED = "CANCELLED"


class DomainError(Exception):
    pass


@dataclass(frozen=True)
class OrderId:
    value: str

    def __post_init__(self):
        if not self.value or not self.value.strip():
            raise ValueError("订单ID不能为空")

    @staticmethod
    def generate() -> OrderId:
        return OrderId(str(uuid4()))


@dataclass(frozen=True)
class Money:
    amount: Decimal

    def __post_init__(self):
        if self.amount < 0:
            raise ValueError("金额不能为负")

    def add(self, other: Money) -> Money:
        return Money(self.amount + other.amount)

    def multiply(self, qty: int) -> Money:
        return Money(self.amount * qty)

    def apply_discount(self, rate: Decimal) -> Money:
        return Money((self.amount * rate).quantize(Decimal("0.01")))

    def is_greater_than(self, other: Money) -> bool:
        return self.amount > other.amount

    ZERO: Money = None  # 类级别初始化见下方


Money.ZERO = Money(Decimal("0"))


@dataclass(frozen=True)
class OrderItem:
    product_id: str
    quantity: int
    unit_price: Money

    def __post_init__(self):
        if self.quantity <= 0:
            raise ValueError("数量必须大于0")

    @property
    def subtotal(self) -> Money:
        return self.unit_price.multiply(self.quantity)


class Order:
    """聚合根：订单"""

    DISCOUNT_THRESHOLD = Money(Decimal("1000"))
    DISCOUNT_RATE = Decimal("0.9")

    def __init__(self, order_id: OrderId, customer_id: str,
                 items: List[OrderItem], status: OrderStatus = OrderStatus.CREATED,
                 created_at: Optional[datetime] = None):
        self.id = order_id
        self.customer_id = customer_id
        self.items = list(items)
        self.status = status
        self.created_at = created_at or datetime.now()
        self.total_amount = self._calculate_total()

    @staticmethod
    def create(customer_id: str, items: List[OrderItem]) -> Order:
        if not items:
            raise DomainError("订单至少需要一个订单项")
        return Order(OrderId.generate(), customer_id, items)

    def _calculate_total(self) -> Money:
        subtotal = Money.ZERO
        for item in self.items:
            subtotal = subtotal.add(item.subtotal)
        if subtotal.is_greater_than(self.DISCOUNT_THRESHOLD):
            return subtotal.apply_discount(self.DISCOUNT_RATE)
        return subtotal

    def confirm(self):
        if self.status != OrderStatus.CREATED:
            raise DomainError("只有新建订单可以确认")
        self.status = OrderStatus.CONFIRMED

    def cancel(self):
        if self.status in (OrderStatus.SHIPPED, OrderStatus.DELIVERED):
            raise DomainError("已发货或已送达的订单无法取消")
        self.status = OrderStatus.CANCELLED


# 仓储接口（领域层定义）
from abc import ABC, abstractmethod

class OrderRepository(ABC):
    @abstractmethod
    def save(self, order: Order) -> None: ...

    @abstractmethod
    def find_by_id(self, order_id: OrderId) -> Optional[Order]: ...

    @abstractmethod
    def find_by_customer_id(self, customer_id: str) -> List[Order]: ...
```

### 应用服务层

```python
from dataclasses import dataclass
from decimal import Decimal
from typing import List, Optional


@dataclass(frozen=True)
class CreateOrderCommand:
    customer_id: str
    items: List["OrderItemInfo"]


@dataclass(frozen=True)
class OrderItemInfo:
    product_id: s
