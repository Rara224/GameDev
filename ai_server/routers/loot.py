"""
搜索掉落系统 - FastAPI 路由

端点: POST /api/loot/search
职责: 参数解析 → 调用 LootService → 返回响应
"""

from fastapi import APIRouter, Request
from fastapi.responses import JSONResponse

from ai_server.schemas.loot import LootSearchRequest

router = APIRouter(tags=["loot"])


@router.post("/search")
async def search_loot(request: Request, body: LootSearchRequest):
    """
    搜索掉落接口 - Unity 按 E 键时调用

    功能：从预设池中按稀有度权重随机抽取零件，
    并按玩家维度做冷却与短期去重。

    Returns:
        成功: LootSearchResponse
        冷却中: {"success": false, "error": {"code": "SEARCH_COOLDOWN", ...}}
        池空: {"success": false, "error": {"code": "POOL_EMPTY", ...}}
    """
    loot_service = request.app.state.loot_service
    result = await loot_service.search(
        player_id=body.player_id,
        area=body.area,
        backpack=body.backpack,
        force=body.force,
    )
    if result.get("success"):
        return result
    else:
        # 冷却返回 429，池空返回 200 + error
        error_code = result.get("error", {}).get("code", "")
        if error_code == "SEARCH_COOLDOWN":
            return JSONResponse(status_code=429, content=result)
        return JSONResponse(status_code=200, content=result)


@router.get("/stats")
async def loot_stats(request: Request):
    """
    掉落池统计信息（调试用）
    """
    loot_service = request.app.state.loot_service
    return loot_service.get_pool_stats()


@router.post("/reset/{player_id}")
async def reset_player(request: Request, player_id: str):
    """
    重置指定玩家的冷却与去重状态（调试/测试用）
    """
    loot_service = request.app.state.loot_service
    loot_service.reset_player_state(player_id)
    return {"success": True, "message": f"玩家 {player_id} 的掉落状态已重置"}


@router.post("/reload")
async def reload_config(request: Request):
    """
    热重载掉落池配置（运行时更新无需重启）
    """
    loot_service = request.app.state.loot_service
    loot_service.reload_config()
    return {"success": True, "message": "掉落池配置已重新加载"}
