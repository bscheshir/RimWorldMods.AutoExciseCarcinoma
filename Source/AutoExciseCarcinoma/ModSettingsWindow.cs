using AutoExciseCarcinoma.Compatibility;
using UnityEngine;
using Verse;

namespace AutoExciseCarcinoma
{
    public static class ModSettingsWindow
    {
        public static void Draw(Rect inRect, AutoExciseCarcinomaSettings settings)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.CheckboxLabeled(
                "AEC_Setting_IncludeColonists".Translate(),
                ref settings.includeColonists,
                "AEC_Setting_IncludeColonists_Desc".Translate());

            listing.CheckboxLabeled(
                "AEC_Setting_IncludePrisoners".Translate(),
                ref settings.includePrisoners,
                "AEC_Setting_IncludePrisoners_Desc".Translate());

            listing.CheckboxLabeled(
                "AEC_Setting_IncludeSlaves".Translate(),
                ref settings.includeSlaves,
                "AEC_Setting_IncludeSlaves_Desc".Translate());

            listing.CheckboxLabeled(
                "AEC_Setting_IncludeAnimals".Translate(),
                ref settings.includeAnimals,
                "AEC_Setting_IncludeAnimals_Desc".Translate());

            if (SmartMedicine.IsActive)
            {
                listing.GapLine();

                listing.CheckboxLabeled(
                    "AEC_Setting_UseBestMedicine".Translate(),
                    ref settings.useBestMedicine,
                    "AEC_Setting_UseBestMedicine_Desc".Translate());
            }

            listing.End();
        }
    }
}
