# 28. OCEAN/Big Five + LLM 人格模拟

## Core

- **what_it_is**: 心理学大五人格模型（Openness 开放性、Conscientiousness 尽责性、Extraversion 外向性、Agreeableness 宜人性、Neuroticism 神经质），通过 prompt 工程或微调让 LLM 表现出特定人格特质。

- **how_it_works**:
  - 5个人格维度，每个 0-100 或 [-1, +1] 连续值
  - **Prompt 注入法**（主流）：system prompt 中描述人格特质水平
  - **Big5-Chat（CMU, ACL 2025）**：用10万条人类对话数据做 SFT/DPO 训练，使 LLM 内化人格特质，效果优于纯 prompt
  - **ETASR 2025 论文**：验证 OCEAN+LLM 直接驱动 NPC 决策的可行性，消除传统行为树需求
  - 人格影响的是行为倾向和语言风格，而非瞬时情绪

- **maps_to_our_systems**: **天然适配5参数系统 — OCEAN 本身就是5维的**

  | 5个人格参数（拾荒虫记） | OCEAN 映射 |
  |---|---|
  | 攻击性 | 低A(宜人性) + 高N(神经质) + 高E(外向性) |
  | 亲和力 | 高A(宜人性) + 低N(神经质) |
  | 恐惧感 | 高N(神经质) + 低E(外向性) |
  | 好奇心 | 高O(开放性) + 高E(外向性) |
  | 疲惫度 | 低C(尽责性) + 高N(神经质) |

- **implementation_in_python**: 复杂度最低。PersonalityState 类维护 [O,C,E,A,N] 五个 float，事件触发→delta_OCEAN 更新，OCEAN 状态→注入 prompt。约 100-150 行核心代码+prompt 模板

- **llm_integration**: **最天然的 LLM 结合方式**。System prompt 注入当前 OCEAN 数值和行为描述，每次交互后 LLM 返回 `{"delta_O": 0.02, "delta_N": -0.05, ...}` + 行为决策。Big5-Chat 证明 LLM 能稳定表现 OCEAN 人格

- **competition_edge**: ⭐⭐⭐⭐⭐ **完美契合"AI原生"赛道调性**。5维对5参数概念清晰，Big5-Chat（ACL 2025 顶会）引用加分，实现快留更多时间打磨体验

- **recommendation**: 🟢🟢 **最推荐方案，作为人格层核心**。OCEAN 与5人格参数系统天然对齐，实现最简，LLM 集成最自然，竞赛展示效果最好

## 推荐混合架构：OCEAN + PAD 双层

```
┌─────────────────────────────────────┐
│         DeepSeek V4 Pro API         │
│  (理解事件 → 输出情绪/人格变化JSON)   │
└──────────────┬──────────────────────┘
               │
    ┌──────────▼──────────┐
    │   OCEAN 人格层（慢）  │  ← 5维人格参数，缓慢漂移
    │  O, C, E, A, N      │  ← 影响基地整体行为倾向
    └──────────┬──────────┘
               │ 调制
    ┌──────────▼──────────┐
    │   PAD 情绪层（快）    │  ← 3维即时情绪，快速响应
    │  Pleasure,Arousal,   │  ← 影响当前回合表现
    │  Dominance           │
    └──────────┬──────────┘
               │
    ┌──────────▼──────────┐
    │   Unity 表现层       │  ← 基地外观/音效/动画
    └─────────────────────┘
```

**设计原则**：OCEAN 控制"基地是什么性格"（慢变量），PAD 控制"基地此刻什么心情"（快变量），OCC 简化后作为 appraisal 逻辑。总代码量约 300-400 行，prompt 模板 2-3 个。
