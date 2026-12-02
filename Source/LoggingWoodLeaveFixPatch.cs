using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: Raid Extension JobGiverTakeWoodExit hauls a thing only when its thing
    /// categories contain ResourcesRaw and its stuff categories contain Woody. HSK logs
    /// are thing category Wooden and stuff category WoodLogs, so the job stays empty and
    /// the loggers walk off. The chopped logs stay on the ground.
    ///
    /// Fix: A postfix fills SrTakeWoodExit for a reachable Wooden and WoodLogs stack when
    /// that job is empty, the pawn is not in dangerous combat, and an exit cell exists.
    /// Search radius 50, extra stacks of the same def within 40, and the carry count are
    /// the same limits as that giver. Planks are not taken. No Raid Extension type is named
    /// in a signature. At startup the giver, its Job return and Pawn argument, the job def,
    /// the two categories, and the vanilla calls this hook uses are resolved by name.
    /// CanReserve, CanReserveAndReach, and NormalMaxDanger are extensions, so they are
    /// resolved on ReservationUtility and DangerUtility. Any miss skips the hook. Leftover
    /// when SK.RaidExtensionLoggingWoodPatches already contains
    /// the giver name, Wooden, WoodLogs, and SrTakeWoodExit. Raid Extension absent stays current.
    ///
    /// Проблема: JobGiverTakeWoodExit из Raid Extension берёт вещь только если в категориях
    /// вещи есть ResourcesRaw, а в категориях материала есть Woody. Брёвна HSK лежат в
    /// категории вещи Wooden и категории материала WoodLogs, поэтому работа пустая и
    /// лесорубы уходят. Нарубленные брёвна остаются на земле.
    ///
    /// Исправление: постфикс заполняет SrTakeWoodExit для досягаемого стака Wooden и WoodLogs,
    /// когда эта работа пустая, пешка не в опасном бою и есть клетка выхода. Радиус поиска 50,
    /// соседние стаки того же дефа в пределах 40 и число переноски - те же пределы, что у
    /// этого giver. Доски не берутся. Тип Raid Extension в сигнатуре не назван. На старте по
    /// имени ищутся giver, возврат Job и аргумент Pawn, деф работы, обе категории и ванильные
    /// вызовы, которыми пользуется хук. CanReserve, CanReserveAndReach и NormalMaxDanger -
    /// расширения, поэтому они ищутся у ReservationUtility и DangerUtility. Любой промах
    /// пропускает хук. Leftover, если
    /// SK.RaidExtensionLoggingWoodPatches уже содержит имя giver, Wooden, WoodLogs и
    /// SrTakeWoodExit. Без Raid Extension фикс остаётся актуальным.
    /// </summary>
    public static class LoggingWoodLeaveFixFeatures
    {
        const string PackageId = "SR.ModRimworld.RaidExtension";
        const string GiverTypeName = "SR.ModRimWorld.RaidExtension.JobGiverTakeWoodExit";
        const string FeatureName = "Logging Wood Leave Fix";
        const float MaxSearchDist = 50f;
        const float StackRadius = 40f;

        static ThingCategoryDef wooden;
        static StuffCategoryDef woodLogs;
        static bool postfixFailed;

        /// <summary>
        /// Veils the row when Raid Extension or the haul giver is absent, and when a call
        /// this hook needs is missing or has the wrong shape.
        ///
        /// Вешает вуаль, если нет Raid Extension или giver уноса, и если нужного вызова нет
        /// или у него не та форма.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(PackageId) || AccessTools.TypeByName(GiverTypeName) == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.LoggingWoodLeave,
                    FeatureName,
                    "Raid Extension (SR.ModRimworld.RaidExtension)");
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.LoggingWoodLeave,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the haul postfix when every dependent call is present.
        ///
        /// Ставит постфикс уноса, когда все зависимые вызовы на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                string missing = MissingRequirement();
                if (missing != null)
                {
                    NoteIfMissing();
                    return;
                }

                MethodInfo method = FindTryGiveJob();
                wooden = DefDatabase<ThingCategoryDef>.GetNamedSilentFail("Wooden");
                woodLogs = DefDatabase<StuffCategoryDef>.GetNamedSilentFail("WoodLogs");
                harmony.Patch(
                    method,
                    postfix: new HarmonyMethod(typeof(LoggingWoodLeaveFixFeatures), nameof(Postfix)));
                Log.Message("[HSK kebab tweaks] Logging Wood Leave Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.LoggingWoodLeave,
                    FeatureName,
                    "the haul hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Logging Wood Leave Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Gives an empty take-wood job a log stack. A failed check leaves the original job.
        ///
        /// Подставляет стак брёвен в пустую работу уноса. Сбой проверки оставляет исходную работу.
        /// </summary>
        static void Postfix(Pawn pawn, ref Job __result)
        {
            if (!KebabTweaksSettings.IsLoggingWoodLeaveFixEnabled() || __result != null)
            {
                return;
            }

            try
            {
                if (pawn == null || pawn.Map == null || GenAI.InDangerousCombat(pawn))
                {
                    return;
                }

                if (!RCellFinder.TryFindBestExitSpot(pawn, out IntVec3 spot))
                {
                    return;
                }

                Thing log = FindLog(pawn);
                if (log == null)
                {
                    return;
                }

                JobDef jobDef = DefDatabase<JobDef>.GetNamedSilentFail("SrTakeWoodExit");
                if (jobDef == null)
                {
                    return;
                }

                float volume = log.def.VolumePerUnit;
                if (volume <= 0f)
                {
                    return;
                }

                Job job = JobMaker.MakeJob(jobDef);
                job.targetA = log;
                job.targetB = spot;
                job.count = Mathf.Min(
                    log.stackCount,
                    (int)(pawn.GetStatValue(StatDefOf.CarryingCapacity) / volume));
                foreach (Thing other in GenRadial.RadialDistinctThingsAround(log.Position, log.Map, StackRadius, true))
                {
                    if (other == null || other.def != log.def || other == log)
                    {
                        continue;
                    }

                    if (pawn.CanReserveAndReach(other, PathEndMode.ClosestTouch, pawn.NormalMaxDanger()))
                    {
                        job.GetTargetQueue(TargetIndex.A).Add(other);
                    }
                }

                __result = job;
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Warning("[HSK kebab tweaks] Logging Wood Leave Fix stopped after a failed haul check: " + e.GetType().Name);
                }
            }
        }

        /// <summary>
        /// Closest reserved log the pawn can carry off the map.
        ///
        /// Ближайшее зарезервированное бревно, которое пешка может унести с карты.
        /// </summary>
        static Thing FindLog(Pawn pawn)
        {
            Map map = pawn.Map;
            if (pawn.health == null || pawn.health.capacities == null ||
                !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
            {
                return null;
            }

            if (map.reachability == null ||
                !map.reachability.CanReachMapEdge(pawn.Position, TraverseParms.For(pawn)))
            {
                return null;
            }

            return GenClosest.ClosestThing_Regionwise_ReachablePrioritized(
                pawn.Position,
                map,
                ThingRequest.ForGroup(ThingRequestGroup.HaulableEverOrMinifiable),
                PathEndMode.ClosestTouch,
                TraverseParms.For(TraverseMode.NoPassClosedDoors),
                MaxSearchDist,
                thing => thing != null && pawn.CanReserve(thing) && IsLog(thing),
                StealAIUtility.GetValue);
        }

        /// <summary>
        /// True for a raw HSK log. Planks are a different category and stay.
        ///
        /// True для сырого бревна HSK. Доски в другой категории и остаются.
        /// </summary>
        static bool IsLog(Thing thing)
        {
            ThingDef def = thing == null ? null : thing.def;
            if (wooden == null || woodLogs == null || def == null ||
                def.thingCategories == null || def.stuffProps == null || def.stuffProps.categories == null)
            {
                return false;
            }

            return def.thingCategories.Contains(wooden) && def.stuffProps.categories.Contains(woodLogs);
        }

        static string MissingRequirement()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                return "Raid Extension (SR.ModRimworld.RaidExtension) is not active.";
            }

            MethodInfo giver = FindTryGiveJob();
            if (giver == null)
            {
                return "JobGiverTakeWoodExit.TryGiveJob was not found, or it does not return Job and take a Pawn.";
            }

            if (DefDatabase<ThingCategoryDef>.GetNamedSilentFail("Wooden") == null)
            {
                return "Thing category Wooden was not found.";
            }

            if (DefDatabase<StuffCategoryDef>.GetNamedSilentFail("WoodLogs") == null)
            {
                return "Stuff category WoodLogs was not found.";
            }

            if (DefDatabase<JobDef>.GetNamedSilentFail("SrTakeWoodExit") == null)
            {
                return "Job SrTakeWoodExit was not found.";
            }

            string call = MissingCall();
            if (call != null)
            {
                return call + " was not found.";
            }

            return null;
        }

        static MethodInfo FindTryGiveJob()
        {
            Type giver = AccessTools.TypeByName(GiverTypeName);
            if (giver == null)
            {
                return null;
            }

            MethodInfo method = AccessTools.Method(giver, "TryGiveJob");
            if (method == null || method.ReturnType != typeof(Job))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 1 || parameters[0].ParameterType != typeof(Pawn))
            {
                return null;
            }

            return method;
        }

        static string MissingCall()
        {
            if (AccessTools.Method(typeof(GenAI), nameof(GenAI.InDangerousCombat), new[] { typeof(Pawn) }) == null)
            {
                return "GenAI.InDangerousCombat";
            }

            if (!HasParameters(typeof(RCellFinder), "TryFindBestExitSpot", typeof(bool), typeof(Pawn), typeof(IntVec3).MakeByRefType()))
            {
                return "RCellFinder.TryFindBestExitSpot";
            }

            if (!HasParameters(
                typeof(GenClosest),
                "ClosestThing_Regionwise_ReachablePrioritized",
                typeof(Thing),
                typeof(IntVec3),
                typeof(Map),
                typeof(ThingRequest),
                typeof(PathEndMode),
                typeof(TraverseParms),
                typeof(float)))
            {
                return "GenClosest.ClosestThing_Regionwise_ReachablePrioritized";
            }

            if (AccessTools.Method(typeof(StealAIUtility), nameof(StealAIUtility.GetValue), new[] { typeof(Thing) }) == null)
            {
                return "StealAIUtility.GetValue";
            }

            if (!HasParameters(
                typeof(GenRadial),
                "RadialDistinctThingsAround",
                null,
                typeof(IntVec3),
                typeof(Map),
                typeof(float),
                typeof(bool)))
            {
                return "GenRadial.RadialDistinctThingsAround";
            }

            if (!HasParameters(typeof(JobMaker), "MakeJob", typeof(Job), typeof(JobDef)))
            {
                return "JobMaker.MakeJob";
            }

            if (!HasParameters(
                typeof(ReservationUtility),
                "CanReserve",
                typeof(bool),
                typeof(Pawn),
                typeof(LocalTargetInfo)))
            {
                return "ReservationUtility.CanReserve";
            }

            if (!HasParameters(
                typeof(ReservationUtility),
                "CanReserveAndReach",
                typeof(bool),
                typeof(Pawn),
                typeof(LocalTargetInfo),
                typeof(PathEndMode),
                typeof(Danger)))
            {
                return "ReservationUtility.CanReserveAndReach";
            }

            if (AccessTools.Method(typeof(DangerUtility), "NormalMaxDanger", new[] { typeof(Pawn) }) == null)
            {
                return "DangerUtility.NormalMaxDanger";
            }

            if (!HasParameters(typeof(Reachability), "CanReachMapEdge", typeof(bool), typeof(IntVec3), typeof(TraverseParms)))
            {
                return "Reachability.CanReachMapEdge";
            }

            if (!HasParameters(typeof(TraverseParms), "For", typeof(TraverseParms), typeof(Pawn)))
            {
                return "TraverseParms.For";
            }

            if (!HasParameters(typeof(TraverseParms), "For", typeof(TraverseParms), typeof(TraverseMode)))
            {
                return "TraverseParms.For";
            }

            if (!HasParameters(typeof(PawnCapacitiesHandler), "CapableOf", typeof(bool), typeof(PawnCapacityDef)))
            {
                return "PawnCapacitiesHandler.CapableOf";
            }

            if (AccessTools.Property(typeof(ThingDef), "VolumePerUnit") == null)
            {
                return "ThingDef.VolumePerUnit";
            }

            return null;
        }

        /// <summary>
        /// True when a declared method returns returnType and its parameters start with the given types.
        /// A null returnType skips that check. Extra parameters after the prefix are allowed.
        ///
        /// True, если объявленный метод возвращает returnType и его параметры начинаются с данных типов.
        /// null вместо возврата эту проверку пропускает. Лишние параметры после префикса допустимы.
        /// </summary>
        static bool HasParameters(Type type, string name, Type returnType, params Type[] prefix)
        {
            if (type == null || name == null)
            {
                return false;
            }

            MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];
                if (method.Name != name)
                {
                    continue;
                }

                if (returnType != null && method.ReturnType != returnType)
                {
                    continue;
                }

                ParameterInfo[] parameters = method.GetParameters();
                if (prefix != null && parameters.Length < prefix.Length)
                {
                    continue;
                }

                bool match = true;
                for (int p = 0; prefix != null && p < prefix.Length; p++)
                {
                    if (parameters[p].ParameterType != prefix[p])
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
