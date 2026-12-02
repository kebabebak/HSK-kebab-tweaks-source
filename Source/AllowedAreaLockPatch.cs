using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Unity.Collections;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: an allowed area only adds 600 to a step outside it. A colonist still walks out
    /// when the inside way is much longer, and a job in another painted pocket is still issued
    /// because region reachability does not read the area.
    ///
    /// Fix: optional, default off. A free colonist is kept in the painted pocket they can walk
    /// without leaving the area. Off-pocket cells are impassable on that pawn's path grid, and
    /// the same test rejects a work target before the job is chosen so the scan continues.
    /// Outside the paint, the only path is to the nearest painted cell they can actually walk
    /// to. Draft, mental break, and the other vanilla GetAllowedArea exemptions still leave.
    /// Flee and attack stay inside unless that checkbox is off. An Achtung forced order lifts
    /// the lock for the whole order only when that checkbox is on and Achtung's calls still match.
    /// On 1.5, or when any call this patch makes is missing, the row is blocked and no hook is
    /// installed. A missing Achtung call blocks only that checkbox.
    ///
    /// Проблема: разрешённая зона лишь добавляет 600 к шагу снаружи. Колонист всё равно выходит,
    /// если путь внутри намного длиннее, а работу в другом закрашенном кармане всё равно выдают,
    /// потому что достижимость по регионам зону не читает.
    ///
    /// Исправление: по желанию, по умолчанию выключено. Свободный колонист остаётся в том
    /// закрашенном кармане, куда дойдёт, не выходя из зоны. Клетки вне кармана для его пути
    /// непроходимы, и та же проверка отсекает цель работы до выбора, чтобы поиск шёл дальше.
    /// Снаружи краски единственный путь - к ближайшей закрашенной клетке, до которой он реально
    /// дойдёт. Призыв, срыв и остальные ванильные исключения GetAllowedArea по-прежнему выпускают.
    /// Бегство и атака остаются внутри, пока их галочка не снята. Принудительный приказ Achtung
    /// снимает замок на весь приказ, только если эта галочка включена и вызовы Achtung на месте.
    /// На 1.5 или если нет любого вызова этого патча строка блокируется и хуки не ставятся.
    /// Пропавший вызов Achtung блокирует только эту галочку.
    /// </summary>
    public static class AllowedAreaLockFeatures
    {
        public const string FeatureName = "Allowed Area Lock Patch";

        public static void Apply(Harmony harmony)
        {
#if !RIMWORLD_1_6
            FeatureAvailability.SkipHandled(
                FeatureAvailability.AllowedAreaLock,
                FeatureName,
                "this game has no 1.6 path request (PathRequest).");
#else
            try
            {
                AllowedAreaLockInstall.Apply(harmony);
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.AllowedAreaLock,
                    FeatureName,
                    "startup check failed: " + e.GetType().Name);
                Log.Warning("[HSK kebab tweaks] " + FeatureName + " startup check failed: " + e);
            }
#endif
        }
    }

