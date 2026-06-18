using UnityEngine;

namespace ScavengerBug.Inventory
{
    public enum ItemCategory { Food, Material, Rare, Tool, Decoration, Building }
    public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary }

    [CreateAssetMenu(menuName = "ScavengerBug/Item", fileName = "Item_New")]
    public class ItemData : ScriptableObject
    {
        public string itemId = "item_id";
        public string displayName = "新物品";
        [TextArea] public string description;
        public Sprite icon;
        public GameObject worldPrefab;      // 世界掉落物外观
        public ItemCategory category = ItemCategory.Material;
        public ItemRarity rarity = ItemRarity.Common;
        [Min(1)] public int maxStack = 99;
        [Min(0f)] public float weight = 0.1f;

        [Header("拆解产物（可为空）")]
        public DisassembleOutput[] disassembleResults;

        [Header("食用回能（Food 类型生效）")]
        public float energyRestore = 0f;
    }

    [System.Serializable]
    public struct DisassembleOutput
    {
        public string itemId;
        [Min(1)] public int minCount;
        [Min(1)] public int maxCount;
        [Range(0f, 1f)] public float probability;
    }
}
