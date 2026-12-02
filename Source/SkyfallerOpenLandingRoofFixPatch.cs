using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: Stratum Skyfaller_Patch.HitRoof_Prefix calls InterceptDropPodByRoof, then spends
    /// the skyfaller's BaseMaxHitPoints on every buildable roof in the rect expanded around
    /// OccupiedRect. Vanilla Skyfaller.HitRoof returns before DropRoofInCells when no occupied
    /// cell is roofed, so an open landing does not touch the neighbor. This prefix runs first.
    /// A roof brought to 0 hit points collapses through RoofCollapserImmediate and crushes that
    /// cell. TradeDropSpot aims at an open cell, and any other skyfaller that lands in the open
    /// takes the same path. A skyfaller standing under a roof, and a roof on another map level
    /// reported by the hook, still need the existing damage and bounce.
    ///
    /// Fix: A transpiler inserts a return true after the OccupiedRect store and before ExpandedBy
    /// when no occupied cell is roofed. The hook has already run. Vanilla HitRoof then returns
    /// on its own. A Harmony prefix that returns false on HitRoof would skip that hook and
    /// vanilla. A prefix that returns false on HitRoof_Prefix would skip the hook. A postfix
    /// cannot put the subtracted hit points back. The hook is not installed when Stratum is
    /// absent or HitRoof_Prefix does not store one OccupiedRect result before ExpandedBy.
    /// No Stratum type is named in a signature. Leftover when that prefix already calls Roofed
    /// after OccupiedRect and can return true before ExpandedBy. Stratum absent stays current.
    ///
    /// Проблема: префикс Stratum Skyfaller_Patch.HitRoof_Prefix зовёт InterceptDropPodByRoof,
    /// затем списывает BaseMaxHitPoints скайфоллера с каждой строящейся крыши в прямоугольнике,
    /// расширенном вокруг OccupiedRect. Ванильный Skyfaller.HitRoof выходит до DropRoofInCells,
    /// если ни одна занятая клетка не под крышей, и соседнюю крышу не трогает. Этот префикс
    /// выполняется раньше. Крыша, доведённая до 0 прочности, обваливается через
    /// RoofCollapserImmediate и давит эту клетку. TradeDropSpot целится в открытую клетку,
    /// и любой другой скайфоллер с открытой посадкой идёт тем же путём. Скайфоллер, который
    /// стоит под крышей, и крыша другого этажа, о которой сообщил хук, по-прежнему нуждаются
    /// в прежнем уроне и отскоке.
    ///
    /// Исправление: транспайлер вставляет return true после записи OccupiedRect и до ExpandedBy,
    /// если ни одна занятая клетка не под крышей. Хук к этому моменту уже отработал. Ванильный
    /// HitRoof затем выходит сам. Префикс Harmony, который возвращает false на HitRoof, пропустил
    /// бы этот хук и ваниль. Префикс, который возвращает false на HitRoof_Prefix, пропустил бы хук.
    /// Постфикс не вернёт уже списанную прочность. Хук не ставится, если Stratum нет или
    /// HitRoof_Prefix не записывает один результат OccupiedRect до ExpandedBy.
    /// Тип Stratum в сигнатуре не назван. Leftover, если этот префикс уже зовёт Roofed
    /// после OccupiedRect и может вернуть true до ExpandedBy. Без Stratum фикс остаётся актуальным.
    /// </summary>
    public static class SkyfallerOpenLandingRoofFixFeatures
    {
        const string StratumPackageId = "SolarWeb.Stratum";
        const string PatchTypeName = "SolarWeb.Stratum.Patches.Skyfaller_Patch";

        static bool inserted;
        static bool loggedFailure;

        /// <summary>
        /// Veils the row when Stratum is not loaded, and when HitRoof_Prefix is absent.
        ///
        /// Вешает вуаль, если Stratum не загружен и если HitRoof_Prefix нет.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(StratumPackageId) || AccessTools.TypeByName(PatchTypeName) == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.SkyfallerOpenLanding,
                    "Skyfaller Open Landing Fix",
                    "Stratum (SolarWeb.Stratum)");
                return;
            }

            if (FindPrefix() == null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.SkyfallerOpenLanding,
                    "Skyfaller Open Landing Fix",
                    "Skyfaller_Patch.HitRoof_Prefix was not found.");
            }
        }

        /// <summary>
        /// Installs the open-landing return. Removes it again when the method shape does not match.
        ///
        /// Ставит выход для открытой посадки. Снимает его, если форма метода не совпала.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                MethodInfo method = FindPrefix();
                if (method == null)
                {
                    NoteIfMissing();
                    return;
                }

                inserted = false;
                harmony.Patch(
                    method,
                    transpiler: new HarmonyMethod(
                        typeof(SkyfallerOpenLandingRoofFixFeatures),
                        nameof(Transpile)));
                if (!inserted)
                {
                    harmony.Unpatch(method, HarmonyPatchType.Transpiler, harmony.Id);
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.SkyfallerOpenLanding,
                        "Skyfaller Open Landing Fix",
                        "HitRoof_Prefix does not store one OccupiedRect result before ExpandedBy.");
                    return;
                }

                Log.Message("[HSK kebab tweaks] Skyfaller Open Landing Fix loaded.");
            }
            catch (Exception e)
            {
                Log.Error("[HSK kebab tweaks] Skyfaller Open Landing Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Inserts the open-landing return after OccupiedRect is stored. Leaves the method unchanged when that call is missing, repeated, or not stored, or when ExpandedBy is absent.
        /// The branch operand is a label on the following instruction. A CodeInstruction operand is not emitted.
        ///
        /// Вставляет выход для открытой посадки после записи OccupiedRect. Оставляет метод как был, если этого вызова нет, он повторяется или не записывается, либо нет ExpandedBy.
        /// Операнд перехода - метка на следующей инструкции. CodeInstruction как операнд не выпускается.
        /// </summary>
        public static IEnumerable<CodeInstruction> Transpile(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
        {
            List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
            MethodInfo helper = AccessTools.Method(
                typeof(SkyfallerOpenLandingRoofFixFeatures),
                nameof(ShouldDamageNeighbors));
            if (helper == null)
            {
                return codes;
            }

            for (int i = 0; i < codes.Count; i++)
            {
                if (CallsName(codes[i], helper))
                {
                    inserted = true;
                    return codes;
                }
            }

            int occupiedCalls = 0;
            int storeAt = -1;
            int expandedAt = -1;
            for (int i = 0; i < codes.Count; i++)
            {
                if (!CallsName(codes[i], "OccupiedRect") && !CallsName(codes[i], "ExpandedBy"))
                {
                    continue;
                }

                if (CallsName(codes[i], "ExpandedBy"))
                {
                    expandedAt = i;
                    continue;
                }

                occupiedCalls++;
                int store = i + 1;
                while (store < codes.Count && codes[store].opcode == OpCodes.Nop)
                {
                    store++;
                }

                if (store < codes.Count && IsStore(codes[store].opcode))
                {
                    storeAt = store;
                }
            }

            if (occupiedCalls != 1 || storeAt < 0 || expandedAt < storeAt)
            {
                return codes;
            }

            CodeInstruction continueAt = codes[storeAt + 1];
            Label continueLabel = generator.DefineLabel();
            continueAt.labels.Add(continueLabel);
            codes.Insert(storeAt + 1, new CodeInstruction(OpCodes.Ldarg_0));
            codes.Insert(storeAt + 2, new CodeInstruction(OpCodes.Call, helper));
            codes.Insert(storeAt + 3, new CodeInstruction(OpCodes.Brtrue, continueLabel));
            codes.Insert(storeAt + 4, new CodeInstruction(OpCodes.Ldc_I4_1));
            codes.Insert(storeAt + 5, new CodeInstruction(OpCodes.Ret));
            inserted = true;
            return codes;
        }

        /// <summary>
        /// True when the expanded rect should still take damage. False when the landing is in the open, so the prefix returns to vanilla.
        ///
        /// True, когда расширенный прямоугольник по-прежнему должен получить урон. False, когда посадка открытая и префикс возвращается в ваниль.
        /// </summary>
        public static bool ShouldDamageNeighbors(Skyfaller skyfaller)
        {
            try
            {
                if (!KebabTweaksSettings.IsSkyfallerOpenLandingRoofFixEnabled() || skyfaller == null)
                {
                    return true;
                }

                Map map = skyfaller.Map;
                if (map == null)
                {
                    return true;
                }

                foreach (IntVec3 cell in skyfaller.OccupiedRect())
                {
                    if (cell.InBounds(map) && cell.Roofed(map))
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception e)
            {
                if (!loggedFailure)
                {
                    loggedFailure = true;
                    Log.Error("[HSK kebab tweaks] Skyfaller Open Landing Fix left the roof hit in place: " + e);
                }

                return true;
            }
        }

        static MethodInfo FindPrefix()
        {
            Type patchType = AccessTools.TypeByName(PatchTypeName);
            if (patchType == null)
            {
                return null;
            }

            MethodInfo method = AccessTools.Method(patchType, "HitRoof_Prefix");
            if (method == null || !method.IsStatic || method.ReturnType != typeof(bool))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 1 || parameters[0].ParameterType != typeof(Skyfaller))
            {
                return null;
            }

            return method;
        }

        static bool CallsName(CodeInstruction instruction, string name)
        {
            return instruction.operand is MethodBase method && method.Name == name;
        }

        static bool CallsName(CodeInstruction instruction, MethodInfo method)
        {
            return instruction.operand is MethodBase called && called == method;
        }

        static bool IsStore(OpCode opcode)
        {
            return opcode == OpCodes.Stloc
                || opcode == OpCodes.Stloc_S
                || opcode == OpCodes.Stloc_0
                || opcode == OpCodes.Stloc_1
                || opcode == OpCodes.Stloc_2
                || opcode == OpCodes.Stloc_3;
        }
    }
}
