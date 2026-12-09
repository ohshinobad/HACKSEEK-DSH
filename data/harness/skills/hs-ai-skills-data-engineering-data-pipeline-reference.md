---
disable-model-invocation: true
name: hs-ai-skills-data-engineering-data-pipeline-reference
description: "数据流水线参考文档｜# 数据流水线参考文档"
metadata:
  tags: "数据流水线参考文档,ai-skills,data-engineering,data-pipeline,reference,md"
  category: "ai-skills"
---

# 数据流水线参考文档

## 数据流水线概述

### 什么是数据流水线
数据流水线是一系列数据处理步骤的集合，用于从多个数据源提取数据，经过转换和处理后，最终加载到目标系统中。

### 流水线类型
- **批处理流水线**: 定期处理大量数据
- **流处理流水线**: 实时处理连续数据流
- **混合流水线**: 结合批处理和流处理
- **ETL流水线**: 抽取、转换、加载的标准流程
- **ELT流水线**: 抽取、加载、转换的现代化流程

### 核心组件
- **数据源**: 各种数据输入源
- **数据抽取**: 从源系统获取数据
- **数据转换**: 清洗、转换、丰富数据
- **数据加载**: 将处理后的数据写入目标系统
- **监控**: 监控流水线运行状态
- **调度**: 控制流水线执行时机

## 数据源接入

### 关系型数据库接入

#### MySQL连接配置
```python
import mysql.connector
from mysql.connector import Error
import pandas as pd

class MySQLConnector:
    def __init__(self, host, port, database, username, password):
        self.host = host
        self.port = port
        self.database = database
        self.username = username
        self.password = password
        self.connection = None
    
    def connect(self):
        try:
            self.connection = mysql.connector.connect(
                host=self.host,
                port=self.port,
                database=self.database,
                user=self.username,
                password=self.password
            )
            print("MySQL连接成功")
            return True
        except Error as e:
            print(f"MySQL连接失败: {e}")
            return False
    
    def execute_query(self, query, params=None):
        if not self.connection:
            self.connect()
        
        try:
            cursor = self.connection.cursor(dictionary=True)
            cursor.execute(query, params)
            
            if query.strip().upper().startswith('SELECT'):
                result = cursor.fetchall()
                return pd.DataFrame(result)
            else:
                self.connection.commit()
                return cursor.rowcount
                
        except Error as e:
            print(f"查询执行失败: {e}")
            return None
        finally:
            cursor.close()
    
    def close(self):
        if self.connection and self.connection.is_connected():
            self.connection.close()
            print("MySQL连接已关闭")

# 使用示例
mysql_connector = MySQLConnector(
    host="localhost",
    port=3306,
    database="test_db",
    username="root",
    password="password"
)

# 执行查询
df = mysql_connector.execute_query("SELECT * FROM users WHERE age > %s", (25,))
print(df.head())

# 执行更新
affected_rows = mysql_connector.execute_query(
    "UPDATE users SET status = %s WHERE id = %s", 
    ("active", 1)
)
print(f"影响行数: {affected_rows}")
```

#### PostgreSQL连接配置
```python
import psycopg2
from psycopg2 import sql
import pandas as pd

class PostgreSQLConnector:
    def __init__(self, host, port, database, username, password):
        self.host = host
        self.port = port
        self.database = database
        self.username = username
        self.password = password
        self.connection = None
    
    def connect(self):
        try:
            self.connection = psycopg2.connect(
                host=self.host,
                port=self.port,
                database=self.database,
                user=self.username,
                password=self.password
            )
            print("PostgreSQL连接成功")
            return True
        except psycopg2.Error as e:
            print(f"PostgreSQL连接失败: {e}")
            return False
    
    def execute_query(self, query, params=None):
        if not self.connection:
            self.connect()
        
        try:
            cursor = self.connection.cursor()
            
            if params:
                cursor.execute(query, params)
            else:
                cursor.execute(query)
            
            if query.strip().upper().startswith('SELECT'):
                columns = [desc[0] for desc in cursor.description]
                rows = cursor.fetchall()
                return pd.DataFrame(rows, columns=columns)
            else:
                self.connection.commit()
                return cursor.rowcount
                
        except psycopg2.Error as e:
            print(f"查询执行失败: {e}")
            return None
        finally:
            cursor.close()
    
    def copy_from_csv(self, table_name, csv_file, delimiter=','):
        if not self.connection:
            self.connect()
        
        try:
            cursor = self.connection.cursor()
            with open(csv_file, 'r') as f:
                cursor.copy_expert(
                    f"COPY {table_name} FROM STDIN WITH DELIMITER '{delimiter}' CSV HEADER",
                    f
                )
            self.connection.commit()
            print("CSV数据导入成功")
        except psycopg2.Error as e:
            print(f"CSV导入失败: {e}")
        finally:
            cursor.close()

# 使用示例
pg_connector = PostgreSQLConnector(
    host="localhost",
    port=5432,
    database="test_db",
    username="postgres",
    password="password"
)

# 执行查询
df = pg_connector.execute_query("SELECT * FROM products WHERE price > %s", (100,))
print(df.head())
```

