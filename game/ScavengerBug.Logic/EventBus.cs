using System;
using System.Collections.Generic;

namespace ScavengerBug.Logic
{
    /// <summary>
    /// 纯 C# 事件总线（不依赖 UnityEngine），供 Unity 工程与单元测试共享。
    /// Unity 侧的 Core/EventBus.cs 可改为 partial class 复用本实现，或直接替换为此版本。
    /// </summary>
    public static class EventBus
    {
        private static readonly Dictionary<Type, Delegate> _handlers = new();

        public static void Subscribe<T>(Action<T> handler)
        {
            var t = typeof(T);
            _handlers[t] = _handlers.TryGetValue(t, out var ex)
                ? Delegate.Combine(ex, handler)
                : handler;
        }

        public static void Unsubscribe<T>(Action<T> handler)
        {
            var t = typeof(T);
            if (!_handlers.TryGetValue(t, out var ex)) return;
            var nd = Delegate.Remove(ex, handler);
            if (nd == null) _handlers.Remove(t); else _handlers[t] = nd;
        }

        public static void Publish<T>(T evt)
        {
            if (_handlers.TryGetValue(typeof(T), out var d)) ((Action<T>)d)?.Invoke(evt);
        }

        public static void Clear() => _handlers.Clear();
    }

    // ====== 事件定义 ======
    public struct ItemPickedEvent { public string itemId; public int count; }
    public struct InventoryChangedEvent { }
    public struct ItemCraftedEvent { public string itemId; public int count; }
    public struct ItemDisassembledEvent { public string sourceItemId; }
}
