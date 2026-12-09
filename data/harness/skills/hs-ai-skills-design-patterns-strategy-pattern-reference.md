---
disable-model-invocation: true
name: hs-ai-skills-design-patterns-strategy-pattern-reference
description: "策略模式 - 完整参考实现｜# 策略模式 - 完整参考实现"
metadata:
  tags: "策略模式,完整参考实现,ai-skills,design-patterns,strategy-pattern,reference,md"
  category: "ai-skills"
---

# 策略模式 - 完整参考实现

## 架构设计

```
┌─────────────────────────────────────────────┐
│            PaymentProcessor                 │  使用者
│ - setStrategy(PaymentStrategy)              │
│ - process(PaymentContext): PaymentResult    │
└────────────┬────────────────────────────────┘
             │ 使用
             ▼
┌─────────────────────────────────────────────┐
│      <<interface>>                          │
│      PaymentStrategy                        │
│ + execute(PaymentContext): PaymentResult    │
└────────┬───────────────────────────────┬────┘
         │ 实现                  实现    │
    ┌────▼─────┐        ┌──────────┐   │
    │ Cred Card│        │  PayPal  │   │...
    │ Payment  │        │ Payment  │   │
    └──────────┘        └──────────┘   │
```

---

## 方法1: 工厂模式 (最推荐用于生产环境)

### 完整实现代码

