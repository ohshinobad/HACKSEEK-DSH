---
disable-model-invocation: true
name: hs-ai-skills-design-patterns-decorator-pattern-reference
description: "装饰器模式 - 完整参考实现｜# 装饰器模式 - 完整参考实现"
metadata:
  tags: "装饰器模式,完整参考实现,ai-skills,design-patterns,decorator-pattern,reference,md"
  category: "ai-skills"
---

# 装饰器模式 - 完整参考实现

## 架构设计

```
┌──────────────────────────────┐
│      DataStream (接口)        │
│ + read(): String             │
│ + write(String)              │
│ + close()                    │
└──────────────────────────────┘
      △  △  △  △  △
      │  │  │  │  │
┌─────┘  │  │  │  └─────┐
│        │  │  │        │
FileDataStream  │  │  │  ...其他实现
               │  │  │
        ┌──────┘  │  └──────┐
        │         │         │
   DecoratorBase  │         │
   (抽象装饰器)   │         │
  • wrappedStream │         │
  • 转发所有方法  │         │
        │         │         │
    ┌───┴───┐ ┌───┴───┐ ┌───┴────┐
    │       │ │       │ │        │
 Logging  Compression  Encryption
 Decorator Decorator   Decorator
```

---

## 方案1: 标准装饰器实现（推荐用于生产）

### 完整实现代码

