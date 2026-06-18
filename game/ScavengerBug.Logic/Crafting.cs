using System;
using System.Collections.Generic;

namespace ScavengerBug.Logic
{
    public enum CraftingStationType { None, BasicWorkbench, MechanicTable, ElectronicBench, MasterForge }

    public struct CraftingIngredient
    {
        public string itemId;
        public int count;
    }

    public class Recipe
    {
        public string RecipeId = "";
        public string ResultItemId = "";
        public int ResultCount = 1;
        public CraftingIngredient[] Ingredients = Array.Empty<CraftingIngredient>();
        public CraftingStationType RequiredStation = CraftingStationType.BasicWorkbench;
        public bool UnlockedByDefault = true;
    }

    public class RecipeDatabase
    {
        public readonly List<Recipe> Recipes = new();
        public RecipeDatabase Add(Recipe r) { Recipes.Add(r); return this; }

        public IEnumerable<Recipe> GetByStation(CraftingStationType s)
        {
            foreach (var r in Recipes)
                if (r.RequiredStation == s) yield return r;
        }
    }

    public class Crafting
    {
        private readonly ItemDatabase _items;
        private readonly RecipeDatabase _recipes;
        private readonly Inventory _inv;
        private readonly HashSet<string> _unlocked = new();
        private readonly Random _rng;

        public Crafting(ItemDatabase items, RecipeDatabase recipes, Inventory inv, int? seed = null)
        {
            _items = items; _recipes = recipes; _inv = inv;
            _rng = seed.HasValue ? new Random(seed.Value) : new Random();
            foreach (var r in recipes.Recipes)
                if (r.UnlockedByDefault) _unlocked.Add(r.RecipeId);
        }

        public bool IsUnlocked(Recipe r) => r != null && _unlocked.Contains(r.RecipeId);
        public void Unlock(string recipeId) => _unlocked.Add(recipeId);

        public bool CanCraft(Recipe r, CraftingStationType station)
        {
            if (r == null || !IsUnlocked(r)) return false;
            if (r.RequiredStation != CraftingStationType.None && r.RequiredStation != station) return false;
            foreach (var ing in r.Ingredients)
                if (_inv.GetCount(ing.itemId) < ing.count) return false;
            return _inv.HasRoomFor(r.ResultItemId, r.ResultCount);
        }

        public bool Craft(Recipe r, CraftingStationType station)
        {
            if (!CanCraft(r, station)) return false;
            foreach (var ing in r.Ingredients) _inv.TryRemove(ing.itemId, ing.count);
            _inv.TryAdd(r.ResultItemId, r.ResultCount);
            EventBus.Publish(new ItemCraftedEvent { itemId = r.ResultItemId, count = r.ResultCount });
            return true;
        }

        public bool Disassemble(string sourceItemId)
        {
            var src = _items.Get(sourceItemId);
            if (src == null || src.DisassembleResults == null || src.DisassembleResults.Count == 0) return false;
            if (_inv.GetCount(sourceItemId) < 1) return false;

            _inv.TryRemove(sourceItemId, 1);
            foreach (var o in src.DisassembleResults)
            {
                if (_rng.NextDouble() > o.probability) continue;
                int c = _rng.Next(o.minCount, o.maxCount + 1);
                if (c > 0) _inv.TryAdd(o.itemId, c);
            }
            EventBus.Publish(new ItemDisassembledEvent { sourceItemId = sourceItemId });
            return true;
        }
    }
}
