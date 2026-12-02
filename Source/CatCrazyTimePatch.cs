using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: On 1.5, JobDriver_CrazyTime.MakeNewToils always rolls num = Rand.RangeInclusive(3, 8)
    /// even after ExposeData restored num from a save. On load SetupToils rebuilds toils with a
    /// new count while curToilIndex still points at the saved progress →
    /// "tried to get CurToil with curToilIndex=N but only has N toils". On 1.6, Core_SK already
    /// rolls only when num is 0; leftover is SetupToils clamp for already-broken saves.
    ///
    /// Fix: Postfix MakeNewToils - on resume (num &gt; 0) replace __result before enumeration so
    /// saved num is kept; fresh jobs (num &lt;= 0) leave the vanilla iterator to roll num.
    /// Postfix SetupToils clamps curToilIndex for already-corrupted saves. On 1.6 the feature
    /// sits under Obsolete (default off). The postfix takes JobDriver and reads num and
    /// CrazyTime by name. Naming JobDriver_CrazyTime on that method makes Core SK GetMethods
    /// throw while clearing the world after the type is removed.
    ///
    /// Проблема: На 1.5 JobDriver_CrazyTime.MakeNewToils всегда бросает num = Rand.RangeInclusive(3, 8)
    /// даже после того, как ExposeData восстановил num из сейва. При load SetupToils пересобирает
    /// toils с новым числом, а curToilIndex всё ещё указывает на сохранённый прогресс →
    /// "tried to get CurToil with curToilIndex=N but only has N toils". На 1.6 Core_SK уже
    /// бросает только при num = 0; остаётся clamp SetupToils для уже битых сейвов.
    ///
    /// Исправление: Postfix MakeNewToils - при resume (num &gt; 0) подменить __result до
    /// перечисления, сохранив num из сейва; новые job (num &lt;= 0) оставляют vanilla iterator.
    /// Postfix SetupToils ограничивает curToilIndex для уже битых сейвов. На 1.6 фича в
    /// «Устаревших» (по умолчанию выкл.). Постфикс принимает JobDriver и читает num и
    /// CrazyTime по имени. Имя JobDriver_CrazyTime в этом методе заставляет Core SK GetMethods
    /// бросать исключение при очистке мира, когда типа уже нет.
    /// </summary>
    public static class CatCrazyTimeFeatures
    {
        const string DriverTypeName = "SK.JobDriver_CrazyTime";

        internal static Type DriverType;
        internal static FieldInfo NumField;
        internal static MethodInfo CrazyTimeMethod;

        public static void Apply(Harmony harmony)
        {
            Type type = AccessTools.TypeByName(DriverTypeName);
            if (type == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.CatCrazyTime,
                    "Cat Crazy Time Fix",
                    FeatureAvailability.CoreSk);
                return;
            }

            DriverType = type;
            NumField = AccessTools.Field(type, "num");
            CrazyTimeMethod = AccessTools.Method(type, "CrazyTime");
            if (NumField == null || CrazyTimeMethod == null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CatCrazyTime,
                    "Cat Crazy Time Fix",
                    "SK.JobDriver_CrazyTime is missing num or CrazyTime.");
                return;
            }

            ApplyWhenCoreSkPresent(harmony);
        }

        internal static bool IsCrazyTimeDriver(JobDriver driver)
        {
            return DriverType != null && DriverType.IsInstanceOfType(driver);
        }

        internal static int ReadNum(JobDriver driver)
        {
            object value = NumField?.GetValue(driver);
            return value is int num ? num : 0;
        }

        /// <summary>
        /// Harmony hooks for JobDriver_CrazyTime. Called only after that type has loaded.
        ///
        /// Хуки Harmony для JobDriver_CrazyTime. Вызывается только после загрузки этого типа.
        /// </summary>
        static void ApplyWhenCoreSkPresent(Harmony harmony)
        {
            try
            {
                MethodBase makeNewToils = AccessTools.Method(DriverType, "MakeNewToils");
                if (makeNewToils == null)
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.CatCrazyTime,
                        "Cat Crazy Time Fix",
                        "SK.JobDriver_CrazyTime.MakeNewToils was not found.");
                    return;
                }

                harmony.Patch(
                    makeNewToils,
                    postfix: new HarmonyMethod(
                        typeof(JobDriver_CrazyTime_MakeNewToils_Patch),
                        nameof(JobDriver_CrazyTime_MakeNewToils_Patch.Postfix)));

                MethodBase setupToils = AccessTools.Method(typeof(JobDriver), "SetupToils");
                if (setupToils != null)
                {
                    harmony.Patch(
                        setupToils,
                        postfix: new HarmonyMethod(
                            typeof(JobDriver_SetupToils_CrazyTimeClamp_Patch),
                            nameof(JobDriver_SetupToils_CrazyTimeClamp_Patch.Postfix)));
                }

                Log.Message(
                    $"[CatCrazyTimePatch] Loaded (verbose logging {(KebabTweaksSettings.CatCrazyTimeEnableLogging ? "ON" : "OFF")}). " +
                    "Enable logging in mod settings for toil-count / index clamp details.");
            }
            catch (Exception ex)
            {
                Log.Error("[CatCrazyTimePatch] Failed to apply patches: " + ex);
            }
        }
    }

    [HarmonyPatch]
    [HarmonyPriority(Priority.Last)]
    internal static class JobDriver_CrazyTime_MakeNewToils_Patch
    {
        public static void Postfix(JobDriver __instance, ref IEnumerable<Toil> __result)
        {
            if (!KebabTweaksSettings.IsCatCrazyTimeEnabled())
            {
                return;
            }

            if (!CatCrazyTimeFeatures.IsCrazyTimeDriver(__instance))
            {
                return;
            }

            int num = CatCrazyTimeFeatures.ReadNum(__instance);
            if (num <= 0)
            {
                CatCrazyTimePatchLog.Message(
                    $"[CatCrazyTimePatch] {__instance.pawn?.LabelShort}: new CrazyTime job, using vanilla num roll.");
                return;
            }

            CatCrazyTimePatchLog.Message(
                $"[CatCrazyTimePatch] {__instance.pawn?.LabelShort}: resume CrazyTime, keeping num={num}.");
            __result = EnumerateToils(__instance, num);
        }

        private static IEnumerable<Toil> EnumerateToils(JobDriver driver, int count)
        {
            for (int i = 0; i < count; i++)
            {
                yield return CatCrazyTimeFeatures.CrazyTimeMethod.Invoke(driver, null) as Toil;
            }
        }
    }

    internal static class JobDriver_SetupToils_CrazyTimeClamp_Patch
    {
        private static readonly FieldInfo ToilsField =
            AccessTools.Field(typeof(JobDriver), "toils");

        private static readonly FieldInfo CurToilIndexField =
            AccessTools.Field(typeof(JobDriver), "curToilIndex");

        public static void Postfix(JobDriver __instance)
        {
            if (!KebabTweaksSettings.IsCatCrazyTimeEnabled())
            {
                return;
            }

            if (!CatCrazyTimeFeatures.IsCrazyTimeDriver(__instance))
            {
                return;
            }

            if (ToilsField == null || CurToilIndexField == null)
            {
                return;
            }

            var toils = ToilsField.GetValue(__instance) as List<Toil>;
            if (toils == null || toils.Count == 0)
            {
                return;
            }

            int index = (int)CurToilIndexField.GetValue(__instance);
            if (index < toils.Count)
            {
                return;
            }

            int clamped = toils.Count - 1;
            CurToilIndexField.SetValue(__instance, clamped);
            CatCrazyTimePatchLog.Message(
                $"[CatCrazyTimePatch] {__instance.pawn?.LabelShort}: clamped curToilIndex {index} -> {clamped} " +
                $"(num={CatCrazyTimeFeatures.ReadNum(__instance)}, toils={toils.Count}).");
        }
    }

    internal static class CatCrazyTimePatchLog
    {
        public static void Message(string text)
        {
            if (KebabTweaksSettings.CatCrazyTimeEnableLogging)
            {
                Log.Message(text);
            }
        }
    }
}
