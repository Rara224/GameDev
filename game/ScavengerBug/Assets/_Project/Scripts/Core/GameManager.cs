using UnityEngine;
using ScavengerBug.Inventory;
using ScavengerBug.Crafting;

namespace ScavengerBug.Core
{
    /// <summary>
    /// 全局管理器（单例），持有核心系统引用。
    /// 场景中挂在 PersistentScene 的一个根 GameObject 上。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Databases (拖入 ScriptableObject)")]
        public ItemDatabase itemDatabase;
        public RecipeDatabase recipeDatabase;

        [Header("Runtime Systems")]
        public InventoryManager inventory;
        public CraftingManager crafting;

        [Header("Player Stats")]
        [Range(0, 500)] public float maxEnergy = 100f;
        public float currentEnergy = 100f;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (inventory == null) inventory = new InventoryManager(20, 50f);
            if (crafting == null) crafting = new CraftingManager();

            inventory.Bind(itemDatabase);
            crafting.Bind(itemDatabase, recipeDatabase, inventory);
        }

        private void Start()
        {
            EventBus.Publish(new EnergyChangedEvent { current = currentEnergy, max = maxEnergy });
        }

        public void ConsumeEnergy(float amount)
        {
            currentEnergy = Mathf.Clamp(currentEnergy - amount, 0f, maxEnergy);
            EventBus.Publish(new EnergyChangedEvent { current = currentEnergy, max = maxEnergy });
        }

        public void RestoreEnergy(float amount)
        {
            currentEnergy = Mathf.Clamp(currentEnergy + amount, 0f, maxEnergy);
            EventBus.Publish(new EnergyChangedEvent { current = currentEnergy, max = maxEnergy });
        }
    }
}
