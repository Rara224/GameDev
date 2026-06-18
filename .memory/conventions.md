# 代码约定与风格规范

> 所有 Agent 在本项目中编写代码时必须遵循

---

## 一、Python 代码风格

- 所有新增模型继承 `BaseModel`，使用 `Field` 写中文 `description`
- 配置文件使用 UTF-8 编码
- 时间戳统一使用 `time.time()`（秒级浮点）
- 异步方法用 `async def`，服务层用 `asyncio.Lock` 做并发控制
- 类型注解必写，使用 `from typing import Optional, Literal`

## 二、文件命名

- 服务层: `services/<功能名>_service.py`（如 `loot_service.py`）
- Schema: `schemas/<功能名>.py`（如 `loot.py`）
- 路由: `routers/<功能名>.py`
- 配置: `configs/<功能名>_<类型>.json`（如 `loot_pool.json`, `loot_rules.json`）
- 测试: `tests/test_<功能名>.py`

## 三、API 设计规范

- 端点前缀: `/api/<系统名>/<动作>`
- 成功响应: `{"success": true, ...}`
- 错误响应: `{"success": false, "error": {"code": "...", "message": "..."}}`
- 冷却类错误返回 HTTP 429
- 参数校验错误返回 HTTP 422（FastAPI 自动）
- 其他业务错误返回 HTTP 200 + error body

## 四、配置文件规范

- 所有 JSON 配置必须可通过对应 Pydantic 模型校验
- 策划可填的字段用中文值（如 `"rarity": "稀有"`）
- 开发用的字段用英文 snake_case
- 配置修改后通过 `/api/<系统>/reload` 热更新，不需重启

## 五、测试规范

- 每个功能至少覆盖: 正常路径 + 边界情况 + 错误情况
- 随机类测试用蒙特卡洛 + 容差（不用精确断言）
- 并发测试用 `asyncio.gather`
- API 集成测试用 `httpx.AsyncClient` + `ASGITransport`
- 测试环境下手动初始化 `app.state`（lifespan 不自动触发）

## 六、服务注入模式

```python
# main.py lifespan 中初始化
app.state.loot_service = LootService()

# 路由中获取
loot_service = request.app.state.loot_service
```

## 七、KG-RAG 模式规范

- 知识图谱用 `networkx.DiGraph`
- 节点必须有 `node_type` 属性
- 边必须有 `edge_type` 属性
- 检索方法命名: `retrieve_by_<信号>()`
- 融合评分后用加权采样（非 argmax），保留涌现性
- 响应中必须包含 `source` 和 `retrieval_reason` 字段
