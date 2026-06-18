# 26. PAD 情绪模型 (Pleasure-Arousal-Dominance)

## Core

- **what_it_is**: Mehrabian 提出的三维连续情绪空间模型，用愉悦度(P)、唤醒度(A)、支配度(D) 三个 [-1, +1] 连续值表示任意情绪状态。

- **how_it_works**:
  - 3个核心维度：Pleasure（快乐↔不快乐）、Arousal（兴奋↔平静）、Dominance（控制感↔服从感）
  - 每种离散情绪映射到 PAD 坐标：愤怒=(-0.51, 0.59, 0.25)，快乐=(0.76, 0.48, 0.35)
  - **Sentipolis（CMU, 2025）最新进展**：提出"双速情绪动力学"——快速反应层（对当前事件即时响应）+ 慢速基线层（长期情绪趋势衰减回归），解决 LLM Agent 的"情绪失忆"问题
  - 通过 KNN 查找最近的人类 PAD 锚点，将连续向量映射回可读情绪标签

- **maps_to_our_systems**:

  | 5个人格参数（示例） | PAD 映射方式 |
  |---|---|
  | 攻击性 | 低P + 高A + 高D |
  | 亲和力 | 高P + 中A + 低D |
  | 恐惧感 | 低P + 高A + 低D |
  | 好奇心 | 中P + 高A + 中D |
  | 疲惫度 | 低P + 低A + 低D |

  每个人格参数 = PAD 三维空间中的一个权重函数，由事件触发后 PAD 向量变化驱动人格参数变化。

- **implementation_in_python**: 复杂度低-中。EmotionState 类维护 [P, A, D] 向量，事件触发→appraisal 计算 delta_PAD，双速衰减，PAD→人格参数映射。约 200-300 行核心代码。参考：Sentipolis（Python 开源）、Neural Affect Matrix（Rust, MIT）

- **llm_integration**: Sentipolis 已验证：将当前 PAD 状态通过 KNN 映射为语义描述注入 LLM prompt。DeepSeek V4 Pro 每次交互后输出 JSON 格式的 PAD 变化值，Python 端做状态更新和衰减

- **competition_edge**: ⭐⭐⭐⭐ 学术背书强（Sentipolis CMU 2025），3D 情绪空间天然适合 Unity 可视化，双速动力学是差异化亮点

- **recommendation**: 🟢 **强烈推荐作为底层情绪引擎**。PAD 是最适合做"数值层"的模型——连续可计算、映射灵活、与 LLM 结合方案已被验证
