# 2. Contextual RAG (Anthropic)

## Core

- **what_it_is**: Anthropic 提出的检索增强方法，通过在每个文本 chunk 前自动添加文档级上下文摘要（Contextual Embeddings + Contextual BM25），解决传统 RAG 中 chunk 脱离原文上下文导致检索失败的问题。可将检索失败率降低 49%（结合 reranking 降低 67%）。

- **how_it_works**:
  1. **预处理阶段**：文档切分为 chunk（~800 tokens），对每个 chunk 调用 LLM 生成 50-100 tokens 上下文说明，prepend 到 chunk 前
  2. **双索引**：对增强后的 chunk 同时建立语义向量索引 + BM25 词法索引
  3. **检索阶段**：语义检索 + BM25 检索 → rank fusion 去重 → reranker 精排 → top-K 送入生成模型
  4. **成本优化**：利用 prompt caching，上下文生成一次性成本约 $1.02/百万文档 tokens

- **maps_to_our_systems**:
  - **合成系统** ✅：150道具+80配方+20禁止清单可作为知识库，chunk 增强后能精确检索配方匹配
  - **任务系统** ✅：任务模板库作为知识源，玩家状态作为 query，检索匹配的情景任务
  - **基地情绪** ⚠️：有限适用。情绪系统偏实时计算，但人格描述/事件-情绪映射规则可用此方法管理

- **deepseek_compatible**: ✅ 完全兼容。核心是预处理技术，任何 LLM 可用于上下文生成和推理

## Practical

- **python_maturity**: ⭐⭐⭐⭐ 成熟。Anthropic 官方 Cookbook、LlamaIndex/LangChain 集成、Chroma/Pinecone/Qdrant 配合
- **latency_impact**: 离线预处理不影响运行时，reranking 增加约 50-200ms。整体运行时延迟增量极小
- **extensibility**: ⭐⭐⭐⭐⭐ 各层解耦（chunk策略/embedding模型/reranker），支持增量索引
- **implementation_effort**: 2-3天。核心逻辑清晰，150道具规模预处理成本 < $0.01

## Value

- **competition_edge**: ⭐⭐⭐⭐ 高。67%失败率降低的硬指标，但更偏"工程优化"而非"创新范式"
- **failure_mode**: 知识库太小时过度工程化 → 降级为标准 RAG 或直接塞入 prompt
- **real_world_evidence**: Anthropic 官方测试四类数据集均有提升，AWS Bedrock 已集成

## 备注

- DeepSeek V4 Flash 拥有 1M token 上下文 + $0.14/M 输入价格，对于小规模知识库可能直接塞入 prompt 比 RAG 更简单
