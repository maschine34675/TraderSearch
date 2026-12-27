using System;
using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Trading;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif

namespace TraderSearch.Patches
{
    internal class TraderSearchDealScreenShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(TraderDealScreen), nameof(TraderDealScreen.Show), new[]
            {
                typeof(Trader),
                typeof(Profile),
                typeof(InventoryController),
                typeof(ETradeMode),
                typeof(ItemUiContext),
                typeof(QuestController),
#if SPT50
                typeof(Il2CppSystem.Collections.Generic.IEnumerable<Trader>),
                typeof(Il2CppSystem.Threading.Tasks.Task<IResult>),
                typeof(bool)
#else
                typeof(IEnumerable<Trader>)
#endif
            });
        }

        [PatchPostfix]
        private static void Postfix(TraderDealScreen __instance)
        {
            try
            {
                TraderSearchController controller = __instance.GetComponent<TraderSearchController>();
                if (controller == null)
                {
                    controller = __instance.gameObject.AddComponent<TraderSearchController>();
                }
                controller.OnTraderScreenShown(__instance._traderGridView, __instance._updateAssort, __instance._allItemsTab);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError("TraderSearch: failed to set up the search field in TraderDealScreen.Show: " + ex);
            }
        }
    }
}
