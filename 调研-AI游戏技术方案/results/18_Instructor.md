# 18. Instructor — Pydantic 结构化 LLM 输出

## Core

- **what_it_is**: Python 最流行的 LLM 结构化输出库（月下载 600万+，GitHub 11k+ stars），基于 Pydantic 模型定义 schema，自动验证+重试，从任意 LLM 获取类型安全的 JSON 输出。

- **how_it_works**:
  1. 定义 Pydantic 模型（期望的输出 schema）
  2. `instructor.from_openai(client)` 一行代码增强 OpenAI 客户端
  3. `client.chat.completions.create(response_model=MyModel, ...)` 调用
  4. 自动验证+重试：LLM 输出不符合 schema 时，自动将验证错误反馈给 LLM 并重试（可配置 `max_retries`）

- **maps_to_our_systems**:
  - **合成系统** ✅✅：直接定义 `SynthesisResult(item_name: str, tags: list[Tag], is_forbidden: bool)` 模型，validator 内嵌禁止清单校验，验证失败自动重试
  - **任务系统** ✅✅：定义 `Quest(title, description, difficulty: Literal[1-5], rewards, trigger_condition)` 模型，嵌套模型支持复杂任务结构
  - **基地情绪** ✅✅：定义 `EmotionState(curiosity: float, anger: float, joy: float, fear: float, trust: float)` 模型，用 `Field(ge=0, le=1)` 约束参数范围

- **deepseek_compatible**: ✅ **官方支持**。Instructor 官方文档有 DeepSeek 集成专页，支持 15+ 提供商，通过 OpenAI 兼容接口零额外配置

## Practical

- **python_maturity**: ⭐⭐⭐⭐⭐ 极高。月下载 600万+，支持 6 种语言，Pydantic V2 原生支持，文档极其完善
- **latency_impact**: 正常情况几乎零开销（Pydantic 反序列化 μs 级）。重试场景额外 1 次 LLM 调用。**对游戏实时性极友好**
- **extensibility**: ⭐⭐⭐⭐ 强。Pydantic validator 可定义任意业务校验逻辑，支持 streaming partial 输出（`Partial[Model]`），嵌套模型、Union、Optional
- **implementation_effort**: ⭐⭐⭐⭐⭐ **极低**。已会 Pydantic 的开发者 30 分钟上手，`pip install instructor` → 3 行代码即可工作。三个系统基础 schema 定义半天内可完成

## Value

- **competition_edge**: ⭐⭐⭐ 中等。工具本身不算新颖（本质是 Pydantic+重试机制），但**保障了输出可靠性**，是底层基础设施
- **failure_mode**: LLM 持续输出非法 JSON → 超过 max_retries 抛异常 → catch 后回退预设默认值/简化 schema 重试/返回 raw text
- **real_world_evidence**: 被 OpenAI/Anthropic/Google 官方文档引用，Writer AI Studio 集成，月下载 600万+

## 🎯 推荐

**三大系统的结构化输出首选方案**。半天见效，DeepSeek 官方支持，零学习曲线。作为底层保障层与 DSPy 互补使用。
