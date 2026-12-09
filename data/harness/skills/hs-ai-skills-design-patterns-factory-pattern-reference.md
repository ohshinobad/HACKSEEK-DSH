---
disable-model-invocation: true
name: hs-ai-skills-design-patterns-factory-pattern-reference
description: "Factory 模式 - 完整参考实现｜# Factory 模式 - 完整参考实现"
metadata:
  tags: "factory,模式,完整参考实现,ai-skills,design-patterns,factory-pattern,reference,md"
  category: "ai-skills"
---

# Factory 模式 - 完整参考实现

## 核心原理与设计

### 模式定义
**工厂模式** 定义一个创建对象的接口，让其子类决定实例化哪一个类。工厂方法使一个类的实例化延迟到其子类。

**核心思想**:
- 🎯 **分离创建与使用**：创建逻辑与业务逻辑解耦
- 📦 **返回接口而非具体类**：面向接口编程
- 🔒 **内聚创建逻辑**：所有创建代码集中在工厂
- 📈 **易于扩展**：新增类型只需新增工厂类，无需修改现有代码

### 关键参与者

```
┌──────────────────────────────────────────┐
│         Product (接口)                    │
│  ─────────────────────────────          │
│  + operation(): void                     │
└──────────────────────────────────────────┘
         △                    △
         │                    │
    ┌────┴──────┐        ┌────┴──────┐
    │ ConcreteA │        │ ConcreteB │
    │ ────────  │        │ ────────  │
    │ +operation│        │ +operation│
    └────────────┘       └────────────┘
         △                    △
         │                    │
┌────────┴──────────────────┬─────────┐
│   Creator (抽象)           │         │
│ ────────────────────────  │         │
│ + factoryMethod(): abstract│         │
│ + businessLogic(): void    │         │
└────────┬──────────────────┘         │
         │                             │
    ┌────┴──────┐              ┌───────┴───────┐
    │CreatorA   │              │CreatorB       │
    │───────────│              │───────────────│
    │+factoryA()│              │+factoryB()    │
    └───────────┘              │implements:    │
                               │return TypeB   │
                               └───────────────┘
```

## 完整的实现参考

### Java 实现 - 生产级工厂方法+参数化工厂混合

