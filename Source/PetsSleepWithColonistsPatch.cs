using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: a domestic cat can lie at a colonist's feet only on the foot cells of a bed.
    /// Other listed pets (dogs, iguanas, monitor lizards, meerkats, monkeys, desiri) do not
    /// take that rest. A forced lay-down also stays down after the rest bar is full, and a wild
    /// animal of those races can be sent to a neighbor before vanilla rest would accept it.
    ///
    /// Fix: on the late apply pass, after the basic-needs think tree is loaded, insert a colony
    /// co-sleep giver and a wild same-race giver, and stop the Core SK cat rest giver from
    /// rejecting sleeping slots. ThinkNode_Subtree already deep-copied SatisfyBasicNeeds when
    /// the defs resolved, and animal AI runs that copy, so the givers are added to the copy too.
    /// The lay-down hook ends those jobs when rest is full. A colony
    /// job also ends when no colonist is still asleep. Wild nearby sleep runs only after the
    /// vanilla rest check would accept the animal, and only beside an animal that is already
    /// asleep. Startup reads SatisfyBasicNeeds through DefDatabase before it touches
    /// SK.JobGiver_GetRestPawnBedOK. It then requires Notify_Starting, AddFailCondition,
    /// ShouldWakeUp, CanFallAsleep, Awake, CurrentBed, GetLord, AllowSatisfyLongNeeds,
    /// GetSleepingSlotPos, and that cat giver's TryGiveJob. IsSleepingSlot is counted across
    /// that giver's own methods. The current giver calls it once from TryFindSpareCell. If no
    /// method calls it, the slot edit is already in the build and is left alone. If that call
    /// is not one bed-and-cell method, the tree has no priority sorter, or
    /// SK.JobGiver_SleepNearColonist or SK.JobGiver_WildSleepNearKin is already loaded,
    /// nothing is inserted and any hook already installed is removed. Those Core SK types
    /// are found by name. A failed check does not throw out of startup. forceSleep stays, so
    /// several animals can still share one cell.
    ///
    /// Проблема: домашняя кошка может лечь у ног колониста только на клетки в ногах кровати.
    /// Остальные перечисленные питомцы (собаки, игуаны, вараны, сурикаты, обезьяны, дезири)
    /// так не отдыхают. Принудительное лежание также не заканчивается на полной шкале сна, а
    /// дикое животное этих рас можно отправить к соседу раньше, чем ванильный отдых его примет.
    ///
    /// Исправление: на позднем проходе, когда дерево базовых нужд уже загружено, вставляются
    /// выдача сна у колониста и выдача дикого сна у своей расы, и кошачий отдых Core SK
    /// перестаёт отбрасывать спальные места. ThinkNode_Subtree уже скопировал SatisfyBasicNeeds
    /// при разборе дефов, и ИИ животных идёт по этой копии, поэтому выдаватели добавляются и в неё.
    /// Хук лежания заканчивает эти работы на полном сне.
    /// Работа у колониста также заканчивается, когда ни один колонист уже не спит. Дикий сон
    /// рядом начинается только после ванильной проверки отдыха и только у животного, которое
    /// уже спит. Старт читает SatisfyBasicNeeds через DefDatabase до того, как трогает
    /// SK.JobGiver_GetRestPawnBedOK. Дальше нужны Notify_Starting, AddFailCondition,
    /// ShouldWakeUp, CanFallAsleep, Awake, CurrentBed, GetLord, AllowSatisfyLongNeeds,
    /// GetSleepingSlotPos и TryGiveJob этого кошачьего выдавателя. IsSleepingSlot считается
    /// по собственным методам выдавателя. Сейчас его один раз зовёт TryFindSpareCell. Если
    /// вызова нет ни в одном методе, правка клеток уже в сборке и не трогается. Если этот
    /// вызов - не один метод кровати и клетки, у дерева нет сортировщика приоритета, или уже загружен
    /// SK.JobGiver_SleepNearColonist либо SK.JobGiver_WildSleepNearKin, узлы не вставляются
    /// и уже поставленный хук снимается. Типы Core SK ищутся по имени. Неудачная проверка не
    /// выбрасывается из старта. forceSleep остаётся, поэтому несколько животных по-прежнему
    /// могут делить одну клетку.
    /// </summary>
    public static class PetsSleepWithColonistsFeatures
    {
        const string FeatureName = "[HSK] Pets Sleep With Colonists";
        const string ColonyGiverName = "SK.JobGiver_SleepNearColonist";
        const string WildGiverName = "SK.JobGiver_WildSleepNearKin";
        const string CatGiverName = "SK.JobGiver_GetRestPawnBedOK";

        static ThinkTreeDef basicNeeds;
        static ThinkNode_PrioritySorter sorter;
        static FieldInfo subtreeTreeDefField;
        static readonly List<ThinkNode_PrioritySorter> activeSorters = new List<ThinkNode_PrioritySorter>();
        static MethodInfo notifyStarting;
        static MethodInfo slotCaller;
        static MethodInfo sleepingSlot;
        static MethodInfo excludeSleepingSlot;
        static int slotCalls;
        static int slotReplaced;
        static bool hooksInstalled;

        /// <summary>
        /// Veils the row when the think tree, the lay-down calls, or the Core SK cat giver is not the shape this patch uses.
        ///
        /// Вешает вуаль, если дерево нужд, вызовы лежания или кошачий выдаватель Core SK не той формы, которую использует этот патч.
        /// </summary>
        public static void NoteIfMissing()
        {
            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.PetsSleepWithColonists,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Inserts the sleep givers and the lay-down hook only after every dependent call is present. A failed confirm removes them.
        ///
        /// Вставляет выдаватели сна и хук лежания только когда все зависимые вызовы на месте. Неудачное подтверждение их снимает.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            string missing = MissingRequirement();
            if (missing != null)
            {
                NoteIfMissing();
                return;
            }

            try
            {
                InsertGivers();
                harmony.Patch(
                    notifyStarting,
                    postfix: new HarmonyMethod(typeof(PetsSleepWithColonistsFeatures), nameof(LayDownNotifyStarting)));
                hooksInstalled = true;
                if (slotCalls == 1)
                {
                    harmony.Patch(slotCaller, transpiler: new HarmonyMethod(
                        typeof(PetsSleepWithColonistsFeatures),
                        nameof(TranspileCatRest)));
                }

                if (Confirm())
                {
                    Log.Message("[HSK kebab tweaks] Pets Sleep With Colonists loaded.");
                    return;
                }

                Remove(harmony);
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.PetsSleepWithColonists,
                    FeatureName,
                    "the sleep nodes or the bed-slot call did not land, so the hooks were removed.");
            }
            catch (Exception e)
            {
                Remove(harmony);
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.PetsSleepWithColonists,
                    FeatureName,
                    "the companion-sleep hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Pets Sleep With Colonists failed to apply: " + e);
            }
        }

        /// <summary>
        /// Ends a companion lay-down when rest is full. Other forceSleep jobs are left alone.
        ///
        /// Заканчивает лежание питомца на полном сне. Остальные работы forceSleep не трогает.
        /// </summary>
        public static void LayDownNotifyStarting(JobDriver_LayDown __instance)
        {
            if (!KebabTweaksSettings.IsPetsSleepWithColonistsEnabled() || __instance?.job == null)
            {
                return;
            }

            ThinkNode giver = __instance.job.jobGiver;
            bool colonyJob = giver is PetsSleepNearColonistGiver;
            if (!colonyJob && giver is not PetsWildSleepNearKinGiver)
            {
                return;
            }

            Pawn pawn = __instance.pawn;
            __instance.AddFailCondition(() => PetsSleepUtility.SocialSleepShouldEnd(pawn, colonyJob));
        }

        /// <summary>
        /// While this patch is on, a bed cell is not rejected for being a sleeping slot. While it is off, the original foot-only test stays.
        ///
        /// Пока патч включён, клетка кровати не отбрасывается как спальное место. Пока выключен, остаётся прежняя проверка только ног.
        /// </summary>
        public static bool ExcludeSleepingSlot(Building_Bed bed, IntVec3 cell)
        {
            if (KebabTweaksSettings.IsPetsSleepWithColonistsEnabled() || bed == null)
            {
                return false;
            }

            for (int slot = 0; slot < bed.SleepingSlotsCount; slot++)
            {
                if (bed.GetSleepingSlotPos(slot) == cell)
                {
                    return true;
                }
            }

            return false;
        }

        static IEnumerable<CodeInstruction> TranspileCatRest(IEnumerable<CodeInstruction> instructions)
        {
            slotReplaced = 0;
            foreach (CodeInstruction code in instructions)
            {
                if (sleepingSlot != null && code.Calls(sleepingSlot))
                {
                    code.opcode = OpCodes.Call;
                    code.operand = excludeSleepingSlot;
                    slotReplaced++;
                }

                yield return code;
            }
        }

        static string MissingRequirement()
        {
            subtreeTreeDefField = AccessTools.Field(typeof(ThinkNode_Subtree), "treeDef");
            if (subtreeTreeDefField == null || subtreeTreeDefField.FieldType != typeof(ThinkTreeDef))
            {
                return "ThinkNode_Subtree.treeDef was not found, so the sleep nodes were not added.";
            }

            if (!ThinkTreeReady())
            {
                return "SatisfyBasicNeeds has no priority sorter, or the think-tree list is empty, so the sleep nodes were not added.";
            }

            string copies = CollectCopiedSorters();
            if (copies != null)
            {
                return copies;
            }

            try
            {
                if (AccessTools.TypeByName(ColonyGiverName) != null || AccessTools.TypeByName(WildGiverName) != null)
                {
                    return "SK.JobGiver_SleepNearColonist or SK.JobGiver_WildSleepNearKin is already loaded.";
                }
            }
            catch (Exception)
            {
                return "the loaded companion-sleep givers could not be read, so no second pair was added.";
            }

            notifyStarting = AccessTools.Method(typeof(JobDriver_LayDown), nameof(JobDriver_LayDown.Notify_Starting));
            if (notifyStarting == null || notifyStarting.IsStatic || notifyStarting.GetParameters().Length != 0)
            {
                return "JobDriver_LayDown.Notify_Starting was not found as a parameterless instance method.";
            }

            MethodInfo addFail = AccessTools.Method(typeof(JobDriver), nameof(JobDriver.AddFailCondition));
            if (!TakesPawnBoolFunc(addFail))
            {
                return "JobDriver.AddFailCondition was not found, or it no longer takes one bool function.";
            }

            if (AccessTools.Method(typeof(RestUtility), nameof(RestUtility.ShouldWakeUp), new[] { typeof(Pawn) }) == null
                || AccessTools.Method(typeof(RestUtility), nameof(RestUtility.CanFallAsleep), new[] { typeof(Pawn) }) == null
                || AccessTools.Method(typeof(RestUtility), nameof(RestUtility.Awake), new[] { typeof(Pawn) }) == null
                || AccessTools.Method(typeof(RestUtility), nameof(RestUtility.CurrentBed), new[] { typeof(Pawn) }) == null)
            {
                return "RestUtility.ShouldWakeUp, CanFallAsleep, Awake, or CurrentBed no longer takes a pawn.";
            }

            if (AccessTools.Method(typeof(LordUtility), nameof(LordUtility.GetLord), new[] { typeof(Pawn) }) == null)
            {
                return "LordUtility.GetLord was not found, or it no longer takes a pawn.";
            }

            if (AccessTools.Property(typeof(LordToil), nameof(LordToil.AllowSatisfyLongNeeds)) == null)
            {
                return "LordToil.AllowSatisfyLongNeeds was not found.";
            }

            if (AccessTools.Method(typeof(Building_Bed), nameof(Building_Bed.GetSleepingSlotPos), new[] { typeof(int) }) == null
                || AccessTools.Property(typeof(Building_Bed), nameof(Building_Bed.SleepingSlotsCount)) == null)
            {
                return "Building_Bed.GetSleepingSlotPos or SleepingSlotsCount was not found.";
            }

            if (AccessTools.Method(typeof(GenLocalDate), nameof(GenLocalDate.HourOfDay), new[] { typeof(Thing) }) == null)
            {
                return "GenLocalDate.HourOfDay was not found for a Thing.";
            }

            Type catGiver = AccessTools.TypeByName(CatGiverName);
            if (catGiver == null)
            {
                return "SK.JobGiver_GetRestPawnBedOK was not found.";
            }

            if (AccessTools.Method(catGiver, "TryGiveJob") == null)
            {
                return "SK.JobGiver_GetRestPawnBedOK.TryGiveJob was not found.";
            }

            excludeSleepingSlot = AccessTools.Method(
                typeof(PetsSleepWithColonistsFeatures),
                nameof(ExcludeSleepingSlot));
            if (excludeSleepingSlot == null)
            {
                return "the bed-slot replacement call was not found.";
            }

            sleepingSlot = AccessTools.Method(catGiver, "IsSleepingSlot");
            if (sleepingSlot == null)
            {
                slotCalls = 0;
                return null;
            }

            if (sleepingSlot.ReturnType != typeof(bool))
            {
                return "SK.JobGiver_GetRestPawnBedOK.IsSleepingSlot no longer returns a bool.";
            }

            ParameterInfo[] slotParameters = sleepingSlot.GetParameters();
            if (slotParameters.Length != 2
                || slotParameters[0].ParameterType != typeof(Building_Bed)
                || slotParameters[1].ParameterType != typeof(IntVec3))
            {
                return "SK.JobGiver_GetRestPawnBedOK.IsSleepingSlot no longer takes a bed and a cell.";
            }

            return CountSlotCalls(catGiver);
        }

        /// <summary>
        /// Finds the one method on the cat giver that calls IsSleepingSlot. Zero calls means the build already keeps sleeping slots.
        ///
        /// Ищет единственный метод кошачьего выдавателя, который зовёт IsSleepingSlot. Ноль вызовов значит, что сборка уже оставляет спальные места.
        /// </summary>
        static string CountSlotCalls(Type catGiver)
        {
            slotCaller = null;
            slotCalls = 0;
            MethodInfo[] methods;
            try
            {
                methods = catGiver.GetMethods(
                    BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            }
            catch (Exception)
            {
                return "SK.JobGiver_GetRestPawnBedOK could not be read, so the bed-slot call was not changed.";
            }

            foreach (MethodInfo method in methods)
            {
                if (method.IsAbstract || method.GetMethodBody() == null)
                {
                    continue;
                }

                int calls = 0;
                try
                {
                    foreach (CodeInstruction code in PatchProcessor.GetOriginalInstructions(method, (ILGenerator)null))
                    {
                        if (code.Calls(sleepingSlot))
                        {
                            calls++;
                        }
                    }
                }
                catch (Exception)
                {
                    return "SK.JobGiver_GetRestPawnBedOK." + method.Name + " could not be read, so the bed-slot call was not changed.";
                }

                if (calls == 0)
                {
                    continue;
                }

                slotCalls += calls;
                if (slotCaller != null)
                {
                    return "SK.JobGiver_GetRestPawnBedOK calls IsSleepingSlot from more than one method, so the bed-slot call was not changed.";
                }

                slotCaller = method;
            }

            if (slotCalls != 0 && slotCalls != 1)
            {
                return "SK.JobGiver_GetRestPawnBedOK does not call IsSleepingSlot once, so the bed-slot call was not changed.";
            }

            return null;
        }

        static bool TakesPawnBoolFunc(MethodInfo method)
        {
            if (method == null)
            {
                return false;
            }

            ParameterInfo[] parameters = method.GetParameters();
            return parameters.Length == 1 && parameters[0].ParameterType == typeof(Func<bool>);
        }

        static bool ThinkTreeReady()
        {
            sorter = null;
            try
            {
                List<ThinkTreeDef> all = DefDatabase<ThinkTreeDef>.AllDefsListForReading;
                if (all == null || all.Count == 0)
                {
                    return false;
                }

                basicNeeds = null;
                for (int i = 0; i < all.Count; i++)
                {
                    if (all[i].defName == "SatisfyBasicNeeds")
                    {
                        basicNeeds = all[i];
                        break;
                    }
                }

                if (!(basicNeeds?.thinkRoot is ThinkNode_Tagger tagger) || tagger.subNodes == null)
                {
                    return false;
                }

                for (int i = 0; i < tagger.subNodes.Count; i++)
                {
                    if (tagger.subNodes[i] is ThinkNode_PrioritySorter found)
                    {
                        sorter = found;
                        break;
                    }
                }

                return sorter?.subNodes != null;
            }
            catch (Exception)
            {
                sorter = null;
                basicNeeds = null;
                return false;
            }
        }

        /// <summary>
        /// Records the live SatisfyBasicNeeds sorter and every copy ThinkNode_Subtree already made for animal AI.
        ///
        /// Запоминает живой сортировщик SatisfyBasicNeeds и каждую копию, которую ThinkNode_Subtree уже сделал для ИИ животных.
        /// </summary>
        static string CollectCopiedSorters()
        {
            activeSorters.Clear();
            RememberSorter(sorter);
            try
            {
                List<ThinkTreeDef> all = DefDatabase<ThinkTreeDef>.AllDefsListForReading;
                for (int treeIndex = 0; treeIndex < all.Count; treeIndex++)
                {
                    ThinkNode root = all[treeIndex].thinkRoot;
                    if (root == null)
                    {
                        continue;
                    }

                    foreach (ThinkNode node in root.ThisAndChildrenRecursive)
                    {
                        if (!(node is ThinkNode_Subtree subtree))
                        {
                            continue;
                        }

                        if (subtreeTreeDefField.GetValue(subtree) != basicNeeds || subtree.subtreeNode == null)
                        {
                            continue;
                        }

                        ThinkNode_PrioritySorter copy = SorterUnder(subtree.subtreeNode);
                        if (copy?.subNodes == null)
                        {
                            return "a copied SatisfyBasicNeeds tree has no priority sorter, so the sleep nodes were not added.";
                        }

                        RememberSorter(copy);
                    }
                }
            }
            catch (Exception)
            {
                return "the copied basic-needs trees could not be read, so the sleep nodes were not added.";
            }

            if (activeSorters.Count == 0)
            {
                return "SatisfyBasicNeeds has no priority sorter, so the sleep nodes were not added.";
            }

            return null;
        }

        static void RememberSorter(ThinkNode_PrioritySorter candidate)
        {
            if (candidate?.subNodes != null && !activeSorters.Contains(candidate))
            {
                activeSorters.Add(candidate);
            }
        }

        static ThinkNode_PrioritySorter SorterUnder(ThinkNode root)
        {
            if (root is ThinkNode_Tagger tagger && tagger.subNodes != null)
            {
                for (int i = 0; i < tagger.subNodes.Count; i++)
                {
                    if (tagger.subNodes[i] is ThinkNode_PrioritySorter found)
                    {
                        return found;
                    }
                }
            }

            return root as ThinkNode_PrioritySorter;
        }

        static void InsertGivers()
        {
            for (int i = 0; i < activeSorters.Count; i++)
            {
                EnsureGiver<PetsSleepNearColonistGiver>(activeSorters[i]);
                EnsureGiver<PetsWildSleepNearKinGiver>(activeSorters[i]);
            }
        }

        static void EnsureGiver<T>(ThinkNode_PrioritySorter target) where T : ThinkNode, new()
        {
            if (HasGiver<T>(target))
            {
                return;
            }

            T node = new T();
            node.parent = target;
            ThinkTreeKeyAssigner.AssignSingleKey(node, 0);
            target.subNodes.Add(node);
        }

        static bool HasGiver<T>(ThinkNode_PrioritySorter target) where T : ThinkNode
        {
            for (int i = 0; i < target.subNodes.Count; i++)
            {
                if (target.subNodes[i] is T)
                {
                    return true;
                }
            }

            return false;
        }

        static bool Confirm()
        {
            if (activeSorters.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < activeSorters.Count; i++)
            {
                if (!HasGiver<PetsSleepNearColonistGiver>(activeSorters[i])
                    || !HasGiver<PetsWildSleepNearKinGiver>(activeSorters[i]))
                {
                    return false;
                }
            }

            if (slotCalls != 1)
            {
                return true;
            }

            int replaced = 0;
            int original = 0;
            foreach (CodeInstruction code in PatchProcessor.GetCurrentInstructions(slotCaller, int.MaxValue, null))
            {
                if (code.Calls(excludeSleepingSlot))
                {
                    replaced++;
                }

                if (code.Calls(sleepingSlot))
                {
                    original++;
                }
            }

            return replaced == 1 && original == 0;
        }

        static void Remove(Harmony harmony)
        {
            for (int sorterIndex = 0; sorterIndex < activeSorters.Count; sorterIndex++)
            {
                List<ThinkNode> nodes = activeSorters[sorterIndex].subNodes;
                if (nodes == null)
                {
                    continue;
                }

                for (int i = nodes.Count - 1; i >= 0; i--)
                {
                    if (nodes[i] is PetsSleepNearColonistGiver || nodes[i] is PetsWildSleepNearKinGiver)
                    {
                        nodes.RemoveAt(i);
                    }
                }
            }

            activeSorters.Clear();

            if (!hooksInstalled)
            {
                return;
            }

            if (notifyStarting != null)
            {
                harmony.Unpatch(notifyStarting, HarmonyPatchType.Postfix, KebabTweaksMod.HarmonyId);
            }

            if (slotCaller != null && slotCalls == 1)
            {
                harmony.Unpatch(slotCaller, HarmonyPatchType.Transpiler, KebabTweaksMod.HarmonyId);
            }

            hooksInstalled = false;
        }
    }

    /// <summary>
    /// Shared cell and rest checks for the colony and wild companion givers.
    ///
    /// Общие проверки клетки и отдыха для выдавателей сна у колониста и у своей расы.
    /// </summary>
    public static class PetsSleepUtility
    {
        public const int DisturbanceCooldownTicks = 400;
        public const int KinSearchRadius = 40;
        public const int LieNearRadius = 4;

        static readonly HashSet<string> companionRaceDefNames = new HashSet<string>
        {
            "Cat",
            "YorkshireTerrier",
            "LabradorRetriever",
            "Husky",
            "GermanShepherd",
            "Iguana",
            "MonitorLizard",
            "Meerkat",
            "Monkey",
            "Animal_Desiri",
            "Animal_Desiri_TemperateOne",
            "Animal_Desiri_TemperateTwo",
            "Animal_Desiri_Urban",
            "Animal_Desiri_Desert"
        };

        static readonly Dictionary<int, SleepRoll> rolls = new Dictionary<int, SleepRoll>();
        static readonly List<IntVec3> candidateCells = new List<IntVec3>();

        struct SleepRoll
        {
            public int targetId;
            public bool accepted;
        }

        public static bool IsCompanionRace(Pawn pawn)
        {
            return pawn?.def != null && companionRaceDefNames.Contains(pawn.def.defName);
        }

        public static bool IsColonyCompanion(Pawn pawn)
        {
            return IsCompanionRace(pawn) && pawn.Faction == Faction.OfPlayer;
        }

        public static bool IsWildCompanion(Pawn pawn)
        {
            return IsCompanionRace(pawn) && pawn.Faction != Faction.OfPlayer;
        }

        /// <summary>
        /// True when food, rest, and disturbance already allow a colony animal to look for a sleeping colonist.
        ///
        /// Истина, когда еда, отдых и помеха уже позволяют поселенческому животному искать спящего колониста.
        /// </summary>
        public static bool NeedsAllowSocialSleep(Pawn pawn)
        {
            if (pawn == null || !pawn.Spawned || pawn.Dead || pawn.Downed || pawn.InMentalState)
            {
                return false;
            }

            if (pawn.needs?.rest == null || RestUtility.ShouldWakeUp(pawn))
            {
                return false;
            }

            if (pawn.needs.food != null && pawn.needs.food.CurCategory >= HungerCategory.Hungry)
            {
                return false;
            }

            if (Find.TickManager.TicksGame - pawn.mindState.lastDisturbanceTick < DisturbanceCooldownTicks)
            {
                return false;
            }

            if (pawn.Position.Fogged(pawn.Map))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Same gate as JobGiver_GetRest for an animal: the fall-asleep check, then the day threshold or the night assignment.
        ///
        /// Тот же порог, что у JobGiver_GetRest для животного: проверка засыпания, затем дневной порог или ночное назначение.
        /// </summary>
        public static bool VanillaWantsSleep(Pawn pawn)
        {
            Need_Rest rest = pawn?.needs?.rest;
            if (rest == null || rest.CurLevelPercentage > 1f || !pawn.Spawned)
            {
                return false;
            }

            if (pawn.mindState != null && Find.TickManager.TicksGame < pawn.mindState.canSleepTick)
            {
                return false;
            }

            Lord lord = pawn.GetLord();
            if (lord?.CurLordToil != null && !lord.CurLordToil.AllowSatisfyLongNeeds)
            {
                return false;
            }

            if (!RestUtility.CanFallAsleep(pawn))
            {
                return false;
            }

            int hour = GenLocalDate.HourOfDay(pawn);
            if (hour >= 7 && hour <= 21)
            {
                return rest.CurLevel < 0.3f;
            }

            return true;
        }

        /// <summary>
        /// forceSleep keeps the lay-down toil asleep past a full rest bar, so the job has to end itself. A colony animal also stands when no colonist is still asleep.
        ///
        /// forceSleep держит тоил лежания спящим после полной шкалы, поэтому работа должна закончить себя. Поселенческое животное также встаёт, когда ни один колонист уже не спит.
        /// </summary>
        public static bool SocialSleepShouldEnd(Pawn pawn, bool colonyJob)
        {
            if (!KebabTweaksSettings.IsPetsSleepWithColonistsEnabled() || pawn == null)
            {
                return true;
            }

            if (pawn.needs?.rest == null || RestUtility.ShouldWakeUp(pawn))
            {
                return true;
            }

            return colonyJob && FindSleepingColonistTarget(pawn) == null;
        }

        public static bool RollOnce(Pawn pawn, int targetId, float chance)
        {
            if (rolls.TryGetValue(pawn.thingIDNumber, out SleepRoll roll) && roll.targetId == targetId)
            {
                return roll.accepted;
            }

            bool accepted = Rand.Chance(chance);
            rolls[pawn.thingIDNumber] = new SleepRoll { targetId = targetId, accepted = accepted };
            return accepted;
        }

        public static void ClearRoll(Pawn pawn)
        {
            if (pawn != null)
            {
                rolls.Remove(pawn.thingIDNumber);
            }
        }

        /// <summary>
        /// The assigned master when that colonist is asleep. Otherwise a bonded sleeper, otherwise the lowest-id sleeping colonist. An awake master blocks the later choices.
        ///
        /// Назначенный хозяин, если этот колонист спит. Иначе связанный спящий, иначе спящий колонист с наименьшим id. Бодрствующий хозяин закрывает следующие варианты.
        /// </summary>
        public static Pawn FindSleepingColonistTarget(Pawn pet)
        {
            if (pet?.Map == null)
            {
                return null;
            }

            Pawn master = pet.playerSettings?.Master;
            if (master != null)
            {
                return IsSleepingColonist(master) ? master : null;
            }

            Pawn bonded = null;
            if (pet.relations != null)
            {
                foreach (DirectPawnRelation other in pet.relations.DirectRelations)
                {
                    if (other.def == PawnRelationDefOf.Bond && IsSleepingColonist(other.otherPawn))
                    {
                        bonded = other.otherPawn;
                        break;
                    }
                }
            }

            if (bonded != null)
            {
                return bonded;
            }

            Pawn chosen = null;
            foreach (Pawn colonist in pet.Map.mapPawns.FreeColonistsSpawned)
            {
                if (!IsSleepingColonist(colonist))
                {
                    continue;
                }

                if (chosen == null || colonist.thingIDNumber < chosen.thingIDNumber)
                {
                    chosen = colonist;
                }
            }

            return chosen;
        }

        public static float ColonyChance(Pawn pet, Pawn colonist)
        {
            if (pet.playerSettings?.Master == colonist)
            {
                return 0.80f;
            }

            if (pet.relations != null && pet.relations.DirectRelationExists(PawnRelationDefOf.Bond, colonist))
            {
                return 0.70f;
            }

            return 0.25f;
        }

        public static bool IsSleepingColonist(Pawn pawn)
        {
            return pawn != null
                && pawn.Spawned
                && pawn.IsColonist
                && !pawn.Awake()
                && pawn.CurrentBed() != null;
        }

        /// <summary>
        /// A cell lay-down with forceSleep. That flag lets rest continue above the fall-asleep cap and skips the one-pawn cell reservation, so several animals can share the cell.
        ///
        /// Лежание на клетке с forceSleep. Этот флаг даёт спать выше порога засыпания и пропускает резерв клетки на одну пешку, поэтому несколько животных могут делить клетку.
        /// </summary>
        public static Job MakeSleepJob(IntVec3 cell)
        {
            Job job = JobMaker.MakeJob(JobDefOf.LayDown, cell);
            job.forceSleep = true;
            return job;
        }

        public static bool TryFindColonySleepCell(Pawn pet, Pawn colonist, out IntVec3 cell)
        {
            Building_Bed bed = colonist.CurrentBed();
            if (bed != null && TryFindBedCell(pet, bed, true, out cell))
            {
                return true;
            }

            return TryFindNearCell(pet, colonist.Position, LieNearRadius, true, out cell);
        }

        public static bool TryFindWildSleepCell(Pawn wild, Pawn kin, out IntVec3 cell)
        {
            return TryFindNearCell(wild, kin.Position, LieNearRadius, false, out cell);
        }

        public static bool TryFindBedCell(Pawn pawn, Building_Bed bed, bool allowColonistBed, out IntVec3 cell)
        {
            candidateCells.Clear();
            foreach (IntVec3 bedCell in bed.OccupiedRect())
            {
                if (IsUsableSleepCell(pawn, bedCell, allowColonistBed))
                {
                    candidateCells.Add(bedCell);
                }
            }

            return TryPickReachableCell(pawn, out cell);
        }

        public static bool TryFindNearCell(Pawn pawn, IntVec3 root, int radius, bool allowColonistBed, out IntVec3 cell)
        {
            candidateCells.Clear();
            foreach (IntVec3 near in GenRadial.RadialCellsAround(root, radius, true))
            {
                if (near.InBounds(pawn.Map) && IsUsableSleepCell(pawn, near, allowColonistBed))
                {
                    candidateCells.Add(near);
                }
            }

            return TryPickReachableCell(pawn, out cell);
        }

        public static bool IsUsableSleepCell(Pawn pawn, IntVec3 cell, bool allowColonistBed)
        {
            if (cell.Fogged(pawn.Map) || cell.IsForbidden(pawn) || !pawn.CanReserve(cell))
            {
                return false;
            }

            if (!allowColonistBed && IsColonistBedCell(cell, pawn.Map))
            {
                return false;
            }

            if (pawn.Faction == Faction.OfPlayer && !ForbidUtility.InAllowedArea(cell, pawn))
            {
                return false;
            }

            return pawn.CanReach(cell, PathEndMode.OnCell, Danger.Some);
        }

        public static bool IsColonistBedCell(IntVec3 cell, Map map)
        {
            Building_Bed bed = cell.GetEdifice(map) as Building_Bed;
            return bed != null && bed.def.building.bed_humanlike && !bed.ForPrisoners;
        }

        /// <summary>
        /// An already sleeping animal of the same race. A sleeping colony animal anywhere on the map is preferred over a sleeping wild animal within the search radius. Awake animals are ignored.
        ///
        /// Уже спящее животное той же расы. Спящее поселенческое животное в любом месте карты важнее спящего дикого в радиусе поиска. Бодрствующие не считаются.
        /// </summary>
        public static Pawn FindWildSleepKin(Pawn wild)
        {
            Pawn colonySleeping = null;
            Pawn wildLying = null;
            foreach (Pawn other in wild.Map.mapPawns.AllPawnsSpawned)
            {
                if (other == wild || other.def != wild.def || other.Dead || !other.Spawned || other.Awake())
                {
                    continue;
                }

                if (other.Faction == Faction.OfPlayer)
                {
                    if (colonySleeping == null
                        || other.Position.DistanceToSquared(wild.Position) < colonySleeping.Position.DistanceToSquared(wild.Position))
                    {
                        colonySleeping = other;
                    }

                    continue;
                }

                if (!other.Position.InHorDistOf(wild.Position, KinSearchRadius))
                {
                    continue;
                }

                if (wildLying == null
                    || other.Position.DistanceToSquared(wild.Position) < wildLying.Position.DistanceToSquared(wild.Position))
                {
                    wildLying = other;
                }
            }

            return colonySleeping ?? wildLying;
        }

        public static float WildChance(Pawn wild, Pawn kin)
        {
            if (kin != null && !kin.Awake() && kin.Position.InHorDistOf(wild.Position, 8))
            {
                return 0.65f;
            }

            return 0.18f;
        }

        static bool TryPickReachableCell(Pawn pawn, out IntVec3 cell)
        {
            while (candidateCells.Count > 0)
            {
                int index = Rand.Range(0, candidateCells.Count);
                cell = candidateCells[index];
                if (pawn.CanReach(cell, PathEndMode.OnCell, Danger.Some))
                {
                    return true;
                }

                candidateCells[index] = candidateCells[candidateCells.Count - 1];
                candidateCells.RemoveAt(candidateCells.Count - 1);
            }

            cell = IntVec3.Invalid;
            return false;
        }
    }

    /// <summary>
    /// Colony pets of the listed races lie on any free cell of a sleeping colonist's bed once food and rest already allow it. The job ends when rest is full or that colonist is awake.
    ///
    /// Поселенческие питомцы перечисленных рас ложатся на любую свободную клетку кровати спящего колониста, когда еда и отдых уже это позволяют. Работа кончается на полном сне или когда этот колонист проснулся.
    /// </summary>
    public class PetsSleepNearColonistGiver : ThinkNode_JobGiver
    {
        const float SleepPriority = 7f;

        public override float GetPriority(Pawn pawn)
        {
            if (!KebabTweaksSettings.IsPetsSleepWithColonistsEnabled()
                || !PetsSleepUtility.IsColonyCompanion(pawn)
                || !PetsSleepUtility.NeedsAllowSocialSleep(pawn))
            {
                PetsSleepUtility.ClearRoll(pawn);
                return 0f;
            }

            Pawn colonist = PetsSleepUtility.FindSleepingColonistTarget(pawn);
            if (colonist == null)
            {
                PetsSleepUtility.ClearRoll(pawn);
                return 0f;
            }

            return PetsSleepUtility.RollOnce(pawn, colonist.thingIDNumber, PetsSleepUtility.ColonyChance(pawn, colonist))
                ? SleepPriority
                : 0f;
        }

        protected override Job TryGiveJob(Pawn pawn)
        {
            if (!KebabTweaksSettings.IsPetsSleepWithColonistsEnabled())
            {
                return null;
            }

            Pawn colonist = PetsSleepUtility.FindSleepingColonistTarget(pawn);
            if (colonist == null || !PetsSleepUtility.TryFindColonySleepCell(pawn, colonist, out IntVec3 cell))
            {
                return null;
            }

            return PetsSleepUtility.MakeSleepJob(cell);
        }
    }

    /// <summary>
    /// Wild companions sleep near an already sleeping animal of the same race only after vanilla rest would accept them. A sleeping colony animal of that race is preferred. They never take a colonist bed cell. Priority is above vanilla rest.
    ///
    /// Дикие питомцы спят рядом с уже спящим животным своей расы только после того, как ванильный отдых их принял бы. Спящее поселенческое животное этой расы важнее. Клетку кровати колониста они не занимают. Приоритет выше ванильного отдыха.
    /// </summary>
    public class PetsWildSleepNearKinGiver : ThinkNode_JobGiver
    {
        const float SleepPriority = 9f;

        public override float GetPriority(Pawn pawn)
        {
            if (!KebabTweaksSettings.IsPetsSleepWithColonistsEnabled()
                || !PetsSleepUtility.IsWildCompanion(pawn)
                || !pawn.Spawned
                || !PetsSleepUtility.VanillaWantsSleep(pawn))
            {
                PetsSleepUtility.ClearRoll(pawn);
                return 0f;
            }

            Pawn kin = PetsSleepUtility.FindWildSleepKin(pawn);
            if (kin == null)
            {
                PetsSleepUtility.ClearRoll(pawn);
                return 0f;
            }

            return PetsSleepUtility.RollOnce(pawn, kin.thingIDNumber, PetsSleepUtility.WildChance(pawn, kin))
                ? SleepPriority
                : 0f;
        }

        protected override Job TryGiveJob(Pawn pawn)
        {
            if (!KebabTweaksSettings.IsPetsSleepWithColonistsEnabled() || !pawn.Spawned)
            {
                return null;
            }

            Pawn kin = PetsSleepUtility.FindWildSleepKin(pawn);
            if (kin == null || !PetsSleepUtility.TryFindWildSleepCell(pawn, kin, out IntVec3 cell))
            {
                return null;
            }

            return PetsSleepUtility.MakeSleepJob(cell);
        }
    }
}
