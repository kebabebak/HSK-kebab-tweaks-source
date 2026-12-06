using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: SK.Building_Celldoor.PawnCanOpen replaces Building_Door.PawnCanOpen, so the vanilla
    /// pen clause never runs. A colony animal passes GenAI.MachinesLike and opens a cell door,
    /// including an animal with roamMtbDays.
    ///
    /// Fix: A postfix clears a true result when the pawn is fence blocked, the door is not a flap,
    /// and no other pawn this method allows is leading it. The hook is installed only when Core SK
    /// is active and that override still returns bool for one Pawn named p, still calls
    /// MachinesLike, get_IsPrisonerOfColony, and get_IsSlaveOfColony, and does not already read
    /// FenceBlocked or roamerCanOpen. Any miss skips the hook. No Core SK type is named in a
    /// signature. A prisoner, a slave, and an animal that is not fence blocked stay on the original
    /// result. An already false result stays false. Off or a throw leaves the original result.
    ///
    /// Проблема: SK.Building_Celldoor.PawnCanOpen заменяет Building_Door.PawnCanOpen, поэтому
    /// ванильная проверка загона не выполняется. Животное поселения проходит GenAI.MachinesLike и
    /// открывает дверь камеры, в том числе животное с roamMtbDays.
    ///
    /// Исправление: postfix снимает истинный результат, когда пешка fence blocked, дверь не лаз и
    /// её не ведёт другая пешка, которую этот метод уже пускает. Хук ставится, только когда Core SK
    /// активен, это переопределение всё ещё возвращает bool для одной Pawn с именем p, всё ещё зовёт
    /// MachinesLike, get_IsPrisonerOfColony и get_IsSlaveOfColony и ещё не читает FenceBlocked или
    /// roamerCanOpen. Любой промах пропускает хук. Тип Core SK в сигнатуре не назван. Пленник, раб
    /// и животное без fence blocked остаются на исходном результате. Уже ложный результат остаётся
    /// ложным. Выключенный фикс или исключение оставляют исходный результат.
    /// </summary>
    public static class CellDoorFixFeatures
    {
        const string CorePackageId = "skyarkhangel.HSK";
        const string CellDoorTypeName = "SK.Building_Celldoor";
        const string CellDoorTypeNameXml = "SK.Building_CellDoor";
        const string FeatureName = "Cell Door Fix";

        static bool postfixFailed;

        /// <summary>
        /// Veils the row when Core SK is absent or a call this hook depends on is missing.
        ///
        /// Вешает вуаль, если нет Core SK или пропал вызов, от которого зависит этот хук.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(CorePackageId))
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.CellDoor,
                    FeatureName,
                    FeatureAvailability.CoreSk);
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CellDoor,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the cell-door postfix when every dependent call is present.
        ///
        /// Ставит postfix двери камеры, когда все зависимые вызовы на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                MethodInfo method = FindCellDoor();
                if (method == null)
                {
                    NoteIfMissing();
                    return;
                }

                harmony.Patch(
                    method,
                    postfix: new HarmonyMethod(
                        typeof(CellDoorFixFeatures),
                        nameof(PawnCanOpen_Postfix))
                    {
                        priority = Priority.Last
                    });
                Log.Message("[HSK kebab tweaks] Cell Door Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CellDoor,
                    FeatureName,
                    "the cell door hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Cell Door Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Refuses a fence-blocked pawn that is not led by someone this door already allows.
        /// Returns the original result while the fix is off. A rope that points at the same pawn
        /// does not re-enter this method.
        ///
        /// Не пускает fence-blocked пешку, которую не ведёт тот, кого эта дверь уже пускает.
        /// Пока фикс выключен, оставляет исходный результат. Поводок на ту же пешку не входит
        /// в этот метод снова.
        /// </summary>
        [HarmonyPriority(Priority.Last)]
        public static void PawnCanOpen_Postfix(Building_Door __instance, Pawn p, ref bool __result)
        {
            if (!KebabTweaksSettings.IsCellDoorFixEnabled() || !__result || __instance?.def == null || p?.RaceProps == null)
            {
                return;
            }

            try
            {
                if (!IsFenceBlocked(p))
                {
                    return;
                }

                BuildingProperties building = __instance.def.building;
                if (building == null || building.roamerCanOpen)
                {
                    return;
                }

                if (p.roping != null && p.roping.IsRopedByPawn)
                {
                    Pawn leader = p.roping.RopedByPawn;
                    if (leader != null && leader != p && __instance.PawnCanOpen(leader))
                    {
                        return;
                    }
                }

                __result = false;
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Error("[HSK kebab tweaks] Cell Door Fix failed, leaving the original door result: " + e);
                }
            }
        }

        static bool IsFenceBlocked(Pawn pawn)
        {
#if RIMWORLD_1_6
            return pawn.FenceBlocked;
#else
            return pawn.RaceProps.FenceBlocked;
#endif
        }

        static string MissingRequirement()
        {
            if (!ModsConfig.IsActive(CorePackageId))
            {
                return "Core SK (skyarkhangel.HSK) is not active.";
            }

            Type type = CellDoorType();
            if (type == null)
            {
                return "SK.Building_Celldoor was not found.";
            }

            MethodInfo method = FindDeclaredOpen(type);
            if (method == null)
            {
                return "SK.Building_Celldoor.PawnCanOpen was not found, or it no longer returns bool for one Pawn named p.";
            }

            if (HasPenClause(method))
            {
                return "SK.Building_Celldoor.PawnCanOpen already reads FenceBlocked or roamerCanOpen.";
            }

            if (FirstCall(method, "Verse.AI.GenAI", "MachinesLike") < 0 ||
                FirstCall(method, "Verse.Pawn", "get_IsPrisonerOfColony") < 0 ||
                FirstCall(method, "Verse.Pawn", "get_IsSlaveOfColony") < 0)
            {
                return "SK.Building_Celldoor.PawnCanOpen no longer calls MachinesLike, get_IsPrisonerOfColony, and get_IsSlaveOfColony.";
            }

            return null;
        }

        static MethodInfo FindCellDoor()
        {
            if (MissingRequirement() != null)
            {
                return null;
            }

            return FindDeclaredOpen(CellDoorType());
        }

        static Type CellDoorType()
        {
            Type type = AccessTools.TypeByName(CellDoorTypeName);
            if (type == null)
            {
                type = AccessTools.TypeByName(CellDoorTypeNameXml);
            }

            return type;
        }

        static MethodInfo FindDeclaredOpen(Type type)
        {
            if (type == null)
            {
                return null;
            }

            MethodInfo method = AccessTools.Method(type, "PawnCanOpen");
            if (method == null || method.IsStatic || method.DeclaringType != type || method.ReturnType != typeof(bool))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 1 || parameters[0].ParameterType != typeof(Pawn) || parameters[0].Name != "p")
            {
                return null;
            }

            return method;
        }

        static bool HasPenClause(MethodInfo method)
        {
            if (FirstCall(method, "Verse.Pawn", "get_FenceBlocked") >= 0)
            {
                return true;
            }

            if (FirstCall(method, "RimWorld.RaceProperties", "get_FenceBlocked") >= 0)
            {
                return true;
            }

            return FirstLoad(method, "RimWorld.BuildingProperties", "roamerCanOpen") >= 0;
        }

        static int FirstCall(MethodInfo method, string typeFullName, string memberName)
        {
            return FirstReference(method, typeFullName, memberName, field: false);
        }

        static int FirstLoad(MethodInfo method, string typeFullName, string memberName)
        {
            return FirstReference(method, typeFullName, memberName, field: true);
        }

        static int FirstReference(MethodInfo method, string typeFullName, string memberName, bool field)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || typeFullName == null || memberName == null)
            {
                return -1;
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
                            return i;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return i;
                        }
                    }
                }
                catch
                {
                }
            }

            return -1;
        }
    }
}
