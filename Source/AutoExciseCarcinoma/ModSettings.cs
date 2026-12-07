using Verse;

namespace AutoExciseCarcinoma
{
    public sealed class AutoExciseCarcinomaSettings : ModSettings
    {
        public const bool DefaultIncludeColonists = true;
        public const bool DefaultIncludePrisoners = true;
        public const bool DefaultIncludeSlaves = true;
        public const bool DefaultIncludeAnimals = true;
        public const bool DefaultUseBestMedicine = true;

        public bool includeColonists = DefaultIncludeColonists;
        public bool includePrisoners = DefaultIncludePrisoners;
        public bool includeSlaves = DefaultIncludeSlaves;
        public bool includeAnimals = DefaultIncludeAnimals;
        public bool useBestMedicine = DefaultUseBestMedicine;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref includeColonists, "includeColonists", DefaultIncludeColonists);
            Scribe_Values.Look(ref includePrisoners, "includePrisoners", DefaultIncludePrisoners);
            Scribe_Values.Look(ref includeSlaves, "includeSlaves", DefaultIncludeSlaves);
            Scribe_Values.Look(ref includeAnimals, "includeAnimals", DefaultIncludeAnimals);
            Scribe_Values.Look(ref useBestMedicine, "useBestMedicine", DefaultUseBestMedicine);
            base.ExposeData();
        }
    }
}
