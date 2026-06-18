# 31. LangGraph

## Core

- **what_it_is**: LangChain 团队开发的有状态图（state-machine）编排框架，将 AI Agent 工作流建模为节点（函数）+ 边（转移条件）的显式状态机。

- **how_it_works**: 核心是有向图，每个节点是 Python 函数（LLM 调用/工具调用/逻辑判断），边定义状态转移。内置 checkpoint 支持状态持久化、回放、中断恢复。支持循环、条件分支、fan-out/fan-in 并行。状态在每个节点执行后被更新，形成完整执行轨迹。

- **maps_to_our_systems**:
  - **合成系统** → 子图（subgraph）：材料检索节点→配方匹配节点→合成执行节点，带循环重试
  - **任务系统** → 主编排图路由层，根据状态分发请求到各子图
  - **基地情绪** → 独立子图：事件流→情绪计算节点→决策输出节点，checkpoint 天然适合情绪记忆

- **deepseek_compatible**: ✅ 完全兼容。通过 LangChain 的 ChatOpenAI connector 直接接入，只需改 base_url 和 api_key。社区已有 DeepSeek-V2 + LangGraph 验证

## Practical

- **python_maturity**: ⭐⭐⭐⭐⭐ 原生 Python 优先，PyPI `langgraph`，2026年 GA，文档完善，LangChain Academy 课程
- **latency_impact**: 框架自身开销极低（<5ms/节点）。延迟主要来自 LLM 调用本身。显式节点结构使 token 消耗可预测，支持流式输出
- **extensibility**: ⭐⭐⭐⭐⭐ 自定义节点、子图嵌套、动态路由、Human-in-the-loop 中断。LangGraph Platform 提供部署/监控/回放
- **implementation_effort**: 中高。学习曲线陡峭（图/状态机范式需时间内化），简单任务可能需要较多代码。从初始到生产就绪通常 4-8 周。但一旦掌握，复杂工作流可控性极强

## Value

- **competition_edge**: 🏆 高。状态机可视化+checkpoint 回放 = 评委可看到完整 AI 决策轨迹。Uber/LinkedIn/Replit 大厂背书
- **failure_mode**: 节点失败→checkpoint 精确回退；单个子图失败不影响其他子图（隔离性好）；降级→移除 LLM 节点用规则引擎替代
- **real_world_evidence**: Uber（代码迁移 Agent，节省 21,000+ 工程小时）、LinkedIn（招聘助手）、Replit/Elastic/Klarna 均有生产部署

## 推荐落地架构

```
主图: GameOrchestrator (路由层)
├── SubGraph: SynthesisAgent (合成系统)
│   ├── Node: CheckMaterials
│   ├── Node: MatchRecipe (DeepSeek调用)
│   └── Node: ExecuteSynthesis
├── SubGraph: TaskAgent (任务系统)
│   ├── Node: ParseQuest
│   ├── Node: PlanSteps (DeepSeek调用)
│   └── Node: AssignAction
└── SubGraph: EmotionAgent (基地情绪系统)
    ├── Node: CollectEvents
    ├── Node: ComputeMood (DeepSeek调用)
    └── Node: TriggerResponse
```
