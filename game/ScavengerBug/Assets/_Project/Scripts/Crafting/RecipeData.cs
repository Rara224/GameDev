using UnityEngine;

namespace ScavengerBug.Crafting
{
    public enum CraftingStationType { None, BasicWorkbench, MechanicTable, ElectronicBench, MasterForge }

    [System.Serializable]
    public struct CraftingIngredient
    {
        public string itemId;
        [Min(1)] public int count;
    }

    [CreateAssetMenu(menuName = "ScavengerBug/Recipe", fileName = "Recipe_New")]
    public class RecipeData : ScriptableObject
    {
        public string recipeId = "recipe_id";
        public string resultItemId;
        [Min(1)] public int resultCount = 1;
        public CraftingIngredient[] ingredients;
        public CraftingStationType requiredStation = CraftingStationType.BasicWorkbench;
        [Min(0f)] public float craftTime = 1f;
        public bool unlockedByDefault = true;
        [TextArea] public string unlockHint;
    }
}