```java
import java.io.IOException;
import java.util.*;

// ============= 接口和基础实现 =============

/**
 * 数据流接口
 */
public interface DataStream {
    /**
     * 读取数据
     */
    String read() throws IOException;
    
    /**
     * 写入数据
     */
    void write(String data) throws IOException;
    
    /**
     * 关闭流
     */
    void close() throws IOException;
    
    /**
     * 获取元数据（用于诊断）
     */
    default Map<String, Object> getMetadata() {
        return new HashMap<>();
    }
}

/**
 * 文件数据流（核心实现）
 */
public class FileDataStream implements DataStream {
    private String filename;
    private StringBuilder content;
    private boolean closed = false;
    
    public FileDataStream(String filename) {
        this.filename = filename;
        this.content = new StringBuilder();
    }
    
    @Override
    public String read() throws IOException {
        if (closed) throw new IOException("Stream is closed");
        return content.toString();
    }
    
    @Override
    public void write(String data) throws IOException {
        if (closed) throw new IOException("Stream is closed");
        content.append(data);
    }
    
    @Override
    public void close() throws IOException {
        closed = true;
        System.out.println("[FileStream] Closed: " + filename);
    }
    
    @Override
    public Map<String, Object> getMetadata() {
        Map<String, Object> metadata = new HashMap<>();
        metadata.put("type", "FileDataStream");
        metadata.put("filename", filename);
        metadata.put("size", content.length());
        metadata.put("closed", closed);
        return metadata;
    }
}

// ============= 抽象装饰器基类 =============

/**
 * 装饰器基类 - 所有装饰器都继承这个
 */
public abstract class DataStreamDecorator implements DataStream {
    protected DataStream wrappedStream;
    protected String decoratorName;
    
    protected DataStreamDecorator(DataStream stream, String name) {
        this.wrappedStream = stream;
        this.decoratorName = name;
    }
    
    /**
     * 获取被装饰的流（支持链式查询）
     */
    public DataStream getWrapped() {
        return wrappedStream;
    }
    
    /**
     * 获取装饰器名称
     */
    public String getDecoratorName() {
        return decoratorName;
    }
    
    /**
     * 默认转发：直接委托到被装饰对象
     */
    @Override
    public String read() throws IOException {
        return wrappedStream.read();
    }
    
    @Override
    public void write(String data) throws IOException {
        wrappedStream.write(data);
    }
    
    @Override
    public void close() throws IOException {
        wrappedStream.close();
    }
    
    @Override
    public Map<String, Object> getMetadata() {
        Map<String, Object> metadata = wrappedStream.getMetadata();
        metadata.put("decorator_" + decoratorName, true);
        return metadata;
    }
}

// ============= 具体装饰器1: 日志装饰器 =============

/**
 * 日志装饰器 - 记录所有操作
 */
public class LoggingDecorator extends DataStreamDecorator {
    private static final org.slf4j.Logger logger = 
        org.slf4j.LoggerFactory.getLogger(LoggingDecorator.class);
    private long operationCount = 0;
    
    public LoggingDecorator(DataStream stream) {
        super(stream, "Logging");
    }
    
    @Override
    public String read() throws IOException {
        operationCount++;
        long startTime = System.currentTimeMillis();
        
        System.out.println("[LOG #" + operationCount + "] Reading...");
        try {
            String result = wrappedStream.read();
            long duration = System.currentTimeMillis() - startTime;
            System.out.println("[LOG #" + operationCount + "] Read successful (" + 
                result.length() + " bytes, " + duration + "ms)");
            return result;
        } catch (IOException e) {
            System.out.println("[LOG #" + operationCount + "] Read failed: " + e.getMessage());
            throw e;
        }
    }
    
    @Override
    public void write(String data) throws IOException {
        operationCount++;
        long startTime = System.currentTimeMillis();
        
        System.out.println("[LOG #" + operationCount + "] Writing " + data.length() + " bytes...");
        try {
            wrappedStream.write(data);
            long duration = System.currentTimeMillis() - startTime;
            System.out.println("[LOG #" + operationCount + "] Write successful (" + duration + "ms)");
        } catch (IOException e) {
            System.out.println("[LOG #" + operationCount + "] Write failed: " + e.getMessage());
            throw e;
        }
    }
    
    @Override
    public void close() throws IOException {
        System.out.println("[LOG] Closing (total operations: " + operationCount + ")");
        wrappedStream.close();
    }
}

// ============= 具体装饰器2: 压缩装饰器 =============

/**
 * 压缩装饰器 - 压缩写入的数据，解压读取的数据
 */
public class CompressionDecorator extends DataStreamDecorator {
    private static final String COMPRESSION_PREFIX = "GZIP::";
    
    public CompressionDecorator(DataStream stream) {
        super(stream, "Compression");
    }
    
    @Override
    public String read() throws IOException {
        String compressed = wrappedStream.read();
        String decompressed = decompress(compressed);
        System.out.println("[Compression] Decompressed: " + compressed.length() + 
            " bytes → " + decompressed.length() + " bytes");
        return decompressed;
    }
    
    @Override
    public void write(String data) throws IOException {
        String compressed = compress(data);
        System.out.println("[Compression] Compressed: " + data.length() + 
            " bytes → " + compressed.length() + " bytes");
        wrappedStream.write(compressed);
    }
    
    private String compress(String data) {
        // 简化的压缩模拟
        return COMPRESSION_PREFIX + data.replaceAll("\\s+", " ");
    }
    
    private String decompress(String data) {
        // 简化的解压模拟
        if (data.startsWith(COMPRESSION_PREFIX)) {
            return data.substring(COMPRESSION_PREFIX.length());
        }
        return data;
    }
}

// ============= 具体装饰器3: 加密装饰器 =============

/**
 * 加密装饰器 - 加密写入的数据，解密读取的数据
 */
public class EncryptionDecorator extends DataStreamDecorator {
    private static final String ENCRYPTION_PREFIX = "ENC::";
    private static final int SHIFT = 3;  // 简化的ROT3加密
    
    public EncryptionDecorator(DataStream stream) {
        super(stream, "Encryption");
    }
    
    @Override
    public String read() throws IOException {
        String encrypted = wrappedStream.read();
        String decrypted = decrypt(encrypted);
        System.out.println("[Encryption] Decrypted successfully");
        return decrypted;
    }
    
    @Override
    public void write(String data) throws IOException {
        String encrypted = encrypt(data);
        System.out.println("[Encryption] Encrypted: " + data.length() + 
            " bytes → " + encrypted.length() + " bytes");
        wrappedStream.write(encrypted);
    }
    
    private String encrypt(String data) {
        StringBuilder encrypted = new StringBuilder(ENCRYPTION_PREFIX);
        for (char c : data.toCharArray()) {
            encrypted.append((char) (c + SHIFT));
        }
        return encrypted.toString();
    }
    
    private String decrypt(String data) {
        if (!data.startsWith(ENCRYPTION_PREFIX)) {
            return data;
        }
        
        String encryptedPart = data.substring(ENCRYPTION_PREFIX.length());
        StringBuilder decrypted = new StringBuilder();
        for (char c : encryptedPart.toCharArray()) {
            decrypted.append((char) (c - SHIFT));
        }
        return decrypted.toString();
    }
}

// ============= 具体装饰器4: 缓冲装饰器 =============

/**
 * 缓冲装饰器 - 批量处理写入操作
 */
public class BufferingDecorator extends DataStreamDecorator {
    private List<String> writeBuffer = new ArrayList<>();
    private static final int BUFFER_SIZE = 1024;
    private long bytesBuffered = 0;
    
    public BufferingDecorator(DataStream stream) {
        super(stream, "Buffering");
    }
    
    @Override
    public String read() throws IOException {
        // 读取前先刷新缓冲
        flush();
        return wrappedStream.read();
    }
    
    @Override
    public void write(String data) throws IOException {
        writeBuffer.add(data);
        bytesBuffered += data.length();
        
        System.out.println("[Buffering] Buffered: " + data.length() + 
            " bytes (total: " + bytesBuffered + "/" + BUFFER_SIZE + ")");
        
        if (bytesBuffered >= BUFFER_SIZE) {
            flush();
        }
    }
    
    @Override
    public void close() throws IOException {
        System.out.println("[Buffering] Closing, flushing " + writeBuffer.size() + 
            " buffered items");
        flush();
        wrappedStream.close();
    }
    
    /**
     * 刷新缓冲区到底层流
     */
    public void flush() throws IOException {
        if (!writeBuffer.isEmpty()) {
            System.out.println("[Buffering] Flushing " + writeBuffer.size() + 
                " items (" + bytesBuffered + " bytes)");
            
            for (String item : writeBuffer) {
                wrappedStream.write(item);
            }
            
            writeBuffer.clear();
            bytesBuffered = 0;
        }
    }
}

// ============= Builder模式辅助 =============

/**
 * 数据流构建器 - 简化装饰链的构建
 */
public class DataStreamBuilder {
    private DataStream stream;
    private List<String> decorators = new ArrayList<>();
    
    public DataStreamBuilder(DataStream baseStream) {
        this.stream = baseStream;
    }
    
    public DataStreamBuilder withLogging() {
        stream = new LoggingDecorator(stream);
        decorators.add("Logging");
        return this;
    }
    
    public DataStreamBuilder withCompression() {
        stream = new CompressionDecorator(stream);
        decorators.add("Compression");
        return this;
    }
    
    public DataStreamBuilder withEncryption() {
        stream = new EncryptionDecorator(stream);
        decorators.add("Encryption");
        return this;
    }
    
    public DataStreamBuilder withBuffering() {
        stream = new BufferingDecorator(stream);
        decorators.add("Buffering");
        return this;
    }
    
    public DataStream build() {
        System.out.println("[Builder] Created stream with decorators: " + decorators);
        return stream;
    }
}

// ============= 诊断工具 =============

/**
 * 装饰器链诊断工具
 */
public class DecoratorDiagnostics {
    public static void printChain(DataStream stream) {
        System.out.println("\n=== Decorator Chain Analysis ===");
        List<String> chain = new ArrayList<>();
        Object current = stream;
        int level = 0;
        
        while (current instanceof DataStreamDecorator) {
            DataStreamDecorator decorator = (DataStreamDecorator) current;
            chain.add(decorator.getDecoratorName());
            System.out.println("Level " + level + ": " + decorator.getDecoratorName());
            current = decorator.getWrapped();
            level++;
        }
        
        System.out.println("Level " + level + ": " + current.getClass().getSimpleName() + " (core)");
        System.out.println("Total depth: " + level);
        System.out.println("Decorators (outside to inside): " + chain);
        System.out.println("================================\n");
    }
}

// ============= 使用示例 =============

public class DecoratorPatternDemo {
    public static void main(String[] args) throws IOException {
        System.out.println("========== 装饰器模式演示 ==========\n");
        
        // 场景1: 基础使用 - 单个装饰器
        System.out.println("【场景1】单个装饰器");
        System.out.println("----------------------------------------");
        DataStream basicStream = new FileDataStream("basic.txt");
        basicStream = new LoggingDecorator(basicStream);
        
        basicStream.write("Hello World");
        String data1 = basicStream.read();
        System.out.println("Data: " + data1 + "\n");
        
        // 场景2: 装饰器链 - 多个装饰器组合
        System.out.println("【场景2】装饰器链（压缩+加密+日志）");
        System.out.println("----------------------------------------");
        DataStream chainedStream = new FileDataStream("chained.txt");
        chainedStream = new CompressionDecorator(chainedStream);
        chainedStream = new EncryptionDecorator(chainedStream);
        chainedStream = new LoggingDecorator(chainedStream);
        
        DecoratorDiagnostics.printChain(chainedStream);
        
        chainedStream.write("This is a secret message!");
        String data2 = chainedStream.read();
        System.out.println("Final data: " + data2 + "\n");
        
        // 场景3: 装饰顺序差异
        System.out.println("【场景3】装饰顺序对结果的影响");
        System.out.println("----------------------------------------");
        
        System.out.println("顺序A: 先压缩后加密");
        DataStream streamA = new EncryptionDecorator(
            new CompressionDecorator(new FileDataStream("order_a.txt"))
        );
        streamA.write("Important Data");
        String resultA = streamA.read();
        System.out.println("Result A: " + resultA);
        
        System.out.println("\n顺序B: 先加密后压缩");
        DataStream streamB = new CompressionDecorator(
            new EncryptionDecorator(new FileDataStream("order_b.txt"))
        );
        streamB.write("Important Data");
        String resultB = streamB.read();
        System.out.println("Result B: " + resultB);
        System.out.println("结果不同！顺序很重要。\n");
        
        // 场景4: Builder模式简化构建
        System.out.println("【场景4】使用Builder简化装饰链构建");
        System.out.println("----------------------------------------");
        DataStream builtStream = new DataStreamBuilder(new FileDataStream("built.txt"))
            .withLogging()
            .withCompression()
            .withEncryption()
            .withBuffering()
            .build();
        
        DecoratorDiagnostics.printChain(builtStream);
        
        builtStream.write("Data part 1 ");
        builtStream.write("Data part 2 ");
        builtStream.write("Data part 3 ");  // 触发缓冲刷新
        String data4 = builtStream.read();
        System.out.println("Buffered data: " + data4);
        builtStream.close();
        System.out.println();
        
        // 场景5: 异常处理
        System.out.println("【场景5】异常处理");
        System.out.println("----------------------------------------");
        try {
            DataStream errorStream = new LoggingDecorator(
                new FileDataStream("error.txt")
            );
            
            errorStream.close();
            errorStream.write("This should fail");  // 写入到已关闭流
        } catch (IOException e) {
            System.out.println("Caught exception: " + e.getMessage());
        }
        System.out.println();
        
        // 场景6: 元数据查询
        System.out.println("【场景6】装饰器链诊断信息");
        System.out.println("----------------------------------------");
        DataStream diagnosticStream = new DataStreamBuilder(
            new FileDataStream("diagnostic.txt")
        )
            .withLogging()
            .withCompression()
            .build();
        
        diagnosticStream.write("test");
        Map<String, Object> metadata = diagnosticStream.getMetadata();
        System.out.println("Metadata:");
        metadata.forEach((k, v) -> System.out.println("  " + k + ": " + v));
    }
}
```

