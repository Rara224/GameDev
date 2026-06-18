"""
《拾荒虫记》AI 算法服务 - 主入口

启动命令: uvicorn ai_server.main:app --reload --port 8000
"""

from contextlib import asynccontextmanager

from fastapi import FastAPI

from ai_server.routers.loot import router as loot_router
from ai_server.services.loot_service import LootService


@asynccontextmanager
async def lifespan(app: FastAPI):
    """应用生命周期管理：启动时加载服务，关闭时清理"""
    # ─── 启动 ───
    app.state.loot_service = LootService()
    print("[启动] LootService 已加载")
    print(f"[启动] 掉落池统计: {app.state.loot_service.get_pool_stats()}")
    yield
    # ─── 关闭 ───
    print("[关闭] AI 服务正在停止")


app = FastAPI(
    title="拾荒虫记 AI 服务",
    description="AI 算法服务端 - 搜索掉落 / 合成 / 任务 / 基地情绪",
    version="0.1.0",
    lifespan=lifespan,
)

# ─── 注册路由 ───
app.include_router(loot_router, prefix="/api/loot")


# ─── 健康检查 ───
@app.get("/api/health")
async def health_check():
    """服务健康检查"""
    return {"status": "ok", "service": "拾荒虫记 AI 服务", "version": "0.1.0"}
