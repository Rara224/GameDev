# 5. KG-RAG (Knowledge Graph + RAG 混合)

## Core

- **what_it_is**: 将显式构建的知识图谱与 RAG 检索管道结合的方法论。与 GraphRAG 侧重"自动从文本构建图"不同，KG-RAG 强调手动/半手动构建领域知识图谱，用图遍历+向量检索混合方式提供精确的结构化上下文。将 LLM 幻觉率从 30% 降至 15%。

- **how_it_works**:
  1. **知识图谱构建**：将领域知识编码为 (实体, 关系, 实体) 三元组
  2. **混合检索**：Cypher 查询精确匹配 + SentenceTransformer 向量嵌入语义检索
  3. **Chain of Explorations (CoE)**：LLM 驱动的自适应图遍历，每步生成"探索计划"
  4. **数据流**：`查询 → CoE规划 → 向量检索+Cypher混合 → 子图提取 → 注入LLM → 生成`

- **maps_to_our_systems**:
  - **合成系统** ✅✅ **最佳匹配**：道具→标签节点+边，配方→路径，禁止清单→约束边。Cypher 精确回答"A+B能合成什么"，向量检索回答"类似火属性的替代材料"
  - **任务系统** ✅：玩家状态作为图节点，任务模板作为子图模式，图模式匹配触发
  - **基地情绪** ⚠️：人格参数间因果关系可建模为图（饥饿→焦虑→攻击性），但连续数值变化需数学公式

- **deepseek_compatible**: ✅ 完全支持。KG-RAG 是方法论非绑定框架，DeepSeek V4 Pro 128K 上下文适合注入图遍历结果

## Practical

- **python_maturity**: 组合技术栈。neo4j Python driver 稳定、langchain-neo4j 生态完善、networkx 轻量替代（150节点足够）、DeepLearning.AI 专门课程
- **latency_impact**: 图查询 <10ms，向量检索 <50ms，含 LLM ~1-3秒。**可预计算热门合成路径缓存**，纯图查询路径 <100ms
- **extensibility**: ⭐⭐⭐⭐⭐ **核心优势**。新增道具=添加节点+边（秒级热更新），新增配方=添加关系边（零停机），数据量 Neo4j 支持数十亿节点
- **implementation_effort**: 2-4天。Day1 设计 schema+导入数据，Day2 Cypher模板+LangChain，Day3-4 接入 DeepSeek+调优

## Value

- **competition_edge**: ⭐⭐⭐ 中高。KG+LLM 推理组合体现 AI 深度应用，道具关系图可视化评审体验极佳。**比赛适配度比 GraphRAG 更高**（数据天然结构化）
- **failure_mode**: Schema 设计不当 → fallback 全量暴力搜索；LLM 遍历错误 → 回退 Cypher 精确查询；禁止组合走硬编码校验不经过 LLM
- **real_world_evidence**: FI Consulting 用 Memgraph+DeepSeek 生产级系统，Cedars-Sinai ESCARGOT 94.2%，arXiv 2505.18607 提出游戏内配方推理的 Hierarchical KG（直接相关！）

## 与 GraphRAG 对比

| 维度 | GraphRAG | KG-RAG |
|------|---------|--------|
| 核心优势 | 自动从文本构建图 | 精确结构化图+混合检索 |
| 匹配度 | ⭐⭐⭐ 中 | ⭐⭐⭐⭐⭐ 高 |
| 增量更新 | ❌ 需重建 | ✅ 秒级热更新 |
| 实时延迟 | Global Search 数秒 | 图查询 <10ms |
| **推荐** | 🥈 备选/文档锦上添花 | 🥇 **首选** |