### NoSQL数据库接入

#### MongoDB连接配置
```python
from pymongo import MongoClient
from pymongo.errors import ConnectionFailure
import pandas as pd

class MongoDBConnector:
    def __init__(self, host, port, database, username=None, password=None):
        self.host = host
        self.port = port
        self.database = database
        self.username = username
        self.password = password
        self.client = None
        self.db = None
    
    def connect(self):
        try:
            if self.username and self.password:
                connection_string = f"mongodb://{self.username}:{self.password}@{self.host}:{self.port}/{self.database}"
            else:
                connection_string = f"mongodb://{self.host}:{self.port}"
            
            self.client = MongoClient(connection_string)
            self.db = self.client[self.database]
            
            # 测试连接
            self.client.admin.command('ping')
            print("MongoDB连接成功")
            return True
        except ConnectionFailure as e:
            print(f"MongoDB连接失败: {e}")
            return False
    
    def find_documents(self, collection_name, query=None, projection=None):
        if not self.db:
            self.connect()
        
        try:
            collection = self.db[collection_name]
            cursor = collection.find(query or {}, projection or {})
            documents = list(cursor)
            return pd.DataFrame(documents)
        except Exception as e:
            print(f"查询失败: {e}")
            return pd.DataFrame()
    
    def insert_documents(self, collection_name, documents):
        if not self.db:
            self.connect()
        
        try:
            collection = self.db[collection_name]
            if isinstance(documents, list):
                result = collection.insert_many(documents)
                return len(result.inserted_ids)
            else:
                result = collection.insert_one(documents)
                return 1
        except Exception as e:
            print(f"插入失败: {e}")
            return 0
    
    def update_documents(self, collection_name, query, update, upsert=False):
        if not self.db:
            self.connect()
        
        try:
            collection = self.db[collection_name]
            result = collection.update_many(query, update, upsert=upsert)
            return result.modified_count
        except Exception as e:
            print(f"更新失败: {e}")
            return 0
    
    def close(self):
        if self.client:
            self.client.close()
            print("MongoDB连接已关闭")

# 使用示例
mongo_connector = MongoDBConnector(
    host="localhost",
    port=27017,
    database="test_db",
    username="admin",
    password="password"
)

# 查询文档
df = mongo_connector.find_documents("users", {"age": {"$gt": 25}})
print(df.head())

# 插入文档
new_users = [
    {"name": "Alice", "age": 30, "city": "New York"},
    {"name": "Bob", "age": 25, "city": "Los Angeles"}
]
inserted_count = mongo_connector.insert_documents("users", new_users)
print(f"插入文档数: {inserted_count}")
```

#### Redis连接配置
```python
import redis
from redis.exceptions import ConnectionError
import json
import pandas as pd

class RedisConnector:
    def __init__(self, host, port, password=None, db=0):
        self.host = host
        self.port = port
        self.password = password
        self.db = db
        self.client = None
    
    def connect(self):
        try:
            self.client = redis.Redis(
                host=self.host,
                port=self.port,
                password=self.password,
                db=self.db,
                decode_responses=True
            )
            
            # 测试连接
            self.client.ping()
            print("Redis连接成功")
            return True
        except ConnectionError as e:
            print(f"Redis连接失败: {e}")
            return False
    
    def set_value(self, key, value, ex=None):
        if not self.client:
            self.connect()
        
        try:
            if isinstance(value, (dict, list)):
                value = json.dumps(value)
            
            return self.client.set(key, value, ex=ex)
        except Exception as e:
            print(f"设置值失败: {e}")
            return False
    
    def get_value(self, key):
        if not self.client:
            self.connect()
        
        try:
            value = self.client.get(key)
            if value:
                try:
                    return json.loads(value)
                except json.JSONDecodeError:
                    return value
            return None
        except Exception as e:
            print(f"获取值失败: {e}")
            return None
    
    def list_keys(self, pattern="*"):
        if not self.client:
            self.connect()
        
        try:
            return self.client.keys(pattern)
        except Exception as e:
            print(f"获取键列表失败: {e}")
            return []
    
    def delete_key(self, key):
        if not self.client:
            self.connect()
        
        try:
            return self.client.delete(key)
        except Exception as e:
            print(f"删除键失败: {e}")
            return 0
    
    def get_hash_data(self, key):
        if not self.client:
            self.connect()
        
        try:
            hash_data = self.client.hgetall(key)
            return pd.DataFrame(list(hash_data.items()), columns=['field', 'value'])
        except Exception as e:
            print(f"获取哈希数据失败: {e}")
            return pd.DataFrame()

# 使用示例
redis_connector = RedisConnector(
    host="localhost",
    port=6379,
    password="password",
    db=0
)

# 设置值
redis_connector.set_value("user:1", {"name": "Alice", "age": 30})
redis_connector.set_value("user:2", {"name": "Bob", "age": 25})

# 获取值
user_data = redis_connector.get_value("user:1")
print(f"用户数据: {user_data}")

# 列出所有键
keys = redis_connector.list_keys("user:*")
print(f"用户键: {keys}")
```

