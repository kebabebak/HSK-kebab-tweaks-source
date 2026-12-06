using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: SK.WorkGiver_FishingPier.JobOnThing returns TakeInventory for FishingBait when the
    /// pier allows bait and the pawn holds fewer than the attract count. That job does not record
    /// a hold. A non-default Combat Extended loadout then drops the undefined stack on the pawn
    /// cell, the count falls under the threshold, and the giver takes the same stack again.
    ///
    /// Fix: A postfix calls Notify_HoldTrackerItem with the job count after that TakeInventory is
    /// built. The default loadout returns inside that method. The hook is installed only when
    /// Core SK and Combat Extended are active, JobOnThing still returns Job for a Pawn, a Thing,
    /// and a bool, still calls MakeJob and get_FishingBaitDef, still loads TakeInventory, and does
    /// not already call Notify_HoldTrackerItem, and that method is still a public static void
    /// (Pawn, Thing, int). Any miss leaves the method unchanged. No Core SK or Combat Extended
    /// type is named in a signature.
    ///
    /// Проблема: SK.WorkGiver_FishingPier.JobOnThing возвращает TakeInventory для FishingBait, когда
    /// пирс разрешает наживку, а у пешки её меньше порога приманки. Эта работа не пишет запас.
    /// Нестандартная выкладка Combat Extended тогда бросает неопределённую стопку на клетку пешки,
    /// число падает ниже порога, и giver снова берёт ту же стопку.
    ///
    /// Исправление: постфикс зовёт Notify_HoldTrackerItem с числом работы после сборки этого
    /// TakeInventory. Стандартная выкладка возвращается внутри того метода. Хук ставится, только
    /// когда активны Core SK и Combat Extended, JobOnThing всё ещё возвращает Job для Pawn, Thing
    /// и bool, всё ещё зовёт MakeJob и get_FishingBaitDef, всё ещё читает TakeInventory и ещё не
    /// зовёт Notify_HoldTrackerItem, а этот метод всё ещё public static void (Pawn, Thing, int).
    /// Любой промах оставляет метод как есть. Тип Core SK и Combat Extended в сигнатуре не назван.
    /// </summary>
    public static class FishingBaitPickupFixFeatures
    {
        const string CorePackageId = "skyarkhangel.HSK";
        const string CePackageId = "CETeam.CombatExtended";
        const string GiverTypeName = "SK.WorkGiver_FishingPier";
        const string BaitTypeName = "SK.Util_FishIndustry";
        const string HoldTypeName = "CombatExtended.Utility_HoldTracker";
        const string FeatureName = "Fishing Bait Pickup Fix";

        static MethodInfo notifyHold;
        static ThingDef baitDef;
        static bool postfixFailed;

        /// <summary>
        /// Veils the row when Core SK or Combat Extended is absent, and when a call this hook
        /// depends on is missing or the pier giver already records the hold.
        ///
        /// Вешает вуаль, если нет Core SK или Combat Extended, и если пропал вызов, от которого
        /// зависит хук, или giver пирса уже пишет запас.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(CorePackageId) || !ModsConfig.IsActive(CePackageId))
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.FishingBaitPickup,
                    FeatureName,
                    MissingMods());
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.FishingBaitPickup,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the hold postfix when every dependent call is present and the giver does not
        /// already record the hold.
        ///
        /// Ставит постфикс запаса, когда все зависимые вызовы на месте и giver ещё не пишет запас.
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

                harmony.Patch(
                    FindJobOnThing(),
                    postfix: new HarmonyMethod(
                        typeof(FishingBaitPickupFixFeatures),
                        nameof(JobOnThing_Postfix))
                    {
                        priority = Priority.Last
                    });
                Log.Message("[HSK kebab tweaks] Fishing Bait Pickup Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.FishingBaitPickup,
                    FeatureName,
                    "the fishing bait hold hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Fishing Bait Pickup Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Records a hold for the bait stack this giver just put on a TakeInventory job.
        /// A throw is logged once and leaves the job unchanged.
        ///
        /// Пишет запас для стопки наживки, которую этот giver только что положил в TakeInventory.
        /// Исключение пишется один раз и оставляет работу как есть.
        /// </summary>
        [HarmonyPriority(Priority.Last)]
        public static void JobOnThing_Postfix(Pawn pawn, Job __result)
        {
            if (!KebabTweaksSettings.IsFishingBaitPickupFixEnabled() ||
                pawn == null ||
                __result == null ||
                __result.def != JobDefOf.TakeInventory ||
                __result.count < 1 ||
                notifyHold == null ||
                baitDef == null)
            {
                return;
            }

            try
            {
                Thing bait = __result.targetA.Thing;
                if (bait == null || bait.def != baitDef)
                {
                    return;
                }

                notifyHold.Invoke(null, new object[] { pawn, bait, __result.count });
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Error("[HSK kebab tweaks] Fishing Bait Pickup Fix failed, leaving the job: " + e);
                }
            }
        }

        static string[] MissingMods()
        {
            int count = 0;
            if (!ModsConfig.IsActive(CorePackageId))
            {
                count++;
            }

            if (!ModsConfig.IsActive(CePackageId))
            {
                count++;
            }

            string[] missing = new string[count];
            int index = 0;
            if (!ModsConfig.IsActive(CorePackageId))
            {
                missing[index++] = FeatureAvailability.CoreSk;
            }

            if (!ModsConfig.IsActive(CePackageId))
            {
                missing[index] = "Combat Extended (CETeam.CombatExtended)";
            }

            return missing;
        }

        static string MissingRequirement()
        {
            if (!ModsConfig.IsActive(CorePackageId))
            {
                return FeatureAvailability.CoreSk + " is not active.";
            }

            if (!ModsConfig.IsActive(CePackageId))
            {
                return "Combat Extended (CETeam.CombatExtended) is not active.";
            }

            MethodInfo jobOnThing = FindJobOnThing();
            if (jobOnThing == null)
            {
                return "WorkGiver_FishingPier.JobOnThing was not found, or it does not return Job and take a Pawn, a Thing, and a bool.";
            }

            MethodInfo notify = FindNotify();
            if (notify == null)
            {
                return "Utility_HoldTracker.Notify_HoldTrackerItem was not found, or it is not a public static void (Pawn, Thing, int).";
            }

            PropertyInfo bait = FindBaitDef();
            if (bait == null)
            {
                return "Util_FishIndustry.FishingBaitDef was not found, or it is not a static ThingDef.";
            }

            ThingDef resolvedBait;
            try
            {
                resolvedBait = bait.GetValue(null) as ThingDef;
            }
            catch (Exception)
            {
                resolvedBait = null;
            }

            if (resolvedBait == null || resolvedBait.defName != "FishingBait")
            {
                return "Util_FishIndustry.FishingBaitDef did not resolve to FishingBait.";
            }

            if (!BodyCalls(jobOnThing, typeof(JobMaker).FullName, "MakeJob"))
            {
                return "JobMaker.MakeJob was not found in WorkGiver_FishingPier.JobOnThing.";
            }

            if (!BodyLoads(jobOnThing, typeof(JobDefOf).FullName, "TakeInventory"))
            {
                return "JobDefOf.TakeInventory was not found in WorkGiver_FishingPier.JobOnThing.";
            }

            if (!BodyCalls(jobOnThing, BaitTypeName, "get_FishingBaitDef"))
            {
                return "Util_FishIndustry.FishingBaitDef was not found in WorkGiver_FishingPier.JobOnThing.";
            }

            if (BodyCalls(jobOnThing, HoldTypeName, "Notify_HoldTrackerItem"))
            {
                return "WorkGiver_FishingPier.JobOnThing already calls Notify_HoldTrackerItem.";
            }

            notifyHold = notify;
            baitDef = resolvedBait;
            return null;
        }

        static MethodInfo FindJobOnThing()
        {
            Type giver = AccessTools.TypeByName(GiverTypeName);
            if (giver == null)
            {
                return null;
            }

            MethodInfo method = AccessTools.Method(
                giver,
                "JobOnThing",
                new[] { typeof(Pawn), typeof(Thing), typeof(bool) });
            if (method == null || method.IsStatic || method.ReturnType != typeof(Job))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 3 ||
                parameters[0].ParameterType != typeof(Pawn) ||
                parameters[1].ParameterType != typeof(Thing) ||
                parameters[2].ParameterType != typeof(bool))
            {
                return null;
            }

            return method;
        }

        static MethodInfo FindNotify()
        {
            Type hold = AccessTools.TypeByName(HoldTypeName);
            if (hold == null)
            {
                return null;
            }

            MethodInfo method = AccessTools.Method(
                hold,
                "Notify_HoldTrackerItem",
                new[] { typeof(Pawn), typeof(Thing), typeof(int) });
            if (method == null || !method.IsStatic || !method.IsPublic || method.ReturnType != typeof(void))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 3 ||
                parameters[0].ParameterType != typeof(Pawn) ||
                parameters[1].ParameterType != typeof(Thing) ||
                parameters[2].ParameterType != typeof(int))
            {
                return null;
            }

            return method;
        }

        static PropertyInfo FindBaitDef()
        {
            Type fish = AccessTools.TypeByName(BaitTypeName);
            if (fish == null)
            {
                return null;
            }

            PropertyInfo property = AccessTools.Property(fish, "FishingBaitDef");
            if (property == null || !property.CanRead || property.GetMethod == null || !property.GetMethod.IsStatic)
            {
                return null;
            }

            if (property.PropertyType != typeof(ThingDef))
            {
                return null;
            }

            return property;
        }

        static bool BodyCalls(MethodInfo method, string typeFullName, string memberName)
        {
            return BodyReferences(method, typeFullName, memberName, field: false);
        }

        static bool BodyLoads(MethodInfo method, string typeFullName, string memberName)
        {
            return BodyReferences(method, typeFullName, memberName, field: true);
        }

        /// <summary>
        /// True when the method body calls or loads memberName on the named type. An unreadable
        /// body is a miss.
        ///
        /// True, если тело метода зовёт или читает memberName у названного типа. Нечитаемое тело -
        /// промах.
        /// </summary>
        static bool BodyReferences(MethodInfo method, string typeFullName, string memberName, bool field)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || typeFullName == null || memberName == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (field)
                {
                    if (op != 0x7B && op != 0x7E)
                    {
                        continue;
                    }
                }
                else if (op != 0x28 && op != 0x6F)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    if (field)
                    {
                        FieldInfo resolved = module.ResolveField(token);
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return true;
                        }
                    }
                }
                catch (Exception)
                {
                }
            }

            return false;
        }
    }
}
