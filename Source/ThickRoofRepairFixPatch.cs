using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: a construction colonist keeps the job repairing roof on a cell that is already at
    /// full hit points, including a thick mountain roof that still looks whole. The repair set
    /// still contains that cell. Repair adds hit points only while they are below the maximum
    /// and removes the cell only when an increment reaches that maximum, so the job ends and is
    /// issued again. The pawn stands there.
    ///
    /// Fix: a postfix on HasJobOnCell refuses the job when hit points are already at the maximum.
    /// Postfixes on ReconcileRepairSet and InitializeNaturalRoofsStuff remove those cells from
    /// the set. A cell that is still short stays queued and still repairs one point at a time.
    /// At startup the fix resolves one instance HasJobOnCell returning bool with Pawn, IntVec3,
    /// and bool; ReconcileRepairSet with no arguments; InitializeNaturalRoofsStuff with one bool;
    /// GetHitPoints and GetMaxHitPoints each taking IntVec3 and returning short; RoofsNeedingRepair
    /// as a HashSet of int; and Map.GetComponent closed over the grid type. Any other shape skips
    /// the hooks. No Stratum type is named in a signature. A throw, or a hit-point value that is
    /// not a short, is logged once and the postfixes stop changing the job and the set. Leftover
    /// when any one site is already in Stratum: HasJobOnCell calls GetHitPoints and GetMaxHitPoints,
    /// InitializeNaturalRoofsStuff calls HashSet.Remove, or the ReconcileRepairSet predicate calls
    /// GetMaxHitPoints. One site turns the whole fix off. Stratum absent stays current.
    ///
    /// Проблема: колонист-строитель снова и снова берёт работу починки крыши на клетке, у которой
    /// прочность уже полная, в том числе на толстой горной крыше, которая всё ещё выглядит целой.
    /// Очередь ремонта эту клетку всё ещё держит. Починка прибавляет прочность только пока она
    /// ниже максимума и снимает клетку только когда единица добрала этот максимум, поэтому работа
    /// кончается и выдаётся снова. Пешка стоит на месте.
    ///
    /// Исправление: постфикс HasJobOnCell не даёт работу, если прочность уже на максимуме.
    /// Постфиксы ReconcileRepairSet и InitializeNaturalRoofsStuff снимают такие клетки с очереди.
    /// Клетка, которой ещё не хватает прочности, остаётся в очереди и по-прежнему чинится по одной
    /// единице. На старте фикс ищет один экземплярный HasJobOnCell с возвратом bool и аргументами
    /// Pawn, IntVec3 и bool; ReconcileRepairSet без аргументов; InitializeNaturalRoofsStuff с одним
    /// bool; GetHitPoints и GetMaxHitPoints с IntVec3 и возвратом short; RoofsNeedingRepair как
    /// HashSet int; и Map.GetComponent, закрытый типом сетки. Любая другая форма хуки не ставит.
    /// Тип Stratum в сигнатуре не назван. Исключение или прочность не типа short пишется один раз,
    /// и постфиксы перестают менять работу и очередь. Leftover, если в Stratum уже есть хотя бы одно
    /// место: HasJobOnCell зовёт GetHitPoints и GetMaxHitPoints, InitializeNaturalRoofsStuff зовёт
    /// HashSet.Remove, или предикат ReconcileRepairSet зовёт GetMaxHitPoints. Одно место выключает
    /// фикс целиком. Без Stratum фикс остаётся актуальным.
    /// </summary>
    public static class ThickRoofRepairFixFeatures
    {
        const string StratumPackageId = "SolarWeb.Stratum";
        const string GridTypeName = "SolarWeb.Stratum.MapComponents.RoofIntegrityGrid";
        const string GiverTypeName = "SolarWeb.Stratum.AI.WorkGivers.RepairCustomRoof";

        static MethodInfo hasJob;
        static MethodInfo reconcile;
        static MethodInfo initStuff;
        static MethodInfo getHitPoints;
        static MethodInfo getMaxHitPoints;
        static MethodInfo getComponent;
        static PropertyInfo needingRepair;
        static bool? ready;
        static bool failed;
        static bool loggedFailure;

        /// <summary>
        /// Veils the row when Stratum is not loaded, and when the repair members are not the shape this fix calls.
        ///
        /// Вешает вуаль, если Stratum не загружен и если члены починки - не той формы, которую зовёт этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(StratumPackageId))
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.ThickRoofRepair,
                    "Thick Roof Repair Fix",
                    "Stratum (SolarWeb.Stratum)");
                return;
            }

            if (!Resolve())
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.ThickRoofRepair,
                    "Thick Roof Repair Fix",
                    "Stratum roof repair members are not the shape this fix calls.");
            }
        }

        /// <summary>
        /// Installs the three postfixes. Removes any of them again when the install does not finish.
        ///
        /// Ставит три постфикса. Снимает уже поставленные, если установка не закончилась.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            List<MethodInfo> installed = null;
            try
            {
                if (!Resolve())
                {
                    NoteIfMissing();
                    return;
                }

                installed = new List<MethodInfo>();
                Patch(harmony, hasJob, nameof(HasJobOnCell_Postfix), installed);
                Patch(harmony, reconcile, nameof(DropFull_Postfix), installed);
                Patch(harmony, initStuff, nameof(DropFull_Postfix), installed);
                Log.Message("[HSK kebab tweaks] Thick Roof Repair Fix loaded.");
            }
            catch (Exception e)
            {
                if (installed != null)
                {
                    for (int i = 0; i < installed.Count; i++)
                    {
                        harmony.Unpatch(installed[i], HarmonyPatchType.Postfix, harmony.Id);
                    }
                }

                Log.Error("[HSK kebab tweaks] Thick Roof Repair Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Refuses a repair job on a cell that is already at full hit points. Leaves a refusal from Stratum as it is.
        ///
        /// Не даёт работу починки на клетке, где прочность уже полная. Отказ самого Stratum оставляет как был.
        /// </summary>
        public static void HasJobOnCell_Postfix(Pawn pawn, IntVec3 cell, ref bool __result)
        {
            if (!__result || failed)
            {
                return;
            }

            try
            {
                if (!KebabTweaksSettings.IsThickRoofRepairFixEnabled() || pawn == null)
                {
                    return;
                }

                object grid = GridOn(pawn.Map);
                if (grid == null)
                {
                    return;
                }

                if (AlreadyFull(grid, cell))
                {
                    __result = false;
                }
            }
            catch (Exception e)
            {
                Fail(e);
            }
        }

        /// <summary>
        /// Drops cells that are already at full hit points from the repair set after Stratum reconciles or assigns natural stuff.
        ///
        /// Снимает с очереди ремонта клетки, у которых прочность уже полная, после сверки Stratum или назначения материала натуральной крыше.
        /// </summary>
        public static void DropFull_Postfix(object __instance)
        {
            if (failed || __instance == null)
            {
                return;
            }

            try
            {
                if (!KebabTweaksSettings.IsThickRoofRepairFixEnabled())
                {
                    return;
                }

                DropFull(__instance);
            }
            catch (Exception e)
            {
                Fail(e);
            }
        }

        /// <summary>
        /// Resolves every member the postfixes call. A second look returns the first answer.
        ///
        /// Находит каждый член, который зовут постфиксы. Повторный взгляд возвращает первый ответ.
        /// </summary>
        static bool Resolve()
        {
            if (ready.HasValue)
            {
                return ready.Value;
            }

            bool ok = false;
            try
            {
                ok = ResolveMembers();
            }
            catch (Exception e)
            {
                Log.Error("[HSK kebab tweaks] Thick Roof Repair Fix failed to resolve: " + e);
            }

            ready = ok;
            return ok;
        }

        static bool ResolveMembers()
        {
            Type grid = AccessTools.TypeByName(GridTypeName);
            Type giver = AccessTools.TypeByName(GiverTypeName);
            if (grid == null || giver == null)
            {
                return false;
            }

            hasJob = OnlyDeclared(giver, "HasJobOnCell");
            reconcile = OnlyDeclared(grid, "ReconcileRepairSet");
            initStuff = OnlyDeclared(grid, "InitializeNaturalRoofsStuff");
            getHitPoints = OnlyDeclared(grid, "GetHitPoints");
            getMaxHitPoints = OnlyDeclared(grid, "GetMaxHitPoints");
            needingRepair = AccessTools.Property(grid, "RoofsNeedingRepair");
            MethodInfo openGet = OpenGetComponent();
            if (!Shape(hasJob, typeof(bool), typeof(Pawn), typeof(IntVec3), typeof(bool)) ||
                !Shape(reconcile, typeof(void)) ||
                !Shape(initStuff, typeof(void), typeof(bool)) ||
                !Shape(getHitPoints, typeof(short), typeof(IntVec3)) ||
                !Shape(getMaxHitPoints, typeof(short), typeof(IntVec3)) ||
                needingRepair == null ||
                needingRepair.GetMethod == null ||
                needingRepair.GetMethod.IsStatic ||
                needingRepair.PropertyType != typeof(HashSet<int>) ||
                openGet == null)
            {
                return false;
            }

            getComponent = openGet.MakeGenericMethod(grid);
            return getComponent != null && getComponent.ReturnType != typeof(void);
        }

        static void DropFull(object grid)
        {
            Map map = (grid as MapComponent)?.map;
            object setObject = needingRepair.GetValue(grid);
            HashSet<int> set = setObject as HashSet<int>;
            if (map == null || set == null || set.Count == 0)
            {
                if (setObject != null && set == null)
                {
                    Fail(new InvalidCastException("RoofsNeedingRepair is not a HashSet of int."));
                }

                return;
            }

            int[] indices = new int[set.Count];
            set.CopyTo(indices);
            List<int> drop = null;
            for (int i = 0; i < indices.Length; i++)
            {
                if (failed)
                {
                    return;
                }

                int index = indices[i];
                if (index < 0 || index >= map.cellIndices.NumGridCells)
                {
                    continue;
                }

                IntVec3 cell = map.cellIndices.IndexToCell(index);
                if (!cell.InBounds(map) || !AlreadyFull(grid, cell))
                {
                    continue;
                }

                if (drop == null)
                {
                    drop = new List<int>();
                }

                drop.Add(index);
            }

            if (drop == null || failed)
            {
                return;
            }

            for (int i = 0; i < drop.Count; i++)
            {
                set.Remove(drop[i]);
            }
        }

        static bool AlreadyFull(object grid, IntVec3 cell)
        {
            object[] args = new object[] { cell };
            object hpObject = getHitPoints.Invoke(grid, args);
            object maxObject = getMaxHitPoints.Invoke(grid, args);
            if (hpObject is short hp && maxObject is short maxHP)
            {
                return maxHP > 0 && hp >= maxHP;
            }

            Fail(new InvalidCastException("Roof hit points are not Int16."));
            return false;
        }

        static object GridOn(Map map)
        {
            if (map == null || getComponent == null)
            {
                return null;
            }

            return getComponent.Invoke(map, null);
        }

        static void Patch(Harmony harmony, MethodInfo method, string postfix, List<MethodInfo> installed)
        {
            harmony.Patch(method, postfix: new HarmonyMethod(typeof(ThickRoofRepairFixFeatures), postfix));
            installed.Add(method);
        }

        static MethodInfo OnlyDeclared(Type type, string name)
        {
            MethodInfo found = null;
            foreach (MethodInfo method in AccessTools.GetDeclaredMethods(type))
            {
                if (method.Name != name)
                {
                    continue;
                }

                if (found != null)
                {
                    return null;
                }

                found = method;
            }

            return found;
        }

        static MethodInfo OpenGetComponent()
        {
            MethodInfo found = null;
            foreach (MethodInfo method in typeof(Map).GetMethods(BindingFlags.Instance | BindingFlags.Public))
            {
                if (method.Name != "GetComponent" || !method.IsGenericMethodDefinition || method.GetParameters().Length != 0)
                {
                    continue;
                }

                if (found != null)
                {
                    return null;
                }

                found = method;
            }

            return found;
        }

        static bool Shape(MethodInfo method, Type returnType, params Type[] parameters)
        {
            if (method == null || method.IsStatic || method.ReturnType != returnType)
            {
                return false;
            }

            ParameterInfo[] actual = method.GetParameters();
            if (actual.Length != parameters.Length)
            {
                return false;
            }

            for (int i = 0; i < actual.Length; i++)
            {
                if (actual[i].ParameterType != parameters[i])
                {
                    return false;
                }
            }

            return true;
        }

        static void Fail(Exception e)
        {
            failed = true;
            if (loggedFailure)
            {
                return;
            }

            loggedFailure = true;
            Log.Error("[HSK kebab tweaks] Thick Roof Repair Fix stopped: " + e);
        }
    }
}