### 文件系统接入

#### 本地文件读取
```python
import pandas as pd
import os
from pathlib import Path
import json
import csv

class FileSystemConnector:
    def __init__(self, base_path):
        self.base_path = Path(base_path)
    
    def read_csv(self, file_path, **kwargs):
        full_path = self.base_path / file_path
        
        if not full_path.exists():
            raise FileNotFoundError(f"文件不存在: {full_path}")
        
        try:
            return pd.read_csv(full_path, **kwargs)
        except Exception as e:
            print(f"读取CSV文件失败: {e}")
            return pd.DataFrame()
    
    def read_json(self, file_path, **kwargs):
        full_path = self.base_path / file_path
        
        if not full_path.exists():
            raise FileNotFoundError(f"文件不存在: {full_path}")
        
        try:
            return pd.read_json(full_path, **kwargs)
        except Exception as e:
            print(f"读取JSON文件失败: {e}")
            return pd.DataFrame()
    
    def read_parquet(self, file_path, **kwargs):
        full_path = self.base_path / file_path
        
        if not full_path.exists():
            raise FileNotFoundError(f"文件不存在: {full_path}")
        
        try:
            return pd.read_parquet(full_path, **kwargs)
        except Exception as e:
            print(f"读取Parquet文件失败: {e}")
            return pd.DataFrame()
    
    def write_csv(self, df, file_path, **kwargs):
        full_path = self.base_path / file_path
        
        # 创建目录（如果不存在）
        full_path.parent.mkdir(parents=True, exist_ok=True)
        
        try:
            df.to_csv(full_path, **kwargs)
            print(f"CSV文件写入成功: {full_path}")
            return True
        except Exception as e:
            print(f"写入CSV文件失败: {e}")
            return False
    
    def write_parquet(self, df, file_path, **kwargs):
        full_path = self.base_path / file_path
        
        # 创建目录（如果不存在）
        full_path.parent.mkdir(parents=True, exist_ok=True)
        
        try:
            df.to_parquet(full_path, **kwargs)
            print(f"Parquet文件写入成功: {full_path}")
            return True
        except Exception as e:
            print(f"写入Parquet文件失败: {e}")
            return False
    
    def list_files(self, pattern="*"):
        try:
            return list(self.base_path.glob(pattern))
        except Exception as e:
            print(f"列出文件失败: {e}")
            return []
    
    def get_file_info(self, file_path):
        full_path = self.base_path / file_path
        
        if not full_path.exists():
            return None
        
        try:
            stat = full_path.stat()
            return {
                'name': full_path.name,
                'size': stat.st_size,
                'modified': stat.st_mtime,
                'created': stat.st_ctime
            }
        except Exception as e:
            print(f"获取文件信息失败: {e}")
            return None

# 使用示例
fs_connector = FileSystemConnector("/data/files")

# 读取CSV文件
df = fs_connector.read_csv("users.csv", encoding='utf-8')
print(df.head())

# 读取JSON文件
df_json = fs_connector.read_json("products.json")
print(df_json.head())

# 写入Parquet文件
fs_connector.write_parquet(df, "processed/users.parquet")

# 列出所有CSV文件
csv_files = fs_connector.list_files("*.csv")
print(f"CSV文件: {csv_files}")
```

