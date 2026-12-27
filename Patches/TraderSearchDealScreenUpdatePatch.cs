using System.Reflection;
using EFT.UI;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif

namespace TraderSearch.Patches
{
    internal class TraderSearchDealScreenUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(TraderDealScreen), nameof(TraderDealScreen.Update));
        }

        [PatchPrefix]
        private static bool Prefix()
        {
            TraderSearchController controller = TraderSearchController.Current;
            return controller == null || !controller.IsInputFocused;
        }
    }
}
