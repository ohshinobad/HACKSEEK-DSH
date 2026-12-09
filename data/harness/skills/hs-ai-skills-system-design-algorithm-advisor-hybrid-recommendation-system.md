---
disable-model-invocation: true
name: hs-ai-skills-system-design-algorithm-advisor-hybrid-recommendation-system
description: "混合推荐系统完整实现方案｜# 混合推荐系统完整实现方案"
metadata:
  tags: "混合推荐系统完整实现方案,ai-skills,system-design,algorithm-advisor,hybrid-recommendation-system,md"
  category: "ai-skills"
---

# 混合推荐系统完整实现方案

## 系统总体架构

```
┌──────────────────────────────────────────────────────────────┐
│                        用户请求                               │
│              /recommend?user_id=123&limit=20                 │
└────────────────┬─────────────────────────────────────────────┘
                 │
                 ▼
┌─────────────────────────────────────────────────────────────┐
│                  在线推荐服务层 (<100ms)                      │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────┐   ┌──────────────┐   ┌──────────────┐    │
│  │  召回模块     │   │  协同过滤    │   │  内容推荐    │    │
│  │  (快速查询)   │   │  (缓存)      │   │  (缓存)      │    │
│  │  <20ms       │   │  <30ms       │   │  <30ms       │    │
│  └──────┬───────┘   └──────┬───────┘   └──────┬───────┘    │
│         │                  │                  │              │
│         │ Redis热点        │ 预计算缓存      │ 预计算缓存   │
│         │ (命中率90%)      │ (命中率80%)     │ (命中率85%)  │
│         │                  │                  │              │
│         └──────────────────┼──────────────────┘              │
│                            │                                 │
│                            ▼                                 │
│         ┌──────────────────────────────────┐                │
│         │   融合层 (权重聚合)               │                │
│         │  CF(50%) + Content(30%) +        │                │
│         │  Popularity(20%)                 │                │
│         │           <20ms                  │                │
│         └──────────┬───────────────────────┘                │
│                    │                                        │
│                    ▼                                        │
│         ┌──────────────────────────────────┐                │
│         │   多样性排序 & 品类约束           │                │
│         │  - 覆盖5+个品类                  │                │
│         │  - 去重 (避免重复)               │                │
│         │  - 冷门商品混入 (10%)           │                │
│         │           <20ms                  │                │
│         └──────────┬───────────────────────┘                │
│                    │                                        │
│                    ▼                                        │
│         ┌──────────────────────────────────┐                │
│         │   CTR预测排序 (最终排序)         │                │
│         │  - 用户点击率模型预测            │                │
│         │  - 排序最有可能点击的商品        │                │
│         │           <10ms                  │                │
│         └──────────┬───────────────────────┘                │
│                    │                                        │
│                    ▼                                        │
│         ┌──────────────────────────────────┐                │
│         │   返回结果 (Top-20)               │                │
│         │   总耗时: 80-100ms                │                │
│         └──────────────────────────────────┘                │
│                                                               │
└─────────────────────────────────────────────────────────────┘
                            │
                            ▼
                      ┌──────────────┐
                      │  日志记录    │
                      │  (用于反馈)  │
                      └──────────────┘
                            │
                            ▼
        ┌───────────────────────────────────────┐
        │     离线计算层 (每天运行 1 次)        │
        ├───────────────────────────────────────┤
        │                                       │
        │  ┌────────────────────────────────┐  │
        │  │ 协同过滤 (Item-based CF)       │  │
        │  ├────────────────────────────────┤  │
        │  │ 1. 计算商品相似度矩阵          │  │
        │  │ 2. 生成用户推荐列表            │  │
        │  │ 3. 持久化到缓存和数据库        │  │
        │  │ 成本: 100万商品 → ~30min      │  │
        │  └────────────────────────────────┘  │
        │                                       │
        │  ┌────────────────────────────────┐  │
        │  │ 内容特征 & 相似度计算          │  │
        │  ├────────────────────────────────┤  │
        │  │ 1. 提取商品特征(类别、标签等) │  │
        │  │ 2. 计算商品内容相似度          │  │
        │  │ 3. 生成用户兴趣向量            │  │
        │  │ 成本: 100万商品 → ~20min      │  │
        │  └────────────────────────────────┘  │
        │                                       │
        │  ┌────────────────────────────────┐  │
        │  │ 用户聚类 & 热度统计            │  │
        │  ├────────────────────────────────┤  │
        │  │ 1. 用户行为聚类                │  │
        │  │ 2. 商品热度排序                │  │
        │  │ 3. 冷启动用户处理              │  │
        │  │ 成本: 1000万用户 → ~40min     │  │
        │  └────────────────────────────────┘  │
        │                                       │
        │  ┌────────────────────────────────┐  │
        │  │ CTR 预测模型训练               │  │
        │  ├────────────────────────────────┤  │
        │  │ 1. 用LightGBM训练CTR模型      │  │
        │  │ 2. 特征工程 (用户、商品、上下文)│ │
        │  │ 3. 模型部署到在线服务          │  │
        │  │ 成本: ~50min                    │  │
        │  └────────────────────────────────┘  │
        │                                       │
        │  总耗时: ~2.5 小时                   │
        │  运行时间: 每天 02:00 - 04:30       │
        │                                       │
        └───────────────────────────────────────┘
```

