using System;
using System.Collections.Generic;

namespace ScavengerBug.Core
{
    /// <summary>
    /// 轻量级全局事件总线：解耦模块通信。
    /// 用法：EventBus.Subscribe&lt;ItemPickedEvent&gt;(OnItemPicked);
    ///       EventBus.Publish(new ItemPickedEvent{ itemId="scrap_wire", count=1 });
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _handlers = new();

        public static void Subscribe<T>(Action<T> handler)
        {
            var t = typeof(T);
            if (_handlers.TryGetValue(t, out var existing))
                _handlers[t] = Delegate.Combine(existing, handler);
            else
                _handlers[t] = handler;
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            var t = typeof(T);
            if (!_handlers.TryGetValue(t, out var existing)) return;
            var newDel = Delegate.Remove(existing, handler);
            if (newDel == null) _handlers.Remove(t);
            else _handlers[t] = newDel;
        }

        public static void Publish<T>(T evt)
        {
            if (_handlers.TryGetValue(typeof(T), out var d))
                ((Action<T>)d)?.Invoke(evt);
        }

        public static void Clear() => _handlers.Clear();
    }

    // ====== 事件定义 ======
    public struct ItemPickedEvent { public string itemId; public int count; }
    public struct InventoryChangedEvent { }
    public struct ItemCraftedEvent { public string itemId; public int count; }
    public struct ItemDisassembledEvent { public string sourceItemId; }
    public struct EnergyChangedEvent { public float current; public float max; }
    public struct InteractionPromptEvent { public string text; public bool show; }
}
