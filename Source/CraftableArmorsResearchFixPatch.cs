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
    /// The hook is the tab's parameterless cache method, installed on the late apply pass, after
    /// research defs are already loaded. Preparing that method from a mod constructor runs its
    /// static constructor on some Harmony runtimes and leaves it for the game on others, so this
    /// pass does not touch the method until the research list is non-empty. If that list is empty
    /// or cannot be read, or the cache method is missing, not static, or takes parameters, or the
    /// recipe fields are absent, nothing is patched and the cache method is not called. When the
    /// cache still has a one-argument static lookup, one project must be accepted after the rebuild.
    /// A missing lookup is left unchecked. A failed rebuild removes the hook. The row is leftover
    /// when loaded apparel was read and none of it still has research without a bench. One such
    /// item keeps the fix current. A missing recipe field, a value that is not a list, no apparel
    /// def, or a missing cache method is not that signal.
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
    /// счёт есть и строка остаётся. Хук - метод кэша вкладки без параметров, на позднем проходе,
    /// когда дефы исследований уже загружены. Подготовка этого метода из конструктора мода на одном
    /// рантайме Harmony сразу запускает его статический конструктор, а на другом оставляет его игре,
    /// поэтому этот проход не трогает метод, пока список исследований пуст. Если список пуст или
    /// его не прочитать, либо метода нет, он не статический или у него есть параметры, либо нет
    /// полей рецепта, патч не ставится и метод кэша не вызывается. Если у кэша ещё есть статический
    /// поиск с одним аргументом, после пересборки он должен принять один проект. Пропавшего поиска
    /// проверка не требует. Неудачная пересборка снимает хук. Строка устаревшая, когда одежда
    /// прочитана и ни у одной нет исследования без станка. Одна такая вещь оставляет фикс актуальным.
    /// Пропавшее поле рецепта, значение не-список, отсутствие дефа одежды или пропавший метод кэша
    /// этим сигналом не являются.
    /// </summary>
    public static class CraftableArmorsResearchFixFeatures
    {
        const string PackageId = "qwerty19106.researchtreesk";
        const string CacheTypeName = "ResearchTreeSK.ResearchProjectDef_Extensions";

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
        /// Installs the prefix only after the research list is already loaded, rebuilds the cache once, and removes the hook when that rebuild does not accept a project.
        ///
        /// Ставит префикс только когда список исследований уже загружен, один раз пересобирает кэш и снимает хук, если пересборка не принимает проект.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            MethodInfo method;
            if (!Resolve(out method))
            {
                NoteIfMissing();
                return;
            }

            if (!ResearchListReady())
            {
                ready = false;
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CraftableArmorsResearch,
                    "Craftable Armors Research Fix",
                    "the research list is empty, so the cache was not patched.");
                return;
            }

            try
            {
                harmony.Patch(method, prefix: new HarmonyMethod(typeof(CraftableArmorsResearchFixFeatures), nameof(ClearOrphanResearch)));
                if (RebuildCache(method) && CacheAcceptsAProject(method.DeclaringType))
                {
                    return;
                }

                if (RebuildCache(method) && CacheAcceptsAProject(method.DeclaringType))
                {
                    return;
                }

                ready = false;
                RemoveHook(harmony, method);
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CraftableArmorsResearch,
                    "Craftable Armors Research Fix",
                    "the research cache did not accept a project after reload, so the hook was removed.");
            }
            catch (Exception)
            {
                ready = false;
                RemoveHook(harmony, method);
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CraftableArmorsResearch,
                    "Craftable Armors Research Fix",
                    "the research-cache hook failed, so it was removed.");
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

        /// <summary>
        /// True when research defs are already loaded. A failed read counts as not ready, so the cache method stays untouched.
        ///
        /// Истина, когда дефы исследований уже загружены. Неудачное чтение считается неготовностью, и метод кэша не трогается.
        /// </summary>
        static bool ResearchListReady()
        {
            try
            {
                List<ResearchProjectDef> all = DefDatabase<ResearchProjectDef>.AllDefsListForReading;
                return all != null && all.Count > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Runs the cache method once. A throw leaves the caller to drop the hook.
        ///
        /// Один раз выполняет метод кэша. Исключение оставляет вызывающему снять хук.
        /// </summary>
        static bool RebuildCache(MethodInfo method)
        {
            if (method == null)
            {
                return false;
            }

            try
            {
                method.Invoke(null, null);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// True when one loaded project is accepted by the cache lookup. A missing or reshaped lookup is not a failure and is not called.
        ///
        /// Истина, когда кэш принимает один загруженный проект. Пропавший или другой по форме поиск не считается провалом и не вызывается.
        /// </summary>
        static bool CacheAcceptsAProject(Type cacheType)
        {
            if (cacheType == null)
            {
                return false;
            }

            MethodInfo getter;
            try
            {
                getter = AccessTools.Method(cacheType, "GetUnlockDefsAndDescs");
            }
            catch (Exception)
            {
                return true;
            }

            if (getter == null || !getter.IsStatic)
            {
                return true;
            }

            ParameterInfo[] parameters;
            try
            {
                parameters = getter.GetParameters();
            }
            catch (Exception)
            {
                return true;
            }

            if (parameters == null || parameters.Length != 1)
            {
                return true;
            }

            ResearchProjectDef sample = FirstResearch();
            if (sample == null)
            {
                return false;
            }

            try
            {
                return getter.Invoke(null, new object[] { sample }) != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Returns one loaded research project, or null when the list cannot be read.
        ///
        /// Возвращает один загруженный проект, или null, если список не прочитать.
        /// </summary>
        static ResearchProjectDef FirstResearch()
        {
            try
            {
                List<ResearchProjectDef> all = DefDatabase<ResearchProjectDef>.AllDefsListForReading;
                if (all == null || all.Count == 0)
                {
                    return null;
                }

                return all[0];
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>
        /// Removes this mod's prefix. A failure leaves startup running.
        ///
        /// Снимает префикс этого мода. Неудача не останавливает загрузку.
        /// </summary>
        static void RemoveHook(Harmony harmony, MethodInfo method)
        {
            if (harmony == null || method == null)
            {
                return;
            }

            try
            {
                harmony.Unpatch(method, HarmonyPatchType.Prefix, KebabTweaksMod.HarmonyId);
            }
            catch (Exception)
            {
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

            if (!BindRecipeFields())
            {
                return false;
            }

            method = found;
            ready = true;
            return true;
        }

        /// <summary>
        /// True when loaded apparel was read and none of it still has research without a bench.
        /// False when an orphan remains, or when a recipe field is missing, a value is not a list,
        /// or no apparel def was seen. Does not clear research and does not call the cache method.
        ///
        /// Истина, когда одежда прочитана и ни у одной нет исследования без станка.
        /// Ложь, если сирота остался, либо нет поля рецепта, значение не список, или дефа одежды
        /// не было. Исследование не снимает и метод кэша не вызывает.
        /// </summary>
        public static bool DefOrphansClosed()
        {
            try
            {
                if (!BindRecipeFields())
                {
                    return false;
                }

                bool sawApparel;
                bool foundOrphan;
                if (!ScanOrphans(null, null, out sawApparel, out foundOrphan))
                {
                    return false;
                }

                return sawApparel && !foundOrphan;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Binds the vanilla recipe fields this fix reads. False when any of them is absent, so the caller does not patch and does not treat the bug as gone.
        ///
        /// Привязывает ванильные поля рецепта, которые читает этот фикс. Ложь, если любого нет: вызывающий не ставит патч и не считает баг закрытым.
        /// </summary>
        static bool BindRecipeFields()
        {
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
            return thingApparelField != null && thingMakerField != null && thingRecipesField != null
                && makerResearchField != null && makerResearchListField != null && makerUsersField != null
                && makerWorkSpeedField != null && makerWorkSkillField != null && makerUnfinishedField != null
                && recipeResearchField != null && recipeResearchListField != null && recipeUsersField != null
                && producedThingProperty != null;
        }

        /// <summary>
        /// Fills the pending lists. Returns false when a field value is not a list, so nothing is cleared.
        ///
        /// Заполняет списки к очистке. Возвращает false, если значение поля - не список, и тогда ничего не снимается.
        /// </summary>
        static bool CollectOrphans(List<RecipeDef> recipes, List<object> makers)
        {
            return ScanOrphans(recipes, makers, out _, out _);
        }

        /// <summary>
        /// Walks loaded apparel once. Returns false when a field value is not a list.
        /// A null recipe list only reports whether an orphan remains.
        ///
        /// Один проход по загруженной одежде. Возвращает false, если значение поля - не список.
        /// Пустой список рецептов только сообщает, остался ли сирота.
        /// </summary>
        static bool ScanOrphans(
            List<RecipeDef> recipes,
            List<object> makers,
            out bool sawApparel,
            out bool foundOrphan)
        {
            sawApparel = false;
            foundOrphan = false;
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

                sawApparel = true;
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

                foundOrphan = true;
                if (recipes != null && makers != null)
                {
                    recipes.Add(recipe);
                    makers.Add(maker);
                }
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