---

## 架构层级详解

### 1️⃣ 召回层 (Recall Layer) - 快速获取候选集

**目标**: 从 100 万商品中快速筛选出 500 个候选商品

**三个召回通道:**

#### A. 协同过滤召回 (50% 权重)
```
原理:
  - 如果用户 A 和用户 B 的行为相似
  - 那么 A 购买的商品，B 也可能感兴趣

实现 (Item-based Collaborative Filtering):
  1. 构建用户-商品交互矩阵
     用户1: [1, 0, 1, 0, 1, ...]  (1=购买, 0=未购买)
     用户2: [1, 1, 0, 0, 1, ...]

  2. 计算商品相似度
     sim(商品i, 商品j) =
       同时被用户购买的次数 /
       min(购买用户i的人数, 购买用户j的人数)

  3. 对每个用户，找到他购买过的相似商品
     推荐列表 = TopN(与用户购买过的商品相似的商品)

性能:
  - 离线计算: O(100万² ) 但只算一次
  - 在线查询: O(用户历史购买数 × log(候选数))
  - 缓存命中: 热点用户 90%+

优点:
  - 准确率最高 (85-90%)
  - 能发现隐藏的需求

缺点:
  - 冷启动差 (新用户/新商品无法推荐)
  - 计算成本高
```

#### B. 内容推荐 (30% 权重)
```
原理:
  - 基于商品属性和用户偏好
  - 推荐相似的商品

实现 (Content-Based Filtering):
  1. 特征提取
     商品特征 = [类别, 品牌, 价格, 评分, 销量, ...]
     用户偏好 = 平均(用户浏览/购买商品的特征)

  2. 相似度计算 (余弦相似度)
     相似度 = 商品特征 · 用户偏好 / (||商品|| × ||用户||)

  3. 推荐相似商品
     推荐列表 = TopN(与用户偏好相似的商品)

性能:
  - 离线计算: 特征提取 + 相似度计算
  - 在线查询: O(log(候选数))
  - 缓存命中: 85%+

优点:
  - 冷启动好 (新用户用热门商品 + 内容推荐)
  - 可解释性强

缺点:
  - 准确率中等 (60-70%)
  - 推荐结果相似 (有"泡沫"问题)
```

#### C. 热度排序 (20% 权重)
```
原理:
  - 简单有效，推荐当前热门商品
  - 保证基本的用户体验

实现:
  1. 计算商品热度
     热度 = 点击率 × 0.4 + 转化率 × 0.4 + 销量 × 0.2

  2. 推荐排序
     推荐列表 = TopN(按热度排序)

性能:
  - 离线计算: O(n)，每小时更新一次
  - 在线查询: O(n) 但可预计算

优点:
  - 最快，最简单
  - 用户通常喜欢热门商品

缺点:
  - 无个性化
  - 易形成热门商品堆积
```

**三个通道的融合:**
```python
# 伪代码
def recall_candidates(user_id):
    # 三个通道分别获取候选
    cf_candidates = collaborative_filtering_recall(user_id)      # 200个
    content_candidates = content_based_recall(user_id)           # 200个
    popularity_candidates = popularity_recall()                  # 100个

    # 去重和合并
    candidates = deduplicate(
        cf_candidates + content_candidates + popularity_candidates
    )  # ~400个

    return candidates[:500]  # 返回Top-500候选
```

---

### 2️⃣ 排序层 (Ranking Layer) - 精细排序和多样性

**目标**: 从 500 个候选中排序出最优的 20 个推荐

**子过程:**

