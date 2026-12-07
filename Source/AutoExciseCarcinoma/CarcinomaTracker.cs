using AutoExciseCarcinoma.Compatibility;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace AutoExciseCarcinoma
{
    [HarmonyPatch(typeof(LetterStack), nameof(LetterStack.ReceiveLetter),
        new[] { typeof(Letter), typeof(string), typeof(int), typeof(bool) })]
    public static class Patch_LetterStack_ReceiveLetter
    {
        public static void Postfix(Letter let)
        {
            if (let?.lookTargets?.targets == null)
            {
                return;
            }

            AutoExciseCarcinomaSettings settings = AutoExciseCarcinomaMod.Settings;
            if (settings == null)
            {
                return;
            }

            RecipeDef exciseRecipe = DefDatabase<RecipeDef>.GetNamedSilentFail("ExciseCarcinoma");
            if (exciseRecipe == null)
            {
                return;
            }

            foreach (GlobalTargetInfo target in let.lookTargets.targets)
            {
                if (target.Thing is Pawn pawn)
                {
                    TryScheduleCarcinomaExcision(pawn, exciseRecipe, settings);
                }
            }
        }

        private static void TryScheduleCarcinomaExcision(
            Pawn pawn,
            RecipeDef exciseRecipe,
            AutoExciseCarcinomaSettings settings)
        {
            if (pawn == null || pawn.Dead || pawn.health?.hediffSet == null || pawn.BillStack == null)
            {
                return;
            }

            if (!IsPawnCategoryAllowed(pawn, settings))
            {
                return;
            }

            List<Hediff> carcinomas = pawn.health.hediffSet.hediffs
                .Where(h => h?.def != null && h.def.defName == "Carcinoma" && h.Part != null)
                .ToList();

            if (carcinomas.Count == 0)
            {
                return;
            }

            IEnumerable<BodyPartRecord> validParts = exciseRecipe.Worker.GetPartsToApplyOn(pawn, exciseRecipe);
            HashSet<BodyPartRecord> validPartSet = new HashSet<BodyPartRecord>(validParts);

            bool scheduledAny = false;

            foreach (Hediff carcinoma in carcinomas)
            {
                BodyPartRecord targetPart = carcinoma.Part;
                if (!validPartSet.Contains(targetPart))
                {
                    continue;
                }

                bool alreadyScheduled = pawn.BillStack.Bills.Any(b =>
                    b is Bill_Medical medBill &&
                    medBill.recipe == exciseRecipe &&
                    medBill.Part == targetPart);

                if (alreadyScheduled)
                {
                    continue;
                }

                Bill_Medical bill = new Bill_Medical(exciseRecipe, null);
                pawn.BillStack.AddBill(bill);
                bill.Part = targetPart;
                scheduledAny = true;
            }

            if (scheduledAny && settings.useBestMedicine)
            {
                SmartMedicine.EnableBestMedicineForSurgery(pawn);
            }
        }

        private static bool IsPawnCategoryAllowed(Pawn pawn, AutoExciseCarcinomaSettings settings)
        {
            if (pawn.IsPrisonerOfColony)
            {
                return settings.includePrisoners;
            }

            if (pawn.IsSlaveOfColony)
            {
                return settings.includeSlaves;
            }

            if (pawn.IsColonist)
            {
                return settings.includeColonists;
            }

            if (pawn.RaceProps?.Animal == true && pawn.Faction == Faction.OfPlayer)
            {
                return settings.includeAnimals;
            }

            return false;
        }
    }
}