```java
// ============ 第一步：定义产品接口 ============
public interface Database {
    void connect() throws DatabaseException;
    QueryResult query(String sql) throws DatabaseException;
    void disconnect();
    String getType();
    DatabaseMetadata getMetadata();
}

public interface DatabaseMetadata {
    String getVersion();
    String getDriverName();
    int getMaxConnections();
}

// ============ 第二步：实现具体产品 ============

/**
 * MySQL 数据库实现
 * 连接信息：默认 localhost:3306
 * 特性：支持事务、复制、分布式存储
 */
public class MySQLDatabase implements Database {
    private String url;
    private String user;
    private String password;
    private boolean connected;
    private static final String DRIVER_NAME = "com.mysql.cj.jdbc.Driver";
    
    public MySQLDatabase(String host, int port, String database) {
        this.url = String.format("jdbc:mysql://%s:%d/%s", host, port, database);
        this.user = "root";
        this.password = "";
        this.connected = false;
    }
    
    @Override
    public void connect() throws DatabaseException {
        try {
            Class.forName(DRIVER_NAME);
            // 模拟连接逻辑
            System.out.println("[MySQL] Connecting to " + url);
            this.connected = true;
            System.out.println("[MySQL] Connected successfully");
        } catch (Exception e) {
            throw new DatabaseException("MySQL connection failed: " + e.getMessage(), e);
        }
    }
    
    @Override
    public QueryResult query(String sql) throws DatabaseException {
        if (!connected) throw new DatabaseException("Database not connected");
        System.out.println("[MySQL Executing: " + sql);
        return new QueryResult("MySQL", sql, new String[]{"id", "name"});
    }
    
    @Override
    public void disconnect() {
        System.out.println("[MySQL] Disconnecting");
        connected = false;
    }
    
    @Override
    public String getType() { return "MySQL"; }
    
    @Override
    public DatabaseMetadata getMetadata() {
        return new DatabaseMetadata() {
            public String getVersion() { return "8.0.x"; }
            public String getDriverName() { return DRIVER_NAME; }
            public int getMaxConnections() { return 151; }
        };
    }
}

/**
 * PostgreSQL 数据库实现
 * 连接信息：默认 localhost:5432
 * 特性：强大的 SQL 支持、JSON 类型、范围类型
 */
public class PostgreSQLDatabase implements Database {
    private String url;
    private boolean connected;
    private static final String DRIVER_NAME = "org.postgresql.Driver";
    
    public PostgreSQLDatabase(String host, int port, String database) {
        this.url = String.format("jdbc:postgresql://%s:%d/%s", host, port, database);
        this.connected = false;
    }
    
    @Override
    public void connect() throws DatabaseException {
        try {
            Class.forName(DRIVER_NAME);
            System.out.println("[PostgreSQL] Connecting to " + url);
            this.connected = true;
            System.out.println("[PostgreSQL] Connected successfully");
        } catch (Exception e) {
            throw new DatabaseException("PostgreSQL connection failed: " + e.getMessage(), e);
        }
    }
    
    @Override
    public QueryResult query(String sql) throws DatabaseException {
        if (!connected) throw new DatabaseException("Database not connected");
        System.out.println("[PostgreSQL] Executing: " + sql);
        return new QueryResult("PostgreSQL", sql, new String[]{"id", "name", "json_data"});
    }
    
    @Override
    public void disconnect() {
        System.out.println("[PostgreSQL] Disconnecting");
        connected = false;
    }
    
    @Override
    public String getType() { return "PostgreSQL"; }
    
    @Override
    public DatabaseMetadata getMetadata() {
        return new DatabaseMetadata() {
            public String getVersion() { return "13.x"; }
            public String getDriverName() { return DRIVER_NAME; }
            public int getMaxConnections() { return 100; }
        };
    }
}

/**
 * MongoDB 数据库实现（文档型数据库）
 * 连接信息：默认 localhost:27017
 * 特性：灵活 Schema、水平扩展、副本集
 */
public class MongoDBDatabase implements Database {
    private String url;
    private boolean connected;
    private static final String DRIVER_NAME = "com.mongodb.client.MongoClient";
    
    public MongoDBDatabase(String host, int port, String database) {
        this.url = String.format("mongodb://%s:%d/%s", host, port, database);
        this.connected = false;
    }
    
    @Override
    public void connect() throws DatabaseException {
        try {
            System.out.println("[MongoDB] Connecting to " + url);
            this.connected = true;
            System.out.println("[MongoDB] Connected successfully");
        } catch (Exception e) {
            throw new DatabaseException("MongoDB connection failed: " + e.getMessage(), e);
        }
    }
    
    @Override
    public QueryResult query(String sql) throws DatabaseException {
        if (!connected) throw new DatabaseException("Database not connected");
        System.out.println("[MongoDB] Executing query: " + sql);
        return new QueryResult("MongoDB", sql, new String[]{"_id", "name", "data"});
    }
    
    @Override
    public void disconnect() {
        System.out.println("[MongoDB] Disconnecting");
        connected = false;
    }
    
    @Override
    public String getType() { return "MongoDB"; }
    
    @Override
    public DatabaseMetadata getMetadata() {
        return new DatabaseMetadata() {
            public String getVersion() { return "4.x / 5.x"; }
            public String getDriverName() { return DRIVER_NAME; }
            public int getMaxConnections() { return 1000; }
        };
    }
}

// ============ 辅助类 ============
public class QueryResult {
    private String dbType;
    private String query;
    private String[] columns;
    
    public QueryResult(String dbType, String query, String[] columns) {
        this.dbType = dbType;
        this.query = query;
        this.columns = columns;
    }
    
    public void print() {
        System.out.println("[" + dbType + " Result]");
        System.out.print("Columns: ");
        for (String col : columns) {
            System.out.print(col + ", ");
        }
        System.out.println();
    }
}

public class DatabaseException extends Exception {
    public DatabaseException(String message) { super(message); }
    public DatabaseException(String message, Throwable cause) { super(message, cause); }
}

// ============ 第三步：定义工厂接口 ============
public interface DatabaseFactory {
    Database createDatabase() throws DatabaseException;
}

// ============ 第四步：实现具体工厂 ============
public class MySQLFactory implements DatabaseFactory {
    private String host;
    private int port;
    private String database;
    
    public MySQLFactory() {
        this("localhost", 3306, "mydb");
    }
    
    public MySQLFactory(String host, int port, String database) {
        this.host = host;
        this.port = port;
        this.database = database;
    }
    
    @Override
    public Database createDatabase() throws DatabaseException {
        try {
            return new MySQLDatabase(host, port, database);
        } catch (Exception e) {
            throw new DatabaseException("Failed to create MySQL database", e);
        }
    }
}

public class PostgreSQLFactory implements DatabaseFactory {
    private String host;
    private int port;
    private String database;
    
    public PostgreSQLFactory() {
        this("localhost", 5432, "mydb");
    }
    
    public PostgreSQLFactory(String host, int port, String database) {
        this.host = host;
        this.port = port;
        this.database = database;
    }
    
    @Override
    public Database createDatabase() throws DatabaseException {
        try {
            return new PostgreSQLDatabase(host, port, database);
        } catch (Exception e) {
            throw new DatabaseException("Failed to create PostgreSQL database", e);
        }
    }
}

public class MongoDBFactory implements DatabaseFactory {
    private String host;
    private int port;
    private String database;
    
    public MongoDBFactory() {
        this("localhost", 27017, "mydb");
    }
    
    public MongoDBFactory(String host, int port, String database) {
        this.host = host;
        this.port = port;
        this.database = database;
    }
    
    @Override
    public Database createDatabase() throws DatabaseException {
        try {
            return new MongoDBDatabase(host, port, database);
        } catch (Exception e) {
            throw new DatabaseException("Failed to create MongoDB database", e);
        }
    }
}

// ============ 第五步：高级 - 参数化工厂 + 注册表（实现无需修改代码的扩展）============
public class ParameterizedDatabaseFactory {
    private static final Map<String, Supplier<DatabaseFactory>> REGISTRY = new ConcurrentHashMap<>();
    
    static {
        // 初始化注册表
        register("MYSQL", () -> new MySQLFactory());
        register("POSTGRESQL", () -> new PostgreSQLFactory());
        register("MONGODB", () -> new MongoDBFactory());
    }
    
    /**
     * 注册新的数据库工厂
     * @param type 数据库类型（大小写不敏感）
     * @param factorySupplier 工厂生成器
     */
    public static void register(String type, Supplier<DatabaseFactory> factorySupplier) {
        REGISTRY.put(type.toUpperCase(), factorySupplier);
        System.out.println("[Factory] Registered database type: " + type);
    }
    
    /**
     * 创建数据库连接
     * @param type 数据库类型
     * @return Database 实例
     * @throws DatabaseException 创建失败
     */
    public static Database create(String type) throws DatabaseException {
        Supplier<DatabaseFactory> factorySupplier = REGISTRY.get(type.toUpperCase());
        if (factorySupplier == null) {
            throw new DatabaseException(
                "Unsupported database type: " + type + 
                ". Available types: " + REGISTRY.keySet()
            );
        }
        return factorySupplier.get().createDatabase();
    }
    
    /**
     * 创建带参数的数据库（支持自定义连接信息）
     */
    public static Database createWithConfig(String type, DatabaseConfig config) throws DatabaseException {
        Supplier<DatabaseFactory> factorySupplier = REGISTRY.get(type.toUpperCase());
        if (factorySupplier == null) {
            throw new DatabaseException("Unsupported database type: " + type);
        }
        
        DatabaseFactory factory;
        switch (type.toUpperCase()) {
            case "MYSQL":
                factory = new MySQLFactory(config.getHost(), config.getPort(), config.getDatabase());
                break;
            case "POSTGRESQL":
                factory = new PostgreSQLFactory(config.getHost(), config.getPort(), config.getDatabase());
                break;
            case "MONGODB":
                factory = new MongoDBFactory(config.getHost(), config.getPort(), config.getDatabase());
                break;
            default:
                throw new DatabaseException("Unsupported database type: " + type);
        }
        
        return factory.createDatabase();
    }
    
    /**
     * 获取所有可用的数据库类型
     */
    public static Set<String> getAvailableTypes() {
        return new HashSet<>(REGISTRY.keySet());
    }
    
    /**
     * 移除已注册的数据库类型
     */
    public static void unregister(String type) {
        REGISTRY.remove(type.toUpperCase());
        System.out.println("[Factory] Unregistered database type: " + type);
    }
}

public class DatabaseConfig {
    private String host;
    private int port;
    private String database;
    private String user;
    private String password;
    private Map<String, String> options = new HashMap<>();
    
    // Builder 模式支持
    public static class Builder {
        private final DatabaseConfig config = new DatabaseConfig();
        
        public Builder host(String host) { config.host = host; return this; }
        public Builder port(int port) { config.port = port; return this; }
        public Builder database(String database) { config.database = database; return this; }
        public Builder user(String user) { config.user = user; return this; }
        public Builder password(String password) { config.password = password; return this; }
        public Builder option(String key, String value) { config.options.put(key, value); return this; }
        
        public DatabaseConfig build() {
            if (config.host == null) config.host = "localhost";
            if (config.port <= 0) config.port = 3306;
            if (config.database == null) config.database = "test";
            return config;
        }
    }
    
    public static Builder builder() { return new Builder(); }
    
    // Getters
    public String getHost() { return host; }
    public int getPort() { return port; }
    public String getDatabase() { return database; }
    public String getUser() { return user; }
    public String getPassword() { return password; }
    public Map<String, String> getOptions() { return options; }
}

// ============ 第六步：使用工厂 ============
public class DatabaseApplicationExample {
    
    public static void exampleBasicFactory() throws DatabaseException {
        System.out.println("\n========== Example 1: 基础工厂方法 ==========");
        
        // 创建 MySQL 数据库
        DatabaseFactory mysqlFactory = new MySQLFactory("db.example.com", 3306, "production");
        Database mysql = mysqlFactory.createDatabase();
        mysql.connect();
        mysql.query("SELECT * FROM users WHERE age > 18");
        mysql.disconnect();
    }
    
    public static void exampleParameterizedFactory() throws DatabaseException {
        System.out.println("\n========== Example 2: 参数化工厂（无需修改代码） ==========");
        
        // 运行时动态选择数据库类型
        String dbType = System.getProperty("db.type", "MYSQL");
        
        Database db = ParameterizedDatabaseFactory.create(dbType);
        db.connect();
        db.query("SELECT COUNT(*) FROM products");
        
        // 打印数据库元数据
        DatabaseMetadata metadata = db.getMetadata();
        System.out.println("Version: " + metadata.getVersion());
        System.out.println("Driver: " + metadata.getDriverName());
        System.out.println("Max Connections: " + metadata.getMaxConnections());
        
        db.disconnect();
    }
    
    public static void exampleWithConfig() throws DatabaseException {
        System.out.println("\n========== Example 3: 使用配置对象 ==========");
        
        DatabaseConfig config = DatabaseConfig.builder()
            .host("remote.db.server")
            .port(5432)
            .database("analytics")
            .user("analyst")
            .password("secret123")
            .option("ssl", "true")
            .build();
        
        Database db = ParameterizedDatabaseFactory.createWithConfig("POSTGRESQL", config);
        db.connect();
        db.query("SELECT * FROM events WHERE timestamp > NOW() - INTERVAL '1 day'");
        db.disconnect();
    }
    
    public static void main(String[] args) throws DatabaseException {
        exampleBasicFactory();
        exampleParameterizedFactory();
        exampleWithConfig();
        
        System.out.println("\n========== Available Database Types: ==========");
        System.out.println(ParameterizedDatabaseFactory.getAvailableTypes());
    }
}
```

