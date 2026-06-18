using System;
using System.Collections.Generic;

namespace ScavengerBug.Logic
{
    public class InventorySlot
    {
        public string ItemId;
        public int Count;
        public bool IsEmpty => string.IsNullOrEmpty(ItemId) || Count <= 0;
    }

    /// <summary>
    /// 纯 C# 背包系统：槽位 + 重量双约束，支持堆叠。
    /// </summary>
    public class Inventory
    {
        public readonly int SlotCount;
        public readonly float MaxWeight;
        public readonly List<InventorySlot> Slots;
        private readonly ItemDatabase _db;

        public Inventory(ItemDatabase db, int slotCount = 20, float maxWeight = 50f)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            SlotCount = slotCount;
            MaxWeight = maxWeight;
            Slots = new List<InventorySlot>(slotCount);
            for (int i = 0; i < slotCount; i++) Slots.Add(new InventorySlot());
        }

        public float CurrentWeight
        {
            get
            {
                float w = 0f;
                foreach (var s in Slots)
                {
                    if (s.IsEmpty) continue;
                    var it = _db.Get(s.ItemId);
                    if (it != null) w += it.Weight * s.Count;
                }
                return w;
            }
        }

        public int GetCount(string itemId)
        {
            int c = 0;
            foreach (var s in Slots)
                if (!s.IsEmpty && s.ItemId == itemId) c += s.Count;
            return c;
        }

        public bool HasRoomFor(string itemId, int count)
        {
            var it = _db.Get(itemId);
            if (it == null || count <= 0) return false;
            if (CurrentWeight + it.Weight * count > MaxWeight) return false;
            int room = 0;
            foreach (var s in Slots)
            {
                if (s.IsEmpty) room += it.MaxStack;
                else if (s.ItemId == itemId) room += Math.Max(0, it.MaxStack - s.Count);
                if (room >= count) return true;
            }
            return room >= count;
        }

        public bool TryAdd(string itemId, int count)
        {
            var it = _db.Get(itemId);
            if (it == null || count <= 0) return false;
            if (!HasRoomFor(itemId, count)) return false;

            int remain = count;
            foreach (var s in Slots)
            {
                if (remain <= 0) break;
                if (!s.IsEmpty && s.ItemId == itemId && s.Count < it.MaxStack)
                {
                    int add = Math.Min(it.MaxStack - s.Count, remain);
                    s.Count += add; remain -= add;
                }
            }
            foreach (var s in Slots)
            {
                if (remain <= 0) break;
                if (s.IsEmpty)
                {
                    int add = Math.Min(it.MaxStack, remain);
                    s.ItemId = itemId; s.Count = add; remain -= add;
                }
            }

            EventBus.Publish(new ItemPickedEvent { itemId = itemId, count = count });
            EventBus.Publish(new InventoryChangedEvent());
            return true;
        }

        public bool TryRemove(string itemId, int count)
        {
            if (GetCount(itemId) < count) return false;
            int remain = count;
            foreach (var s in Slots)
            {
                if (remain <= 0) break;
                if (!s.IsEmpty && s.ItemId == itemId)
                {
                    int take = Math.Min(s.Count, remain);
                    s.Count -= take; remain -= take;
                    if (s.Count <= 0) { s.ItemId = null; s.Count = 0; }
                }
            }
            EventBus.Publish(new InventoryChangedEvent());
            return true;
        }
    }
}
