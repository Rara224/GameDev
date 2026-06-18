# 27. OCC 情绪模型 (Ortony-Clore-Collins)

## Core

- **what_it_is**: 基于认知评价理论的离散情绪分类模型，将情绪产生归因于对事件结果、他人行为、物体属性三类认知评价，定义了 22 种情绪类型的层次结构。

- **how_it_works**:
  - 3个评价分支：事件结果→快乐/悲伤/希望/恐惧等；他人行为→骄傲/羞耻/赞赏/责备等；物体属性→喜欢/不喜欢
  - 22种情绪类型按层级组织，每种有明确的 IF-THEN 触发条件
  - **GAMYGDALA**（TU Delft，开源）：目前最成熟的 OCC 游戏情绪引擎，基于目标-信念架构
  - 情绪强度 = 目标重要性 × 事件影响概率

- **maps_to_our_systems**:

  | 5个人格参数 | OCC 映射方式 |
  |---|---|
  | 攻击性 | 愤怒(anger) + 责备(reproach) 累积强度 |
  | 亲和力 | 感激(gratitude) + 赞赏(admiration) 累积强度 |
  | 恐惧感 | 恐惧(fear) + 忧虑(worry) 强度 |
  | 好奇心 | 希望(hope) + 期待满足(satisfaction) 触发频率 |
  | 疲惫度 | 失望(disappointment) + 悲伤(distress) 持续时间 |

- **implementation_in_python**: 复杂度高。Goal 系统+Event 评价器+22种情绪触发规则+强度计算+衰减。约 500-800 行核心代码。无成熟 Python 实现，需从 GAMYGDALA（JavaScript）移植

- **llm_integration**: OCC 本身规则驱动，与 LLM 结合不如 PAD 自然。可行方案：LLM 负责"事件理解和目标关联推理"（appraisal），OCC 规则引擎负责情绪计算。Prompt 工程复杂

- **competition_edge**: ⭐⭐⭐ 学术经典但实现成本高。22种情绪细粒度在游戏 demo 中难以充分展示，规则系统与"AI原生"调性不太匹配

- **recommendation**: 🟡 **不推荐作为主方案，可作为设计参考**。OCC 的认知评价思路（事件→目标→情绪）值得借鉴，可简化后作为 PAD 系统的 appraisal 前端
