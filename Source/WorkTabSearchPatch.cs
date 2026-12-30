using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using HSK.KebabTweaks.KebabSwitches;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: The Work tab shows every work column at once. The only names a player can look
    /// for are the column title and the hover text above the sort hint.
    ///
    /// Fix: When Work Tab already draws a search field, that field is used and a second box is not
    /// drawn. Typed text then also matches the description, the hover text above the sort hint,
    /// and the English and Russian names. While the corner checkbox is on, the search icon and
    /// the field sit in the top-left corner of the window. While it is off, the field keeps the
    /// gap Work Tab draws. While Reduce the gaps between columns is on, each work column is as
    /// wide as a row. When
    /// Work Tab has no search field, a box is drawn in the empty left of that top strip when Work
    /// Tab is loaded and every call this hook uses is still present. Typed text hides a work
    /// column when that text is not in the title or in that hover text, in the active language,
    /// English, or Russian. A work type stays when its own text matches or any sub-work matches.
    /// While that work type is expanded, a match on the work type keeps every sub-work, including
    /// sub-works whose own text does not match. A sub-work whose own text matches stays while its
    /// work type is expanded. Columns that are not work
    /// stay. The window does not become narrower than the first open with priorities collapsed.
    /// A missing mod, a missing call, or a throw skips the hook or leaves the columns Work Tab
    /// already built. When the clear checkbox is on, Ctrl+right-click on a colony colonist
    /// name sets every priority of that colonist to 0 and does not open the pawn.
    /// Ctrl+right-click on a work column, including a priority box in that column, sets that
    /// work to 0 for every colonist the column already changes. The title click is taken in
    /// HeaderClicked. Inclined, vertical, and stacked headers send that click there and mark it
    /// used before HeaderInteractions runs. Hover follows the label Work Tab tests: a slanted
    /// band, the upright column, or the bottom strip. The plain column rectangle misses the
    /// slanted label. Clearing a work also sets its
    /// sub-works to 0. A sub-work column sets only that sub-work. Number mode and checkbox
    /// mode both store 0 for every hour. A missing clear call leaves the search in place and
    /// veils the checkbox. While the checkbox is on, one newline adds that hint under the
    /// other hotkey lines of a work header, and on a colonist name before the blank line
    /// that already separates the colonist info. The current name column writes that tip
    /// inside DoCell and has no GetTooltip, so the line is published again on that same tip
    /// and only for the Work table. When the scroll checkbox is on, Shift+scroll on a colonist or a work
    /// header, including a sub-work header, changes priorities the same way Shift+click does
    /// there. Wheel ticks that arrive on the horizontal axis are read before Work Tab checks
    /// the wheel. On a colonist the event is then consumed so the row list does not move as
    /// well. Plain scroll on the Work tab horizontal bar moves the table sideways, so that
    /// bar does not need Shift. Work Tab's own disabled scroll wheel still blocks the
    /// priority wheel. A missing call veils this checkbox and leaves search and the clear
    /// hotkey in place. A round arrow left of Work Tab's three top buttons asks, then resets
    /// those three buttons and the hidden columns of the current page. When hiding is on,
    /// Alt+left-click on a work header hides or restores that column, and hiding a work also
    /// hides its sub-works. When extra pages are above 0, a left triangle and a right triangle
    /// sit left of that arrow. The eye sits left of those triangles, or left of the arrow when
    /// there are no extra pages. It is drawn only while at least one column is hidden, and it
    /// swaps visible work columns with hidden ones. Each save file keeps its own pages in
    /// Mod_HSK kebab tweaks_WorkTabFeatures.xml in the Config folder. Writing or deleting a
    /// save updates that file only. The checkboxes and the start-page count stay in the mod
    /// settings file. A new
    /// scenario, including a dev quickstart, copies the start-page setting into that live count.
    /// Loading a save keeps the count stored in the file. The start-page setting stays while the
    /// main menu shows 0 live pages. Loading
    /// that file puts its page count in place before Work Tab reads the colony, then opens the
    /// page that was current when the file was written. Only that page assigns priorities.
    /// A page created by moving onto it starts reset. Lowering the
    /// number drops only the pages of this save that sit above the new limit. A full settings
    /// reset drops the extra pages of every stored save. Page 0 stays.
    ///
    /// Проблема: Вкладка Работа показывает все столбцы работ сразу. Имена, которые игрок может
    /// искать, - это заголовок столбца и текст при наведении выше подсказки сортировки.
    ///
    /// Исправление: Если Work Tab уже рисует поле поиска, используется оно, второе поле не рисуется.
    /// Набранный текст тогда также совпадает с описанием, текстом при наведении выше подсказки
    /// сортировки и английскими и русскими именами. Пока чекбокс верхнего угла включён, иконка
    /// поиска и поле стоят в верхнем левом углу окна. Пока он выключен, поле сохраняет отступ,
    /// который рисует Work Tab. Пока включено «Уменьшить отступы между колонками», каждый столбец
    /// работы по ширине равен строке.
    /// Если своего поля у Work Tab нет, поле рисуется в пустой левой части верхней полосы, когда
    /// Work Tab загружен и все вызовы, которыми пользуется этот хук, ещё на месте. Набранный текст
    /// скрывает столбец работы, если его нет в заголовке и в этом тексте при наведении, на активном
    /// языке, английском или русском. Тип работы остаётся, если совпал его текст или любая подработа.
    /// Пока этот тип работы развёрнут, совпадение типа оставляет каждую подработу, в том числе
    /// подработы, чей собственный текст не совпал. Подработа, чей собственный текст совпал, остаётся,
    /// пока её тип работы развёрнут. Столбцы,
    /// которые не являются работой, остаются. Окно не становится уже первого открытия со свёрнутыми
    /// приоритетами. Нет мода, нет вызова или исключение - хук пропускается, либо остаются столбцы,
    /// которые Work Tab уже собрал. Когда чекбокс обнуления включён, Ctrl+ПКМ по имени
    /// колониста поселения ставит все его приоритеты в 0 и не открывает поселенца. Ctrl+ПКМ
    /// по столбцу работы, включая клетку приоритета в этом столбце, ставит эту работу в 0
    /// каждому колонисту, которого столбец уже меняет. Щелчок по заголовку берётся в
    /// HeaderClicked. Наклонные, вертикальные и столбиком заголовки отдают этот щелчок туда
    /// и помечают его использованным до HeaderInteractions. Наведение идёт за меткой, которую
    /// проверяет Work Tab: наклонная полоса, прямой столбец или нижняя полоска. Прямоугольник
    /// столбца наклонную метку не накрывает. Обнуление работы также ставит в 0 её
    /// подработы. Столбец подработы ставит в 0 только эту подработу. Числовой режим и режим
    /// галочек оба пишут 0 на все часы. Если вызов обнуления пропал, поиск остаётся, а чекбокс
    /// получает вуаль. Пока чекбокс включён, один перенос строки добавляет эту подсказку под
    /// остальные строки клавиш заголовка работы и на имя колониста до пустой строки, которая
    /// уже отделяет информацию о поселенце. Текущий столбец имени пишет эту подсказку внутри
    /// DoCell и не имеет GetTooltip, поэтому строка публикуется снова на той же подсказке
    /// и только для вкладки Работа.
    /// Когда чекбокс прокрутки включён, Shift+прокрутка по колонисту или заголовку работы,
    /// включая заголовок подработы, меняет приоритеты так же, как Shift+клик в этом месте.
    /// Тики колеса, которые приходят по горизонтальной оси, читаются до проверки Work Tab.
    /// На колонисте событие затем гасится, чтобы список строк не сдвигался вместе с
    /// приоритетом. Обычная прокрутка по горизонтальной полосе вкладки Работа двигает
    /// таблицу вбок, поэтому для этой полосы Shift не нужен. Своя настройка Work Tab
    /// «отключить прокрутку» по-прежнему блокирует колесо приоритетов. Если вызов пропал,
    /// этот чекбокс получает вуаль, а поиск и обнуление остаются. Круглая стрелка левее трёх
    /// верхних кнопок Work Tab спрашивает и затем сбрасывает эти три кнопки и скрытые столбцы
    /// текущей страницы. Когда скрытие включено, Alt+ЛКМ по заголовку работы скрывает или
    /// возвращает столбец, а скрытие работы скрывает и её подработы. Если дополнительных
    /// страниц больше 0, левее этой стрелки стоят левый и правый треугольники. Глаз стоит левее
    /// треугольников, а если дополнительных страниц нет - левее стрелки. Он рисуется, только
    /// пока скрыт хотя бы один столбец, и меняет видимые столбцы работ со скрытыми. У каждого
    /// файла сейва свои страницы, они лежат в Mod_HSK kebab tweaks_WorkTabFeatures.xml в папке
    /// Config. Запись или удаление сейва меняет только этот файл. Чекбоксы и число стартовых
    /// страниц остаются в файле настроек мода. Новый старт сценария, включая быстрый старт разработчика,
    /// копирует настройку стартовых страниц в это живое число. Загрузка сейва оставляет число
    /// из файла. Настройка стартовых страниц остаётся, пока главное меню показывает 0 живых
    /// страниц. Загрузка файла ставит его число страниц до того, как Work Tab
    /// читает колонию, и открывает страницу, которая была текущей при записи файла. Приоритет
    /// задаёт только она. Страница, открытая первый раз, создаётся сброшенной. Уменьшение числа стирает только страницы этого сейва выше нового
    /// предела. Полный сброс настроек стирает дополнительные страницы всех записанных сейвов.
    /// Нулевая страница остаётся.
    /// </summary>
    public static partial class WorkTabSearchFeatures
    {
        public const string PackageId = "arof.fluffy.worktab.continued";
        public const string CurrentPackageId = "Fluffy.WorkTab";

        const string FeatureName = "Work Tab Search Patch";
        const string WindowTypeName = "WorkTab.MainTabWindow_WorkTab";
        const string WorkTypeWorkerName = "WorkTab.PawnColumnWorker_WorkType";
        const string GiverWorkerName = "WorkTab.PawnColumnWorker_WorkGiver";
        const string GiverDefName = "WorkTab.PawnColumnDef_WorkGiver";
        const string AbstractWorkerName = "WorkTab.AbstractPawnColumnWorker";
        const float SearchHeight = 24f;
        const float SearchMaxWidth = 260f;
        const float SearchGap = 12f;
        const float NativeSearchInset = 10f;
        const float NativeSearchWidth = 200f;

        static readonly string[] HintKeys =
        {
            "ClickToSortByThisColumn",
            "WorkPriorityShiftClickTip",
            "WorkPriorityShiftClickEnableDisableTip",
            "WorkTab.DetailedColumnTip",
            "WorkTab.ToggleColumnTip",
            "WorkTab.ExpandWorkgiversColumnTip",
            "WorkTab.CollapseWorkgiversColumnTip",
        };

        static readonly string[] WorkTypeFields = { "label", "labelShort", "gerundLabel", "description" };
        static readonly string[] GiverFields = { "label", "gerund", "description" };

        static readonly QuickSearchWidget Search = new QuickSearchWidget();
        static readonly Dictionary<string, string[]> WorkBlocks = new Dictionary<string, string[]>();
        static readonly Dictionary<string, string[]> GiverBlocks = new Dictionary<string, string[]>();
        static readonly HashSet<string> WorkHits = new HashSet<string>();
        static readonly HashSet<string> GiverHits = new HashSet<string>();
        static readonly HashSet<LoadedLanguage> LanguagesLoaded = new HashSet<LoadedLanguage>();

        static MethodInfo doWindowContents;
        static MethodInfo doSearch;
        static MethodInfo rebuildTable;
        static MethodInfo notifyColumnsChanged;
        static MethodInfo matchesSearch;
        static FieldInfo nativeSearchField;
        static FieldInfo nativeFilterField;
        static PropertyInfo nativeFilterText;
        static PropertyInfo expandedProperty;
        static bool usesNativeSearch;
        static bool searchTopMissed;
        static List<PawnColumnDef> nativeFullColumns;
        static MethodInfo workTypeHeader;
        static MethodInfo giverHeader;
        static PropertyInfo tableProperty;
        static FieldInfo giverField;
        static Type workTypeWorkerType;
        static Type giverWorkerType;
        static Type giverDefType;
        static float priorityLabelWidth = 160f;
        static bool wasEnabled;
        static bool runtimeFailed;
        static bool tipFailed;
        static bool languageFailed;
        static bool minWidthCaptured;
        static bool suppressWork;
        static float capturedMinWidth;
        static string appliedQuery = string.Empty;
        static string blocksLanguage;
        static string preparedQuery;
        static string foldedQuery = string.Empty;
        static string[] hints = Array.Empty<string>();

        public static bool ClearHotkeyInstalled;
        static bool headerClickPatched;
        static bool headerGestureHandled;
        static MethodInfo workHeaderClicked;
        static MethodInfo headerHovered;
        public static bool ScrollHotkeyInstalled;
        public static bool AlignTopInstalled = true;
        public static bool TightColumnsInstalled = true;
        const int WorkRowHeight = 30;
        static MethodInfo setWorkPriority;
        static MethodInfo setGiverPriority;
        static MethodInfo disableAll;
        static FieldInfo playSoundsField;
        static string clearSkip;
        static int workScrollDepth;
        static int scrollBarInserts;
        static string scrollSkip;
        static PropertyInfo scrollStates;
        static FieldInfo scrollStateList;
        static FieldInfo scrollViewDepth;
        static PropertyInfo scrollStateCount;
        static MethodInfo scrollStatePeek;
        static MethodInfo scrollStateItem;
        static FieldInfo scrollStatePosition;
        static FieldInfo scrollStateVisible;
        static FieldInfo scrollStateMaxX;
        static FieldInfo scrollStateMaxY;
        static MethodInfo beginScroll;
        static MethodInfo endWidgetsScroll;
        static readonly Stack<bool> scrollBarsShown = new Stack<bool>();
        static FieldInfo disableScrollwheel;

        /// <summary>
        /// Veils the row when Work Tab is absent or a call this hook depends on is missing.
        ///
        /// Вешает вуаль, если нет Work Tab или пропал вызов, от которого зависит этот хук.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!WorkTabLoaded())
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.WorkTabSearch,
                    FeatureName,
                    "Work Tab");
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.WorkTabSearch,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the window and rebuild hooks when every dependent call is present.
        ///
        /// Ставит хуки окна и пересборки, когда все зависимые вызовы на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                if (!WorkTabLoaded() || MissingRequirement() != null)
                {
                    NoteIfMissing();
                    return;
                }

                ReadLayout();
                harmony.Patch(
                    doWindowContents,
                    postfix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(DoWindowContents_Postfix))
                    {
                        priority = Priority.Last
                    });
                harmony.Patch(
                    rebuildTable,
                    postfix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(RebuildTable_Postfix))
                    {
                        priority = Priority.Last
                    });
                if (usesNativeSearch)
                {
                    harmony.Patch(
                        matchesSearch,
                        postfix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(MatchesSearch_Postfix)));
                    harmony.Patch(
                        doSearch,
                        transpiler: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(DoSearch_Transpiler)));
                }

                Log.Message("[HSK kebab tweaks] Work Tab Search Patch loaded.");
                if (!InstallClear(harmony))
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add the clear hotkey: "
                        + (clearSkip ?? "a clear call is missing") + ".");
                }

                if (!InstallScroll(harmony))
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add the scroll hotkey: "
                        + (scrollSkip ?? "a scroll call is missing") + ".");
                }

                InstallChrome(harmony);
                if (!InstallTightColumns(harmony))
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not narrow the work columns: "
                        + "a work column width method was not found.");
                }
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.WorkTabSearch,
                    FeatureName,
                    "the Work tab search hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Work Tab Search Patch failed to apply: " + e);
            }
        }

        /// <summary>
        /// Draws the box and asks Work Tab to rebuild when the typed text or the enable flag changes.
        /// Work Tab's own search field is left in place. Off leaves this box hidden. A throw does
        /// not change columns.
        ///
        /// Рисует поле и просит Work Tab пересобрать столбцы, когда меняется текст или включение.
        /// Своё поле поиска Work Tab остаётся на месте. В выключенном состоянии это поле скрыто.
        /// Исключение столбцы не меняет.
        /// </summary>
        public static void DoWindowContents_Postfix(object __instance, Rect rect)
        {
            if (!KebabTweaksSettings.IsWorkTabSearchEnabled())
            {
                if (wasEnabled && appliedQuery.Length != 0)
                {
                    appliedQuery = string.Empty;
                    Notify(__instance);
                }

                wasEnabled = false;
                return;
            }

            wasEnabled = true;
            if (Event.current != null && Event.current.type == EventType.Layout)
            {
                return;
            }

            try
            {
                if (!usesNativeSearch)
                {
                    DrawSearch(rect);
                    string query = Search.filter?.Text ?? string.Empty;
                    if (!string.Equals(query, appliedQuery, StringComparison.Ordinal))
                    {
                        appliedQuery = query;
                        Notify(__instance);
                    }
                }

                DrawWorkTabChrome(rect, __instance as Window);
            }
            catch (Exception e)
            {
                LogRuntime(e);
            }
        }

        /// <summary>
        /// Hides work columns that do not match and keeps the window at least as wide as the first
        /// collapsed open. An empty box leaves the columns Work Tab built, except columns the player
        /// hid. A throw does too.
        ///
        /// Скрывает столбцы работ без совпадения и держит окно не уже первого свёрнутого открытия.
        /// Пустое поле оставляет столбцы, которые собрал Work Tab, кроме столбцов, которые скрыл
        /// игрок. Исключение тоже.
        /// </summary>
        public static void RebuildTable_Postfix(object __instance)
        {
            if (!KebabTweaksSettings.IsWorkTabSearchEnabled())
            {
                return;
            }

            try
            {
                Window window = __instance as Window;
                PawnTable table = tableProperty?.GetValue(__instance) as PawnTable;
                List<PawnColumnDef> columns = PawnTableDefOf.Work?.columns;
                if (window == null || columns == null)
                {
                    return;
                }

                if (!ListHasGiver(columns) && !minWidthCaptured)
                {
                    capturedMinWidth = window.windowRect.width;
                    minWidthCaptured = true;
                }

                bool hiding = ColumnHidingActive();
                if (usesNativeSearch)
                {
                    ApplyNativeColumns(window, table, columns, hiding);
                    return;
                }

                string query = Search.filter?.Text ?? string.Empty;
                if (query.NullOrEmpty() && !hiding)
                {
                    ApplyMinWidth(window, window.windowRect.width);
                    return;
                }

                List<PawnColumnDef> filtered = columns;
                if (!query.NullOrEmpty())
                {
                    Prepare(query, columns, table);
                    filtered = Filter(columns);
                }

                if (hiding)
                {
                    filtered = FilterHiddenColumns(filtered);
                }

                if (query.NullOrEmpty() && SameColumnList(columns, filtered))
                {
                    ApplyMinWidth(window, window.windowRect.width);
                    return;
                }

                PawnTableDefOf.Work.columns = filtered;
                try
                {
                    if (table == null)
                    {
                        return;
                    }

                    table.SetDirty();
                    float width = Mathf.Min(table.Size.x, UI.screenWidth);
                    ApplyMinWidth(window, width);
                }
                catch
                {
                    PawnTableDefOf.Work.columns = columns;
                    throw;
                }
            }
            catch (Exception e)
            {
                LogRuntime(e);
            }
        }

        /// <summary>
        /// Names the first dependent call that is gone. Language data is not loaded here.
        ///
        /// Называет первый пропавший зависимый вызов. Данные языков здесь не загружаются.
        /// </summary>
        static string MissingRequirement()
        {
            Type windowType = WorkTabType(WindowTypeName);
            if (windowType == null)
            {
                return "WorkTab.MainTabWindow_WorkTab was not found in Work Tab.";
            }

            if (!typeof(Window).IsAssignableFrom(windowType))
            {
                return "WorkTab.MainTabWindow_WorkTab is no longer a window.";
            }

            doWindowContents = DeclaredMethod(windowType, "DoWindowContents", new[] { typeof(Rect) });
            if (doWindowContents == null || doWindowContents.ReturnType != typeof(void))
            {
                return "MainTabWindow_WorkTab.DoWindowContents(Rect) was not found.";
            }

            nativeSearchField = windowType.GetField(
                "Search",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            doSearch = DeclaredMethod(windowType, "DoSearch", new[] { typeof(Rect) });
            Type abstractWorker = WorkTabType(AbstractWorkerName);
            matchesSearch = abstractWorker == null
                ? null
                : abstractWorker.GetProperty(
                    "MatchesSearch",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetGetMethod(true);
            usesNativeSearch = nativeSearchField != null
                && nativeSearchField.FieldType == typeof(QuickSearchWidget)
                && doSearch != null
                && matchesSearch != null
                && abstractWorker.Assembly == windowType.Assembly;

            MethodInfo parameterless = DeclaredMethod(windowType, "RebuildTable", Type.EmptyTypes);
            MethodInfo withFlag = DeclaredMethod(windowType, "RebuildTable", new[] { typeof(bool) });
            rebuildTable = usesNativeSearch ? withFlag ?? parameterless : parameterless;
            if (rebuildTable == null || rebuildTable.ReturnType != typeof(void))
            {
                return usesNativeSearch
                    ? "MainTabWindow_WorkTab.RebuildTable(bool) was not found."
                    : "MainTabWindow_WorkTab.RebuildTable() was not found.";
            }

            notifyColumnsChanged = DeclaredMethod(windowType, "Notify_ColumnsChanged", Type.EmptyTypes);
            if (notifyColumnsChanged == null || notifyColumnsChanged.ReturnType != typeof(void))
            {
                return "MainTabWindow_WorkTab.Notify_ColumnsChanged() was not found.";
            }

            if (!usesNativeSearch && !Calls(doWindowContents, windowType.FullName, "RebuildTable"))
            {
                return "DoWindowContents no longer calls RebuildTable.";
            }

            if (!usesNativeSearch && !Calls(rebuildTable, "RimWorld.PawnTable", "SetDirty"))
            {
                return "RebuildTable no longer calls PawnTable.SetDirty.";
            }

            if (!StoresField(notifyColumnsChanged, windowType))
            {
                return "Notify_ColumnsChanged no longer stores the rebuild flag.";
            }

            tableProperty = windowType.GetProperty(
                "Table",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (tableProperty?.GetMethod == null || tableProperty.PropertyType != typeof(PawnTable))
            {
                return "MainTabWindow_WorkTab.Table is no longer a PawnTable.";
            }

            workTypeWorkerType = WorkTabType(WorkTypeWorkerName);
            giverWorkerType = WorkTabType(GiverWorkerName);
            if (workTypeWorkerType == null || giverWorkerType == null
                || workTypeWorkerType.Assembly != windowType.Assembly
                || giverWorkerType.Assembly != windowType.Assembly)
            {
                return "Work tab column workers were not found in Work Tab.";
            }

            workTypeHeader = HeaderTip(workTypeWorkerType);
            giverHeader = HeaderTip(giverWorkerType);
            if (workTypeHeader == null || giverHeader == null)
            {
                return "GetHeaderTip(PawnTable) was not found on a work column worker.";
            }

            giverDefType = WorkTabType(GiverDefName);
            giverField = giverDefType?.GetField(
                "workgiver",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (giverDefType == null || giverDefType.Assembly != windowType.Assembly
                || giverField == null || !typeof(WorkGiverDef).IsAssignableFrom(giverField.FieldType))
            {
                return "PawnColumnDef_WorkGiver.workgiver was not found in Work Tab.";
            }

            return null;
        }

        static void DrawSearch(Rect canvas)
        {
            float x = canvas.x;
            float y = canvas.y;
            float available = canvas.width / 3f - priorityLabelWidth / 2f - SearchGap;
            float width = Mathf.Clamp(available, SearchHeight, SearchMaxWidth);
            if (!KebabTweaksSettings.IsWorkTabSearchAlignTopEnabled())
            {
                x += NativeSearchInset;
                y += NativeSearchInset;
                width = NativeSearchWidth;
            }

            Search.OnGUI(new Rect(x, y, width, SearchHeight));
        }

        /// <summary>
        /// Keeps hidden columns off Work Tab's own list. Search stays on VisibleCurrently, so this
        /// does not remove a column only because its text missed.
        ///
        /// Оставляет скрытые столбцы вне списка Work Tab. Поиск остаётся на VisibleCurrently,
        /// поэтому столбец не убирается только из-за того, что его текст не совпал.
        /// </summary>
        static void ApplyNativeColumns(Window window, PawnTable table, List<PawnColumnDef> columns, bool hiding)
        {
            if (nativeFullColumns == null)
            {
                nativeFullColumns = new List<PawnColumnDef>(columns);
            }

            List<PawnColumnDef> filtered = hiding
                ? FilterHiddenColumns(nativeFullColumns)
                : nativeFullColumns;
            if (SameColumnList(columns, filtered))
            {
                ApplyMinWidth(window, window.windowRect.width);
                return;
            }

            PawnTableDefOf.Work.columns = filtered;
            try
            {
                if (table == null)
                {
                    return;
                }

                table.SetDirty();
                float width = Mathf.Min(table.Size.x, UI.screenWidth);
                ApplyMinWidth(window, width);
            }
            catch
            {
                PawnTableDefOf.Work.columns = columns;
                throw;
            }
        }

        /// <summary>
        /// Adds a description, hover, or other-language hit after Work Tab's own short label missed.
        /// An inactive field already matches every column, so that result stays.
        ///
        /// Добавляет совпадение описания, текста при наведении или другого языка после промаха
        /// короткой подписи Work Tab. Неактивное поле уже совпадает со всеми столбцами, этот
        /// результат остаётся.
        /// </summary>
        public static void MatchesSearch_Postfix(object __instance, ref bool __result)
        {
            if (__result || !KebabTweaksSettings.IsWorkTabSearchEnabled())
            {
                return;
            }

            try
            {
                PawnColumnWorker worker = __instance as PawnColumnWorker;
                PawnColumnDef column = worker?.def;
                if (column == null)
                {
                    return;
                }

                string query = NativeQuery();
                if (query.Length == 0)
                {
                    return;
                }

                PawnTable table = null;
                object window = CurrentWorkTab();
                if (window != null && tableProperty != null)
                {
                    table = tableProperty.GetValue(window) as PawnTable;
                }

                Prepare(query, PawnTableDefOf.Work?.columns, table);
                if (IsWorkType(column) && column.workType != null && WorkHits.Contains(column.workType.defName))
                {
                    __result = true;
                    return;
                }

                WorkGiverDef giver = GiverOf(column);
                if (giver != null && GiverHits.Contains(giver.defName))
                {
                    __result = true;
                }
            }
            catch (Exception e)
            {
                LogRuntime(e);
            }
        }

        /// <summary>
        /// Drops the 10px left and top insets on Work Tab's search rect while the checkbox is on.
        /// The 200px width stays. A missing x or y add leaves the rect Work Tab built.
        ///
        /// Убирает левые и верхние 10 пикселей отступа поля поиска Work Tab, пока чекбокс включён.
        /// Ширина 200 остаётся. Если нет сложения x или y, остаётся прямоугольник Work Tab.
        /// </summary>
        public static IEnumerable<CodeInstruction> DoSearch_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo getX = AccessTools.PropertyGetter(typeof(Rect), nameof(Rect.x));
            MethodInfo getY = AccessTools.PropertyGetter(typeof(Rect), nameof(Rect.y));
            MethodInfo pin = AccessTools.Method(typeof(WorkTabSearchFeatures), nameof(PinSearchEdge));
            var list = new List<CodeInstruction>(instructions);
            int xAdd = -1;
            int yAdd = -1;
            for (int i = 0; i < list.Count - 2; i++)
            {
                if ((list[i].opcode != OpCodes.Call && list[i].opcode != OpCodes.Callvirt)
                    || list[i + 1].opcode != OpCodes.Ldc_R4
                    || list[i + 2].opcode != OpCodes.Add)
                {
                    continue;
                }

                if (xAdd < 0 && Equals(list[i].operand, getX))
                {
                    xAdd = i + 2;
                }
                else if (yAdd < 0 && Equals(list[i].operand, getY))
                {
                    yAdd = i + 2;
                }
            }

            if (xAdd < 0 || yAdd < 0)
            {
                if (!searchTopMissed)
                {
                    searchTopMissed = true;
                    AlignTopInstalled = false;
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not move the search field: "
                        + "DoSearch no longer adds the corner inset.");
                }

                return list;
            }

            list[xAdd] = new CodeInstruction(OpCodes.Call, pin);
            list[yAdd] = new CodeInstruction(OpCodes.Call, pin);
            return list;
        }

        /// <summary>
        /// While the checkbox is on, a work column is as wide as a row. Vanilla
        /// GetMinCellHeight is 30 and these columns do not raise it, so the space beside
        /// the checkbox matches the space between rows. The slanted header strip is the
        /// column width times the sine of the angle. At the default 60 degrees that strip
        /// still holds the small font. A shallower angle makes the strip thinner, and the
        /// headers sit closer together. Horizontal labels can spill into the next column.
        ///
        /// Пока чекбокс включён, столбец работы по ширине равен строке. Ванильный
        /// GetMinCellHeight равен 30, и эти столбцы его не поднимают, поэтому зазор рядом
        /// с клеткой совпадает с зазором между строками. Полоса наклонного заголовка - это
        /// ширина столбца на синус угла. При обычных 60 градусах в неё ещё входит мелкий
        /// шрифт. Более пологий угол делает полосу тоньше, и заголовки стоят ближе.
        /// Горизонтальные подписи могут заходить на соседний столбец.
        /// </summary>
        public static void TightColumnWidth_Postfix(object __instance, ref int __result)
        {
            if (!KebabTweaksSettings.IsWorkTabSearchTightColumnsEnabled() || !IsWorkBoxColumn(__instance))
            {
                return;
            }

            __result = WorkRowHeight;
        }

        /// <summary>
        /// Asks Work Tab to measure its columns again after the gap checkbox changes.
        ///
        /// Просит Work Tab заново измерить столбцы после смены чекбокса зазоров.
        /// </summary>
        public static void MarkWorkTableDirty()
        {
            Type windowType = WorkTabType("WorkTab.MainTabWindow_WorkTab");
            MethodInfo mark = windowType == null
                ? null
                : windowType.GetMethod("SetCurrentWorkTabDirty", BindingFlags.Public | BindingFlags.Static);
            if (mark == null)
            {
                return;
            }

            try
            {
                mark.Invoke(null, null);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Finds a declared instance method that returns int. WorkTabMethod only accepts void.
        ///
        /// Ищет объявленный метод экземпляра, который возвращает int. WorkTabMethod принимает только void.
        /// </summary>
        static MethodInfo IntInstance(Type type, string name)
        {
            if (type == null)
            {
                return null;
            }

            MethodInfo method = type.GetMethod(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly,
                null,
                new[] { typeof(PawnTable) },
                null);
            if (method == null || method.ReturnType != typeof(int))
            {
                return null;
            }

            return method;
        }

        static bool InstallTightColumns(Harmony harmony)
        {
            Type workType = WorkTabType("WorkTab.PawnColumnWorker_WorkType");
            Type giverType = WorkTabType("WorkTab.PawnColumnWorker_WorkGiver");
            MethodInfo workMin = IntInstance(workType, "GetMinWidth");
            MethodInfo giverMin = IntInstance(giverType, "GetMinWidth");
            MethodInfo optimal = AccessTools.Method(
                typeof(PawnColumnWorker_WorkPriority),
                "GetOptimalWidth",
                new[] { typeof(PawnTable) });
            MethodInfo max = AccessTools.Method(
                typeof(PawnColumnWorker_WorkPriority),
                "GetMaxWidth",
                new[] { typeof(PawnTable) });
            if (workMin == null || giverMin == null || optimal == null || max == null)
            {
                TightColumnsInstalled = false;
                return false;
            }

            HarmonyMethod postfix = new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(TightColumnWidth_Postfix));
            harmony.Patch(workMin, postfix: postfix);
            harmony.Patch(giverMin, postfix: postfix);
            harmony.Patch(optimal, postfix: postfix);
            harmony.Patch(max, postfix: postfix);
            return true;
        }

        static bool IsWorkBoxColumn(object worker)
        {
            string name = worker?.GetType().FullName;
            return name == "WorkTab.PawnColumnWorker_WorkType"
                || name == "WorkTab.PawnColumnWorker_WorkGiver";
        }

        /// <summary>
        /// Returns the content edge while the checkbox is on, and Work Tab's padded edge while
        /// it is off. The same call pins the left edge and the top edge.
        ///
        /// Возвращает край области содержимого, пока чекбокс включён, и край с отступом Work Tab,
        /// пока он выключен. Тот же вызов прижимает и левый край, и верхний.
        /// </summary>
        public static float PinSearchEdge(float edge, float padding)
        {
            if (KebabTweaksSettings.IsWorkTabSearchAlignTopEnabled())
            {
                return edge;
            }

            return edge + padding;
        }

        static string NativeQuery()
        {
            object widget = nativeSearchField?.GetValue(null);
            if (widget == null)
            {
                return string.Empty;
            }

            if (nativeFilterField == null || nativeFilterField.DeclaringType != widget.GetType())
            {
                nativeFilterField = widget.GetType().GetField(
                    "filter",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                nativeFilterText = null;
            }

            object filter = nativeFilterField?.GetValue(widget);
            if (filter == null)
            {
                return string.Empty;
            }

            if (nativeFilterText == null || nativeFilterText.DeclaringType != filter.GetType())
            {
                nativeFilterText = filter.GetType().GetProperty(
                    "Text",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }

            return nativeFilterText?.GetValue(filter) as string ?? string.Empty;
        }

        static object CurrentWorkTab()
        {
            if (doWindowContents?.DeclaringType == null)
            {
                return null;
            }

            PropertyInfo instance = doWindowContents.DeclaringType.GetProperty(
                "Instance",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            return instance?.GetValue(null);
        }

        static void Notify(object instance)
        {
            if (instance == null || notifyColumnsChanged == null)
            {
                return;
            }

            notifyColumnsChanged.Invoke(instance, null);
        }

        static void ApplyMinWidth(Window window, float width)
        {
            if (window == null)
            {
                return;
            }

            if (minWidthCaptured)
            {
                width = Mathf.Max(width, capturedMinWidth);
            }

            Rect rect = window.windowRect;
            rect.width = width;
            window.windowRect = rect;
        }

        /// <summary>
        /// Keeps a work type when its own blocks match or any sub-work matches. An expanded work
        /// type that matches keeps every sub-work under it. Any other sub-work stays only on its
        /// own match. A sub-work before the first work type stays.
        ///
        /// Оставляет тип работы, если совпали его блоки или любая подработа. Развёрнутый тип,
        /// который совпал, оставляет каждую подработу под ним. Остальная подработа остаётся только
        /// при своём совпадении. Подработа до первого типа работы остаётся.
        /// </summary>
        static List<PawnColumnDef> Filter(List<PawnColumnDef> columns)
        {
            List<PawnColumnDef> filtered = new List<PawnColumnDef>(columns.Count);
            bool seenWork = false;
            bool keepParent = true;
            bool keepOpenGivers = false;
            for (int i = 0; i < columns.Count; i++)
            {
                PawnColumnDef column = columns[i];
                if (column == null)
                {
                    continue;
                }

                if (IsGiver(column))
                {
                    if (!seenWork || (keepParent && (keepOpenGivers || KeepGiver(column))))
                    {
                        filtered.Add(column);
                    }

                    continue;
                }

                if (IsWorkType(column))
                {
                    seenWork = true;
                    bool ownHit = column.workType != null && WorkHits.Contains(column.workType.defName);
                    keepParent = column.workType == null || ownHit || KeepWorkType(column.workType);
                    keepOpenGivers = ownHit && WorkTypeExpanded(column);
                    if (keepParent)
                    {
                        filtered.Add(column);
                    }

                    continue;
                }

                filtered.Add(column);
            }

            return filtered;
        }

        /// <summary>
        /// True when this work type's sub-work list is open. A missing Expanded flag treats the
        /// sub-works already in the column list as that open list.
        ///
        /// True, когда список подработ этого типа открыт. Если флага Expanded нет, подработы,
        /// которые уже лежат в списке столбцов, и есть этот открытый список.
        /// </summary>
        static bool WorkTypeExpanded(PawnColumnDef column)
        {
            if (workTypeWorkerType == null || column == null)
            {
                return true;
            }

            object worker;
            try
            {
                worker = column.Worker;
            }
            catch (Exception)
            {
                return true;
            }

            if (worker == null || !workTypeWorkerType.IsInstanceOfType(worker))
            {
                return true;
            }

            if (expandedProperty == null)
            {
                expandedProperty = workTypeWorkerType.GetProperty(
                    "Expanded",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }

            if (expandedProperty == null || expandedProperty.PropertyType != typeof(bool))
            {
                return true;
            }

            try
            {
                object value = expandedProperty.GetValue(worker);
                return value is bool open && open;
            }
            catch (Exception)
            {
                return true;
            }
        }

        static bool KeepWorkType(WorkTypeDef def)
        {
            if (suppressWork)
            {
                return false;
            }

            if (WorkHits.Contains(def.defName))
            {
                return true;
            }

            List<WorkGiverDef> givers = def.workGiversByPriority;
            if (givers == null)
            {
                return false;
            }

            for (int i = 0; i < givers.Count; i++)
            {
                WorkGiverDef giver = givers[i];
                if (giver != null && GiverHits.Contains(giver.defName))
                {
                    return true;
                }
            }

            return false;
        }

        static bool KeepGiver(PawnColumnDef column)
        {
            if (suppressWork)
            {
                return false;
            }

            WorkGiverDef giver = GiverOf(column);
            if (giver == null)
            {
                return true;
            }

            return GiverHits.Contains(giver.defName);
        }

        static void Prepare(string query, List<PawnColumnDef> columns, PawnTable table)
        {
            string language = LanguageDatabase.activeLanguage?.folderName ?? string.Empty;
            if (!string.Equals(language, blocksLanguage, StringComparison.Ordinal))
            {
                blocksLanguage = language;
                WorkBlocks.Clear();
                GiverBlocks.Clear();
                preparedQuery = null;
                CacheHints();
            }

            if (string.Equals(query, preparedQuery, StringComparison.Ordinal))
            {
                return;
            }

            preparedQuery = query;
            foldedQuery = KeyedSuppressMatcher.Normalize(query);
            WorkHits.Clear();
            GiverHits.Clear();
            suppressWork = foldedQuery.Length == 0;
            if (suppressWork)
            {
                return;
            }

            var typeColumns = new Dictionary<WorkTypeDef, PawnColumnDef>();
            var giverColumns = new Dictionary<WorkGiverDef, PawnColumnDef>();
            for (int i = 0; i < columns.Count; i++)
            {
                PawnColumnDef column = columns[i];
                if (column == null)
                {
                    continue;
                }

                if (IsWorkType(column) && column.workType != null && !typeColumns.ContainsKey(column.workType))
                {
                    typeColumns.Add(column.workType, column);
                }

                WorkGiverDef giver = GiverOf(column);
                if (giver != null && !giverColumns.ContainsKey(giver))
                {
                    giverColumns.Add(giver, column);
                }
            }

            List<WorkTypeDef> workTypes = DefDatabase<WorkTypeDef>.AllDefsListForReading;
            for (int i = 0; i < workTypes.Count; i++)
            {
                WorkTypeDef def = workTypes[i];
                if (def?.defName == null)
                {
                    continue;
                }

                typeColumns.TryGetValue(def, out PawnColumnDef column);
                if (Hits(BlocksForWorkType(def, column, table)))
                {
                    WorkHits.Add(def.defName);
                }

                List<WorkGiverDef> givers = def.workGiversByPriority;
                if (givers == null)
                {
                    continue;
                }

                for (int g = 0; g < givers.Count; g++)
                {
                    WorkGiverDef giver = givers[g];
                    if (giver?.defName == null)
                    {
                        continue;
                    }

                    giverColumns.TryGetValue(giver, out PawnColumnDef giverColumn);
                    if (Hits(BlocksForGiver(giver, giverColumn, table)))
                    {
                        GiverHits.Add(giver.defName);
                    }
                }
            }
        }

        /// <summary>
        /// One block is the visible title, the description, one hover line above the sort hint,
        /// or the same field in English or Russian. Lines are not joined.
        ///
        /// Один блок - это видимый заголовок, описание, одна строка текста при наведении выше
        /// подсказки сортировки, или то же поле на английском или русском. Строки не склеиваются.
        /// </summary>
        static string[] BlocksForWorkType(WorkTypeDef def, PawnColumnDef column, PawnTable table)
        {
            if (WorkBlocks.TryGetValue(def.defName, out string[] cached))
            {
                return cached;
            }

            var blocks = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            AddBlock(blocks, seen, def.labelShort);
            AddBlock(blocks, seen, def.label);
            AddBlock(blocks, seen, def.gerundLabel);
            AddBlock(blocks, seen, def.description);
            AddOtherLanguages(blocks, seen, def, typeof(WorkTypeDef), WorkTypeFields);
            AddTip(blocks, seen, workTypeHeader, column, table);
            string[] result = blocks.ToArray();
            WorkBlocks[def.defName] = result;
            return result;
        }

        static string[] BlocksForGiver(WorkGiverDef def, PawnColumnDef column, PawnTable table)
        {
            if (GiverBlocks.TryGetValue(def.defName, out string[] cached))
            {
                return cached;
            }

            var blocks = new List<string>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!def.label.NullOrEmpty())
            {
                AddBlock(blocks, seen, def.LabelCap);
            }

            AddBlock(blocks, seen, def.label);
            AddBlock(blocks, seen, def.gerund);
            AddBlock(blocks, seen, def.description);
            AddOtherLanguages(blocks, seen, def, typeof(WorkGiverDef), GiverFields);
            AddTip(blocks, seen, giverHeader, column, table);
            string[] result = blocks.ToArray();
            GiverBlocks[def.defName] = result;
            return result;
        }

        static void AddTip(List<string> blocks, HashSet<string> seen, MethodInfo method, PawnColumnDef column, PawnTable table)
        {
            if (method == null || column == null || table == null)
            {
                return;
            }

            PawnColumnWorker worker;
            try
            {
                worker = column.Worker;
            }
            catch (Exception e)
            {
                LogTip(e);
                return;
            }

            if (worker == null || !method.DeclaringType.IsInstanceOfType(worker))
            {
                return;
            }

            string tip;
            try
            {
                tip = method.Invoke(worker, new object[] { table }) as string;
            }
            catch (Exception e)
            {
                LogTip(e);
                return;
            }

            string body = BeforeHints(tip);
            if (body.Length == 0)
            {
                return;
            }

            string[] lines = body.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                AddBlock(blocks, seen, lines[i]);
            }
        }

        static string BeforeHints(string tip)
        {
            if (tip.NullOrEmpty())
            {
                return string.Empty;
            }

            int cut = tip.Length;
            for (int i = 0; i < hints.Length; i++)
            {
                int found = tip.IndexOf(hints[i], StringComparison.Ordinal);
                if (found >= 0 && found < cut)
                {
                    cut = found;
                }
            }

            return tip.Substring(0, cut);
        }

        static void AddOtherLanguages(List<string> blocks, HashSet<string> seen, Def def, Type defType, string[] fields)
        {
            if (def?.defName == null)
            {
                return;
            }

            LoadedLanguage active = LanguageDatabase.activeLanguage;
            if (LanguageDatabase.AllLoadedLanguages == null)
            {
                return;
            }

            foreach (LoadedLanguage language in LanguageDatabase.AllLoadedLanguages)
            {
                if (language == null || (!IsEnglish(language) && !IsRussian(language)))
                {
                    continue;
                }

                bool replaced = language == active;
                if (!replaced)
                {
                    EnsureLoaded(language);
                }

                for (int f = 0; f < fields.Length; f++)
                {
                    string path = def.defName + "." + fields[f];
                    string text = InjectionText(language, defType, path, replaced);
                    if (text.NullOrEmpty() && def.GetType() != defType)
                    {
                        text = InjectionText(language, def.GetType(), path, replaced);
                    }

                    AddBlock(blocks, seen, text);
                }
            }
        }

        static void EnsureLoaded(LoadedLanguage language)
        {
            if (language == null || !LanguagesLoaded.Add(language))
            {
                return;
            }

            try
            {
                language.LoadData();
            }
            catch (Exception e)
            {
                if (!languageFailed)
                {
                    languageFailed = true;
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch skipped a language list: " + e.GetType().Name);
                }
            }
        }

        static string InjectionText(LoadedLanguage language, Type defType, string path, bool replaced)
        {
            List<DefInjectionPackage> packages = language?.defInjections;
            if (packages == null || defType == null || path.NullOrEmpty())
            {
                return null;
            }

            for (int i = 0; i < packages.Count; i++)
            {
                DefInjectionPackage package = packages[i];
                if (package?.defType != defType || package.injections == null)
                {
                    continue;
                }

                if (!package.injections.TryGetValue(path, out DefInjectionPackage.DefInjection injection) || injection == null)
                {
                    continue;
                }

                return replaced ? injection.replacedString : injection.injection;
            }

            return null;
        }

        static void AddBlock(List<string> blocks, HashSet<string> seen, string text)
        {
            if (text.NullOrEmpty())
            {
                return;
            }

            string folded = KeyedSuppressMatcher.Normalize(text.Trim());
            if (folded.Length == 0 || !seen.Add(folded))
            {
                return;
            }

            blocks.Add(folded);
        }

        static bool Hits(string[] blocks)
        {
            if (blocks == null || foldedQuery.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < blocks.Length; i++)
            {
                if (blocks[i].IndexOf(foldedQuery, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        static void CacheHints()
        {
            var list = new List<string>(HintKeys.Length);
            for (int i = 0; i < HintKeys.Length; i++)
            {
                string key = HintKeys[i];
                string text = key.Translate();
                if (text.NullOrEmpty() || text == key || text.Length < 8)
                {
                    continue;
                }

                list.Add(text);
            }

            hints = list.ToArray();
        }

        static bool ListHasGiver(List<PawnColumnDef> columns)
        {
            for (int i = 0; i < columns.Count; i++)
            {
                if (IsGiver(columns[i]))
                {
                    return true;
                }
            }

            return false;
        }

        static bool IsGiver(PawnColumnDef column)
        {
            return column != null && giverDefType != null && giverDefType.IsInstanceOfType(column);
        }

        static bool IsWorkType(PawnColumnDef column)
        {
            return column?.workerClass != null
                && workTypeWorkerType != null
                && workTypeWorkerType.IsAssignableFrom(column.workerClass);
        }

        static WorkGiverDef GiverOf(PawnColumnDef column)
        {
            if (!IsGiver(column) || giverField == null)
            {
                return null;
            }

            return giverField.GetValue(column) as WorkGiverDef;
        }

        static void ReadLayout()
        {
            Type constants = AccessTools.TypeByName("WorkTab.Constants");
            if (constants == null || doWindowContents == null || constants.Assembly != doWindowContents.DeclaringType.Assembly)
            {
                return;
            }

            FieldInfo size = AccessTools.Field(constants, "PriorityLabelSize");
            if (size != null && size.FieldType == typeof(Vector2))
            {
                float width = ((Vector2)size.GetValue(null)).x;
                if (width > 0f)
                {
                    priorityLabelWidth = width;
                }
            }
        }

        static Type WorkTabType(string name)
        {
            Type type = AccessTools.TypeByName(name);
            if (type == null || !AssemblyIsWorkTab(type))
            {
                return null;
            }

            return type;
        }

        /// <summary>
        /// True when the current Work Tab package or the older continued package is active.
        ///
        /// True, когда активен текущий пакет Work Tab или прежний continued-пакет.
        /// </summary>
        static bool WorkTabLoaded()
        {
            return PackageActive(CurrentPackageId) || PackageActive(PackageId);
        }

        static bool PackageActive(string packageId)
        {
            if (ModsConfig.IsActive(packageId))
            {
                return true;
            }

            return LoadedModManager.RunningModsListForReading.Exists(
                mod => string.Equals(mod.PackageId, packageId, StringComparison.OrdinalIgnoreCase));
        }

        static bool AssemblyIsWorkTab(Type type)
        {
            string location = type?.Assembly?.Location;
            if (location.NullOrEmpty())
            {
                return false;
            }

            return AssemblyInMod(CurrentPackageId, location) || AssemblyInMod(PackageId, location);
        }

        static bool AssemblyInMod(string packageId, string location)
        {
            ModMetaData meta = ModLister.GetActiveModWithIdentifier(packageId);
            DirectoryInfo rootDir = meta?.RootDir;
            if (rootDir == null)
            {
                return false;
            }

            string root = Path.GetFullPath(rootDir.FullName)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string file = Path.GetFullPath(location);
            if (file.Length < root.Length || !file.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return file.Length == root.Length
                || file[root.Length] == Path.DirectorySeparatorChar
                || file[root.Length] == Path.AltDirectorySeparatorChar;
        }

        static MethodInfo DeclaredMethod(Type type, string name, Type[] parameters)
        {
            return type.GetMethod(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly,
                null,
                parameters,
                null);
        }

        static MethodInfo HeaderTip(Type type)
        {
            Type[] parameters = { typeof(PawnTable) };
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            MethodInfo declared = type.GetMethod("GetHeaderTip", flags | BindingFlags.DeclaredOnly, null, parameters, null);
            if (declared != null && declared.ReturnType == typeof(string))
            {
                return declared;
            }

            MethodInfo inherited = type.GetMethod("GetHeaderTip", flags, null, parameters, null);
            if (inherited != null && inherited.ReturnType == typeof(string))
            {
                return inherited;
            }

            return null;
        }

        static bool Calls(MethodInfo method, string typeFullName, string memberName)
        {
            return FirstReference(method, typeFullName, memberName, field: false) >= 0;
        }

        static bool StoresField(MethodInfo method, Type owner)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || owner == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (op != 0x7D && op != 0x7E)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    FieldInfo field = module.ResolveField(token);
                    if (field?.DeclaringType == null)
                    {
                        continue;
                    }

                    if (op == 0x7E || field.DeclaringType.IsAssignableFrom(owner))
                    {
                        return true;
                    }
                }
                catch (ArgumentException)
                {
                }
                catch (BadImageFormatException)
                {
                }
            }

            return false;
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
                        if (resolved != null && resolved.Name == memberName
                            && resolved.DeclaringType != null
                            && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return i;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved != null && resolved.Name == memberName
                            && resolved.DeclaringType != null
                            && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return i;
                        }
                    }
                }
                catch (ArgumentException)
                {
                }
                catch (BadImageFormatException)
                {
                }
            }

            return -1;
        }

        static bool IsEnglish(LoadedLanguage language)
        {
            return NameStartsWith(language, "English");
        }

        static bool IsRussian(LoadedLanguage language)
        {
            return NameStartsWith(language, "Russian");
        }

        static bool NameStartsWith(LoadedLanguage language, string prefix)
        {
            string folder = language.folderName;
            if (!folder.NullOrEmpty() && folder.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            string friendly = language.FriendlyNameEnglish;
            return !friendly.NullOrEmpty() && friendly.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        static void LogRuntime(Exception e)
        {
            if (runtimeFailed)
            {
                return;
            }

            runtimeFailed = true;
            Log.Error("[HSK kebab tweaks] Work Tab Search Patch failed, leaving the columns Work Tab built: " + e);
        }

        static void LogTip(Exception e)
        {
            if (tipFailed)
            {
                return;
            }

            tipFailed = true;
            Log.Warning("[HSK kebab tweaks] Work Tab Search Patch skipped one column hover text: " + e.GetType().Name);
        }

        /// <summary>
        /// Installs the clear gesture when Work Tab still has the name cell, the column cell,
        /// the column header, and the calls that store priority 0. The same install adds the
        /// hint line to the work header and the colonist name. The current name column has no
        /// GetTooltip, so the line is written back onto the tip DoCell already shows, and only
        /// on the Work table. A miss leaves search applied.
        ///
        /// Ставит жест обнуления, когда у Work Tab ещё есть клетка имени, клетка столбца,
        /// заголовок столбца и вызовы, которые пишут приоритет 0. Та же установка добавляет
        /// строку подсказки в заголовок работы и на имя колониста. У текущего столбца имени нет
        /// GetTooltip, поэтому строка пишется обратно в подсказку, которую DoCell уже показывает,
        /// и только на вкладке Работа. Промах оставляет поиск.
        /// </summary>
        static bool InstallClear(Harmony harmony)
        {
            MethodInfo label = null;
            MethodInfo workCell = null;
            MethodInfo giverCell = null;
            MethodInfo workHeader = null;
            MethodInfo giverHeader = null;
            MethodInfo labelTip = null;
            MethodInfo[] patched = null;
            try
            {
                if (!ResolveClear(out label, out workCell, out giverCell, out workHeader, out giverHeader))
                {
                    return false;
                }

                harmony.Patch(label, prefix: ClearPrefix(nameof(ColonistLabel_Prefix)));
                harmony.Patch(workCell, prefix: ClearPrefix(nameof(ColumnCell_Prefix)));
                harmony.Patch(giverCell, prefix: ClearPrefix(nameof(ColumnCell_Prefix)));
                harmony.Patch(workHeader, prefix: ClearPrefix(nameof(ColumnHeader_Prefix)));
                harmony.Patch(giverHeader, prefix: ClearPrefix(nameof(ColumnHeader_Prefix)));
                harmony.Patch(workTypeHeader, postfix: ClearPostfix(nameof(HeaderTip_Postfix)));
                harmony.Patch(WorkTabSearchFeatures.giverHeader, postfix: ClearPostfix(nameof(HeaderTip_Postfix)));
                labelTip = ColonistTip(label.DeclaringType);
                if (labelTip != null)
                {
                    harmony.Patch(labelTip, postfix: ClearPostfix(nameof(ColonistTip_Postfix)));
                }
                else if (label.DeclaringType == typeof(PawnColumnWorker_Label))
                {
                    harmony.Patch(label, postfix: ClearPostfix(nameof(ColonistLabel_TipPostfix)));
                }
                else
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add the clear line to the colonist tooltip.");
                }

                patched = new[]
                {
                    label, workCell, giverCell, workHeader, giverHeader,
                    workTypeHeader, WorkTabSearchFeatures.giverHeader, labelTip,
                };
                ClearHotkeyInstalled = true;
                InstallHeaderClick(harmony);
                return true;
            }
            catch (Exception e)
            {
                UnpatchHeaderClick(harmony);
                UnpatchClear(harmony, patched ?? new[]
                {
                    label, workCell, giverCell, workHeader, giverHeader,
                    workTypeHeader, WorkTabSearchFeatures.giverHeader, labelTip,
                });
                ClearHotkeyInstalled = false;
                clearSkip = e.GetType().Name;
                return false;
            }
        }

        static bool ResolveClear(
            out MethodInfo label,
            out MethodInfo workCell,
            out MethodInfo giverCell,
            out MethodInfo workHeader,
            out MethodInfo giverHeader)
        {
            label = null;
            workCell = null;
            giverCell = null;
            workHeader = null;
            giverHeader = null;
            clearSkip = null;

            Type extensions = WorkTabType("WorkTab.Pawn_Extensions");
            Type[] priorityParameters = { typeof(Pawn), typeof(WorkTypeDef), typeof(int), typeof(List<int>) };
            Type[] giverParameters = { typeof(Pawn), typeof(WorkGiverDef), typeof(int), typeof(List<int>) };
            setWorkPriority = StaticVoid(extensions, "SetPriority", priorityParameters);
            setGiverPriority = StaticVoid(extensions, "SetPriority", giverParameters);
            disableAll = StaticVoid(extensions, "DisableAll", new[] { typeof(Pawn) });
            if (setWorkPriority == null || setGiverPriority == null || disableAll == null)
            {
                clearSkip = "Pawn priority clear calls were not found in Work Tab";
                return false;
            }

            Type[] cellParameters = { typeof(Rect), typeof(Pawn), typeof(PawnTable) };
            label = LabelCell();
            workCell = WorkTabMethod(workTypeWorkerType, "DoCell", cellParameters);
            giverCell = WorkTabMethod(giverWorkerType, "DoCell", cellParameters);
            workHeader = HeaderInteractions(workTypeWorkerType);
            giverHeader = HeaderInteractions(giverWorkerType);
            if (label == null || workCell == null || giverCell == null || workHeader == null || giverHeader == null
                || !HasClearPawns(workTypeWorkerType) || !HasClearPawns(giverWorkerType))
            {
                clearSkip = "the colonist name or a work column click was not found in Work Tab";
                return false;
            }

            Type settings = WorkTabType("WorkTab.Settings");
            FieldInfo sounds = settings?.GetField("playSounds", BindingFlags.Static | BindingFlags.Public);
            playSoundsField = sounds != null && sounds.FieldType == typeof(bool) ? sounds : null;
            return true;
        }

        /// <summary>
        /// Ctrl+right-click on the name clears that colonist. The original name click jumps to
        /// the pawn, so this click does not run it.
        ///
        /// Ctrl+ПКМ по имени обнуляет этого колониста. Обычный щелчок по имени переходит к
        /// поселенцу, поэтому этот щелчок его не запускает.
        /// </summary>
        public static bool ColonistLabel_Prefix(Rect rect, Pawn pawn, PawnTable table)
        {
            if (!IsWorkTable(table))
            {
                return true;
            }

            if (!WantClear(rect) || !CanClear(pawn))
            {
                return true;
            }

            UseClick();
            try
            {
                disableAll.Invoke(null, new object[] { pawn });
                PlayOff();
            }
            catch (Exception e)
            {
                LogClear(e);
            }

            return false;
        }

        /// <summary>
        /// Ctrl+right-click on a priority box clears that column for every colonist it already
        /// changes. The box's own click does not also change the one pawn.
        ///
        /// Ctrl+ПКМ по клетке приоритета обнуляет этот столбец у каждого колониста, которого он
        /// уже меняет. Собственный щелчок клетки одного поселенца при этом не меняет.
        /// </summary>
        public static void ColumnCell_Prefix(object __instance, Rect rect, PawnTable table)
        {
            if (!WantClear(rect))
            {
                return;
            }

            ClearColumn(__instance, table);
        }

        /// <summary>
        /// Ctrl+right-click on a work column title clears that column the same way as its boxes.
        /// The hover is the label Work Tab tests, so a slanted title still counts.
        ///
        /// Ctrl+ПКМ по заголовку столбца работы обнуляет столбец так же, как его клетки.
        /// Наведение - метка, которую проверяет Work Tab, поэтому наклонный заголовок тоже считается.
        /// </summary>
        public static void ColumnHeader_Prefix(object __instance, Rect headerRect, PawnTable table)
        {
            if (!WantClearHeader(headerRect))
            {
                return;
            }

            ClearColumn(__instance, table);
        }

        /// <summary>
        /// Takes Ctrl+right-click and Alt+left-click from the header click Work Tab already accepted.
        /// Inclined, vertical, and stacked headers send that click here and then mark it used.
        /// A horizontal left click is already used by the vanilla header button before this runs.
        ///
        /// Забирает Ctrl+ПКМ и Alt+ЛКМ из щелчка заголовка, который Work Tab уже принял.
        /// Наклонные, вертикальные и столбиком заголовки отдают этот щелчок сюда и затем помечают
        /// его использованным. Горизонтальный левый щелчок ванильная кнопка заголовка гасит до этого.
        /// </summary>
        public static bool WorkHeaderClicked_Prefix(PawnColumnWorker __instance, PawnTable table)
        {
            ExpireHeaderGesture();
            if (headerGestureHandled || __instance == null || !IsWorkTable(table) || !IsPatchedWorkColumn(__instance))
            {
                return true;
            }

            Event current = Event.current;
            if (current == null || (current.type != EventType.MouseDown && current.type != EventType.Used))
            {
                return true;
            }

            if (ClearGesture())
            {
                headerGestureHandled = true;
                UseClick();
                ClearColumn(__instance, table);
                return false;
            }

            if (HideGesture())
            {
                headerGestureHandled = true;
                UseClick();
                try
                {
                    ToggleHidden(__instance);
                }
                catch (Exception e)
                {
                    LogChrome(e);
                }

                return false;
            }

            return true;
        }

        static void ClearColumn(object worker, PawnTable table)
        {
            PawnColumnWorker columnWorker = worker as PawnColumnWorker;
            PawnColumnDef column = columnWorker == null ? null : columnWorker.def;
            if (column == null)
            {
                return;
            }

            WorkGiverDef giver = null;
            WorkTypeDef workType = null;
            if (IsGiver(column))
            {
                giver = GiverOf(column);
                if (giver == null)
                {
                    return;
                }
            }
            else
            {
                workType = column.workType;
                if (workType == null)
                {
                    return;
                }
            }

            UseClick();
            try
            {
                List<Pawn> pawns = PawnsToClear(worker, table);
                if (pawns == null)
                {
                    return;
                }

                bool any = false;
                object[] args = new object[4];
                args[2] = 0;
                args[3] = null;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn pawn = pawns[i];
                    if (!CanClear(pawn))
                    {
                        continue;
                    }

                    args[0] = pawn;
                    if (giver != null)
                    {
                        args[1] = giver;
                        setGiverPriority.Invoke(null, args);
                    }
                    else
                    {
                        args[1] = workType;
                        setWorkPriority.Invoke(null, args);
                    }

                    any = true;
                }

                if (any)
                {
                    PlayOff();
                }
            }
            catch (Exception e)
            {
                LogClear(e);
            }
        }

        static bool WantClear(Rect rect)
        {
            return ClearGesture() && ClickIsDown() && Mouse.IsOver(rect);
        }

        /// <summary>
        /// Ctrl+right-click on the label Work Tab treats as the header. The column rectangle
        /// misses a slanted label, and a second pass of the same click does not clear again.
        ///
        /// Ctrl+ПКМ по метке, которую Work Tab считает заголовком. Прямоугольник столбца
        /// наклонную метку пропускает, а повтор того же щелчка столбец ещё раз не обнуляет.
        /// </summary>
        static bool WantClearHeader(Rect rect)
        {
            ExpireHeaderGesture();
            if (headerGestureHandled || !ClearGesture() || !ClickIsDown() || !HeaderHovered(rect))
            {
                return false;
            }

            headerGestureHandled = true;
            return true;
        }

        static bool ClearGesture()
        {
            return KebabTweaksSettings.IsWorkTabSearchClearHotkeyEnabled()
                && !ShiftHeld()
                && CtrlHeld()
                && Event.current != null
                && Event.current.button == 1;
        }

        static bool ClickIsDown()
        {
            Event current = Event.current;
            return current != null && current.type == EventType.MouseDown;
        }

        static void ExpireHeaderGesture()
        {
            Event current = Event.current;
            if (!headerGestureHandled || current == null)
            {
                return;
            }

            if (current.type == EventType.Layout || current.type == EventType.Repaint)
            {
                headerGestureHandled = false;
            }
        }

        /// <summary>
        /// The label hit test Work Tab uses for the current header mode. A missing test
        /// falls back to the rectangle the caller passed.
        ///
        /// Проверка попадания в метку, которой Work Tab пользуется в текущем режиме заголовка.
        /// Если проверки нет, остаётся прямоугольник, который передал вызывающий.
        /// </summary>
        static bool HeaderHovered(Rect rect)
        {
            if (headerHovered == null)
            {
                return Mouse.IsOver(rect);
            }

            try
            {
                object value = headerHovered.Invoke(null, new object[] { rect });
                if (value is bool hovered)
                {
                    return hovered;
                }
            }
            catch (Exception)
            {
                headerHovered = null;
            }

            return Mouse.IsOver(rect);
        }

        static bool IsPatchedWorkColumn(PawnColumnWorker worker)
        {
            return (workTypeWorkerType != null && workTypeWorkerType.IsInstanceOfType(worker))
                || (giverWorkerType != null && giverWorkerType.IsInstanceOfType(worker));
        }

        static void InstallHeaderClick(Harmony harmony)
        {
            if (headerClickPatched || harmony == null)
            {
                return;
            }

            workHeaderClicked = AccessTools.Method(
                typeof(PawnColumnWorker_WorkPriority),
                "HeaderClicked",
                new[] { typeof(Rect), typeof(PawnTable) });
            if (workHeaderClicked == null)
            {
                return;
            }

            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy;
            MethodInfo hovered = workTypeWorkerType?.GetMethod(
                "IsInteractableHeaderHovered",
                flags,
                null,
                new[] { typeof(Rect) },
                null);
            headerHovered = hovered != null && hovered.ReturnType == typeof(bool) ? hovered : null;
            harmony.Patch(
                workHeaderClicked,
                prefix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(WorkHeaderClicked_Prefix))
                {
                    priority = Priority.First
                });
            headerClickPatched = true;
        }

        static void UnpatchHeaderClick(Harmony harmony)
        {
            if (!headerClickPatched || harmony == null || workHeaderClicked == null)
            {
                headerClickPatched = false;
                return;
            }

            try
            {
                harmony.Unpatch(workHeaderClicked, HarmonyPatchType.Prefix, harmony.Id);
            }
            catch (Exception)
            {
                // A failed unpatch must not take down the search hooks already installed.
            }

            headerClickPatched = false;
        }

        static bool CanClear(Pawn pawn)
        {
            return pawn != null
                && !pawn.Dead
                && pawn.IsFreeColonist
                && !pawn.IsSlave
                && pawn.workSettings != null
                && pawn.workSettings.EverWork;
        }

        static bool CtrlHeld()
        {
            return Input.GetKey(KeyCode.LeftMeta)
                || Input.GetKey(KeyCode.LeftControl)
                || Input.GetKey(KeyCode.RightMeta)
                || Input.GetKey(KeyCode.RightControl);
        }

        static bool ShiftHeld()
        {
            return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        }

        static void UseClick()
        {
            Event current = Event.current;
            if (current != null)
            {
                current.Use();
            }
        }

        static List<Pawn> CapablePawnsOf(object worker)
        {
            PropertyInfo property = worker.GetType().GetProperty(
                "CapablePawns",
                BindingFlags.Instance | BindingFlags.Public);
            if (property == null || property.PropertyType != typeof(List<Pawn>))
            {
                return null;
            }

            return property.GetValue(worker) as List<Pawn>;
        }

        static bool HasCapablePawns(Type type)
        {
            PropertyInfo property = type?.GetProperty(
                "CapablePawns",
                BindingFlags.Instance | BindingFlags.Public);
            return property != null
                && property.PropertyType == typeof(List<Pawn>)
                && property.GetMethod != null;
        }

        /// <summary>
        /// The pawn list a column clear needs. Older Work Tab exposes CapablePawns. The current
        /// column keeps that list behind ShouldDrawCell and the table passed into the click.
        ///
        /// Список пешек, который нужен обнулению столбца. Старый Work Tab отдаёт CapablePawns.
        /// Текущий столбец держит этот список за ShouldDrawCell и таблицей, которую передаёт щелчок.
        /// </summary>
        static bool HasClearPawns(Type type)
        {
            return HasCapablePawns(type) || ShouldDrawCell(type) != null;
        }

        static List<Pawn> PawnsToClear(object worker, PawnTable table)
        {
            List<Pawn> capable = CapablePawnsOf(worker);
            if (capable != null)
            {
                return capable;
            }

            MethodInfo shouldDraw = worker == null ? null : ShouldDrawCell(worker.GetType());
            List<Pawn> reading = table == null ? null : table.PawnsListForReading;
            if (shouldDraw == null || reading == null)
            {
                return null;
            }

            List<Pawn> kept = new List<Pawn>();
            for (int i = 0; i < reading.Count; i++)
            {
                Pawn pawn = reading[i];
                if (shouldDraw.Invoke(worker, new object[] { pawn }) is bool draw && draw)
                {
                    kept.Add(pawn);
                }
            }

            return kept;
        }

        static MethodInfo ShouldDrawCell(Type type)
        {
            Type[] parameters = { typeof(Pawn) };
            while (type != null && type != typeof(object))
            {
                MethodInfo method = type.GetMethod(
                    "ShouldDrawCell",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly,
                    null,
                    parameters,
                    null);
                if (method != null && method.ReturnType == typeof(bool))
                {
                    return method;
                }

                type = type.BaseType;
            }

            return null;
        }

        /// <summary>
        /// The name cell Work Tab actually draws. The port handles that cell on the vanilla
        /// label column, and the old Work Tab label method only runs for a Shift click.
        ///
        /// Клетка имени, которую Work Tab реально рисует. Порт ведёт эту клетку на ванильном
        /// столбце имени, а старый метод подписи Work Tab выполняется только при щелчке с Shift.
        /// </summary>
        static MethodInfo LabelCell()
        {
            if (WorkTabType("WorkTab.PawnColumnWorker_Label_DoCell") != null)
            {
                MethodInfo vanilla = AccessTools.Method(
                    typeof(PawnColumnWorker_Label),
                    "DoCell",
                    new[] { typeof(Rect), typeof(Pawn), typeof(PawnTable) });
                if (vanilla != null)
                {
                    return vanilla;
                }
            }

            Type labelType = WorkTabType("WorkTab.PawnColumnWorker_WorkTabLabel");
            return WorkTabMethod(labelType, "DoCell", new[] { typeof(Rect), typeof(Pawn), typeof(PawnTable) });
        }

        /// <summary>
        /// HeaderInteractions(Rect, PawnTable) on an older Work Tab, or the same method plus the
        /// clicked flag on the current one.
        ///
        /// HeaderInteractions(Rect, PawnTable) у старого Work Tab, либо тот же метод с флагом
        /// щелчка у текущего.
        /// </summary>
        static MethodInfo HeaderInteractions(Type type)
        {
            MethodInfo two = WorkTabMethod(type, "HeaderInteractions", new[] { typeof(Rect), typeof(PawnTable) });
            if (two != null)
            {
                return two;
            }

            return WorkTabMethod(
                type,
                "HeaderInteractions",
                new[] { typeof(Rect), typeof(PawnTable), typeof(bool) });
        }

        static void PlayOff()
        {
            if (playSoundsField != null && playSoundsField.GetValue(null) is bool play && !play)
            {
                return;
            }

            SoundDefOf.Checkbox_TurnedOff.PlayOneShotOnCamera();
        }

        static void LogClear(Exception e)
        {
            if (clearSkip != null)
            {
                return;
            }

            clearSkip = e.GetType().Name;
            Log.Warning("[HSK kebab tweaks] Work Tab Search Patch skipped one priority clear: " + clearSkip);
        }

        /// <summary>
        /// Adds the clear hint on its own newline under the other hotkey lines of a work header.
        ///
        /// Добавляет подсказку обнуления отдельной строкой под остальными строками клавиш заголовка работы.
        /// </summary>
        public static void HeaderTip_Postfix(ref string __result)
        {
            if (ShowClearTip(__result))
            {
                AppendTipLine(ref __result, ClearTipLine());
            }

            AppendHideTip(ref __result);
        }

        /// <summary>
        /// Adds the clear hint on a colonist name, on one newline before the blank line that
        /// already separates the colonist info.
        ///
        /// Добавляет подсказку обнуления на имени колониста: один перенос до пустой строки,
        /// которая уже отделяет информацию о поселенце.
        /// </summary>
        public static void ColonistTip_Postfix(ref string __result)
        {
            if (!ShowClearTip(__result))
            {
                return;
            }

            string line = ClearTipLine();
            if (__result.IndexOf(line, StringComparison.Ordinal) >= 0)
            {
                return;
            }

            string insertion = "\n" + line;
            int split = __result.IndexOf("\n\n", StringComparison.Ordinal);
            __result = split >= 0 ? __result.Insert(split, insertion) : __result + insertion;
        }

        static bool ShowClearTip(string tip)
        {
            return !tip.NullOrEmpty() && KebabTweaksSettings.IsWorkTabSearchClearHotkeyEnabled();
        }

        static string ClearTipLine()
        {
            return "KebabTweaks.WorkTabSearch.ClearHotkey.TipLine".Translate();
        }

        /// <summary>
        /// Publishes the name tip DoCell already built, with the clear line added. That method
        /// declares no GetTooltip: it writes ClickToJumpTo, a blank line, and the pawn tip into
        /// TipRegion. The same unique id replaces that text. Other pawn tables are left alone.
        ///
        /// Публикует подсказку имени, которую DoCell уже собрал, с добавленной строкой обнуления.
        /// Своего GetTooltip у метода нет: он пишет ClickToJumpTo, пустую строку и подсказку
        /// поселенца в TipRegion. Тот же идентификатор заменяет этот текст. Остальные таблицы
        /// поселенцев не затрагиваются.
        /// </summary>
        public static void ColonistLabel_TipPostfix(PawnColumnWorker __instance, Rect rect, Pawn pawn, PawnTable table)
        {
            if (!IsWorkTable(table) || pawn == null || __instance == null || __instance.def == null)
            {
                return;
            }

            if (!KebabTweaksSettings.IsWorkTabSearchClearHotkeyEnabled())
            {
                return;
            }

            float height = __instance.def.groupable ? rect.height : __instance.GetMinCellHeight(pawn);
            Rect tipRect = new Rect(rect.x, rect.y, rect.width, Mathf.Min(rect.height, height));
            if (!Mouse.IsOver(tipRect))
            {
                return;
            }

            TipSignal tooltip = pawn.GetTooltip();
            string text = "ClickToJumpTo".Translate() + "\n\n" + tooltip.text;
            ColonistTip_Postfix(ref text);
            tooltip.text = text;
            TooltipHandler.TipRegion(tipRect, tooltip);
        }

        /// <summary>
        /// GetTooltip(Pawn) declared on the name column, instance or static. An inherited method is not used.
        ///
        /// GetTooltip(Pawn), объявленный на столбце имени, экземплярный или статический. Унаследованный метод не берётся.
        /// </summary>
        static MethodInfo ColonistTip(Type type)
        {
            if (type == null)
            {
                return null;
            }

            MethodInfo method = type.GetMethod(
                "GetTooltip",
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly,
                null,
                new[] { typeof(Pawn) },
                null);
            if (method == null || method.ReturnType != typeof(string))
            {
                return null;
            }

            return method;
        }

        static void UnpatchClear(Harmony harmony, MethodInfo[] methods)
        {
            if (harmony == null || methods == null)
            {
                return;
            }

            for (int i = 0; i < methods.Length; i++)
            {
                if (methods[i] == null)
                {
                    continue;
                }

                try
                {
                    harmony.Unpatch(methods[i], HarmonyPatchType.All, harmony.Id);
                }
                catch (Exception)
                {
                    // A failed unpatch must not take down the search hooks already installed.
                }
            }
        }

        static HarmonyMethod ClearPrefix(string name)
        {
            return new HarmonyMethod(typeof(WorkTabSearchFeatures), name)
            {
                priority = Priority.First
            };
        }

        static HarmonyMethod ClearPostfix(string name)
        {
            return new HarmonyMethod(typeof(WorkTabSearchFeatures), name)
            {
                priority = Priority.Last
            };
        }

        static MethodInfo StaticVoid(Type type, string name, Type[] parameters)
        {
            if (type == null)
            {
                return null;
            }

            MethodInfo method = type.GetMethod(
                name,
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                parameters,
                null);
            if (method == null || method.ReturnType != typeof(void))
            {
                return null;
            }

            return method;
        }

        static MethodInfo WorkTabMethod(Type type, string name, Type[] parameters)
        {
            if (type == null)
            {
                return null;
            }

            MethodInfo declared = DeclaredMethod(type, name, parameters);
            if (declared != null && declared.ReturnType == typeof(void))
            {
                return declared;
            }

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            MethodInfo inherited = type.GetMethod(name, flags, null, parameters, null);
            if (inherited == null || inherited.ReturnType != typeof(void) || inherited.DeclaringType == null
                || inherited.DeclaringType.Assembly != type.Assembly)
            {
                return null;
            }

            return inherited;
        }

        /// <summary>
        /// Installs Shift+scroll on a colonist and a work header, and plain scroll on the Work
        /// tab horizontal bar. A miss leaves search and the clear hotkey applied.
        ///
        /// Ставит Shift+прокрутку на колониста и заголовок работы и обычную прокрутку на
        /// горизонтальную полосу вкладки Работа. Промах оставляет поиск и обнуление.
        /// </summary>
        static bool InstallScroll(Harmony harmony)
        {
            MethodInfo label = null;
            MethodInfo workHeader = null;
            MethodInfo giverHeader = null;
            MethodInfo endScroll = null;
            MethodInfo pawnTable = null;
            try
            {
                if (!ResolveScroll(out label, out workHeader, out giverHeader, out endScroll, out pawnTable))
                {
                    return false;
                }

                harmony.Patch(label, prefix: ScrollPrefix(nameof(ShiftScroll_Prefix)), postfix: ScrollPostfix(nameof(ColonistScroll_Postfix)));
                harmony.Patch(workHeader, prefix: ScrollPrefix(nameof(ShiftScroll_Prefix)));
                harmony.Patch(giverHeader, prefix: ScrollPrefix(nameof(ShiftScroll_Prefix)));
                if (beginScroll != null)
                {
                    harmony.Patch(beginScroll, prefix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(BeginScroll_Prefix)));
                    harmony.Patch(endWidgetsScroll, postfix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(EndScroll_Postfix)));
                }

                scrollBarInserts = 0;
                harmony.Patch(endScroll, transpiler: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(EndScrollView_Transpiler)));
                if (scrollBarInserts < 1)
                {
                    scrollSkip = "the work table scroll bar hook was not found";
                    UnpatchScroll(harmony, label, workHeader, giverHeader, endScroll, null);
                    return false;
                }

                harmony.Patch(
                    pawnTable,
                    prefix: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(PawnTableScroll_Prefix))
                    {
                        priority = Priority.First
                    },
                    finalizer: new HarmonyMethod(typeof(WorkTabSearchFeatures), nameof(PawnTableScroll_Finalizer)));
                ScrollHotkeyInstalled = true;
                return true;
            }
            catch (Exception e)
            {
                UnpatchScroll(harmony, label, workHeader, giverHeader, endScroll, pawnTable);
                ScrollHotkeyInstalled = false;
                scrollSkip = e.GetType().Name;
                return false;
            }
        }

        static bool ResolveScroll(
            out MethodInfo label,
            out MethodInfo workHeader,
            out MethodInfo giverHeader,
            out MethodInfo endScroll,
            out MethodInfo pawnTable)
        {
            label = null;
            workHeader = null;
            giverHeader = null;
            endScroll = null;
            pawnTable = null;
            scrollSkip = null;
            scrollStates = null;
            scrollStateList = null;
            scrollViewDepth = null;
            scrollStateCount = null;
            scrollStatePeek = null;
            scrollStateItem = null;
            scrollStatePosition = null;
            scrollStateVisible = null;
            scrollStateMaxX = null;
            scrollStateMaxY = null;
            beginScroll = null;
            endWidgetsScroll = null;

            label = LabelCell();
            workHeader = HeaderInteractions(workTypeWorkerType);
            giverHeader = HeaderInteractions(giverWorkerType);
            endScroll = AccessTools.Method(typeof(GUI), nameof(GUI.EndScrollView), new[] { typeof(bool) });
            pawnTable = AccessTools.Method(typeof(PawnTable), "PawnTableOnGUI", new[] { typeof(Vector2) });
            if (label == null || workHeader == null || giverHeader == null || endScroll == null || pawnTable == null)
            {
                scrollSkip = "a work header, the colonist row, or the table scroll was not found";
                return false;
            }

            if (!ResolveScrollState())
            {
                scrollSkip = "the scroll view state was not found";
                return false;
            }

            Type settings = WorkTabType("WorkTab.Settings");
            FieldInfo disabled = settings?.GetField("disableScrollwheel", BindingFlags.Static | BindingFlags.Public);
            disableScrollwheel = disabled != null && disabled.FieldType == typeof(bool) ? disabled : null;
            return true;
        }

        /// <summary>
        /// Accepts either the Unity stack of scroll views or the list this game keeps on GUI.
        /// The list has no visible area, so the drawn bar is remembered from the scroll view
        /// that was opened with bars.
        ///
        /// Принимает либо стек прокруток Unity, либо список, который эта игра держит на GUI.
        /// У списка нет видимой области, поэтому нарисованная полоса запоминается по прокрутке,
        /// которую открыли с полосами.
        /// </summary>
        static bool ResolveScrollState()
        {
            const BindingFlags stateFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            scrollStates = AccessTools.Property(typeof(GUI), "scrollViewStates");
            Type stackType = scrollStates?.GetMethod?.ReturnType;
            scrollStateCount = stackType?.GetProperty("Count");
            scrollStatePeek = stackType?.GetMethod("Peek", Type.EmptyTypes);
            Type classicState = AccessTools.TypeByName("UnityEngine.ScrollViewState");
            scrollStatePosition = classicState?.GetField("position", stateFlags);
            scrollStateVisible = classicState?.GetField("visibleRect", stateFlags);
            if (scrollStates?.GetMethod != null && scrollStateCount?.GetMethod != null && scrollStatePeek != null
                && scrollStatePosition != null && scrollStatePosition.FieldType == typeof(Rect)
                && scrollStateVisible != null && scrollStateVisible.FieldType == typeof(Rect))
            {
                return true;
            }

            scrollStates = null;
            scrollStateCount = null;
            scrollStatePeek = null;
            scrollStatePosition = null;
            scrollStateVisible = null;
            scrollStateList = AccessTools.Field(typeof(GUI), "_scrollViewStates");
            scrollViewDepth = AccessTools.Field(typeof(GUI), "_scrollViewDepth");
            Type listType = scrollStateList?.FieldType;
            scrollStateCount = listType?.GetProperty("Count");
            scrollStateItem = listType?.GetMethod("get_Item", new[] { typeof(int) });
            Type stateType = typeof(GUI).GetNestedType("ScrollViewState", BindingFlags.Public | BindingFlags.NonPublic);
            scrollStatePosition = stateType?.GetField("position", stateFlags);
            scrollStateMaxX = stateType?.GetField("maxX", stateFlags);
            scrollStateMaxY = stateType?.GetField("maxY", stateFlags);
            beginScroll = AccessTools.Method(
                typeof(Widgets),
                nameof(Widgets.BeginScrollView),
                new[] { typeof(Rect), typeof(Vector2).MakeByRefType(), typeof(Rect), typeof(bool) });
            endWidgetsScroll = AccessTools.Method(typeof(Widgets), nameof(Widgets.EndScrollView), Type.EmptyTypes);
            return scrollStateList != null
                && scrollViewDepth != null
                && scrollViewDepth.FieldType == typeof(int)
                && scrollStateCount?.GetMethod != null
                && scrollStateItem != null
                && scrollStatePosition != null
                && scrollStatePosition.FieldType == typeof(Rect)
                && scrollStateMaxX != null
                && scrollStateMaxX.FieldType == typeof(float)
                && scrollStateMaxY != null
                && scrollStateMaxY.FieldType == typeof(float)
                && beginScroll != null
                && endWidgetsScroll != null;
        }

        /// <summary>
        /// Copies a Shift wheel from the horizontal axis onto the vertical axis before Work Tab
        /// reads it. Work Tab already accepts that vertical axis for Shift+click's scroll twin.
        ///
        /// Переносит колесо с Shift с горизонтальной оси на вертикальную до того, как Work Tab
        /// его прочитает. Эту вертикальную ось Work Tab уже принимает как прокрутку рядом с Shift+кликом.
        /// </summary>
        public static void ShiftScroll_Prefix(Rect __0, PawnTable table)
        {
            try
            {
                if (!IsWorkTable(table))
                {
                    return;
                }

                if (!ShiftWheelOver(__0))
                {
                    return;
                }

                Event current = Event.current;
                Vector2 delta = current.delta;
                if (delta.y != 0f || delta.x == 0f)
                {
                    return;
                }

                current.delta = new Vector2(0f, delta.x);
            }
            catch (Exception e)
            {
                LogScroll(e);
            }
        }

        /// <summary>
        /// Consumes the wheel on a colonist after the priority change. That row does not mark
        /// the wheel used, so the name list would move as well.
        ///
        /// Гасит колесо на колонисте после смены приоритета. Эта строка сама колесо не гасит,
        /// поэтому список имён сдвинулся бы вместе с ней.
        /// </summary>
        public static void ColonistScroll_Postfix(Rect rect, PawnTable table)
        {
            try
            {
                if (!IsWorkTable(table))
                {
                    return;
                }

                if (!ShiftWheelOver(rect))
                {
                    return;
                }

                Event current = Event.current;
                if (current != null && current.type == EventType.ScrollWheel)
                {
                    current.Use();
                }
            }
            catch (Exception e)
            {
                LogScroll(e);
            }
        }

        /// <summary>
        /// Counts a Work tab draw so the bar hook ignores every other scroll view.
        ///
        /// Считает отрисовку вкладки Работа, чтобы хук полосы не трогал остальные прокрутки.
        /// </summary>
        public static void PawnTableScroll_Prefix(PawnTableDef ___def, ref bool __state)
        {
            __state = false;
            try
            {
                if (!KebabTweaksSettings.IsWorkTabSearchScrollHotkeyEnabled() || ___def != PawnTableDefOf.Work)
                {
                    return;
                }

                workScrollDepth++;
                __state = true;
            }
            catch (Exception e)
            {
                LogScroll(e);
            }
        }

        /// <summary>
        /// Drops the Work tab draw count, including when that draw throws.
        ///
        /// Снимает счёт отрисовки вкладки Работа, в том числе если отрисовка бросила исключение.
        /// </summary>
        public static void PawnTableScroll_Finalizer(bool __state)
        {
            if (__state && workScrollDepth > 0)
            {
                workScrollDepth--;
                if (workScrollDepth == 0)
                {
                    scrollBarsShown.Clear();
                }
            }
        }

        /// <summary>
        /// Remembers whether this Work tab scroll view was opened with bars. The list of scroll
        /// states still records horizontal range when the bars are hidden, and the header and
        /// the name column hide theirs.
        ///
        /// Запоминает, открыта ли эта прокрутка вкладки Работа с полосами. Список состояний
        /// всё равно пишет горизонтальный запас, когда полосы скрыты, а заголовок и столбец
        /// имён свои скрывают.
        /// </summary>
        public static void BeginScroll_Prefix(bool showScrollbars)
        {
            if (workScrollDepth > 0)
            {
                scrollBarsShown.Push(showScrollbars);
            }
        }

        /// <summary>
        /// Drops the bar flag after that scroll view has already read the wheel.
        ///
        /// Снимает флаг полосы после того, как эта прокрутка уже прочитала колесо.
        /// </summary>
        public static void EndScroll_Postfix()
        {
            if (workScrollDepth > 0 && scrollBarsShown.Count > 0)
            {
                scrollBarsShown.Pop();
            }
        }

        /// <summary>
        /// Runs just after the scroll view clip closes, while its state is still the current
        /// one and the mouse is back in that view's coordinates. The clip close is GUIClip.Pop,
        /// or PopGroup when this game closes the clip that way. A plain wheel over the drawn
        /// horizontal bar is given to the horizontal axis. The vertical axis is cleared so the
        /// same wheel does not also move the rows.
        ///
        /// Выполняется сразу после закрытия обрезки прокрутки, пока её состояние ещё текущее и
        /// мышь снова в координатах этой области. Закрытие обрезки - это GUIClip.Pop, либо
        /// PopGroup, когда эта игра закрывает обрезку так. Обычное колесо над нарисованной
        /// горизонтальной полосой отдаётся горизонтальной оси. Вертикальная ось обнуляется,
        /// чтобы то же колесо не двигало строки.
        /// </summary>
        public static IEnumerable<CodeInstruction> EndScrollView_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo move = AccessTools.Method(typeof(WorkTabSearchFeatures), nameof(MoveWheelOnWorkBar));
            scrollBarInserts = 0;
            bool inserted = false;
            foreach (CodeInstruction instruction in instructions)
            {
                yield return instruction;
                if (inserted || move == null || !IsScrollClipClose(instruction))
                {
                    continue;
                }

                yield return new CodeInstruction(OpCodes.Call, move);
                inserted = true;
                scrollBarInserts++;
            }
        }

        /// <summary>
        /// Turns a plain wheel over the Work tab's horizontal bar into a sideways move.
        ///
        /// Превращает обычное колесо над горизонтальной полосой вкладки Работа в сдвиг вбок.
        /// </summary>
        public static void MoveWheelOnWorkBar()
        {
            try
            {
                if (workScrollDepth == 0 || !KebabTweaksSettings.IsWorkTabSearchScrollHotkeyEnabled())
                {
                    return;
                }

                Event current = Event.current;
                if (current == null || current.type != EventType.ScrollWheel)
                {
                    return;
                }

                Vector2 delta = current.delta;
                if (delta.y == 0f || delta.x != 0f || !MouseOnHorizontalBar(current.mousePosition))
                {
                    return;
                }

                current.delta = new Vector2(delta.y, 0f);
            }
            catch (Exception e)
            {
                LogScroll(e);
            }
        }

        static FieldInfo pawnTableDefField;

        /// <summary>
        /// True when this table is the Work tab. PawnTable.def is not public on this game.
        ///
        /// True, когда эта таблица - вкладка Работа. PawnTable.def на этой игре не публичный.
        /// </summary>
        static bool IsWorkTable(PawnTable table)
        {
            if (table == null)
            {
                return false;
            }

            if (pawnTableDefField == null)
            {
                pawnTableDefField = typeof(PawnTable).GetField(
                    "def",
                    BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            }

            return pawnTableDefField != null && pawnTableDefField.GetValue(table) == PawnTableDefOf.Work;
        }

        static bool ShiftWheelOver(Rect rect)
        {
            if (!KebabTweaksSettings.IsWorkTabSearchScrollHotkeyEnabled() || WheelPrioritiesDisabled())
            {
                return false;
            }

            if (!ShiftHeld() || !Mouse.IsOver(rect))
            {
                return false;
            }

            Event current = Event.current;
            return current != null && current.type == EventType.ScrollWheel;
        }

        static bool WheelPrioritiesDisabled()
        {
            if (disableScrollwheel == null)
            {
                return false;
            }

            object value = disableScrollwheel.GetValue(null);
            return value is bool disabled && disabled;
        }

        /// <summary>
        /// The drawn horizontal bar is the strip Unity reserved under the visible area, or, when
        /// this game does not keep that area, the bottom 16px of a view that was opened with
        /// bars and still has horizontal range. That 16px is the bar this game draws. A hidden
        /// bar, including the work header and the name column, stays out of this test.
        ///
        /// Нарисованная горизонтальная полоса - это полоска, которую Unity оставил под видимой
        /// областью, либо, когда эта игра не хранит эту область, нижние 16px прокрутки, которую
        /// открыли с полосами и у которой ещё есть горизонтальный запас. Эти 16px и есть полоса,
        /// которую рисует эта игра. Скрытая полоса, включая заголовок работы и столбец имён, в
        /// эту проверку не входит.
        /// </summary>
        static bool MouseOnHorizontalBar(Vector2 mouse)
        {
            object state = CurrentScrollState();
            if (state == null || !(scrollStatePosition.GetValue(state) is Rect position))
            {
                return false;
            }

            if (scrollStateVisible != null)
            {
                if (!(scrollStateVisible.GetValue(state) is Rect visible))
                {
                    return false;
                }

                float reserved = position.height - visible.height;
                if (reserved <= 1f)
                {
                    return false;
                }

                float barHeight = GUI.skin != null && GUI.skin.horizontalScrollbar != null
                    ? GUI.skin.horizontalScrollbar.fixedHeight
                    : 0f;
                if (barHeight <= 1f)
                {
                    barHeight = reserved;
                }

                float width = position.width;
                if (position.width - visible.width > 1f
                    && GUI.skin != null
                    && GUI.skin.verticalScrollbar != null
                    && GUI.skin.verticalScrollbar.fixedWidth > 1f)
                {
                    width -= GUI.skin.verticalScrollbar.fixedWidth;
                }

                if (width <= 1f)
                {
                    return false;
                }

                return new Rect(position.x, position.yMax - barHeight, width, barHeight).Contains(mouse);
            }

            if (scrollStateMaxX == null
                || !(scrollStateMaxX.GetValue(state) is float maxX)
                || maxX <= 1f
                || scrollBarsShown.Count == 0
                || !scrollBarsShown.Peek())
            {
                return false;
            }

            const float barPixels = 16f;
            if (position.width <= 1f || position.height <= barPixels)
            {
                return false;
            }

            return new Rect(position.x, position.yMax - barPixels, position.width, barPixels).Contains(mouse);
        }

        /// <summary>
        /// The scroll view that is closing. On the list this game keeps, that slot is depth
        /// minus one: the close has not decremented depth yet, and old slots stay in the list.
        ///
        /// Прокрутка, которая закрывается. В списке, который держит эта игра, это слот depth
        /// минус один: закрытие ещё не уменьшило depth, а старые слоты остаются в списке.
        /// </summary>
        static object CurrentScrollState()
        {
            if (scrollStatePeek != null)
            {
                object stack = scrollStates.GetValue(null, null);
                if (stack == null || !(scrollStateCount.GetValue(stack, null) is int count) || count == 0)
                {
                    return null;
                }

                return scrollStatePeek.Invoke(stack, null);
            }

            if (scrollStateList == null || scrollStateItem == null || scrollViewDepth == null)
            {
                return null;
            }

            object list = scrollStateList.GetValue(null);
            if (list == null || !(scrollStateCount.GetValue(list, null) is int listCount) || listCount == 0)
            {
                return null;
            }

            if (!(scrollViewDepth.GetValue(null) is int depth) || depth <= 0 || depth - 1 >= listCount)
            {
                return null;
            }

            return scrollStateItem.Invoke(list, new object[] { depth - 1 });
        }

        static bool IsScrollClipClose(CodeInstruction instruction)
        {
            MethodBase method = instruction.operand as MethodBase;
            if (method == null || method.DeclaringType == null)
            {
                return false;
            }

            if (method.DeclaringType.FullName == "UnityEngine.GUIClip"
                && (method.Name == "Pop" || method.Name == "Internal_Pop"))
            {
                return true;
            }

            return method.Name == "PopGroup" && method.DeclaringType.Name == "IGuiBackend";
        }

        static void LogScroll(Exception e)
        {
            if (scrollSkip != null)
            {
                return;
            }

            scrollSkip = e.GetType().Name;
            Log.Warning("[HSK kebab tweaks] Work Tab Search Patch skipped one scroll hotkey: " + scrollSkip);
        }

        static void UnpatchScroll(
            Harmony harmony,
            MethodInfo label,
            MethodInfo workHeader,
            MethodInfo giverHeader,
            MethodInfo endScroll,
            MethodInfo pawnTable)
        {
            UnpatchOne(harmony, label, nameof(ShiftScroll_Prefix));
            UnpatchOne(harmony, label, nameof(ColonistScroll_Postfix));
            UnpatchOne(harmony, workHeader, nameof(ShiftScroll_Prefix));
            UnpatchOne(harmony, giverHeader, nameof(ShiftScroll_Prefix));
            UnpatchOne(harmony, endScroll, nameof(EndScrollView_Transpiler));
            UnpatchOne(harmony, beginScroll, nameof(BeginScroll_Prefix));
            UnpatchOne(harmony, endWidgetsScroll, nameof(EndScroll_Postfix));
            UnpatchOne(harmony, pawnTable, nameof(PawnTableScroll_Prefix));
            UnpatchOne(harmony, pawnTable, nameof(PawnTableScroll_Finalizer));
        }

        static void UnpatchOne(Harmony harmony, MethodInfo original, string patchName)
        {
            if (harmony == null || original == null)
            {
                return;
            }

            MethodInfo patch = AccessTools.Method(typeof(WorkTabSearchFeatures), patchName);
            if (patch == null)
            {
                return;
            }

            try
            {
                harmony.Unpatch(original, patch);
            }
            catch (Exception)
            {
                // A failed unpatch must not take down the search hooks already installed.
            }
        }

        static HarmonyMethod ScrollPrefix(string name)
        {
            return new HarmonyMethod(typeof(WorkTabSearchFeatures), name)
            {
                priority = Priority.First
            };
        }

        static HarmonyMethod ScrollPostfix(string name)
        {
            return new HarmonyMethod(typeof(WorkTabSearchFeatures), name)
            {
                priority = Priority.Last
            };
        }
    }
}
