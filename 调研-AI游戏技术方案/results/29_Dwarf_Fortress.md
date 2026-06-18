# 29. Dwarf Fortress 性格系统

## Core

- **what_it_is**: 游戏史上最复杂的角色情绪模拟系统之一（Bay 12 Games 开发超 20 年），通过多层数值系统模拟每个矮人的人格特质 (Personality Facets)、价值观 (Values/Beliefs) 和情绪 (Emotions)。核心理念：同一事件，不同性格的矮人会产生截然不同的情绪反应。

- **how_it_works**: 三层架构——

  **第一层：Personality Facets（~50个性格维度，静态基底）**
  - 每个维度值域 0-100，正态分布（78% 落在 40-60，极端值概率 0.4%）
  - 关键维度：ANXIETY（神经质）、ANGER（愤怒倾向）、DEPRESSION（抑郁倾向）、VULNERABILITY（压力脆弱）、FRIENDLINESS（友善）、CHEERFULNESS（乐观）、ASSERTIVENESS（果断）、CURIOSITY（好奇心）等
  - 与 Big Five/OCEAN 高度对应

  **第二层：Emotions（170种情绪定义，实现130种，动态响应）**
  - 每种情绪有 Divider 系数控制对压力的影响强度：
    - Divider=1（最强）：Agony, Fear, Horror, Bliss, Euphoria
    - Divider=2（强）：Anger, Hatred, Grief, Despair
    - Divider=4（中）：Contempt, Disgust, Guilt
    - Divider=8（弱）：Annoyance, Boredom, Disappointment
    - 负Divider（减压）：Acceptance(-8), Happiness(-2), Hope(-2), Gratitude(-4)

  **第三层：Stress 系统（综合评估）**
  - 所有情绪通过 Divider 加权累积为 stress 数值
  - 超过阈值触发精神崩溃：tantrum（暴怒）、berserk（暴走）、melancholy（忧郁症）

  **完整链路**：事件→性格维度过滤→产生多种情绪→Divider加权累加stress→阈值判定→触发行为→记忆存入长期记忆（可被回溯）

- **maps_to_our_systems**:

  | DF 概念 | 《拾荒虫记》5人格参数映射 |
  |---------|------------------------|
  | ANXIETY + VULNERABILITY | → **韧性 (Resilience)** |
  | FRIENDLINESS + GREGARIOUSNESS | → **亲和 (Affinity)** |
  | ANGER + ASSERTIVENESS | → **攻击性 (Aggression)** |
  | CURIOSITY + EXCITEMENT_SEEKING | → **好奇心 (Curiosity)** |
  | CHEERFULNESS + depression(反转) | → **乐观 (Optimism)** |
  | Stress 累积系统 | → 基地整体情绪值 = f(5参数加权) |
  | 情绪 Divider 系数 | → 不同事件对不同参数的影响权重 |
  | 极端行为触发 | → 参数达到阈值时触发基地特殊事件 |

- **key_design_patterns**:
  1. **数值区间分级**：0-100 划分 7 级，每级触发不同描述和行为——可直接复用
  2. **Divider 加权情绪系统**：不同事件类型产生的情绪强度不同，通过简单除数控制——实现复杂度极低
  3. **性格→情绪过滤器**：同一事件经过性格参数过滤后产生不同情绪响应——DF 最核心的设计模式
  4. **长期记忆回溯**：历史事件可被回忆，重新产生衰减后的情绪影响
  5. **需求-满足系统**：饮食/社交/创造等需求满足/不满足直接影响情绪——完美适配基地生存玩法

- **implementation_complexity**: 核心数值系统 ⭐低；事件→情绪映射表 ⭐⭐中低；性格过滤器 ⭐⭐中低；记忆回溯 ⭐⭐⭐中。**不需要 LLM 参与，纯 Python 实现，零 API 成本**

- **recommendation**: 🥇 **高优先——作为底层数值引擎**。DF 系统经过 20 年验证，设计模式成熟且数学模型清晰。纯数值计算无 API 延迟和成本，每帧都可更新。与 LLM 不冲突——作为 LLM 的"状态输入"，LLM 基于数值生成叙事文本
