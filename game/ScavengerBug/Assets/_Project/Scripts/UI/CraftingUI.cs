using ScavengerBug.Core;
using ScavengerBug.Crafting;
using ScavengerBug.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScavengerBug.UI
{
    /// <summary>
    /// 制作 UI（MVP）：
    ///  - Open(station) 显示该工作台可用配方，点击按钮制作
    ///  - OpenDisassemble() 列出背包中可拆解的物品
    /// </summary>
    public class CraftingUI : MonoBehaviour
    {
        public GameObject panel;
        public Transform listParent;
        public GameObject entryPrefab;      // 含 TMP_Text(Title) + TMP_Text(Detail) + Button
        public TMP_Text titleLabel;

        private CraftingStationType _station;
        private bool _disassembleMode;

        private void Start()
        {
            if (panel) panel.SetActive(false);
            EventBus.Subscribe<InventoryChangedEvent>(_ => { if (panel && panel.activeSelf) Refresh(); });
            EventBus.Subscribe<ItemCraftedEvent>(_ => Refresh());
            EventBus.Subscribe<ItemDisassembledEvent>(_ => Refresh());
        }

        private void Update()
        {
            if (panel && panel.activeSelf && Input.GetKeyDown(KeyCode.Escape)) Close();
        }

        public void Open(CraftingStationType station)
        {
            _station = station;
            _disassembleMode = false;
            if (titleLabel) titleLabel.text = $"制作 - {station}";
            if (panel) panel.SetActive(true);
            Refresh();
        }

        public void OpenDisassemble()
        {
            _disassembleMode = true;
            if (titleLabel) titleLabel.text = "拆解";
            if (panel) panel.SetActive(true);
            Refresh();
        }

        public void Close() { if (panel) panel.SetActive(false); }

        private void Refresh()
        {
            if (GameManager.Instance == null || listParent == null || entryPrefab == null) return;
            foreach (Transform c in listParent) Destroy(c.gameObject);

            if (_disassembleMode) BuildDisassembleList();
            else BuildCraftList();
        }

        private void BuildCraftList()
        {
            var gm = GameManager.Instance;
            foreach (var recipe in gm.recipeDatabase.GetByStation(_station))
            {
                if (!gm.crafting.IsUnlocked(recipe)) continue;
                var result = gm.itemDatabase.Get(recipe.resultItemId);
                if (result == null) continue;

                var go = Instantiate(entryPrefab, listParent);
                var texts = go.GetComponentsInChildren<TMP_Text>();
                if (texts.Length > 0) texts[0].text = $"{result.displayName} x{recipe.resultCount}";
                if (texts.Length > 1) texts[1].text = BuildIngredientText(recipe);

                bool ok = gm.crafting.CanCraft(recipe, _station);
                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    btn.interactable = ok;
                    var r = recipe;
                    btn.onClick.AddListener(() => gm.crafting.Craft(r, _station));
                }
            }
        }

        private void BuildDisassembleList()
        {
            var gm = GameManager.Instance;
            var db = gm.itemDatabase;
            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (var slot in gm.inventory.slots)
            {
                if (slot.IsEmpty || !seen.Add(slot.itemId)) continue;
                var item = db.Get(slot.itemId);
                if (item == null || item.disassembleResults == null || item.disassembleResults.Length == 0)
                    continue;

                var go = Instantiate(entryPrefab, listParent);
                var texts = go.GetComponentsInChildren<TMP_Text>();
                if (texts.Length > 0) texts[0].text = $"{item.displayName} (持有 {gm.inventory.GetCount(item.itemId)})";
                if (texts.Length > 1) texts[1].text = BuildDisassembleText(item);

                var btn = go.GetComponentInChildren<Button>();
                if (btn != null)
                {
                    var id = item.itemId;
                    btn.onClick.AddListener(() => gm.crafting.Disassemble(id));
                }
            }
        }

        private string BuildIngredientText(RecipeData r)
        {
            var inv = GameManager.Instance.inventory;
            var db = GameManager.Instance.itemDatabase;
            var sb = new System.Text.StringBuilder();
            foreach (var ing in r.ingredients)
            {
                var it = db.Get(ing.itemId);
                int have = inv.GetCount(ing.itemId);
                sb.Append($"{(it != null ? it.displayName : ing.itemId)} {have}/{ing.count}  ");
            }
            return sb.ToString();
        }

        private string BuildDisassembleText(ItemData item)
        {
            var db = GameManager.Instance.itemDatabase;
            var sb = new System.Text.StringBuilder("产出: ");
            foreach (var o in item.disassembleResults)
            {
                var it = db.Get(o.itemId);
                sb.Append($"{(it != null ? it.displayName : o.itemId)}({o.minCount}-{o.maxCount}, {Mathf.RoundToInt(o.probability * 100)}%) ");
            }
            return sb.ToString();
        }
    }
}
