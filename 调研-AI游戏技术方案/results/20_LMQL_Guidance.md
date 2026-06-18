# 20. LMQL & Microsoft Guidance

## LMQL (ETH Zurich)

### Core

- **what_it_is**: LLM 查询语言，基于 Python 超集，用类 SQL 语法定义 prompt 模板 + 输出约束（类型、停止条件、正则），在解码阶段通过 eager partial evaluation 进行 token-level 约束。

- **how_it_works**:
  - 用 `where` 子句声明约束（如 `STOPS_AT(var, '\n')`、`len(var) < 100`、`var in ['A','B','C']`）
  - 约束在每个 token 生成时 eager 求值，转化为 token mask 过滤非法 token
  - 支持多变量 prompt 模板，一个查询中定义多个输入/输出变量
  - 0.7 版本新增 Chat API

- **maps_to_our_systems**:
  - **合成系统** ⚠️：可用约束限制输出变量类型和范围，但 JSON Schema 支持不如 Outlines 全面
  - **任务系统** ✅：多变量模板适合编排"玩家状态输入 → 多字段任务输出"
  - **基地情绪** ⚠️：可约束数值范围，但表达复杂数值约束不如 Pydantic 直观

- **deepseek_compatible**: ⚠️ 有限。支持 OpenAI API 后端理论可用，但 token-level eager constraint 需 logits 访问，远程 API 降级。**社区活跃度 2025 年明显下降**

### Practical

- **python_maturity**: ⭐⭐⭐ 中等。GitHub 4k+ stars，PyCon 2025 演讲，但社区规模远小于 Outlines。需学习 LMQL 特有语法（Python 超集）
- **latency_impact**: 本地模型 eager evaluation 可减少无效生成；远程 API 下无显著额外延迟也无加速
- **extensibility**: 约束类型丰富（类型/长度/停止条件/正则/选择），但生态集成不如 Outlines/Instructor
- **implementation_effort**: 中。需学习非标准 Python 语法，与现有 Python 生态（Pydantic/FastAPI）集成不如 Instructor 自然

---

## Microsoft Guidance

### Core

- **what_it_is**: 微软开发的 LLM 控制语言/库，用 Python 代码定义 prompt 模板 + 生成约束，支持 token healing、约束解码、分支控制，实现对 LLM 输出的精细编程控制。

- **how_it_works**:
  - **Token Healing**：独创技术，自动修复 prompt 和生成之间的 tokenization 边界偏差
  - **Interleaved Execution**：模板中静态文本和生成指令交错执行，模型"一边读模板一边生成"，无需多次 API 调用
  - 支持 `gen()` / `select()` / `regex()` 等控制原语，通过 logit bias 约束输出
  - 条件分支、循环、函数调用都可嵌入模板

- **maps_to_our_systems**:
  - **合成系统** ⚠️：可用模板+约束控制合成配方生成，但主要面向本地模型
  - **任务系统** ✅：交错执行模式适合"阅读玩家状态 → 分支推理 → 生成任务"的复杂流程
  - **基地情绪** ⚠️：`select()` 可在预定义情绪状态中选择，但数值参数控制不如 Pydantic

- **deepseek_compatible**: ❌ 不推荐。核心能力（token healing、interleaved execution、logit bias 约束）强依赖本地模型推理。社区反馈兼容性问题多（tokenizer 不匹配等），对 DeepSeek API 无官方支持

### Practical

- **python_maturity**: ⭐⭐⭐ 中等。微软官方项目 GitHub 19k+ stars（含早期热度），2025-2026 年更新频率放缓，被 Outlines/Instructor 分流
- **latency_impact**: 本地模型 interleaved execution 可显著减少调用次数；远程 API 无法使用 interleaved 模式
- **extensibility**: 控制原语丰富（gen/select/regex/if/for/function），但与现代 Python 生态集成不如 Instructor
- **implementation_effort**: 中-高。模板语法有学习曲线，远程 API 兼容性问题导致调试成本高

---

## 综合评估

| 维度 | LMQL | Guidance |
|------|------|---------|
| DeepSeek V4 Pro API | ⚠️ 理论可用 | ❌ 不推荐 |
| 纯远程 API 价值 | ⭐⭐ | ⭐ |
| 社区活跃度 (2025-2026) | 📉 下降 | 📉 下降 |
| 竞赛展示力 | ⭐⭐⭐ "SQL for LLM"有新颖性 | ⭐⭐⭐ 微软背书 |
| 生产就绪度 | ⭐⭐⭐ | ⭐⭐⭐ |

## 结论

**两者均不推荐用于本项目**。远程 API 场景下核心优势均无法发挥，社区活跃度下降存在长期维护风险。**Instructor + Pydantic 是纯远程 API 场景下的最优解**。竞赛展示中可提及对这些技术的调研和取舍理由，展示技术选型的系统性思考。
