# 33. Semantic Kernel / Microsoft Agent Framework

## Core

- **what_it_is**: 微软开源的模型无关 AI 编排 SDK，2026年4月已升级为 Microsoft Agent Framework 1.0（统一了 Semantic Kernel + AutoGen）。

- **how_it_works**: Kernel（内核）+ Plugin（插件）+ Planner（规划器）架构。Kernel 负责编排，Plugin 封装能力（原生函数/Prompt 函数），Planner 自动将用户意图拆解为 Plugin 调用序列。支持 MCP（Model Context Protocol）。Agent Framework 1.0 支持多 Agent 对话。

- **maps_to_our_systems**:
  - **合成系统** → Semantic Function Plugin（合成规则 prompt）+ Native Function Plugin（材料库查询）
  - **任务系统** → Planner 自动规划任务序列 / 自定义 Agent 编排
  - **基地情绪** → Memory Plugin 存储情绪状态 + Semantic Function 计算情绪变化

- **deepseek_compatible**: ✅ **官方支持**。微软官方博客专门发文《Using DeepSeek models in Semantic Kernel》，Python 和 .NET 均验证通过

## Practical

- **python_maturity**: ⭐⭐⭐ Python SDK v1.28+ GA 支持 MCP。但 **C#/.NET 是第一优先级**，Python 功能通常晚 1-2 个版本。GitHub 27K+ stars（主要由 .NET 社区贡献）
- **latency_impact**: 低。SDK 非常轻量，Plugin 调用接近直接 API 调用。Planner 引入额外一次 LLM 调用
- **extensibility**: ⭐⭐⭐⭐ Plugin 系统设计优雅，MCP 支持连接任何 MCP Server。但多 Agent 编排能力在追赶中（Agent Framework 1.0 刚 GA）
- **implementation_effort**: 中。纯 Python 路径需学习微软生态概念。**如果前端是 Unity 且需 C#-Python 双语言交互，SK 有独特优势**

## Value

- **competition_edge**: ⭐⭐⭐ 中等。微软品牌背书+企业级定位。Agent Framework 1.0 很新可展示前沿选型
- **failure_mode**: Planner 失败→回退手动编排；Plugin 独立隔离好；降级→直接调用 DeepSeek API 绕过 Kernel
- **real_world_evidence**: GitHub 有 Godot + SK 游戏 Agent 案例，Reddit 有 Unity + SK（C# 原生集成）实践，微软内部 Copilot 产品线使用

## Agent 框架对比总结

| 维度 | **LangGraph** | **CrewAI** | **Semantic Kernel** |
|------|:---:|:---:|:---:|
| 核心范式 | 状态机/有向图 | 角色扮演/Crew | Kernel+Plugin+Planner |
| Python 成熟度 | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐ |
| 学习曲线 | 陡峭(4-8周) | 平缓(几小时) | 中等(偏.NET) |
| 延迟开销 | 极低(<5ms/节点) | 中高(角色prompt+多轮) | 低(Plugin直调) |
| 状态管理 | ✅ 内置checkpoint | ❌ 弱 | ⚠️ Memory插件 |
| DeepSeek兼容 | ✅ | ✅ | ✅ 官方验证 |
| 实时游戏适配 | ⭐⭐⭐⭐ 可预测可控 | ⭐⭐⭐ 延迟不确定 | ⭐⭐⭐⭐ 轻量直调 |
| 生产案例 | Uber/LinkedIn/Replit | 教程多大厂案例少 | 微软内部+游戏社区 |
| 竞赛展示力 | 🏆 高 | ⭐⭐⭐ 中 | ⭐⭐⭐ 中 |

### 🏆 推荐：LangGraph

**状态机范式天然匹配游戏 AI**——合成/任务/情绪三个系统本质是状态转移，checkpoint=存档机制，延迟可控，大厂验证充分。

| 场景 | 推荐 |
|------|------|
| 默认选择 | **LangGraph** |
| 时间极紧(<1周出Demo) | CrewAI（最快原型） |
| Unity 端需 C# 直接调 AI | Semantic Kernel |
| 快速验证后重构 | CrewAI原型 → LangGraph生产 |
