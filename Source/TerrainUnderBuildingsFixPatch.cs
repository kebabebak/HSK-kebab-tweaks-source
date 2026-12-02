using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: GenConstruct.CanPlaceBlueprintOver compares terrainAffordanceNeeded only when the
    /// new def is a TerrainDef. Fertile Fields brushes are ThingDefs, so the result terrain is
    /// written under a finished door. Shallow water has no Light affordance. The door stays
    /// standable, and pawns walk through the doorway. Destroying the bridge removes the door
    /// with it and is not this failure.
    ///
    /// Fix: The brush result is read from the Terrain extension (result, or the natural rock
    /// terrain when resultSpecial is Natural). A prefix on Building_Terraform.PlaceProduct
    /// returns false before SetTerrain when a building already on the cell cannot stand on
    /// that result. A postfix cannot put the old ground back. The prefix returns true when
    /// the result is accepted and when the extension, the rock map, or the affordance check
    /// cannot be read, so the brush still runs. Brush blueprints and frames are skipped:
    /// SpawnSetup removes the frame after the result is applied. Occupied blueprints and
    /// frames are read through entityDefToBuild, because generated frame defs do not copy
    /// terrainAffordanceNeeded. GetTerrainAffordanceNeed keeps useStuffTerrainAffordance.
    /// A postfix on PlaceWorker_Dynamic.AllowsPlacing returns the same refusal while the
    /// brush is otherwise placeable, so the ghost shows the vanilla support message.
    /// The hooks are not installed when PlaceProduct or the Terrain result fields are absent.
    /// Leftover when either PlaceProduct or AllowsPlacing already calls
    /// ExistingBuildingsAcceptResult. One site turns the whole fix off. Fertile Fields absent stays current.
    ///
    /// Проблема: GenConstruct.CanPlaceBlueprintOver сравнивает terrainAffordanceNeeded только
    /// когда новый деф - TerrainDef. Кисти Fertile Fields - это ThingDef, поэтому итоговая
    /// земля пишется под готовой дверью. У мелкой воды нет опоры Light. Дверь остаётся
    /// проходимой, и пешки идут сквозь проём. Снос моста убирает дверь вместе с ним, и это
    /// не эта ошибка.
    ///
    /// Исправление: итог кисти читается из расширения Terrain (result, либо естественная
    /// скальная земля, когда resultSpecial равен Natural). Префикс Building_Terraform.PlaceProduct
    /// возвращает false до SetTerrain, если постройка уже на клетке не может стоять на этом
    /// итоге. Постфикс не вернёт прежнюю землю. Префикс возвращает true, когда итог принят и
    /// когда расширение, карта скал или проверка опоры не читаются, поэтому кисть всё ещё
    /// выполняется. Чертежи и каркасы кисти пропускаются: SpawnSetup снимает каркас после
    /// применения итога. Занятые чертежи и каркасы читаются через entityDefToBuild, потому что
    /// сгенерированные дефы каркаса не копируют terrainAffordanceNeeded. GetTerrainAffordanceNeed
    /// сохраняет useStuffTerrainAffordance. Постфикс PlaceWorker_Dynamic.AllowsPlacing
    /// возвращает тот же отказ, пока кисть иначе ставится, и призрак показывает ванильное
    /// сообщение об опоре. Хуки не ставятся, если нет PlaceProduct или полей result у Terrain.
    /// Leftover, если PlaceProduct или AllowsPlacing уже зовёт ExistingBuildingsAcceptResult.
    /// Одно место выключает фикс целиком. Без Fertile Fields фикс остаётся актуальным.
    /// </summary>
    public static class TerrainUnderBuildingsFixFeatures
    {
        const string TerraformTypeName = "FertileFields.Building_Terraform";
        const string PlaceWorkerTypeName = "FertileFields.PlaceWorker_Dynamic";
        const string TerrainTypeName = "FertileFields.Terrain";
        const string SpecialCategoryTypeName = "FertileFields.SpecialCategory";
        const string UtilityTypeName = "FertileFields.TerraformingConstructionUtility";

        static MethodInfo getTerrainExtension;
        static FieldInfo resultField;
        static FieldInfo resultSpecialField;
        static object naturalSpecial;
        static MethodInfo isTerraformingThing;
        static MethodInfo rockAt;
        static bool? ready;
        static bool loggedFailure;

        /// <summary>
        /// Veils the row when Fertile Fields is not loaded, and when the brush result fields are not the ones this fix reads.
        ///
        /// Вешает вуаль, если Fertile Fields не загружен и если поля итога кисти - не те, которые читает этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (AccessTools.TypeByName(TerraformTypeName) == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.TerrainUnderBuildings,
                    "Terrain Under Buildings Fix",
                    "Fertile Fields (jamaicancastle.RF.fertilefields)");
                return;
            }

            if (!Resolve())
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.TerrainUnderBuildings,
                    "Terrain Under Buildings Fix",
                    "Fertile Fields PlaceProduct or the terrain result fields were not found.");
            }
        }

        /// <summary>
        /// Refuses a brush result that cannot support a building already on the cell.
        ///
        /// Отказывает в итоге кисти, который не держит постройку, уже стоящую на клетке.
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

                Type terraform = AccessTools.TypeByName(TerraformTypeName);
                MethodInfo placeProduct = AccessTools.Method(terraform, "PlaceProduct");
                harmony.Patch(
                    placeProduct,
                    prefix: new HarmonyMethod(
                        typeof(TerrainUnderBuildingsFixFeatures),
                        nameof(RefuseUnsupportedProduct))
                    {
                        priority = Priority.Last
                    });

                Type worker = AccessTools.TypeByName(PlaceWorkerTypeName);
                MethodInfo allowsPlacing = worker == null
                    ? null
                    : AccessTools.Method(worker, "AllowsPlacing");
                if (allowsPlacing != null && allowsPlacing.ReturnType == typeof(AcceptanceReport))
                {
                    harmony.Patch(
                        allowsPlacing,
                        postfix: new HarmonyMethod(
                            typeof(TerrainUnderBuildingsFixFeatures),
                            nameof(RefuseUnsupportedPlacement))
                        {
                            priority = Priority.Last
                        });
                }

                Log.Message("[TerrainUnderBuildingsFix] Patches applied.");
            }
            catch (Exception e)
            {
                Log.Error("[TerrainUnderBuildingsFix] Failed to apply patches: " + e);
            }
        }

        /// <summary>
        /// Returns false only when the result terrain cannot support a building already on the cell.
        /// SetTerrain has already run by the time a postfix sees the cell, so the original method has to be skipped.
        /// Any other call, including a check that cannot be read, returns true.
        ///
        /// Возвращает false только когда итоговая земля не держит постройку, уже стоящую на клетке.
        /// К моменту постфикса SetTerrain уже выполнен, поэтому исходный метод приходится пропускать.
        /// Любой другой вызов, в том числе проверка, которую не прочитать, возвращает true.
        /// </summary>
        public static bool RefuseUnsupportedProduct(Building __instance)
        {
            if (!KebabTweaksSettings.IsTerrainUnderBuildingsFixEnabled() || __instance?.def == null)
            {
                return true;
            }

            Type terraform = AccessTools.TypeByName(TerraformTypeName);
            if (terraform == null || !terraform.IsInstanceOfType(__instance))
            {
                return true;
            }

            try
            {
                AcceptanceReport support = SupportAt(
                    __instance.Map,
                    __instance.Position,
                    ExtensionOf(__instance.def));
                if (support.Accepted)
                {
                    return true;
                }

                Log.Warning(
                    "[TerrainUnderBuildingsFix] " + __instance + " at " + __instance.Position +
                    " did not change the ground: " + support.Reason);
                return false;
            }
            catch (Exception e)
            {
                LogFailure(e);
                return true;
            }
        }

        /// <summary>
        /// Replaces an accepted brush placement with the same support refusal the finished brush uses.
        ///
        /// Заменяет принятую установку кисти тем же отказом в опоре, который использует готовая кисть.
        /// </summary>
        public static void RefuseUnsupportedPlacement(
            BuildableDef checkingDef,
            IntVec3 loc,
            Map map,
            ref AcceptanceReport __result)
        {
            if (!KebabTweaksSettings.IsTerrainUnderBuildingsFixEnabled() ||
                !__result.Accepted ||
                checkingDef == null ||
                map == null)
            {
                return;
            }

            try
            {
                AcceptanceReport support = SupportAt(map, loc, ExtensionOf(checkingDef));
                if (!support.Accepted)
                {
                    __result = support;
                }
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
            Type terraform = AccessTools.TypeByName(TerraformTypeName);
            Type terrain = AccessTools.TypeByName(TerrainTypeName);
            MethodInfo placeProduct = terraform == null ? null : AccessTools.Method(terraform, "PlaceProduct");
            if (terraform == null || terrain == null || placeProduct == null || placeProduct.IsStatic ||
                placeProduct.ReturnType != typeof(void))
            {
                return false;
            }

            MethodInfo open = null;
            MethodInfo[] methods = typeof(Def).GetMethods(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];
                if (method.Name == "GetModExtension" &&
                    method.IsGenericMethodDefinition &&
                    method.GetParameters().Length == 0)
                {
                    open = method;
                    break;
                }
            }

            if (open == null)
            {
                return false;
            }

            resultField = AccessTools.Field(terrain, "result");
            resultSpecialField = AccessTools.Field(terrain, "resultSpecial");
            if (resultField == null || resultSpecialField == null)
            {
                return false;
            }

            getTerrainExtension = open.MakeGenericMethod(terrain);
            Type special = AccessTools.TypeByName(SpecialCategoryTypeName);
            if (special != null && special.IsEnum)
            {
                try
                {
                    naturalSpecial = Enum.Parse(special, "Natural");
                }
                catch (ArgumentException)
                {
                    naturalSpecial = null;
                }
            }

            Type utility = AccessTools.TypeByName(UtilityTypeName);
            isTerraformingThing = utility == null
                ? null
                : AccessTools.Method(utility, "IsTerraformingThing", new[] { typeof(Thing) });
            rockAt = AccessTools.Method(terraform, "RockAt", new[] { typeof(Map), typeof(IntVec3) });
            return getTerrainExtension != null;
        }

        static object ExtensionOf(Def def)
        {
            if (def == null || getTerrainExtension == null)
            {
                return null;
            }

            return getTerrainExtension.Invoke(def, null);
        }

        /// <summary>
        /// True when the cell has no finished building that the result terrain refuses.
        /// A missing result, a missing rock, or a brush of this mod is accepted.
        ///
        /// True, когда на клетке нет готовой постройки, которой итоговая земля отказывает.
        /// Отсутствующий итог, отсутствующая скала или кисть этого мода принимаются.
        /// </summary>
        static AcceptanceReport SupportAt(Map map, IntVec3 loc, object terrain)
        {
            if (map == null || !loc.InBounds(map))
            {
                return true;
            }

            TerrainDef result = ResultTerrain(map, loc, terrain);
            if (result == null)
            {
                return true;
            }

            foreach (Thing thing in loc.GetThingList(map))
            {
                if (IsTerraformingThing(thing))
                {
                    continue;
                }

                BuildableDef occupied = OccupiedBuildable(thing, out ThingDef stuff);
                if (occupied == null)
                {
                    continue;
                }

                TerrainAffordanceDef need = occupied.GetTerrainAffordanceNeed(stuff);
                if (need == null || (result.affordances != null && result.affordances.Contains(need)))
                {
                    continue;
                }

                if (occupied.useStuffTerrainAffordance && stuff != null)
                {
                    return new AcceptanceReport(
                        "TerrainCannotSupport_TerrainAffordanceFromStuff".Translate(occupied, need, stuff).CapitalizeFirst());
                }

                return new AcceptanceReport(
                    "TerrainCannotSupport_TerrainAffordance".Translate(occupied, need).CapitalizeFirst());
            }

            return true;
        }

        static TerrainDef ResultTerrain(Map map, IntVec3 pos, object terrain)
        {
            if (terrain == null || resultField == null)
            {
                return null;
            }

            if (resultField.GetValue(terrain) is TerrainDef result)
            {
                return result;
            }

            if (naturalSpecial == null || resultSpecialField == null || rockAt == null)
            {
                return null;
            }

            object special = resultSpecialField.GetValue(terrain);
            if (special == null || !naturalSpecial.Equals(special))
            {
                return null;
            }

            if (!(rockAt.Invoke(null, new object[] { map, pos }) is ThingDef rock))
            {
                return null;
            }

            return rock.building?.naturalTerrain;
        }

        static bool IsTerraformingThing(Thing thing)
        {
            if (isTerraformingThing != null)
            {
                object value = isTerraformingThing.Invoke(null, new object[] { thing });
                if (value is bool terraforming)
                {
                    return terraforming;
                }
            }

            ThingDef def = thing?.def;
            if (def == null)
            {
                return false;
            }

            if (def.IsBlueprint || def.IsFrame)
            {
                return ExtensionOf(def.entityDefToBuild) != null;
            }

            return ExtensionOf(def) != null;
        }

        static BuildableDef OccupiedBuildable(Thing thing, out ThingDef stuff)
        {
            stuff = null;
            ThingDef def = thing?.def;
            if (def == null)
            {
                return null;
            }

            if (def.IsBlueprint || def.IsFrame)
            {
                stuff = thing is Blueprint blueprint ? blueprint.EntityToBuildStuff() : thing.Stuff;
                return def.entityDefToBuild;
            }

            if (def.category != ThingCategory.Building)
            {
                return null;
            }

            stuff = thing.Stuff;
            return def;
        }

        static void LogFailure(Exception e)
        {
            if (loggedFailure)
            {
                return;
            }

            loggedFailure = true;
            Log.Error("[TerrainUnderBuildingsFix] Failed to read the brush result: " + e);
        }
    }
}
