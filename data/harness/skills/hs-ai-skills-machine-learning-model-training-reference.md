---
disable-model-invocation: true
name: hs-ai-skills-machine-learning-model-training-reference
description: "机器学习模型训练参考文档｜# 机器学习模型训练参考文档"
metadata:
  tags: "机器学习模型训练参考文档,ai-skills,machine-learning,model-training,reference,md"
  category: "ai-skills"
---

# 机器学习模型训练参考文档

## 机器学习概述

### 机器学习定义
机器学习是人工智能的一个分支，通过算法使计算机系统能够从数据中学习和改进，而无需明确编程。

### 机器学习类型
- **监督学习**: 从标记数据中学习映射函数
- **无监督学习**: 从未标记数据中发现模式
- **半监督学习**: 结合标记和未标记数据
- **强化学习**: 通过与环境交互学习最优策略
- **深度学习**: 使用神经网络进行复杂模式学习

### 机器学习工作流
1. **问题定义**: 明确业务目标和成功指标
2. **数据收集**: 获取相关数据
3. **数据预处理**: 清洗和准备数据
4. **特征工程**: 创建和选择特征
5. **模型选择**: 选择合适的算法
6. **模型训练**: 训练模型
7. **模型评估**: 评估模型性能
8. **模型部署**: 部署到生产环境
9. **监控维护**: 持续监控和更新

## 数据预处理

### 数据清洗

#### 缺失值处理
```python
import pandas as pd
import numpy as np
from sklearn.impute import SimpleImputer, KNNImputer
from sklearn.experimental import enable_iterative_imputer
from sklearn.impute import IterativeImputer

class MissingValueHandler:
    def __init__(self, df):
        self.df = df.copy()
    
    def analyze_missing_values(self):
        """分析缺失值"""
        missing_info = pd.DataFrame({
            'count': self.df.isnull().sum(),
            'percentage': (self.df.isnull().sum() / len(self.df)) * 100
        })
        return missing_info[missing_info['count'] > 0]
    
    def drop_missing(self, axis=0, threshold=0.5):
        """删除缺失值"""
        if axis == 0:  # 删除行
            min_count = int(threshold * len(self.df.columns))
            self.df = self.df.dropna(thresh=min_count)
        else:  # 删除列
            min_count = int(threshold * len(self.df))
            self.df = self.df.dropna(axis=1, thresh=min_count)
        
        return self.df
    
    def fill_missing_mean(self, columns=None):
        """均值填充"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        imputer = SimpleImputer(strategy='mean')
        self.df[columns] = imputer.fit_transform(self.df[columns])
        return self.df
    
    def fill_missing_median(self, columns=None):
        """中位数填充"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        imputer = SimpleImputer(strategy='median')
        self.df[columns] = imputer.fit_transform(self.df[columns])
        return self.df
    
    def fill_missing_mode(self, columns=None):
        """众数填充"""
        if columns is None:
            columns = self.df.select_dtypes(include=['object']).columns
        
        imputer = SimpleImputer(strategy='most_frequent')
        self.df[columns] = imputer.fit_transform(self.df[columns])
        return self.df
    
    def fill_missing_knn(self, columns=None, n_neighbors=5):
        """KNN填充"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        imputer = KNNImputer(n_neighbors=n_neighbors)
        self.df[columns] = imputer.fit_transform(self.df[columns])
        return self.df
    
    def fill_missing_iterative(self, columns=None):
        """迭代填充"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        imputer = IterativeImputer(random_state=42)
        self.df[columns] = imputer.fit_transform(self.df[columns])
        return self.df

# 使用示例
# 创建示例数据
data = {
    'age': [25, 30, np.nan, 35, 28, np.nan, 40],
    'salary': [50000, 60000, 55000, np.nan, 52000, 58000, np.nan],
    'gender': ['M', 'F', 'M', np.nan, 'F', 'M', 'F'],
    'experience': [2, 5, 3, 8, 4, 6, np.nan]
}

df = pd.DataFrame(data)

# 处理缺失值
handler = MissingValueHandler(df)

# 分析缺失值
missing_analysis = handler.analyze_missing_values()
print("缺失值分析:")
print(missing_analysis)

# 均值填充数值列
handler.fill_missing_mean(['age', 'salary'])

# 众数填充分类列
handler.fill_missing_mode(['gender'])

# KNN填充剩余数值列
handler.fill_missing_knn(['experience'])

print("处理后的数据:")
print(handler.df)
```

