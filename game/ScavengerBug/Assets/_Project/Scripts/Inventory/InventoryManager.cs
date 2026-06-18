using System;
using System.Collections.Generic;
using ScavengerBug.Core;
using UnityEngine;

namespace ScavengerBug.Inventory
{
    [Serializable]
    public class InventorySlot
    {
        public string itemId;
        public int count;
        public bool IsEmpty => string.IsNullOrEmpty(itemId) || count <= 0;
    }

    /// <summary>
    /// MVP 背包：固定槽数 + 重量上限。支持堆叠、增删查。
    /// </summary>
    [Serializable]
    public class InventoryManager
    {
        public int slotCount;
        public float maxWeight;
        public List<InventorySlot> slots;

        private ItemDatabase _db;

        public InventoryManager(int slotCount, float maxWeight)
        {
            this.slotCount = slotCount;
            this.maxWeight = maxWeight;
            slots = new List<InventorySlot>(slotCount);
            for (int i = 0; i < slotCount; i++) slots.Add(new InventorySlot());
        }

        public void Bind(ItemDatabase db) => _db = db;

        public float CurrentWeight
        {
            get
            {
                float w = 0f;
                foreach (var s in slots)
                {
                    if (s.IsEmpty) continue;
                    var it = _db?.Get(s.itemId);
                    if (it != null) w += it.weight * s.count;
                }
                return w;
            }
        }

        public bool TryAdd(string itemId, int count)
        {
            var it = _db?.Get(itemId);
            if (it == null || count <= 0) return false;
            if (CurrentWeight + it.weight * count > maxWeight) return false;

            int remain = count;
            // 先堆叠
            foreach (var s in slots)
            {
                if (remain <= 0) break;
                if (!s.IsEmpty && s.itemId == itemId && s.count < it.maxStack)
                {
                    int add = Mathf.Min(it.maxStack - s.count, remain);
                    s.count += add;
                    remain -= add;
                }
            }
            // 再放空槽
            foreach (var s in slots)
            {
                if (remain <= 0) break;
                if (s.IsEmpty)
                {
                    int add = Mathf.Min(it.maxStack, remain);
                    s.itemId = itemId;
                    s.count = add;
                    remain -= add;
                }
            }

            if (remain < count)
            {
                EventBus.Publish(new ItemPickedEvent { itemId = itemId, count = count - remain });
                EventBus.Publish(new InventoryChangedEvent());
            }
            return remain == 0;
        }

        public bool TryRemove(string itemId, int count)
        {
            if (GetCount(itemId) < count) return false;
            int remain = count;
            foreach (var s in slots)
            {
                if (remain <= 0) break;
                if (!s.IsEmpty && s.itemId == itemId)
                {
                    int take = Mathf.Min(s.count, remain);
                    s.count -= take;
                    remain -= take;
                    if (s.count <= 0) { s.itemId = null; s.count = 0; }
                }
            }
            EventBus.Publish(new InventoryChangedEvent());
            return true;
        }

        public int GetCount(string itemId)
        {
            int c = 0;
            foreach (var s in slots)
                if (!s.IsEmpty && s.itemId == itemId) c += s.count;
            return c;
        }

        public bool HasRoomFor(string itemId, int count)
        {
            var it = _db?.Get(itemId);
            if (it == null) return false;
            if (CurrentWeight + it.weight * count > maxWeight) return false;
            int room = 0;
            foreach (var s in slots)
            {
                if (s.IsEmpty) room += it.maxStack;
                else if (s.itemId == itemId) room += Mathf.Max(0, it.maxStack - s.count);
                if (room >= count) return true;
            }
            return room >= count;
        }
    }
}