```java
import java.util.*;
import java.time.LocalDateTime;

// ============= 策略接口和Context定义 =============

/**
 * 支付结果类
 */
public class PaymentResult {
    private final boolean success;
    private final String transactionId;
    private final String errorMessage;
    private final LocalDateTime timestamp;
    
    public PaymentResult(boolean success, String transactionId, String errorMessage) {
        this.success = success;
        this.transactionId = transactionId;
        this.errorMessage = errorMessage;
        this.timestamp = LocalDateTime.now();
    }
    
    public boolean isSuccess() { return success; }
    public String getTransactionId() { return transactionId; }
    public String getErrorMessage() { return errorMessage; }
    public LocalDateTime getTimestamp() { return timestamp; }
    
    @Override
    public String toString() {
        return "PaymentResult{" +
                "success=" + success +
                ", transactionId='" + transactionId + '\'' +
                ", errorMessage='" + errorMessage + '\'' +
                ", timestamp=" + timestamp +
                '}';
    }
}

/**
 * 支付上下文，包含支付所需的所有信息
 */
public class PaymentContext {
    private final double amount;
    private final String orderId;
    private final User user;
    private final String description;
    private Map<String, String> metadata = new HashMap<>();
    
    public PaymentContext(double amount, String orderId, User user, String description) {
        this.amount = amount;
        this.orderId = orderId;
        this.user = user;
        this.description = description;
    }
    
    // Getters
    public double getAmount() { return amount; }
    public String getOrderId() { return orderId; }
    public User getUser() { return user; }
    public String getDescription() { return description; }
    public Map<String, String> getMetadata() { return metadata; }
    public void addMetadata(String key, String value) { metadata.put(key, value); }
}

/**
 * 用户信息
 */
public class User {
    private String id;
    private String email;
    private String country;
    private double balance;
    
    public User(String id, String email, String country, double balance) {
        this.id = id;
        this.email = email;
        this.country = country;
        this.balance = balance;
    }
    
    public String getId() { return id; }
    public String getEmail() { return email; }
    public String getCountry() { return country; }
    public double getBalance() { return balance; }
}

/**
 * 策略接口 - 所有支付策略都必须实现这个接口
 */
public interface PaymentStrategy {
    /**
     * 执行支付
     */
    PaymentResult execute(PaymentContext context);
    
    /**
     * 获取策略名称
     */
    default String getName() {
        return this.getClass().getSimpleName();
    }
}

// ============= 具体的支付策略 =============

/**
 * 信用卡支付
 */
public class CreditCardPaymentStrategy implements PaymentStrategy {
    private static final String TRANSACTION_PREFIX = "CC_";
    
    @Override
    public PaymentResult execute(PaymentContext context) {
        System.out.println("[CreditCard] Processing payment: " + context.getAmount());
        
        try {
            // 模拟验证
            validateCard(context);
            
            // 模拟交易
            String transactionId = TRANSACTION_PREFIX + UUID.randomUUID().toString().substring(0, 8);
            simulateProcessing(1000); // 模拟网络延迟
            
            System.out.println("[CreditCard] ✓ Success - Transaction ID: " + transactionId);
            return new PaymentResult(true, transactionId, null);
            
        } catch (Exception e) {
            System.out.println("[CreditCard] ✗ Failed - " + e.getMessage());
            return new PaymentResult(false, null, e.getMessage());
        }
    }
    
    private void validateCard(PaymentContext context) throws Exception {
        String cardInfo = context.getMetadata().get("card_number");
        if (cardInfo == null || cardInfo.length() < 13) {
            throw new Exception("Invalid card number");
        }
        if (context.getAmount() > 50000) {
            throw new Exception("Amount exceeds limit");
        }
    }
    
    private void simulateProcessing(long millis) throws InterruptedException {
        Thread.sleep(millis);
    }
}

/**
 * PayPal支付
 */
public class PayPalPaymentStrategy implements PaymentStrategy {
    private static final String TRANSACTION_PREFIX = "PP_";
    
    @Override
    public PaymentResult execute(PaymentContext context) {
        System.out.println("[PayPal] Redirecting to PayPal for: " + context.getAmount());
        
        try {
            // 模拟验证
            String email = context.getUser().getEmail();
            if (!email.contains("@")) {
                throw new Exception("Invalid PayPal email");
            }
            
            // 模拟交易
            String transactionId = TRANSACTION_PREFIX + UUID.randomUUID().toString().substring(0, 8);
            simulateProcessing(1500);
            
            System.out.println("[PayPal] ✓ Success - Transaction ID: " + transactionId);
            return new PaymentResult(true, transactionId, null);
            
        } catch (Exception e) {
            System.out.println("[PayPal] ✗ Failed - " + e.getMessage());
            return new PaymentResult(false, null, e.getMessage());
        }
    }
    
    private void simulateProcessing(long millis) throws InterruptedException {
        Thread.sleep(millis);
    }
}

/**
 * 支付宝支付（中国）
 */
public class AlipayPaymentStrategy implements PaymentStrategy {
    private static final String TRANSACTION_PREFIX = "ALIPAY_";
    
    @Override
    public PaymentResult execute(PaymentContext context) {
        System.out.println("[Alipay] Processing payment: " + context.getAmount());
        
        try {
            // 支付宝特有：检查是否中国用户
            if (!"CN".equals(context.getUser().getCountry())) {
                throw new Exception("Alipay only available in China");
            }
            
            if (context.getAmount() > 100000) {
                throw new Exception("Single transaction limit exceeded");
            }
            
            String transactionId = TRANSACTION_PREFIX + UUID.randomUUID().toString().substring(0, 8);
            simulateProcessing(800);
            
            System.out.println("[Alipay] ✓ Success - Transaction ID: " + transactionId);
            return new PaymentResult(true, transactionId, null);
            
        } catch (Exception e) {
            System.out.println("[Alipay] ✗ Failed - " + e.getMessage());
            return new PaymentResult(false, null, e.getMessage());
        }
    }
    
    private void simulateProcessing(long millis) throws InterruptedException {
        Thread.sleep(millis);
    }
}

/**
 * 微信支付（中国）
 */
public class WechatPaymentStrategy implements PaymentStrategy {
    private static final String TRANSACTION_PREFIX = "WECHAT_";
    
    @Override
    public PaymentResult execute(PaymentContext context) {
        System.out.println("[Wechat] Processing WeChat payment: " + context.getAmount());
        
        try {
            // 检查地区限制
            if (!"CN".equals(context.getUser().getCountry())) {
                throw new Exception("WeChat Pay only available in China");
            }
            
            // 检查余额（虚拟钱包）
            double userBalance = context.getUser().getBalance();
            if (userBalance < context.getAmount()) {
                throw new Exception("Insufficient balance. Balance: " + userBalance);
            }
            
            String transactionId = TRANSACTION_PREFIX + UUID.randomUUID().toString().substring(0, 8);
            simulateProcessing(600);
            
            System.out.println("[Wechat] ✓ Success - Transaction ID: " + transactionId);
            return new PaymentResult(true, transactionId, null);
            
        } catch (Exception e) {
            System.out.println("[Wechat] ✗ Failed - " + e.getMessage());
            return new PaymentResult(false, null, e.getMessage());
        }
    }
    
    private void simulateProcessing(long millis) throws InterruptedException {
        Thread.sleep(millis);
    }
}

// ============= 策略工厂 =============

/**
 * 支付策略工厂 - 集中管理所有支付策略
 */
public class PaymentStrategyFactory {
    private static final Map<String, PaymentStrategy> strategies = new ConcurrentHashMap<>();
    
    static {
        // 初始化内置策略
        register("credit_card", new CreditCardPaymentStrategy());
        register("paypal", new PayPalPaymentStrategy());
        register("alipay", new AlipayPaymentStrategy());
        register("wechat", new WechatPaymentStrategy());
    }
    
    /**
     * 注册新的策略
     */
    public static void register(String key, PaymentStrategy strategy) {
        if (strategies.containsKey(key)) {
            System.out.println("[Factory] Overwriting strategy: " + key);
        }
        strategies.put(key, strategy);
        System.out.println("[Factory] Strategy registered: " + key);
    }
    
    /**
     * 获取策略
     */
    public static PaymentStrategy getStrategy(String key) {
        PaymentStrategy strategy = strategies.get(key);
        if (strategy == null) {
            throw new IllegalArgumentException("Unknown payment strategy: " + key + 
                ". Available: " + strategies.keySet());
        }
        return strategy;
    }
    
    /**
     * 获取所有可用的支付方式
     */
    public static Set<String> getAvailablePaymentMethods() {
        return new HashSet<>(strategies.keySet());
    }
    
    /**
     * 根据用户和订单自动选择最优支付方式
     */
    public static PaymentStrategy suggestStrategy(User user, PaymentContext context) {
        // 中国用户优先微信（更快）
        if ("CN".equals(user.getCountry())) {
            return getStrategy("wechat");
        }
        // 国际用户使用PayPal
        return getStrategy("paypal");
    }
}

// ============= 支付处理器 (使用策略的客户端) =============

/**
 * 支付处理器 - 使用策略模式的核心类
 */
public class PaymentProcessor {
    private PaymentStrategy strategy;
    private List<PaymentResult> paymentHistory = new ArrayList<>();
    
    public PaymentProcessor(PaymentStrategy initialStrategy) {
        this.strategy = initialStrategy;
    }
    
    /**
     * 设置支付策略
     */
    public void setStrategy(PaymentStrategy newStrategy) {
        this.strategy = newStrategy;
        System.out.println("[Processor] Strategy switched to: " + newStrategy.getName());
    }
    
    /**
     * 处理支付
     */
    public PaymentResult processPayment(PaymentContext context) {
        if (strategy == null) {
            throw new IllegalStateException("No payment strategy set");
        }
        
        PaymentResult result = strategy.execute(context);
        paymentHistory.add(result);
        return result;
    }
    
    /**
     * 处理支付，带回退机制
     * 如果首选策略失败，自动切换到备选策略
     */
    public PaymentResult processPaymentWithFallback(PaymentContext context, 
                                                     String primaryMethod, 
                                                     String fallbackMethod) {
        try {
            setStrategy(PaymentStrategyFactory.getStrategy(primaryMethod));
            PaymentResult result = processPayment(context);
            
            if (result.isSuccess()) {
                return result;
            }
        } catch (Exception e) {
            System.out.println("[Processor] Primary strategy failed: " + e.getMessage());
        }
        
        System.out.println("[Processor] Trying fallback strategy: " + fallbackMethod);
        setStrategy(PaymentStrategyFactory.getStrategy(fallbackMethod));
        return processPayment(context);
    }
    
    /**
     * 获取支付历史
     */
    public List<PaymentResult> getPaymentHistory() {
        return new ArrayList<>(paymentHistory);
    }
}

// ============= 使用示例 =============

public class StrategyPatternDemo {
    public static void main(String[] args) throws InterruptedException {
        System.out.println("========== 策略模式演示 ==========\n");
        
        // 创建用户和订单上下文
        User johnDoe = new User("U001", "john@example.com", "US", 5000);
        User zhangsan = new User("U002", "zhang@example.com", "CN", 10000);
        
        PaymentContext context1 = new PaymentContext(99.99, "ORDER001", johnDoe, "Electronics");
        context1.addMetadata("card_number", "1234567890123456");
        
        PaymentContext context2 = new PaymentContext(199.99, "ORDER002", zhangsan, "Books");
        context2.addMetadata("card_number", "1234567890123456");
        
        // ===== 场景1: 基本的策略切换 =====
        System.out.println("【场景1】基本的策略切换");
        System.out.println("----------------------------------------");
        
        PaymentProcessor processor = new PaymentProcessor(
            PaymentStrategyFactory.getStrategy("credit_card")
        );
        
        PaymentResult result1 = processor.processPayment(context1);
        System.out.println("Result: " + result1 + "\n");
        
        // 切换到PayPal
        processor.setStrategy(PaymentStrategyFactory.getStrategy("paypal"));
        PaymentResult result2 = processor.processPayment(context1);
        System.out.println("Result: " + result2 + "\n");
        
        // ===== 场景2: 根据用户选择支付方式 =====
        System.out.println("【场景2】根据用户地区选择支付方式");
        System.out.println("----------------------------------------");
        
        PaymentStrategy suggestedForChina = PaymentStrategyFactory.suggestStrategy(zhangsan, context2);
        processor.setStrategy(suggestedForChina);
        System.out.println("Suggested for China: " + suggestedForChina.getName());
        
        PaymentResult result3 = processor.processPayment(context2);
        System.out.println("Result: " + result3 + "\n");
        
        // ===== 场景3: 失败回退机制 =====
        System.out.println("【场景3】支付失败自动回退");
        System.out.println("----------------------------------------");
        
        User internationalUser = new User("U003", "bob@example.com", "FR", 5000);
        PaymentContext context3 = new PaymentContext(50.0, "ORDER003", internationalUser, "Software");
        context3.addMetadata("card_number", "1234567890123456");
        
        // 尝试支付宝会失败（非中国用户），自动回退到PayPal
        PaymentResult result4 = processor.processPaymentWithFallback(context3, "alipay", "paypal");
        System.out.println("Result: " + result4 + "\n");
        
        // ===== 场景4: 动态添加新支付方式 =====
        System.out.println("【场景4】运行时添加新支付方式");
        System.out.println("----------------------------------------");
        
        // 动态注册比特币支付
        PaymentStrategyFactory.register("bitcoin", new PaymentStrategy() {
            @Override
            public PaymentResult execute(PaymentContext context) {
                System.out.println("[Bitcoin] Processing blockchain transaction: " + context.getAmount());
                Thread.sleep(2000);
                String txId = "BTC_" + UUID.randomUUID().toString().substring(0, 8);
                System.out.println("[Bitcoin] ✓ Success - Transaction ID: " + txId);
                return new PaymentResult(true, txId, null);
            }
        });
        
        processor.setStrategy(PaymentStrategyFactory.getStrategy("bitcoin"));
        PaymentContext context4 = new PaymentContext(0.05, "ORDER004", johnDoe, "Cryptocurrency");
        PaymentResult result5 = processor.processPayment(context4);
        System.out.println("Result: " + result5 + "\n");
        
        // ===== 场景5: 查询可用支付方式 =====
        System.out.println("【场景5】查询所有可用支付方式");
        System.out.println("----------------------------------------");
        System.out.println("Available payment methods: " + 
            PaymentStrategyFactory.getAvailablePaymentMethods());
        
        // ===== 场景6: 支付历史 =====
        System.out.println("\n【场景6】支付历史");
        System.out.println("----------------------------------------");
        processor.getPaymentHistory().forEach(r -> 
            System.out.println("  - " + r)
        );
    }
}
```