#### A. 多样性排序 (Diversity Ranking)
```
需求: 推荐结果覆盖 5+ 个品类

实现:
  1. 品类分类
     候选商品按品类分组
     {电子: [商品A, 商品B, ...],
      服装: [商品C, 商品D, ...],
      ...}

  2. 品类约束
     for each 品类 in 品类列表:
       if 当前品类计数 < 预期数量:
         从该品类选一个最高分的商品

  3. 冷门商品混入
     推荐前20个中，10%来自冷门商品
     (避免长尾流量浪费，增加发现)

伪代码:
  def diversify(candidates):
      result = []
      category_count = {}

      # 按分数排序
      candidates.sort(key=lambda x: x.score, reverse=True)

      for candidate in candidates:
          category = candidate.category

          # 品类约束
          if category_count.get(category, 0) < 3:  # 每品类最多3个
              result.append(candidate)
              category_count[category] += 1

      return result[:20]
```

#### B. CTR 预测排序 (最终排序)
```
需求: 按用户点击率排序，优先推荐最有可能点击的商品

实现 (LightGBM CTR 模型):

  1. 特征工程
     - 用户特征: 年龄, 性别, VIP等级, 历史购买量
     - 商品特征: 类别, 品牌, 价格, 评分, 销量
     - 交叉特征: 用户-品类偏好, 用户-品牌偏好
     - 上下文特征: 时间, 流量来源, 设备类型

  2. 模型训练 (离线)
     LightGBM(
         input_features = [用户特征, 商品特征, 交叉特征, 上下文特征],
         output = 点击概率,
         训练数据 = 过去30天的用户推荐点击日志
     )

  3. 在线预测
     for 每个候选商品:
         点击率 = LightGBM模型.predict(features)

     按点击率排序，返回Top-20

性能:
  - 离线训练: 1小时 (包括特征工程)
  - 在线预测: <5ms (20个商品)
  - 准确率: 75-80% AUC

伪代码:
  def ctr_ranking(candidates, user_features):
      predictions = []

      for candidate in candidates:
          features = extract_features(user_features, candidate)
          ctr = ctr_model.predict(features)
          predictions.append((candidate, ctr))

      # 按 CTR 排序
      predictions.sort(key=lambda x: x[1], reverse=True)

      return [item[0] for item in predictions[:20]]
```

---

## 核心算法实现

### 协同过滤实现 (Item-Based)

```python
import numpy as np
from sklearn.metrics.pairwise import cosine_similarity
from scipy.sparse import csr_matrix

class ItemBasedCF:
    def __init__(self, n_users, n_items):
        self.n_users = n_users
        self.n_items = n_items
        self.user_item_matrix = None
        self.item_similarity = None

    def build_user_item_matrix(self, interactions):
        """
        构建用户-商品交互矩阵
        interactions: [(user_id, item_id, rating), ...]
        """
        data = [rating for _, _, rating in interactions]
        row = [user_id for user_id, _, _ in interactions]
        col = [item_id for _, item_id, _ in interactions]

        # 构建稀疏矩阵 (节省内存)
        self.user_item_matrix = csr_matrix(
            (data, (row, col)),
            shape=(self.n_users, self.n_items)
        )

    def compute_item_similarity(self):
        """
        计算商品相似度矩阵
        相似度 = 同时被用户购买的次数 / min(购买用户数)
        """
        # 转置矩阵: 行=商品, 列=用户
        item_user_matrix = self.user_item_matrix.T.toarray()

        # 计算余弦相似度
        # cosine_similarity = A·B / (||A|| * ||B||)
        # 对于二值化矩阵 (0/1): 这就是 Jaccard 相似度
        self.item_similarity = cosine_similarity(item_user_matrix)

        # 归一化到 [0, 1]
        self.item_similarity = (self.item_similarity + 1) / 2

        return self.item_similarity

    def recommend(self, user_id, n_recommendations=20):
        """
        为用户推荐商品
        """
        # 获取用户购买过的商品
        user_interactions = self.user_item_matrix[user_id].toarray()[0]
        user_bought_items = np.where(user_interactions > 0)[0]

        # 计算推荐分数
        scores = np.zeros(self.n_items)

        for bought_item in user_bought_items:
            # 使用与用户购买商品相似的商品
            similar_items = self.item_similarity[bought_item]
            scores += similar_items * user_interactions[bought_item]

        # 排除已购买的商品
        scores[user_bought_items] = 0

        # 返回Top-N
        recommended_items = np.argsort(-scores)[:n_recommendations]

        return recommended_items.tolist()

# 使用示例
cf = ItemBasedCF(n_users=10_000_000, n_items=1_000_000)
cf.build_user_item_matrix(interactions)  # 加载用户交互数据
cf.compute_item_similarity()  # 离线计算相似度 (~30min)
recommendations = cf.recommend(user_id=12345)  # 在线推荐 (<50ms)
```

