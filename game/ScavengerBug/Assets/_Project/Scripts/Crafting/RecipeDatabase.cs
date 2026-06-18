using System.Collections.Generic;
using UnityEngine;

namespace ScavengerBug.Crafting
{
    [CreateAssetMenu(menuName = "ScavengerBug/Recipe Database", fileName = "RecipeDatabase")]
    public class RecipeDatabase : ScriptableObject
    {
        public List<RecipeData> recipes = new();

        public IEnumerable<RecipeData> GetByStation(CraftingStationType station)
        {
            foreach (var r in recipes)
                if (r != null && r.requiredStation == station) yield return r;
        }
    }
}
