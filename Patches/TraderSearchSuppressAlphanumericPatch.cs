using System.Reflection;
using EFT.InputSystem;
using HarmonyLib;
#if SPT50
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using UnityEngine;

namespace TraderSearch.Patches
{
    internal class TraderSearchSuppressAlphanumericPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(InputKey), nameof(InputKey.Update));
        }

        [PatchPrefix]
        private static bool Prefix(InputKey __instance)
        {
            if (!SearchFieldController.AnyInputFocused)
            {
                return true;
            }
            if (__instance.Key < KeyCode.Alpha0 || __instance.Key > KeyCode.Tilde)
            {
                return true;
            }
#if SPT50
            __instance.Press = __instance.Press == EKeyPress.Down || __instance.Press == EKeyPress.Hold ? EKeyPress.Up : EKeyPress.None;
#else
            __instance.Press = InputManager.UpdateInputMatrix[0, (int)__instance.Press];
#endif
            return false;
        }
    }
}