### 内容推荐实现

```python
from sklearn.preprocessing import StandardScaler
from sklearn.metrics.pairwise import cosine_similarity

class ContentBasedRecommender:
    def __init__(self):
        self.item_features = None  # 商品特征矩阵
        self.scaler = StandardScaler()

    def extract_item_features(self, items):
        """
        提取商品特征
        items: [
            {'id': 1, 'category': 'Electronics', 'price': 999, 'rating': 4.5, ...},
            ...
        ]
        """
        features = []

        for item in items:
            feature_vector = [
                # 数值特征
                item['price'],
                item['rating'],
                item['sales_volume'],
                item['review_count'],

                # 类别特征 (one-hot encoding)
                self._category_to_onehot(item['category']),
                self._brand_to_onehot(item['brand']),
            ]
            features.append(feature_vector)

        # 标准化
        self.item_features = self.scaler.fit_transform(features)

    def build_user_profile(self, user_history):
        """
        根据用户历史，构建用户偏好向量
        user_history: [item_id, item_id, ...]
        """
        user_history_features = self.item_features[user_history]

        # 用户偏好 = 用户看过/购买商品特征的平均值
        user_profile = np.mean(user_history_features, axis=0)

        return user_profile

    def recommend(self, user_profile, n_recommendations=20):
        """
        基于用户偏好，推荐相似商品
        """
        # 计算所有商品与用户偏好的相似度
        similarities = cosine_similarity(
            [user_profile],
            self.item_features
        )[0]

        # 返回Top-N
        recommended_items = np.argsort(-similarities)[:n_recommendations]

        return recommended_items.tolist(), similarities[recommended_items]

# 使用示例
recommender = ContentBasedRecommender()
recommender.extract_item_features(all_items)  # 离线计算 (~20min)

user_profile = recommender.build_user_profile(user_history)
recommendations, scores = recommender.recommend(user_profile)
```

### 混合融合实现

```python
class HybridRecommender:
    def __init__(self, cf_model, content_model, popularity_scores):
        self.cf_model = cf_model
        self.content_model = content_model
        self.popularity_scores = popularity_scores

    def fuse_recommendations(self, user_id, user_history, weights=None):
        """
        融合三个推荐通道
        weights: (cf_weight, content_weight, popularity_weight)
        """
        if weights is None:
            weights = (0.5, 0.3, 0.2)

        # 1. 协同过滤推荐
        cf_recs = self.cf_model.recommend(user_id, n=200)
        cf_scores = {item_id: score for item_id, score in zip(
            cf_recs,
            self.cf_model.get_scores(user_id, cf_recs)
        )}

        # 2. 内容推荐
        user_profile = self.content_model.build_user_profile(user_history)
        content_recs, content_scores = self.content_model.recommend(user_profile, n=200)
        content_scores_dict = {item_id: score for item_id, score in zip(
            content_recs,
            content_scores
        )}

        # 3. 热度排序
        popularity_scores_dict = {i: self.popularity_scores[i] for i in range(100)}

        # 融合所有推荐
        all_candidates = set(cf_recs) | set(content_recs) | set(list(popularity_scores_dict.keys()))

        fused_scores = {}
        for item_id in all_candidates:
            score = 0

            # 权重聚合
            if item_id in cf_scores:
                score += weights[0] * cf_scores[item_id]

            if item_id in content_scores_dict:
                score += weights[1] * content_scores_dict[item_id]

            if item_id in popularity_scores_dict:
                score += weights[2] * popularity_scores_dict[item_id]

            fused_scores[item_id] = score

        # 排序
        ranked = sorted(fused_scores.items(), key=lambda x: x[1], reverse=True)

        # 多样性排序
        diverse_recommendations = self.diversify(
            [item_id for item_id, _ in ranked],
            n=20
        )

        return diverse_recommendations

    def diversify(self, candidates, n=20):
        """
        多样性排序
        确保推荐结果覆盖多个品类
        """
        result = []
        category_count = {}

        for item_id in candidates:
            category = self.get_item_category(item_id)

            # 品类约束: 每个品类最多3个
            if category_count.get(category, 0) < 3:
                result.append(item_id)
                category_count[category] = category_count.get(category, 0) + 1

        return result[:n]

# 使用示例
hybrid = HybridRecommender(cf_model, content_model, popularity_scores)
recommendations = hybrid.fuse_recommendations(
    user_id=12345,
    user_history=user_purchase_history,
    weights=(0.5, 0.3, 0.2)
)
```

---

