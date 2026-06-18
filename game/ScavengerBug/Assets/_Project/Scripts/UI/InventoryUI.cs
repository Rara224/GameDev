using ScavengerBug.Core;
using ScavengerBug.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScavengerBug.UI
{
    /// <summary>
    /// 背包 UI：按 I 打开/关闭；动态生成槽位；订阅 InventoryChangedEvent 刷新。
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        public GameObject panel;
        public Transform slotParent;
        public GameObject slotPrefab;    // 需含 Image(icon) + TMP_Text(count)
        public KeyCode toggleKey = KeyCode.I;

        private void Start()
        {
            if (panel) panel.SetActive(false);
            EventBus.Subscribe<InventoryChangedEvent>(_ => Refresh());
        }

        private void Update()
        {
            if (Input.GetKeyDown(toggleKey)) Toggle();
        }

        public void Toggle()
        {
            if (!panel) return;
            panel.SetActive(!panel.activeSelf);
            if (panel.activeSelf) Refresh();
        }

        public void Refresh()
        {
            if (GameManager.Instance == null || slotParent == null || slotPrefab == null) return;
            foreach (Transform c in slotParent) Destroy(c.gameObject);

            var inv = GameManager.Instance.inventory;
            var db = GameManager.Instance.itemDatabase;
            foreach (var slot in inv.slots)
            {
                var go = Instantiate(slotPrefab, slotParent);
                var icon = go.GetComponentInChildren<Image>();
                var label = go.GetComponentInChildren<TMP_Text>();
                if (slot.IsEmpty)
                {
                    if (icon) { icon.sprite = null; icon.color = new Color(1, 1, 1, 0.15f); }
                    if (label) label.text = "";
                }
                else
                {
                    var item = db.Get(slot.itemId);
                    if (icon) { icon.sprite = item?.icon; icon.color = Color.white; }
                    if (label) label.text = slot.count > 1 ? slot.count.ToString() : "";
                }
            }
        }
    }
}