#### 异常值检测
```python
import pandas as pd
import numpy as np
from scipy import stats
from sklearn.ensemble import IsolationForest
from sklearn.svm import OneClassSVM
import matplotlib.pyplot as plt
import seaborn as sns

class OutlierDetector:
    def __init__(self, df):
        self.df = df.copy()
        self.outliers_info = {}
    
    def detect_outliers_iqr(self, columns=None, factor=1.5):
        """IQR方法检测异常值"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        outliers = {}
        
        for col in columns:
            Q1 = self.df[col].quantile(0.25)
            Q3 = self.df[col].quantile(0.75)
            IQR = Q3 - Q1
            
            lower_bound = Q1 - factor * IQR
            upper_bound = Q3 + factor * IQR
            
            outlier_mask = (self.df[col] < lower_bound) | (self.df[col] > upper_bound)
            outliers[col] = {
                'indices': self.df[outlier_mask].index.tolist(),
                'values': self.df.loc[outlier_mask, col].tolist(),
                'count': outlier_mask.sum(),
                'percentage': (outlier_mask.sum() / len(self.df)) * 100
            }
        
        self.outliers_info['IQR'] = outliers
        return outliers
    
    def detect_outliers_zscore(self, columns=None, threshold=3):
        """Z-score方法检测异常值"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        outliers = {}
        
        for col in columns:
            z_scores = np.abs(stats.zscore(self.df[col]))
            outlier_mask = z_scores > threshold
            
            outliers[col] = {
                'indices': self.df[outlier_mask].index.tolist(),
                'values': self.df.loc[outlier_mask, col].tolist(),
                'count': outlier_mask.sum(),
                'percentage': (outlier_mask.sum() / len(self.df)) * 100
            }
        
        self.outliers_info['ZScore'] = outliers
        return outliers
    
    def detect_outliers_isolation_forest(self, columns=None, contamination=0.1):
        """孤立森林检测异常值"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        iso_forest = IsolationForest(contamination=contamination, random_state=42)
        outlier_labels = iso_forest.fit_predict(self.df[columns])
        
        outlier_mask = outlier_labels == -1
        outliers = {
            'indices': self.df[outlier_mask].index.tolist(),
            'count': outlier_mask.sum(),
            'percentage': (outlier_mask.sum() / len(self.df)) * 100
        }
        
        self.outliers_info['IsolationForest'] = outliers
        return outliers
    
    def detect_outliers_one_class_svm(self, columns=None, nu=0.1):
        """单类SVM检测异常值"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        svm = OneClassSVM(nu=nu, kernel='rbf')
        outlier_labels = svm.fit_predict(self.df[columns])
        
        outlier_mask = outlier_labels == -1
        outliers = {
            'indices': self.df[outlier_mask].index.tolist(),
            'count': outlier_mask.sum(),
            'percentage': (outlier_mask.sum() / len(self.df)) * 100
        }
        
        self.outliers_info['OneClassSVM'] = outliers
        return outliers
    
    def remove_outliers(self, method='IQR', columns=None, **kwargs):
        """移除异常值"""
        if method == 'IQR':
            self.detect_outliers_iqr(columns, **kwargs)
            outlier_indices = set()
            for col, info in self.outliers_info['IQR'].items():
                outlier_indices.update(info['indices'])
        
        elif method == 'ZScore':
            self.detect_outliers_zscore(columns, **kwargs)
            outlier_indices = set()
            for col, info in self.outliers_info['ZScore'].items():
                outlier_indices.update(info['indices'])
        
        elif method == 'IsolationForest':
            self.detect_outliers_isolation_forest(columns, **kwargs)
            outlier_indices = set(self.outliers_info['IsolationForest']['indices'])
        
        elif method == 'OneClassSVM':
            self.detect_outliers_one_class_svm(columns, **kwargs)
            outlier_indices = set(self.outliers_info['OneClassSVM']['indices'])
        
        # 移除异常值
        self.df = self.df.drop(outlier_indices)
        print(f"移除了 {len(outlier_indices)} 个异常值")
        
        return self.df
    
    def visualize_outliers(self, column, method='IQR'):
        """可视化异常值"""
        plt.figure(figsize=(12, 4))
        
        # 箱线图
        plt.subplot(1, 2, 1)
        sns.boxplot(x=self.df[column])
        plt.title(f'Boxplot of {column}')
        
        # 直方图
        plt.subplot(1, 2, 2)
        sns.histplot(self.df[column], kde=True)
        plt.title(f'Distribution of {column}')
        
        plt.tight_layout()
        plt.show()
    
    def get_outlier_summary(self):
        """获取异常值摘要"""
        summary = {}
        for method, outliers in self.outliers_info.items():
            if method in ['IQR', 'ZScore']:
                summary[method] = {
                    'total_outliers': sum(info['count'] for info in outliers.values()),
                    'columns_affected': list(outliers.keys()),
                    'details': outliers
                }
            else:
                summary[method] = outliers
        
        return summary

# 使用示例
# 创建包含异常值的数据
np.random.seed(42)
data = {
    'feature1': np.concatenate([np.random.normal(0, 1, 100), np.array([10, -10, 15, -15])]),
    'feature2': np.concatenate([np.random.normal(5, 2, 100), np.array([30, -20, 35, -25])]),
    'feature3': np.random.normal(10, 3, 104)
}

df = pd.DataFrame(data)

# 检测异常值
detector = OutlierDetector(df)

# IQR方法
iqr_outliers = detector.detect_outliers_iqr()
print("IQR异常值检测结果:")
for col, info in iqr_outliers.items():
    print(f"{col}: {info['count']} 个异常值 ({info['percentage']:.2f}%)")

# Z-score方法
zscore_outliers = detector.detect_outliers_zscore()
print("\nZ-score异常值检测结果:")
for col, info in zscore_outliers.items():
    print(f"{col}: {info['count']} 个异常值 ({info['percentage']:.2f}%)")

# 孤立森林
iso_outliers = detector.detect_outliers_isolation_forest()
print(f"\n孤立森林异常值检测结果: {iso_outliers['count']} 个异常值")

# 可视化异常值
detector.visualize_outliers('feature1', 'IQR')

# 移除异常值
df_clean = detector.remove_outliers('IQR')
print(f"\n原始数据形状: {df.shape}")
print(f"清理后数据形状: {df_clean.shape}")
```

