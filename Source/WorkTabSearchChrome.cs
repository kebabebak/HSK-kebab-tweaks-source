using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// One save file's Work tab pages. Page 0 is the page Work Tab already saves. Extra pages live here.
    ///
    /// Страницы вкладки Работа одного файла сейва. Нулевая страница - та, которую Work Tab уже
    /// пишет в сейв. Дополнительные страницы лежат здесь.
    /// </summary>
    public class WorkTabSaveRecord : IExposable
    {
        public string saveName;
        public int extraPages;
        public int currentPage;
        public bool forceApplyPage0;
        public WorkTabPageSnapshot page0 = new WorkTabPageSnapshot();
        public List<WorkTabPageSnapshot> extras = new List<WorkTabPageSnapshot>();

        public void ExposeData()
        {
            Scribe_Values.Look(ref saveName, "save");
            Scribe_Values.Look(ref extraPages, "pages", 0);
            Scribe_Values.Look(ref currentPage, "current", 0);
            Scribe_Values.Look(ref forceApplyPage0, "forcePage0", false);
            Scribe_Deep.Look(ref page0, "page0");
            Scribe_Collections.Look(ref extras, "extras", LookMode.Deep);
            if (Scribe.mode != LoadSaveMode.LoadingVars)
            {
                return;
            }

            if (page0 == null)
            {
                page0 = new WorkTabPageSnapshot();
            }

            if (extras == null)
            {
                extras = new List<WorkTabPageSnapshot>();
            }

            if (extraPages < 0)
            {
                extraPages = 0;
            }

            if (extraPages == 0 && extras.Count > 0)
            {
                extraPages = extras.Count;
            }

            if (extraPages > KebabTweaksSettings.MaxWorkTabExtraPages)
            {
                extraPages = KebabTweaksSettings.MaxWorkTabExtraPages;
            }

            if (currentPage < 0)
            {
                currentPage = 0;
            }

            if (currentPage > extraPages)
            {
                currentPage = extraPages;
            }
        }

        public WorkTabSaveRecord Copy()
        {
            WorkTabSaveRecord copy = new WorkTabSaveRecord();
            copy.saveName = saveName;
            copy.extraPages = extraPages;
            copy.currentPage = currentPage;
            copy.forceApplyPage0 = forceApplyPage0;
            copy.page0 = page0 == null ? new WorkTabPageSnapshot() : page0.Copy();
            copy.extras = new List<WorkTabPageSnapshot>();
            if (extras != null)
            {
                for (int i = 0; i < extras.Count; i++)
                {
                    copy.extras.Add(extras[i] == null ? new WorkTabPageSnapshot() : extras[i].Copy());
                }
            }

            return copy;
        }
    }

    /// <summary>
    /// Priorities, the three Work tab buttons, and hidden columns for one page.
    ///
    /// Приоритеты, три кнопки вкладки Работа и скрытые столбцы одной страницы.
    /// </summary>
    public class WorkTabPageSnapshot : IExposable
    {
        public bool hasChrome;
        public bool hasPriorities;
        public bool showPriorities;
        public bool showScheduler;
        public int visibleHour = -1;
        public bool showingHidden;
        public List<int> hours;
        public List<string> expanded = new List<string>();
        public List<string> hidden = new List<string>();
        public List<string> pawnIds = new List<string>();
        public List<string> pawnPriorities = new List<string>();
        public bool hasFavourites;
        public List<string> favouritePawnIds = new List<string>();
        public List<string> favouriteIds = new List<string>();

        public void ExposeData()
        {
            Scribe_Values.Look(ref hasChrome, "hasChrome", false);
            Scribe_Values.Look(ref hasPriorities, "hasPriorities", false);
            Scribe_Values.Look(ref showPriorities, "showPriorities", false);
            Scribe_Values.Look(ref showScheduler, "showScheduler", false);
            Scribe_Values.Look(ref visibleHour, "visibleHour", -1);
            Scribe_Values.Look(ref showingHidden, "showingHidden", false);
            Scribe_Collections.Look(ref hours, "hours", LookMode.Value);
            Scribe_Collections.Look(ref expanded, "expanded", LookMode.Value);
            Scribe_Collections.Look(ref hidden, "hidden", LookMode.Value);
            Scribe_Collections.Look(ref pawnIds, "pawns", LookMode.Value);
            Scribe_Collections.Look(ref pawnPriorities, "priorities", LookMode.Value);
            Scribe_Values.Look(ref hasFavourites, "hasFavourites", false);
            Scribe_Collections.Look(ref favouritePawnIds, "favouritePawns", LookMode.Value);
            Scribe_Collections.Look(ref favouriteIds, "favouriteIds", LookMode.Value);
            if (Scribe.mode != LoadSaveMode.LoadingVars)
            {
                return;
            }

            if (expanded == null)
            {
                expanded = new List<string>();
            }

            if (hidden == null)
            {
                hidden = new List<string>();
            }

            if (pawnIds == null)
            {
                pawnIds = new List<string>();
            }

            if (pawnPriorities == null)
            {
                pawnPriorities = new List<string>();
            }

            if (favouritePawnIds == null)
            {
                favouritePawnIds = new List<string>();
            }

            if (favouriteIds == null)
            {
                favouriteIds = new List<string>();
            }
        }

        public WorkTabPageSnapshot Copy()
        {
            WorkTabPageSnapshot copy = new WorkTabPageSnapshot();
            copy.hasChrome = hasChrome;
            copy.hasPriorities = hasPriorities;
            copy.showPriorities = showPriorities;
            copy.showScheduler = showScheduler;
            copy.visibleHour = visibleHour;
            copy.showingHidden = showingHidden;
            copy.hours = hours == null ? null : new List<int>(hours);
            copy.expanded = new List<string>(expanded);
            copy.hidden = new List<string>(hidden);
            copy.pawnIds = new List<string>(pawnIds);
            copy.pawnPriorities = new List<string>(pawnPriorities);
            copy.hasFavourites = hasFavourites;
            copy.favouritePawnIds = new List<string>(favouritePawnIds ?? new List<string>());
            copy.favouriteIds = new List<string>(favouriteIds ?? new List<string>());
            return copy;
        }
    }

    /// <summary>
    /// Per-save Work tab pages. A game save or a deleted save writes this object on its own,
    /// so the rest of the mod settings stay in their file.
    ///
    /// Страницы вкладки Работа по каждому сейву. Запись или удаление сейва пишет только этот
    /// объект, поэтому остальные настройки мода остаются в своём файле.
    /// </summary>
    public class WorkTabFeaturesSettings : ModSettings
    {
        public const string Handle = "WorkTabFeatures";

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref KebabTweaksSettings.WorkTabSaves, "WorkTabSaves", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                WorkTabSearchFeatures.SanitizeWorkTabSaves();
            }
        }
    }

    public static partial class WorkTabSearchFeatures
    {
        public static bool PageChromeInstalled;
        public static bool HideColumnInstalled;
        public static bool ExtraPagesInstalled;
        public static bool FavouritesIsolated;

        const float WorkTabButtonSize = 30f;
        const int IconSize = 256;
        const int IconSamples = 4;

        static readonly HashSet<string> hiddenKeys = new HashSet<string>();
        static bool showingHiddenLive;
        static bool chromeRuntimeLogged;
        static bool saveHooksReady;
        static string saveStoreFolder;
        static WorkTabFeaturesSettings saveStore;
        static bool restoringFavourites;
        static WorkTabSaveRecord session;
        static string loadedSaveName;
        static string loadingSaveName;
        static bool scenarioStartPending;
        static Game boundGame;
        static string savingName;
        static DateTime savingStamp;

        static PropertyInfo showPrioritiesProp;
        static PropertyInfo showSchedulerProp;
        static FieldInfo showSchedulerField;
        static FieldInfo expandedField;
        static FieldInfo selectedHoursField;
        static FieldInfo visibleHourField;
        static PropertyInfo workTabInstanceProp;
        static FieldInfo priorityMapField;
        static FieldInfo trackerPrioritiesField;
        static PropertyInfo workPriorityArray;
        static FieldInfo workgiverOnPriority;
        static ConstructorInfo pawnTrackerCtor;
        static MethodInfo invalidateCache;
        static FieldInfo vanillaPriorityField;
        static Texture2D resetIcon;
        static Texture2D eyeIcon;
        static Texture2D prevIcon;
        static Texture2D nextIcon;
        static MethodInfo hideWorkHeader;
        static MethodInfo hideGiverHeader;
        static MethodInfo priorityGet;
        static MethodInfo favouriteAssign;
        static MethodInfo saveGame;
        static MethodInfo loadFromFile;
        static MethodInfo gameLoad;
        static MethodInfo initNewGame;
        static MethodInfo deleteSaveFile;
        static MethodInfo menuGui;
        static FieldInfo favouriteListField;
        static FieldInfo assignmentField;
        static FieldInfo favouriteIdField;
        static PropertyInfo favouriteLabel;
        static PropertyInfo favouriteManagerGet;

        /// <summary>
        /// Installs the page buttons, column hiding, and extra pages when their calls still exist.
        /// A missing call leaves search, the clear hotkey, and the scroll hotkey in place.
        ///
        /// Ставит кнопки страницы, скрытие столбцов и дополнительные страницы, когда их вызовы
        /// ещё на месте. Пропавший вызов оставляет поиск, обнуление и прокрутку.
        /// </summary>
        static void InstallChrome(Harmony harmony)
        {
            PageChromeInstalled = false;
            HideColumnInstalled = false;
            ExtraPagesInstalled = false;
            saveHooksReady = false;
            try
            {
                string resetMiss = ResolveReset();
                if (resetMiss == null)
                {
                    PageChromeInstalled = true;
                }
                else
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add the page reset: "
                        + resetMiss + ".");
                }

                string hideMiss = ResolveHide();
                if (hideMiss == null)
                {
                    harmony.Patch(hideWorkHeader, prefix: new HarmonyMethod(
                        typeof(WorkTabSearchFeatures), nameof(HideHeader_Prefix)));
                    harmony.Patch(hideGiverHeader, prefix: new HarmonyMethod(
                        typeof(WorkTabSearchFeatures), nameof(HideHeader_Prefix)));
                    InstallHeaderClick(harmony);
                    HideColumnInstalled = true;
                }
                else
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add hiding columns: "
                        + hideMiss + ".");
                }

                string pageMiss = ResolvePages();
                if (pageMiss == null)
                {
                    ExtraPagesInstalled = true;
                    string favouriteMiss = ResolveFavourites();
                    if (favouriteMiss == null)
                    {
                        harmony.Patch(priorityGet, postfix: new HarmonyMethod(
                            typeof(WorkTabSearchFeatures), nameof(PriorityGet_Postfix)));
                        harmony.Patch(favouriteAssign, prefix: new HarmonyMethod(
                            typeof(WorkTabSearchFeatures), nameof(FavouriteAssign_Prefix)));
                        FavouritesIsolated = true;
                    }
                    else
                    {
                        Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not keep favourites on the open page: "
                            + favouriteMiss + ".");
                    }
                }
                else
                {
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add extra pages: "
                        + pageMiss + ".");
                }

                if (!PageChromeInstalled && !HideColumnInstalled && !ExtraPagesInstalled)
                {
                    return;
                }

                string hookMiss = InstallSaveHooks(harmony);
                if (hookMiss != null)
                {
                    HideColumnInstalled = false;
                    ExtraPagesInstalled = false;
                    FavouritesIsolated = false;
                    UnpatchHide(harmony);
                    UnpatchFavourites(harmony);
                    Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not keep page data: "
                        + hookMiss + ".");
                }
                else if (InGame())
                {
                    BindCurrentSave();
                }
            }
            catch (Exception e)
            {
                PageChromeInstalled = false;
                HideColumnInstalled = false;
                ExtraPagesInstalled = false;
                FavouritesIsolated = false;
                UnpatchHide(harmony);
                UnpatchFavourites(harmony);
                UnpatchSaveHooks(harmony);
                Log.Warning("[HSK kebab tweaks] Work Tab Search Patch did not add page buttons: "
                    + e.GetType().Name + ".");
            }
        }

        static string ResolveReset()
        {
            Type manager = WorkTabType("WorkTab.PriorityManager");
            showPrioritiesProp = manager?.GetProperty("ShowPriorities", BindingFlags.Public | BindingFlags.Static);
            showSchedulerProp = manager?.GetProperty("ShowScheduler", BindingFlags.Public | BindingFlags.Static);
            showSchedulerField = manager?.GetField("_showScheduler", BindingFlags.NonPublic | BindingFlags.Static);
            if (showPrioritiesProp?.GetMethod == null || showPrioritiesProp.SetMethod == null
                || showPrioritiesProp.PropertyType != typeof(bool))
            {
                return "Work Tab priority mode was not found";
            }

            if ((showSchedulerProp?.GetMethod == null || showSchedulerProp.PropertyType != typeof(bool))
                && (showSchedulerField == null || showSchedulerField.FieldType != typeof(bool)))
            {
                return "Work Tab schedule mode was not found";
            }

            expandedField = workTypeWorkerType?.GetField("_expanded", BindingFlags.NonPublic | BindingFlags.Instance);
            if (expandedField == null || expandedField.FieldType != typeof(bool))
            {
                return "Work Tab expand state was not found";
            }

            Type window = WorkTabType(WindowTypeName);
            workTabInstanceProp = window?.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            selectedHoursField = window?.GetField("_selectedHours", BindingFlags.NonPublic | BindingFlags.Static);
            visibleHourField = window?.GetField("_visibleHour", BindingFlags.NonPublic | BindingFlags.Static);
            if (selectedHoursField != null && selectedHoursField.FieldType != typeof(List<int>))
            {
                selectedHoursField = null;
            }

            if (visibleHourField != null && visibleHourField.FieldType != typeof(int))
            {
                visibleHourField = null;
            }

            return null;
        }

        static string ResolveHide()
        {
            hideWorkHeader = HeaderInteractions(workTypeWorkerType);
            hideGiverHeader = HeaderInteractions(giverWorkerType);
            if (hideWorkHeader == null || hideGiverHeader == null)
            {
                return "a work header click was not found in Work Tab";
            }

            return null;
        }

        static string ResolvePages()
        {
            Type manager = WorkTabType("WorkTab.PriorityManager");
            priorityMapField = manager?.GetField("priorities", BindingFlags.NonPublic | BindingFlags.Static);
            Type tracker = WorkTabType("WorkTab.PriorityTracker");
            trackerPrioritiesField = tracker?.GetField("priorities", BindingFlags.NonPublic | BindingFlags.Instance);
            Type workPriority = WorkTabType("WorkTab.WorkPriority");
            workPriorityArray = workPriority?.GetProperty("Priorities", BindingFlags.Public | BindingFlags.Instance);
            workgiverOnPriority = workPriority?.GetField(
                "workgiver",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Type pawnTracker = WorkTabType("WorkTab.PawnPriorityTracker");
            pawnTrackerCtor = pawnTracker?.GetConstructor(new[] { typeof(Pawn) });
            invalidateCache = tracker?.GetMethod(
                "InvalidateCache",
                BindingFlags.Public | BindingFlags.Instance,
                null,
                new[] { typeof(WorkGiverDef), typeof(bool) },
                null);
            vanillaPriorityField = typeof(Pawn_WorkSettings).GetField(
                "priorities",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (priorityMapField == null || trackerPrioritiesField == null || workPriorityArray?.GetMethod == null
                || workgiverOnPriority == null || pawnTrackerCtor == null || invalidateCache == null)
            {
                return "Work Tab pawn priorities were not found";
            }

            if (!typeof(WorkGiverDef).IsAssignableFrom(workgiverOnPriority.FieldType))
            {
                return "Work Tab pawn priorities were not found";
            }

            return null;
        }

        static string ResolveFavourites()
        {
            Type manager = WorkTabType("WorkTab.FavouriteManager");
            Type favourite = WorkTabType("WorkTab.Favourite");
            Type tracker = WorkTabType("WorkTab.PriorityTracker");
            Type priorities = WorkTabType("WorkTab.PriorityManager");
            favouriteAssign = manager?.GetProperty("Item")?.GetSetMethod();
            priorityGet = priorities?.GetProperty("Item")?.GetGetMethod();
            favouriteListField = manager?.GetField("Favourites", BindingFlags.Public | BindingFlags.Static);
            assignmentField = manager?.GetField("_favourites", BindingFlags.NonPublic | BindingFlags.Static);
            favouriteIdField = tracker?.GetField("_loadId", BindingFlags.NonPublic | BindingFlags.Instance);
            favouriteLabel = favourite?.GetProperty("Label", BindingFlags.Public | BindingFlags.Instance);
            favouriteManagerGet = manager?.GetProperty("Get", BindingFlags.Public | BindingFlags.Static);
            if (favouriteAssign == null || priorityGet == null || favouriteListField == null
                || assignmentField == null || favouriteManagerGet?.GetMethod == null)
            {
                return "Work Tab favourites were not found";
            }

            if (favouriteAssign.GetParameters().Length != 2
                || favouriteAssign.GetParameters()[0].ParameterType != typeof(Pawn))
            {
                return "Work Tab favourites were not found";
            }

            if (priorityGet.GetParameters().Length != 1
                || priorityGet.GetParameters()[0].ParameterType != typeof(Pawn))
            {
                return "Work Tab favourites were not found";
            }

            return null;
        }

        static string InstallSaveHooks(Harmony harmony)
        {
            MethodInfo finalize = AccessTools.Method(typeof(Game), "FinalizeInit");
            saveGame = null;
            MethodInfo[] methods = typeof(GameDataSaveLoader).GetMethods(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
            for (int i = 0; i < methods.Length; i++)
            {
                ParameterInfo[] parameters = methods[i].GetParameters();
                if (methods[i].Name == "SaveGame" && parameters.Length == 1
                    && parameters[0].ParameterType == typeof(string))
                {
                    saveGame = methods[i];
                    break;
                }
            }

            loadFromFile = AccessTools.Method(typeof(SavedGameLoaderNow), "LoadGameFromSaveFileNow");
            gameLoad = AccessTools.Method(typeof(Game), "LoadGame");
            initNewGame = AccessTools.Method(typeof(Game), "InitNewGame");
            deleteSaveFile = typeof(FileInfo).GetMethod("Delete", Type.EmptyTypes);
            menuGui = AccessTools.Method(typeof(UIRoot_Entry), "UIRootOnGUI");
            if (finalize == null || saveGame == null || loadFromFile == null || gameLoad == null
                || initNewGame == null || deleteSaveFile == null)
            {
                return "loading or saving a game was not found";
            }

            harmony.Patch(finalize, postfix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(GameFinalize_Postfix)));
            harmony.Patch(loadFromFile, prefix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(LoadFromFile_Prefix)));
            harmony.Patch(gameLoad, prefix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(GameLoad_Prefix)));
            harmony.Patch(initNewGame, prefix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(InitNewGame_Prefix)));
            harmony.Patch(saveGame, prefix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(SaveGame_Prefix)));
            harmony.Patch(saveGame, postfix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(SaveGame_Postfix)));
            harmony.Patch(deleteSaveFile, postfix: new HarmonyMethod(
                typeof(WorkTabSearchFeatures), nameof(SaveFileDelete_Postfix)));
            if (menuGui != null)
            {
                harmony.Patch(menuGui, postfix: new HarmonyMethod(
                    typeof(WorkTabSearchFeatures), nameof(MenuGui_Postfix)));
            }

            saveHooksReady = true;
            return null;
        }

        static void UnpatchHide(Harmony harmony)
        {
            UnpatchOne(harmony, hideWorkHeader, nameof(HideHeader_Prefix));
            UnpatchOne(harmony, hideGiverHeader, nameof(HideHeader_Prefix));
        }

        static void UnpatchFavourites(Harmony harmony)
        {
            UnpatchOne(harmony, priorityGet, nameof(PriorityGet_Postfix));
            UnpatchOne(harmony, favouriteAssign, nameof(FavouriteAssign_Prefix));
        }

        static void UnpatchSaveHooks(Harmony harmony)
        {
            UnpatchOne(harmony, loadFromFile, nameof(LoadFromFile_Prefix));
            UnpatchOne(harmony, gameLoad, nameof(GameLoad_Prefix));
            UnpatchOne(harmony, initNewGame, nameof(InitNewGame_Prefix));
            UnpatchOne(harmony, saveGame, nameof(SaveGame_Prefix));
            UnpatchOne(harmony, saveGame, nameof(SaveGame_Postfix));
            UnpatchOne(harmony, deleteSaveFile, nameof(SaveFileDelete_Postfix));
            UnpatchOne(harmony, menuGui, nameof(MenuGui_Postfix));
            MethodInfo finalize = AccessTools.Method(typeof(Game), "FinalizeInit");
            UnpatchOne(harmony, finalize, nameof(GameFinalize_Postfix));
        }

        /// <summary>
        /// Alt+left-click on a work header hides or restores that column and does not also sort
        /// or assign the column. Shift or Ctrl keeps Work Tab's own click. The hover is the
        /// label Work Tab tests, so a slanted title still counts.
        ///
        /// Alt+ЛКМ по заголовку работы скрывает или возвращает столбец и заодно не сортирует
        /// и не назначает столбец. Shift или Ctrl оставляют собственный щелчок Work Tab.
        /// Наведение - метка, которую проверяет Work Tab, поэтому наклонный заголовок тоже считается.
        /// </summary>
        public static void HideHeader_Prefix(object __instance, Rect headerRect)
        {
            if (!WantHideHeader(headerRect))
            {
                return;
            }

            UseClick();
            try
            {
                ToggleHidden(__instance as PawnColumnWorker);
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        /// <summary>
        /// Opens the page that was current in this file. The page count was already put in place
        /// before Work Tab read the colony.
        ///
        /// Открывает страницу, которая была текущей в этом файле. Число страниц уже стоит на месте
        /// до того, как Work Tab прочитал колонию.
        /// </summary>
        public static void GameFinalize_Postfix()
        {
            try
            {
                BindCurrentSave();
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        /// <summary>
        /// Remembers the file this load will open and puts that file's page count in place before
        /// the colony, including Work Tab, is read. A file load is not a scenario start.
        ///
        /// Запоминает файл, который откроет эта загрузка, и ставит число страниц этого файла до
        /// чтения колонии, включая Work Tab. Загрузка файла - не старт сценария.
        /// </summary>
        public static void LoadFromFile_Prefix(string fileName)
        {
            scenarioStartPending = false;
            loadingSaveName = fileName;
            PublishSavedPageCount(fileName);
        }

        /// <summary>
        /// Puts the page count in place again at the start of the game read. The main menu draws
        /// 0 while the file is still opening, and that 0 must not be the count the colony loads with.
        /// A game load is not a scenario start.
        ///
        /// Ещё раз ставит число страниц в начале чтения игры. Главное меню рисует 0, пока файл ещё
        /// открывается, и этот 0 не должен быть числом, с которым загружается колония.
        /// Загрузка игры - не старт сценария.
        /// </summary>
        public static void GameLoad_Prefix()
        {
            scenarioStartPending = false;
            if (loadingSaveName.NullOrEmpty())
            {
                loadingSaveName = Current.Game?.InitData?.gameToLoad;
            }

            PublishSavedPageCount(loadingSaveName);
        }

        /// <summary>
        /// Marks a new scenario, including a dev quickstart. The live page count is filled from
        /// the start-page setting when that session opens. A failed load's file name is cleared.
        ///
        /// Отмечает новый сценарий, включая быстрый старт разработчика. Живое число страниц
        /// заполняется из настройки стартовых страниц, когда открывается эта сессия. Имя файла
        /// неудавшейся загрузки стирается.
        /// </summary>
        public static void InitNewGame_Prefix()
        {
            loadingSaveName = null;
            scenarioStartPending = true;
        }

        /// <summary>
        /// Remembers which file is about to be written so a replace of that same file is not a delete.
        ///
        /// Запоминает файл, который сейчас пишется, чтобы замена этого же файла не считалась удалением.
        /// </summary>
        public static void SaveGame_Prefix(string fileName)
        {
            savingName = fileName;
            savingStamp = DateTime.MinValue;
            try
            {
                string path = GenFilePaths.FilePathForSavedGame(fileName);
                if (File.Exists(path))
                {
                    savingStamp = File.GetLastWriteTimeUtc(path);
                }
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        /// <summary>
        /// Stores every page of the open colony under the file that was just written.
        ///
        /// Записывает все страницы открытой колонии в файл, который только что был сохранён.
        /// </summary>
        public static void SaveGame_Postfix(string fileName)
        {
            try
            {
                string path = GenFilePaths.FilePathForSavedGame(fileName);
                if (!File.Exists(path) || File.GetLastWriteTimeUtc(path) <= savingStamp)
                {
                    return;
                }

                StoreSession(fileName);
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
            finally
            {
                savingName = null;
            }
        }

        /// <summary>
        /// Drops the stored pages of a save the player deleted with the in-game delete button.
        ///
        /// Стирает сохранённые страницы сейва, который игрок удалил кнопкой в игре.
        /// </summary>
        public static void SaveFileDelete_Postfix(FileInfo __instance)
        {
            try
            {
                if (__instance == null || __instance.Name == null
                    || !__instance.Name.EndsWith(".rws", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                string saveName = Path.GetFileNameWithoutExtension(__instance.Name);
                if (saveName.NullOrEmpty()
                    || (savingName != null && string.Equals(savingName, saveName, StringComparison.OrdinalIgnoreCase)))
                {
                    return;
                }

                string expected = GenFilePaths.FilePathForSavedGame(saveName);
                if (!string.Equals(expected, __instance.FullName, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                if (RemoveSave(saveName))
                {
                    SaveSettings();
                }
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        /// <summary>
        /// Shows 0 pages while the main menu is up. A colony load replaces that with the save's own number.
        ///
        /// В главном меню показывает 0 страниц. Загрузка колонии подставляет число этого сейва.
        /// </summary>
        public static void MenuGui_Postfix()
        {
            if (Current.ProgramState == ProgramState.Playing)
            {
                return;
            }

            KebabTweaksSettings.WorkTabExtraPages = 0;
            KebabTweaksSettings.WorkTabExtraPages_Buffer = null;
        }

        public static bool IsColonyLoaded()
        {
            return InGame();
        }

        static float ButtonGap(Window window)
        {
            PropertyInfo margin = AccessTools.Property(typeof(Window), "Margin");
            if (margin != null && margin.GetValue(window) is float gap && gap > 0f)
            {
                return gap;
            }

            return 18f;
        }

        static void DrawWorkTabChrome(Rect canvas, Window window)
        {
            if (window == null)
            {
                return;
            }

            try
            {
                EnsureIcons();
                float margin = ButtonGap(window);
                float cursor = canvas.xMax - WorkTabButtonSize - 2f * (WorkTabButtonSize + margin);
            if (PageChromeInstalled && resetIcon != null)
            {
                cursor -= WorkTabButtonSize + margin;
                DrawIconButton(
                    new Rect(cursor, canvas.yMin, WorkTabButtonSize, WorkTabButtonSize),
                    resetIcon,
                    "KebabTweaks.WorkTabSearch.ResetPage".Translate(),
                    AskResetPage);
            }

            int pages = CurrentExtraPages();
            if (ExtraPagesInstalled && pages > 0 && prevIcon != null && nextIcon != null)
            {
                int current = CurrentPageIndex();
                cursor -= WorkTabButtonSize + margin;
                DrawIconButton(
                    new Rect(cursor, canvas.yMin, WorkTabButtonSize, WorkTabButtonSize),
                    nextIcon,
                    "KebabTweaks.WorkTabSearch.NextPage".Translate(current, pages),
                    () => FlipPage(1),
                    current < pages);
                cursor -= WorkTabButtonSize + margin;
                DrawIconButton(
                    new Rect(cursor, canvas.yMin, WorkTabButtonSize, WorkTabButtonSize),
                    prevIcon,
                    "KebabTweaks.WorkTabSearch.PrevPage".Translate(current, pages),
                    () => FlipPage(-1),
                    current > 0);
            }

            if (HideColumnInstalled && hiddenKeys.Count > 0 && eyeIcon != null
                && KebabTweaksSettings.IsWorkTabSearchHideColumnEnabled())
            {
                cursor -= WorkTabButtonSize + margin;
                DrawIconButton(
                    new Rect(cursor, canvas.yMin, WorkTabButtonSize, WorkTabButtonSize),
                    eyeIcon,
                    "KebabTweaks.WorkTabSearch.ShowHidden".Translate(),
                    ToggleHiddenView);
            }
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        static void DrawIconButton(Rect rect, Texture2D icon, string tip, Action action, bool enabled = true)
        {
            if (!tip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(rect, tip);
            }

            Color previous = GUI.color;
            if (!enabled)
            {
                GUI.color = new Color(1f, 1f, 1f, 0.35f);
            }

            bool clicked = Widgets.ButtonImage(rect, icon, GUI.color, GenUI.MouseoverColor);
            GUI.color = previous;
            if (clicked && enabled && action != null)
            {
                action();
            }
        }

        static void AskResetPage()
        {
            Find.WindowStack.Add(new Dialog_MessageBox(
                "KebabTweaks.WorkTabSearch.ResetPage.Confirm".Translate(),
                "Confirm".Translate(),
                ResetCurrentPage,
                "Cancel".Translate(),
                null,
                "KebabTweaks.WorkTabSearch.ResetPage".Translate(),
                buttonADestructive: true));
        }

        /// <summary>
        /// Resets the three Work tab buttons and the hidden columns of the open page.
        /// Priorities on that page stay.
        ///
        /// Сбрасывает три кнопки вкладки Работа и скрытые столбцы открытой страницы.
        /// Приоритеты на этой странице остаются.
        /// </summary>
        static void ResetCurrentPage()
        {
            try
            {
                if (showPrioritiesProp != null && showPrioritiesProp.GetValue(null) is bool shown && shown)
                {
                    showPrioritiesProp.SetValue(null, false);
                }
                else if (showPrioritiesProp != null)
                {
                    showPrioritiesProp.SetValue(null, false);
                }

                WriteScheduler(false);
                WriteHours(WholeDay(), -1);

                SetAllExpanded(false);
                hiddenKeys.Clear();
                showingHiddenLive = false;
                StoreLiveChrome();
                Notify(WorkTabInstance());
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        static void ToggleHiddenView()
        {
            if (hiddenKeys.Count == 0)
            {
                showingHiddenLive = false;
                return;
            }

            showingHiddenLive = !showingHiddenLive;
            StoreLiveChrome();
            Notify(WorkTabInstance());
        }

        static void ToggleHidden(PawnColumnWorker worker)
        {
            PawnColumnDef column = worker == null ? null : worker.def;
            if (column == null)
            {
                return;
            }

            if (IsWorkType(column) && column.workType != null)
            {
                bool hide = !hiddenKeys.Contains(WorkKey(column.workType));
                SetHidden(WorkKey(column.workType), hide);
                List<WorkGiverDef> givers = column.workType.workGiversByPriority;
                if (givers != null)
                {
                    for (int i = 0; i < givers.Count; i++)
                    {
                        if (givers[i] != null)
                        {
                            SetHidden(GiverKey(givers[i]), hide);
                        }
                    }
                }
            }
            else
            {
                WorkGiverDef giver = GiverOf(column);
                if (giver == null)
                {
                    return;
                }

                SetHidden(GiverKey(giver), !hiddenKeys.Contains(GiverKey(giver)));
            }

            if (hiddenKeys.Count == 0)
            {
                showingHiddenLive = false;
            }

            StoreLiveChrome();
            Notify(WorkTabInstance());
        }

        static void SetHidden(string key, bool hide)
        {
            if (key == null)
            {
                return;
            }

            if (hide)
            {
                hiddenKeys.Add(key);
            }
            else
            {
                hiddenKeys.Remove(key);
            }
        }

        static void FlipPage(int direction)
        {
            if (!ExtraPagesInstalled || !InGame())
            {
                return;
            }

            WorkTabSaveRecord record = SessionRecord();
            if (record == null)
            {
                return;
            }

            int target = record.currentPage + direction;
            if (target < 0 || target > record.extraPages)
            {
                return;
            }

            WorkTabPageSnapshot current = Slot(record, record.currentPage, true);
            if (!CaptureInto(current))
            {
                return;
            }

            WorkTabPageSnapshot next = Slot(record, target, false);
            if (next == null || !next.hasPriorities)
            {
                next = BlankPage();
                PutSlot(record, target, next);
            }

            ApplySnapshot(next);
            record.currentPage = target;
            Notify(WorkTabInstance());
        }

        /// <summary>
        /// A lower count drops only this save's pages above the new limit. A higher count
        /// remembers the number. The main menu does not write.
        ///
        /// Меньшее число стирает только страницы этого сейва выше нового предела. Большее
        /// число запоминает только само число. Главное меню ничего не пишет.
        /// </summary>
        public static void CommitExtraPages()
        {
            if (!ExtraPagesInstalled || !InGame())
            {
                return;
            }

            try
            {
                CommitExtraPagesNow();
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        static void CommitExtraPagesNow()
        {
            if (!loadingSaveName.NullOrEmpty())
            {
                return;
            }

            int value = Mathf.Clamp(
                KebabTweaksSettings.WorkTabExtraPages,
                0,
                KebabTweaksSettings.MaxWorkTabExtraPages);
            if (value != KebabTweaksSettings.WorkTabExtraPages)
            {
                KebabTweaksSettings.WorkTabExtraPages = value;
            }

            WorkTabSaveRecord record = SessionRecord();
            if (record == null || value == record.extraPages)
            {
                return;
            }

            if (value < record.extraPages)
            {
                TrimExtras(record, value, true);
                return;
            }

            record.extraPages = value;
        }

        /// <summary>
        /// Drops extra pages of the open save and leaves page 0. Used by this patch's own reset.
        ///
        /// Стирает дополнительные страницы открытого сейва и оставляет нулевую. Это сброс
        /// самого патча.
        /// </summary>
        public static void ResetExtraPagesForCurrentSave()
        {
            KebabTweaksSettings.WorkTabExtraPages = 0;
            KebabTweaksSettings.WorkTabExtraPages_Buffer = null;
            if (!InGame())
            {
                return;
            }

            WorkTabSaveRecord record = SessionRecord();
            if (record == null)
            {
                return;
            }

            TrimExtras(record, 0, true);
            if (!loadedSaveName.NullOrEmpty())
            {
                record.saveName = loadedSaveName;
                ReplaceSave(record.Copy());
                SaveSettings();
            }
        }

        /// <summary>
        /// Drops extra pages of every save stored here and puts the open save back on page 0.
        /// Page 0's own columns and priorities stay.
        ///
        /// Стирает дополнительные страницы всех сейвов, которые здесь записаны, и возвращает
        /// открытый сейв на нулевую страницу. Столбцы и приоритеты нулевой страницы остаются.
        /// </summary>
        public static void ResetExtraPagesForEverySave()
        {
            KebabTweaksSettings.WorkTabExtraPages = 0;
            KebabTweaksSettings.WorkTabExtraPages_Buffer = null;
            List<WorkTabSaveRecord> records = KebabTweaksSettings.WorkTabSaves;
            if (records == null)
            {
                return;
            }

            for (int i = 0; i < records.Count; i++)
            {
                WorkTabSaveRecord record = records[i];
                if (record == null || record == session)
                {
                    continue;
                }

                TrimExtras(record, 0, false);
            }

            if (InGame())
            {
                WorkTabSaveRecord open = SessionRecord();
                if (open != null)
                {
                    TrimExtras(open, 0, true);
                    if (!loadedSaveName.NullOrEmpty())
                    {
                        open.saveName = loadedSaveName;
                        ReplaceSave(open.Copy());
                    }
                }
            }

            SaveSettings();
        }

        static void TrimExtras(WorkTabSaveRecord record, int value, bool applyLive)
        {
            if (record.extras == null)
            {
                record.extras = new List<WorkTabPageSnapshot>();
            }

            if (record.extras.Count > value)
            {
                record.extras.RemoveRange(value, record.extras.Count - value);
            }

            record.extraPages = value;
            if (record.currentPage <= value)
            {
                return;
            }

            record.currentPage = value;
            if (!applyLive)
            {
                record.forceApplyPage0 = value == 0;
                return;
            }

            WorkTabPageSnapshot snap = Slot(record, value, false);
            if (snap != null && (snap.hasPriorities || snap.hasChrome))
            {
                ApplySnapshot(snap);
            }
            else if (value == 0)
            {
                LoadHidden(record.page0);
            }

            record.forceApplyPage0 = false;
            Notify(WorkTabInstance());
        }

        static void PublishSavedPageCount(string fileName)
        {
            if (fileName.NullOrEmpty())
            {
                return;
            }

            WorkTabSaveRecord stored = FindSave(fileName);
            KebabTweaksSettings.WorkTabExtraPages = stored == null ? 0 : stored.extraPages;
            KebabTweaksSettings.WorkTabExtraPages_Buffer = null;
        }

        static void BindCurrentSave()
        {
            if (!saveHooksReady || !InGame())
            {
                return;
            }

            string name = loadingSaveName;
            if (name.NullOrEmpty())
            {
                name = Current.Game?.InitData?.gameToLoad;
            }

            loadingSaveName = null;
            if (name.NullOrEmpty())
            {
                if (Current.Game != null && ReferenceEquals(Current.Game, boundGame))
                {
                    // This game was already bound. A later FinalizeInit has no file name and must not wipe its pages.
                    return;
                }

                boundGame = Current.Game;
                StartSession(null);
                return;
            }

            scenarioStartPending = false;

            boundGame = Current.Game;

            WorkTabSaveRecord stored = FindSave(name);
            if (stored == null)
            {
                StartSession(name);
                return;
            }

            session = stored.Copy();
            loadedSaveName = name;
            KebabTweaksSettings.WorkTabExtraPages = session.extraPages;
            KebabTweaksSettings.WorkTabExtraPages_Buffer = null;
            if (session.forceApplyPage0 && ExtraPagesInstalled
                && session.page0 != null && session.page0.hasPriorities)
            {
                ApplySnapshot(session.page0);
                session.currentPage = 0;
                session.forceApplyPage0 = false;
                ReplaceSave(session.Copy());
                SaveSettings();
            }
            else
            {
                ApplySnapshot(Slot(session, session.currentPage, false));
            }

            Notify(WorkTabInstance());
        }

        /// <summary>
        /// Opens a colony that has no stored pages. A new scenario, including a dev quickstart,
        /// copies the start-page setting into the live count. A loaded file with no stored pages
        /// stays at 0.
        ///
        /// Открывает колонию без записанных страниц. Новый сценарий, включая быстрый старт
        /// разработчика, копирует настройку стартовых страниц в живое число. Загруженный файл
        /// без записанных страниц остаётся на 0.
        /// </summary>
        static void StartSession(string saveName)
        {
            session = new WorkTabSaveRecord();
            session.saveName = saveName;
            loadedSaveName = saveName;
            hiddenKeys.Clear();
            showingHiddenLive = false;
            int pages = 0;
            if (saveName.NullOrEmpty() && scenarioStartPending)
            {
                pages = Mathf.Clamp(
                    KebabTweaksSettings.WorkTabExtraPagesAtStart,
                    KebabTweaksSettings.MinWorkTabExtraPages,
                    KebabTweaksSettings.MaxWorkTabExtraPages);
            }

            scenarioStartPending = false;
            session.extraPages = pages;
            KebabTweaksSettings.WorkTabExtraPages = pages;
            KebabTweaksSettings.WorkTabExtraPages_Buffer = null;
            Notify(WorkTabInstance());
        }

        static void StoreSession(string fileName)
        {
            if (!saveHooksReady || !InGame() || fileName.NullOrEmpty()
                || (!HideColumnInstalled && !ExtraPagesInstalled && !PageChromeInstalled))
            {
                return;
            }

            WorkTabSaveRecord record = SessionRecord();
            if (record == null)
            {
                return;
            }

            CaptureInto(Slot(record, record.currentPage, true));
            record.saveName = fileName;
            loadedSaveName = fileName;
            ReplaceSave(record.Copy());
            SaveSettings();
        }

        static bool CaptureInto(WorkTabPageSnapshot snap)
        {
            if (snap == null)
            {
                return false;
            }

            snap.hasChrome = true;
            snap.showPriorities = showPrioritiesProp != null && showPrioritiesProp.GetValue(null) is bool shown && shown;
            snap.showScheduler = ReadScheduler();
            snap.visibleHour = visibleHourField != null && visibleHourField.GetValue(null) is int hour ? hour : -1;
            snap.showingHidden = showingHiddenLive;
            snap.hours = ReadHours();
            snap.expanded = ReadExpanded();
            snap.hidden = new List<string>(hiddenKeys);
            if (!ExtraPagesInstalled)
            {
                snap.hasPriorities = false;
                return true;
            }

            if (!TryReadPriorities(out List<string> ids, out List<string> blobs))
            {
                snap.hasPriorities = false;
                return false;
            }

            snap.hasPriorities = true;
            snap.pawnIds = ids;
            snap.pawnPriorities = blobs;
            ReadFavourites(snap);
            return true;
        }

        static void ApplySnapshot(WorkTabPageSnapshot snap)
        {
            if (snap == null)
            {
                return;
            }

            if (snap.hasPriorities && ExtraPagesInstalled)
            {
                WritePriorities(snap);
            }

            ApplyFavourites(snap);
            ApplyChrome(snap);
        }

        static void ApplyChrome(WorkTabPageSnapshot snap)
        {
            if (snap == null || !snap.hasChrome)
            {
                hiddenKeys.Clear();
                showingHiddenLive = false;
                return;
            }

            if (showPrioritiesProp != null)
            {
                showPrioritiesProp.SetValue(null, snap.showPriorities);
            }

            WriteScheduler(snap.showScheduler);
            WriteHours(snap.hours, snap.visibleHour);
            SetExpanded(snap.expanded);
            LoadHidden(snap);
        }

        static void LoadHidden(WorkTabPageSnapshot snap)
        {
            hiddenKeys.Clear();
            showingHiddenLive = false;
            if (snap == null)
            {
                return;
            }

            if (snap.hidden != null)
            {
                for (int i = 0; i < snap.hidden.Count; i++)
                {
                    if (!snap.hidden[i].NullOrEmpty())
                    {
                        hiddenKeys.Add(snap.hidden[i]);
                    }
                }
            }

            showingHiddenLive = snap.showingHidden && hiddenKeys.Count > 0;
        }

        static void StoreLiveChrome()
        {
            if (!saveHooksReady || !InGame())
            {
                return;
            }

            WorkTabSaveRecord record = SessionRecord();
            if (record == null)
            {
                return;
            }

            WorkTabPageSnapshot snap = Slot(record, record.currentPage, true);
            if (snap == null)
            {
                return;
            }

            snap.hasChrome = true;
            snap.showPriorities = showPrioritiesProp != null && showPrioritiesProp.GetValue(null) is bool shown && shown;
            snap.showScheduler = ReadScheduler();
            snap.visibleHour = visibleHourField != null && visibleHourField.GetValue(null) is int hour ? hour : -1;
            snap.showingHidden = showingHiddenLive;
            snap.hours = ReadHours();
            snap.expanded = ReadExpanded();
            snap.hidden = new List<string>(hiddenKeys);
            if (!snap.hasPriorities && ExtraPagesInstalled
                && TryReadPriorities(out List<string> ids, out List<string> blobs))
            {
                snap.hasPriorities = true;
                snap.pawnIds = ids;
                snap.pawnPriorities = blobs;
            }
        }

        static bool TryReadPriorities(out List<string> ids, out List<string> blobs)
        {
            ids = new List<string>();
            blobs = new List<string>();
            if (!(priorityMapField.GetValue(null) is IDictionary map))
            {
                return false;
            }

            foreach (DictionaryEntry entry in map)
            {
                Pawn pawn = entry.Key as Pawn;
                if (pawn == null || entry.Value == null)
                {
                    continue;
                }

                ids.Add(pawn.GetUniqueLoadID());
                blobs.Add(PriorityBlob(entry.Value));
            }

            return true;
        }

        static string PriorityBlob(object tracker)
        {
            if (!(trackerPrioritiesField.GetValue(tracker) is IDictionary map))
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();
            foreach (DictionaryEntry entry in map)
            {
                WorkGiverDef giver = entry.Key as WorkGiverDef;
                if (giver == null || giver.defName == null || entry.Value == null)
                {
                    continue;
                }

                if (!(workPriorityArray.GetValue(entry.Value) is int[] hours) || hours.Length == 0)
                {
                    continue;
                }

                if (builder.Length > 0)
                {
                    builder.Append(';');
                }

                builder.Append(giver.defName);
                builder.Append('=');
                for (int i = 0; i < hours.Length; i++)
                {
                    if (i > 0)
                    {
                        builder.Append(',');
                    }

                    builder.Append(hours[i].ToString());
                }
            }

            return builder.ToString();
        }

        static void WritePriorities(WorkTabPageSnapshot snap)
        {
            if (!(priorityMapField.GetValue(null) is IDictionary map))
            {
                return;
            }

            Dictionary<string, Pawn> pawns = PawnIndex(map);
            HashSet<string> written = new HashSet<string>();
            int count = Mathf.Min(snap.pawnIds.Count, snap.pawnPriorities.Count);
            for (int i = 0; i < count; i++)
            {
                if (!pawns.TryGetValue(snap.pawnIds[i], out Pawn pawn) || pawn.workSettings == null)
                {
                    continue;
                }

                object tracker = pawnTrackerCtor.Invoke(new object[] { pawn });
                WriteBlob(tracker, snap.pawnPriorities[i]);
                map[pawn] = tracker;
                NotifyPawn(pawn, tracker);
                written.Add(snap.pawnIds[i]);
            }

            List<Pawn> leftovers = new List<Pawn>();
            foreach (DictionaryEntry entry in map)
            {
                Pawn pawn = entry.Key as Pawn;
                if (pawn != null && !written.Contains(pawn.GetUniqueLoadID()))
                {
                    leftovers.Add(pawn);
                }
            }

            for (int i = 0; i < leftovers.Count; i++)
            {
                Pawn pawn = leftovers[i];
                if (pawn.workSettings == null)
                {
                    continue;
                }

                object tracker = pawnTrackerCtor.Invoke(new object[] { pawn });
                map[pawn] = tracker;
                NotifyPawn(pawn, tracker);
            }
        }

        static void WriteBlob(object tracker, string blob)
        {
            if (blob.NullOrEmpty() || !(trackerPrioritiesField.GetValue(tracker) is IDictionary map))
            {
                return;
            }

            string[] givers = blob.Split(';');
            for (int i = 0; i < givers.Length; i++)
            {
                int split = givers[i].IndexOf('=');
                if (split <= 0)
                {
                    continue;
                }

                WorkGiverDef giver = DefDatabase<WorkGiverDef>.GetNamedSilentFail(givers[i].Substring(0, split));
                if (giver == null || !map.Contains(giver))
                {
                    continue;
                }

                if (!(workPriorityArray.GetValue(map[giver]) is int[] hours))
                {
                    continue;
                }

                string[] parts = givers[i].Substring(split + 1).Split(',');
                int length = Mathf.Min(hours.Length, parts.Length);
                for (int h = 0; h < length; h++)
                {
                    if (int.TryParse(parts[h], out int priority))
                    {
                        hours[h] = priority;
                    }
                }

                invalidateCache.Invoke(tracker, new object[] { giver, true });
            }
        }

        static void NotifyPawn(Pawn pawn, object tracker)
        {
            if (pawn.workSettings == null)
            {
                return;
            }

            if (vanillaPriorityField != null
                && vanillaPriorityField.GetValue(pawn.workSettings) is DefMap<WorkTypeDef, int> vanilla
                && trackerPrioritiesField.GetValue(tracker) is IDictionary map)
            {
                List<WorkTypeDef> types = DefDatabase<WorkTypeDef>.AllDefsListForReading;
                for (int i = 0; i < types.Count; i++)
                {
                    WorkTypeDef type = types[i];
                    if (type == null)
                    {
                        continue;
                    }

                    int priority = 0;
                    List<WorkGiverDef> givers = type.workGiversByPriority;
                    if (givers != null)
                    {
                        for (int g = 0; g < givers.Count; g++)
                        {
                            if (givers[g] == null || !map.Contains(givers[g]))
                            {
                                continue;
                            }

                            if (workPriorityArray.GetValue(map[givers[g]]) is int[] hours && hours.Length > 0
                                && hours[0] > 0 && (priority == 0 || hours[0] < priority))
                            {
                                priority = hours[0];
                            }
                        }
                    }

                    vanilla[type] = Mathf.Min(priority, 4);
                }
            }

            pawn.workSettings.Notify_UseWorkPrioritiesChanged();
        }

        static Dictionary<string, Pawn> PawnIndex(IDictionary map)
        {
            Dictionary<string, Pawn> index = new Dictionary<string, Pawn>();
            foreach (Pawn pawn in PawnsFinder.AllMapsWorldAndTemporary_Alive)
            {
                if (pawn == null)
                {
                    continue;
                }

                string id = pawn.GetUniqueLoadID();
                if (!index.ContainsKey(id))
                {
                    index.Add(id, pawn);
                }
            }

            foreach (DictionaryEntry entry in map)
            {
                Pawn pawn = entry.Key as Pawn;
                if (pawn == null)
                {
                    continue;
                }

                string id = pawn.GetUniqueLoadID();
                if (!index.ContainsKey(id))
                {
                    index.Add(id, pawn);
                }
            }

            return index;
        }

        static bool ColumnHidingActive()
        {
            return HideColumnInstalled
                && KebabTweaksSettings.IsWorkTabSearchHideColumnEnabled()
                && (hiddenKeys.Count > 0 || showingHiddenLive);
        }

        static List<PawnColumnDef> FilterHiddenColumns(List<PawnColumnDef> columns)
        {
            if (hiddenKeys.Count == 0)
            {
                showingHiddenLive = false;
            }

            List<PawnColumnDef> filtered = new List<PawnColumnDef>(columns.Count);
            for (int i = 0; i < columns.Count; i++)
            {
                PawnColumnDef column = columns[i];
                if (column == null)
                {
                    continue;
                }

                string key = ColumnKey(column);
                if (key == null)
                {
                    filtered.Add(column);
                    continue;
                }

                bool hidden = hiddenKeys.Contains(key);
                if (showingHiddenLive)
                {
                    if (hidden)
                    {
                        filtered.Add(column);
                    }
                }
                else if (!hidden)
                {
                    filtered.Add(column);
                }
            }

            return filtered;
        }

        static bool SameColumnList(List<PawnColumnDef> left, List<PawnColumnDef> right)
        {
            if (left == null || right == null || left.Count != right.Count)
            {
                return false;
            }

            for (int i = 0; i < left.Count; i++)
            {
                if (left[i] != right[i])
                {
                    return false;
                }
            }

            return true;
        }

        static string ColumnKey(PawnColumnDef column)
        {
            if (IsWorkType(column) && column.workType != null)
            {
                return WorkKey(column.workType);
            }

            WorkGiverDef giver = GiverOf(column);
            if (giver != null)
            {
                return GiverKey(giver);
            }

            return null;
        }

        static string WorkKey(WorkTypeDef def)
        {
            return def?.defName == null ? null : "w:" + def.defName;
        }

        static string GiverKey(WorkGiverDef def)
        {
            return def?.defName == null ? null : "g:" + def.defName;
        }

        static bool HideGesture()
        {
            if (!HideColumnInstalled || !KebabTweaksSettings.IsWorkTabSearchHideColumnEnabled())
            {
                return false;
            }

            if (ShiftHeld() || CtrlHeld() || !AltHeld())
            {
                return false;
            }

            Event current = Event.current;
            return current != null && current.button == 0;
        }

        /// <summary>
        /// Alt+left-click on the label Work Tab treats as the header. The column rectangle
        /// misses a slanted label, and a second pass of the same click does not toggle again.
        ///
        /// Alt+ЛКМ по метке, которую Work Tab считает заголовком. Прямоугольник столбца
        /// наклонную метку пропускает, а повтор того же щелчка столбец ещё раз не переключает.
        /// </summary>
        static bool WantHideHeader(Rect rect)
        {
            ExpireHeaderGesture();
            if (headerGestureHandled || !HideGesture() || !ClickIsDown() || !HeaderHovered(rect))
            {
                return false;
            }

            headerGestureHandled = true;
            return true;
        }

        static bool AltHeld()
        {
            return Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.AltGr);
        }

        static void AppendHideTip(ref string tip)
        {
            if (!HideColumnInstalled || !KebabTweaksSettings.IsWorkTabSearchHideColumnEnabled() || tip.NullOrEmpty())
            {
                return;
            }

            AppendTipLine(ref tip, "KebabTweaks.WorkTabSearch.HideColumn.TipLine".Translate());
        }

        static void AppendTipLine(ref string tip, string line)
        {
            if (tip.NullOrEmpty() || line.NullOrEmpty() || tip.IndexOf(line, StringComparison.Ordinal) >= 0)
            {
                return;
            }

            tip = tip.EndsWith("\n") ? tip + line : tip + "\n" + line;
        }

        static bool ReadScheduler()
        {
            if (showSchedulerProp?.GetMethod != null && showSchedulerProp.GetValue(null) is bool value)
            {
                return value;
            }

            return showSchedulerField != null && showSchedulerField.GetValue(null) is bool field && field;
        }

        static void WriteScheduler(bool value)
        {
            if (WorkTabInstance() != null && showSchedulerProp?.SetMethod != null)
            {
                showSchedulerProp.SetValue(null, value);
                return;
            }

            if (showSchedulerField != null)
            {
                showSchedulerField.SetValue(null, value);
            }
        }

        static List<int> ReadHours()
        {
            if (selectedHoursField?.GetValue(null) is List<int> hours)
            {
                return new List<int>(hours);
            }

            return null;
        }

        static void WriteHours(List<int> hours, int visible)
        {
            if (selectedHoursField != null && hours != null)
            {
                selectedHoursField.SetValue(null, new List<int>(hours));
            }

            if (visibleHourField != null)
            {
                visibleHourField.SetValue(null, visible);
            }
        }

        static List<int> WholeDay()
        {
            List<int> hours = new List<int>(24);
            for (int i = 0; i < 24; i++)
            {
                hours.Add(i);
            }

            return hours;
        }

        static List<string> ReadExpanded()
        {
            List<string> names = new List<string>();
            List<PawnColumnDef> columns = DefDatabase<PawnColumnDef>.AllDefsListForReading;
            for (int i = 0; i < columns.Count; i++)
            {
                PawnColumnDef column = columns[i];
                if (!IsWorkType(column) || column.workType == null || column.Worker == null)
                {
                    continue;
                }

                if (expandedField.GetValue(column.Worker) is bool expanded && expanded)
                {
                    names.Add(column.workType.defName);
                }
            }

            return names;
        }

        static void SetAllExpanded(bool expanded)
        {
            SetExpanded(expanded ? ReadExpanded() : new List<string>());
            if (!expanded)
            {
                List<PawnColumnDef> columns = DefDatabase<PawnColumnDef>.AllDefsListForReading;
                for (int i = 0; i < columns.Count; i++)
                {
                    PawnColumnWorker worker = columns[i]?.Worker;
                    if (worker != null && expandedField.DeclaringType.IsInstanceOfType(worker))
                    {
                        expandedField.SetValue(worker, false);
                    }
                }
            }
        }

        static void SetExpanded(List<string> names)
        {
            HashSet<string> open = new HashSet<string>(names ?? new List<string>());
            List<PawnColumnDef> columns = DefDatabase<PawnColumnDef>.AllDefsListForReading;
            for (int i = 0; i < columns.Count; i++)
            {
                PawnColumnDef column = columns[i];
                PawnColumnWorker worker = column?.Worker;
                if (!IsWorkType(column) || column.workType == null || worker == null
                    || !expandedField.DeclaringType.IsInstanceOfType(worker))
                {
                    continue;
                }

                expandedField.SetValue(worker, open.Contains(column.workType.defName));
            }
        }

        static object WorkTabInstance()
        {
            if (workTabInstanceProp?.GetMethod == null)
            {
                return null;
            }

            return workTabInstanceProp.GetValue(null, null);
        }

        static int CurrentExtraPages()
        {
            if (!InGame())
            {
                return 0;
            }

            return session == null ? 0 : session.extraPages;
        }

        static int CurrentPageIndex()
        {
            return session == null ? 0 : session.currentPage;
        }

        static WorkTabSaveRecord SessionRecord()
        {
            if (!InGame())
            {
                return null;
            }

            if (session == null)
            {
                session = new WorkTabSaveRecord();
                session.saveName = loadedSaveName;
            }

            return session;
        }

        static WorkTabSaveRecord FindSave(string saveName)
        {
            List<WorkTabSaveRecord> records = KebabTweaksSettings.WorkTabSaves;
            if (saveName.NullOrEmpty() || records == null)
            {
                return null;
            }

            for (int i = 0; i < records.Count; i++)
            {
                if (records[i] != null
                    && string.Equals(records[i].saveName, saveName, StringComparison.OrdinalIgnoreCase))
                {
                    return records[i];
                }
            }

            return null;
        }

        static void ReplaceSave(WorkTabSaveRecord record)
        {
            if (record == null || record.saveName.NullOrEmpty())
            {
                return;
            }

            if (KebabTweaksSettings.WorkTabSaves == null)
            {
                KebabTweaksSettings.WorkTabSaves = new List<WorkTabSaveRecord>();
            }

            List<WorkTabSaveRecord> records = KebabTweaksSettings.WorkTabSaves;
            for (int i = 0; i < records.Count; i++)
            {
                if (records[i] != null
                    && string.Equals(records[i].saveName, record.saveName, StringComparison.OrdinalIgnoreCase))
                {
                    records[i] = record;
                    return;
                }
            }

            records.Add(record);
        }

        static bool RemoveSave(string saveName)
        {
            List<WorkTabSaveRecord> records = KebabTweaksSettings.WorkTabSaves;
            if (saveName.NullOrEmpty() || records == null)
            {
                return false;
            }

            bool removed = false;
            for (int i = records.Count - 1; i >= 0; i--)
            {
                if (records[i] != null
                    && string.Equals(records[i].saveName, saveName, StringComparison.OrdinalIgnoreCase))
                {
                    records.RemoveAt(i);
                    removed = true;
                }
            }

            return removed;
        }

        static WorkTabPageSnapshot Slot(WorkTabSaveRecord record, int page, bool create)
        {
            if (record == null)
            {
                return null;
            }

            if (page <= 0)
            {
                if (record.page0 == null && create)
                {
                    record.page0 = new WorkTabPageSnapshot();
                }

                return record.page0;
            }

            if (record.extras == null)
            {
                record.extras = new List<WorkTabPageSnapshot>();
            }

            int index = page - 1;
            if (index < record.extras.Count)
            {
                if (record.extras[index] == null && create)
                {
                    record.extras[index] = new WorkTabPageSnapshot();
                }

                return record.extras[index];
            }

            if (!create)
            {
                return null;
            }

            while (record.extras.Count <= index)
            {
                record.extras.Add(new WorkTabPageSnapshot());
            }

            return record.extras[index];
        }

        static void PutSlot(WorkTabSaveRecord record, int page, WorkTabPageSnapshot snap)
        {
            if (page <= 0)
            {
                record.page0 = snap;
                return;
            }

            while (record.extras.Count < page)
            {
                record.extras.Add(new WorkTabPageSnapshot());
            }

            record.extras[page - 1] = snap;
        }

        static bool InGame()
        {
            return Current.ProgramState == ProgramState.Playing && Find.World != null;
        }

        /// <summary>
        /// Reads Mod_HSK kebab tweaks_WorkTabFeatures.xml. Pages still sitting in the main
        /// settings file are copied here once and are not written back there.
        ///
        /// Читает Mod_HSK kebab tweaks_WorkTabFeatures.xml. Страницы, которые ещё лежат в
        /// основном файле настроек, копируются сюда один раз и обратно туда не пишутся.
        /// </summary>
        public static void LoadSaveStore(ModContentPack content)
        {
            if (content == null || content.FolderName.NullOrEmpty())
            {
                return;
            }

            saveStoreFolder = content.FolderName;
            saveStore = new WorkTabFeaturesSettings();
            try
            {
                string path = Path.Combine(GenFilePaths.ConfigFolderPath, GenText.SanitizeFilename(
                    "Mod_" + saveStoreFolder + "_" + WorkTabFeaturesSettings.Handle + ".xml"));
                if (!File.Exists(path))
                {
                    if (KebabTweaksSettings.WorkTabSaves != null && KebabTweaksSettings.WorkTabSaves.Count > 0)
                    {
                        SaveSettings();
                    }

                    return;
                }

                saveStore = LoadedModManager.ReadModSettings<WorkTabFeaturesSettings>(
                    saveStoreFolder, WorkTabFeaturesSettings.Handle);
            }
            catch (Exception e)
            {
                Log.Warning("[HSK kebab tweaks] Work Tab pages kept the list already loaded: " + e.GetType().Name);
                if (saveStore == null)
                {
                    saveStore = new WorkTabFeaturesSettings();
                }
            }
        }

        /// <summary>
        /// Drops records that have no save name. An empty list stays an empty list.
        ///
        /// Убирает записи без имени сейва. Пустой список остаётся пустым.
        /// </summary>
        public static void SanitizeWorkTabSaves()
        {
            List<WorkTabSaveRecord> records = KebabTweaksSettings.WorkTabSaves;
            if (records == null)
            {
                KebabTweaksSettings.WorkTabSaves = new List<WorkTabSaveRecord>();
                return;
            }

            for (int i = records.Count - 1; i >= 0; i--)
            {
                if (records[i] == null || records[i].saveName.NullOrEmpty())
                {
                    records.RemoveAt(i);
                }
            }
        }

        static void SaveSettings()
        {
            if (saveStoreFolder.NullOrEmpty())
            {
                return;
            }

            if (saveStore == null)
            {
                saveStore = new WorkTabFeaturesSettings();
            }

            LoadedModManager.WriteModSettings(saveStoreFolder, WorkTabFeaturesSettings.Handle, saveStore);
        }

        static void LogChrome(Exception e)
        {
            if (chromeRuntimeLogged)
            {
                return;
            }

            chromeRuntimeLogged = true;
            Log.Warning("[HSK kebab tweaks] Work Tab Search Patch skipped one page action: " + e.GetType().Name);
        }

        static WorkTabPageSnapshot BlankPage()
        {
            WorkTabPageSnapshot snap = new WorkTabPageSnapshot();
            snap.hasChrome = true;
            snap.hasPriorities = true;
            snap.hasFavourites = true;
            snap.showPriorities = false;
            snap.showScheduler = false;
            snap.visibleHour = -1;
            snap.hours = WholeDay();
            snap.expanded = new List<string>();
            snap.hidden = new List<string>();
            snap.pawnIds = new List<string>();
            snap.pawnPriorities = new List<string>();
            snap.favouritePawnIds = new List<string>();
            snap.favouriteIds = new List<string>();
            if (!(priorityMapField?.GetValue(null) is IDictionary map) || pawnTrackerCtor == null)
            {
                return snap;
            }

            foreach (DictionaryEntry entry in map)
            {
                Pawn pawn = entry.Key as Pawn;
                if (pawn == null)
                {
                    continue;
                }

                object tracker = pawnTrackerCtor.Invoke(new object[] { pawn });
                snap.pawnIds.Add(pawn.GetUniqueLoadID());
                snap.pawnPriorities.Add(PriorityBlob(tracker));
            }

            return snap;
        }

        static void ReadFavourites(WorkTabPageSnapshot snap)
        {
            snap.hasFavourites = true;
            snap.favouritePawnIds = new List<string>();
            snap.favouriteIds = new List<string>();
            if (!FavouritesIsolated || !(assignmentField?.GetValue(null) is IDictionary map))
            {
                return;
            }

            foreach (DictionaryEntry entry in map)
            {
                Pawn pawn = entry.Key as Pawn;
                string id = FavouriteId(entry.Value);
                if (pawn == null || id == null)
                {
                    continue;
                }

                snap.favouritePawnIds.Add(pawn.GetUniqueLoadID());
                snap.favouriteIds.Add(id);
            }
        }

        static void ApplyFavourites(WorkTabPageSnapshot snap)
        {
            if (!FavouritesIsolated || snap == null || !snap.hasFavourites)
            {
                return;
            }

            restoringFavourites = true;
            try
            {
                ClearFavouriteAssignments();
                if (snap.favouritePawnIds == null || snap.favouriteIds == null)
                {
                    return;
                }

                int count = Mathf.Min(snap.favouritePawnIds.Count, snap.favouriteIds.Count);
                for (int i = 0; i < count; i++)
                {
                    Pawn pawn = FindPawn(snap.favouritePawnIds[i]);
                    object favourite = FindFavourite(snap.favouriteIds[i]);
                    if (pawn == null || favourite == null)
                    {
                        continue;
                    }

                    AssignFavourite(pawn, favourite);
                }
            }
            finally
            {
                restoringFavourites = false;
            }
        }

        /// <summary>
        /// Keeps priority edits on the pawn's own tracker for the open page. The favourite
        /// preset stays unchanged. The star still shows which preset is assigned on this page.
        ///
        /// Оставляет правки приоритета в собственном трекере пешки открытой страницы. Сам
        /// избранный набор не меняется. Звезда по-прежнему показывает набор этой страницы.
        /// </summary>
        public static void PriorityGet_Postfix(Pawn pawn, ref object __result)
        {
            if (!ExtraPagesInstalled || !FavouritesIsolated || !InGame() || pawn == null
                || priorityMapField == null || pawnTrackerCtor == null)
            {
                return;
            }

            try
            {
                if (!(priorityMapField.GetValue(null) is IDictionary map))
                {
                    return;
                }

                if (map.Contains(pawn))
                {
                    __result = map[pawn];
                    return;
                }

                if (__result == null)
                {
                    return;
                }

                object tracker = pawnTrackerCtor.Invoke(new object[] { pawn });
                CopyTracker(__result, tracker);
                map[pawn] = tracker;
                __result = tracker;
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        /// <summary>
        /// Copies a favourite onto the pawn when the player assigns it. Restoring a page
        /// only puts the star back.
        ///
        /// Копирует избранный набор на пешку, когда его назначает игрок. Возврат страницы
        /// только возвращает звезду.
        /// </summary>
        public static void FavouriteAssign_Prefix(Pawn pawn, object[] __args)
        {
            object value = __args != null && __args.Length > 1 ? __args[1] : null;
            if (restoringFavourites || !FavouritesIsolated || !InGame() || pawn == null || value == null)
            {
                return;
            }

            try
            {
                AdoptFavourite(pawn, value);
            }
            catch (Exception e)
            {
                LogChrome(e);
            }
        }

        static void AdoptFavourite(Pawn pawn, object favourite)
        {
            if (!(priorityMapField?.GetValue(null) is IDictionary map) || pawnTrackerCtor == null)
            {
                return;
            }

            object tracker = map.Contains(pawn) ? map[pawn] : null;
            if (tracker == null)
            {
                tracker = pawnTrackerCtor.Invoke(new object[] { pawn });
                map[pawn] = tracker;
            }

            CopyTracker(favourite, tracker);
            NotifyPawn(pawn, tracker);
        }

        static void CopyTracker(object source, object dest)
        {
            if (source == null || dest == null
                || !(trackerPrioritiesField?.GetValue(source) is IDictionary from)
                || !(trackerPrioritiesField.GetValue(dest) is IDictionary to))
            {
                return;
            }

            foreach (DictionaryEntry entry in from)
            {
                WorkGiverDef giver = entry.Key as WorkGiverDef;
                if (giver == null || entry.Value == null || !to.Contains(giver))
                {
                    continue;
                }

                if (!(workPriorityArray.GetValue(entry.Value) is int[] sourceHours)
                    || !(workPriorityArray.GetValue(to[giver]) is int[] destHours))
                {
                    continue;
                }

                int length = Mathf.Min(sourceHours.Length, destHours.Length);
                for (int i = 0; i < length; i++)
                {
                    destHours[i] = sourceHours[i];
                }

                invalidateCache.Invoke(dest, new object[] { giver, true });
            }
        }

        static void ClearFavouriteAssignments()
        {
            if (!(assignmentField?.GetValue(null) is IDictionary map))
            {
                return;
            }

            List<Pawn> pawns = new List<Pawn>();
            foreach (DictionaryEntry entry in map)
            {
                if (entry.Key is Pawn pawn)
                {
                    pawns.Add(pawn);
                }
            }

            for (int i = 0; i < pawns.Count; i++)
            {
                AssignFavourite(pawns[i], null);
            }
        }

        static void AssignFavourite(Pawn pawn, object favourite)
        {
            object manager = favouriteManagerGet?.GetValue(null, null);
            if (manager == null || favouriteAssign == null || pawn == null)
            {
                return;
            }

            favouriteAssign.Invoke(manager, new object[] { pawn, favourite });
        }

        static string FavouriteId(object favourite)
        {
            if (favourite == null)
            {
                return null;
            }

            if (favouriteIdField != null && favouriteIdField.GetValue(favourite) is int id && id != 0)
            {
                return "id:" + id.ToString();
            }

            if (favouriteLabel?.GetValue(favourite, null) is string label && !label.NullOrEmpty())
            {
                return "label:" + label;
            }

            return null;
        }

        static object FindFavourite(string id)
        {
            if (id == null || !(favouriteListField?.GetValue(null) is IEnumerable list))
            {
                return null;
            }

            foreach (object favourite in list)
            {
                if (FavouriteId(favourite) == id)
                {
                    return favourite;
                }
            }

            return null;
        }

        static Pawn FindPawn(string id)
        {
            if (id.NullOrEmpty())
            {
                return null;
            }

            foreach (Pawn pawn in PawnsFinder.AllMapsWorldAndTemporary_Alive)
            {
                if (pawn != null && pawn.GetUniqueLoadID() == id)
                {
                    return pawn;
                }
            }

            if (priorityMapField?.GetValue(null) is IDictionary map)
            {
                foreach (DictionaryEntry entry in map)
                {
                    Pawn pawn = entry.Key as Pawn;
                    if (pawn != null && pawn.GetUniqueLoadID() == id)
                    {
                        return pawn;
                    }
                }
            }

            return null;
        }

        static void EnsureIcons()
        {
            if (resetIcon == null)
            {
                resetIcon = MakeIcon(ResetIcon);
            }

            if (eyeIcon == null)
            {
                eyeIcon = MakeIcon(EyeIcon);
            }

            if (prevIcon == null)
            {
                prevIcon = MakeIcon(LeftIcon);
            }

            if (nextIcon == null)
            {
                nextIcon = MakeIcon(RightIcon);
            }
        }

        static Texture2D MakeIcon(Func<float, float, bool> inside)
        {
            Color32[] pixels = new Color32[IconSize * IconSize];
            int sampleCount = IconSamples * IconSamples;
            for (int y = 0; y < IconSize; y++)
            {
                for (int x = 0; x < IconSize; x++)
                {
                    int hit = 0;
                    for (int sy = 0; sy < IconSamples; sy++)
                    {
                        for (int sx = 0; sx < IconSamples; sx++)
                        {
                            float px = x + (sx + 0.5f) / IconSamples;
                            float py = y + (sy + 0.5f) / IconSamples;
                            if (inside(px, py))
                            {
                                hit++;
                            }
                        }
                    }

                    if (hit > 0)
                    {
                        pixels[y * IconSize + x] = new Color32(255, 255, 255, (byte)(hit * 255 / sampleCount));
                    }
                }
            }

            Texture2D tex = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, true);
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Trilinear;
            tex.SetPixels32(pixels);
            tex.Apply(true, false);
            return tex;
        }

        static bool ResetIcon(float x, float y)
        {
            const float cx = 128f;
            const float cy = 128f;
            const float radius = 86f;
            const float half = 6f;
            float dx = x - cx;
            float dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float head = 84f * Mathf.Deg2Rad;
            float tail = 42f * Mathf.Deg2Rad;
            bool arc = false;
            if (Mathf.Abs(dist - radius) <= half)
            {
                float ang = Mathf.Atan2(dy, dx);
                if (ang < 0f)
                {
                    ang += Mathf.PI * 2f;
                }

                arc = !(ang > tail && ang < head - 0.35f);
            }

            float tx = Mathf.Sin(head);
            float ty = -Mathf.Cos(head);
            float px = Mathf.Cos(head);
            float py = Mathf.Sin(head);
            float bx = cx + px * radius;
            float by = cy + py * radius;
            float nx = -ty;
            float ny = tx;
            return arc || InTriangle(
                x, y,
                bx + tx * 40f, by + ty * 40f,
                bx - tx * 8f + nx * 16f, by - ty * 8f + ny * 16f,
                bx - tx * 8f - nx * 16f, by - ty * 8f - ny * 16f);
        }

        static bool EyeIcon(float x, float y)
        {
            const float cx = 128f;
            const float cy = 128f;
            const float separation = 122f;
            const float lensRadius = 161f;
            const float half = 6f;
            const float iris = 32f;
            const float dot = 8f;
            float dx = x - cx;
            float dy = y - cy;
            bool upper = y >= cy;
            float arcY = upper ? cy - separation : cy + separation;
            float otherY = upper ? cy + separation : cy - separation;
            float arcDist = Mathf.Sqrt(dx * dx + (y - arcY) * (y - arcY));
            float otherDist = Mathf.Sqrt(dx * dx + (y - otherY) * (y - otherY));
            bool lens = Mathf.Abs(arcDist - lensRadius) <= half && otherDist <= lensRadius + half;
            float center = Mathf.Sqrt(dx * dx + dy * dy);
            bool irisRing = Mathf.Abs(center - iris) <= half;
            bool pupil = center <= dot;
            return lens || irisRing || pupil;
        }

        static bool LeftIcon(float x, float y)
        {
            return TriangleStroke(x, y, 58f, 128f, 176f, 58f, 176f, 198f, 6f);
        }

        static bool RightIcon(float x, float y)
        {
            return TriangleStroke(x, y, 198f, 128f, 80f, 58f, 80f, 198f, 6f);
        }

        static bool TriangleStroke(
            float x, float y,
            float ax, float ay,
            float bx, float by,
            float cx, float cy,
            float half)
        {
            float distance = DistToSegment(x, y, ax, ay, bx, by);
            distance = Mathf.Min(distance, DistToSegment(x, y, bx, by, cx, cy));
            distance = Mathf.Min(distance, DistToSegment(x, y, cx, cy, ax, ay));
            return distance <= half;
        }

        static float DistToSegment(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax;
            float dy = by - ay;
            float len2 = dx * dx + dy * dy;
            float t = len2 <= 0.0001f
                ? 0f
                : Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / len2);
            float ox = px - (ax + dx * t);
            float oy = py - (ay + dy * t);
            return Mathf.Sqrt(ox * ox + oy * oy);
        }

        static bool InTriangle(
            float x, float y,
            float ax, float ay,
            float bx, float by,
            float cx, float cy)
        {
            float d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy);
            if (Mathf.Abs(d) < 0.001f)
            {
                return false;
            }

            float wa = ((by - cy) * (x - cx) + (cx - bx) * (y - cy)) / d;
            float wb = ((cy - ay) * (x - cx) + (ax - cx) * (y - cy)) / d;
            float wc = 1f - wa - wb;
            return wa >= 0f && wb >= 0f && wc >= 0f;
        }
    }
}
