using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: WorkGiver_InteractAnimal.TakeFoodForAnimalInteractJob reserves several feeds and
    /// returns TakeInventory. Combat Extended updates the hold count for that def when the
    /// stack fits, except when a hold record for the def already exists. The stored count
    /// then stays below the stack in inventory. JobGiver_UpdateLoadout drops the excess of a
    /// non-default loadout on the pawn cell, and Train takes that pile again. The default
    /// loadout returns before that drop.
    ///
    /// Fix: A prefix stores the hold counts. A postfix runs after CombatExtended.HarmonyCE.
    /// When this call did not change the count, it applies the skipped update: a picked-up
    /// record becomes the inventory stack plus the job count, and any other record gains the
    /// job count. A count Combat Extended already changed, a record this call created, and
    /// the default loadout stay as they are. The hook is not installed when the hold list,
    /// the loadout, or count and pickedUp are absent. No Combat Extended type is named in a
    /// signature. Leftover when Combat Extended is loaded and SK.Patch_InteractAnimalFoodHold
    /// stores HoldRecord.count and reads pickedUp. Combat Extended absent stays current.
    ///
    /// Проблема: WorkGiver_InteractAnimal.TakeFoodForAnimalInteractJob резервирует несколько
    /// кормов и возвращает TakeInventory. Combat Extended обновляет запас этого дефа, когда
    /// стопка влезает, кроме случая, когда запись запаса для дефа уже есть. Запомненное число
    /// тогда остаётся меньше стопки в инвентаре. JobGiver_UpdateLoadout бросает излишек
    /// нестандартной выкладки на клетку пешки, и Train снова берёт эту кучу. Стандартная
    /// выкладка возвращается до этого сброса.
    ///
    /// Исправление: префикс запоминает числа запаса. Постфикс идёт после
    /// CombatExtended.HarmonyCE. Если этот вызов не изменил число, он выполняет пропущенное
    /// обновление: подобранная запись становится стопкой инвентаря плюс число работы, любая
    /// другая запись получает число работы. Число, которое Combat Extended уже изменил,
    /// запись, созданная этим вызовом, и стандартная выкладка остаются как есть. Хук не
    /// ставится, если нет списка запаса, выкладки или полей count и pickedUp. Тип Combat
    /// Extended не назван в сигнатуре. Leftover, если Combat Extended загружен и
    /// SK.Patch_InteractAnimalFoodHold пишет HoldRecord.count и читает pickedUp. Без Combat
    /// Extended фикс остаётся актуальным.
    /// </summary>
    public static class HandlerFoodDropFixFeatures
    {
        const string CePackageId = "CETeam.CombatExtended";
        const string LoadoutManagerTypeName = "CombatExtended.LoadoutManager";
        const string LoadoutsTypeName = "CombatExtended.Utility_Loadouts";
        const string HoldRecordTypeName = "CombatExtended.HoldRecord";
        const string LoadoutTypeName = "CombatExtended.Loadout";

        static MethodInfo getHoldRecords;
        static MethodInfo getLoadout;
        static PropertyInfo thingDefProperty;
        static FieldInfo countField;
        static FieldInfo pickedUpField;
        static FieldInfo defaultLoadoutField;
        static bool? ready;
        static bool loggedFailure;

        /// <summary>
        /// Veils the row when Combat Extended is not loaded, and when the hold tracker is not the shape this fix calls.
        ///
        /// Вешает вуаль, если Combat Extended не загружен и если запас - не той формы, которую зовёт этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(CePackageId) || AccessTools.TypeByName(LoadoutManagerTypeName) == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.HandlerFoodDrop,
                    "Handler Food Drop Fix",
                    "Combat Extended (CETeam.CombatExtended)");
                return;
            }

            if (!Resolve())
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.HandlerFoodDrop,
                    "Handler Food Drop Fix",
                    "Combat Extended hold records are not the shape this fix calls.");
            }
        }

        /// <summary>
        /// Refreshes a hold count Combat Extended left unchanged.
        ///
        /// Обновляет число запаса, которое Combat Extended оставил прежним.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                if (!Resolve())
                {
                    NoteIfMissing();
                    return;
                }

                MethodInfo takeFood = AccessTools.Method(
                    typeof(WorkGiver_InteractAnimal),
                    "TakeFoodForAnimalInteractJob");
                if (takeFood == null)
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.HandlerFoodDrop,
                        "Handler Food Drop Fix",
                        "TakeFoodForAnimalInteractJob was not found.");
                    return;
                }

                harmony.Patch(
                    takeFood,
                    prefix: new HarmonyMethod(
                        typeof(HandlerFoodDropFixFeatures),
                        nameof(RememberHoldCounts)),
                    postfix: new HarmonyMethod(
                        typeof(HandlerFoodDropFixFeatures),
                        nameof(RefreshSkippedHoldCount))
                    {
                        priority = Priority.Last,
                        after = new[] { "CombatExtended.HarmonyCE" }
                    });
                Log.Message("[HandlerFoodDropFix] Patches applied.");
            }
            catch (Exception e)
            {
                Log.Error("[HandlerFoodDropFix] Failed to apply patches: " + e);
            }
        }

        /// <summary>
        /// Stores the hold count of each def before Combat Extended decides whether to update it.
        ///
        /// Запоминает число запаса каждого дефа до того, как Combat Extended решит, обновлять ли его.
        /// </summary>
        public static void RememberHoldCounts(Pawn pawn, out Dictionary<ThingDef, int> __state)
        {
            __state = null;
            if (!KebabTweaksSettings.IsHandlerFoodDropFixEnabled() || pawn == null || !Resolve())
            {
                return;
            }

            try
            {
                IList records = HoldRecords(pawn);
                if (records == null)
                {
                    return;
                }

                Dictionary<ThingDef, int> counts = new Dictionary<ThingDef, int>(records.Count);
                for (int i = 0; i < records.Count; i++)
                {
                    object record = records[i];
                    if (ThingDefOf(record) is ThingDef def)
                    {
                        counts[def] = CountOf(record);
                    }
                }

                __state = counts;
            }
            catch (Exception e)
            {
                __state = null;
                LogFailure(e);
            }
        }

        /// <summary>
        /// Applies the hold update when this take left the stored count unchanged.
        ///
        /// Выполняет обновление запаса, если это взятие оставило запомненное число прежним.
        /// </summary>
        public static void RefreshSkippedHoldCount(Pawn pawn, Job __result, Dictionary<ThingDef, int> __state)
        {
            if (!KebabTweaksSettings.IsHandlerFoodDropFixEnabled() ||
                __result == null ||
                __result.count < 1 ||
                pawn == null ||
                __state == null ||
                !Resolve())
            {
                return;
            }

            try
            {
                object loadout = getLoadout.Invoke(null, new object[] { pawn });
                if (loadout == null || (bool)defaultLoadoutField.GetValue(loadout))
                {
                    return;
                }

                Thing thing = __result.targetA.Thing;
                if (thing?.def == null || !__state.TryGetValue(thing.def, out int countBefore))
                {
                    return;
                }

                object held = FindRecord(pawn, thing.def);
                if (held == null || CountOf(held) != countBefore)
                {
                    return;
                }

                int next = (bool)pickedUpField.GetValue(held)
                    ? InventoryCount(pawn, thing.def) + __result.count
                    : countBefore + __result.count;
                countField.SetValue(held, next);
            }
            catch (Exception e)
            {
                LogFailure(e);
            }
        }

        static bool Resolve()
        {
            if (ready.HasValue)
            {
                return ready.Value;
            }

            ready = TryResolve();
            return ready.Value;
        }

        static bool TryResolve()
        {
            Type manager = AccessTools.TypeByName(LoadoutManagerTypeName);
            Type loadouts = AccessTools.TypeByName(LoadoutsTypeName);
            Type holdRecord = AccessTools.TypeByName(HoldRecordTypeName);
            Type loadout = AccessTools.TypeByName(LoadoutTypeName);
            if (manager == null || loadouts == null || holdRecord == null || loadout == null)
            {
                return false;
            }

            getHoldRecords = AccessTools.Method(manager, "GetHoldRecords", new[] { typeof(Pawn) });
            getLoadout = AccessTools.Method(loadouts, "GetLoadout", new[] { typeof(Pawn) });
            thingDefProperty = AccessTools.Property(holdRecord, "thingDef");
            countField = AccessTools.Field(holdRecord, "count");
            pickedUpField = AccessTools.Field(holdRecord, "pickedUp");
            defaultLoadoutField = AccessTools.Field(loadout, "defaultLoadout");
            return getHoldRecords != null &&
                getLoadout != null &&
                thingDefProperty != null &&
                countField != null &&
                pickedUpField != null &&
                defaultLoadoutField != null &&
                countField.FieldType == typeof(int) &&
                pickedUpField.FieldType == typeof(bool) &&
                defaultLoadoutField.FieldType == typeof(bool);
        }

        static IList HoldRecords(Pawn pawn)
        {
            return getHoldRecords.Invoke(null, new object[] { pawn }) as IList;
        }

        static object FindRecord(Pawn pawn, ThingDef def)
        {
            IList records = HoldRecords(pawn);
            if (records == null)
            {
                return null;
            }

            for (int i = 0; i < records.Count; i++)
            {
                object candidate = records[i];
                if (ThingDefOf(candidate) == def)
                {
                    return candidate;
                }
            }

            return null;
        }

        static ThingDef ThingDefOf(object record)
        {
            if (record == null || thingDefProperty == null)
            {
                return null;
            }

            return thingDefProperty.GetValue(record, null) as ThingDef;
        }

        static int CountOf(object record)
        {
            return (int)countField.GetValue(record);
        }

        static int InventoryCount(Pawn pawn, ThingDef def)
        {
            if (pawn.inventory?.innerContainer == null)
            {
                return 0;
            }

            return pawn.inventory.innerContainer.TotalStackCountOfDef(def);
        }

        static void LogFailure(Exception e)
        {
            if (loggedFailure)
            {
                return;
            }

            loggedFailure = true;
            Log.Error("[HandlerFoodDropFix] Failed to refresh a hold count: " + e);
        }
    }
}