#### 云存储接入 (S3)
```python
import boto3
from botocore.exceptions import ClientError, NoCredentialsError
import pandas as pd
import io

class S3Connector:
    def __init__(self, aws_access_key_id, aws_secret_access_key, region_name='us-east-1'):
        self.aws_access_key_id = aws_access_key_id
        self.aws_secret_access_key = aws_secret_access_key
        self.region_name = region_name
        self.client = None
        self.resource = None
    
    def connect(self):
        try:
            self.client = boto3.client(
                's3',
                aws_access_key_id=self.aws_access_key_id,
                aws_secret_access_key=self.aws_secret_access_key,
                region_name=self.region_name
            )
            
            self.resource = boto3.resource(
                's3',
                aws_access_key_id=self.aws_access_key_id,
                aws_secret_access_key=self.aws_secret_access_key,
                region_name=self.region_name
            )
            
            print("S3连接成功")
            return True
        except NoCredentialsError:
            print("AWS凭证未找到")
            return False
        except Exception as e:
            print(f"S3连接失败: {e}")
            return False
    
    def read_csv_from_s3(self, bucket_name, file_path, **kwargs):
        if not self.client:
            self.connect()
        
        try:
            obj = self.client.get_object(Bucket=bucket_name, Key=file_path)
            df = pd.read_csv(obj['Body'], **kwargs)
            return df
        except ClientError as e:
            print(f"从S3读取CSV失败: {e}")
            return pd.DataFrame()
    
    def read_parquet_from_s3(self, bucket_name, file_path, **kwargs):
        if not self.client:
            self.connect()
        
        try:
            obj = self.client.get_object(Bucket=bucket_name, Key=file_path)
            df = pd.read_parquet(io.BytesIO(obj['Body'].read()), **kwargs)
            return df
        except ClientError as e:
            print(f"从S3读取Parquet失败: {e}")
            return pd.DataFrame()
    
    def write_csv_to_s3(self, df, bucket_name, file_path, **kwargs):
        if not self.client:
            self.connect()
        
        try:
            csv_buffer = io.StringIO()
            df.to_csv(csv_buffer, **kwargs)
            
            self.client.put_object(
                Bucket=bucket_name,
                Key=file_path,
                Body=csv_buffer.getvalue()
            )
            print(f"CSV文件写入S3成功: {file_path}")
            return True
        except ClientError as e:
            print(f"写入CSV到S3失败: {e}")
            return False
    
    def write_parquet_to_s3(self, df, bucket_name, file_path, **kwargs):
        if not self.client:
            self.connect()
        
        try:
            parquet_buffer = io.BytesIO()
            df.to_parquet(parquet_buffer, **kwargs)
            
            self.client.put_object(
                Bucket=bucket_name,
                Key=file_path,
                Body=parquet_buffer.getvalue()
            )
            print(f"Parquet文件写入S3成功: {file_path}")
            return True
        except ClientError as e:
            print(f"写入Parquet到S3失败: {e}")
            return False
    
    def list_objects(self, bucket_name, prefix=""):
        if not self.client:
            self.connect()
        
        try:
            response = self.client.list_objects_v2(Bucket=bucket_name, Prefix=prefix)
            objects = response.get('Contents', [])
            return [obj['Key'] for obj in objects]
        except ClientError as e:
            print(f"列出S3对象失败: {e}")
            return []
    
    def delete_object(self, bucket_name, file_path):
        if not self.client:
            self.connect()
        
        try:
            self.client.delete_object(Bucket=bucket_name, Key=file_path)
            print(f"S3对象删除成功: {file_path}")
            return True
        except ClientError as e:
            print(f"删除S3对象失败: {e}")
            return False

# 使用示例
s3_connector = S3Connector(
    aws_access_key_id="your_access_key",
    aws_secret_access_key="your_secret_key",
    region_name="us-west-2"
)

# 从S3读取CSV
df = s3_connector.read_csv_from_s3("my-bucket", "data/users.csv")
print(df.head())

# 写入Parquet到S3
s3_connector.write_parquet_to_s3(df, "my-bucket", "processed/users.parquet")

# 列出S3对象
objects = s3_connector.list_objects("my-bucket", "data/")
print(f"S3对象: {objects}")
```

## 数据处理

### 数据清洗

#### 数据质量检查
```python
import pandas as pd
import numpy as np
from typing import Dict, List, Tuple

class DataQualityChecker:
    def __init__(self, df: pd.DataFrame):
        self.df = df
        self.quality_report = {}
    
    def check_missing_values(self) -> Dict[str, float]:
        """检查缺失值比例"""
        missing_ratio = self.df.isnull().mean()
        self.quality_report['missing_values'] = missing_ratio.to_dict()
        return missing_ratio
    
    def check_duplicates(self) -> int:
        """检查重复行数量"""
        duplicate_count = self.df.duplicated().sum()
        self.quality_report['duplicate_rows'] = duplicate_count
        return duplicate_count
    
    def check_data_types(self) -> Dict[str, str]:
        """检查数据类型"""
        dtype_info = self.df.dtypes.astype(str).to_dict()
        self.quality_report['data_types'] = dtype_info
        return dtype_info
    
    def check_value_ranges(self, numeric_columns: List[str] = None) -> Dict[str, Dict]:
        """检查数值范围"""
        if numeric_columns is None:
            numeric_columns = self.df.select_dtypes(include=[np.number]).columns.tolist()
        
        range_info = {}
        for col in numeric_columns:
            if col in self.df.columns:
                range_info[col] = {
                    'min': self.df[col].min(),
                    'max': self.df
