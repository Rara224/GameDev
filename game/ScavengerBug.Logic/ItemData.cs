using System.Collections.Generic;

namespace ScavengerBug.Logic
{
    public enum ItemCategory { Food, Material, Rare, Tool, Decoration, Building }
    public enum ItemRarity { Common, Uncommon, Rare, Epic, Legendary }

    /// <summary>纯数据物品定义（Unity 侧对应 ItemData ScriptableObject）。</summary>
    public class ItemDef
    {
        public string Id = "";
        public string DisplayName = "";
        public ItemCategory Category = ItemCategory.Material;
        public ItemRarity Rarity = ItemRarity.Common;
        public int MaxStack = 99;
        public float Weight = 0.1f;
        public float EnergyRestore = 0f;
        public List<DisassembleOutput> DisassembleResults = new();
    }

    public struct DisassembleOutput
    {
        public string itemId;
        public int minCount;
        public int maxCount;
        public float probability;
    }

    public class ItemDatabase
    {
        private readonly Dictionary<string, ItemDef> _map = new();

        public ItemDatabase Add(ItemDef def) { _map[def.Id] = def; return this; }
        public ItemDef Get(string id) => _map.TryGetValue(id, out var d) ? d : null;
        public IReadOnlyDictionary<string, ItemDef> All => _map;
    }
}
