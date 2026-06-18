using ScavengerBug.Inventory;
using UnityEngine;

namespace ScavengerBug.World
{
    /// <summary>
    /// 便捷的测试刷新器：启动时在指定范围内随机刷出一批可拾荒物件。
    /// MVP 用于快速搭出 Playable 场景。
    /// </summary>
    public class DebugResourceSpawner : MonoBehaviour
    {
        [System.Serializable]
        public class Entry
        {
            public ItemData item;
            public int count = 1;
            public int spawnAmount = 5;
            public GameObject overridePrefab;
        }

        public Entry[] entries;
        public Vector2 areaSize = new Vector2(20f, 20f);
        public float yOffset = 0.2f;

        private void Start()
        {
            foreach (var e in entries)
            {
                if (e.item == null) continue;
                for (int i = 0; i < e.spawnAmount; i++) Spawn(e);
            }
        }

        private void Spawn(Entry e)
        {
            var prefab = e.overridePrefab != null ? e.overridePrefab : e.item.worldPrefab;
            GameObject go;
            if (prefab != null)
            {
                go = Instantiate(prefab, RandomPos(), Quaternion.identity, transform);
            }
            else
            {
                // 兜底：用 Cube 占位
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.localScale = Vector3.one * 0.3f;
                go.transform.SetParent(transform);
                go.transform.position = RandomPos();
                go.name = $"Scav_{e.item.itemId}";
            }
            if (!go.TryGetComponent<Collider>(out _)) go.AddComponent<BoxCollider>();
            var scav = go.GetComponent<ScavengableObject>() ?? go.AddComponent<ScavengableObject>();
            scav.item = e.item;
            scav.count = e.count;
        }

        private Vector3 RandomPos()
        {
            return transform.position + new Vector3(
                Random.Range(-areaSize.x / 2f, areaSize.x / 2f),
                yOffset,
                Random.Range(-areaSize.y / 2f, areaSize.y / 2f));
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            Gizmos.DrawCube(transform.position, new Vector3(areaSize.x, 0.1f, areaSize.y));
        }
    }
}
