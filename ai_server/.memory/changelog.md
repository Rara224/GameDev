# 改造过程时间线

> 记录搜索掉落系统从0到交付的完整改造过程

---

## 2026-06-17 搜索掉落系统

### Phase 1: 纯规则版（v0.1）

**需求来源**: 老大口述 —— E键搜索垃圾堆掉落零件，预设池抽取

**实现内容**:
1. 定义 Pydantic Schema（LootItem/Request/Response）
2. 创建 `loot_pool.json`（10条占位数据）+ `loot_rules.json`
3. 实现 LootService：`random.choices` 加权随机 + 冷却 + 去重
4. 实现 FastAPI 路由 `POST /api/loot/search`
5. 注册路由到 main.py
6. 编写 10 项测试，全部通过

**结果**: 功能可用，但本质是纯 `random.choices`，无 AI 含量

---

### Phase 2: KG-RAG 重构（v0.2）

**动机**: 用户指出"既然说的是AI系统，至少要有RAG这种常用AI模块，不能只有规则匹配"

**改造内容**:
1. 新增 `knowledge_graph.py` — 基于 networkx 构建道具知识图谱
   - Item/Tag/Area 节点
   - HAS_TAG/AREA_SPAWN/TAG_SYNERGY 边
   - 区域检索: `retrieve_by_area()`
   - 标签互补检索: `retrieve_complementary()`
   - 标签查询: `retrieve_by_tag_query()`

2. 重写 `loot_service.py` — 从纯随机改为多信号融合检索
   - 融合公式: `area×0.3 + complementary×0.4 + rarity×0.2 + random×0.1`
   - 基于分数做加权采样（非argmax，保留探索性）
   - 回退链: 稀有度池 → 全池 → 普通池

3. 更新 Schema
   - 请求增加 `area` + `backpack` 字段
   - 响应增加 `retrieval_reason` + `source: "kg_rag"`

4. 更新 `loot_rules.json`
   - 新增 `retrieval_config`（检索权重）
   - 新增 `area_spawns`（区域→物品映射）

5. 重写测试 — 11项，新增:
   - 区域检索验证（不同区域物品命中率≥35%）
   - 背包互补验证（金属背包→非金属掉率提升）
   - KG 图谱结构验证

**结果**: 11/11 测试通过，掉落系统从"纯随机"升级为"KG-RAG 上下文感知检索"

---

### Phase 3: 文档交付（v0.2.1）

1. 拆分为两份独立文档:
   - `0617_接口文档.md` — 面向 Unity 开发
   - `0617_交付文档.md` — 面向全组（策划+开发）
2. 更新 `技术文档/02_接口定义文档.md` 3.9 节
3. 创建 `.memory/` 共享记忆仓库

---

## 关键节点摘要

| 时间 | 事件 | 文件变动 |
|------|------|----------|
| 06-17 AM | 从 0 搭建 ai_server 目录结构 | 创建整个 ai_server/ |
| 06-17 AM | 纯规则版 v0.1 完成 | schemas/ + services/ + routers/ + tests/ |
| 06-17 PM | KG-RAG 重构 | 新增 knowledge_graph.py，重写 loot_service.py |
| 06-17 PM | 文档交付 | 0617_接口文档.md + 0617_交付文档.md |
| 06-17 PM | 技术文档同步 | 更新 02_接口定义文档.md |
| 06-17 PM | 创建 .memory | Agent 共享记忆仓库 |
