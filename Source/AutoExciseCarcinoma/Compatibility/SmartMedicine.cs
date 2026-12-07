using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace AutoExciseCarcinoma.Compatibility
{
    public static class SmartMedicine
    {
        private const string ModPackageSuffix = ".smartmedicine";

        private static MethodInfo getMethod;
        private static MethodInfo setMethod;

        public static bool IsActive => getMethod != null && setMethod != null;

        public static void HandlePatch()
        {
            if (!LoadedModManager.RunningModsListForReading.Any(m =>
                m.PackageId.EndsWith(ModPackageSuffix, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            Type compType = AccessTools.TypeByName("SmartMedicine.SurgeryUnlimited.SurgeryUnlimitedGameComponent");
            if (compType == null)
            {
                Log.Warning("AEC_Log_SmartMedicineMethodNotFound".Translate());
                return;
            }

            getMethod = AccessTools.Method(compType, "Get");
            setMethod = AccessTools.Method(compType, "Set", new[] { typeof(Pawn), typeof(bool) });

            if (getMethod == null || setMethod == null)
            {
                getMethod = null;
                setMethod = null;
                Log.Warning("AEC_Log_SmartMedicineMethodNotFound".Translate());
            }
        }

        public static void EnableBestMedicineForSurgery(Pawn pawn)
        {
            if (!IsActive || pawn == null)
            {
                return;
            }

            object comp = getMethod.Invoke(null, null);
            if (comp != null)
            {
                setMethod.Invoke(comp, new object[] { pawn, true });
            }
        }
    }
}