### Python 实现 - 工厂方法 + 参数化工厂

```python
from abc import ABC, abstractmethod
from typing import Dict, Optional, Set
from dataclasses import dataclass, field
from enum import Enum
import threading

# ============ 第一步：定义产品接口 ============

class Database(ABC):
    @abstractmethod
    def connect(self):
        pass
    
    @abstractmethod
    def query(self, sql: str) -> Dict:
        pass
    
    @abstractmethod
    def disconnect(self):
        pass
    
    @abstractmethod
    def get_type(self) -> str:
        pass
    
    @abstractmethod
    def get_metadata(self) -> 'DatabaseMetadata':
        pass

@dataclass
class DatabaseMetadata:
    version: str
    driver_name: str
    max_connections: int

# ============ 第二步：实现具体产品 ============

class MySQLDatabase(Database):
    def __init__(self, host: str = 'localhost', port: int = 3306, database: str = 'mydb'):
        self.host = host
        self.port = port
        self.database = database
        self.url = f"mysql+pymysql://{host}:{port}/{database}"
        self.connected = False
    
    def connect(self):
        print(f"[MySQL] Connecting to {self.url}")
        # 模拟连接逻辑
        self.connected = True
        print("[MySQL] Connected successfully")
    
    def query(self, sql: str) -> Dict:
        if not self.connected:
            raise Exception("Database not connected")
        print(f"[MySQL] Executing: {sql}")
        return {"rows": 100, "columns": ["id", "name", "email"]}
    
    def disconnect(self):
        print("[MySQL] Disconnecting")
        self.connected = False
    
    def get_type(self) -> str:
        return "MySQL"
    
    def get_metadata(self) -> DatabaseMetadata:
        return DatabaseMetadata(
            version="8.0.x",
            driver_name="pymysql",
            max_connections=151
        )

class PostgreSQLDatabase(Database):
    def __init__(self, host: str = 'localhost', port: int = 5432, database: str = 'mydb'):
        self.host = host
        self.port = port
        self.database = database
        self.url = f"postgresql://user@{host}:{port}/{database}"
        self.connected = False
    
    def connect(self):
        print(f"[PostgreSQL] Connecting to {self.url}")
        self.connected = True
        print("[PostgreSQL] Connected successfully")
    
    def query(self, sql: str) -> Dict:
        if not self.connected:
            raise Exception("Database not connected")
        print(f"[PostgreSQL] Executing: {sql}")
        return {"rows": 50, "columns": ["id", "name", "data", "json_field"]}
    
    def disconnect(self):
        print("[PostgreSQL] Disconnecting")
        self.connected = False
    
    def get_type(self) -> str:
        return "PostgreSQL"
    
    def get_metadata(self) -> DatabaseMetadata:
        return DatabaseMetadata(
            version="13.x",
            driver_name="psycopg2",
            max_connections=100
        )

class MongoDBDatabase(Database):
    def __init__(self, host: str = 'localhost', port: int = 27017, database: str = 'mydb'):
        self.host = host
        self.port = port
        self.database = database
        self.url = f"mongodb://{host}:{port}/{database}"
        self.connected = False
    
    def connect(self):
        print(f"[Mong
