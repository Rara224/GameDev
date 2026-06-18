# 9. NVIDIA ACE / Kairos

## Core

- **what_it_is**: NVIDIA的面向游戏NPC的AI模型套件，包含语音/对话/动画/视觉/行为决策等小型AI模型（SLM），专为在游戏硬件上**本地推理**而优化。2025年从"对话NPC"扩展为**自主游戏角色**（能感知、规划、行动）。

- **how_it_works**:
  - **模型栈**：Nemotron SLM（4B-8B参数，设备端推理）+ Audio2Face（语音驱动面部动画）+ Riva ASR/TTS + 视觉感知模型 + 行为规划模型
  - **架构特点**：小模型在GPU上与图形渲染**并行推理**（Inference Alongside Graphics），不依赖云端
  - 数据流：玩家输入 → Riva ASR → SLM推理（+NPC知识库/性格/场景上下文）→ 行为决策 + 对话生成 → Riva TTS + Audio2Face → 渲染
  - 2025新增：支持 Qwen3-8B 开源SLM，NPC具备场景感知+自主行动

- **maps_to_our_systems**:
  - **合成系统** ❌：不适用。专注NPC角色行为
  - **任务系统** ✅：自主角色模型能感知玩家状态+规划行为+触发动作，直接对应"基于玩家状态触发任务"
  - **基地情绪** ✅：支持NPC性格/知识/情绪参数设定，SLM可建模人格参数动态变化

- **deepseek_compatible**: ❌ 不直接兼容。核心价值在设备端小模型推理，与DeepSeek云端大模型设计哲学相悖

## Practical

- **python_maturity**: 低。主要通过Unreal Engine SDK集成（C++），**无独立Python SDK**
- **latency_impact**: 极低（设备端推理毫秒级），但需NVIDIA RTX GPU
- **extensibility**: 中等。支持开源SLM替换，但需NVIDIA生态工具链，学习曲线陡峭
- **implementation_effort**: **极高**。⚠️ Unity支持弱（主推Unreal），所有公开案例均基于UE

## Value

- **competition_edge**: ⭐⭐⭐ 高（概念层面），但实际落地难度大，竞赛时间内可能无法充分展示
- **failure_mode**: 无NVIDIA GPU则完全不可用；Unity集成不成熟；SLM对复杂推理力不从心
- **real_world_evidence**: KRAFTON inZOI、NARAKA移动端、Dead Meat（GDC 2025）。**全部基于Unreal，未见Unity案例**

## 结论

**不推荐用于本项目**（Unity技术栈+Python后端不匹配）。但设备端SLM思路值得长期关注。