---

## 方法2: Lambda表达式（简洁版）

```java
import java.util.*;
import java.util.function.Function;

public class PaymentManagerLambda {
    private Map<String, Function<Double, String>> paymentMethods;
    
    public PaymentManagerLambda() {
        paymentMethods = new HashMap<>();
        
        // 使用Lambda定义支付策略
        paymentMethods.put("credit_card", amount -> {
            System.out.println("Processing credit card payment: $" + amount);
            return "CC_" + UUID.randomUUID().toString().substring(0, 8);
        });
        
        paymentMethods.put("paypal", amount -> {
            System.out.println("Processing PayPal: $" + amount);
            return "PP_" + UUID.randomUUID().toString().substring(0, 8);
        });
        
        paymentMethods.put("alipay", amount -> {
            System.out.println("Processing Alipay: $" + amount);
            return "ALIPAY_" + UUID.randomUUID().toString().substring(0, 8);
        });
    }
    
    public String pay(String method, double amount) {
        Function<Double, String> payment = paymentMethods.get(method);
        if (payment == null) {
            throw new IllegalArgumentException("Unknown payment method");
        }
        return payment.apply(amount);
    }
}

// 使用
PaymentManagerLambda manager = new PaymentManagerLambda();
String txId = manager.pay("credit_card", 99.99);
System.out.println("Transaction: " + txId);
```

