using System.Collections.Generic;
using System.Linq;
using LudeonTK;
using RimWorld;
using Verse;

namespace AutoExciseCarcinoma
{
    public static class DebugActions
    {
        [DebugAction("Pawns", "Give carcinoma (with letter)", actionType = DebugActionType.ToolMapForPawns, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void GiveCarcinomaWithLetter(Pawn pawn)
        {
            if (pawn == null || pawn.Dead || pawn.health?.hediffSet == null)
            {
                return;
            }

            HediffDef carcinomaDef = DefDatabase<HediffDef>.GetNamedSilentFail("Carcinoma");
            RecipeDef exciseRecipe = DefDatabase<RecipeDef>.GetNamedSilentFail("ExciseCarcinoma");
            if (carcinomaDef == null || exciseRecipe == null)
            {
                return;
            }

            List<BodyPartRecord> candidateParts = pawn.health.hediffSet.GetNotMissingParts()
                .Where(p => p.def != null && !p.def.conceptual && p.coverageAbs > 0f)
                .ToList();

            if (candidateParts.Count == 0)
            {
                return;
            }

            BodyPartRecord targetPart = candidateParts.RandomElement();
            Hediff hediff = HediffMaker.MakeHediff(carcinomaDef, pawn, targetPart);
            pawn.health.AddHediff(hediff, targetPart);

            string label = carcinomaDef.LabelCap;
            string text = $"{pawn.LabelShortCap}: {carcinomaDef.LabelCap} ({targetPart.LabelCap})";

            Find.LetterStack.ReceiveLetter(label, text, LetterDefOf.NegativeEvent, pawn);
        }
    }
}
