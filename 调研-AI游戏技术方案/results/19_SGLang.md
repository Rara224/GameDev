# 19. SGLang — 高性能 LLM 推理/服务框架

## Core

- **what_it_is**: UC Berkeley 开发的高性能 LLM 推理/服务框架，包含前端编程语言（编排复杂 LLM 调用流程）和后端 Runtime（RadixAttention KV Cache 复用 + 结构化解码），是 PyTorch 生态官方成员。

- **how_it_works**:
  - **前端语言**：嵌入 Python 的 DSL，支持 `gen()` / `select()` / `fork()` 等原语，在一个程序中编排多轮对话、分支推理、并行生成
  - **RadixAttention**：用 Radix Tree 组织 KV Cache，自动检测和复用相同前缀的 KV Cache，消除重复计算（few-shot/system prompt 场景吞吐提升 6.4×，延迟降低 3.7×）
  - **结构化解码**：内置 XGrammar（默认）和 Outlines 两个后端，使用 compressed FSM 实现多 token 跳跃，constrained decoding 甚至比 unconstrained 更快（吞吐提升 2.5×）

- **maps_to_our_systems**:
  - **合成系统** ✅：用 `gen(json_schema=...)` 约束合成配方输出；`select()` 在有限候选中选择；RadixAttention 复用 150 道具知识的公共前缀
  - **任务系统** ✅：用前端语言编排"先分析玩家状态 → 再生成任务"的多步流程，`fork()` 并行生成多个候选任务
  - **基地情绪** ✅：编排多轮情绪推理，利用 KV Cache 复用降低高频调用延迟

- **deepseek_compatible**: ⚠️ **主要面向自部署场景**。SGLang 是推理服务框架，核心能力需自己部署模型。对远程 DeepSeek V4 Pro API，前端语言可作为编排工具使用 OpenAI-compatible 接口，但 RadixAttention 和 token-level constrained decoding 无法生效。社区已有 DeepSeek-V3.1 + SGLang structured output 兼容性问题反馈

## Practical

- **python_maturity**: ⭐⭐⭐⭐ 成熟。GitHub 21k+ stars，NeurIPS 2024 论文，PyTorch 官方生态成员。pip 安装。前端 DSL 学习曲线比 Outlines 陡峭
- **latency_impact**: 自部署场景性能极强（RadixAttention 吞吐 6.4×，compressed FSM 比 unconstrained 更快）。远程 API 场景无法享受这些优化
- **extensibility**: 前端语言灵活（fork/并行/约束/多模态）。2026 Q1 路线图含 PD 分离、Expert 并行
- **implementation_effort**: 中-高。自部署需 GPU 资源和运维能力。纯远程 API 模式下核心优势无法发挥

## Value

- **competition_edge**: ⭐⭐⭐⭐⭐ 技术含量最高。展示 RadixAttention + Compressed FSM 可大幅提升评审印象。但前提是自部署模型
- **failure_mode**: 自部署需多卡 GPU（成本高）；远程 API 模式核心优势全部失效；DeepSeek 兼容性有已知 bug → 退回 Outlines/Instructor
- **real_world_evidence**: xAI、UC Berkeley 生产使用，PyTorch 官方推荐，DeepSeek-V3 推理优化有专门的 SGLang 合作文章

## 结论

**纯 API 调用场景下不推荐**。竞赛展示可讲解 RadixAttention 原理作为技术深度加分项。如后期自建推理服务则是首选框架。
