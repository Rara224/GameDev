"""
道具知识图谱 (KG-RAG 核心模块)

基于 networkx 构建道具-标签-区域-配方关系图。
用于搜索掉落时的上下文感知检索（Context-Aware Retrieval）。

图结构（与技术方案文档 4.1/4.2 节对齐）:
- Item 节点: 道具
- Tag 节点: 标签（5维）
- Area 节点: 区域
- 边类型: HAS_TAG, AREA_SPAWN, TAG_SYNERGY(标签协同)
"""

import json
from pathlib import Path
from typing import Optional

import networkx as nx

from ai_server.schemas.loot import LootItem, LootPoolConfig, ItemTags


class ItemKnowledgeGraph:
    """
    道具知识图谱

    核心能力:
    1. 图遍历检索: 根据区域找到该区域可掉落的物品
    2. 标签关联检索: 根据玩家背包标签，找到互补/协同的物品
    3. 相似度评分: 基于图距离计算物品与上下文的相关性
    """

    def __init__(self):
        self.graph = nx.DiGraph()
        self._items: dict[str, LootItem] = {}

    def build_from_pool(self, pool: LootPoolConfig, area_spawns: dict[str, list[str]]) -> None:
        """
        从掉落池配置构建知识图谱

        Args:
            pool: 掉落池配置
            area_spawns: 区域→物品ID映射, 如 {"垃圾场": ["item_001", "item_002"]}
        """
        # 清空重建
        self.graph.clear()
        self._items.clear()

        # 1. 添加 Tag 节点（按5维分类）
        tag_categories = {"material", "state", "function", "danger", "sensory"}
        all_tags: set[str] = set()

        for item in pool.items:
            for cat in tag_categories:
                tag_val = getattr(item.tags, cat)
                all_tags.add(f"{cat}:{tag_val}")

        for tag in all_tags:
            cat, val = tag.split(":", 1)
            self.graph.add_node(
                tag, node_type="Tag", category=cat, value=val
            )

        # 2. 添加 Item 节点 + HAS_TAG 边
        for item in pool.items:
            self.graph.add_node(
                item.item_id,
                node_type="Item",
                name=item.item_name,
                rarity=item.rarity,
                weight=item.weight,
            )
            self._items[item.item_id] = item

            # HAS_TAG 边
            for cat in tag_categories:
                tag_val = getattr(item.tags, cat)
                tag_node = f"{cat}:{tag_val}"
                self.graph.add_edge(item.item_id, tag_node, edge_type="HAS_TAG")

        # 3. 添加 Area 节点 + AREA_SPAWN 边
        for area_name, item_ids in area_spawns.items():
            self.graph.add_node(area_name, node_type="Area")
            for item_id in item_ids:
                if item_id in self._items:
                    self.graph.add_edge(
                        area_name, item_id, edge_type="AREA_SPAWN"
                    )

        # 4. 构建 TAG_SYNERGY 边（标签协同关系）
        # 同功能维度的标签之间有协同关系，用于合成匹配
        self._build_tag_synergy()

    def _build_tag_synergy(self) -> None:
        """
        构建标签协同边。

        规则: 两个物品共享 ≥2 个标签维度的值 → 它们之间有协同关系。
        这用于后续检索时判断"哪些物品与玩家背包内的材料能互补/协同"。
        """
        item_ids = list(self._items.keys())
        for i, id_a in enumerate(item_ids):
            for id_b in item_ids[i + 1:]:
                shared = self._count_shared_tags(id_a, id_b)
                if shared >= 2:
                    self.graph.add_edge(
                        id_a, id_b,
                        edge_type="TAG_SYNERGY",
                        shared_count=shared
                    )
                    self.graph.add_edge(
                        id_b, id_a,
                        edge_type="TAG_SYNERGY",
                        shared_count=shared
                    )

    def _count_shared_tags(self, item_a: str, item_b: str) -> int:
        """计算两个物品共享的标签维度数"""
        a = self._items[item_a].tags
        b = self._items[item_b].tags
        count = 0
        for cat in ["material", "state", "function", "danger", "sensory"]:
            if getattr(a, cat) == getattr(b, cat):
                count += 1
        return count

    # ──────────────────────────────────────────
    # KG-RAG 检索方法
    # ──────────────────────────────────────────

    def retrieve_by_area(self, area: str) -> list[str]:
        """
        图遍历检索: Area → AREA_SPAWN → Items

        Args:
            area: 区域名称

        Returns:
            该区域可掉落的物品ID列表
        """
        if area not in self.graph:
            return list(self._items.keys())  # 未知区域，返回全池

        spawnable = []
        for _, target, data in self.graph.edges(area, data=True):
            if data.get("edge_type") == "AREA_SPAWN":
                spawnable.append(target)
        return spawnable if spawnable else list(self._items.keys())

    def retrieve_complementary(
        self, backpack_tags: list[ItemTags], top_k: int = 10
    ) -> list[tuple[str, float]]:
        """
        标签互补检索: 根据背包中已有物品的标签，
        找到能与之形成合成配对的互补物品。

        原理（KG-RAG 核心）:
        - 提取背包的标签集合
        - 遍历图中物品，计算"互补分数"
        - 互补 = 物品的标签中有背包缺少的功能性标签
        - 协同 = 物品与背包物品共享部分标签（更易触发配方）

        Args:
            backpack_tags: 背包中物品的标签列表
            top_k: 返回前K个最相关物品

        Returns:
            [(item_id, relevance_score), ...] 按相关性降序
        """
        if not backpack_tags:
            return [(item_id, 0.0) for item_id in self._items]

        # 提取背包标签指纹
        backpack_fingerprint = self._extract_fingerprint(backpack_tags)

        scores: list[tuple[str, float]] = []
        for item_id, item in self._items.items():
            score = self._compute_relevance(item, backpack_fingerprint)
            scores.append((item_id, score))

        # 按相关性降序排序
        scores.sort(key=lambda x: x[1], reverse=True)
        return scores[:top_k]

    def retrieve_by_tag_query(
        self, tag_query: dict[str, str], top_k: int = 10
    ) -> list[tuple[str, float]]:
        """
        标签查询检索: 指定标签条件，从KG中检索匹配物品。

        类似 Cypher: MATCH (i:Item)-[:HAS_TAG]->(t:Tag {category: X, value: Y})

        Args:
            tag_query: 标签条件, 如 {"material": "金属", "function": "导电"}
            top_k: 返回前K个

        Returns:
            [(item_id, match_score), ...] match_score = 匹配维度数/查询维度数
        """
        results = []
        query_dims = len(tag_query)
        if query_dims == 0:
            return [(item_id, 0.0) for item_id in list(self._items.keys())[:top_k]]

        for item_id, item in self._items.items():
            matched = 0
            for cat, val in tag_query.items():
                if hasattr(item.tags, cat) and getattr(item.tags, cat) == val:
                    matched += 1
            if matched > 0:
                results.append((item_id, matched / query_dims))

        results.sort(key=lambda x: x[1], reverse=True)
        return results[:top_k]

    def get_synergy_items(self, item_id: str) -> list[str]:
        """获取与指定物品有标签协同关系的物品"""
        if item_id not in self.graph:
            return []
        synergy = []
        for _, target, data in self.graph.edges(item_id, data=True):
            if data.get("edge_type") == "TAG_SYNERGY":
                synergy.append(target)
        return synergy

    # ──────────────────────────────────────────
    # 内部计算
    # ──────────────────────────────────────────

    def _extract_fingerprint(self, tags_list: list[ItemTags]) -> dict[str, set[str]]:
        """提取标签指纹: {category: {values}}"""
        fp: dict[str, set[str]] = {
            "material": set(), "state": set(), "function": set(),
            "danger": set(), "sensory": set()
        }
        for tags in tags_list:
            for cat in fp:
                fp[cat].add(getattr(tags, cat))
        return fp

    def _compute_relevance(
        self, item: LootItem, backpack_fp: dict[str, set[str]]
    ) -> float:
        """
        计算物品与背包的相关性分数。

        评分规则:
        - 互补分 (0-0.6): 物品提供背包中缺少的功能/材质标签 → 高分
        - 协同分 (0-0.4): 物品与背包共享部分标签（更易合成配方）→ 加分
        """
        complementary_score = 0.0
        synergy_score = 0.0

        for cat in ["material", "state", "function", "danger", "sensory"]:
            item_val = getattr(item.tags, cat)
            backpack_vals = backpack_fp[cat]

            if item_val not in backpack_vals:
                # 互补: 背包里没有这个标签值 → 这是新材料
                complementary_score += 0.12  # max 0.6 (5维)
            else:
                # 协同: 与背包已有标签相同 → 更易触发配方匹配
                synergy_score += 0.08  # max 0.4 (5维)

        return complementary_score + synergy_score

    # ──────────────────────────────────────────
    # 图统计
    # ──────────────────────────────────────────

    def get_stats(self) -> dict:
        """获取图谱统计"""
        nodes_by_type = {}
        for _, data in self.graph.nodes(data=True):
            t = data.get("node_type", "unknown")
            nodes_by_type[t] = nodes_by_type.get(t, 0) + 1

        edges_by_type = {}
        for _, _, data in self.graph.edges(data=True):
            t = data.get("edge_type", "unknown")
            edges_by_type[t] = edges_by_type.get(t, 0) + 1

        return {
            "total_nodes": self.graph.number_of_nodes(),
            "total_edges": self.graph.number_of_edges(),
            "nodes_by_type": nodes_by_type,
            "edges_by_type": edges_by_type,
        }

    def get_item(self, item_id: str) -> Optional[LootItem]:
        """通过ID获取物品"""
        return self._items.get(item_id)

    @property
    def all_item_ids(self) -> list[str]:
        return list(self._items.keys())