#if RIMWORLD_1_6
    /// <summary>
    /// Resolves every call the lock makes and installs hooks only when all of them match.
    ///
    /// Находит каждый вызов замка и ставит хуки только когда все они на месте.
    /// </summary>
    static class AllowedAreaLockInstall
    {
        public static void Apply(Harmony harmony)
        {
            if (!AllowedAreaLockDeps.TryResolve(out string missing))
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.AllowedAreaLock,
                    AllowedAreaLockFeatures.FeatureName,
                    missing);
                return;
            }

            AllowedAreaLockAchtung.Resolve();
            AllowedAreaLockHooks.Install(harmony);
            Log.Message("[AllowedAreaLockPatch] Patches applied.");
        }
    }

    /// <summary>
    /// Startup shape check for the vanilla calls. One missing call rejects the whole patch.
    ///
    /// Проверка формы ванильных вызовов на старте. Одного пропавшего вызова хватает, чтобы патч не встал.
    /// </summary>
    static class AllowedAreaLockDeps
    {
        public static MethodInfo GetAllowedArea;
        public static MethodInfo CanReach;
        public static MethodInfo CreateRequest;
        public static MethodInfo ProcessThing;
        public static MethodInfo SeekAllowedArea;
        public static MethodInfo HostilityTryGiveJob;
        public static MethodInfo TryGetFleeJob;
        public static MethodInfo TryGetAttackJob;
        public static MethodInfo AreaMarkDirty;
        public static MethodInfo AreaInvert;
        public static MethodInfo AreaClear;
        public static MethodInfo AreaDelete;
        public static MethodInfo RecalcCell;
        public static MethodInfo RecalcCellNotified;
        public static MethodInfo RecalcAll;
        public static MethodInfo WalkableFast;
        public static MethodInfo BlocksDiagonal;
        public static MethodInfo PathingFor;
        public static MethodInfo GetCellBool;
        public static MethodInfo CellToIndex;
        public static MethodInfo CellToIndexXZ;
        public static MethodInfo IndexToCell;
        public static MethodInfo MapDispose;
        public static FieldInfo CustomizerField;
        public static FieldInfo DestField;
        public static FieldInfo TraverseParmsField;
        public static FieldInfo PeModeField;
        public static FieldInfo CanBashFencesField;
        public static FieldInfo PathGridMapField;
        public static MemberInfo MapPathing;
        public static Type ProcessorType;
        public static Type CustomizerType;

        public static bool TryResolve(out string missing)
        {
            var gaps = new List<string>();
            ProcessorType = AccessTools.TypeByName("Verse.RegionProcessorClosestThingReachable");
            CustomizerType = AccessTools.TypeByName("Verse.PathRequest+IPathGridCustomizer");
            if (ProcessorType == null)
            {
                gaps.Add("Verse.RegionProcessorClosestThingReachable");
            }

            if (CustomizerType == null)
            {
                gaps.Add("Verse.PathRequest.IPathGridCustomizer");
            }

            GetAllowedArea = Require(gaps, "PathUtility.GetAllowedArea(Pawn)",
                AccessTools.Method(typeof(PathUtility), nameof(PathUtility.GetAllowedArea), new[] { typeof(Pawn) }));
            CanReach = Require(gaps, "Reachability.CanReach(IntVec3, LocalTargetInfo, PathEndMode, TraverseParms)",
                AccessTools.Method(typeof(Reachability), nameof(Reachability.CanReach), new[]
                {
                    typeof(IntVec3), typeof(LocalTargetInfo), typeof(PathEndMode), typeof(TraverseParms)
                }));
            Type nullableVec = typeof(Nullable<IntVec3>);
            Type nullableTuning = typeof(Nullable<PathFinderCostTuning>);
            CreateRequest = CustomizerType == null
                ? null
                : AccessTools.Method(typeof(PathFinder), nameof(PathFinder.CreateRequest), new[]
                {
                    typeof(IntVec3), typeof(LocalTargetInfo), nullableVec, typeof(TraverseParms),
                    nullableTuning, typeof(PathEndMode), typeof(Pawn), CustomizerType
                });
            Require(gaps, "PathFinder.CreateRequest eight-argument", CreateRequest);
            CustomizerField = RequireField(gaps, "PathRequest.customizer",
                AccessTools.Field(typeof(PathRequest), "customizer"));
            DestField = RequireField(gaps, "PathRequest.dest",
                AccessTools.Field(typeof(PathRequest), "dest"));
            if (CustomizerType != null)
            {
                MethodInfo offset = AccessTools.Method(CustomizerType, "GetOffsetGrid");
                if (offset == null || offset.GetParameters().Length != 0 || !ReturnsUshortGrid(offset))
                {
                    gaps.Add("IPathGridCustomizer.GetOffsetGrid() -> NativeArray<ushort>");
                }
            }

            if (ProcessorType != null)
            {
                ProcessThing = Require(gaps, "RegionProcessorClosestThingReachable.ProcessThing(Region, Thing)",
                    AccessTools.Method(ProcessorType, "ProcessThing", new[] { typeof(Region), typeof(Thing) }));
                TraverseParmsField = RequireField(gaps, "RegionProcessorClosestThingReachable.traverseParams",
                    AccessTools.Field(ProcessorType, "traverseParams"));
                PeModeField = RequireField(gaps, "RegionProcessorClosestThingReachable.peMode",
                    AccessTools.Field(ProcessorType, "peMode"));
            }

            SeekAllowedArea = Require(gaps, "JobGiver_SeekAllowedArea.TryGiveJob(Pawn)",
                AccessTools.Method(typeof(JobGiver_SeekAllowedArea), "TryGiveJob", new[] { typeof(Pawn) }));
            HostilityTryGiveJob = Require(gaps, "JobGiver_ConfigurableHostilityResponse.TryGiveJob(Pawn)",
                AccessTools.Method(typeof(JobGiver_ConfigurableHostilityResponse), "TryGiveJob", new[] { typeof(Pawn) }));
            TryGetFleeJob = Require(gaps, "JobGiver_ConfigurableHostilityResponse.TryGetFleeJob(Pawn)",
                AccessTools.Method(typeof(JobGiver_ConfigurableHostilityResponse), "TryGetFleeJob", new[] { typeof(Pawn) }));
            TryGetAttackJob = Require(gaps, "JobGiver_ConfigurableHostilityResponse.TryGetAttackNearbyEnemyJob(Pawn)",
                AccessTools.Method(typeof(JobGiver_ConfigurableHostilityResponse), "TryGetAttackNearbyEnemyJob", new[] { typeof(Pawn) }));
            AreaMarkDirty = Require(gaps, "Area.MarkDirty(IntVec3)",
                AccessTools.Method(typeof(Area), "MarkDirty", new[] { typeof(IntVec3) }));
            AreaInvert = Require(gaps, "Area.Invert()",
                AccessTools.Method(typeof(Area), nameof(Area.Invert)));
            AreaClear = Require(gaps, "Area.Clear()",
                AccessTools.Method(typeof(Area), nameof(Area.Clear)));
            AreaDelete = Require(gaps, "Area.Delete()",
                AccessTools.Method(typeof(Area), nameof(Area.Delete)));
            RecalcCell = Require(gaps, "PathGrid.RecalculatePerceivedPathCostAt(IntVec3)",
                AccessTools.Method(typeof(PathGrid), nameof(PathGrid.RecalculatePerceivedPathCostAt), new[] { typeof(IntVec3) }));
            RecalcCellNotified = Require(gaps, "PathGrid.RecalculatePerceivedPathCostAt(IntVec3, bool&)",
                AccessTools.Method(typeof(PathGrid), nameof(PathGrid.RecalculatePerceivedPathCostAt), new[]
                {
                    typeof(IntVec3), typeof(bool).MakeByRefType()
                }));
            RecalcAll = Require(gaps, "PathGrid.RecalculateAllPerceivedPathCosts()",
                AccessTools.Method(typeof(PathGrid), nameof(PathGrid.RecalculateAllPerceivedPathCosts)));
            WalkableFast = Require(gaps, "PathGrid.WalkableFast(int)",
                AccessTools.Method(typeof(PathGrid), nameof(PathGrid.WalkableFast), new[] { typeof(int) }));
            BlocksDiagonal = Require(gaps, "PathUtility.BlocksDiagonalMovement(int, PathingContext, bool)",
                AccessTools.Method(typeof(PathUtility), nameof(PathUtility.BlocksDiagonalMovement), new[]
                {
                    typeof(int), typeof(PathingContext), typeof(bool)
                }));
            PropertyInfo pathingProperty = AccessTools.Property(typeof(Map), "pathing");
            FieldInfo pathingField = AccessTools.Field(typeof(Map), "pathing");
            MapPathing = (MemberInfo)pathingProperty ?? pathingField;
            if (MapPathing == null)
            {
                gaps.Add("Map.pathing");
            }
            else
            {
                Type pathingType = pathingProperty != null ? pathingProperty.PropertyType : pathingField.FieldType;
                PathingFor = Require(gaps, "pathing.For(TraverseParms)",
                    AccessTools.Method(pathingType, "For", new[] { typeof(TraverseParms) }));
            }

            GetCellBool = Require(gaps, "Area.GetCellBool(int)",
                AccessTools.Method(typeof(Area), nameof(Area.GetCellBool), new[] { typeof(int) }));
            CellToIndex = Require(gaps, "CellIndices.CellToIndex(IntVec3)",
                AccessTools.Method(typeof(CellIndices), nameof(CellIndices.CellToIndex), new[] { typeof(IntVec3) }));
            CellToIndexXZ = Require(gaps, "CellIndices.CellToIndex(int, int)",
                AccessTools.Method(typeof(CellIndices), nameof(CellIndices.CellToIndex), new[] { typeof(int), typeof(int) }));
            IndexToCell = Require(gaps, "CellIndices.IndexToCell(int)",
                AccessTools.Method(typeof(CellIndices), nameof(CellIndices.IndexToCell), new[] { typeof(int) }));
            CanBashFencesField = RequireField(gaps, "TraverseParms.canBashFences",
                AccessTools.Field(typeof(TraverseParms), "canBashFences"));
            PathGridMapField = RequireField(gaps, "PathGrid.map",
                AccessTools.Field(typeof(PathGrid), "map"));
            RequireField(gaps, "JobDefOf.Goto", AccessTools.Field(typeof(JobDefOf), "Goto"));
            RequireField(gaps, "JobDefOf.FleeAndCower", AccessTools.Field(typeof(JobDefOf), "FleeAndCower"));
            RequireField(gaps, "JobDefOf.AttackMelee", AccessTools.Field(typeof(JobDefOf), "AttackMelee"));
            RequireField(gaps, "JobDefOf.AttackStatic", AccessTools.Field(typeof(JobDefOf), "AttackStatic"));
            RequireProp(gaps, "Pawn.IsFreeColonist", AccessTools.Property(typeof(Pawn), "IsFreeColonist"));
            MethodInfo cellPassable = AccessTools.Method(AccessTools.TypeByName("Verse.PathGridJob"), "CellIsPassable");
            if (cellPassable == null)
            {
                gaps.Add("PathGridJob.CellIsPassable");
            }

            MapDispose = AccessTools.Method(typeof(Map), "Dispose");
            if (gaps.Count == 0)
            {
                missing = null;
                return true;
            }

            missing = string.Join("; ", gaps);
            return false;
        }

        /// <summary>
        /// Reads Map.pathing whether the game stores it as a field or as a property.
        ///
        /// Читает Map.pathing и когда игра хранит его полем, и когда свойством.
        /// </summary>
        public static object PathingOf(Map map)
        {
            if (map == null || MapPathing == null)
            {
                return null;
            }

            if (MapPathing is PropertyInfo property)
            {
                return property.GetValue(map, null);
            }

            return ((FieldInfo)MapPathing).GetValue(map);
        }

        static MethodInfo Require(List<string> gaps, string name, MethodInfo method)
        {
            if (method == null)
            {
                gaps.Add(name);
            }

            return method;
        }

        static FieldInfo RequireField(List<string> gaps, string name, FieldInfo field)
        {
            if (field == null)
            {
                gaps.Add(name);
            }

            return field;
        }

        static PropertyInfo RequireProp(List<string> gaps, string name, PropertyInfo property)
        {
            if (property == null)
            {
                gaps.Add(name);
            }

            return property;
        }

        static bool ReturnsUshortGrid(MethodInfo method)
        {
            Type type = method.ReturnType;
            if (!type.IsGenericType || type.GetGenericTypeDefinition().Name != "NativeArray`1")
            {
                return false;
            }

            Type[] args = type.GetGenericArguments();
            return args.Length == 1 && args[0] == typeof(ushort);
        }
    }

    /// <summary>
    /// Achtung calls used by the order checkbox. A missing call blocks that checkbox only.
    ///
    /// Вызовы Achtung для галочки приказов. Пропавший вызов блокирует только эту галочку.
    /// </summary>
    static class AllowedAreaLockAchtung
    {
        public static bool Ready;
        static PropertyInfo instance;
        static MethodInfo hasForcedJob;
        static MethodInfo isPreparing;

        public static void Resolve()
        {
            var gaps = new List<string>();
            Type type = AccessTools.TypeByName("AchtungMod.ForcedWork");
            if (type == null)
            {
                gaps.Add("AchtungMod.ForcedWork");
            }
            else
            {
                instance = AccessTools.Property(type, "Instance");
                if (instance == null || instance.GetGetMethod() == null)
                {
                    gaps.Add("AchtungMod.ForcedWork.Instance");
                }

                isPreparing = AccessTools.Method(type, "IsPreparing", new[] { typeof(Pawn) });
                if (isPreparing == null || isPreparing.ReturnType != typeof(bool))
                {
                    gaps.Add("AchtungMod.ForcedWork.IsPreparing(Pawn)");
                }

                hasForcedJob = AccessTools.Method(type, "HasForcedJob", new[] { typeof(Pawn), typeof(bool) });
                if (hasForcedJob == null || hasForcedJob.ReturnType != typeof(bool))
                {
                    gaps.Add("AchtungMod.ForcedWork.HasForcedJob(Pawn, bool)");
                }
            }

            Ready = gaps.Count == 0;
            if (Ready)
            {
                return;
            }

            FeatureAvailability.SkipHandled(
                FeatureAvailability.AllowedAreaLockAchtung,
                "Allowed Area Lock Achtung option",
                string.Join("; ", gaps));
        }

        public static bool OrderActive(Pawn pawn)
        {
            if (!Ready || pawn == null)
            {
                return false;
            }

            try
            {
                object component = instance.GetValue(null, null);
                if (component == null)
                {
                    return false;
                }

                if (isPreparing != null && (bool)isPreparing.Invoke(component, new object[] { pawn }))
                {
                    return true;
                }

                return hasForcedJob != null
                    && (bool)hasForcedJob.Invoke(component, new object[] { pawn, false });
            }
            catch (Exception e)
            {
                Ready = false;
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.AllowedAreaLockAchtung,
                    "Allowed Area Lock Achtung option",
                    "call failed: " + e.GetType().Name);
                return false;
            }
        }
    }

    /// <summary>
    /// Hooks and the pocket test. A thrown call leaves that one decision vanilla and logs once.
    ///
    /// Хуки и проверка кармана. Сорвавшийся вызов оставляет это одно решение ванильным и пишет лог один раз.
    /// </summary>
    static class AllowedAreaLockHooks
    {
        const int CardinalCount = 4;

        static readonly int[] DirX = { 1, -1, 0, 0, 1, 1, -1, -1 };
        static readonly int[] DirZ = { 0, 0, 1, -1, 1, -1, 1, -1 };

        static readonly Dictionary<int, MapPocket> pockets = new Dictionary<int, MapPocket>();
        static readonly List<OffsetGrid> grids = new List<OffsetGrid>();
        static readonly List<OffsetGrid> retired = new List<OffsetGrid>();
        static readonly Dictionary<int, NearestHit> nearestByPawn = new Dictionary<int, NearestHit>();

        [ThreadStatic]
        static int hostilityDepth;

        [ThreadStatic]
        static int walkDepth;

        [ThreadStatic]
        static bool walkBefore;

        [ThreadStatic]
        static bool walkCaptured;

        public static void Install(Harmony harmony)
        {
            var done = new List<MethodBase>();
            try
            {
                Patch(harmony, done, AllowedAreaLockDeps.CanReach, null, nameof(CanReachPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.CreateRequest, null, nameof(CreateRequestPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.ProcessThing, nameof(ProcessThingPrefix), null);
                Patch(harmony, done, AllowedAreaLockDeps.SeekAllowedArea, null, nameof(SeekAllowedAreaPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.HostilityTryGiveJob, nameof(HostilityPrefix), null, nameof(HostilityFinalizer));
                Patch(harmony, done, AllowedAreaLockDeps.TryGetFleeJob, null, nameof(FleePostfix));
                Patch(harmony, done, AllowedAreaLockDeps.TryGetAttackJob, null, nameof(AttackPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.AreaMarkDirty, null, nameof(AreaPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.AreaInvert, null, nameof(AreaPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.AreaClear, null, nameof(AreaPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.AreaDelete, null, nameof(AreaPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.RecalcCell, nameof(WalkPrefix), nameof(WalkPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.RecalcCellNotified, nameof(WalkPrefix), nameof(WalkPostfix));
                Patch(harmony, done, AllowedAreaLockDeps.RecalcAll, null, nameof(RecalcAllPostfix));
                if (AllowedAreaLockDeps.MapDispose != null)
                {
                    Patch(harmony, done, AllowedAreaLockDeps.MapDispose, null, nameof(MapDisposePostfix));
                }
            }
            catch (Exception e)
            {
                for (int i = 0; i < done.Count; i++)
                {
                    harmony.Unpatch(done[i], HarmonyPatchType.All, harmony.Id);
                }

                FeatureAvailability.SkipHandled(
                    FeatureAvailability.AllowedAreaLock,
                    AllowedAreaLockFeatures.FeatureName,
                    "hook failed: " + e.GetType().Name);
                Log.Warning("[HSK kebab tweaks] " + AllowedAreaLockFeatures.FeatureName + " hook failed: " + e);
            }
        }

        static void Patch(Harmony harmony, List<MethodBase> done, MethodInfo original, string prefix, string postfix, string finalizer = null)
        {
            harmony.Patch(
                original,
                prefix: prefix == null ? null : new HarmonyMethod(typeof(AllowedAreaLockHooks), prefix),
                postfix: postfix == null ? null : new HarmonyMethod(typeof(AllowedAreaLockHooks), postfix),
                finalizer: finalizer == null ? null : new HarmonyMethod(typeof(AllowedAreaLockHooks), finalizer));
            done.Add(original);
        }

        /// <summary>
        /// Drops a work thing the colonist cannot touch without leaving the pocket.
        /// ProcessThing stores the closest distance before a postfix could reject the thing,
        /// so a later legal thing would lose. Skipping here is that reject, and the scan continues.
        ///
        /// Отбрасывает вещь, до которой колонист не дотронется, не выходя из кармана.
        /// ProcessThing запоминает дистанцию до того, как постфикс мог бы отвергнуть вещь,
        /// и более дальняя годная вещь тогда проигрывает. Пропуск здесь - этот отказ, перебор идёт дальше.
        /// </summary>
        public static bool ProcessThingPrefix(object __instance, Thing t)
        {
            try
            {
                if (t == null || AllowedAreaLockDeps.TraverseParmsField == null)
                {
                    return true;
                }

                object raw = AllowedAreaLockDeps.TraverseParmsField.GetValue(__instance);
                if (!(raw is TraverseParms parms) || parms.pawn == null)
                {
                    return true;
                }

                Pawn pawn = parms.pawn;
                if (!Constrained(pawn, out Area area, out bool outside))
                {
                    return true;
                }

                if (outside)
                {
                    return false;
                }

                PathEndMode mode = AllowedAreaLockDeps.PeModeField != null
                    ? (PathEndMode)AllowedAreaLockDeps.PeModeField.GetValue(__instance)
                    : PathEndMode.Touch;
                IntVec3 cell = t.SpawnedParentOrMe != null ? t.SpawnedParentOrMe.PositionHeld : t.PositionHeld;
                return AllowsCell(pawn, area, cell, mode);
            }
            catch (Exception e)
            {
                WarnOnce("process", e);
                return true;
            }
        }

        public static void CanReachPostfix(IntVec3 start, LocalTargetInfo dest, PathEndMode peMode, TraverseParms traverseParams, ref bool __result)
        {
            try
            {
                if (!__result || traverseParams.pawn == null)
                {
                    return;
                }

                Pawn pawn = traverseParams.pawn;
                if (!Constrained(pawn, out Area area, out bool outside))
                {
                    return;
                }

                if (dest.Cell == pawn.Position || dest.Cell == start && start == pawn.Position)
                {
                    return;
                }

                if (outside)
                {
                    if (!TryNearest(pawn, area, out IntVec3 nearest) || dest.Cell != nearest)
                    {
                        __result = false;
                    }

                    return;
                }

                if (!AllowsCell(pawn, area, dest.Cell, peMode))
                {
                    __result = false;
                }
            }
            catch (Exception e)
            {
                WarnOnce("canreach", e);
            }
        }

        public static void CreateRequestPostfix(PathRequest __result)
        {
            try
            {
                if (__result == null || __result.pawn == null)
                {
                    return;
                }

                Pawn pawn = __result.pawn;
                if (!Constrained(pawn, out Area area, out bool outside))
                {
                    return;
                }

                if (outside)
                {
                    if (!TryNearest(pawn, area, out IntVec3 nearest) || RequestCell(__result) != nearest)
                    {
                        __result.customizer = OffsetGrid.Get(__result, area, 0, null);
                    }

                    return;
                }

                int component = ComponentOf(pawn, area);
                if (component == 0)
                {
                    __result.customizer = OffsetGrid.Get(__result, area, 0, null);
                    return;
                }

                __result.customizer = OffsetGrid.Get(__result, area, component, Labels(pawn.Map, area));
            }
            catch (Exception e)
            {
                WarnOnce("request", e);
            }
        }

        public static void SeekAllowedAreaPostfix(Pawn pawn, ref Job __result)
        {
            try
            {
                if (!Constrained(pawn, out Area area, out bool outside) || !outside)
                {
                    return;
                }

                if (!TryNearest(pawn, area, out IntVec3 nearest))
                {
                    Release(ref __result, null);
                    return;
                }

                if (__result != null && __result.def == JobDefOf.Goto && __result.targetA.Cell == nearest)
                {
                    return;
                }

                Release(ref __result, JobMaker.MakeJob(JobDefOf.Goto, nearest));
            }
            catch (Exception e)
            {
                WarnOnce("seek", e);
            }
        }

        public static void HostilityPrefix()
        {
            hostilityDepth++;
        }

        public static Exception HostilityFinalizer(Exception __exception)
        {
            if (hostilityDepth > 0)
            {
                hostilityDepth--;
            }

            return __exception;
        }

        public static void FleePostfix(Pawn pawn, ref Job __result)
        {
            try
            {
                if (__result == null || !KebabTweaksSettings.IsAllowedAreaLockFleeAttackEnabled())
                {
                    return;
                }

                if (!Constrained(pawn, out Area area, out bool outside))
                {
                    return;
                }

                if (outside || !AllowsCell(pawn, area, __result.targetA.Cell, PathEndMode.OnCell))
                {
                    Release(ref __result, null);
                }
            }
            catch (Exception e)
            {
                WarnOnce("flee", e);
            }
        }

        public static void AttackPostfix(Pawn pawn, ref Job __result)
        {
            try
            {
                if (__result == null || !KebabTweaksSettings.IsAllowedAreaLockFleeAttackEnabled())
                {
                    return;
                }

                if (!Constrained(pawn, out Area area, out bool outside))
                {
                    return;
                }

                if (outside)
                {
                    Release(ref __result, null);
                    return;
                }

                if (__result.def == JobDefOf.AttackMelee)
                {
                    Thing target = __result.targetA.Thing;
                    IntVec3 cell = target != null ? target.PositionHeld : __result.targetA.Cell;
                    if (!AllowsCell(pawn, area, cell, PathEndMode.Touch))
                    {
                        Release(ref __result, null);
                    }
                }
            }
            catch (Exception e)
            {
                WarnOnce("attack", e);
            }
        }

        public static void AreaPostfix(Area __instance)
        {
            try
            {
                if (__instance?.Map == null)
                {
                    return;
                }

                Pocket(__instance.Map).BumpArea(__instance.ID);
            }
            catch (Exception e)
            {
                WarnOnce("area", e);
            }
        }

        public static void WalkPrefix(PathGrid __instance, IntVec3 c)
        {
            try
            {
                if (walkDepth++ == 0)
                {
                    walkCaptured = false;
                    if (__instance == null)
                    {
                        return;
                    }

                    Map map = GridMap(__instance);
                    if (map != null && c.InBounds(map))
                    {
                        walkBefore = __instance.WalkableFast(c);
                        walkCaptured = true;
                    }
                }
            }
            catch (Exception e)
            {
                walkCaptured = false;
                WarnOnce("walk", e);
            }
        }

        public static void WalkPostfix(PathGrid __instance, IntVec3 c)
        {
            try
            {
                if (walkDepth > 0)
                {
                    walkDepth--;
                }

                if (walkDepth != 0 || !walkCaptured || __instance == null)
                {
                    return;
                }

                Map map = GridMap(__instance);
                walkCaptured = false;
                if (map != null && c.InBounds(map) && __instance.WalkableFast(c) != walkBefore)
                {
                    Pocket(map).BumpAll();
                }
            }
            catch (Exception e)
            {
                walkCaptured = false;
                walkDepth = 0;
                WarnOnce("walk", e);
            }
        }

        public static void RecalcAllPostfix(PathGrid __instance)
        {
            try
            {
                if (__instance == null)
                {
                    return;
                }

                Map map = GridMap(__instance);
                if (map != null)
                {
                    Pocket(map).BumpAll();
                }
            }
            catch (Exception e)
            {
                WarnOnce("recalc", e);
            }
        }

        public static void MapDisposePostfix(Map __instance)
        {
            try
            {
                if (__instance == null)
                {
                    return;
                }

                if (pockets.TryGetValue(__instance.uniqueID, out MapPocket pocket))
                {
                    pocket.DisposeGrids();
                    pockets.Remove(__instance.uniqueID);
                }
            }
            catch (Exception e)
            {
                WarnOnce("dispose", e);
            }
        }

        static bool Constrained(Pawn pawn, out Area area, out bool outside)
        {
            area = null;
            outside = false;
            if (!KebabTweaksSettings.IsAllowedAreaLockEnabled() || pawn == null || !pawn.Spawned || !pawn.IsFreeColonist)
            {
                return false;
            }

            if (KebabTweaksSettings.IsAllowedAreaLockAchtungEnabled() && AllowedAreaLockAchtung.OrderActive(pawn))
            {
                return false;
            }

            if (!KebabTweaksSettings.IsAllowedAreaLockFleeAttackEnabled() && HostilityOpen(pawn))
            {
                return false;
            }

            area = PathUtility.GetAllowedArea(pawn);
            if (area == null)
            {
                return false;
            }

            int index = pawn.Map.cellIndices.CellToIndex(pawn.Position);
            outside = !area.GetCellBool(index);
            return true;
        }

        static bool HostilityOpen(Pawn pawn)
        {
            if (hostilityDepth > 0)
            {
                return true;
            }

            Job job = pawn.CurJob;
            if (job == null)
            {
                return false;
            }

            return job.def == JobDefOf.FleeAndCower
                || job.def == JobDefOf.AttackMelee
                || job.def == JobDefOf.AttackStatic;
        }

        static bool AllowsCell(Pawn pawn, Area area, IntVec3 cell, PathEndMode mode)
        {
            if (!cell.IsValid || !cell.InBounds(pawn.Map))
            {
                return false;
            }

            int index = pawn.Map.cellIndices.CellToIndex(cell);
            if (!area.GetCellBool(index))
            {
                return false;
            }

            int[] labels = Labels(pawn.Map, area);
            int component = ComponentOf(pawn, area);
            if (component == 0 || labels == null || index < 0 || index >= labels.Length)
            {
                return false;
            }

            if (labels[index] == component)
            {
                return true;
            }

            if (mode != PathEndMode.Touch && mode != PathEndMode.ClosestTouch)
            {
                return false;
            }

            for (int i = 0; i < 8; i++)
            {
                int x = cell.x + DirX[i];
                int z = cell.z + DirZ[i];
                if (!InBounds(pawn.Map, x, z))
                {
                    continue;
                }

                int neighbor = pawn.Map.cellIndices.CellToIndex(x, z);
                if (labels[neighbor] == component)
                {
                    return true;
                }
            }

            return false;
        }

        static int ComponentOf(Pawn pawn, Area area)
        {
            int[] labels = Labels(pawn.Map, area);
            if (labels == null)
            {
                return 0;
            }

            int index = pawn.Map.cellIndices.CellToIndex(pawn.Position);
            if (index < 0 || index >= labels.Length || !area.GetCellBool(index))
            {
                return 0;
            }

            if (labels[index] != 0)
            {
                return labels[index];
            }

            Flood(pawn, area, labels, index);
            return labels[index];
        }

        static int[] Labels(Map map, Area area)
        {
            return Pocket(map).LabelsFor(area.ID, map.cellIndices.NumGridCells);
        }

        public static int GenerationOf(Map map)
        {
            return Pocket(map).generation;
        }

        public static OffsetGrid FindGrid(int mapId, int generation, int areaId, int componentId, PathRequest.IPathGridCustomizer inner, int[] labels)
        {
            for (int i = 0; i < grids.Count; i++)
            {
                OffsetGrid grid = grids[i];
                if (grid.MapUnique == mapId
                    && grid.generation == generation
                    && grid.AreaId == areaId
                    && grid.ComponentId == componentId
                    && ReferenceEquals(grid.Inner, inner)
                    && ReferenceEquals(grid.Labels, labels))
                {
                    return grid;
                }
            }

            return null;
        }

        public static void Remember(OffsetGrid grid)
        {
            grids.Add(grid);
        }

        /// <summary>
        /// Fills one painted pocket from the colonist's cell. Diagonal steps use the same
        /// corner block as the path grid. The result is remembered until the area or walkability changes.
        ///
        /// Заполняет один закрашенный карман от клетки колониста. Диагональ режется тем же углом,
        /// что и сетка пути. Результат помнится, пока не изменятся зона или проходимость.
        /// </summary>
        static void Flood(Pawn pawn, Area area, int[] labels, int start)
        {
            Map map = pawn.Map;
            PathingContext context = Context(pawn);
            if (context?.pathGrid == null || !context.pathGrid.WalkableFast(start))
            {
                return;
            }

            MapPocket pocket = Pocket(map);
            int id = pocket.TakeId(area.ID);
            if (id == int.MaxValue)
            {
                pocket.BumpArea(area.ID);
                labels = Labels(map, area);
                id = pocket.TakeId(area.ID);
            }

            labels[start] = id;
            int[] queue = pocket.queue;
            int head = 0;
            int tail = 0;
            queue[tail++] = start;
            bool bash = Bash(pawn);
            int count = map.cellIndices.NumGridCells;
            while (head < tail)
            {
                int index = queue[head++];

                IntVec3 cell = map.cellIndices.IndexToCell(index);
                for (int d = 0; d < 8; d++)
                {
                    int x = cell.x + DirX[d];
                    int z = cell.z + DirZ[d];
                    if (!InBounds(map, x, z))
                    {
                        continue;
                    }

                    int next = map.cellIndices.CellToIndex(x, z);
                    if (next < 0 || next >= count || labels[next] != 0 || !area.GetCellBool(next))
                    {
                        continue;
                    }

                    if (!context.pathGrid.WalkableFast(next))
                    {
                        continue;
                    }

                    if (d >= CardinalCount && DiagonalBlocked(map, context, bash, cell.x, cell.z, DirX[d], DirZ[d]))
                    {
                        continue;
                    }

                    labels[next] = id;
                    if (tail >= queue.Length)
                    {
                        return;
                    }

                    queue[tail++] = next;
                }
            }
        }

        static bool TryNearest(Pawn pawn, Area area, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            MapPocket pocket = Pocket(pawn.Map);
            int key = pawn.thingIDNumber;
            int pos = pawn.Map.cellIndices.CellToIndex(pawn.Position);
            if (nearestByPawn.TryGetValue(key, out NearestHit hit)
                && hit.generation == pocket.generation
                && hit.areaId == area.ID
                && hit.pos == pos)
            {
                cell = hit.cell;
                return hit.found;
            }

            bool found = SearchNearest(pawn, area, out cell);
            nearestByPawn[key] = new NearestHit
            {
                generation = pocket.generation,
                areaId = area.ID,
                pos = pos,
                cell = cell,
                found = found
            };
            return found;
        }

        /// <summary>
        /// Walks real steps from the colonist and stops on the first painted cell. No straight-line cut.
        ///
        /// Идёт реальными шагами от колониста и останавливается на первой закрашенной клетке. Без среза по линейке.
        /// </summary>
        static bool SearchNearest(Pawn pawn, Area area, out IntVec3 foundCell)
        {
            foundCell = IntVec3.Invalid;
            Map map = pawn.Map;
            PathingContext context = Context(pawn);
            if (context?.pathGrid == null)
            {
                return false;
            }

            MapPocket pocket = Pocket(map);
            int count = map.cellIndices.NumGridCells;
            if (pocket.seen == null || pocket.seen.Length != count)
            {
                pocket.seen = new int[count];
                pocket.stamp = 0;
            }

            if (++pocket.stamp == int.MaxValue)
            {
                Array.Clear(pocket.seen, 0, pocket.seen.Length);
                pocket.stamp = 1;
            }

            int stamp = pocket.stamp;
            int start = map.cellIndices.CellToIndex(pawn.Position);
            int[] queue = pocket.queue;
            int head = 0;
            int tail = 0;
            pocket.seen[start] = stamp;
            queue[tail++] = start;
            bool bash = Bash(pawn);
            while (head < tail)
            {
                int index = queue[head++];

                IntVec3 cell = map.cellIndices.IndexToCell(index);
                for (int d = 0; d < 8; d++)
                {
                    int x = cell.x + DirX[d];
                    int z = cell.z + DirZ[d];
                    if (!InBounds(map, x, z))
                    {
                        continue;
                    }

                    int next = map.cellIndices.CellToIndex(x, z);
                    if (next < 0 || next >= count || pocket.seen[next] == stamp)
                    {
                        continue;
                    }

                    if (!context.pathGrid.WalkableFast(next))
                    {
                        continue;
                    }

                    if (d >= CardinalCount && DiagonalBlocked(map, context, bash, cell.x, cell.z, DirX[d], DirZ[d]))
                    {
                        continue;
                    }

                    pocket.seen[next] = stamp;
                    if (area.GetCellBool(next))
                    {
                        foundCell = map.cellIndices.IndexToCell(next);
                        return true;
                    }

                    if (tail >= queue.Length)
                    {
                        return false;
                    }

                    queue[tail++] = next;
                }
            }

            return false;
        }

        static bool DiagonalBlocked(Map map, PathingContext context, bool bash, int x, int z, int dx, int dz)
        {
            return SideBlocks(map, context, bash, x + dx, z) && SideBlocks(map, context, bash, x, z + dz);
        }

        static bool SideBlocks(Map map, PathingContext context, bool bash, int x, int z)
        {
            if (!InBounds(map, x, z))
            {
                return true;
            }

            int index = map.cellIndices.CellToIndex(x, z);
            return PathUtility.BlocksDiagonalMovement(index, context, bash);
        }

        static PathingContext Context(Pawn pawn)
        {
            object pathing = AllowedAreaLockDeps.PathingOf(pawn.Map);
            if (pathing == null || AllowedAreaLockDeps.PathingFor == null)
            {
                return null;
            }

            return AllowedAreaLockDeps.PathingFor.Invoke(pathing, new object[] { TraverseParms.For(pawn) }) as PathingContext;
        }

        static bool Bash(Pawn pawn)
        {
            if (AllowedAreaLockDeps.CanBashFencesField == null)
            {
                return false;
            }

            object value = AllowedAreaLockDeps.CanBashFencesField.GetValue(TraverseParms.For(pawn));
            return value is bool flag && flag;
        }

        static bool InBounds(Map map, int x, int z)
        {
            return x >= 0 && z >= 0 && x < map.Size.x && z < map.Size.z;
        }

        static MapPocket Pocket(Map map)
        {
            if (!pockets.TryGetValue(map.uniqueID, out MapPocket pocket))
            {
                pocket = new MapPocket(map.uniqueID);
                pockets.Add(map.uniqueID, pocket);
            }

            return pocket;
        }

        static IntVec3 RequestCell(PathRequest request)
        {
            object raw = AllowedAreaLockDeps.DestField.GetValue(request);
            if (raw is LocalTargetInfo info)
            {
                return info.Cell;
            }

            return IntVec3.Invalid;
        }

        static Map GridMap(PathGrid grid)
        {
            return AllowedAreaLockDeps.PathGridMapField?.GetValue(grid) as Map;
        }

        static void Release(ref Job job, Job next)
        {
            Job previous = job;
            job = next;
            if (previous != null && previous != next)
            {
                JobMaker.ReturnToPool(previous);
            }
        }

        static void WarnOnce(string key, Exception e)
        {
            FeatureAvailability.WarnOnce(
                "allowed-area-lock-" + key,
                "[HSK kebab tweaks] Allowed Area Lock Patch left this call vanilla: " + e.GetType().Name);
        }

        sealed class AreaSheet
        {
            public int nextId;
            public int[] labels;
        }

        sealed class MapPocket
        {
            public readonly int mapId;
            public int generation = 1;
            public int[] queue;
            public int[] seen;
            public int stamp;
            readonly Dictionary<int, AreaSheet> sheets = new Dictionary<int, AreaSheet>();

            public MapPocket(int mapId)
            {
                this.mapId = mapId;
            }

            public int[] LabelsFor(int areaId, int cells)
            {
                if (queue == null || queue.Length != cells)
                {
                    queue = new int[Math.Max(cells, 1)];
                }

                if (sheets.TryGetValue(areaId, out AreaSheet sheet) && sheet.labels != null && sheet.labels.Length == cells)
                {
                    return sheet.labels;
                }

                sheet = new AreaSheet { labels = new int[cells] };
                sheets[areaId] = sheet;
                nearestByPawn.Clear();
                return sheet.labels;
            }

            public int TakeId(int areaId)
            {
                return ++sheets[areaId].nextId;
            }

            public void BumpArea(int areaId)
            {
                generation++;
                sheets.Remove(areaId);
                nearestByPawn.Clear();
                RetireOldGrids();
            }

            public void BumpAll()
            {
                generation++;
                sheets.Clear();
                nearestByPawn.Clear();
                RetireOldGrids();
            }

            public void DisposeGrids()
            {
                RetireOldGrids();
                DisposeList(grids);
                DisposeList(retired);
            }

            void RetireOldGrids()
            {
                for (int i = grids.Count - 1; i >= 0; i--)
                {
                    OffsetGrid grid = grids[i];
                    if (grid.MapUnique == mapId && grid.generation != generation)
                    {
                        retired.Add(grid);
                        grids.RemoveAt(i);
                    }
                }
            }

            void DisposeList(List<OffsetGrid> list)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i].MapUnique == mapId)
                    {
                        list[i].Dispose();
                        list.RemoveAt(i);
                    }
                }
            }
        }

        struct NearestHit
        {
            public int generation;
            public int areaId;
            public int pos;
            public IntVec3 cell;
            public bool found;
        }
    }

    /// <summary>
    /// One path-cost grid for one pocket. Cells outside that pocket are impassable.
    /// A reject grid uses pocket 0 and blocks every cell. The previous customizer is copied first.
    ///
    /// Одна сетка цены пути для одного кармана. Клетки вне него непроходимы.
    /// Сетка отказа - карман 0, закрывает все клетки. Прежний customizer сначала копируется.
    /// </summary>
    sealed class OffsetGrid : PathRequest.IPathGridCustomizer, IDisposable
    {
        public readonly int MapUnique;
        public readonly int generation;
        public readonly int AreaId;
        public readonly int ComponentId;
        public readonly PathRequest.IPathGridCustomizer Inner;
        public readonly int[] Labels;
        readonly int cells;
        NativeArray<ushort> grid;
        bool ready;

        OffsetGrid(int mapUnique, int generation, int areaId, int componentId, PathRequest.IPathGridCustomizer inner, int[] labels, int cells)
        {
            MapUnique = mapUnique;
            this.generation = generation;
            AreaId = areaId;
            ComponentId = componentId;
            Inner = inner;
            Labels = labels;
            this.cells = cells;
        }

        public static PathRequest.IPathGridCustomizer Get(PathRequest request, Area area, int componentId, int[] labels)
        {
            Map map = request.map;
            int generation = AllowedAreaLockHooks.GenerationOf(map);
            int cells = map.cellIndices.NumGridCells;
            OffsetGrid found = AllowedAreaLockHooks.FindGrid(map.uniqueID, generation, area.ID, componentId, request.customizer, labels);
            if (found != null)
            {
                return found;
            }

            var created = new OffsetGrid(map.uniqueID, generation, area.ID, componentId, request.customizer, labels, cells);
            AllowedAreaLockHooks.Remember(created);
            return created;
        }

        public NativeArray<ushort> GetOffsetGrid()
        {
            if (ready)
            {
                return grid;
            }

            int count = Labels != null ? Labels.Length : cells;
            if (count <= 0 && Inner != null)
            {
                try
                {
                    NativeArray<ushort> source = Inner.GetOffsetGrid();
                    count = source.IsCreated ? source.Length : 0;
                }
                catch (Exception)
                {
                    count = 0;
                }
            }

            if (count <= 0)
            {
                grid = new NativeArray<ushort>(1, Allocator.Persistent);
                grid[0] = 10000;
                ready = true;
                return grid;
            }

            grid = new NativeArray<ushort>(count, Allocator.Persistent);
            if (Inner != null)
            {
                try
                {
                    NativeArray<ushort> source = Inner.GetOffsetGrid();
                    if (source.IsCreated && source.Length == count)
                    {
                        NativeArray<ushort>.Copy(source, grid);
                    }
                }
                catch (Exception e)
                {
                    FeatureAvailability.WarnOnce(
                        "allowed-area-lock-inner",
                        "[HSK kebab tweaks] Allowed Area Lock Patch ignored the previous path costs: " + e.GetType().Name);
                }
            }

            if (ComponentId == 0 || Labels == null)
            {
                for (int i = 0; i < count; i++)
                {
                    grid[i] = 10000;
                }
            }
            else
            {
                int n = Math.Min(count, Labels.Length);
                for (int i = 0; i < n; i++)
                {
                    if (Labels[i] != ComponentId)
                    {
                        grid[i] = 10000;
                    }
                }
            }

            ready = true;
            return grid;
        }

        public void Dispose()
        {
            if (grid.IsCreated)
            {
                grid.Dispose();
            }

            ready = true;
        }
    }

#endif
}
