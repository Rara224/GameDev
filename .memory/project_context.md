# 项目上下文

> 最后更新: 2026-06-17

## 一、项目信息

- **项目名**: 《拾荒虫记》AI 算法服务端
- **项目路径**: `/Users/ra/Downloads/game/ai_server/`
- **定位**: 为 Unity 游戏客户端提供 AI 算法支持（掉落/合成/任务/基地情绪）
- **当前阶段**: 搜索掉落系统已交付，其他系统待实现

## 二、技术栈

| 层 | 技术 | 版本 |
|----|------|------|
| 语言 | Python | 3.9 |
| Web 框架 | FastAPI | >=0.100 |
| 数据校验 | Pydantic | v2 |
| HTTP 服务 | uvicorn | >=0.23 |
| 知识图谱 | networkx | >=3.0 |
| 测试 | pytest + pytest-asyncio + httpx | — |
| 配置 | JSON 文件驱动 | — |
| 状态管理 | 进程内存 dict + asyncio.Lock | 壳子阶段 |

**未来规划**: LangGraph 编排 / DeepSeek V4 Pro LLM / GPTCache / SQLite

## 三、目录结构

```
ai_server/
├── __init__.py
├── main.py                     # FastAPI 主入口，lifespan 管理
├── requirements.txt            # 依赖清单
├── .memory/                    # Agent 共享记忆仓库（本目录）
├── schemas/
│   └── loot.py                 # Pydantic 数据模型
├── configs/
│   ├── loot_pool.json          # 掉落池配置（策划填表）
│   └── loot_rules.json         # 掉落规则+区域+检索权重
├── services/
│   ├── knowledge_graph.py      # KG-RAG 核心：道具知识图谱（networkx）
│   └── loot_service.py         # 检索引擎：多信号融合评分
├── routers/
│   └── loot.py                 # FastAPI 路由
├── tests/
│   └── test_loot.py            # 11项测试
├── 0617_接口文档.md             # Unity 对接用
└── 0617_交付文档.md             # 交付说明
```

## 四、已实现的 API

| 端点 | 方法 | 功能 | 状态 |
|------|------|------|------|
| `/api/health` | GET | 健康检查 | ✅ |
| `/api/loot/search` | POST | 搜索掉落（KG-RAG） | ✅ |
| `/api/loot/stats` | GET | 掉落池统计 | ✅ |
| `/api/loot/reset/{player_id}` | POST | 重置玩家状态 | ✅ |
| `/api/loot/reload` | POST | 热重载配置 | ✅ |
| `/api/synthesize` | POST | 道具合成 | ❌ 待实现 |
| `/api/task/check` | POST | 任务检查 | ❌ 待实现 |
| `/api/base/event` | POST | 基地事件 | ❌ 待实现 |
| `/api/memory/trigger` | POST | 记忆触发 | ❌ 待实现 |

## 五、常用命令

```bash
# 启动服务
cd /Users/ra/Downloads/game && uvicorn ai_server.main:app --reload --port 8000

# 运行测试
cd /Users/ra/Downloads/game && python3 -m pytest ai_server/tests/ -v

# 安装依赖
pip3 install fastapi uvicorn pydantic httpx networkx pytest pytest-asyncio
```

## 六、核心设计原则

1. **配置与代码分离** — 策划改 JSON，开发不碰配置
2. **服务实例通过 app.state 注入** — 路由层薄调用，服务层可独立测试
3. **零 LLM 调用但有 AI 含量** — 用 KG-RAG 知识图谱做结构化检索
4. **壳子优先** — 先搭完整链路跑通，后续填数据不改代码
5. **按玩家维度隔离状态** — 冷却/去重/背包上下文均按 player_id
