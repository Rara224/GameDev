# 32. CrewAI

## Core

- **what_it_is**: 基于角色扮演（role-based）的多 Agent 编排框架，通过为每个 Agent 定义角色、目标和背景故事来组织协作。

- **how_it_works**: Crew（团队）= Agent（角色）+ Task（任务）+ Process（流程）。每个 Agent 有 role/goal/backstory，Task 定义具体事务，Process 决定执行顺序（sequential/hierarchical）。Agent 间通过任务输出传递信息，支持委托（delegation）和协商。

- **maps_to_our_systems**:
  - **合成系统** → "炼金师 Agent"（配方专家）+ 合成验证 Task
  - **任务系统** → "指挥官 Agent"（任务管理者），hierarchical process 分发子任务
  - **基地情绪** → "情绪管家 Agent"（心理学家）+ 情绪评估 Task

- **deepseek_compatible**: ✅ 兼容。支持任何 OpenAI 兼容 API，SambaNova 已验证 DeepSeek R1 + CrewAI 的 function calling

## Practical

- **python_maturity**: ⭐⭐⭐⭐ PyPI `crewai`，GitHub 25K+ stars，有 CLI 和可视化构建器。但生产级 API 稳定性稍弱（breaking changes 较多）
- **latency_impact**: 中等偏高。角色扮演需注入较长 system prompt，多 Agent 协作产生额外 LLM 调用。agent execution time 是社区反馈的瓶颈
- **extensibility**: ⭐⭐⭐⭐ 自定义工具/LLM/记忆/知识库，支持训练 Agent。但复杂条件分支和循环较难表达
- **implementation_effort**: **最低**。学习曲线最友好，从零到 working prototype 最快（几小时）。适合快速验证想法

## Value

- **competition_edge**: ⭐⭐⭐ 中等。代码简洁，角色扮演叙事性与游戏主题契合。但技术深度印象不如 LangGraph
- **failure_mode**: 单个 Agent 失败可能需重新执行整个 Crew（缺乏细粒度 checkpoint）；角色间对话可能产生幻觉循环
- **real_world_evidence**: WorkOS 游戏构建 Agent 教程，DeepLearning.AI/Codecademy 课程，大量原型项目但公开大规模生产案例较少
