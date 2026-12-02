using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: HSK More Info writes each recipe product as LabelCap, then "x", then the count,
    /// and puts that list into RecipeDef.description through HMI_RecipeQuantity. WikiRim
    /// HelpForRecipe copies that description onto the recipe page, so every language shows
    /// the count on the last letter of the name. The product column beside the name is a
    /// different line.
    ///
    /// Fix: Postfix on HelpTab.HelpBuilder.HelpForRecipe replaces that glued line with the
    /// same names and a space before the count. A description that does not contain the
    /// translated line is left as written. The same replacement is written onto the help
    /// def when the result is a Def. The hook is not installed when HelpForRecipe is absent
    /// or is not the expected method. A product with no thingDef leaves the description
    /// unchanged. Leftover when WikiRim is loaded and SK.WikiRimRecipeProductCountPatch
    /// already writes " x", or when the More Info generator no longer glues "x" onto the
    /// name. WikiRim absent stays current.
    ///
    /// Проблема: HSK More Info пишет каждый продукт рецепта как LabelCap, затем "x", затем
    /// число, и кладёт этот список в RecipeDef.description через HMI_RecipeQuantity. WikiRim
    /// HelpForRecipe копирует это описание на страницу рецепта, поэтому во всех языках число
    /// стоит на последней букве названия. Колонка продукта рядом с названием - другая строка.
    ///
    /// Исправление: постфикс HelpTab.HelpBuilder.HelpForRecipe заменяет склеенную строку теми
    /// же названиями и пробелом перед числом. Описание без переведённой строки не меняется.
    /// Та же замена пишется в деф справки, если результат - Def. Хук не ставится, если
    /// HelpForRecipe нет или это не ожидаемый метод. Продукт без thingDef оставляет описание
    /// как есть. Leftover, если WikiRim загружен и SK.WikiRimRecipeProductCountPatch уже пишет
    /// " x", или генератор More Info больше не клеит "x" к названию. Без WikiRim фикс
    /// остаётся актуальным.
    /// </summary>
    public static class WikiRimRecipeCountFixFeatures
    {
        const string HelpBuilderTypeName = "HelpTab.HelpBuilder";
        const string HelpForRecipeMethodName = "HelpForRecipe";
        const string QuantityKey = "HMI_RecipeQuantity";

        /// <summary>
        /// Veils the row when WikiRim is not loaded, and when HelpForRecipe is not the method this fix calls.
        ///
        /// Вешает вуаль, если WikiRim не загружен и если HelpForRecipe - не тот метод, который зовёт этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            Type helpBuilder = AccessTools.TypeByName(HelpBuilderTypeName);
            if (helpBuilder == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.WikiRimRecipeCount,
                    "WikiRim Recipe Count Fix",
                    "WikiRim (Mlie.WikiRim)");
                return;
            }

            if (!HelpForRecipeFound(helpBuilder))
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.WikiRimRecipeCount,
                    "WikiRim Recipe Count Fix",
                    "WikiRim HelpForRecipe was not found.");
            }
        }

        /// <summary>
        /// Replaces the glued product count after WikiRim copies the recipe description.
        ///
        /// Заменяет склеенное количество продукта после того, как WikiRim копирует описание рецепта.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                Type helpBuilder = AccessTools.TypeByName(HelpBuilderTypeName);
                MethodInfo helpForRecipe = helpBuilder == null
                    ? null
                    : AccessTools.Method(helpBuilder, HelpForRecipeMethodName);
                if (helpBuilder == null || !HelpForRecipeFound(helpBuilder))
                {
                    NoteIfMissing();
                    return;
                }

                harmony.Patch(
                    helpForRecipe,
                    postfix: new HarmonyMethod(
                        typeof(WikiRimRecipeCountFixFeatures),
                        nameof(SpaceCopiedProductCounts)));
                Log.Message("[WikiRimRecipeCountFix] Patches applied.");
            }
            catch (Exception e)
            {
                Log.Error("[WikiRimRecipeCountFix] Failed to apply patches: " + e);
            }
        }

        /// <summary>
        /// Writes the spaced product line onto the recipe and onto the help page copied from it.
        ///
        /// Пишет строку продуктов с пробелом в рецепт и на страницу справки, скопированную из него.
        /// </summary>
        public static void SpaceCopiedProductCounts(RecipeDef recipeDef, object __result)
        {
            if (!KebabTweaksSettings.IsWikiRimRecipeCountFixEnabled() || recipeDef == null)
            {
                return;
            }

            try
            {
                string spaced = SpaceProductCounts(recipeDef);
                if (spaced == recipeDef.description)
                {
                    return;
                }

                recipeDef.description = spaced;
                if (__result is Def helpDef)
                {
                    helpDef.description = spaced;
                }
            }
            catch (Exception e)
            {
                Log.Error("[WikiRimRecipeCountFix] Failed to space a recipe product count: " + e);
            }
        }

        static bool HelpForRecipeFound(Type helpBuilder)
        {
            MethodInfo helpForRecipe = AccessTools.Method(helpBuilder, HelpForRecipeMethodName);
            return helpForRecipe != null;
        }

        static string SpaceProductCounts(RecipeDef recipe)
        {
            string description = recipe.description;
            var products = recipe.products;
            if (description == null || products == null || products.Count == 0)
            {
                return description;
            }

            string[] parts = new string[products.Count];
            string[] spacedParts = new string[products.Count];
            for (int i = 0; i < products.Count; i++)
            {
                ThingDefCountClass product = products[i];
                if (product?.thingDef == null)
                {
                    return description;
                }

                string count = product.count.ToString();
                parts[i] = (string)(product.thingDef.LabelCap + "x") + count;
                spacedParts[i] = (string)product.thingDef.LabelCap + " x" + count;
            }

            string badLine = QuantityKey.Translate(string.Join(",", parts)).ToString();
            if (!description.Contains(badLine))
            {
                return description;
            }

            string goodLine = QuantityKey.Translate(string.Join(",", spacedParts)).ToString();
            return description.Replace(badLine, goodLine);
        }
    }
}
