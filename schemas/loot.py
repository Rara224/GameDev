"""
搜索掉落系统 - 数据模型定义

与合成系统(synthesize)的材料标签结构保持一致，
确保掉落物可以直接作为合成材料使用。
"""

from typing import Literal, Optional
from pydantic import BaseModel, Field


# ──────────────────────────────────────────────
# 基础类型
# ──────────────────────────────────────────────

RarityType = Literal["普通", "稀有", "独特"]


class ItemTags(BaseModel):
    """道具5维标签，与合成系统 /api/synthesize 请求中的 tags 结构一致"""
    material: str = Field(..., description="材质标签，如: 金属、塑料、橡胶")
    state: str = Field(..., description="状态标签，如: 老旧、破损、受潮")
    function: str = Field(..., description="功能标签，如: 固定、连接、导电")
    danger: str = Field(..., description="危险性标签，如: 安全、尖锐、腐蚀")
    sensory: str = Field(..., description="感官标签，如: 铁锈味、油味")


class LootItem(BaseModel):
    """掉落池中的单个物品定义"""
    item_id: str = Field(..., description="物品唯一标识，如 item_001")
    item_name: str = Field(..., description="物品中文名称")
    rarity: RarityType = Field(..., description="稀有度: 普通/稀有/独特")
    weight: int = Field(default=10, ge=1, description="同稀有度内的权重，越大越容易掉落")
    tags: ItemTags = Field(..., description="5维标签，与合成材料结构一致")


# ──────────────────────────────────────────────
# 配置模型（用于加载和校验 JSON）
# ──────────────────────────────────────────────

class LootPoolConfig(BaseModel):
    """掉落池配置 (loot_pool.json)"""
    items: list[LootItem] = Field(..., min_length=1, description="掉落物品列表，至少1条")


class RarityWeights(BaseModel):
    """稀有度权重配置"""
    普通: int = Field(default=70, ge=0, description="普通物品掉落权重")
    稀有: int = Field(default=25, ge=0, description="稀有物品掉落权重")
    独特: int = Field(default=5, ge=0, description="独特物品掉落权重")


class RetrievalConfig(BaseModel):
    """KG-RAG 检索权重配置"""
    area_weight: float = Field(default=0.3, ge=0, le=1, description="区域匹配权重")
    complementary_weight: float = Field(default=0.4, ge=0, le=1, description="标签互补权重")
    rarity_weight: float = Field(default=0.2, ge=0, le=1, description="稀有度权重")
    random_weight: float = Field(default=0.1, ge=0, le=1, description="随机探索权重")
    top_k_candidates: int = Field(default=10, ge=1, description="检索候选数量")


class LootRulesConfig(BaseModel):
    """掉落规则配置 (loot_rules.json)"""
    search_cooldown_seconds: float = Field(
        default=5.0, ge=0, description="搜索冷却时间(秒)")
    dedup_window_seconds: float = Field(
        default=120.0, ge=0, description="去重窗口时间(秒)，该时间内不重复掉落同一物品")
    rarity_weights: RarityWeights = Field(
        default_factory=RarityWeights, description="稀有度抽取概率权重")
    retrieval_config: RetrievalConfig = Field(
        default_factory=RetrievalConfig, description="KG-RAG 检索权重")
    area_spawns: dict[str, list[str]] = Field(
        default_factory=dict, description="区域→可掉落物品ID映射")


# ──────────────────────────────────────────────
# API 请求 / 响应模型
# ──────────────────────────────────────────────

class BackpackItem(BaseModel):
    """背包物品简要信息（用于 KG-RAG 上下文检索）"""
    item_id: str = Field(..., description="物品ID")
    tags: ItemTags = Field(..., description="物品标签")


class LootSearchRequest(BaseModel):
    """搜索掉落请求体 - Unity 按 E 键时调用"""
    player_id: str = Field(..., description="玩家唯一标识")
    area: str = Field(default="垃圾场", description="当前区域名称")
    backpack: list[BackpackItem] = Field(
        default_factory=list, description="背包物品列表（用于 KG 互补检索）")
    search_target: str = Field(
        default="garbage_pile", description="搜索目标类型")
    force: bool = Field(
        default=False, description="调试用: 为 true 时跳过冷却检查")


class LootSearchResponse(BaseModel):
    """搜索掉落成功响应"""
    success: bool = Field(default=True)
    dropped_item: Optional[LootItem] = Field(
        None, description="掉落的物品，如果有")
    cooldown_seconds: float = Field(
        ..., description="本次搜索后的冷却时长(秒)")
    next_search_after: float = Field(
        ..., description="下次可搜索的时间戳(秒)")
    source: str = Field(
        default="kg_rag", description="掉落来源: kg_rag / fallback_random")
    retrieval_reason: Optional[str] = Field(
        None, description="KG-RAG 选择理由，如: 区域匹配+标签互补")


class LootErrorResponse(BaseModel):
    """搜索掉落错误响应 - 沿用项目统一错误格式"""
    success: bool = Field(default=False)
    error: dict = Field(..., description="错误详情")


# 错误码常量
class LootErrorCode:
    SEARCH_COOLDOWN = "SEARCH_COOLDOWN"
    POOL_EMPTY = "POOL_EMPTY"
    INVALID_REQUEST = "INVALID_REQUEST"
