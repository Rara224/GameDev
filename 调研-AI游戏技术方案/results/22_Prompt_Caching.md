# 22. Prompt Caching（DeepSeek API 原生）

## Core

- **what_it_is**: DeepSeek API 内置的 Context Caching on Disk 技术，自动缓存请求中重复的 prompt 前缀，减少首 token 延迟和费用。

- **how_it_works**: DeepSeek 自动检测连续请求中相同的 prompt 前缀部分（如 system prompt + 道具数据库描述），将 KV cache 持久化到磁盘。后续请求前缀匹配时跳过该部分计算。**默认对所有用户自动开启，无需改代码**。缓存命中价格 $0.014/M tokens（V4 Pro），比 cache miss 的 $0.435/M 便宜 **90%**。

- **maps_to_our_systems**:
  - **合成系统** ⭐⭐⭐⭐⭐：system prompt 中包含 150 道具标签表+80配方+20禁止清单，固定前缀每次完全相同，完美命中
  - **任务系统** ⭐⭐⭐⭐：世界观设定、任务模板等固定部分可缓存
  - **基地情绪** ⭐⭐⭐⭐：5个人格参数定义、情绪规则等固定 prompt 可缓存

- **deepseek_compatible**: ✅ **原生支持，零代码改动**。V4 Pro / V4 Flash 均默认启用

- **latency_reduction**: 首 token 延迟（TTFT）显著降低。根据三个系统 system prompt 长度（估计 2000-5000 tokens），预计 TTFT 降低 **30-60%**。总体延迟从 1-3秒降至 0.5-1.5秒

- **implementation_effort**: **零**。已默认开启。唯一优化动作是**重构 prompt 结构**：将固定内容放在前缀、变化内容放在后缀，最大化缓存命中长度

- **recommendation**: 🟢 **P0 最高优先级**。零成本、立即生效。唯一要做的是优化 prompt 结构——把道具数据库、规则定义等大段固定文本放在 prompt 最前面

## 关键优化建议

DeepSeek V4 Pro 支持 **1M token 上下文窗口**，可将完整 150 道具数据库一次性放入 prompt，配合 Prompt Caching 仅首次计费完整价格，后续请求仅计费变化部分。V4 Pro 相比 V3.2，KV cache 降至 10%，长上下文推理效率大幅提升。
