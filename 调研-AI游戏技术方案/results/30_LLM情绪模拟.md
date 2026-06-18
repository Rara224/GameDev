# 30. LLM-driven Emotion Simulation（最新进展）

## 框架 A: Chain-of-Emotion (CoE) 架构
**来源**：York 大学, Croissant et al., 2024, PLoS ONE

- **核心思路**：借鉴 Chain-of-Thought，让 LLM 在生成行为之前先进行情绪评估链
- **架构**：玩家输入→存入 Memory→触发 Appraisal Prompt（情境评估）→LLM 基于角色性格+上下文+历史情绪→生成当前情绪标签→存入 Memory（形成"情绪链"）→基于完整 Memory 生成角色行为
- **关键结果**：STEU 情境情绪理解测试——无记忆 57%，有记忆 74%，**Appraisal Prompting 83%**（最佳）
- **用户体验**：CoE 在可信度、情感深度、沉浸感上均显著优于基线

## 框架 B: Emotional Cognitive Modeling Framework (ECMF)
**来源**：天津大学, Ma et al., 2025, arXiv:2510.13195

- **核心思路**：将情绪嵌入 LLM Agent 的决策核心，而非仅作为输出修饰
- **三模块架构**：
  1. **Information Processing**：感知环境→PAD 模型量化情绪→RAG 检索 EDBE 情感数据集映射7种情绪特征
  2. **Desire-Driven Objective Optimizer**：情绪变化→产生"欲望向量"→目标迭代优化
  3. **Decision-Behavior System**：目标条件化推理→行为输出+记忆+自我反思
- **关键结论**：情绪通过目标调节间接影响决策，而非直接修改行为（与心理学研究一致）

## 框架 C: OCEAN 人格驱动 NPC
**来源**：印尼北苏门答腊大学, ETASR Vol.15, 2025

- 用 OCEAN 人格模型通过自然语言 Prompt 直接控制 NPC 行为
- 无状态 LLM + 自动化 Prompt 生成器，消除传统行为树需要
- 在 Roguelike RPG "Rudantara" 中验证

## 框架 D: Anthropic 的 Emotion Vectors（2026）
- 发现 LLM 内部存在特定的"情绪向量"脑活动模式（happiness, fear, anger, desperation 等）
- 通过激活/抑制这些向量可控制 LLM 情绪行为
- 证明 LLM 的情绪模拟有结构化的内部表示，并非简单"角色扮演"

## maps_to_our_systems

| LLM 框架概念 | 《拾荒虫记》映射 |
|-------------|----------------|
| CoE 的 Appraisal Prompt | 每次事件将5人格参数+事件描述送入 DeepSeek，评估情绪变化 |
| ECMF 的 PAD 模型 | 5人格参数可映射为 PAD 扩展维度 |
| ECMF 的 Desire-Driven | 基地"当前欲望"由情绪状态驱动，影响行为目标 |
| OCEAN Prompt 工程 | 将5人格参数编码为 OCEAN 风格 Prompt 前缀 |
| Memory + 情绪链 | 维护基地"情绪日志"作为 LLM 上下文 |

## 推荐 Appraisal Prompting 模式

```
System: 你是一个活体基地，拥有以下人格参数：
韧性=72, 亲和=45, 攻击性=30, 好奇心=88, 乐观=60

你的情绪历史：[最近5条情绪记录]

请基于以上人格和情绪历史，评估以下事件对你的情绪影响：
事件: "拾荒者带回了一块未知的发光矿石"

输出格式：
- 情绪反应: [具体情绪]
- 人格参数变化: {参数名: 变化值}
- 内心独白: [一句话]
```

## 综合推荐：双层混合架构

```
┌─────────────────────────────────────────┐
│          叙事表现层 (LLM Layer)           │
│  DeepSeek V4 Pro + Appraisal Prompting  │
│  触发时机：重大事件 / 玩家交互 / 定时     │
│  输出：内心独白、对话、行为建议           │
├─────────────────────────────────────────┤
│        数值引擎层 (DF-inspired)          │
│  5个人格参数 × 事件权重表 × 衰减函数     │
│  每帧/每秒更新，纯 Python 计算           │
│  输出：参数数值 → 传给 Unity + LLM       │
└─────────────────────────────────────────┘
```

| 对比维度 | 纯 DF 数值 | 纯 LLM | **双层混合（推荐）** |
|---------|-----------|--------|-------------------|
| 响应速度 | ✅ 毫秒级 | ❌ 秒级 | ✅ 数值毫秒级 + LLM 异步 |
| API 成本 | ✅ 零 | ❌ 高 | ✅ 可控（仅关键时刻调用） |
| 情绪一致性 | ✅ 确定性 | ❌ 可能漂移 | ✅ 数值锚定 + LLM 润色 |
| 叙事表现力 | ❌ 纯数字 | ✅ 自然语言 | ✅ 兼具 |
| 比赛展示效果 | ⭐⭐ | ⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

- **recommendation**: 🥈 **中高优先——作为叙事表现层**。LLM 擅长生成自然语言叙事（基地内心独白），但不适合作为情绪系统唯一引擎（延迟/成本/一致性）。最佳策略：LLM 不做高频数值计算，只在"叙事时刻"介入
