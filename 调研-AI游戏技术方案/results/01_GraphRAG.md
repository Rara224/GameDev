# 1. GraphRAG (Microsoft)

## Core

- **what_it_is**: Microsoft Research 提出的图增强检索生成框架，通过从非结构化文本中提取实体和关系构建知识图谱，再利用 Leiden 算法做社区层次聚类生成摘要，解决传统 RAG 无法跨文档做全局性推理和总结的问题。

- **how_it_works**:
  1. **Indexing 阶段**：LLM 从文本中提取实体+关系 → 构建知识图谱 → Leiden 社区检测算法将实体聚类为层次化社区 → LLM 为每个社区生成摘要
  2. **Query 阶段**：
     - **Local Search**：从查询实体出发，遍历图邻居+关联社区摘要，适合具体问题
     - **Global Search**：遍历所有社区摘要做 map-reduce 聚合，适合全局主题类问题
  3. **数据流**：`原始文档 → LLM实体抽取 → 知识图谱 → 社区检测 → 社区摘要 → 查询时图遍历+摘要检索 → LLM生成回答`

- **maps_to_our_systems**:
  - **合成系统** ⚠️：150个道具的5维标签和80配方天然是实体-关系结构，可构建道具→属性、道具→配方→产出的知识图谱。**但数据已是结构化的**，GraphRAG 的核心价值（从非结构化文本提取知识）在此场景并非必须
  - **任务系统** ⚠️：可将任务模板、触发条件建模为图，但实时触发逻辑需低延迟，indexing 开销过重
  - **基地情绪** ❌：不适用。5个人格参数的连续值变化是数值计算问题

- **deepseek_compatible**: ✅ 通过 `litellm` 适配，DeepSeek 提供 OpenAI 兼容 API，已有中文社区实践验证

## Practical

- **python_maturity**: `pip install graphrag`，⭐ 33.5k stars，最新 v3.1.0（2025-05-28），文档完善
- **latency_impact**: Indexing 开销巨大（500页约45分钟）。Local Search 数百ms，Global Search 数秒。150道具的小规模数据 indexing 可接受
- **extensibility**: 新增道具需**重新 indexing**（增量更新能力有限）。修改标签体系需改 prompt template 后重建
- **implementation_effort**: 3-5天。需 Python 3.10+、LLM API、可选 Neo4j。学习曲线中等

## Value

- **competition_edge**: ⭐⭐⭐⭐ 高。Microsoft Research 2024 顶级成果，品牌效应强。但对已结构化数据核心优势未充分发挥
- **failure_mode**: 实体抽取错误 → fallback 到预定义配方表查询。可设计 GraphRAG+规则引擎双通道兜底
- **real_world_evidence**: Cedars-Sinai 医疗（94.2%准确率）、NASA、Microchip Technology。**无公开游戏领域直接案例**

## 备注

- **LightRAG** 是极具竞争力的轻量替代：1/100 indexing 成本，70-90% 质量
- ICLR 2026 论文指出 GraphRAG 在"很多真实任务上不如普通 RAG"
