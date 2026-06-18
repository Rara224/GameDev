using System.Collections.Generic;

namespace ScavengerBug.Logic
{
    /// <summary>示例数据工厂：与 Unity 侧 SampleDataGenerator 保持物品/配方一致。</summary>
    public static class SampleData
    {
        public static (ItemDatabase items, RecipeDatabase recipes) Build()
        {
            var db = new ItemDatabase();
            db.Add(new ItemDef { Id = "crumb",      DisplayName = "面包屑",   Category = ItemCategory.Food,     EnergyRestore = 15f });
            db.Add(new ItemDef { Id = "wire",       DisplayName = "铁丝" });
            db.Add(new ItemDef { Id = "bottle_cap", DisplayName = "瓶盖" });
            db.Add(new ItemDef { Id = "gear",       DisplayName = "齿轮",     Rarity = ItemRarity.Uncommon });
            db.Add(new ItemDef { Id = "battery",    DisplayName = "电池",     Rarity = ItemRarity.Uncommon });
            db.Add(new ItemDef { Id = "nail",       DisplayName = "小钉子" });
            db.Add(new ItemDef
            {
                Id = "watch_part", DisplayName = "旧手表零件", Category = ItemCategory.Rare, Rarity = ItemRarity.Rare,
                DisassembleResults = new List<DisassembleOutput>
                {
                    new() { itemId = "gear", minCount = 1, maxCount = 3, probability = 1f },
                    new() { itemId = "wire", minCount = 1, maxCount = 2, probability = 0.8f },
                    new() { itemId = "nail", minCount = 0, maxCount = 2, probability = 0.6f },
                }
            });
            db.Add(new ItemDef { Id = "storage_box", DisplayName = "基础储物箱", Category = ItemCategory.Building });
            db.Add(new ItemDef { Id = "lamp",        DisplayName = "照明灯",     Category = ItemCategory.Tool, Rarity = ItemRarity.Uncommon });

            var rdb = new RecipeDatabase();
            rdb.Add(new Recipe
            {
                RecipeId = "storage_box", ResultItemId = "storage_box", ResultCount = 1,
                Ingredients = new[]
                {
                    new CraftingIngredient { itemId = "wire",       count = 3 },
                    new CraftingIngredient { itemId = "bottle_cap", count = 2 },
                    new CraftingIngredient { itemId = "nail",       count = 4 },
                },
                RequiredStation = CraftingStationType.BasicWorkbench,
            });
            rdb.Add(new Recipe
            {
                RecipeId = "lamp", ResultItemId = "lamp", ResultCount = 1,
                Ingredients = new[]
                {
                    new CraftingIngredient { itemId = "battery", count = 1 },
                    new CraftingIngredient { itemId = "wire",    count = 2 },
                    new CraftingIngredient { itemId = "gear",    count = 1 },
                },
                RequiredStation = CraftingStationType.BasicWorkbench,
            });
            return (db, rdb);
        }
    }
}
