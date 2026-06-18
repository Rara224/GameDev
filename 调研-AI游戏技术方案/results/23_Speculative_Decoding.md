# 23. Speculative Decoding（推测解码）

## Core

- **what_it_is**: 用小模型快速"猜测"多个后续 token，再由大模型批量验证，将串行生成变为并行验证，在不损失质量的前提下加速 2-3 倍。

- **how_it_works**: 小 draft 模型（如 DeepSeek 1.5B）一次性生成 K 个候选 token，大 target 模型（如 V4 Pro）并行验证这 K 个 token 的概率分布。匹配的直接采纳，不匹配的从该位置重新生成。理论上不改变输出分布（算法无损）。NVIDIA 实测可达 3.6x 吞吐提升。

- **maps_to_our_systems**:
  - **合成系统** ⭐⭐：合成结果输出通常较短（道具名+属性），加速幅度有限
  - **任务系统** ⭐⭐⭐：任务描述文本较长，推测解码加速更明显
  - **基地情绪** ⭐⭐：情绪状态输出结构化且短，收益有限

- **deepseek_compatible**: ⚠️ **不适用于 API 调用模式**。推测解码是推理服务端优化技术，使用 DeepSeek 官方 API 时无法控制其解码策略。仅当自建推理服务（vLLM/SGLang 部署 DeepSeek 开源模型）时才可启用。DeepSeek 官方服务端可能已内部使用此技术。

- **latency_reduction**: 自建部署场景下 token 生成速度提升 2-3.6x。但对 API 用户无法直接利用

- **implementation_effort**: 高。需自建 GPU 推理集群（至少 A100/H100 级别），配置 vLLM + speculative decoding 参数，维护 draft model。对独立游戏团队成本过高

- **recommendation**: 🔴 **P3 不推荐当前阶段**。作为 API 用户无法直接使用。DeepSeek 服务端可能已内部优化。了解原理即可，不投入精力
