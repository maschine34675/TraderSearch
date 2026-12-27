using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif

namespace TraderSearch.Patches
{
    internal class TraderSearchHandbookFilterPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(HandbookFilterPanel), nameof(HandbookFilterPanel.GetFilteredItems));
        }

        [PatchPostfix]
#if SPT50
        private static void Postfix(HandbookFilterPanel __instance, ref Il2CppSystem.Collections.Generic.IEnumerable<Item> __result)
#else
        private static void Postfix(HandbookFilterPanel __instance, ref IEnumerable<Item> __result)
#endif
        {
            if (!TraderSearchController.IsSearchFilterActive(__instance))
            {
                return;
            }
#if SPT50
            var matches = new Il2CppSystem.Collections.Generic.List<Item>();
            foreach (Item item in __result)
            {
                if (TraderSearchController.Matches(item))
                {
                    matches.Add(item);
                }
            }
            __result = matches.Cast<Il2CppSystem.Collections.Generic.IEnumerable<Item>>();
#else
            __result = __result.Where(TraderSearchController.Matches).ToList();
#endif
        }
    }
}
