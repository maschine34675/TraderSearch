using System;
using System.Reflection;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.UI.Ragfair;
using HarmonyLib;
#if SPT50
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif

namespace TraderSearch.Patches
{
    internal class TraderSearchAddOfferShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(AddOfferWindow), nameof(AddOfferWindow.Show), new[]
            {
                typeof(InventoryController),
#if SPT50
                typeof(Il2CppReferenceArray<CompoundItem>),
#else
                typeof(CompoundItem[]),
#endif
                typeof(RagFair),
                typeof(Handbook),
                typeof(ItemUiContext),
                typeof(WeaponPreviewPool),
                typeof(Item)
            });
        }

        [PatchPostfix]
#if SPT50
        private static void Postfix(AddOfferWindow __instance)
        {
            NewOfferItemContext ____itemContext = __instance._itemContext;
            InventoryController ____inventoryController = __instance._inventoryController;
            ItemUiContext ____itemUiContext = __instance._itemUiContext;
#else
        private static void Postfix(AddOfferWindow __instance, NewOfferItemContext ____itemContext, InventoryController ____inventoryController, ItemUiContext ____itemUiContext)
        {
#endif
            try
            {
                AddOfferSearchController controller = __instance.GetComponent<AddOfferSearchController>();
                if (controller == null)
                {
                    controller = __instance.gameObject.AddComponent<AddOfferSearchController>();
                }
                controller.OnAddOfferWindowShown(__instance, ____itemContext, ____inventoryController, ____itemUiContext);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError("TraderSearch: failed to set up the search field in AddOfferWindow.Show: " + ex);
            }
        }
    }
}
