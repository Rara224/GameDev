"""
搜索掉落系统 - KG-RAG 单元测试

覆盖场景:
1. 正常掉落返回正确字段（含 retrieval_reason）
2. 冷却期内被拦截
3. 同玩家短时间去重生效
4. 区域检索生效（不同区域掉不同物品）
5. 背包互补检索生效（掉落与背包互补的物品）
6. 稀有度权重分布验证
7. 去重排空时回退逻辑
8. 并发安全
9. force 参数
10. KG 图谱结构验证
11. API 集成测试
"""

import asyncio
import time
from collections import Counter
from pathlib import Path

import pytest

from ai_server.schemas.loot import LootErrorCode, BackpackItem, ItemTags
from ai_server.services.loot_service import LootService
from ai_server.services.knowledge_graph import ItemKnowledgeGraph


# ──────────────────────────────────────────────
# Fixtures
# ──────────────────────────────────────────────

@pytest.fixture
def service() -> LootService:
    config_dir = Path(__file__).parent.parent / "configs"
    return LootService(config_dir=config_dir)


@pytest.fixture
def player_id() -> str:
    return "test_player_001"


# ──────────────────────────────────────────────
# Test 1: 正常掉落 + KG-RAG 字段
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_normal_drop_with_kg_rag_fields(service, player_id):
    """正常搜索应返回 KG-RAG 结果，含检索理由"""
    result = await service.search(player_id, area="垃圾场")

    assert result["success"] is True
    assert result["dropped_item"] is not None
    assert result["source"] in ("kg_rag", "fallback_random")
    assert result["retrieval_reason"] is not None  # KG-RAG 应给出理由

    # 验证掉落物结构
    item = result["dropped_item"]
    tags = item["tags"]
    assert all(k in tags for k in ["material", "state", "function", "danger", "sensory"])


# ──────────────────────────────────────────────
# Test 2: 冷却
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_cooldown_blocks_search(service, player_id):
    """连续调用在冷却期内应被拦截"""
    r1 = await service.search(player_id)
    assert r1["success"] is True

    r2 = await service.search(player_id)
    assert r2["success"] is False
    assert r2["error"]["code"] == LootErrorCode.SEARCH_COOLDOWN


# ──────────────────────────────────────────────
# Test 3: 去重
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_dedup_no_repeat(service, player_id):
    """同一玩家短时间内不应掉落相同物品"""
    dropped_ids = []
    for _ in range(8):
        result = await service.search(player_id, force=True)
        if result["success"]:
            dropped_ids.append(result["dropped_item"]["item_id"])

    # 连续两次不应相同
    for i in range(1, len(dropped_ids)):
        assert dropped_ids[i] != dropped_ids[i - 1], \
            f"连续掉落相同物品: {dropped_ids[i]}"


# ──────────────────────────────────────────────
# Test 4: 区域检索生效
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_area_retrieval_affects_drops(service):
    """不同区域应偏向掉落不同物品（KG AREA_SPAWN 边）"""
    # 垃圾场: item_001~004, 010
    garbage_drops = Counter()
    for i in range(50):
        r = await service.search(f"area_test_g_{i}", area="垃圾场", force=True)
        if r["success"]:
            garbage_drops[r["dropped_item"]["item_id"]] += 1

    # 工厂入口: item_005~008
    factory_drops = Counter()
    for i in range(50):
        r = await service.search(f"area_test_f_{i}", area="工厂入口", force=True)
        if r["success"]:
            factory_drops[r["dropped_item"]["item_id"]] += 1

    # 垃圾场应更多掉落 item_001-004
    garbage_area_items = {"item_001", "item_002", "item_003", "item_004", "item_010"}
    factory_area_items = {"item_005", "item_006", "item_007", "item_008"}

    garbage_hit = sum(garbage_drops[k] for k in garbage_area_items)
    factory_hit = sum(factory_drops[k] for k in factory_area_items)

    # 区域物品应该占主导（>=35%，考虑随机性容差）
    garbage_total = sum(garbage_drops.values())
    factory_total = sum(factory_drops.values())

    if garbage_total > 0:
        assert garbage_hit / garbage_total >= 0.35, \
            f"垃圾场区域物品命中率过低: {garbage_hit/garbage_total:.2%}"
    if factory_total > 0:
        assert factory_hit / factory_total >= 0.35, \
            f"工厂区域物品命中率过低: {factory_hit/factory_total:.2%}"


