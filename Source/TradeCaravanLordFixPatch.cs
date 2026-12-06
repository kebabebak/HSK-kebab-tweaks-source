using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: vanilla LordJob_TradeWithColony.CreateGraph captures FindTrader(lord) into a
    /// Trigger_Custom closure and reads trader.mindState.traderDismissed with no null check. When
    /// FindTrader was null at CreateGraph time (or the capture was lost on load), LordTick throws
    /// NullReferenceException every tick - while travel/chill toils still run and the caravan can
    /// walk to the colony normally. A naive "always false when trader is null" guard stops the NRE
    /// but also blocks JobDriver_DismissTrader: that job sets traderDismissed on the traded pawn,
    /// and the leave transition never fires, so colonists keep standing and dismiss stays unavailable.
    ///
    /// Fix: replace the CreateGraph dismiss predicate with a null-safe check. Prefer the captured
    /// trader / FindTrader pawn; if neither works, treat dismiss as true when any owned pawn has
    /// mindState.traderDismissed (the pawn JobDriver_DismissTrader actually flagged). RemoveLord
    /// only empty orphan trade lords (no ownedPawns) - never tear down a living caravan because
    /// FindTrader returned null.
    ///
    /// Also (narrow): when a TradeWithColony lord has no kindDef.trader pawn but a Guard still carries
    /// GenerateTrader stamps (wantsToTradeWithColony + traderKind), treat that Guard as Trader for
    /// GetTraderCaravanRole/FindTrader. When a kind.trader pawn is present, strip leftover stamps
    /// from non-trader-kind escorts only - never from the sole stamped trader and never Carrier/Chattel.
    ///
    /// Проблема: vanilla LordJob_TradeWithColony.CreateGraph сохраняет FindTrader(lord) в замыкании
    /// Trigger_Custom и читает trader.mindState.traderDismissed без null-check. Если FindTrader был
    /// null при CreateGraph (или ссылка потерялась при load), LordTick каждый тик кидает
    /// NullReferenceException - при этом travel/chill toils работают. Наивный guard «всегда false
    /// при null trader» убирает NRE, но ломает JobDriver_DismissTrader: job ставит traderDismissed
    /// на торгуемую пешку, переход «уйти» не срабатывает, караван топчется, отказ недоступен.
    ///
    /// Исправление: заменить dismiss-предикат CreateGraph на null-safe проверку. Сначала captured
    /// trader / FindTrader; если оба недоступны - считать dismiss true, когда у любой owned-пешки
    /// traderDismissed (флаг от JobDriver_DismissTrader). RemoveLord только для пустых orphan
    /// trade-lord - не снимать живой караван из‑за FindTrader == null.
    ///
    /// Также (узко): если в TradeWithColony lord нет пешки с kindDef.trader, но у Guard остались
    /// штампы GenerateTrader (wantsToTradeWithColony + traderKind) - считать его Trader для
    /// GetTraderCaravanRole/FindTrader. Если kind.trader в lord есть - снимать leftover-штампы
    /// только с escorts без kind.trader; единственного stamped-торговца и Carrier/Chattel не трогать.
    /// </summary>
    public static class TradeCaravanLordFixFeatures
    {
        /// <summary>
        /// Registers dismiss-trigger null guard, orphan cleanup, narrow FindTrader role fix,
        /// and leftover trader-stamp hygiene.
        ///
        /// Подключает null-guard dismiss-trigger, cleanup orphan-lord, узкий FindTrader role-fix
        /// и гигиену leftover trader-штампов.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                MethodBase dismissTrigger = TradeDismissTrigger_Patch.FindTargetMethod();
                if (dismissTrigger == null)
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.TradeCaravan,
                        "Trade Caravan Lord Fix",
                        "CreateGraph dismiss trigger (b__0) was not found.");
                    return;
                }
                else
                {
                    harmony.Patch(
                        dismissTrigger,
                        prefix: new HarmonyMethod(
                            typeof(TradeDismissTrigger_Patch),
                            nameof(TradeDismissTrigger_Patch.Prefix)));
                }

                MethodBase lordTick = AccessTools.Method(typeof(LordManager), nameof(LordManager.LordManagerTick));
                if (lordTick != null)
                {
                    harmony.Patch(
                        lordTick,
                        prefix: new HarmonyMethod(
                            typeof(LordManager_LordManagerTick_Patch),
                            nameof(LordManager_LordManagerTick_Patch.Prefix)));
                }

                MethodBase getRole = AccessTools.Method(
                    typeof(TraderCaravanUtility),
                    nameof(TraderCaravanUtility.GetTraderCaravanRole));
                if (getRole != null)
                {
                    HarmonyMethod rolePost = new HarmonyMethod(
                        typeof(GetTraderCaravanRole_Patch),
                        nameof(GetTraderCaravanRole_Patch.Postfix))
                    {
                        // Run after HAR's GetTraderCaravanRole transpiler/infixes when present.
                        after = new[] { "erdelf.HumanoidAlienRaces" },
                        priority = Priority.Last
                    };
                    harmony.Patch(getRole, postfix: rolePost);
                }
                else
                {
                    Log.Warning("[TradeCaravanLordFixPatch] GetTraderCaravanRole not found; role fix skipped.");
                }

                MethodBase createGraph = AccessTools.Method(
                    typeof(LordJob_TradeWithColony),
                    nameof(LordJob_TradeWithColony.CreateGraph));
                if (createGraph != null)
                {
                    harmony.Patch(
                        createGraph,
                        postfix: new HarmonyMethod(
                            typeof(LordJob_TradeWithColony_CreateGraph_Fix),
                            nameof(LordJob_TradeWithColony_CreateGraph_Fix.Postfix)));
                }

                Log.Message(
                    "[TradeCaravanLordFixPatch] Loaded. " +
                    "Null-safe dismiss; empty orphan cleanup; narrow Guard→Trader role when no " +
                    "kind.trader in lord; leftover stamp hygiene when kind.trader present.");
            }
            catch (Exception ex)
            {
                Log.Error("[TradeCaravanLordFixPatch] Failed to apply patches: " + ex);
            }
        }
    }

    /// <summary>
    /// Prefix replacement for the compiler-generated CreateGraph dismiss predicate. return false is
    /// required: the original unconditionally dereferences captured trader.mindState. The replacement
    /// mirrors vanilla (Tick signal + traderDismissed) and adds FindTrader rebind + owned-pawn scan
    /// so JobDriver_DismissTrader still starts the leave transition when FindTrader is null.
    ///
    /// Prefix-замена compiler-generated dismiss-предиката CreateGraph. return false обязателен:
    /// оригинал безусловно читает trader.mindState. Замена повторяет vanilla (сигнал Tick +
    /// traderDismissed) и добавляет перепривязку FindTrader + обход owned-пешек, чтобы
    /// JobDriver_DismissTrader по-прежнему запускал уход при FindTrader == null.
    /// </summary>
    [HarmonyPriority(Priority.First)]
    internal static class TradeDismissTrigger_Patch
    {
        private static readonly Type DisplayClassType =
            typeof(LordJob_TradeWithColony).GetNestedType("<>c__DisplayClass7_0", BindingFlags.NonPublic);

        private static readonly FieldInfo TraderField =
            DisplayClassType != null
                ? AccessTools.Field(DisplayClassType, "trader")
                : null;

        private static readonly FieldInfo ThisField =
            DisplayClassType != null
                ? AccessTools.Field(DisplayClassType, "<>4__this")
                : null;

        /// <summary>
        /// Resolves the CreateGraph dismiss Trigger_Custom predicate (compiler-generated lambda).
        /// RimWorld 1.6 renamed &lt;CreateGraph&gt;b__0 → b__1; scan nested DisplayClass methods
        /// that read traderDismissed when the fixed name is absent.
        ///
        /// Находит dismiss-предикат CreateGraph (compiler-generated lambda). В RW 1.6
        /// &lt;CreateGraph&gt;b__0 стал b__1; при отсутствии фиксированного имени сканирует nested
        /// DisplayClass-методы с traderDismissed.
        /// </summary>
        public static MethodBase FindTargetMethod()
        {
            if (DisplayClassType == null)
            {
                return FindDismissTriggerInNestedTypes();
            }

            foreach (string methodName in new[]
                     {
                         "<CreateGraph>b__0",
                         "<CreateGraph>b__1",
                         "<CreateGraph>b__2",
                         "<CreateGraph>b__3"
                     })
            {
                MethodInfo method = AccessTools.Method(DisplayClassType, methodName);
                if (method != null && MethodReadsTraderDismissed(method))
                {
                    return method;
                }
            }

            return FindDismissTriggerInNestedTypes();
        }

        private static MethodBase FindDismissTriggerInNestedTypes()
        {
            foreach (Type nested in typeof(LordJob_TradeWithColony).GetNestedTypes(BindingFlags.NonPublic))
            {
                if (nested?.Name == null || nested.Name.IndexOf("DisplayClass", StringComparison.Ordinal) < 0)
                {
                    continue;
                }

                foreach (MethodInfo method in nested.GetMethods(BindingFlags.Instance | BindingFlags.Public |
                                                                BindingFlags.NonPublic))
                {
                    if (method == null || method.Name == null || method.Name.IndexOf("CreateGraph", StringComparison.Ordinal) < 0)
                    {
                        continue;
                    }

                    if (MethodReadsTraderDismissed(method))
                    {
                        return method;
                    }
                }
            }

            return null;
        }

        private static bool MethodReadsTraderDismissed(MethodInfo method)
        {
            if (method?.GetMethodBody()?.GetILAsByteArray() == null)
            {
                return false;
            }

            byte[] il = method.GetMethodBody().GetILAsByteArray();
            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                if (il[i] != 0x7B)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    FieldInfo field = module.ResolveField(token);
                    if (field != null && field.Name == "traderDismissed")
                    {
                        return true;
                    }
                }
                catch
                {
                    // Ignore unresolved metadata tokens while scanning.
                }
            }

            return false;
        }

        /// <summary>
        /// Null-safe dismiss check for Tick signals. Rebinds/finds trader when possible; otherwise
        /// honors traderDismissed on any lord-owned pawn set by JobDriver_DismissTrader.
        ///
        /// Null-safe проверка dismiss на Tick. Перепривязывает/ищет trader при возможности; иначе
        /// учитывает traderDismissed у любой owned-пешки от JobDriver_DismissTrader.
        /// </summary>
        public static bool Prefix(object __instance, TriggerSignal s, ref bool __result)
        {
            if (!KebabTweaksSettings.EnableTradeCaravanLordFix)
            {
                return true;
            }

            // Vanilla: s.type == TriggerSignalType.Tick && trader.mindState.traderDismissed
            if (s.type != TriggerSignalType.Tick)
            {
                __result = false;
                return false;
            }

            Pawn trader = ResolveTrader(__instance);
            if (IsUsableTrader(trader))
            {
                if (trader.mindState.traderDismissed)
                {
                    __result = true;
                    return false;
                }

                // Captured/FindTrader pawn may differ from the pawn the player dismissed.
                if (AnyOwnedPawnTraderDismissed(__instance, out Pawn dismissed))
                {
                    __result = true;
                    return false;
                }

                __result = false;
                return false;
            }

            if (AnyOwnedPawnTraderDismissed(__instance, out Pawn flagged))
            {
                __result = true;
                return false;
            }

            __result = false;
            return false;
        }

        /// <summary>
        /// Captured trader if usable; otherwise FindTrader result written back into the closure.
        ///
        /// Captured trader если usable; иначе результат FindTrader, записанный обратно в замыкание.
        /// </summary>
        private static Pawn ResolveTrader(object displayClass)
        {
            Pawn trader = TraderField?.GetValue(displayClass) as Pawn;
            if (IsUsableTrader(trader))
            {
                return trader;
            }

            Pawn found = TryFindTrader(displayClass);
            if (IsUsableTrader(found))
            {
                TraderField?.SetValue(displayClass, found);
                return found;
            }

            return null;
        }

        /// <summary>
        /// True when the pawn can safely provide mindState.traderDismissed.
        ///
        /// Истина, если у пешки можно безопасно читать mindState.traderDismissed.
        /// </summary>
        private static bool IsUsableTrader(Pawn trader)
        {
            return trader != null && !trader.Destroyed && !trader.Discarded && trader.mindState != null;
        }

        /// <summary>
        /// Looks up the current trader on the outer LordJob_TradeWithColony.lord.
        ///
        /// Ищет текущего торговца через внешний LordJob_TradeWithColony.lord.
        /// </summary>
        private static Pawn TryFindTrader(object displayClass)
        {
            Lord lord = GetLord(displayClass);
            if (lord == null)
            {
                return null;
            }

            return TraderCaravanUtility.FindTrader(lord);
        }

        /// <summary>
        /// True when any living owned pawn has mindState.traderDismissed (JobDriver_DismissTrader target).
        ///
        /// Истина, если у любой живой owned-пешки traderDismissed (цель JobDriver_DismissTrader).
        /// </summary>
        private static bool AnyOwnedPawnTraderDismissed(object displayClass, out Pawn dismissed)
        {
            dismissed = null;
            Lord lord = GetLord(displayClass);
            List<Pawn> pawns = lord?.ownedPawns;
            if (pawns == null)
            {
                return false;
            }

            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn pawn = pawns[i];
                if (!IsUsableTrader(pawn))
                {
                    continue;
                }

                if (pawn.mindState.traderDismissed)
                {
                    dismissed = pawn;
                    return true;
                }
            }

            return false;
        }

        private static Lord GetLord(object displayClass)
        {
            if (ThisField == null || displayClass == null)
            {
                return null;
            }

            var job = ThisField.GetValue(displayClass) as LordJob_TradeWithColony;
            return job?.lord;
        }
    }

    /// <summary>
    /// Shared helpers for narrow FindTrader role elevation and leftover trader-stamp hygiene.
    ///
    /// Общие хелперы узкого поднятия роли FindTrader и гигиены leftover trader-штампов.
    /// </summary>
    internal static class TradeLordRoleFix
    {
        /// <summary>
        /// True when any owned living pawn has kindDef.trader (vanilla FindTrader target).
        ///
        /// Истина, если у любой живой owned-пешки kindDef.trader (ванильная цель FindTrader).
        /// </summary>
        public static bool LordHasKindTrader(Lord lord)
        {
            List<Pawn> pawns = lord?.ownedPawns;
            if (pawns == null)
            {
                return false;
            }

            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn pawn = pawns[i];
                if (!IsLivingOwned(pawn))
                {
                    continue;
                }

                if (pawn.kindDef != null && pawn.kindDef.trader)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// GenerateTrader-style stamps: wantsToTradeWithColony and a traderKind on the tracker.
        ///
        /// Штампы GenerateTrader: wantsToTradeWithColony и traderKind на tracker.
        /// </summary>
        public static bool HasFullTraderStamps(Pawn pawn)
        {
            if (pawn?.mindState == null || !pawn.mindState.wantsToTradeWithColony)
            {
                return false;
            }

            return pawn.trader != null && pawn.trader.traderKind != null;
        }

        /// <summary>
        /// Partial leftover stamps worth clearing when a kind.trader already leads the lord.
        ///
        /// Частичные leftover-штампы, которые стоит снять, если kind.trader уже ведёт lord.
        /// </summary>
        public static bool HasAnyTraderStamp(Pawn pawn)
        {
            if (pawn?.mindState != null && pawn.mindState.wantsToTradeWithColony)
            {
                return true;
            }

            return pawn?.trader != null && pawn.trader.traderKind != null;
        }

        /// <summary>
        /// Narrow elevation gate: Guard in TradeWithColony lord, full stamps, no kind.trader in lord.
        ///
        /// Узкое условие поднятия: Guard в TradeWithColony, полные штампы, в lord нет kind.trader.
        /// </summary>
        public static bool ShouldElevateGuardToTrader(Pawn pawn, TraderCaravanRole currentRole)
        {
            if (currentRole != TraderCaravanRole.Guard)
            {
                return false;
            }

            if (!IsLivingOwned(pawn) || !HasFullTraderStamps(pawn))
            {
                return false;
            }

            // Never elevate real kind traders (already Trader from vanilla) or animals/etc.
            if (pawn.kindDef != null && pawn.kindDef.trader)
            {
                return false;
            }

            if (pawn.RaceProps != null && pawn.RaceProps.Animal)
            {
                return false;
            }

            Lord lord = pawn.GetLord();
            if (lord?.LordJob is not LordJob_TradeWithColony)
            {
                return false;
            }

            // Critical safety: if a kind.trader exists, leave this Guard as Guard (no dual-Trader).
            return !LordHasKindTrader(lord);
        }

        /// <summary>
        /// Strip leftover wantsTrade/traderKind from non-kind.trader escorts when a kind.trader is present.
        /// Does not touch the sole stamped trader of a kind.trader-less lord (broken Toxo-style case).
        ///
        /// Снимает leftover wantsTrade/traderKind с escorts без kind.trader, если kind.trader уже есть.
        /// Не трогает единственного stamped-торговца lord без kind.trader (кейс Toxo).
        /// </summary>
        public static void ClearLeftoverTraderStamps(Lord lord)
        {
            if (lord?.LordJob is not LordJob_TradeWithColony)
            {
                return;
            }

            List<Pawn> pawns = lord.ownedPawns;
            if (pawns.NullOrEmpty() || !LordHasKindTrader(lord))
            {
                return;
            }

            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn pawn = pawns[i];
                if (!IsLivingOwned(pawn))
                {
                    continue;
                }

                if (pawn.kindDef != null && pawn.kindDef.trader)
                {
                    continue;
                }

                if (!HasAnyTraderStamp(pawn))
                {
                    continue;
                }

                ClearTraderStamps(pawn);
            }
        }

        private static void ClearTraderStamps(Pawn pawn)
        {
            if (pawn.mindState != null && pawn.mindState.wantsToTradeWithColony)
            {
                pawn.mindState.wantsToTradeWithColony = false;
            }

            if (pawn.trader != null && pawn.trader.traderKind != null)
            {
                pawn.trader.traderKind = null;
            }
        }

        private static bool IsLivingOwned(Pawn pawn)
        {
            return pawn != null && !pawn.Destroyed && !pawn.Discarded && !pawn.Dead;
        }
    }

    /// <summary>
    /// Narrow Postfix: Guard + full GenerateTrader stamps + TradeWithColony lord without kind.trader
    /// → Trader. Never elevates Carrier/Chattel; never elevates when a kind.trader already exists.
    ///
    /// Узкий Postfix: Guard + полные штампы GenerateTrader + TradeWithColony без kind.trader
    /// → Trader. Не поднимает Carrier/Chattel; не поднимает, если kind.trader уже есть.
    /// </summary>
    internal static class GetTraderCaravanRole_Patch
    {
        public static void Postfix(Pawn p, ref TraderCaravanRole __result)
        {
            if (!KebabTweaksSettings.EnableTradeCaravanLordFix)
            {
                return;
            }

            if (!TradeLordRoleFix.ShouldElevateGuardToTrader(p, __result))
            {
                return;
            }

            __result = TraderCaravanRole.Trader;
        }
    }

    /// <summary>
    /// After CreateGraph builds the trade lord: strip escort leftover stamps when kind.trader exists.
    /// Runs after FindTrader capture inside CreateGraph (healthy caravans already used kind.trader).
    ///
    /// После CreateGraph: снять leftover-штампы escorts, если kind.trader есть.
    /// Выполняется после захвата FindTrader внутри CreateGraph (healthy уже взял kind.trader).
    /// </summary>
    internal static class LordJob_TradeWithColony_CreateGraph_Fix
    {
        public static void Postfix(LordJob_TradeWithColony __instance)
        {
            if (!KebabTweaksSettings.EnableTradeCaravanLordFix)
            {
                return;
            }

            TradeLordRoleFix.ClearLeftoverTraderStamps(__instance?.lord);
        }
    }

    /// <summary>
    /// Prefix on LordManager.LordManagerTick: removes only empty orphan LordJob_TradeWithColony
    /// lords. Must not RemoveLord when FindTrader is null but ownedPawns remain. Also leftover
    /// trader-stamp hygiene.
    ///
    /// Prefix на LordManager.LordManagerTick: удаляет только пустые orphan LordJob_TradeWithColony.
    /// Нельзя RemoveLord при FindTrader == null, если ownedPawns ещё не пуст. Также гигиена
    /// leftover trader-штампов.
    /// </summary>
    [HarmonyPatch(typeof(LordManager), nameof(LordManager.LordManagerTick))]
    [HarmonyPriority(Priority.First)]
    internal static class LordManager_LordManagerTick_Patch
    {
        public static void Prefix(LordManager __instance)
        {
            if (!KebabTweaksSettings.EnableTradeCaravanLordFix)
            {
                return;
            }

            List<Lord> lords = __instance.lords;
            for (int i = lords.Count - 1; i >= 0; i--)
            {
                Lord lord = lords[i];
                if (lord?.LordJob is not LordJob_TradeWithColony)
                {
                    continue;
                }

                if (!lord.ownedPawns.NullOrEmpty())
                {
                    TradeLordRoleFix.ClearLeftoverTraderStamps(lord);
                    continue;
                }

                lord.lordManager?.RemoveLord(lord);
            }
        }
    }
}