---

## Python实现

```python
from abc import ABC, abstractmethod
from datetime import datetime
import uuid
from typing import Optional, Dict

class PaymentResult:
    """支付结果"""
    def __init__(self, success: bool, transaction_id: Optional[str], error_msg: Optional[str]):
        self.success = success
        self.transaction_id = transaction_id
        self.error_message = error_msg
        self.timestamp = datetime.now()
    
    def __str__(self):
        return f"PaymentResult(success={self.success}, txid={self.transaction_id}, error={self.error_message})"

class PaymentContext:
    """支付上下文"""
    def __init__(self, amount: float, order_id: str, user_email: str, country: str = "US"):
        self.amount = amount
        self.order_id = order_id
        self.user_email = user_email
        self.country = country
        self.metadata = {}

class PaymentStrategy(ABC):
    """策略接口"""
    @abstractmethod
    def execute(self, context: PaymentContext) -> PaymentResult:
        pass

class CreditCardPayment(PaymentStrategy):
    """信用卡支付"""
    def execute(self, context: PaymentContext) -> PaymentResult:
        print(f"[CreditCard] Processing: ${context.amount}")
        try:
            if context.amount > 50000:
                raise Exception("Amount exceeds limit")
            
            txid = f"CC_{uuid.uuid4().hex[:8]}"
            print(f"[CreditCard] ✓ Success - {txid}")
            return PaymentResult(True, txid, None)
        except Exception as e:
            print(f"[CreditCard] ✗ Failed - {e}")
            return PaymentResult(False, None, str(e))

class PayPalPayment(PaymentStrategy):
    """PayPal支付"""
    def execute(self, context: PaymentContext) -> PaymentResult:
        print(f"[PayPal] Processing: ${context.am
