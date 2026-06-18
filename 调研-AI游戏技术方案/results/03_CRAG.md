# 3. Corrective RAG (CRAG)

## Core

- **what_it_is**: 在 RAG 管线中对检索结果进行自动评估-纠错-补充的框架（arXiv:2401.15884）。解决传统 RAG 盲信检索结果导致 LLM 幻觉的问题。在检索和生成之间插入 Retrieval Evaluator，对文档做"Correct/Ambiguous/Incorrect"三级评分。

- **how_it_works**:
  `Query → Retriever → Retrieval Evaluator → [分支]`：
  1. **Correct**：文档相关性高，送入 Knowledge Refiner 提取关键信息 → Generator 生成
  2. **Ambiguous**：同时走内部精炼 + 外部 Web Search 补充
  3. **Incorrect**：完全回退到 Web Search 获取补充知识
  Evaluator 可用 LLM-as-a-judge 做文档评分，LangGraph 实现将全流程建模为状态图。

- **maps_to_our_systems**:
  - **合成系统** ✅：检索配方时可能拉回相似但错误的配方。CRAG 验证配方是否与当前道具组合真正匹配，同时对照禁止清单做二次校验
  - **任务系统** ✅：检索到的任务模板不匹配时可回退到更通用的生成策略
  - **基地情绪** ❌：不适用

- **deepseek_compatible**: ✅ 完全兼容。Evaluator 只需 LLM 做文档相关性评分，LangGraph 实现中 LLM 可替换

## Practical

- **python_maturity**: 成熟。LangGraph 官方示例覆盖全流程，LanceDB 有简化版，DataCamp 有生产级教程
- **latency_impact**: +200~500ms（额外 LLM 评分调用）。触发 Web Search 回退时更高。可缓存高频查询优化
- **extensibility**: 高。Evaluator 可替换为规则引擎，回退策略可自定义，可与 Self-RAG 叠加
- **implementation_effort**: 1-2周。LangGraph 有现成状态图模板，核心在编写评分 prompt 和设计回退策略

## Value

- **competition_edge**: ⭐⭐⭐ 中高。展现"AI 自我校验"能力，但不如 Agentic RAG 抢眼
- **failure_mode**: Evaluator 误判 → 设宽松阈值；Web Search 不可用 → 查本地备份；LLM 调用失败 → 跳过评估退化为普通 RAG
- **real_world_evidence**: PopQA/Biography/PubHealth/ARC-Challenge 四数据集验证，显著优于标准 RAG 和 Self-RAG