### 特征工程

#### 特征选择
```python
import pandas as pd
import numpy as np
from sklearn.feature_selection import (
    SelectKBest, SelectPercentile, RFE, RFECV,
    f_classif, f_regression, chi2, mutual_info_classif, mutual_info_regression
)
from sklearn.ensemble import RandomForestClassifier, RandomForestRegressor
from sklearn.linear_model import LogisticRegression, LinearRegression
from sklearn.model_selection import cross_val_score
import matplotlib.pyplot as plt

class FeatureSelector:
    def __init__(self, X, y, task_type='classification'):
        self.X = X
        self.y = y
        self.task_type = task_type
        self.selected_features = {}
        self.feature_scores = {}
    
    def select_univariate(self, method='k_best', k=10, percentile=50):
        """单变量特征选择"""
        if self.task_type == 'classification':
            score_func = f_classif
        else:
            score_func = f_regression
        
        if method == 'k_best':
            selector = SelectKBest(score_func=score_func, k=k)
        elif method == 'percentile':
            selector = SelectPercentile(score_func=score_func, percentile=percentile)
        
        X_selected = selector.fit_transform(self.X, self.y)
        selected_mask = selector.get_support()
        
        selected_features = self.X.columns[selected_mask].tolist()
        feature_scores = dict(zip(self.X.columns, selector.scores_))
        
        self.selected_features['univariate'] = selected_features
        self.feature_scores['univariate'] = feature_scores
        
        return selected_features, feature_scores
    
    def select_rfe(self, estimator=None, n_features_to_select=10, step=1):
        """递归特征消除"""
        if estimator is None:
            if self.task_type == 'classification':
                estimator = RandomForestClassifier(n_estimators=100, random_state=42)
            else:
                estimator = RandomForestRegressor(n_estimators=100, random_state=42)
        
        selector = RFE(estimator=estimator, n_features_to_select=n_features_to_select, step=step)
        X_selected = selector.fit_transform(self.X, self.y)
        
        selected_mask = selector.get_support()
        selected_features = self.X.columns[selected_mask].tolist()
        feature_ranking = dict(zip(self.X.columns, selector.ranking_))
        
        self.selected_features['RFE'] = selected_features
        self.feature_scores['RFE'] = feature_ranking
        
        return selected_features, feature_ranking
    
    def select_rfecv(self, estimator=None, cv=5, scoring='accuracy'):
        """交叉验证递归特征消除"""
        if estimator is None:
            if self.task_type == 'classification':
                estimator = RandomForestClassifier(n_estimators=100, random_state=42)
            else:
                estimator = RandomForestRegressor(n_estimators=100, random_state=42)
        
        selector = RFECV(estimator=estimator, cv=cv, scoring=scoring)
        X_selected = selector.fit_transform(self.X, self.y)
        
        selected_mask = selector.get_support()
        selected_features = self.X.columns[selected_mask].tolist()
        feature_ranking = dict(zip(self.X.columns, selector.ranking_))
        
        self.selected_features['RFECV'] = selected_features
        self.feature_scores['RFECV'] = feature_ranking
        
        return selected_features, feature_ranking
    
    def select_mutual_info(self, k=10):
        """互信息特征选择"""
        if self.task_type == 'classification':
            score_func = mutual_info_classif
        else:
            score_func = mutual_info_regression
        
        selector = SelectKBest(score_func=score_func, k=k)
        X_selected = selector.fit_transform(self.X, self.y)
        
        selected_mask = selector.get_support()
        selected_features = self.X.columns[selected_mask].tolist()
        feature_scores = dict(zip(self.X.columns, selector.scores_))
        
        self.selected_features['mutual_info'] = selected_features
        self.feature_scores['mutual_info'] = feature_scores
        
        return selected_features, feature_scores
    
    def select_correlation(self, threshold=0.8):
        """相关性特征选择"""
        # 计算特征相关性矩阵
        corr_matrix = self.X.corr().abs()
        
        # 找到高相关性的特征对
        upper_triangle = corr_matrix.where(
            np.triu(np.ones(corr_matrix.shape), k=1).astype(bool)
        )
        
        # 找到相关性高于阈值的特征
        high_corr_features = [
            column for column in upper_triangle.columns 
            if any(upper_triangle[column] > threshold)
        ]
        
        # 移除高相关性的特征
        selected_features = [
            feature for feature in self.X.columns 
            if feature not in high_corr_features
        ]
        
        self.selected_features['correlation'] = selected_features
        
        return selected_features
    
    def evaluate_feature_importance(self, estimator=None):
        """评估特征重要性"""
        if estimator is None:
            if self.task_type == 'classification':
                estimator = RandomForestClassifier(n_estimators=100, random_state=42)
            else:
                estimator = RandomForestRegressor(n_estimators=100, random_state=42)
        
        estimator.fit(self.X, self.y)
        
        if hasattr(estimator, 'feature_importances_'):
            feature_importance = dict(zip(self.X.columns, estimator.feature_importances_))
        elif hasattr(estimator, 'coef_'):
            feature_importance = dict(zip(self.X.columns, np.abs(estimator.coef_).flatten()))
        else:
            feature_importance = {}
        
        self.feature_scores['importance'] = feature_importance
        
        return feature_importance
    
    def plot_feature_scores(self, method='univariate', top_k=20):
        """绘制特征分数"""
        if method not in self.feature_scores:
            print(f"方法 {method} 尚未执行")
            return
        
        scores = self.feature_scores[method]
        
        # 排序并选择前k个特征
        sorted_scores = sorted(scores.items(), key=lambda x: x[1], reverse=True)[:top_k]
        features, values = zip(*sorted_scores)
        
        plt.figure(figsize=(12, 6))
        plt.barh(range(len(features)), values)
        plt.yticks(range(len(features)), features)
        plt.xlabel('Score')
        plt.title(f'Top {top_k} Features by {method}')
        plt.gca().invert_yaxis()
        plt.tight_layout()
        plt.show()
    
    def get_consensus_features(self, methods=None, min_votes=2):
        """获取共识特征"""
        if methods is None:
            methods = list(self.selected_features.keys())
        
        feature_votes = {}
        
        for method in methods:
            if method in self.selected_features:
                for feature in self.selected_features[method]:
                    feature_votes[feature] = feature_votes.get(feature, 0) + 1
        
        consensus_features = [
            feature for feature, votes in feature_votes.items() 
            if votes >= min_votes
        ]
        
        return consensus_features, feature_votes

# 使用示例
from sklearn.datasets import make_classification, make_regression

# 分类任务示例
X_clf, y_clf = make_classification(
    n_samples=1000, n_features=50, n_informative=20, 
    n_redundant=10, n_repeated=5, random_state=42
)

X_clf_df = pd.DataFrame(X_clf, columns=[f'feature_{i}' for i in range(50)])

# 特征选择
selector = FeatureSelector(X_clf_df, y_clf, task_type='classification')

# 单变量特征选择
univariate_features, univariate_scores = selector.select_univariate(k=20)
print(f"单变量选择的特征: {len(univariate_features)}")

# 递归特征消除
rfe_features, rfe_scores = selector.select_rfe(n_features_to_select=15)
print(f"RFE选择的特征: {len(rfe_features)}")

# 互信息特征选择
mi_features, mi_scores = selector.select_mutual_info(k=20)
print(f"互信息选择的特征: {len(mi_features)}")

# 特征重要性
importance_scores = selector.evaluate_feature_importance()

# 绘制特征分数
selector.plot_feature_scores('univariate', top_k=15)

# 获取共识特征
consensus_features, votes = selector.get_consensus_features(min_votes=2)
print(f"共识特征: {len(consensus_features)}")
```

