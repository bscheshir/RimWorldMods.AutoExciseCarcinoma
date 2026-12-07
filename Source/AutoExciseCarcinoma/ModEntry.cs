using System.Reflection;
using AutoExciseCarcinoma.Compatibility;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace AutoExciseCarcinoma
{
    public sealed class AutoExciseCarcinomaMod : Mod
    {
        public static AutoExciseCarcinomaSettings Settings { get; private set; }

        public AutoExciseCarcinomaMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AutoExciseCarcinomaSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            ModSettingsWindow.Draw(inRect, Settings);
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "AEC_SettingsCategory".Translate();
        }
    }

    [StaticConstructorOnStartup]
    public static class HarmonyInitializer
    {
        static HarmonyInitializer()
        {
            Harmony harmony = new Harmony("BSCheshir.AutoExciseCarcinoma");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            SmartMedicine.HandlePatch();
        }
    }
}
