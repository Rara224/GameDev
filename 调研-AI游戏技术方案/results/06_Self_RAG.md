# 6. Self-RAG

## Core

- **what_it_is**: 华盛顿大学+IBM 提出的框架，训练 LLM 通过反射 tokens（Retrieve/IsRel/IsSup/IsUse）自主判断何时需要检索、检索内容是否相关、生成结果是否有证据支撑。实现按需检索和自我批判。

- **how_it_works**:
  1. **反射 token 机制**（核心创新）：
     - `[Retrieve]`：判断是否需要检索（yes/no/continue）
     - `[IsRel]`：评估检索段落是否相关
     - `[IsSup]`：判断生成内容是否被证据支撑（fully/partially/no）
     - `[IsUse]`：评估输出整体质量（1-5分）
  2. **训练方式**：critic model 标注反射 token → generator model 同时预测文本和反射 token
  3. **推理流程**：生成→自判是否需检索→检索→评估相关性→生成→自评支撑度→选最优输出

- **maps_to_our_systems**:
  - **合成系统** ⚠️：合成配方通常都需要检索（确定性查表），"按需检索"优势不大
  - **任务系统** ✅：生成任务叙事时自主判断是否需检索玩家历史/世界观设定
  - **基地情绪** ✅：情绪变化过程中自我评估"是否符合人格设定"，不相关时主动查阅人格规则

- **deepseek_compatible**: ⚠️ **部分兼容**。原版需微调模型嵌入反射 tokens（DeepSeek API 无法微调）。**变通方案**：LangGraph 实现 prompt-based Self-RAG（用 prompt 模拟反射判断），已有成熟实现

## Practical

- **python_maturity**: ⭐⭐⭐ 中等。原论文代码 `akariasai/self-rag`（基于 vLLM+Llama2），LangGraph 实现可用但需自行组装
- **latency_impact**: ⚠️ **显著增加**。每次生成可能 2-4 次 LLM 调用，最坏情况 4-5 轮交互。对实时游戏场景延迟 **2-5x 标准 RAG**
- **extensibility**: ⭐⭐⭐⭐ 反思逻辑可按需增减，LangGraph 支持自定义节点，可与 Contextual RAG 叠加
- **implementation_effort**: 较高。原版微调不适合竞赛。LangGraph prompt 路线 3-5 天，需精心设计 grading prompts

## Value

- **competition_edge**: ⭐⭐⭐⭐⭐ 极高。"AI 自我反思和自我纠正"是极有说服力的 demo 叙事，ICLR 2024 论文加持
- **failure_mode**: 反思判断不准导致无限循环 → 设最大轮次(max=2)+超时；对确定性查询跳过反思；降级为标准 RAG
- **real_world_evidence**: ICLR 2024，PubHealth/ASQA 基准优于标准 RAG 和 ChatGPT。生产部署案例相对少
