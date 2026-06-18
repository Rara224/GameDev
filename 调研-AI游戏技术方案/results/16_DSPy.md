# 16. DSPy (Stanford NLP)

## Core

- **what_it_is**: Stanford NLP 开发的声明式 AI 编程框架，核心理念是"编程而非提示"（Program, don't prompt）——用 Python 代码定义模块化 AI 管道，由编译器/优化器自动生成和调优 prompt。

- **how_it_works**:
  1. **Signature（签名）**: 用类型声明定义输入→输出的语义（如 `question -> answer`），替代手写 prompt 模板
  2. **Module（模块）**: 可组合的处理单元（`dspy.Predict`、`dspy.ChainOfThought`、`dspy.ReAct` 等），类似 PyTorch 的 `nn.Module`
  3. **Optimizer（优化器）**: 如 MIPROv2、BootstrapFewShot，基于训练数据自动搜索最优 prompt + few-shot 示例组合
  4. **Adapter（适配器）**: 如 `dspy.JSONAdapter`，将 LM 输出自动解析为结构化 Python 对象
  5. **数据流**: `定义 Signature → 组合 Module → 提供训练样本 → Optimizer 编译 → 生成最优 prompt pipeline`

- **maps_to_our_systems**:
  - **合成系统** ✅：可定义 `ItemA, ItemB -> SynthesizedItem(name, tags[5], valid)` 的 Signature，用 Assertion 约束禁止清单，Optimizer 自动调优合成准确率
  - **任务系统** ✅：用 `dspy.ChainOfThought` 构建 `PlayerState -> QuestDescription, Difficulty, Reward` 的推理链，Optimizer 基于玩家反馈数据持续优化
  - **基地情绪** ⚠️：可定义情绪参数变化的 Signature，但5参数实时动态变化场景偏轻量，Optimizer 开销可能过重

- **deepseek_compatible**: ⚠️ 部分支持。通过 OpenAI 兼容接口（`dspy.LM("openai/deepseek-chat", api_base=...)`）可接入。但 GitHub issue #7489 显示 DeepSeek R1 的 adapter 解析尚有兼容问题，V4 Pro 标准 chat 模式预计可用需实测

## Practical

- **python_maturity**: ⭐⭐⭐⭐ 成熟。当前版本 2.5+，路线图规划 3.0。GitHub 21k+ stars，PyPI 稳定发布，文档完善（dspy.ai）
- **latency_impact**: 推理时几乎无额外开销（最终执行的就是优化后的 prompt → LLM 调用）。MIPROv2 优化是离线过程，不影响运行时
- **extensibility**: ⭐⭐⭐⭐⭐ 极强。模块可自由组合嵌套，支持 multi-LM 管道，可接入 Langfuse/Weave 可观测性工具
- **implementation_effort**: 中等偏高。学习曲线陡峭（Signature/Module/Optimizer 三层抽象），需准备训练数据和 metric 函数。首次配置 + 优化调试约 1-2 周

## Value

- **competition_edge**: ⭐⭐⭐⭐⭐ 极高。Stanford 学术背景 + "自动 prompt 优化"概念新颖，可展示"优化前 vs 优化后"效果对比
- **failure_mode**: 优化器不收敛 → 回退到手写 prompt + `dspy.Predict` 直接调用；DeepSeek 兼容问题 → 换用 Instructor
- **real_world_evidence**: Time AI 删掉 5000 行 LangChain 代码替换为 DSPy（代码量减少 60%+）；ZenML 案例生成邮件 80% 达人工水平

## 与 Instructor 的关系

**两者互补而非竞争**：
- Instructor 作为底层"结构化输出保障层"（半天见效）
- DSPy 作为上层"管道编排+优化层"（第二阶段优化手段）
- 推荐架构：`DSPy (编排+优化) → Instructor (输出校验+重试) → DeepSeek V4 Pro API`