#### 特征变换
```python
import pandas as pd
import numpy as np
from sklearn.preprocessing import (
    StandardScaler, MinMaxScaler, RobustScaler, MaxAbsScaler,
    PowerTransformer, QuantileTransformer, Normalizer
)
from sklearn.decomposition import PCA, FastICA, TruncatedSVD
from sklearn.manifold import TSNE
import matplotlib.pyplot as plt
import seaborn as sns

class FeatureTransformer:
    def __init__(self, df):
        self.df = df.copy()
        self.transformed_data = {}
        self.scalers = {}
    
    def scale_standard(self, columns=None):
        """标准化变换"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        scaler = StandardScaler()
        self.df[columns] = scaler.fit_transform(self.df[columns])
        self.scalers['standard'] = scaler
        
        self.transformed_data['standard'] = self.df[columns].copy()
        return self.df
    
    def scale_minmax(self, columns=None, feature_range=(0, 1)):
        """最小-最大归一化"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        scaler = MinMaxScaler(feature_range=feature_range)
        self.df[columns] = scaler.fit_transform(self.df[columns])
        self.scalers['minmax'] = scaler
        
        self.transformed_data['minmax'] = self.df[columns].copy()
        return self.df
    
    def scale_robust(self, columns=None):
        """鲁棒缩放"""
        if columns is None:
            columns = self.df.select_dtypes(include=[np.number]).columns
        
        scaler = RobustScaler()
        self.df[columns] = sc
