# 7. Late Interaction / ColBERT v2

## Core

- **what_it_is**: ColBERT 是一种检索模型，通过"延迟交互"机制实现 token 级别细粒度语义匹配，同时保持毫秒级检索速度。在双编码器（快但粗糙）和交叉编码器（精但慢）之间取得平衡。

- **how_it_works**:
  ```
  离线：Document → BERT → 每个 token 一个向量 → 残差压缩存储
  在线：Query → BERT → 每个 token 一个向量
       → MaxSim：对 query 每个 token，找 document 最相似 token → 求和得分
  ```
  - Late Interaction：query 和 document 分别独立编码，仅最后相似度计算阶段交互
  - ColBERTv2：残差压缩（128维→~2bit），存储减少 6-10 倍
  - **Jina-ColBERT-v2**：多语言版本，支持 89 种语言含**中文**，8K 上下文

- **maps_to_our_systems**:
  - **合成系统** ✅：token 级匹配可精确匹配道具标签的每个维度。如"火属性+爆炸效果+稀有度S"的查询可在 token 级分别匹配
  - **任务系统** ⚠️：适用性有限，任务生成更依赖 LLM 推理
  - **基地情绪** ❌：不适用

- **deepseek_compatible**: ✅ 兼容。ColBERT 是检索层技术，与 LLM 不同层面，通过 RAG 管线串联

## Practical

- **python_maturity**: 成熟。RAGatouille（AnswerDotAI，一行代码创建索引+检索，已集成 LangChain）、Jina-ColBERT-v2（HuggingFace）、vLLM 原生支持
- **latency_impact**: **极低，核心优势**。GPU 10-50ms，CPU 数百ms。150道具规模 <10ms
- **extensibility**: 中等。索引需重建添加新文档（RAGatouille 有增量 API），token 级存储空间较大
- **implementation_effort**: 低（3-5天）。`pip install ragatouille` → 加载模型 → 索引 → 检索

## Value

- **competition_edge**: ⭐⭐ 中。作为检索底座改进，评委不容易直接感知。强调"token 级细粒度匹配"有一定加分
- **failure_mode**: 中文支持不如英文 → 用 Jina-ColBERT-v2；知识库太小优势不明显 → 用 BM25+简单 embedding
- **real_world_evidence**: MS MARCO/BEIR 基准顶级，LangChain 官方集成，Mixedbread 十亿级部署

## 备注

对于仅 150 条道具的小规模知识库，ColBERT 的优势可能不显著，BM25 + 简单 embedding 可能已足够。**优先级最低**。
