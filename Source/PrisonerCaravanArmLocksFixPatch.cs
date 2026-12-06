using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: JobGiver_TakeAndEquip returns no job for a prisoner only when HostFaction is
    /// not the player, the interaction mode is Release, or guest.Released is set. A player
    /// prisoner who is still imprisoned keeps a hostile faction, so the giver looks for a
    /// weapon with no IsForbidden check. Ammo on that path uses distance instead of IsForbidden.
    /// The returned job is Equip or TakeInventory. LordJob_FormAndSendCaravan assigns that
    /// prisoner PrepareCaravan_Wait, and CanOpenAnyDoor is true unless the pawn is fence-blocked,
    /// so the job paths through a locked door. Before the return the giver also switches weapons
    /// and drops inventory.
    ///
    /// Fix: A prefix skips the original only when the pawn is a prisoner. A postfix that cleared
    /// the job would leave the weapon switch and the drops. Harmony priority Last lets earlier
    /// prefixes run. The hook is installed only when Combat Extended is active and TryGiveJob
    /// still returns Job for one Pawn, and that body still calls IsPrisoner, HostFaction,
    /// OfPlayer, TrySwitchToWeapon, TryDrop, and MakeJob, and still loads interactionMode and
    /// Release. Any miss skips the hook. No Combat Extended type is named in a signature.
    /// Prison break still takes a weapon from JobGiver_PickUpOpportunisticWeapon.
    ///
    /// Проблема: JobGiver_TakeAndEquip не даёт работу пленнику только когда HostFaction не
    /// игрок, режим взаимодействия Release или выставлен guest.Released. Пленник игрока,
    /// которого ещё не отпускают, сохраняет враждебную фракцию, поэтому giver ищет оружие
    /// без проверки IsForbidden. Патроны на этом пути ищутся по дистанции, а не через
    /// IsForbidden. Возвращаемая работа - Equip или TakeInventory. LordJob_FormAndSendCaravan
    /// ставит этому пленнику PrepareCaravan_Wait, а CanOpenAnyDoor истинен, если пешка не
    /// заперта загоном, поэтому работа проходит через закрытую дверь. До возврата giver ещё
    /// переключает оружие и бросает инвентарь.
    ///
    /// Исправление: prefix пропускает оригинал только когда пешка - пленник. Postfix, который
    /// обнулит работу, оставит смену оружия и броски. Harmony priority Last даёт более ранним
    /// prefix отработать. Хук ставится, только когда Combat Extended активен и TryGiveJob всё
    /// ещё возвращает Job для одного Pawn, а это тело всё ещё зовёт IsPrisoner, HostFaction,
    /// OfPlayer, TrySwitchToWeapon, TryDrop и MakeJob и всё ещё читает interactionMode и
    /// Release. Любой промах пропускает хук. Тип Combat Extended в сигнатуре не назван.
    /// Побег по-прежнему берёт оружие из JobGiver_PickUpOpportunisticWeapon.
    /// </summary>
    public static class PrisonerCaravanArmLocksFixFeatures
    {
        const string PackageId = "CETeam.CombatExtended";
        const string GiverTypeName = "CombatExtended.JobGiver_TakeAndEquip";
        const string InventoryTypeName = "CombatExtended.CompInventory";
        const string FeatureName = "Prisoner Caravan Weapon Fix";

        static bool prefixFailed;

        /// <summary>
        /// Veils the row when Combat Extended or the weapon giver is absent, and when a call
        /// this hook depends on is missing.
        ///
        /// Вешает вуаль, если нет Combat Extended или giver оружия, и если пропал вызов,
        /// от которого зависит этот хук.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.PrisonerCaravanWeapon,
                    FeatureName,
                    "Combat Extended (CETeam.CombatExtended)");
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.PrisonerCaravanWeapon,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the prisoner prefix when every dependent call is present.
        ///
        /// Ставит prefix пленника, когда все зависимые вызовы на месте.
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
                    FindTryGiveJob(),
                    prefix: new HarmonyMethod(
                        typeof(PrisonerCaravanArmLocksFixFeatures),
                        nameof(TryGiveJob_Prefix)));
                Log.Message("[HSK kebab tweaks] Prisoner Caravan Weapon Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.PrisonerCaravanWeapon,
                    FeatureName,
                    "the prisoner weapon hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Prisoner Caravan Weapon Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Skips weapon pickup, the inventory switch, and the inventory drop for a prisoner.
        /// Returns true while the fix is off so the original still runs. A throw leaves the original.
        ///
        /// Пропускает подбор оружия, смену в инвентаре и сброс инвентаря у пленника.
        /// Возвращает true, пока фикс выключен, чтобы оригинал всё ещё выполнился. Исключение
        /// оставляет оригинал.
        /// </summary>
        [HarmonyPriority(Priority.Last)]
        public static bool TryGiveJob_Prefix(Pawn pawn, ref Job __result)
        {
            if (!KebabTweaksSettings.IsPrisonerCaravanWeaponFixEnabled() || pawn == null)
            {
                return true;
            }

            try
            {
                if (!pawn.IsPrisoner)
                {
                    return true;
                }

                __result = null;
                return false;
            }
            catch (Exception e)
            {
                if (!prefixFailed)
                {
                    prefixFailed = true;
                    Log.Error("[HSK kebab tweaks] Prisoner Caravan Weapon Fix failed, leaving the original job: " + e);
                }

                return true;
            }
        }

        static string MissingRequirement()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                return "Combat Extended (CETeam.CombatExtended) is not active.";
            }

            MethodInfo giver = FindTryGiveJob();
            if (giver == null)
            {
                return "JobGiver_TakeAndEquip.TryGiveJob was not found, or it does not return Job and take a Pawn.";
            }

            if (!SwitchTakesThing())
            {
                return "CompInventory.TrySwitchToWeapon was not found, or its first argument is not ThingWithComps.";
            }

            string call = MissingCall(giver);
            if (call != null)
            {
                return call + " was not found in JobGiver_TakeAndEquip.TryGiveJob.";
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
            if (method == null || method.IsStatic || method.ReturnType != typeof(Job))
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

        static bool SwitchTakesThing()
        {
            Type inventory = AccessTools.TypeByName(InventoryTypeName);
            MethodInfo method = inventory == null ? null : AccessTools.Method(inventory, "TrySwitchToWeapon");
            if (method == null || method.ReturnType != typeof(void))
            {
                return false;
            }

            ParameterInfo[] parameters = method.GetParameters();
            return parameters.Length >= 1 && parameters[0].ParameterType == typeof(ThingWithComps);
        }

        static string MissingCall(MethodInfo giver)
        {
            if (!BodyCalls(giver, typeof(Pawn).FullName, "get_IsPrisoner"))
            {
                return "Pawn.IsPrisoner";
            }

            if (!BodyCalls(giver, typeof(Pawn).FullName, "get_HostFaction"))
            {
                return "Pawn.HostFaction";
            }

            if (!BodyCalls(giver, typeof(Faction).FullName, "get_OfPlayer"))
            {
                return "Faction.OfPlayer";
            }

            if (!BodyLoads(giver, typeof(Pawn_GuestTracker).FullName, "interactionMode"))
            {
                return "Pawn_GuestTracker.interactionMode";
            }

            if (!BodyLoads(giver, typeof(PrisonerInteractionModeDefOf).FullName, "Release"))
            {
                return "PrisonerInteractionModeDefOf.Release";
            }

            if (!BodyCalls(giver, InventoryTypeName, "TrySwitchToWeapon"))
            {
                return "CompInventory.TrySwitchToWeapon";
            }

            if (!BodyCalls(giver, typeof(ThingOwner).FullName, "TryDrop"))
            {
                return "ThingOwner.TryDrop";
            }

            if (!BodyCalls(giver, typeof(JobMaker).FullName, "MakeJob"))
            {
                return "JobMaker.MakeJob";
            }

            return null;
        }

        /// <summary>
        /// True when the method body calls memberName on the named type. A generic ThingOwner
        /// still matches Verse.ThingOwner. An unreadable body is a miss.
        ///
        /// True, если тело метода зовёт memberName у названного типа. Обобщённый ThingOwner
        /// всё равно совпадает с Verse.ThingOwner. Нечитаемое тело - промах.
        /// </summary>
        static bool BodyCalls(MethodInfo method, string typeFullName, string memberName)
        {
            return BodyReferences(method, typeFullName, memberName, field: false);
        }

        static bool BodyLoads(MethodInfo method, string typeFullName, string memberName)
        {
            return BodyReferences(method, typeFullName, memberName, field: true);
        }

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
                            SameType(resolved.DeclaringType, typeFullName))
                        {
                            return true;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved != null && resolved.Name == memberName &&
                            SameType(resolved.DeclaringType, typeFullName))
                        {
                            return true;
                        }
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool SameType(Type type, string typeFullName)
        {
            if (type == null || type.FullName == null)
            {
                return false;
            }

            if (type.FullName == typeFullName)
            {
                return true;
            }

            return typeFullName == typeof(ThingOwner).FullName &&
                type.FullName.StartsWith(typeof(ThingOwner).FullName);
        }
    }
}
