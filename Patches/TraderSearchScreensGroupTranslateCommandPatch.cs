using System.Reflection;
using EFT.InputSystem;
using EFT.UI;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif

namespace TraderSearch.Patches
{
    internal class TraderSearchScreensGroupTranslateCommandPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(TraderScreensGroup), nameof(TraderScreensGroup.TranslateCommand));
        }

        [PatchPrefix]
        private static bool Prefix(ECommand command, ref InputNode.ETranslateResult __result)
        {
            TraderSearchController controller = TraderSearchController.Current;
            if (controller == null)
            {
                return true;
            }

            if (command.IsCommand(ECommand.Escape))
            {
                if (!controller.IsInputFocused && !controller.WasFocusedRecently)
                {
                    return true;
                }
                controller.ClearSearchAndDefocus();
                __result = InputNode.ETranslateResult.Block;
                return false;
            }

            if (!controller.IsInputFocused)
            {
                return true;
            }
            __result = InputNode.ETranslateResult.BlockAll;
            return false;
        }
    }
}
