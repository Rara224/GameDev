using ScavengerBug.Core;
using ScavengerBug.World;
using ScavengerBug.Crafting;
using UnityEngine;

namespace ScavengerBug.Player
{
    /// <summary>
    /// 近身交互：球形检测拾荒物/工作台，按 E 触发。
    /// </summary>
    public class InteractionSystem : MonoBehaviour
    {
        [Header("Detection")]
        public float radius = 1.2f;
        public LayerMask interactableMask = ~0;
        public KeyCode interactKey = KeyCode.E;

        private IInteractable _current;

        private void Update()
        {
            _current = FindNearest();
            EventBus.Publish(new InteractionPromptEvent
            {
                show = _current != null,
                text = _current != null ? _current.GetPrompt() : ""
            });

            if (_current != null && Input.GetKeyDown(interactKey))
                _current.Interact(gameObject);
        }

        private IInteractable FindNearest()
        {
            var hits = Physics.OverlapSphere(transform.position, radius, interactableMask);
            IInteractable best = null;
            float bestDist = float.MaxValue;
            foreach (var h in hits)
            {
                if (!h.TryGetComponent<IInteractable>(out var it)) continue;
                float d = (h.transform.position - transform.position).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = it; }
            }
            return best;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }

    public interface IInteractable
    {
        string GetPrompt();
        void Interact(GameObject interactor);
    }
}