## 缓存和优化策略

### 1. 缓存架构

```
                    请求
                     │
                     ▼
        ┌────────────────────────┐
        │   在线推荐服务          │
        └──────┬─────────────────┘
               │
        ┌──────┴──────────────────────┐
        │      缓存查询 (前3层)        │
        ▼                             │
┌─────────────────────┐              │
│  L1: 用户实时缓存   │ 命中↓        │
│  (Redis - 1GB)      │    返回      │
│  Key: user:123      │              │
│  过期: 1小时        │              │
│  命中率: 50%        │              │
└──────┬──────────────┘              │
       │ Miss                        │
       ▼                             │
┌─────────────────────┐              │
│  L2: 协同过滤缓存   │ 命中↓        │
│  (Redis - 10GB)     │    返回      │
│  Key: cf_user:123   │              │
│  过期: 24小时       │              │
│  命中率: 40%        │              │
└──────┬──────────────┘              │
       │ Miss                        │
       ▼                             │
┌─────────────────────┐              │
│  L3: 商品相似度缓存 │ 命中↓        │
│  (Redis - 20GB)     │    返回      │
│  Key: sim_item:999  │              │
│  过期: 1周          │              │
│  命中率: 85%        │              │
└──────┬──────────────┘              │
       │ Miss (5%)                   │
       ▼                             │
   在线计算 → 更新缓存 ──────────────┘
```

### 2. Redis 存储结构

```python
# L1: 用户实时缓存 (热点用户)
# Key: hot_user:{user_id}
# Value: {
#   'cf_recommendations': [item_id, ...],
#   'content_recommendations': [item_id, ...],
#   'timestamp': 1234567890
# }
# TTL: 3600s (1小时)
# 存储用户: 前 5% (50 万用户) = 5MB × 50万 = ~25GB

# L2: 协同过滤预计算
# Key: cf:{user_id}
# Value: [item_id, ...] (Top-200)
# TTL: 86400s (24小时)
# 存储用户: 全量 1000万 = ~50GB

# L3: 商品相似度
# Key: sim:{item_id}
# Value: [(item_id, similarity), ...] (Top-500)
# TTL: 604800s (7天)
# 存储商品: 全量 100万 = ~20GB

# L4: 热度排序
# Key: popularity:{hour}
# Value: [(item_id, score), ...] (Top-100)
# TTL: 3600s (1小时)

# 总缓存成本: ~100GB
# 使用硬件: Redis Cluster (3个主 + 3个从) = 6台 (32GB内存)
```

### 3. 缓存预热策略

```python
class CacheWarmer:
    def __init__(self, redis_client, cf_model):
        self.redis = redis_client
        self.cf_model = cf_model

    def warm_cache(self):
        """每天凌晨2点运行"""

        # 1. 预热 L2: 协同过滤 (需要 ~30min)
        print("预热CF缓存...")
        for user_id in tqdm(range(10_000_000)):
            recommendations = self.cf_model.recommend(user_id)
            self.redis.set(
                f"cf:{user_id}",
                json.dumps(recommendations),
                ex=86400  # 24小时过期
            )

        # 2. 预热 L3: 商品相似度 (需要 ~20min)
        print("预热相似度缓存...")
        for item_id in tqdm(range(1_000_000)):
            similar_items = self.cf_model.get_similar_items(item_id)
            self.redis.set(
                f"sim:{item_id}",
                json.dumps(similar_items),
                ex=604800  # 7天过期
            )

        # 3. 预热 L4: 热度排序 (需要 ~5min)
        print("预热热度排序...")
        popularity = self.compute_popularity()
        self.redis.set(
            f"popularity:{current_hour()}",
            json.dumps(popularity),
            ex=3600  # 1小时过期
        )

        print("缓存预热完成!")
```

---

## 离线计算流程 (Batch Processing)

### 架构设计

```python
from pyspark.sql import SparkSession
from pyspark.ml.feature import VectorAssembler
from pyspark.ml.recommendation import ALS

class OfflineComputation:
    def __init__(self):
        self.spark = SparkSession.builder \
            .appName("RecommendationSystem") \
            .getOrCreate()

    def load_data(self):
        """
        从HDFS加载用户-商品交互数据
        """
        interactions = self.spark.read \
            .parquet("/data/user_item_interactions")

        return interactions

    def compute_collaborative_filtering(self, interactions):
        """
        使用 Spark ALS 算法计算协同过滤
        ALS: Alternating Least Squares
        """
        # 使用 ALS 模型
        als = ALS(
            rank=50,  # 隐向量维度
         
