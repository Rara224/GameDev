# 《拾荒虫记》AI 算法服务端

为 Unity 游戏客户端提供 AI 算法支持的 Python 后端服务。当前已实现搜索掉落系统（KG-RAG 驱动）。

## 快速开始

### 1. 安装依赖

```bash
pip3 install -r requirements.txt
```

或手动安装：

```bash
pip3 install fastapi uvicorn pydantic httpx networkx pytest pytest-asyncio
```

### 2. 启动服务

```bash
cd /path/to/game  # 进入包含 ai_server/ 的父目录
uvicorn ai_server.main:app --reload --port 8000
```

服务启动后访问：
- API 文档：http://localhost:8000/docs
- 健康检查：http://localhost:8000/api/health

### 3. 快速测试

```bash
# 搜索掉落
curl -X POST http://localhost:8000/api/loot/search \
  -H "Content-Type: application/json" \
  -d '{"player_id": "test_001", "area": "垃圾场"}'

# 运行全部测试
cd /path/to/game
python3 -m pytest ai_server/tests/ -v
```

## 目录结构

```
ai_server/
├── main.py                 # 服务入口
├── requirements.txt        # Python 依赖
├── README.md               # 本文件
│
├── schemas/                # 数据模型（Pydantic）
│   └── loot.py
│
├── services/               # 业务逻辑
│   ├── knowledge_graph.py  # KG-RAG：道具知识图谱（networkx）
│   └── loot_service.py     # 搜索掉落检索引擎
│
├── routers/                # API 路由
│   └── loot.py
│
├── configs/                # JSON 配置（策划填表）
│   ├── loot_pool.json      # 掉落池物品数据
│   └── loot_rules.json     # 掉落规则 + 区域 + 检索权重
│
├── tests/                  # 测试
│   └── test_loot.py        # 11 项测试
│
└── .memory/                # Agent 共享记忆（开发上下文）
    ├── project_context.md
    ├── changelog.md
    ├── decisions.md
    └── conventions.md
```

## API 端点

| 端点 | 方法 | 功能 |
|------|------|------|
| `/api/health` | GET | 健康检查 |
| `/api/loot/search` | POST | 搜索掉落（核心） |
| `/api/loot/stats` | GET | 掉落池统计 |
| `/api/loot/reload` | POST | 热重载配置 |
| `/api/loot/reset/{player_id}` | POST | 重置玩家状态（调试） |

详细接口定义见 `0617_接口文档.md`。

## 搜索掉落接口示例

**请求：**
```json
{
  "player_id": "player_001",
  "area": "垃圾场",
  "backpack": [
    {"item_id": "item_001", "tags": {"material": "金属", "state": "老旧", "function": "固定", "danger": "尖锐", "sensory": "铁锈味"}}
  ]
}
```

**响应：**
```json
{
  "success": true,
  "dropped_item": {
    "item_id": "item_003",
    "item_name": "脏布条",
    "rarity": "普通",
    "tags": {"material": "布料", "state": "受潮", "function": "包裹", "danger": "安全", "sensory": "霉味"}
  },
  "source": "kg_rag",
  "retrieval_reason": "区域[垃圾场]匹配+标签互补"
}
```

## 技术要点

- **KG-RAG**：基于 networkx 知识图谱做上下文感知检索，非纯随机
- **多信号融合**：`区域×0.3 + 标签互补×0.4 + 稀有度×0.2 + 随机×0.1`
- **配置驱动**：策划改 JSON 即可扩展，调 `/api/loot/reload` 热更新
- **零 LLM 调用**：当前阶段不依赖外部 AI API，可离线运行

## 策划如何添加新物品

编辑 `configs/loot_pool.json`，添加条目：

```json
{
  "item_id": "item_xxx",
  "item_name": "物品名称",
  "rarity": "普通/稀有/独特",
  "weight": 10,
  "tags": {
    "material": "材质",
    "state": "状态",
    "function": "功能",
    "danger": "危险性",
    "sensory": "感官"
  }
}
```

然后调用 `POST /api/loot/reload` 即可生效，无需重启服务。

## 相关文档

- `0617_接口文档.md` — Unity 开发对接用
- `0617_交付文档.md` — 交付说明（含需求对照）
- `.memory/` — Agent 开发上下文
- `../技术文档/` — 项目整体技术方案
