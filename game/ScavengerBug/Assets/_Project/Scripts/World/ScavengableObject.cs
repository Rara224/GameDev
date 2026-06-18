using ScavengerBug.Core;
using ScavengerBug.Inventory;
using ScavengerBug.Player;
using UnityEngine;

namespace ScavengerBug.World
{
    /// <summary>
    /// 可拾荒物件：挂在场景中的垃圾物体上。玩家靠近按 E 拾取。
    /// </summary>
    public class ScavengableObject : MonoBehaviour, IInteractable
    {
        public ItemData item;
        [Min(1)] public int count = 1;
        [Tooltip("拾取后销毁物件；若为 false，则只隐藏一次")]
        public bool destroyOnPick = true;

        public string GetPrompt() => item != null ? $"[E] 拾取 {item.displayName} x{count}" : "[E] 拾取";

        public void Interact(GameObject interactor)
        {
            if (item == null || GameManager.Instance == null) return;
            var inv = GameManager.Instance.inventory;
            if (!inv.HasRoomFor(item.itemId, count))
            {
                Debug.Log("背包空间/重量不足");
                return;
            }
            if (inv.TryAdd(item.itemId, count))
            {
                if (destroyOnPick) Destroy(gameObject);
                else gameObject.SetActive(false);
            }
        }
    }
}