# ──────────────────────────────────────────────
# Test 5: 背包互补检索
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_backpack_complementary_retrieval(service):
    """背包中有金属物品时，应更倾向掉落非金属互补物品"""
    # 背包全是金属
    metal_backpack = [
        BackpackItem(item_id="bp_1", tags=ItemTags(
            material="金属", state="老旧", function="固定",
            danger="尖锐", sensory="铁锈味"
        )),
        BackpackItem(item_id="bp_2", tags=ItemTags(
            material="金属", state="破损", function="传动",
            danger="安全", sensory="油味"
        )),
    ]

    material_counter = Counter()
    for i in range(100):
        r = await service.search(
            f"comp_test_{i}", area="垃圾场",
            backpack=metal_backpack, force=True
        )
        if r["success"]:
            material_counter[r["dropped_item"]["tags"]["material"]] += 1

    # 非金属材料应有一定比例（互补效应）
    total = sum(material_counter.values())
    non_metal = total - material_counter.get("金属", 0)
    if total > 0:
        # 互补检索应提升非金属物品的掉落概率
        assert non_metal / total > 0.2, \
            f"互补检索效果不明显，非金属占比: {non_metal/total:.2%}"


# ──────────────────────────────────────────────
# Test 6: 稀有度分布
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_rarity_distribution(service):
    """稀有度分布应大致符合配置"""
    counter = Counter()
    for i in range(500):
        r = await service.search(f"rarity_{i}", force=True)
        if r["success"]:
            counter[r["dropped_item"]["rarity"]] += 1

    total = sum(counter.values())
    if total > 0:
        common_ratio = counter["普通"] / total
        # 普通应占多数（配置70%，但有区域/互补影响，允许30-90%）
        assert 0.30 < common_ratio < 0.90, \
            f"普通占比异常: {common_ratio:.2%}"


# ──────────────────────────────────────────────
# Test 7: 去重排空回退
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_fallback_when_exhausted(service, player_id):
    """连续搜索超过池子大小，应走兜底逻辑不报错"""
    results = []
    for _ in range(15):
        r = await service.search(player_id, force=True)
        results.append(r)

    # 所有结果应成功（兜底保证）
    for r in results:
        assert r["success"] is True


# ──────────────────────────────────────────────
# Test 8: 并发安全
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_concurrent_same_player(service, player_id):
    """并发调用同一玩家，只有一次成功"""
    service.reset_player_state(player_id)
    tasks = [service.search(player_id) for _ in range(5)]
    results = await asyncio.gather(*tasks)
    success_count = sum(1 for r in results if r["success"])
    assert success_count == 1


# ──────────────────────────────────────────────
# Test 9: force 跳过冷却
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_force_skips_cooldown(service, player_id):
    r1 = await service.search(player_id)
    assert r1["success"] is True
    r2 = await service.search(player_id, force=False)
    assert r2["success"] is False
    r3 = await service.search(player_id, force=True)
    assert r3["success"] is True


# ──────────────────────────────────────────────
# Test 10: KG 图谱结构验证
# ──────────────────────────────────────────────

def test_kg_structure(service):
    """验证知识图谱已正确构建"""
    stats = service.get_pool_stats()
    kg_stats = stats["kg_stats"]

    # 应有 Item + Tag + Area 节点
    assert kg_stats["nodes_by_type"].get("Item", 0) == 10
    assert kg_stats["nodes_by_type"].get("Tag", 0) > 0
    assert kg_stats["nodes_by_type"].get("Area", 0) > 0

    # 应有 HAS_TAG + AREA_SPAWN 边
    assert kg_stats["edges_by_type"].get("HAS_TAG", 0) > 0
    assert kg_stats["edges_by_type"].get("AREA_SPAWN", 0) > 0


# ──────────────────────────────────────────────
# Test 11: API 集成测试
# ──────────────────────────────────────────────

@pytest.mark.asyncio
async def test_api_integration():
    """测试完整 API 路径含 KG-RAG 上下文"""
    from httpx import AsyncClient, ASGITransport
    from ai_server.main import app
    from ai_server.services.loot_service import LootService

    app.state.loot_service = LootService()

    transport = ASGITransport(app=app)
    async with AsyncClient(transport=transport, base_url="http://test") as client:
        # 带区域和背包的搜索
        resp = await client.post("/api/loot/search", json={
            "player_id": "api_test_001",
            "area": "工厂入口",
            "backpack": [
                {"item_id": "bp_1", "tags": {
                    "material": "金属", "state": "老旧",
                    "function": "固定", "danger": "尖锐", "sensory": "铁锈味"
                }}
            ]
        })
        assert resp.status_code == 200
        data = resp.json()
        assert data["success"] is True
        assert data["retrieval_reason"] is not None
        assert data["source"] == "kg_rag"

        # 冷却测试
        resp = await client.post("/api/loot/search", json={
            "player_id": "api_test_001", "area": "工厂入口"
        })
        assert resp.status_code == 429

        # 统计包含 KG 信息
        resp = await client.get("/api/loot/stats")
        stats = resp.json()
        assert "kg_stats" in stats
        assert stats["kg_stats"]["nodes_by_type"]["Item"] == 10
