# 10. Convai

## Core

- **what_it_is**: 专注游戏AI角色的开发者平台，提供对话AI + 场景感知 + 动作执行 + 情绪系统 + 知识库的完整角色引擎。到2026年仍聚焦游戏NPC角色智能（未像Inworld转型）。

- **how_it_works**:
  - **角色构建**：通过Playground Web界面设定 Backstory（背景）+ Personality Traits（性格特质）+ Knowledge Bank（知识库）+ Guardrails（安全边界）
  - **State of Mind（情绪系统）**：交互过程中产生动态情绪状态，影响后续对话和行为。Mindview可视化工具展示注入的指令/知识和当前情绪
  - **Actions（行动系统）**：角色不仅说话，还能在游戏引擎中执行动作（拿物品、走路等），支持场景感知（Streaming Vision让角色"看到"环境）
  - 数据流：玩家输入 → Convai后端（LLM + 角色上下文 + 知识库 + 情绪）→ 对话 + 情绪更新 + 动作指令 → Unity SDK执行

- **maps_to_our_systems**:
  - **合成系统** ⚠️：Knowledge Bank可上传配方文档做RAG检索，但不是结构化推理引擎，150×5×80的复杂逻辑靠LLM可能不够精确
  - **任务系统** ✅：Actions + 场景感知 + 情绪驱动行为，可实现"基于玩家状态触发任务"
  - **基地情绪** ✅✅ **最佳匹配**：State of Mind天然支持动态情绪，Personality Traits映射到5个人格参数，情绪→行为→对话完整链路

- **deepseek_compatible**: ❌ 不直接兼容。自定义LLM需Enterprise级别（需联系销售），免费/标准版无法替换底层LLM

## Practical

- **python_maturity**: 中等。REST API可调用，有Character Crafting APIs，但无官方Python SDK。Unity插件最成熟（Asset Store）
- **latency_impact**: 中偏高。云端推理，WebRTC优化后仍100-500ms
- **extensibility**: 中高。Knowledge Bank/Actions可自定义，但底层LLM不可替换（非Enterprise），Guardrails可能限制创意输出
- **implementation_effort**: **三者中最低**。Unity插件直装，Playground可视化配置，REST API可从Python调用。⚠️ 免费版仅100次交互/月

## Value

- **competition_edge**: ⭐⭐ 中。GDC有关注度，但作为商用SaaS被视为"调用第三方"而非"自研AI能力"，评委更看重DeepSeek自研方案
- **failure_mode**: 服务宕机→所有AI角色失效；免费额度耗尽→停止响应；降级：预生成对话缓存+规则引擎兜底
- **real_world_evidence**: NVIDIA Kairos demo合作方、GDC 2024 Unity demo、Second Life、Stormgate合作

## 结论

**不推荐直接使用**（DeepSeek不兼容+竞赛评审偏好自研）。但**State of Mind情绪系统和Actions系统的架构设计最有参考价值**，可用DeepSeek自行复现其核心机制。
