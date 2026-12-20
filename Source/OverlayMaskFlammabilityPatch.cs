using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: the map has heat, fertility, and affordance overlays, but no mask for how
    /// easily a cell catches fire. Flammability of things, filth, and terrain is only visible
    /// on the inspect pane, one cell at a time.
    ///
    /// Fix: a Patches-tab overlay paints flammable cells from ColorLibrary.Blue at 0 to
    /// ColorLibrary.Red at 2, opacity 0.33, rebuilt every 60 ticks. A Priority.Last postfix
    /// on PlaySettings.DoMapControls adds the toggle after the other map icons. The saved
    /// flag uses its own scribe key. Apply resolves every vanilla call the overlay makes,
    /// the Flammability and Mouseover_ButtonToggle defs, and the icon texture, and installs
    /// the hook only when all of them match. A missing call blocks the row and draws nothing.
    /// Leftover when loaded Core SK already has SK.FlammabilityOverlay,
    /// SK.FlammabilityOverlayComponent, or SK.FlammabilityOverlayMapComponent.
    ///
    /// Проблема: на карте есть оверлеи тепла, плодородия и affordance, но нет маски того,
    /// насколько легко клетка загорается. Воспламеняемость вещей, грязи и поверхности видна
    /// только в окне осмотра, по одной клетке.
    ///
    /// Исправление: оверлей вкладки «Патчи» красит горючие клетки от ColorLibrary.Blue при 0
    /// до ColorLibrary.Red при 2, прозрачность 0.33, пересборка каждые 60 тиков. Postfix
    /// Priority.Last на PlaySettings.DoMapControls добавляет переключатель после остальных
    /// иконок карты. Сохранённый флаг пишется своим ключом. Apply находит каждый ванильный
    /// вызов оверлея, дефы Flammability и Mouseover_ButtonToggle и текстуру иконки и ставит
    /// хук только когда все они на месте. Пропавший вызов блокирует строку и ничего не рисует.
    /// Leftover, когда в загруженном Core SK уже есть SK.FlammabilityOverlay,
    /// SK.FlammabilityOverlayComponent или SK.FlammabilityOverlayMapComponent.
    /// </summary>
    public static class OverlayMaskFlammabilityPatchFeatures
    {
        public const string FeatureName = "Overlay Mask: Flammability";
        public const string IconPath = "UI/Overlays/FlammabilityOverlay";
        public const string ToggleKey = "KebabTweaks.OverlayMaskFlammability.Toggle";

        static Texture2D icon;
        static bool ready;
        static bool runtimeFailed;
        static bool runtimeWarned;

        public static bool Ready => ready && !runtimeFailed;

        /// <summary>
        /// Resolves every call the overlay makes, then patches DoMapControls. A missing
        /// member skips the feature and leaves the map controls unchanged.
        ///
        /// Находит каждый вызов оверлея и патчит DoMapControls. Пропавший член пропускает
        /// фичу и не меняет кнопки карты.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                if (!OverlayMaskFlammabilityDeps.TryResolve(out string missing))
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.OverlayMaskFlammability,
                        FeatureName,
                        missing);
                    return;
                }

                HarmonyMethod postfix = new HarmonyMethod(
                    typeof(OverlayMaskFlammabilityPatchFeatures),
                    nameof(PlaySettings_DoMapControls));
                postfix.priority = Priority.Last;
                harmony.Patch(OverlayMaskFlammabilityDeps.DoMapControls, postfix: postfix);
                icon = OverlayMaskFlammabilityDeps.Icon;
                ready = true;
            }
            catch (Exception e)
            {
                ready = false;
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.OverlayMaskFlammability,
                    FeatureName,
                    "startup check failed: " + e.GetType().Name);
                Log.Warning("[HSK kebab tweaks] " + FeatureName + " startup check failed: " + e);
            }
        }

        /// <summary>
        /// Adds the overlay toggle after the other map icons. Does nothing when the patch
        /// is off, leftover and the Patches obsolete section is off, or startup checks failed.
        ///
        /// Добавляет переключатель оверлея после остальных иконок карты. Ничего не делает,
        /// когда патч выключен, leftover и раздел «Устаревшие» на вкладке патчей выключен,
        /// либо стартовые проверки не прошли.
        /// </summary>
        public static void PlaySettings_DoMapControls(WidgetRow row)
        {
            if (!Ready || !KebabTweaksSettings.IsOverlayMaskFlammabilityEnabled() || row == null)
            {
                return;
            }

            try
            {
                OverlayMaskFlammabilityComponent component = OverlayMaskFlammabilityComponent.Instance;
                if (component == null)
                {
                    return;
                }

                if (icon == null)
                {
                    icon = ContentFinder<Texture2D>.Get(IconPath, false);
                }

                if (icon == null)
                {
                    FailRuntime("icon texture was not found.");
                    return;
                }

                bool show = component.Show;
                row.ToggleableIcon(
                    ref show,
                    icon,
                    ToggleKey.Translate(),
                    SoundDefOf.Mouseover_ButtonToggle);
                if (show == component.Show)
                {
                    return;
                }

                component.Show = show;
                if (show)
                {
                    OverlayMaskFlammabilityMapComponent.RequestRebuild();
                }
            }
            catch (Exception e)
            {
                FailRuntime(e.GetType().Name);
            }
        }

        /// <summary>
        /// Stops drawing after a runtime failure and logs one warning.
        ///
        /// Останавливает отрисовку после ошибки во время игры и пишет одно предупреждение.
        /// </summary>
        public static void FailRuntime(string reason)
        {
            runtimeFailed = true;
            if (runtimeWarned)
            {
                return;
            }

            runtimeWarned = true;
            Log.Warning("[HSK kebab tweaks] " + FeatureName + " stopped: " + reason);
        }
    }

    /// <summary>
    /// Startup shape check for the vanilla calls, defs, and icon. One missing piece rejects
    /// the whole patch. StatDefOf and SoundDefOf are read only after the named defs exist.
    ///
    /// Проверка формы ванильных вызовов, дефов и иконки на старте. Одного пропавшего куска
    /// хватает, чтобы патч не встал. StatDefOf и SoundDefOf читаются только после того, как
    /// именованные дефы уже есть.
    /// </summary>
    static class OverlayMaskFlammabilityDeps
    {
        public static MethodInfo DoMapControls;
        public static Texture2D Icon;

        public static bool TryResolve(out string missing)
        {
            missing = null;
            var gaps = new List<string>();

            if (DefDatabase<StatDef>.DefCount == 0 || DefDatabase<SoundDef>.DefCount == 0)
            {
                missing = "stat or sound defs are not loaded.";
                return false;
            }

            if (DefDatabase<StatDef>.GetNamedSilentFail("Flammability") == null)
            {
                gaps.Add("StatDef Flammability");
            }

            if (DefDatabase<SoundDef>.GetNamedSilentFail("Mouseover_ButtonToggle") == null)
            {
                gaps.Add("SoundDef Mouseover_ButtonToggle");
            }

            DoMapControls = Require(
                gaps,
                "PlaySettings.DoMapControls(WidgetRow)",
                AccessTools.Method(typeof(PlaySettings), "DoMapControls", new[] { typeof(WidgetRow) }));
            if (DoMapControls != null && DoMapControls.ReturnType != typeof(void))
            {
                gaps.Add("PlaySettings.DoMapControls return type");
            }

            MethodInfo toggle = FindToggleableIcon();
            Require(gaps, "WidgetRow.ToggleableIcon(ref bool, Texture2D, string, SoundDef)", toggle);

            Require(
                gaps,
                "CellBoolDrawer constructor",
                FindCellBoolDrawerCtor());
            Require(gaps, "CellBoolDrawer.MarkForDraw", AccessTools.Method(typeof(CellBoolDrawer), nameof(CellBoolDrawer.MarkForDraw), Type.EmptyTypes));
            Require(gaps, "CellBoolDrawer.CellBoolDrawerUpdate", AccessTools.Method(typeof(CellBoolDrawer), nameof(CellBoolDrawer.CellBoolDrawerUpdate), Type.EmptyTypes));
            Require(gaps, "CellBoolDrawer.SetDirty", AccessTools.Method(typeof(CellBoolDrawer), nameof(CellBoolDrawer.SetDirty), Type.EmptyTypes));

            Require(
                gaps,
                "FireUtility.TerrainFlammability(IntVec3, Map)",
                AccessTools.Method(typeof(FireUtility), nameof(FireUtility.TerrainFlammability), new[] { typeof(IntVec3), typeof(Map) }));
            Require(
                gaps,
                "StatExtension.GetStatValue(Thing, StatDef, bool, int)",
                AccessTools.Method(
                    typeof(StatExtension),
                    nameof(StatExtension.GetStatValue),
                    new[] { typeof(Thing), typeof(StatDef), typeof(bool), typeof(int) }));
            Require(
                gaps,
                "GenAdj.OccupiedRect(Thing)",
                AccessTools.Method(typeof(GenAdj), nameof(GenAdj.OccupiedRect), new[] { typeof(Thing) }));
            Require(
                gaps,
                "FogGrid.IsFogged(IntVec3)",
                AccessTools.Method(typeof(FogGrid), nameof(FogGrid.IsFogged), new[] { typeof(IntVec3) }));
            Require(
                gaps,
                "CellIndices.CellToIndex(IntVec3)",
                AccessTools.Method(typeof(CellIndices), nameof(CellIndices.CellToIndex), new[] { typeof(IntVec3) }));
            Require(
                gaps,
                "CellIndices.IndexToCell(int)",
                AccessTools.Method(typeof(CellIndices), nameof(CellIndices.IndexToCell), new[] { typeof(int) }));
            Require(
                gaps,
                "ContentFinder<Texture2D>.Get(string, bool)",
                AccessTools.Method(typeof(ContentFinder<Texture2D>), "Get", new[] { typeof(string), typeof(bool) }));
            Require(
                gaps,
                "Translator.Translate(string)",
                AccessTools.Method(typeof(Translator), nameof(Translator.Translate), new[] { typeof(string) }));

            RequireField(gaps, "Map.fogGrid", AccessTools.Field(typeof(Map), nameof(Map.fogGrid)));
            RequireField(gaps, "Map.listerThings", AccessTools.Field(typeof(Map), nameof(Map.listerThings)));
            RequireField(gaps, "Map.cellIndices", AccessTools.Field(typeof(Map), nameof(Map.cellIndices)));
            RequireField(gaps, "Thing.def", AccessTools.Field(typeof(Thing), nameof(Thing.def)));
            RequireField(gaps, "ThingDef.category", AccessTools.Field(typeof(ThingDef), nameof(ThingDef.category)));
            RequireField(gaps, "ThingDef.filth", AccessTools.Field(typeof(ThingDef), nameof(ThingDef.filth)));
            RequireField(gaps, "FilthProperties.allowsFire", AccessTools.Field(typeof(FilthProperties), nameof(FilthProperties.allowsFire)));
            RequireField(gaps, "ColorLibrary.Blue", AccessTools.Field(typeof(ColorLibrary), nameof(ColorLibrary.Blue)));
            RequireField(gaps, "ColorLibrary.Red", AccessTools.Field(typeof(ColorLibrary), nameof(ColorLibrary.Red)));
            RequireField(gaps, "StatDefOf.Flammability", AccessTools.Field(typeof(StatDefOf), nameof(StatDefOf.Flammability)));
            RequireField(gaps, "SoundDefOf.Mouseover_ButtonToggle", AccessTools.Field(typeof(SoundDefOf), nameof(SoundDefOf.Mouseover_ButtonToggle)));

            if (AccessTools.Property(typeof(CellIndices), nameof(CellIndices.NumGridCells)) == null)
            {
                gaps.Add("CellIndices.NumGridCells");
            }

            if (AccessTools.Property(typeof(ListerThings), nameof(ListerThings.AllThings)) == null)
            {
                gaps.Add("ListerThings.AllThings");
            }

            if (AccessTools.Property(typeof(Map), nameof(Map.Size)) == null)
            {
                gaps.Add("Map.Size");
            }

            if (AccessTools.Property(typeof(Thing), nameof(Thing.Destroyed)) == null)
            {
                gaps.Add("Thing.Destroyed");
            }

            if (AccessTools.Property(typeof(Find), nameof(Find.Maps)) == null
                || AccessTools.Property(typeof(Find), nameof(Find.CurrentMap)) == null
                || AccessTools.Property(typeof(Find), nameof(Find.TickManager)) == null
                || AccessTools.Property(typeof(Find), nameof(Find.ScreenshotModeHandler)) == null)
            {
                gaps.Add("Find map, tick, or screenshot members");
            }

            if (AccessTools.Property(typeof(TickManager), nameof(TickManager.TicksGame)) == null)
            {
                gaps.Add("TickManager.TicksGame");
            }

            if (AccessTools.Property(typeof(ScreenshotModeHandler), nameof(ScreenshotModeHandler.Active)) == null)
            {
                gaps.Add("ScreenshotModeHandler.Active");
            }

            if (AccessTools.Method(typeof(Game), "GetComponent", Type.EmptyTypes) == null)
            {
                gaps.Add("Game.GetComponent");
            }

            if (AccessTools.Method(typeof(Map), "GetComponent", Type.EmptyTypes) == null)
            {
                gaps.Add("Map.GetComponent");
            }

            if (gaps.Count == 0)
            {
                try
                {
                    if (StatDefOf.Flammability == null)
                    {
                        gaps.Add("StatDefOf.Flammability");
                    }

                    if (SoundDefOf.Mouseover_ButtonToggle == null)
                    {
                        gaps.Add("SoundDefOf.Mouseover_ButtonToggle");
                    }
                }
                catch (Exception)
                {
                    gaps.Add("StatDefOf or SoundDefOf read");
                }
            }

            if (gaps.Count == 0)
            {
                try
                {
                    Icon = ContentFinder<Texture2D>.Get(OverlayMaskFlammabilityPatchFeatures.IconPath, false);
                }
                catch (Exception)
                {
                    Icon = null;
                }

                if (Icon == null)
                {
                    gaps.Add(OverlayMaskFlammabilityPatchFeatures.IconPath);
                }
            }

            if (gaps.Count == 0)
            {
                return true;
            }

            missing = string.Join(", ", gaps.ToArray()) + " missing or a different shape.";
            return false;
        }

        static MethodInfo FindToggleableIcon()
        {
            MethodInfo[] methods = typeof(WidgetRow).GetMethods(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo method = methods[i];
                if (method.Name != nameof(WidgetRow.ToggleableIcon) || method.ReturnType != typeof(void))
                {
                    continue;
                }

                ParameterInfo[] ps = method.GetParameters();
                if (ps.Length < 3)
                {
                    continue;
                }

                if (ps[0].ParameterType != typeof(bool).MakeByRefType()
                    || ps[1].ParameterType != typeof(Texture2D)
                    || ps[2].ParameterType != typeof(string))
                {
                    continue;
                }

                if (ps.Length >= 4 && ps[3].ParameterType != typeof(SoundDef))
                {
                    continue;
                }

                return method;
            }

            return null;
        }

        static ConstructorInfo FindCellBoolDrawerCtor()
        {
            return AccessTools.Constructor(
                typeof(CellBoolDrawer),
                new[]
                {
                    typeof(Func<int, bool>),
                    typeof(Func<Color>),
                    typeof(Func<int, Color>),
                    typeof(int),
                    typeof(int),
                    typeof(int),
                    typeof(float)
                });
        }

        static MethodInfo Require(List<string> gaps, string name, MethodInfo method)
        {
            if (method == null)
            {
                gaps.Add(name);
            }

            return method;
        }

        static ConstructorInfo Require(List<string> gaps, string name, ConstructorInfo ctor)
        {
            if (ctor == null)
            {
                gaps.Add(name);
            }

            return ctor;
        }

        static FieldInfo RequireField(List<string> gaps, string name, FieldInfo field)
        {
            if (field == null)
            {
                gaps.Add(name);
            }

            return field;
        }
    }

    /// <summary>
    /// Saved toggle for the flammability mask. The scribe key is not the Core SK key.
    ///
    /// Сохранённый переключатель маски воспламеняемости. Ключ записи не совпадает с ключом Core SK.
    /// </summary>
    public class OverlayMaskFlammabilityComponent : GameComponent
    {
        public bool Show;

        public OverlayMaskFlammabilityComponent(Game game)
        {
        }

        public static OverlayMaskFlammabilityComponent Instance =>
            Current.Game?.GetComponent<OverlayMaskFlammabilityComponent>();

        public override void ExposeData()
        {
            Scribe_Values.Look(ref Show, "kebabOverlayMaskFlammability", false);
        }
    }

    /// <summary>
    /// Per-map flammability colors. Map.FillComponents constructs every MapComponent subclass.
    /// Tick and draw stay idle until Apply succeeded and the patch is running.
    ///
    /// Цвета воспламеняемости на карту. Map.FillComponents создаёт каждый подкласс MapComponent.
    /// Тик и отрисовка молчат, пока Apply не прошёл и патч не запущен.
    /// </summary>
    public class OverlayMaskFlammabilityMapComponent : MapComponent
    {
        const int RebuildInterval = 60;
        const int RenderQueue = 3610;
        const float OverlayOpacity = 0.33f;
        const float StatMax = 2f;
        const float BurnThreshold = 0.01f;

        float[] score;
        bool[] blocked;
        byte[] draw;
        CellBoolDrawer drawer;
        int lastRebuildTick = -1;
        bool pending;

        public OverlayMaskFlammabilityMapComponent(Map map) : base(map)
        {
        }

        public static void RequestRebuild()
        {
            if (Find.Maps == null)
            {
                return;
            }

            for (int i = 0; i < Find.Maps.Count; i++)
            {
                OverlayMaskFlammabilityMapComponent component =
                    Find.Maps[i].GetComponent<OverlayMaskFlammabilityMapComponent>();
                if (component != null)
                {
                    component.pending = true;
                }
            }
        }

        public override void MapComponentTick()
        {
            if (!Shown() || map != Find.CurrentMap || !Due())
            {
                return;
            }

            TryRebuild();
        }

        public override void MapComponentDraw()
        {
            if (!Shown() || Find.ScreenshotModeHandler.Active)
            {
                return;
            }

            try
            {
                if (Due())
                {
                    Rebuild();
                }

                EnsureDrawer();
                drawer.MarkForDraw();
                drawer.CellBoolDrawerUpdate();
            }
            catch (Exception e)
            {
                OverlayMaskFlammabilityPatchFeatures.FailRuntime(e.GetType().Name);
            }
        }

        bool Shown()
        {
            if (!OverlayMaskFlammabilityPatchFeatures.Ready
                || !KebabTweaksSettings.IsOverlayMaskFlammabilityEnabled())
            {
                return false;
            }

            OverlayMaskFlammabilityComponent component = OverlayMaskFlammabilityComponent.Instance;
            return component != null && component.Show;
        }

        bool Due()
        {
            if (pending || lastRebuildTick < 0)
            {
                return true;
            }

            return Find.TickManager.TicksGame - lastRebuildTick >= RebuildInterval;
        }

        void TryRebuild()
        {
            try
            {
                Rebuild();
            }
            catch (Exception e)
            {
                OverlayMaskFlammabilityPatchFeatures.FailRuntime(e.GetType().Name);
            }
        }

        void Rebuild()
        {
            lastRebuildTick = Find.TickManager.TicksGame;
            pending = false;
            int count = map.cellIndices.NumGridCells;
            EnsureBuffers(count);
            for (int i = 0; i < count; i++)
            {
                score[i] = -1f;
                blocked[i] = false;
            }

            List<Thing> things = map.listerThings.AllThings;
            for (int i = 0; i < things.Count; i++)
            {
                Consider(things[i]);
            }

            for (int i = 0; i < count; i++)
            {
                float terrain = FireUtility.TerrainFlammability(map.cellIndices.IndexToCell(i), map);
                if (terrain >= BurnThreshold && terrain > score[i])
                {
                    score[i] = terrain;
                }
            }

            for (int i = 0; i < count; i++)
            {
                if (blocked[i])
                {
                    draw[i] = 1;
                }
                else if (score[i] < 0f)
                {
                    draw[i] = 0;
                }
                else
                {
                    draw[i] = Encode(score[i]);
                }
            }

            EnsureDrawer();
            drawer.SetDirty();
        }

        void Consider(Thing thing)
        {
            if (thing == null || thing.Destroyed || thing is Fire)
            {
                return;
            }

            ThingCategory category = thing.def.category;
            bool structure = category == ThingCategory.Pawn
                || category == ThingCategory.Item
                || category == ThingCategory.Building
                || category == ThingCategory.Plant;
            bool trace = category == ThingCategory.Filth || category == ThingCategory.Gas;
            if (!structure && !trace)
            {
                return;
            }

            if (category == ThingCategory.Filth && thing.def.filth != null && !thing.def.filth.allowsFire)
            {
                PaintBlock(thing);
                return;
            }

            float flam = thing.GetStatValue(StatDefOf.Flammability);
            if (trace && flam < BurnThreshold)
            {
                return;
            }

            PaintScore(thing, flam);
        }

        void PaintScore(Thing thing, float flam)
        {
            CellRect rect = thing.OccupiedRect();
            for (int z = rect.minZ; z <= rect.maxZ; z++)
            {
                for (int x = rect.minX; x <= rect.maxX; x++)
                {
                    int index = Index(x, z);
                    if (index < 0)
                    {
                        continue;
                    }

                    if (flam > score[index])
                    {
                        score[index] = flam;
                    }
                }
            }
        }

        void PaintBlock(Thing thing)
        {
            CellRect rect = thing.OccupiedRect();
            for (int z = rect.minZ; z <= rect.maxZ; z++)
            {
                for (int x = rect.minX; x <= rect.maxX; x++)
                {
                    int index = Index(x, z);
                    if (index >= 0)
                    {
                        blocked[index] = true;
                    }
                }
            }
        }

        int Index(int x, int z)
        {
            if (x < 0 || z < 0 || x >= map.Size.x || z >= map.Size.z)
            {
                return -1;
            }

            return map.cellIndices.CellToIndex(new IntVec3(x, 0, z));
        }

        static byte Encode(float flam)
        {
            if (flam < BurnThreshold)
            {
                return 1;
            }

            float t = flam / StatMax;
            if (t > 1f)
            {
                t = 1f;
            }

            int step = (int)(t * 254f + 0.5f);
            if (step < 1)
            {
                step = 1;
            }
            else if (step > 254)
            {
                step = 254;
            }

            return (byte)(1 + step);
        }

        void EnsureBuffers(int count)
        {
            if (score != null && score.Length == count)
            {
                return;
            }

            score = new float[count];
            blocked = new bool[count];
            draw = new byte[count];
        }

        void EnsureDrawer()
        {
            if (drawer != null)
            {
                return;
            }

            drawer = new CellBoolDrawer(
                CellVisible,
                () => Color.white,
                ColorForIndex,
                map.Size.x,
                map.Size.z,
                RenderQueue,
                OverlayOpacity);
        }

        bool CellVisible(int index)
        {
            if (draw == null || draw[index] == 0)
            {
                return false;
            }

            return !map.fogGrid.IsFogged(map.cellIndices.IndexToCell(index));
        }

        Color ColorForIndex(int index)
        {
            byte value = draw[index];
            float t = value <= 1 ? 0f : (value - 1) / 254f;
            return Color.Lerp(ColorLibrary.Blue, ColorLibrary.Red, t);
        }
    }
}
