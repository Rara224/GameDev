using ScavengerBug.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScavengerBug.UI
{
    /// <summary>
    /// HUD：能量条 + 交互提示文本。挂在 Canvas 下。
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        public Slider energyBar;
        public TMP_Text energyText;
        public TMP_Text interactionPrompt;

        private void OnEnable()
        {
            EventBus.Subscribe<EnergyChangedEvent>(OnEnergy);
            EventBus.Subscribe<InteractionPromptEvent>(OnPrompt);
            if (interactionPrompt) interactionPrompt.text = "";
        }

        private void OnDisable()
        {
            EventBus.Unsubscribe<EnergyChangedEvent>(OnEnergy);
            EventBus.Unsubscribe<InteractionPromptEvent>(OnPrompt);
        }

        private void OnEnergy(EnergyChangedEvent e)
        {
            if (energyBar) { energyBar.maxValue = e.max; energyBar.value = e.current; }
            if (energyText) energyText.text = $"{Mathf.RoundToInt(e.current)}/{Mathf.RoundToInt(e.max)}";
        }

        private void OnPrompt(InteractionPromptEvent e)
        {
            if (!interactionPrompt) return;
            interactionPrompt.text = e.show ? e.text : "";
        }
    }
}
