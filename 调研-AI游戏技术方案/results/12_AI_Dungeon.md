# 12. AI Dungeon / Latitude

## Core

- **what_it_is**: 全球最早的LLM驱动文字冒险游戏（2019年GPT-2时代，8M+下载），从纯文本冒险进化为多模型RPG平台。核心产品线：AI Dungeon（Heroes引擎升级版）和Voyage（新一代世界创建平台）。

- **how_it_works**:
  - **多模型架构**：Dynamic Small（多模型自动轮换减少重复）、Muse-12B（Mistral-Nemo微调+DPO，擅长情感叙事）、Wayfarer Small（专注战斗/高风险场景微调）、Claude 3.5/GPT-4o等商业模型
  - **Heroes引擎**：在文本生成上增加结构化RPG系统——角色创建/成长、HP/MP/Stamina追踪、技能树、装备系统。AI实时追踪游戏状态
  - **World Engine（Voyage）**：叙述行为、管理进程、追踪角色与物品、记忆角色关系
  - **内容安全三级体系**：Safe→Moderate→Mature + SCIM过滤器（未成年专项）+ 后置review
  - **参数全开放**：Temperature、Top-K、Top-P、Presence/Frequency Penalty

- **maps_to_our_systems**:
  - **合成系统** ⚠️：Heroes引擎的装备/物品追踪是参考，但偏叙事型缺乏精确配方逻辑。借鉴：状态追踪层与LLM叙事层的分离
  - **任务系统** ✅✅：核心能力=基于玩家输入动态生成叙事。借鉴：①多模型切换策略 ②DPO训练减少陈词滥调 ③Author's Note/AI Instructions = 上下文注入点
  - **基地情绪** ✅：Muse模型专门DPO优化了情感智能和角色关系，Voyage角色记忆系统可映射到情绪记忆

- **deepseek_compatible**: ✅ 高度兼容。支持多种LLM后端，架构为模型可替换。关键洞见：**12B级别专用微调模型+DPO对游戏场景已足够有效**

## Practical

- **python_maturity**: 高。Latitude用Python做模型微调（Mistral-Nemo+DPO），开源了Wayfarer-Large-70B
- **latency_impact**: 每次交互需一次完整LLM推理。12B本地~0.5-2s，API~1-4s。避免每个游戏动作都调API
- **extensibility**: 优秀。Author's Note + AI Instructions + Scenario构成灵活扩展框架，新增内容只需修改prompt模板
- **implementation_effort**: 低到中等。核心是prompt工程（System Prompt + 状态追踪层），安全过滤用规则匹配+关键词词典

## Value

- **competition_edge**: ⭐⭐⭐ 中高。多模型切换+DPO展示工程成熟度，但"纯LLM生成"可能被视为不够创新
- **failure_mode**: LLM幻觉导致物品/状态不一致；内容安全翻车（2021年CSAM事件是活教材）；模型拒绝继续。降级：状态校验层+三级安全过滤+重试/切换模型
- **real_world_evidence**: 8M+下载，GPT-2→GPT-3→多模型完整技术演进。2025 Heroes引擎，2026 Voyage平台

## 关键参考价值

1. **多模型切换策略**：不同场景用不同模型/温度（合成用低温度精确模型，任务叙事用高温度创意模型）
2. **DPO训练思路**：如果后期有资源，可对DeepSeek做游戏场景的DPO微调
3. **内容安全经验**：2021年CSAM危机是游戏AI安全设计的活教材，必须预置安全过滤
