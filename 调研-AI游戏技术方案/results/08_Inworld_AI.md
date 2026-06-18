# 8. Inworld AI

## Core

- **what_it_is**: 实时语音AI基础设施平台，提供TTS/STT/实时语音对话/LLM路由。2025年从"Character Engine"（NPC性格/记忆/情绪）**战略转型**为通用语音基础设施，核心产品是 TTS-2（Artificial Analysis排名第一）和 Agent Runtime SDK。

- **how_it_works**:
  - **旧架构（Character Engine，已淡化）**：LLM + 人格特质系统 + 情绪状态机 + 长期记忆 + 目标/动机系统
  - **新架构（2026）**：TTS引擎（Llama-based）+ STT + LLM Router（200+模型智能路由）+ Agent Runtime（Unity/Unreal SDK提供Graph-based交互模板）
  - 数据流：用户输入 → STT → LLM Router选模型 → LLM推理 → TTS生成语音 → SDK播放+唇同步

- **maps_to_our_systems**:
  - **合成系统** ❌：不适用。专注语音/对话，无物品逻辑
  - **任务系统** ⚠️：Agent Runtime的Graph系统可编排触发逻辑，但2026版已弱化游戏任务支持
  - **基地情绪** ⚠️：旧版有完整情绪系统，但已非主推产品。LLM Router可路由模型做情绪计算，但需自建状态机

- **deepseek_compatible**: ⚠️ 间接支持。LLM Router支持200+模型，理论可接入DeepSeek。但无法将DeepSeek作为Character Engine后端LLM（该架构已非主推）

## Practical

- **python_maturity**: 中等。PyPI有 `inworld-tts` 包（2026.5），但仅覆盖TTS/STT，Unity/Unreal SDK更成熟
- **latency_impact**: 低延迟优势。TTS-2首chunk < 130ms，流式输出，行业领先
- **extensibility**: 语音层高，游戏逻辑层低。LLM Router支持模型切换，但游戏特定逻辑需完全自建
- **implementation_effort**: 中高。TTS接入简单（5行代码），但三大系统仍需自建全部逻辑。Inworld只能提供"嘴"，不能提供"脑"

## Value

- **competition_edge**: ⭐ 低。现在是语音基础设施，评委关注AI驱动的游戏机制创新而非语音质量
- **failure_mode**: API失败 → 降级文字显示；定价风险（按量计费，高频调用成本不可控）
- **real_world_evidence**: NVIDIA合作展示NPC demo，TTS-2排名第一。**旧版NPC案例基于已非主推架构**

## 结论

**不推荐直接使用**。但LLM Router（200+模型智能路由）的设计模式可借鉴用于自研系统的模型切换策略。
