using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: developer mode can spawn a product or finish an unfinished thing that a pawn
    /// already started, but a queued workbench bill cannot be completed once from the Bills tab.
    ///
    /// Fix: a live postfix on Bill.DoInterface draws a DEV button on production bill rows while
    /// developer mode is on. The click skips ingredients, power, skill, and work, then calls
    /// GenRecipe.MakeRecipeProducts and Notify_IterationCompleted. Startup installs the hook only
    /// when those calls and the bill-row members still match. If SK.BillDevCompletePatches is
    /// already loaded, the hook is not installed. Better Workbench Management is optional: the
    /// button sits left of its store button, and left of paste or unlink only while those buttons
    /// are shown. Missing BWM members leave the vanilla suspend alignment. BoundUft and
    /// UnfinishedThing.ingredients are read only from a live instance: a bill that has not started
    /// has no unfinished thing, and FieldInfo.GetValue(null) throws TargetException.
    ///
    /// Проблема: режим разработчика может поставить продукт или добить незавершёнку, которую пешка
    /// уже начала, но поставленное задание верстака нельзя выполнить один раз со вкладки заданий.
    ///
    /// Исправление: live postfix на Bill.DoInterface рисует кнопку DEV на строках производственных
    /// заданий, пока включён режим разработчика. Клик не проверяет ингредиенты, питание, навык и
    /// работу, затем зовёт GenRecipe.MakeRecipeProducts и Notify_IterationCompleted. На старте хук
    /// ставится только когда эти вызовы и члены строки задания ещё совпадают. Если
    /// SK.BillDevCompletePatches уже загружен, хук не ставится. Better Workbench Management
    /// необязателен: кнопка стоит слева от его кнопки склада и слева от вставки или разрыва связи
    /// только пока эти кнопки видны. Пропавшие члены BWM оставляют ванильное выравнивание у паузы.
    /// BoundUft и UnfinishedThing.ingredients читаются только с живого экземпляра: у ещё не
    /// начатого задания незавершёнки нет, а FieldInfo.GetValue(null) кидает TargetException.
    /// </summary>
    public static class DevCompleteBillFeatures
    {
        const string FeatureName = "Dev Complete Bill";
        const string AlreadyTypeName = "SK.BillDevCompletePatches";
        const float ButtonSize = 24f;
        const float ButtonGap = 4f;
        const float BwmStoreFromRight = 110f;
        const float BwmSlot = 28f;

        static MethodInfo makeRecipeProducts;
        static MethodInfo notifyIterationCompleted;
        static MethodInfo clearBoundUft;
        static PropertyInfo boundUftProperty;
        static FieldInfo unfinishedIngredientsField;
        static bool postfixFailed;

        /// <summary>
        /// Veils the row when a call this hook depends on is missing or Core SK already draws the button.
        ///
        /// Вешает вуаль, если пропал вызов, от которого зависит хук, или Core SK уже рисует кнопку.
        /// </summary>
        public static void NoteIfMissing()
        {
            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.DevCompleteBill,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the bill-row postfix when every dependent call is present.
        ///
        /// Ставит postfix строки задания, когда все зависимые вызовы на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                string missing = MissingRequirement();
                if (missing != null)
                {
                    NoteIfMissing();
                    return;
                }

                MethodInfo doInterface = FindDoInterface();
                harmony.Patch(
                    doInterface,
                    postfix: new HarmonyMethod(typeof(DevCompleteBillFeatures), nameof(Bill_DoInterface)));
                Log.Message("[HSK kebab tweaks] Dev Complete Bill loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.DevCompleteBill,
                    FeatureName,
                    "the bill complete hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Dev Complete Bill failed to apply: " + e);
            }
        }

        /// <summary>
        /// Draws the DEV button on a production bill row while the patch is on and developer mode is on.
        ///
        /// Рисует кнопку DEV на строке производственного задания, пока патч и режим разработчика включены.
        /// </summary>
        public static void Bill_DoInterface(Bill __instance, float x, float y, float width)
        {
            if (!KebabTweaksSettings.IsDevCompleteBillEnabled() || !Prefs.DevMode || !CanDevComplete(__instance))
            {
                return;
            }

            try
            {
                Rect rect = DevButtonRect(__instance, x, y, width);
                if (Widgets.ButtonText(rect, "DEV"))
                {
                    CompleteOnce((Bill_Production)__instance);
                }

                TooltipHandler.TipRegion(rect, "DEV: Complete this bill once");
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Error("[HSK kebab tweaks] Dev Complete Bill failed, leaving the bill row unchanged: " + e);
                }
            }
        }

        static string MissingRequirement()
        {
            if (AccessTools.TypeByName(AlreadyTypeName) != null)
            {
                return "SK.BillDevCompletePatches is already loaded.";
            }

            if (FindDoInterface() == null)
            {
                return "Bill.DoInterface was not found, or it no longer returns Rect for float, float, float, and int.";
            }

            makeRecipeProducts = AccessTools.Method(
                typeof(GenRecipe),
                nameof(GenRecipe.MakeRecipeProducts),
                new[]
                {
                    typeof(RecipeDef),
                    typeof(Pawn),
                    typeof(List<Thing>),
                    typeof(Thing),
                    typeof(IBillGiver),
                    typeof(Precept_ThingStyle),
                    typeof(ThingStyleDef),
                    typeof(int?)
                });
            if (makeRecipeProducts == null)
            {
                return "GenRecipe.MakeRecipeProducts was not found, or its arguments changed.";
            }

            notifyIterationCompleted = AccessTools.Method(
                typeof(Bill),
                nameof(Bill.Notify_IterationCompleted),
                new[] { typeof(Pawn), typeof(List<Thing>) });
            if (notifyIterationCompleted == null)
            {
                return "Bill.Notify_IterationCompleted was not found, or its arguments changed.";
            }

            if (AccessTools.Field(typeof(Bill_Production), nameof(Bill_Production.repeatMode)) == null
                || AccessTools.Field(typeof(Bill_Production), nameof(Bill_Production.repeatCount)) == null)
            {
                return "Bill_Production.repeatMode or repeatCount is missing.";
            }

            boundUftProperty = AccessTools.Property(typeof(Bill_ProductionWithUft), nameof(Bill_ProductionWithUft.BoundUft));
            clearBoundUft = AccessTools.Method(typeof(Bill_ProductionWithUft), nameof(Bill_ProductionWithUft.ClearBoundUft));
            unfinishedIngredientsField = AccessTools.Field(typeof(UnfinishedThing), nameof(UnfinishedThing.ingredients));
            if (boundUftProperty == null || clearBoundUft == null || unfinishedIngredientsField == null)
            {
                return "Bill_ProductionWithUft.BoundUft, ClearBoundUft, or UnfinishedThing.ingredients is missing.";
            }

            if (AccessTools.Method(typeof(GenPlace), nameof(GenPlace.TryPlaceThing), new[]
                {
                    typeof(Thing), typeof(IntVec3), typeof(Map), typeof(ThingPlaceMode), typeof(Action<Thing, int>), typeof(Predicate<IntVec3>), typeof(Rot4?), typeof(int)
                }) == null)
            {
                return "GenPlace.TryPlaceThing was not found, or its arguments changed.";
            }

            if (AccessTools.Method(typeof(GenStuff), nameof(GenStuff.DefaultStuffFor), new[] { typeof(ThingDef) }) == null
                || AccessTools.Method(typeof(ThingMaker), nameof(ThingMaker.MakeThing), new[] { typeof(ThingDef), typeof(ThingDef) }) == null)
            {
                return "GenStuff.DefaultStuffFor or ThingMaker.MakeThing is missing.";
            }

            if (AccessTools.Property(typeof(Prefs), nameof(Prefs.DevMode)) == null)
            {
                return "Prefs.DevMode is missing.";
            }

            return null;
        }

        static MethodInfo FindDoInterface()
        {
            return AccessTools.Method(
                typeof(Bill),
                nameof(Bill.DoInterface),
                new[] { typeof(float), typeof(float), typeof(float), typeof(int) });
        }

        static bool CanDevComplete(Bill bill)
        {
            if (bill?.recipe == null || bill.DeletedOrDereferenced)
            {
                return false;
            }

            if (bill is not Bill_Production production || bill is Bill_Autonomous)
            {
                return false;
            }

            if (production.recipe.IsSurgery)
            {
                return false;
            }

            if (production.repeatMode == BillRepeatModeDefOf.RepeatCount && production.repeatCount <= 0)
            {
                return false;
            }

            return production.recipe.products.NullOrEmpty() == false
                || production.recipe.specialProducts.NullOrEmpty() == false;
        }

        static Rect DevButtonRect(Bill bill, float x, float y, float width)
        {
            float buttonX = x + width - ButtonSize - ButtonGap - ButtonSize - ButtonSize - ButtonGap - ButtonSize;
            if (ModsConfig.IsActive("falconne.BWM"))
            {
                float left = x + width - BwmStoreFromRight;
                if (BwmPasteVisible(bill))
                {
                    left -= BwmSlot;
                }

                if (BwmUnlinkVisible(bill))
                {
                    left -= BwmSlot;
                }

                buttonX = left - ButtonGap - ButtonSize;
            }

            return new Rect(buttonX, y, ButtonSize, ButtonSize);
        }

        static bool BwmPasteVisible(Bill bill)
        {
            return BwmBillFlag("CanPasteInto", bill);
        }

        static bool BwmUnlinkVisible(Bill bill)
        {
            return BwmBillFlag("IsLinkedBill", bill);
        }

        static bool BwmBillFlag(string methodName, Bill bill)
        {
            try
            {
                Type mainType = AccessTools.TypeByName("ImprovedWorkbenches.Main");
                object main = mainType?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null, null);
                if (main == null)
                {
                    return false;
                }

                object handler = methodName == "CanPasteInto"
                    ? mainType.GetField("BillCopyPasteHandler")?.GetValue(main)
                    : mainType.GetProperty("ExtendedBillDataStorage")?.GetValue(main, null);
                if (handler == null)
                {
                    return false;
                }

                object result = handler.GetType().GetMethod(methodName, new[] { typeof(Bill_Production) })?.Invoke(handler, new object[] { bill });
                return result is bool flag && flag;
            }
            catch
            {
                return false;
            }
        }

        static void CompleteOnce(Bill_Production bill)
        {
            Thing giver = bill.billStack?.billGiver as Thing;
            Map map = giver?.Map;
            if (map == null || makeRecipeProducts == null || notifyIterationCompleted == null)
            {
                return;
            }

            Pawn worker = FindWorker(map);
            if (worker == null)
            {
                Messages.Message("DEV: Complete needs a spawned colonist.", giver, MessageTypeDefOf.RejectInput, historical: false);
                return;
            }

            RecipeDef recipe = bill.recipe;
            List<Thing> ingredients = new List<Thing>();
            UnfinishedThing uft = ReadBoundUft(bill);
            List<Thing> uftIngredients = ReadUnfinishedIngredients(uft);
            if (uft != null && !uft.Destroyed && uftIngredients != null)
            {
                ingredients.AddRange(uftIngredients);
            }

            Thing dominant = MakeDominantIngredient(recipe, uft, ingredients);
            if (recipe.ProducedThingDef?.MadeFromStuff == true && dominant == null)
            {
                Messages.Message("DEV: Complete needs a stuff for this recipe.", giver, MessageTypeDefOf.RejectInput, historical: false);
                return;
            }

            ThingStyleDef style = null;
            if (ModsConfig.IdeologyActive && recipe.products != null && recipe.products.Count == 1)
            {
                style = !bill.globalStyle
                    ? bill.style
                    : Faction.OfPlayer.ideos.PrimaryIdeo.style.StyleForThingDef(recipe.ProducedThingDef)?.styleDef;
            }

            List<Thing> products = ((IEnumerable<Thing>)makeRecipeProducts.Invoke(
                null,
                new object[]
                {
                    recipe,
                    worker,
                    ingredients,
                    dominant,
                    bill.billStack.billGiver,
                    bill.precept,
                    style,
                    bill.graphicIndexOverride
                })).ToList();

            if (products.Count == 0)
            {
                Messages.Message("DEV: Complete produced nothing.", giver, MessageTypeDefOf.RejectInput, historical: false);
                return;
            }

            InterruptBillWorkers(map, bill);
            if (uft != null && !uft.Destroyed)
            {
                uftIngredients?.Clear();
                uft.Destroy(DestroyMode.Vanish);
            }

            if (bill is Bill_ProductionWithUft)
            {
                clearBoundUft?.Invoke(bill, null);
            }

            for (int i = 0; i < products.Count; i++)
            {
                if (!GenPlace.TryPlaceThing(products[i], giver.Position, map, ThingPlaceMode.Near))
                {
                    Log.Error("[HSK kebab tweaks] Dev Complete Bill could not place " + products[i] + " near " + giver);
                }
            }

            notifyIterationCompleted.Invoke(bill, new object[] { worker, ingredients });
        }

        /// <summary>
        /// Reads BoundUft only from a Bill_ProductionWithUft instance. A plain Bill_Production has no such property, and a bill that has not started yet has a null unfinished thing.
        ///
        /// Читает BoundUft только у экземпляра Bill_ProductionWithUft. У обычного Bill_Production этого свойства нет, а у ещё не начатого задания незавершёнка пустая.
        /// </summary>
        static UnfinishedThing ReadBoundUft(Bill_Production bill)
        {
            Bill_ProductionWithUft uftBill = bill as Bill_ProductionWithUft;
            if (uftBill == null || boundUftProperty == null)
            {
                return null;
            }

            return boundUftProperty.GetValue(uftBill) as UnfinishedThing;
        }

        /// <summary>
        /// Reads UnfinishedThing.ingredients only when the unfinished thing exists. FieldInfo.GetValue(null) throws TargetException.
        ///
        /// Читает UnfinishedThing.ingredients только когда незавершёнка есть. FieldInfo.GetValue(null) кидает TargetException.
        /// </summary>
        static List<Thing> ReadUnfinishedIngredients(UnfinishedThing uft)
        {
            if (uft == null || unfinishedIngredientsField == null)
            {
                return null;
            }

            return unfinishedIngredientsField.GetValue(uft) as List<Thing>;
        }

        static Pawn FindWorker(Map map)
        {
            if (Find.Selector.SingleSelectedThing is Pawn selected
                && selected.Spawned
                && selected.Map == map
                && selected.IsColonist
                && !selected.Dead)
            {
                return selected;
            }

            return map.mapPawns.FreeColonistsSpawned.FirstOrDefault();
        }

        static Thing MakeDominantIngredient(RecipeDef recipe, UnfinishedThing uft, List<Thing> ingredients)
        {
            ThingDef stuff = uft?.Stuff;
            if (stuff == null)
            {
                for (int i = 0; i < ingredients.Count; i++)
                {
                    if (ingredients[i]?.def?.IsStuff == true)
                    {
                        stuff = ingredients[i].def;
                        break;
                    }
                }
            }

            ThingDef produced = recipe.ProducedThingDef;
            if (stuff == null && produced?.MadeFromStuff == true)
            {
                stuff = GenStuff.DefaultStuffFor(produced);
            }

            if (produced?.MadeFromStuff == true && stuff == null)
            {
                return null;
            }

            if (stuff != null)
            {
                return ThingMaker.MakeThing(stuff);
            }

            return ingredients.Count > 0 ? ingredients[0] : null;
        }

        static void InterruptBillWorkers(Map map, Bill bill)
        {
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn pawn = pawns[i];
                if (pawn?.CurJob?.bill == bill)
                {
                    pawn.jobs.EndCurrentJob(JobCondition.InterruptForced);
                }
            }
        }
    }
}
