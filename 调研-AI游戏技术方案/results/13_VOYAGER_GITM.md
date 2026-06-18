# 13. VOYAGER + GITM — LLM游戏智能体

## VOYAGER

### Core

- **what_it_is**: NVIDIA联合Caltech/UT Austin开发的**首个LLM驱动的具身终身学习智能体**，在Minecraft中自主探索、习得技能、积累可复用技能库，无需人类干预或模型微调。

- **how_it_works**: 三大核心组件：
  1. **自动课程（Automatic Curriculum）**：LLM根据当前进度和世界状态自动生成下一个探索目标，最大化探索覆盖
  2. **技能库（Skill Library）**：将学到的技能存储为**可执行JavaScript代码**（非向量/权重），支持语义检索和组合复用。天然可解释、可迁移
  3. **迭代式Prompt机制**：环境反馈+执行错误+自我验证→迭代反馈给LLM，逐步改进代码
  通过黑盒API查询GPT-4，完全不需微调。

- **maps_to_our_systems**:
  - **合成系统** ✅✅ **最直接参考**：技能库 = 配方库。将150个道具的合成配方存储为可检索的结构化规则，LLM根据玩家手头道具检索匹配配方。禁止清单 = "反技能"（执行前检查约束）
  - **任务系统** ✅✅：自动课程 = 动态任务生成。根据玩家进度/状态/已完成任务，LLM生成下一步目标。关键：目标应"刚好超出当前能力一点点"
  - **基地情绪** ⚠️：迭代式反馈可用于情绪自我校正（检验情绪反应是否符合人格约束），但Voyager本身不做情绪模拟

- **deepseek_compatible**: ✅ 高度兼容。纯黑盒API调用，DeepSeek V4 Pro代码生成能力完全可替代GPT-4，且成本更低

---

## GITM (Ghost in the Minecraft)

### Core

- **what_it_is**: 上海AI Lab(OpenGVLab)开发的**层次化LLM智能体框架**，通过文本知识库+记忆系统让LLM在Minecraft中完成整个科技树（首个100%覆盖），成功率碾压RL方法（ObtainDiamond 67.5% vs OpenAI VPT 20%），**不需GPU，32核CPU跑2天**。

- **how_it_works**: 层次化分解架构（三层LLM）：
  1. **LLM Decomposer（目标分解器）**：按文本知识将大目标分解为子目标序列
  2. **LLM Planner（动作规划器）**：为每个子目标规划结构化动作序列，维护**文本记忆**（记录成功动作序列增强未来规划）
  3. **LLM Interface（执行接口）**：将结构化动作翻译为键盘/鼠标操作
  关键创新：层次化分解替代RL端到端映射，避免长时间跨度+稀疏奖励问题。

- **maps_to_our_systems**:
  - **合成系统** ✅✅✅ **极高适用**：目标分解器直接映射合成路径规划——"合成X需要先合成A和B，A需要采集C+D"。80配方构建为合成科技树，LLM Decomposer给出合成路径
  - **任务系统** ✅✅：层次化任务分解 = 任务生成底层逻辑。大任务→子目标→具体动作
  - **基地情绪** ⚠️：文本记忆机制可映射NPC"经历记忆"（记住玩家过去行为影响当前情绪），但需扩展记忆结构包含情感维度

- **deepseek_compatible**: ✅ 高度兼容。原版用GPT-3.5/GPT-4 API，纯黑盒调用。**完全开源可参考**

---

## Practical（综合）

- **python_maturity**: 非常高。两者均Python项目完全开源（MIT License）。Voyager: `pip install -e .`，GITM: 仅需CPU。代码质量高（学术级别）
- **latency_impact**: 层次化分解意味着多次LLM调用（Decomposer→Planner→Interface 可能3次/动作）。缓解：①预计算常见分解路径缓存 ②合成配方离线预计算存入技能库 ③仅新颖任务实时分解
- **extensibility**: 极佳。技能库+知识库天然支持增量扩展。加道具=加知识条目+合成路径，加任务=扩展目标空间。模块化设计各组件独立替换
- **implementation_effort**: 中等。核心框架~2-3周。具体：构建知识库+科技树(~2天) + 三层分解器prompt链(~3天) + 技能库存储检索(~2天) + Unity通信(~3天)

## Value

- **competition_edge**: ⭐⭐⭐⭐⭐ **极高。竞赛最大差异化武器**：
  - 技能库+终身学习叙事 → "我的AI系统会随玩家游玩越来越聪明"
  - 层次化任务分解 → 展示AI系统设计深度
  - 引用NVIDIA/上海AI Lab学术工作 → 技术report含金量
  - 不需GPU训练 → 竞赛资源友好
- **failure_mode**: LLM分解出不合理子目标 → 规则引擎验证合法性；技能库膨胀检索失准 → 设上限+LRU淘汰；多层调用级联错误 → 每层timeout+fallback预定义模板
- **real_world_evidence**:
  - **VOYAGER**：3.3×更多独特物品、2.3×更远距离、15.3×更快解锁科技树（vs prior SOTA）
  - **GITM**：ObtainDiamond 67.5%（+47.5% vs OpenAI VPT），首个完成Minecraft全部科技树。32核CPU训练2天 vs OpenAI VPT 6480 GPU天（效率提升10000×）
  - **学术影响**：LLM Game Agent领域400+论文（ACM CSUR综述已接收），VOYAGER和GITM是被引最高

## 关键参考价值

**《拾荒虫记》三大系统的核心架构应以VOYAGER+GITM为蓝本：**

1. **道具合成** = GITM分解架构 + Hidden Door卡牌状态管理
2. **动态任务** = VOYAGER自动课程 + Hidden Door trope模板
3. **基地情绪** = GITM文本记忆（扩展情感维度）+ AI Dungeon DPO思路优化表达
