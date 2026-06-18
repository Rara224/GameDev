# 4. Agentic RAG

## Core

- **what_it_is**: 将自主 Agent（具备推理、规划、工具调用能力）引入 RAG 管线的架构范式。解决传统 RAG "检索→生成"线性管道无法处理多步推理、多源检索、动态决策的问题。Agent 自主决定是否检索、从哪里检索、是否需要多轮检索。

- **how_it_works**:
  ```
  User Query → Agent (LLM + ReAct/Plan-and-Execute)
    ├── 决策：是否需要检索？
    ├── Tool 1: Vector DB Retriever（语义检索）
    ├── Tool 2: SQL Query / Graph Query（结构化查询）
    ├── Tool 3: Web Search（外部搜索）
    ├── Tool 4: Calculator / Code Executor
    └── 自我评估 → 需要更多信息？→ 再次检索
         └── 最终生成答案
  ```
  关键特性：Query Routing、Multi-step Retrieval、Tool Orchestration、Memory

- **maps_to_our_systems**:
  - **合成系统** ✅✅：Agent 收到合成请求时：①查配方库 ②验证禁止清单 ③检查标签兼容性 ④无精确配方则推理可能组合。多工具编排天然适合多步验证流程
  - **任务系统** ✅✅：①读取玩家状态 ②查询任务模板库 ③动态调整参数 ④生成个性化描述。**核心优势场景**
  - **基地情绪** ✅：根据玩家行为事件流，调用情绪计算工具，更新人格参数，生成对话

- **deepseek_compatible**: ✅ 完全兼容，已有 LangGraph + DeepSeek-R1 完整社区验证（含 function calling）

## Practical

- **python_maturity**: 非常成熟。LangGraph（事实标准）+ LlamaIndex（AgentRunner），均有 DeepSeek 对接示例
- **latency_impact**: +500ms~2s（多步推理 2-4 次 LLM 调用）。优化：缓存高频查询、限制最大步数、streaming
- **extensibility**: 极高。新增工具只需注册函数，状态图可任意扩展，支持 multi-agent 协作
- **implementation_effort**: 2-3周。需设计工具集、编写 system prompt、实现 LangGraph 状态图、对接 Unity

## Value

- **competition_edge**: ⭐⭐⭐⭐⭐ 非常高。"AI Agent 驱动的游戏系统"是 2025-2026 竞赛热点，展示自主推理+多工具协作+动态决策
- **failure_mode**: 推理循环 → 最大步数限制+timeout；Tool calling 解析错误 → JSON mode+重试；延迟超阈值 → 实时场景退化为直接检索
- **real_world_evidence**: LangChain 官方定义为 RAG 未来方向，DeepLearning.AI 专门课程，2026 企业级指南已出
