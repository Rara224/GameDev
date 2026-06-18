using System.Collections.Generic;
using UnityEngine;

namespace ScavengerBug.Inventory
{
    [CreateAssetMenu(menuName = "ScavengerBug/Item Database", fileName = "ItemDatabase")]
    public class ItemDatabase : ScriptableObject
    {
        public List<ItemData> items = new();

        private Dictionary<string, ItemData> _lookup;

        public ItemData Get(string id)
        {
            if (_lookup == null || _lookup.Count != items.Count) Rebuild();
            return _lookup.TryGetValue(id, out var it) ? it : null;
        }

        private void Rebuild()
        {
            _lookup = new Dictionary<string, ItemData>();
            foreach (var it in items)
            {
                if (it == null || string.IsNullOrEmpty(it.itemId)) continue;
                _lookup[it.itemId] = it;
            }
        }
    }
}
