# 17. Outlines — 约束解码结构化生成

## Core

- **what_it_is**: Python 库，通过在 LLM 解码阶段施加 logits masking，保证输出严格符合 JSON Schema / Regex / CFG 等结构约束，实现"零幻觉格式"的结构化生成。

- **how_it_works**: 将目标约束（Pydantic model → JSON Schema → Regex → 有限状态机 FSM）预编译为 token-level 合法 token 掩码。每一步解码时只允许 FSM 当前状态的合法 token 被采样。核心引擎 `outlines-core` 用 Rust 实现，FSM 编译后开销接近零（微秒级）。

- **maps_to_our_systems**:
  - **合成系统** ✅：定义 Pydantic schema 描述合成配方，保证 LLM 输出严格合法 JSON，可硬编码禁止清单到 schema 的 `enum`/`not` 约束
  - **任务系统** ✅：用 JSON Schema 约束任务结构体，确保生成数据可直接被 Unity 解析
  - **基地情绪** ✅：用 Pydantic model 约束 5 个人格参数范围和类型

- **deepseek_compatible**: ⚠️ **有限制**。核心价值（FSM constrained decoding）需访问模型 logits，仅支持本地模型（Transformers/vLLM/llama.cpp/MLX）。远程 API 模式（`outlines.models.openai()`）不做 token-level 约束，仅利用 API 的 `json_mode`

## Practical

- **python_maturity**: ⭐⭐⭐⭐⭐ 非常成熟。GitHub 10k+ stars，vLLM 内置 Outlines 作为默认 structured decoding 后端，Andrew Ng DeepLearning.AI 有官方课程
- **latency_impact**: 本地模型模式下 FSM 编译后几乎零开销，甚至比无约束更快（论文实测快 50%）。远程 API 模式无额外开销
- **extensibility**: 支持 JSON Schema、Regex、EBNF CFG、Pydantic model、Python 类型标注，可自定义 grammar
- **implementation_effort**: 低。3-5 行代码即可从 Pydantic model 获得结构化输出。远程 API 模式退化为 `json_mode` + Pydantic 验证

## Value

- **competition_edge**: ⭐⭐⭐⭐ 学术背景强（NeurIPS 相关论文），展示 token-level constrained decoding 给评审留下技术深度印象。但纯用远程 API 优势不明显
- **failure_mode**: 远程 API 无法真正做 token-level 约束 → 降级为 prompt-based JSON + 后验证；极复杂 schema 编译 FSM 可能超时
- **real_world_evidence**: vLLM 内置默认后端，AWS 官方博客推荐，LM Studio 集成

## 结论

**远程 API 场景下推荐 Instructor 替代**。但竞赛展示可讲解 Outlines 的 constrained decoding 原理作为技术深度加分项。
