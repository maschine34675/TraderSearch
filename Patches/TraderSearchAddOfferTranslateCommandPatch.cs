using System.Reflection;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.Ragfair;
using HarmonyLib;
#if SPT50
using Il2CppInterop.Runtime.InteropTypes;
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif

namespace TraderSearch.Patches
{
    internal class TraderSearchAddOfferTranslateCommandPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(Window<DialogWindowContext>), nameof(Window<DialogWindowContext>.TranslateCommand));
        }

        [PatchPrefix]
#if SPT50
        private static bool Prefix(Il2CppObjectBase __instance, ECommand command, ref InputNode.ETranslateResult __result)
        {
            AddOfferWindow window = __instance?.TryCast<AddOfferWindow>();
            if (window == null)
#else
        private static bool Prefix(object __instance, ECommand command, ref InputNode.ETranslateResult __result)
        {
            if (!(__instance is AddOfferWindow window))
#endif
            {
                return true;
            }
            AddOfferSearchController controller = AddOfferSearchController.Current;
            if (controller == null || controller.gameObject != window.gameObject)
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
