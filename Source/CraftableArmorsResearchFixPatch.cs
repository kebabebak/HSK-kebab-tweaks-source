using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: HMC craftable all armors adds a bench recipe onto eight clothing abstracts
    /// (neolithic, medieval, industrial, and spacer apparel and armor). While that mod is off,
    /// a child that already names one research and no bench still generates Make_DefName.
    /// The research tab lists that recipe as something the research allows, and no bench has the bill.
    /// Every such child uses the same single researchPrerequisite. One hat also sets displayPriority;
    /// the tab does not read it. None of them use the plural research list. The same clear covers
    /// that list, because the tab turns either field into the same allows-crafting line.
    /// A child with no recipe at all is absent from the tab while the mod is off. Clothes that
    /// already have a bench keep their line. Guns, grenades, and other non-clothing are not these abstracts.
    ///
    /// Fix: before the research tab builds its unlock list, clear that research on clothing whose
    /// recipe has no bench and none of the bench fields this mod merges in (work speed, work skill,
    /// unfinished item, recipe users). If any of those is set, the bill exists and the line stays.
    /// The hook is the tab's parameterless cache method. If that method is missing, not static,
    /// or takes parameters, or the recipe fields are absent, nothing is patched and no recipe is changed.
    ///
    /// Проблема: HMC craftable all armors добавляет рецепт со станком на восемь абстрактов одежды
    /// (неолит, средневековье, индустрия и спейсер, одежда и броня). Пока этот мод выключен,
    /// потомок, у которого уже названо одно исследование и нет станка, всё равно получает Make_DefName.
    /// Вкладка технологий показывает этот рецепт как то, что исследование позволяет, а счёта на станке нет.
    /// У каждого такого потомка один и тот же researchPrerequisite. У одной шапки ещё есть displayPriority;
    /// вкладка его не читает. Множественный список исследований не используется. То же очищение
    /// покрывает и его: вкладка превращает любое из двух полей в одну и ту же строку крафта.
    /// Потомок совсем без рецепта во вкладке не появляется, пока мод выключен. Одежда, у которой
    /// станок уже есть, строку сохраняет. Оружие, гранаты и прочее не из этих абстрактов.
    ///
    /// Исправление: до того как вкладка технологий соберёт список открытий, снять это исследование
    /// с одежды, у чьего рецепта нет станка и нет полей станка, которые вливает этот мод
    /// (скорость работы, навык, незавершённая вещь, пользователи рецепта). Если задано любое из них,
    /// счёт есть и строка остаётся. Хук - метод кэша вкладки без параметров. Если метода нет,
    /// он не статический или у него есть параметры, либо нет полей рецепта, патч не ставится
    /// и рецепты не меняются.
    /// </summary>
    public static class CraftableArmorsResearchFixFeatures
    {
        const string PackageId = "qwerty19106.researchtreesk";
        const string CacheTypeName = "ResearchTreeSK.ResearchProjectDef_Extensions";

        static bool hookedEarly;
        static bool ready;
        static bool loggedClearFailure;
        static FieldInfo thingApparelField;
        static FieldInfo thingMakerField;
        static FieldInfo thingRecipesField;
        static FieldInfo makerResearchField;
        static FieldInfo makerResearchListField;
        static FieldInfo makerUsersField;
        static FieldInfo makerWorkSpeedField;
        static FieldInfo makerWorkSkillField;
        static FieldInfo makerUnfinishedField;
        static FieldInfo recipeResearchField;
        static FieldInfo recipeResearchListField;
        static FieldInfo recipeUsersField;
        static PropertyInfo producedThingProperty;

        /// <summary>
        /// Veils the row when Research Tree SK is inactive, and when its cache method or the recipe fields are not the shape this fix calls.
        ///
        /// Вешает вуаль, если Research Tree SK не активен и если его метод кэша или поля рецепта - не той формы, которую зовёт этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.CraftableArmorsResearch,
                    "Craftable Armors Research Fix",
                    "Research Tree SK (qwerty19106.researchtreesk)");
                return;
            }

            MethodInfo unused;
            if (!Resolve(out unused))
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CraftableArmorsResearch,
                    "Craftable Armors Research Fix",
                    "research tab cache is not a parameterless method, or the recipe fields this fix reads are absent.");
            }
        }

        /// <summary>
        /// Patches the research-tab cache while mod constructors still run, so the first cache build already skips the empty bills.
        ///
        /// Патчит кэш вкладки технологий, пока ещё идут конструкторы модов, чтобы первая сборка кэша уже не брала пустые счета.
        /// </summary>
        public static void ApplyEarly(Harmony harmony)
        {
            MethodInfo method;
            if (!Resolve(out method))
            {
                return;
            }

            harmony.Patch(method, prefix: new HarmonyMethod(typeof(CraftableArmorsResearchFixFeatures), nameof(ClearOrphanResearch)));
            hookedEarly = true;
        }

        /// <summary>
        /// Installs the same prefix if the early hook did not find the cache, then rebuilds the list once.
        ///
        /// Ставит тот же префикс, если ранний хук не нашёл кэш, и один раз пересобирает список.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            if (hookedEarly)
            {
                return;
            }

            MethodInfo method;
            if (!Resolve(out method))
            {
                NoteIfMissing();
                return;
            }

            try
            {
                harmony.Patch(method, prefix: new HarmonyMethod(typeof(CraftableArmorsResearchFixFeatures), nameof(ClearOrphanResearch)));
                method.Invoke(null, null);
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks] Craftable Armors Research Fix could not refresh the research tab: " + ex);
            }
        }

        /// <summary>
        /// Drops the research line for clothing that has no bench. Leaves the original cache build to run.
        ///
        /// Снимает строку исследования у одежды без станка. Сборку кэша оригиналом не отменяет.
        /// </summary>
        public static void ClearOrphanResearch()
        {
            try
            {
                if (!ready || !KebabTweaksSettings.IsCraftableArmorsResearchFixEnabled())
                {
                    return;
                }

                List<RecipeDef> recipes = new List<RecipeDef>();
                List<object> makers = new List<object>();
                if (!CollectOrphans(recipes, makers))
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.CraftableArmorsResearch,
                        "Craftable Armors Research Fix",
                        "a recipe list was not a list, so no research line was removed.");
                    return;
                }

                for (int i = 0; i < recipes.Count; i++)
                {
                    ClearResearch(recipes[i], makers[i]);
                }
            }
            catch (Exception ex)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CraftableArmorsResearch,
                    "Craftable Armors Research Fix",
                    "the research-line check failed, so no further recipes were changed.");
                if (loggedClearFailure)
                {
                    return;
                }

                loggedClearFailure = true;
                Log.Error("[HSK kebab tweaks] Craftable Armors Research Fix stopped while removing research lines: " + ex);
            }
        }

        static bool Resolve(out MethodInfo method)
        {
            method = null;
            ready = false;
            if (!ModsConfig.IsActive(PackageId))
            {
                return false;
            }

            Type cacheType = AccessTools.TypeByName(CacheTypeName);
            if (cacheType == null)
            {
                return false;
            }

            MethodInfo found = AccessTools.Method(cacheType, "CalcUnlocksCache");
            if (found == null || !found.IsStatic || found.GetParameters().Length != 0)
            {
                return false;
            }

            thingApparelField = AccessTools.Field(typeof(ThingDef), "apparel");
            thingMakerField = AccessTools.Field(typeof(ThingDef), "recipeMaker");
            thingRecipesField = AccessTools.Field(typeof(ThingDef), "recipes");
            Type makerType = AccessTools.TypeByName("Verse.RecipeMakerProperties");
            if (makerType == null)
            {
                return false;
            }

            makerResearchField = AccessTools.Field(makerType, "researchPrerequisite");
            makerResearchListField = AccessTools.Field(makerType, "researchPrerequisites");
            makerUsersField = AccessTools.Field(makerType, "recipeUsers");
            makerWorkSpeedField = AccessTools.Field(makerType, "workSpeedStat");
            makerWorkSkillField = AccessTools.Field(makerType, "workSkill");
            makerUnfinishedField = AccessTools.Field(makerType, "unfinishedThingDef");
            recipeResearchField = AccessTools.Field(typeof(RecipeDef), "researchPrerequisite");
            recipeResearchListField = AccessTools.Field(typeof(RecipeDef), "researchPrerequisites");
            recipeUsersField = AccessTools.Field(typeof(RecipeDef), "recipeUsers");
            producedThingProperty = AccessTools.Property(typeof(RecipeDef), "ProducedThingDef");
            if (thingApparelField == null || thingMakerField == null || thingRecipesField == null
                || makerResearchField == null || makerResearchListField == null || makerUsersField == null
                || makerWorkSpeedField == null || makerWorkSkillField == null || makerUnfinishedField == null
                || recipeResearchField == null || recipeResearchListField == null || recipeUsersField == null
                || producedThingProperty == null)
            {
                return false;
            }

            method = found;
            ready = true;
            return true;
        }

        /// <summary>
        /// Fills the pending lists. Returns false when a field value is not a list, so nothing is cleared.
        ///
        /// Заполняет списки к очистке. Возвращает false, если значение поля - не список, и тогда ничего не снимается.
        /// </summary>
        static bool CollectOrphans(List<RecipeDef> recipes, List<object> makers)
        {
            HashSet<RecipeDef> onBuildings = new HashSet<RecipeDef>();
            foreach (ThingDef building in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (!TryAsList(thingRecipesField.GetValue(building), out IList buildingRecipes))
                {
                    return false;
                }

                if (buildingRecipes == null)
                {
                    continue;
                }

                for (int i = 0; i < buildingRecipes.Count; i++)
                {
                    RecipeDef listed = buildingRecipes[i] as RecipeDef;
                    if (listed != null)
                    {
                        onBuildings.Add(listed);
                    }
                }
            }

            foreach (ThingDef thing in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (thingApparelField.GetValue(thing) == null)
                {
                    continue;
                }

                object maker = thingMakerField.GetValue(thing);
                if (maker == null)
                {
                    continue;
                }

                if (makerWorkSpeedField.GetValue(maker) != null
                    || makerWorkSkillField.GetValue(maker) != null
                    || makerUnfinishedField.GetValue(maker) != null)
                {
                    continue;
                }

                if (!TryAsList(makerUsersField.GetValue(maker), out IList makerUsers)
                    || !TryAsList(makerResearchListField.GetValue(maker), out IList makerResearchList))
                {
                    return false;
                }

                if (makerUsers != null && makerUsers.Count > 0)
                {
                    continue;
                }

                if (makerResearchField.GetValue(maker) == null
                    && (makerResearchList == null || makerResearchList.Count == 0))
                {
                    continue;
                }

                RecipeDef recipe = DefDatabase<RecipeDef>.GetNamedSilentFail("Make_" + thing.defName);
                if (recipe == null || producedThingProperty.GetValue(recipe, null) != thing)
                {
                    continue;
                }

                if (!TryAsList(recipeUsersField.GetValue(recipe), out IList recipeUsers)
                    || !TryAsList(recipeResearchListField.GetValue(recipe), out IList recipeResearchList))
                {
                    return false;
                }

                if (recipeUsers != null && recipeUsers.Count > 0)
                {
                    continue;
                }

                if (onBuildings.Contains(recipe))
                {
                    continue;
                }

                if (recipeResearchField.GetValue(recipe) == null
                    && (recipeResearchList == null || recipeResearchList.Count == 0))
                {
                    continue;
                }

                recipes.Add(recipe);
                makers.Add(maker);
            }

            return true;
        }

        static bool TryAsList(object value, out IList list)
        {
            list = null;
            if (value == null)
            {
                return true;
            }

            list = value as IList;
            return list != null;
        }

        static void ClearResearch(RecipeDef recipe, object maker)
        {
            recipeResearchField.SetValue(recipe, null);
            makerResearchField.SetValue(maker, null);
            ClearList(recipeResearchListField.GetValue(recipe));
            ClearList(makerResearchListField.GetValue(maker));
        }

        static void ClearList(object value)
        {
            IList list = value as IList;
            if (list != null && list.Count > 0)
            {
                list.Clear();
            }
        }
    }
}
