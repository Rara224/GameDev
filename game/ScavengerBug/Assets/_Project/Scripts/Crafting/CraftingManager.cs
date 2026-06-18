using System.Collections.Generic;
using ScavengerBug.Core;
using ScavengerBug.Inventory;
using UnityEngine;

namespace ScavengerBug.Crafting
{
    /// <summary>
    /// 制作系统 MVP：材料校验 → 扣材料 → 产出。
    /// 同时提供"拆解"功能（按 ItemData.disassembleResults 产出基础材料）。
    /// </summary>
    public class CraftingManager
    {
        private ItemDatabase _items;
        private RecipeDatabase _recipes;
        private InventoryManager _inv;
        private readonly HashSet<string> _unlocked = new();

        public void Bind(ItemDatabase items, RecipeDatabase recipes, InventoryManager inv)
        {
            _items = items; _recipes = recipes; _inv = inv;
            _unlocked.Clear();
            if (_recipes != null)
                foreach (var r in _recipes.recipes)
                    if (r != null && r.unlockedByDefault) _unlocked.Add(r.recipeId);
        }

        public bool IsUnlocked(RecipeData r) => r != null && _unlocked.Contains(r.recipeId);
        public void Unlock(string recipeId) => _unlocked.Add(recipeId);

        public bool CanCraft(RecipeData recipe, CraftingStationType station)
        {
            if (recipe == null || _inv == null) return false;
            if (!IsUnlocked(recipe)) return false;
            if (recipe.requiredStation != CraftingStationType.None &&
                recipe.requiredStation != station) return false;

            foreach (var ing in recipe.ingredients)
                if (_inv.GetCount(ing.itemId) < ing.count) return false;

            return _inv.HasRoomFor(recipe.resultItemId, recipe.resultCount);
        }

        public bool Craft(RecipeData recipe, CraftingStationType station)
        {
            if (!CanCraft(recipe, station)) return false;

            foreach (var ing in recipe.ingredients)
                _inv.TryRemove(ing.itemId, ing.count);

            _inv.TryAdd(recipe.resultItemId, recipe.resultCount);
            EventBus.Publish(new ItemCraftedEvent { itemId = recipe.resultItemId, count = recipe.resultCount });
            return true;
        }

        /// <summary>拆解单个物品：扣 1 个源物品，按概率/区间产出子材料。</summary>
        public bool Disassemble(string sourceItemId)
        {
            var src = _items?.Get(sourceItemId);
            if (src == null || src.disassembleResults == null || src.disassembleResults.Length == 0)
                return false;
            if (_inv.GetCount(sourceItemId) < 1) return false;

            _inv.TryRemove(sourceItemId, 1);
            foreach (var o in src.disassembleResults)
            {
                if (Random.value > o.probability) continue;
                int c = Random.Range(o.minCount, o.maxCount + 1);
                if (c > 0) _inv.TryAdd(o.itemId, c);
            }
            EventBus.Publish(new ItemDisassembledEvent { sourceItemId = sourceItemId });
            return true;
        }
    }
}
