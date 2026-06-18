#if UNITY_EDITOR
using ScavengerBug.Crafting;
using ScavengerBug.Inventory;
using UnityEditor;
using UnityEngine;

namespace ScavengerBug.EditorTools
{
    /// <summary>
    /// 一键生成 MVP 示例数据：8 个物品 + 4 个配方。
    /// 菜单：Tools/ScavengerBug/Generate Sample Data
    /// </summary>
    public static class SampleDataGenerator
    {
        private const string Root = "Assets/_Project/Data";

        [MenuItem("Tools/ScavengerBug/Generate Sample Data")]
        public static void Generate()
        {
            EnsureFolder(Root);
            EnsureFolder(Root + "/Items");
            EnsureFolder(Root + "/Recipes");

            // ===== Items =====
            var crumb   = CreateItem("crumb",       "面包屑",     ItemCategory.Food,     ItemRarity.Common, energy: 15f);
            var wire    = CreateItem("wire",        "铁丝",       ItemCategory.Material, ItemRarity.Common);
            var cap     = CreateItem("bottle_cap",  "瓶盖",       ItemCategory.Material, ItemRarity.Common);
            var gear    = CreateItem("gear",        "齿轮",       ItemCategory.Material, ItemRarity.Uncommon);
            var battery = CreateItem("battery",     "电池",       ItemCategory.Material, ItemRarity.Uncommon);
            var nail    = CreateItem("nail",        "小钉子",     ItemCategory.Material, ItemRarity.Common);
            var watchPart = CreateItem("watch_part","旧手表零件", ItemCategory.Rare,     ItemRarity.Rare);
            var storage   = CreateItem("storage_box","基础储物箱",ItemCategory.Building, ItemRarity.Common);
            var lamp      = CreateItem("lamp",      "照明灯",     ItemCategory.Tool,     ItemRarity.Uncommon);

            // 给手表零件配置拆解产物
            watchPart.disassembleResults = new[]
            {
                new DisassembleOutput{ itemId="gear",  minCount=1, maxCount=3, probability=1f },
                new DisassembleOutput{ itemId="wire",  minCount=1, maxCount=2, probability=0.8f },
                new DisassembleOutput{ itemId="nail",  minCount=0, maxCount=2, probability=0.6f },
            };
            EditorUtility.SetDirty(watchPart);

            // ===== Item DB =====
            var itemDb = ScriptableObject.CreateInstance<ItemDatabase>();
            itemDb.items.AddRange(new[] { crumb, wire, cap, gear, battery, nail, watchPart, storage, lamp });
            AssetDatabase.CreateAsset(itemDb, $"{Root}/ItemDatabase.asset");

            // ===== Recipes =====
            var rStorage = CreateRecipe("storage_box", "storage_box", 1,
                new[]
                {
                    new CraftingIngredient{ itemId="wire",       count=3 },
                    new CraftingIngredient{ itemId="bottle_cap", count=2 },
                    new CraftingIngredient{ itemId="nail",       count=4 },
                }, CraftingStationType.BasicWorkbench);

            var rLamp = CreateRecipe("lamp", "lamp", 1,
                new[]
                {
                    new CraftingIngredient{ itemId="battery", count=1 },
                    new CraftingIngredient{ itemId="wire",    count=2 },
                    new CraftingIngredient{ itemId="gear",    count=1 },
                }, CraftingStationType.BasicWorkbench);

            var recipeDb = ScriptableObject.CreateInstance<RecipeDatabase>();
            recipeDb.recipes.AddRange(new[] { rStorage, rLamp });
            AssetDatabase.CreateAsset(recipeDb, $"{Root}/RecipeDatabase.asset");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ScavengerBug] Sample data generated under Assets/_Project/Data/");
        }

        private static ItemData CreateItem(string id, string name, ItemCategory cat, ItemRarity rarity, float energy = 0f)
        {
            var it = ScriptableObject.CreateInstance<ItemData>();
            it.itemId = id; it.displayName = name; it.category = cat; it.rarity = rarity;
            it.maxStack = 99; it.weight = 0.1f; it.energyRestore = energy;
            AssetDatabase.CreateAsset(it, $"{Root}/Items/Item_{id}.asset");
            return it;
        }

        private static RecipeData CreateRecipe(string id, string resultId, int count,
            CraftingIngredient[] ings, CraftingStationType station)
        {
            var r = ScriptableObject.CreateInstance<RecipeData>();
            r.recipeId = id; r.resultItemId = resultId; r.resultCount = count;
            r.ingredients = ings; r.requiredStation = station;
            r.unlockedByDefault = true; r.craftTime = 1f;
            AssetDatabase.CreateAsset(r, $"{Root}/Recipes/Recipe_{id}.asset");
            return r;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            var leaf = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
#endif
