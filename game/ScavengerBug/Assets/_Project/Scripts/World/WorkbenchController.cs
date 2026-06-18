using ScavengerBug.Crafting;
using ScavengerBug.Player;
using ScavengerBug.UI;
using UnityEngine;

namespace ScavengerBug.World
{
    /// <summary>
    /// 工作台：玩家靠近按 E 打开制作 UI，按 F 打开拆解 UI。
    /// </summary>
    public class WorkbenchController : MonoBehaviour, IInteractable
    {
        public CraftingStationType stationType = CraftingStationType.BasicWorkbench;
        public CraftingUI craftingUI;

        public string GetPrompt() => $"[E] 打开 {stationType} / [F] 拆解";

        public void Interact(GameObject interactor)
        {
            if (craftingUI != null) craftingUI.Open(stationType);
        }

        private void Update()
        {
            // 拆解入口：F 键，在工作台范围内由 UI 处理。此处只做占位：
            if (Input.GetKeyDown(KeyCode.F) && craftingUI != null && IsPlayerNear())
                craftingUI.OpenDisassemble();
        }

        private bool IsPlayerNear()
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            return p != null && Vector3.Distance(p.transform.position, transform.position) < 2f;
        }
    }
}