---

## 方案2: Python实现

```python
from abc import ABC, abstractmethod
from typing import Optional, Dict
import time

class DataStream(ABC):
    """数据流接口"""
    
    @abstractmethod
    def read(self) -> str:
        pass
    
    @abstractmethod
    def write(self, data: str) -> None:
        pass
    
    @abstractmethod
    def close(self) -> None:
        pass

class FileDataStream(DataStream):
    """文件数据流实现"""
    
    def __init__(self, filename: str):
        self.filename = filename
        self.content = ""
        self.closed = False
    
    def read(self) -> str:
        if self.closed:
            raise IOError("Stream is closed")
        return self.content
    
    def write(self, data: str) -> None:
        if self.closed:
            raise IOError("Stream is closed")
        self.content += data
    
    def close(self) -> None:
        self.closed = True
        print(f"[FileStream] Closed: {self.filename}")

class DataStreamDecorator(DataStream, ABC):
    """装饰器基类"""
    
    def __init__(self, stream: DataStream, name: str):
        self._wrapped = stream
        self._name = name
    
    def get_wrapped(self) -> DataStream:
        return self._wrapped
    
    def get_name(self) -> str:
        return self._name
    
    def read(self) -> str:
        return self._wrapped.read()
    
    def write(self, data: str) -> None:
        self._wrapped.write(data)
    
    def close(self) -> None:
        self._wrapped.close()

class LoggingDecorator(DataStreamDecorator):
    """日志装饰器"""
    
    def __init__(self, stream: DataStream):
        super().__init__(stream, "Logging")
        self._operation_count = 0
    
    def read(self) -> str:
        self._operation_count += 1
        start_time = time.time()
        
        print(f"[LOG #{self._operation_count}] Reading...")
        try:
            result = self._wrapped.read()
            duration = (time.time() - start_time) * 1000
            print(f"[LOG #{self._operation_count}] Read successful ({len(result)} bytes, {duration:.1f}ms)")
            return result
        except Exception as e:
            print(f"[LOG #{self._operation_count}] Read failed: {e}")
            raise

class CompressionDecorator(DataStreamDecorator):
    """压缩装饰器"""
    
    COMPRESSION_PREFIX = "GZIP::"
    
    def __init__(self, stream: DataStream):
        super().__init__(stream, "Compression")
    
    def read(self) -> str:
        compressed = self._wrapped.read()
        decompressed = self._decompress(compressed)
        print(f"[Compression] Decompressed: {len(compressed)} bytes → {len(decompressed)} bytes")
        return decompressed
    
    def write(self, data: str) -> None:
        compressed = self._compress(data)
        print(f"[Compression] Compressed: {len(data)} bytes → {len(compressed)} bytes")
        self._wrapped.write(compressed)
    
    def _compress(self, data: str) -> str:
        return self.COMPRESSION_PREFIX + " ".join(data.split())
    
    def _decompress(self, data: str) -> str:
        if data.startswith(self.COMPRESSION_PREFIX):
            return data[len(self.COMPRESSION_PREFIX):]
        return data

class EncryptionDecorator(DataStreamDecorator):
    """加密装饰器"""
    
    ENCRYPTION_PREFIX = "ENC::"
    SHIFT = 3
    
    def __init__(self, stream: DataStream):
        super().__init__(stream, "Encryption")
    
    def read(self) -> str:
        encrypted = self._wrapped.read()
        decrypted = self._decrypt(encrypted)
        print(f"[Encryption] Decrypted successfully")
        return decrypted
    
    def write(self, data: str) -> None:
        encrypted = self._encrypt(data)
        print(f"[Encryption] Encrypted: {len(data)} bytes → {len(encrypted)} bytes")
        self._wrapped.write(encrypted)
    
    def _encrypt(self, data: str) -> str:
        encrypted = 
