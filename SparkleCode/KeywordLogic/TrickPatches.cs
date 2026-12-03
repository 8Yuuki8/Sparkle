using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;

namespace Sparkle.SparkleCode.KeywordLogic;

public class TrickPatches
{
    [HarmonyPatch]
    internal static class TemporaryTrickCleanupPatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(CombatManager), "EndPlayerTurnPhaseTwoInternal", Type.EmptyTypes);
        }

        [HarmonyPrefix]
        private static void BeforePlayerTurnCleanup()
        {
            TemporaryTrick.Clear();
        }
    }
}