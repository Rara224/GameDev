"""
搜索掉落系统 - KG-RAG 检索引擎

核心 AI 模块：基于知识图谱的上下文感知检索（Context-Aware Retrieval）
不调用外部 LLM，但使用 KG-RAG 模式做智能掉落选择。

检索流程:
1. 区域检索 (Area → AREA_SPAWN → Items)
2. 标签互补检索 (Backpack Tags → Complementary Items)
3. 稀有度加权
4. 多信号融合评分 (Retrieval Score Fusion)
5. 去重过滤 + 采样
"""

import asyncio
import json
import random
import time
from collections import defaultdict, deque
from pathlib import Path
from typing import Optional

from ai_server.schemas.loot import (
    BackpackItem,
    ItemTags,
    LootItem,
    LootPoolConfig,
    LootRulesConfig,
    LootSearchResponse,
    LootErrorCode,
    RarityType,
)
from ai_server.services.knowledge_graph import ItemKnowledgeGraph


class LootService:
    """
    搜索掉落服务 - KG-RAG 驱动的上下文感知掉落

    与纯随机的区别:
    - 基于知识图谱做区域→物品检索
    - 基于背包标签做互补/协同检索
    - 多信号融合评分决定最终掉落
    - 结果对玩家有"恰好需要"的感觉，而非纯随机
    """

    def __init__(self, config_dir: Optional[Path] = None):
        if config_dir is None:
            config_dir = Path(__file__).parent.parent / "configs"
        self._config_dir = config_dir

        # 加载配置
        self._pool: LootPoolConfig = self._load_pool()
        self._rules: LootRulesConfig = self._load_rules()

        # 构建知识图谱
        self._kg = ItemKnowledgeGraph()
        self._kg.build_from_pool(self._pool, self._rules.area_spawns)

        # 按稀有度分桶（用于稀有度加权信号）
        self._rarity_buckets: dict[str, list[LootItem]] = self._build_buckets()

        # 玩家状态
        self._last_search_at: dict[str, float] = {}
        self._recent_drops: dict[str, deque] = defaultdict(
            lambda: deque(maxlen=50)
        )
        self._locks: dict[str, asyncio.Lock] = defaultdict(asyncio.Lock)

    # ──────────────────────────────────────────
    # 配置加载
    # ──────────────────────────────────────────

    def _load_pool(self) -> LootPoolConfig:
        pool_path = self._config_dir / "loot_pool.json"
        if not pool_path.exists():
            raise FileNotFoundError(f"掉落池配置文件不存在: {pool_path}")
        with open(pool_path, "r", encoding="utf-8") as f:
            data = json.load(f)
        return LootPoolConfig(**data)

    def _load_rules(self) -> LootRulesConfig:
        rules_path = self._config_dir / "loot_rules.json"
        if not rules_path.exists():
            raise FileNotFoundError(f"掉落规则配置文件不存在: {rules_path}")
        with open(rules_path, "r", encoding="utf-8") as f:
            data = json.load(f)
        return LootRulesConfig(**data)

    def _build_buckets(self) -> dict[str, list[LootItem]]:
        buckets: dict[str, list[LootItem]] = {"普通": [], "稀有": [], "独特": []}
        for item in self._pool.items:
            buckets[item.rarity].append(item)
        return buckets

    # ──────────────────────────────────────────
    # 核心方法
    # ──────────────────────────────────────────

    async def search(
        self,
        player_id: str,
        area: str = "垃圾场",
        backpack: Optional[list[BackpackItem]] = None,
        force: bool = False,
    ) -> dict:
        """
        执行一次 KG-RAG 驱动的搜索掉落。

        流程:
        1. 冷却检查
        2. KG 区域检索 (Area → Items)
        3. KG 标签互补检索 (Backpack → Complementary Items)
        4. 稀有度加权
        5. 多信号融合评分
        6. 去重过滤
        7. 基于最终评分做加权采样
        """
        async with self._locks[player_id]:
            return self._do_search(player_id, area, backpack or [], force)

    def _do_search(
        self,
        player_id: str,
        area: str,
        backpack: list[BackpackItem],
        force: bool,
    ) -> dict:
        now = time.time()
        cooldown = self._rules.search_cooldown_seconds

        # ─── 1. 冷却检查 ───
        if not force:
            last_time = self._last_search_at.get(player_id, 0)
            elapsed = now - last_time
            if elapsed < cooldown:
                remaining = cooldown - elapsed
                return {
                    "success": False,
                    "error": {
                        "code": LootErrorCode.SEARCH_COOLDOWN,
                        "message": f"搜索冷却中，还需等待 {remaining:.1f} 秒",
                        "remaining_seconds": round(remaining, 1),
                    },
                }

        # ─── 2. 清理过期去重记录 ───
        self._clean_expired_drops(player_id, now)

        # ─── 3. KG-RAG 多信号检索与融合 ───
        item, reason = self._kg_rag_retrieve(player_id, area, backpack)

        # ─── 4. 记录 ───
        self._last_search_at[player_id] = now
        next_search_after = now + cooldown

        if item is None:
            return {
                "success": False,
                "error": {
                    "code": LootErrorCode.POOL_EMPTY,
                    "message": "掉落池已耗尽，暂时没有可掉落的物品",
                },
            }

        self._recent_drops[player_id].append((item.item_id, now))

        source = "kg_rag" if reason else "fallback_random"
        return LootSearchResponse(
            success=True,
            dropped_item=item,
            cooldown_seconds=cooldown,
            next_search_after=next_search_after,
            source=source,
            retrieval_reason=reason,
        ).model_dump()

    # ──────────────────────────────────────────
    # KG-RAG 检索核心
    # ──────────────────────────────────────────

    def _kg_rag_retrieve(
        self,
        player_id: str,
        area: str,
        backpack: list[BackpackItem],
    ) -> tuple[Optional[LootItem], Optional[str]]:
        """
        KG-RAG 多信号融合检索

        评分 = area_score × W_area
             + complementary_score × W_comp
             + rarity_score × W_rarity
             + random_score × W_random

        最终基于融合分数做加权采样（非 argmax，保留探索性）
        """
        cfg = self._rules.retrieval_config
        recent_ids = self._get_recent_item_ids(player_id)

        # ─── 信号 1: 区域检索 ───
        area_items = set(self._kg.retrieve_by_area(area))

        # ─── 信号 2: 标签互补检索 ───
        backpack_tags = [bp.tags for bp in backpack]
        complementary_scores = {}
        if backpack_tags:
            results = self._kg.retrieve_complementary(backpack_tags, top_k=20)
            complementary_scores = {item_id: score for item_id, score in results}

        # ─── 信号 3: 稀有度 ───
        rarity_weights_map = {
            "普通": self._rules.rarity_weights.普通,
            "稀有": self._rules.rarity_weights.稀有,
            "独特": self._rules.rarity_weights.独特,
        }
        total_rarity = sum(rarity_weights_map.values()) or 1

        # ─── 融合评分 ───
        candidates: list[tuple[LootItem, float, str]] = []

        for item in self._pool.items:
            # 去重过滤
            if item.item_id in recent_ids:
                continue

            # 各信号打分
            area_score = 1.0 if item.item_id in area_items else 0.2
            comp_score = complementary_scores.get(item.item_id, 0.3)
            rarity_score = rarity_weights_map[item.rarity] / total_rarity
            random_score = random.random()

            # 加权融合
            final_score = (
                area_score * cfg.area_weight
                + comp_score * cfg.complementary_weight
                + rarity_score * cfg.rarity_weight
                + random_score * cfg.random_weight
            )

            # 构建检索理由
            reasons = []
            if item.item_id in area_items:
                reasons.append(f"区域[{area}]匹配")
            if comp_score > 0.4:
                reasons.append("标签互补")
            if item.rarity in ("稀有", "独特"):
                reasons.append(f"{item.rarity}品质")

            reason_str = "+".join(reasons) if reasons else "随机探索"
            candidates.append((item, final_score, reason_str))

        if not candidates:
            # 去重排空时的兜底：从普通池随机取
            return self._fallback_pick(recent_ids)

        # ─── 基于融合分数做加权采样 ───
        items = [c[0] for c in candidates]
        scores = [c[1] for c in candidates]
        reasons_list = [c[2] for c in candidates]

        # 分数归一化为概率（保留探索性，不是直接取最高分）
        chosen_idx = random.choices(range(len(items)), weights=scores, k=1)[0]

        return items[chosen_idx], reasons_list[chosen_idx]

    def _fallback_pick(
        self, recent_ids: set[str]
    ) -> tuple[Optional[LootItem], Optional[str]]:
        """兜底：去重排空时从全池随机"""
        available = [i for i in self._pool.items if i.item_id not in recent_ids]
        if not available:
            # 完全排空，放弃去重取普通池
            common = self._rarity_buckets.get("普通", [])
            if common:
                return random.choice(common), "兜底随机"
            return None, None
        return random.choice(available), "兜底随机"

    # ──────────────────────────────────────────
    # 辅助方法
    # ──────────────────────────────────────────

    def _get_recent_item_ids(self, player_id: str) -> set[str]:
        return {item_id for item_id, _ in self._recent_drops[player_id]}

    def _clean_expired_drops(self, player_id: str, now: float) -> None:
        window = self._rules.dedup_window_seconds
        drops = self._recent_drops[player_id]
        while drops and (now - drops[0][1]) > window:
            drops.popleft()

    # ──────────────────────────────────────────
    # 管理方法
    # ──────────────────────────────────────────

    def get_pool_stats(self) -> dict:
        return {
            "total_items": len(self._pool.items),
            "by_rarity": {k: len(v) for k, v in self._rarity_buckets.items()},
            "rules": self._rules.model_dump(),
            "kg_stats": self._kg.get_stats(),
        }

    def reset_player_state(self, player_id: str) -> None:
        self._last_search_at.pop(player_id, None)
        self._recent_drops.pop(player_id, None)

    def reload_config(self) -> None:
        self._pool = self._load_pool()
        self._rules = self._load_rules()
        self._rarity_buckets = self._build_buckets()
        self._kg = ItemKnowledgeGraph()
        self._kg.build_from_pool(self._pool, self._rules.area_spawns)
