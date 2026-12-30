using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: Work Tab, Locks, Numbers, What's Missing, Useful Marks, Adaptive Storage
    /// Framework, Alien Race, Allow Tool, Androids, Animal Tab, Animal Controls, Animals Are
    /// fun! (Continued), AnimalsLogic, Energy Tab, Mod Diff, Mending, Prepare Landing, and
    /// Communicable Diseases draw their mod settings with the default listing, so the rows have no gray separators
    /// and the fields and sliders do not match the kebab limits row size. Adaptive Storage
    /// label styles live in DefDatabase of ContentLabelStyleDef. DefDatabase of Def does not
    /// contain those defs, so a scan of DefDatabase of Def draws none of the label-style rows.
    ///
    /// Fix: a live prefix skips that settings draw only when the loaded mod matches the
    /// package id and version this patch was written for, then redraws the same settings as
    /// 32px kebab limits rows with gray separators. A postfix cannot move controls the
    /// original method already drew. A different id or version leaves the original window
    /// and veils that kebab tweaks row. Work Tab header previews, Numbers stored tables, and
    /// the Useful Marks gray note stay in their original place. Allow Tool keeps the HugsLib
    /// info and menu buttons that appear only while the row is hovered. The Animals Are fun
    /// preference labels stay under that slider, so that item is taller than one row.
    /// Adaptive Storage and Animals Are fun section titles are centered headers with no gray
    /// line under them. A later header has a gap of one row above it. Energy Tab and Mending
    /// reset buttons stay the original quarter-width buttons, after a gray line, and are not
    /// settings rows. Mod Diff draws its five checkboxes from the RWLayout settings window.
    /// Communicable Diseases draws the immunity checkbox, a gray line, and the spread slider
    /// on the next row. The original window pins that slider to the bottom half and writes
    /// the settings file every frame; this draw does not. Nice Plants Menu, Non Uno Pinata,
    /// Research Tree SK, RWLayout, Snap Out!, and ZiTools use the same rows. Non Uno Pinata
    /// centers When cremated, When downed, and When killed. The butcher strip checkbox is a
    /// separate setting and sits under the corpse equipment row, with its extra rows kept
    /// beside it. Research Tree and ZiTools put the slider on the right of its row. Each of
    /// those settings rows has a gray line under it, including the last row and the row
    /// before a centered header. RWLayout leaves the moved-examples line as a label, one row
    /// below the last checkbox, with no gray line under that label. Allow Tool labels use the
    /// width beside the control, so a line that fits stays on one row.
    ///
    /// Проблема: Work Tab, Locks, Numbers, What's Missing, Useful Marks, Adaptive Storage
    /// Framework, Alien Race, Allow Tool, Androids, Animal Tab, Animal Controls, Animals Are
    /// fun! (Continued), AnimalsLogic, Energy Tab, Mod Diff, Mending, Prepare Landing и
    /// Communicable Diseases рисуют
    /// настройки обычным списком, без серых разделителей, а поля и ползунки не совпадают с
    /// высотой строки kebab limits. Стили подписей Adaptive Storage лежат в DefDatabase для
    /// ContentLabelStyleDef. В DefDatabase для Def этих дефов нет, поэтому обход DefDatabase
    /// для Def не рисует ни одной строки стиля подписи.
    ///
    /// Исправление: live prefix пропускает эту отрисовку только когда загруженный мод
    /// совпадает с package id и версией, под которые написан патч, и рисует те же настройки
    /// строками kebab limits высотой 32px с серыми разделителями. Postfix не может сдвинуть
    /// уже нарисованные элементы. Другой id или версия оставляют исходное окно и затемняют
    /// эту строку kebab tweaks. Превью заголовков Work Tab, сохранённые таблицы Numbers и
    /// серая заметка Useful Marks остаются на своих местах. У Allow Tool остаются кнопки
    /// HugsLib, которые видны только при наведении на пункт. Подписи предпочтения Animals
    /// Are fun остаются под этим ползунком, поэтому пункт выше одной строки. Заголовки
    /// разделов Adaptive Storage и Animals Are fun выровнены по центру, без серой линии под
    /// ними. У следующего заголовка сверху отступ в одну строку. Кнопки сброса Energy Tab и
    /// Mending остаются исходными кнопками шириной в четверть, после серой линии, и не
    /// являются строками настроек. Mod Diff рисует пять галочек из окна настроек RWLayout.
    /// Communicable Diseases рисует галочку иммунитета, серую линию и ползунок распространения
    /// на следующей строке. Исходное окно ставит этот ползунок на нижнюю половину и пишет файл
    /// настроек каждый кадр; эта отрисовка так не делает. Nice Plants Menu, Non Uno Pinata,
    /// Research Tree SK, RWLayout, Snap Out! и ZiTools используют те же строки. Non Uno Pinata
    /// ставит «Когда кремируют», «Когда сражен» и «Когда убит» по центру. Галочка правил
    /// раздевания при разделке - отдельная настройка и стоит под строкой снаряжения на трупе,
    /// а её дополнительные строки остаются при ней. Research Tree и ZiTools ставят ползунок
    /// справа в строке. Под каждым из этих пунктов настроек есть серая линия, включая последний
    /// пункт и пункт перед заголовком по центру. RWLayout оставляет строку про перенос примеров
    /// подписью, на одну строку ниже последней галочки, без серой линии под этой подписью.
    /// Подписи Allow Tool занимают ширину рядом с элементом, поэтому строка, которой хватает
    /// места, не переносится.
    /// </summary>
    public static class KebabStyleModSettingsFeatures
    {
        public const string WorkTabPackageId = "Fluffy.WorkTab";
        public const string WorkTabVersion = "1.7.0";
        public const string LocksPackageId = "avius.locks";
        public const string LocksVersion = "3.1.2";
        public const string NumbersPackageId = "Mehni.Numbers";
        public const string NumbersVersion = "1.1.0.0";
        public const string WhatsMissingPackageId = "Revolus.WhatsMissing";
        public const string WhatsMissingVersion = "2020.4.25.1";
        public const string UsefulMarksPackageId = "Andromeda.UsefulMarks";
        public const string UsefulMarksVersion = "3b38642940a8";
        public const string AdaptiveStoragePackageId = "adaptive.storage.framework";
        public const string AdaptiveStorageVersion = "1.2.4.0";
        public const string AlienRacePackageId = "erdelf.HumanoidAlienRaces";
        public const string AlienRaceVersion = "1.0.0.0";
        public const string AllowToolPackageId = "UnlimitedHugs.AllowTool";
        public const string AllowToolVersion = "3.14.0";
        public const string AndroidsPackageId = "ChJees.Androids";
        public const string AndroidsVersion = "1.0.0.0";
        public const string AnimalTabPackageId = "Fluffy.AnimalTab";
        public const string AnimalTabVersion = "1.0.0.0";
        public const string AnimalControlsPackageId = "avilmask.AnimalControls";
        public const string AnimalControlsVersion = "1.0.0.0";
        public const string AnimalsAreFunPackageId = "ColossalFossil.AnimalsAreFunContinued";
        public const string AnimalsAreFunVersion = "1.6.5";
        public const string AnimalsLogicPackageId = "Oblitus.AnimalsLogic";
        public const string AnimalsLogicVersion = "1.0.9839.25317";
        public const string EnergyTabPackageId = "glucocorticoid.energytab";
        public const string EnergyTabVersion = "1.0.0.0";
        public const string ModDiffPackageId = "name.krypt.rimworld.moddiff";
        public const string ModDiffVersion = "1.0.0.0";
        public const string MendingPackageId = "notfood.MendAndRecycle";
        public const string MendingVersion = "1eacac83d427";
        public const string PrepareLandingPackageId = "m00nl1ght.UnofficialUpdates.PrepareLanding";
        public const string PrepareLandingVersion = "1.6.1";
        public const string CommunicableDiseasesPackageId = "skyarkhangel.HSK";
        public const string CommunicableDiseasesVersion = "1.0.0.0";
        public const string NicePlantsPackageId = "Andromeda.NicePlantsMenu";
        public const string NicePlantsVersion = "1.7.0.0";
        public const string NonUnoPinataPackageId = "avilmask.NonUnoPinata";
        public const string NonUnoPinataVersion = "1.0.0.0";
        public const string ResearchTreePackageId = "qwerty19106.researchtreesk";
        public const string ResearchTreeVersion = "3.17.533";
        public const string RWLayoutPackageId = "name.krypt.rimworld.rwlayout.alpha2";
        public const string RWLayoutVersion = "1.0.0.0";
        public const string SnapOutPackageId = "weilbyte.snapout";
        public const string SnapOutVersion = "0.9.1";
        public const string ZiToolsPackageId = "maxzicode.dws.zitools";
        public const string ZiToolsVersion = "1.10.0.0";
        const string AllowToolModId = "AllowTool";
        const float AllowToolWideControlWidth = 260f;

        const float RowHeight = 32f;
        const float RowGap = 2f;
        const float NumericFieldHeight = 24f;
        const float NumericFieldWidthFraction = 0.25f;
        const float SliderHeight = 22f;
        static readonly Color SeparatorColor = new Color(0.55f, 0.55f, 0.55f, 0.8f);

        static bool workTabReady;
        static bool locksReady;
        static bool numbersReady;
        static bool whatsMissingReady;
        static bool usefulMarksReady;
        static bool adaptiveStorageReady;
        static bool alienRaceReady;
        static bool allowToolReady;
        static bool androidsReady;
        static bool animalTabReady;
        static bool animalControlsReady;
        static bool animalsAreFunReady;
        static bool animalsLogicReady;
        static bool energyTabReady;
        static bool modDiffReady;
        static bool mendingReady;
        static bool prepareLandingReady;
        static bool communicableDiseasesReady;
        static bool nicePlantsReady;
        static bool nonUnoPinataReady;
        static bool researchTreeReady;
        static bool rwLayoutReady;
        static bool snapOutReady;
        static bool ziToolsReady;
        static bool workTabDrawFailed;
        static bool locksDrawFailed;
        static bool numbersDrawFailed;
        static bool whatsMissingDrawFailed;
        static bool usefulMarksDrawFailed;
        static bool adaptiveStorageDrawFailed;
        static bool alienRaceDrawFailed;
        static bool allowToolDrawFailed;
        static bool androidsDrawFailed;
        static bool animalTabDrawFailed;
        static bool animalControlsDrawFailed;
        static bool animalsAreFunDrawFailed;
        static bool animalsLogicDrawFailed;
        static bool energyTabDrawFailed;
        static bool modDiffDrawFailed;
        static bool mendingDrawFailed;
        static bool prepareLandingDrawFailed;
        static bool communicableDiseasesDrawFailed;
        static bool nicePlantsDrawFailed;
        static bool nonUnoPinataDrawFailed;
        static bool researchTreeDrawFailed;
        static bool rwLayoutDrawFailed;
        static bool snapOutDrawFailed;
        static bool ziToolsDrawFailed;

        static Type workTabSettingsType;
        static FieldInfo workTabMaxPriority;
        static FieldInfo workTabDefaultPriority;
        static FieldInfo workTabTwentyFour;
        static FieldInfo workTabDisableScroll;
        static FieldInfo workTabHighlight;
        static FieldInfo workTabMaxBuffer;
        static FieldInfo workTabDefaultBuffer;
        static FieldInfo workTabHeaderOrientation;
        static MethodInfo workTabRadio;
        static MethodInfo workTabInclinedSlider;
        static FieldInfo headerPreviewSize;
        static Type headerOrientationType;

        static Type locksSettingsType;
        static FieldInfo locksChildAge;
        static FieldInfo locksPrisonBreak;
        static FieldInfo locksSlaveRebel;
        static FieldInfo locksAlwaysPens;
        static FieldInfo locksAnomalies;
        static FieldInfo locksDebug;

        static Type numbersModType;
        static FieldInfo numbersShowMore;
        static FieldInfo numbersHideWildlife;
        static FieldInfo numbersHideAnimals;
        static FieldInfo numbersClickSelect;
        static FieldInfo numbersHighlight;
        static FieldInfo numbersTinyFont;
        static FieldInfo numbersWildMen;
        static FieldInfo numbersMaxHeight;
        static MethodInfo numbersDrawReset;
        static MethodInfo numbersDrawStored;

        static Type whatsMissingSettingsType;
        static FieldInfo whatsMissingHideZero;
        static FieldInfo whatsMissingMaxWidth;
        static FieldInfo whatsMissingWidthBuffer;

        static Type usefulMarksSettingsType;
        static FieldInfo usefulDrawBar;
        static FieldInfo usefulDrawWorld;
        static FieldInfo usefulDrawTitles;
        static FieldInfo usefulAllowNonHumans;
        static FieldInfo usefulAlwaysShowName;
        static FieldInfo usefulShadow;
        static FieldInfo usefulIconSize;
        static FieldInfo usefulUpdateRate;
        static FieldInfo usefulBottomMarks;
        static FieldInfo usefulWeaponOffset;
        static FieldInfo usefulHideGenes;
        static MethodInfo usefulAssetsReload;

        static Type adaptiveStorageSettingsType;
        static FieldInfo asfContentsTabTypeName;
        static FieldInfo asfContentLabelStyleName;
        static FieldInfo asfAutomaticallyOpen;
        static FieldInfo asfHideZoomed;
        static FieldInfo asfHideMouseOver;
        static FieldInfo asfZoomLevel;
        static FieldInfo asfZoomSteps;
        static PropertyInfo asfKnownTabs;
        static PropertyInfo asfContentsTabType;
        static PropertyInfo asfContentLabelStyle;
        static MethodInfo asfSetLabelStyle;
        static MethodInfo asfZoomValue;
        static Type asfLabelStyleDefType;
        static Vector2 adaptiveStorageScroll;
        static float adaptiveStorageScrollHeight = 400f;

        static Type alienRaceModType;
        static FieldInfo alienRaceSettingsField;
        static FieldInfo alienRaceTextureLogs;
        static FieldInfo alienRaceRandomize;

        static Type allowToolDialogType;
        static FieldInfo allowToolPackField;
        static FieldInfo allowToolHandlesField;
        static FieldInfo allowToolScrollField;
        static FieldInfo allowToolHeightField;
        static FieldInfo allowToolClosingField;
        static PropertyInfo allowToolPackId;
        static PropertyInfo allowToolPackName;
        static PropertyInfo allowToolPackMenu;
        static PropertyInfo allowToolHandleTitle;
        static PropertyInfo allowToolHandleDescription;
        static PropertyInfo allowToolHandleString;
        static PropertyInfo allowToolHandleValueType;
        static PropertyInfo allowToolHandleVisible;
        static PropertyInfo allowToolHandleCustom;
        static PropertyInfo allowToolHandleCustomFull;
        static PropertyInfo allowToolHandleNeverVisible;
        static PropertyInfo allowToolHandleCanReset;
        static PropertyInfo allowToolHandleUnsaved;
        static PropertyInfo allowToolHandleSpinner;
        static PropertyInfo allowToolHandleValidator;
        static PropertyInfo allowToolHandleMenu;
        static PropertyInfo allowToolHandleOrder;
        static MethodInfo allowToolHandleReset;
        static MethodInfo allowToolHandleHasDefault;
        static MethodInfo allowToolHoverMenu;
        static MethodInfo allowToolHoverButton;
        static MethodInfo allowToolContextMenu;
        static readonly Dictionary<object, AllowToolInput> allowToolInputs =
            new Dictionary<object, AllowToolInput>();

        static Type androidsModType;
        static FieldInfo androidsRadiusBuffer;
        static Type androidsSettingsType;
        static FieldInfo androidsEyeGlow;
        static FieldInfo androidsExplode;
        static FieldInfo androidsRadius;
        static FieldInfo androidsCompat;
        static FieldInfo androidsDetonate;
        static FieldInfo androidsWear;
        static FieldInfo androidsWearQuadrum;

        static Type animalTabControllerType;
        static PropertyInfo animalTabSettingsProperty;
        static FieldInfo animalTabHighContrast;

        static Type animalControlsSettingsType;
        static FieldInfo animalControlsFeedPlants;
        static FieldInfo animalControlsPreferCorpses;
        static FieldInfo animalControlsPayAttention;
        static FieldInfo animalControlsNutrition;
        static Type animalControlsRestrictionsType;
        static MethodInfo animalControlsDefaultsMenu;

        static Type animalsAreFunModType;
        static FieldInfo animalsAreFunScroll;
        static FieldInfo animalsAreFunScrollRegion;
        static Type animalsAreFunSettingsType;
        static FieldInfo aafMustBeCute;
        static FieldInfo aafAllowExotic;
        static FieldInfo aafAllowCross;
        static FieldInfo aafAllowNonColonist;
        static FieldInfo aafMinConsciousness;
        static FieldInfo aafMinMoving;
        static FieldInfo aafMaxBodySize;
        static FieldInfo aafMaxBodySizeRange;
        static FieldInfo aafMaxWildness;
        static FieldInfo aafBondedPreference;
        static FieldInfo aafBondedMustBeCute;
        static FieldInfo aafAllowHumanLike;
        static FieldInfo aafShowDebug;
        static FieldInfo aafCacheTimeout;
        static FieldInfo aafCacheTimeoutMin;
        static FieldInfo aafCacheTimeoutMax;
        static FieldInfo aafMaxDistance;
        static FieldInfo aafMaxDistanceMin;
        static FieldInfo aafMaxDistanceMax;
        static MethodInfo aafReset;

        static Type animalsLogicSettingsType;
        static FieldInfo alPreventEating;
        static FieldInfo alHostilePredators;
        static FieldInfo alTastesLikeChicken;
        static FieldInfo alShearCorpses;
        static FieldInfo alMedicalAlerts;
        static FieldInfo alTradeTags;
        static FieldInfo alUseDispenser;
        static FieldInfo alAlwaysShowRelations;
        static FieldInfo alTamingAge;
        static FieldInfo alComeWhenCalled;
        static FieldInfo alPlayWithAnimals;
        static FieldInfo alExtraStats;
        static FieldInfo alHuntingSpree;
        static FieldInfo alHuntingFrequency;
        static FieldInfo alWildnessThreshold;
        static FieldInfo alTrainingDecay;
        static FieldInfo alHaulMtb;
        static FieldInfo alToxicRot;
        static Vector2 animalsLogicScroll;
        static float animalsLogicScrollHeight = 800f;

        static Type energyTabModType;
        static Type energyTabSettingsType;
        static FieldInfo energyTabEnableUpdates;
        static FieldInfo energyTabCombineMaxes;
        static FieldInfo energyTabChartsRate;
        static FieldInfo energyTabDefsRate;
        static FieldInfo energyTabBrightness;

        static Type modDiffModType;
        static Type modDiffDrawType;
        static PropertyInfo modDiffSettingsProperty;
        static PropertyInfo modDiffCommitInfo;
        static Type modDiffSettingsType;
        static FieldInfo modDiffIgnoreSelf;
        static FieldInfo modDiffSteamSame;
        static FieldInfo modDiffSelfPreservation;
        static FieldInfo modDiffUse14Style;
        static FieldInfo modDiffAltPalette;

        static Type mendingModType;
        static Type mendingSettingsType;
        static FieldInfo mendingProgressive;
        static FieldInfo mendingSkillBonus;
        static FieldInfo mendingDecreaseQuality;
        static FieldInfo mendingRemoveDebuff;

        static Type prepareLandingModType;
        static PropertyInfo prepareLandingOptions;
        static Type prepareLandingOptionsType;
        static FieldInfo prepareLandingDisableWorld;
        static FieldInfo prepareLandingDisablePercent;

        static FieldInfo communicableSettings;
        static FieldInfo communicableImmune;
        static FieldInfo communicableRate;

        static FieldInfo nicePlantsCount;
        static FieldInfo nicePlantsSplit;
        static FieldInfo nicePlantsIcons;
        static FieldInfo nicePlantsAllInfo;
        static FieldInfo nicePlantsResize;
        static FieldInfo nicePlantsWindowSize;
        static FieldInfo nicePlantsEnableMod;
        static MethodInfo nicePlantsInDev;

        static FieldInfo pinataCorpseEquipment;
        static FieldInfo pinataCremateNonburnable;
        static FieldInfo pinataApparel;
        static FieldInfo pinataUntainted;
        static FieldInfo pinataEquipment;
        static FieldInfo pinataSmeltable;
        static FieldInfo pinataInventory;
        static FieldInfo pinataButcher;
        static FieldInfo pinataCremateNonburnableButcher;
        static FieldInfo pinataApparelButcher;
        static FieldInfo pinataUntaintedButcher;
        static FieldInfo pinataEquipmentButcher;
        static FieldInfo pinataSmeltableButcher;
        static FieldInfo pinataInventoryButcher;
        static FieldInfo pinataPlayerDownedEquipment;
        static FieldInfo pinataPlayerDownedInventory;
        static FieldInfo pinataOtherDownedEquipment;
        static FieldInfo pinataOtherDownedInventory;
        static FieldInfo pinataPlayerKilledEquipment;
        static FieldInfo pinataPlayerKilledInventory;
        static FieldInfo pinataOtherKilledEquipment;
        static FieldInfo pinataOtherKilledInventory;
        static Vector2 pinataScroll;
        static float pinataScrollHeight;

        static PropertyInfo researchSettings;
        static FieldInfo researchScrollbars;
        static FieldInfo researchCheckmark;
        static FieldInfo researchSparks;
        static FieldInfo researchFlash;
        static FieldInfo researchDim;
        static FieldInfo researchCombine;
        static FieldInfo researchClassic;
        static FieldInfo researchDebug;
        static FieldInfo researchMerge;
        static FieldInfo researchAutoresolve;
        static FieldInfo researchDisplacement;

        static Type rwLayoutModType;
        static PropertyInfo rwLayoutSettings;
        static MethodInfo rwLayoutDebugChanged;
        static FieldInfo rwLayoutDebug;
        static FieldInfo rwLayoutPatchLog;
        static FieldInfo rwLayoutPatchResize;
        static FieldInfo rwLayoutPatchXml;
        static FieldInfo rwLayoutDock;
        static PropertyInfo rwLayoutVerbose;
        static PropertyInfo rwLayoutPatchAssemblies;

        static FieldInfo snapSettings;
        static FieldInfo snapMessages;
        static FieldInfo snapCatharsis;
        static FieldInfo snapAggro;
        static FieldInfo snapPrisoners;
        static FieldInfo snapTraders;
        static FieldInfo snapAdvanced;
        static FieldInfo snapNegMult;
        static FieldInfo snapOpnMult;
        static FieldInfo snapCap;
        static FieldInfo snapStun;
        static FieldInfo snapCalm;
        static FieldInfo snapCooldown;
        static FieldInfo snapDebug;
        static FieldInfo snapAlways;
        static Vector2 snapScroll;
        static float snapScrollHeight;

        static PropertyInfo ziToolsSettings;
        static FieldInfo ziToolsReplace;
        static FieldInfo ziToolsArrows;
        static FieldInfo ziToolsOffscreen;
        static FieldInfo ziToolsMaxArrows;

        /// <summary>
        /// Prepares every target, then veils a row when that mod is absent, the version
        /// differs, or a draw member is missing. When no target matches, the header is veiled too.
        /// This runs before Apply, so an unprepared flag would veil a matching mod.
        ///
        /// Готовит каждую цель, затем затемняет строку, если мода нет, версия другая или
        /// пропал член отрисовки. Если не совпала ни одна цель, затемняется и заголовок.
        /// Этот вызов идёт до Apply, поэтому неподготовленный флаг затемнил бы совпавший мод.
        /// </summary>
        public static void NoteIfMissing()
        {
            workTabReady = TryPrepareWorkTab();
            locksReady = TryPrepareLocks();
            numbersReady = TryPrepareNumbers();
            whatsMissingReady = TryPrepareWhatsMissing();
            usefulMarksReady = TryPrepareUsefulMarks();
            adaptiveStorageReady = TryPrepareAdaptiveStorage();
            alienRaceReady = TryPrepareAlienRace();
            allowToolReady = TryPrepareAllowTool();
            androidsReady = TryPrepareAndroids();
            animalTabReady = TryPrepareAnimalTab();
            animalControlsReady = TryPrepareAnimalControls();
            animalsAreFunReady = TryPrepareAnimalsAreFun();
            animalsLogicReady = TryPrepareAnimalsLogic();
            energyTabReady = TryPrepareEnergyTab();
            modDiffReady = TryPrepareModDiff();
            mendingReady = TryPrepareMending();
            prepareLandingReady = TryPreparePrepareLanding();
            communicableDiseasesReady = TryPrepareCommunicableDiseases();
            nicePlantsReady = TryPrepareNicePlants();
            nonUnoPinataReady = TryPrepareNonUnoPinata();
            researchTreeReady = TryPrepareResearchTree();
            rwLayoutReady = TryPrepareRWLayout();
            snapOutReady = TryPrepareSnapOut();
            ziToolsReady = TryPrepareZiTools();
            if (!AnyDesignReady())
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.KebabStyleModSettings,
                    "Kebab Style Mod Settings",
                    "no mod settings window matched.");
            }

            NoteTarget(
                FeatureAvailability.KebabStyleWorkTab,
                "Kebab Style Work Tab",
                WorkTabPackageId,
                WorkTabVersion,
                "WorkTab.Settings",
                "DoWindowContents",
                workTabReady);
            NoteTarget(
                FeatureAvailability.KebabStyleLocks,
                "Kebab Style Locks",
                LocksPackageId,
                LocksVersion,
                "Locks.Options.LocksMod",
                "DoSettingsWindowContents",
                locksReady);
            NoteTarget(
                FeatureAvailability.KebabStyleNumbers,
                "Kebab Style Numbers",
                NumbersPackageId,
                NumbersVersion,
                "Numbers.Numbers",
                "DoSettingsWindowContents",
                numbersReady);
            NoteTarget(
                FeatureAvailability.KebabStyleWhatsMissing,
                "Kebab Style Whats Missing",
                WhatsMissingPackageId,
                WhatsMissingVersion,
                "Revolus.WhatsMissing.Settings",
                "DoSettingsWindowContents",
                whatsMissingReady);
            NoteTarget(
                FeatureAvailability.KebabStyleUsefulMarks,
                "Kebab Style UsefulMarks",
                UsefulMarksPackageId,
                UsefulMarksVersion,
                "UsefulMarks.Settings",
                "DoWindowContents",
                usefulMarksReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAdaptiveStorage,
                "Kebab Style Adaptive Storage Framework",
                AdaptiveStoragePackageId,
                AdaptiveStorageVersion,
                "AdaptiveStorage.AdaptiveStorageFrameworkSettings",
                "DoSettingsWindowContents",
                adaptiveStorageReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAlienRace,
                "Kebab Style Alien Race",
                AlienRacePackageId,
                AlienRaceVersion,
                "AlienRace.AlienRaceMod",
                "DoSettingsWindowContents",
                alienRaceReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAllowTool,
                "Kebab Style Allow Tool",
                AllowToolPackageId,
                AllowToolVersion,
                "AllowTool.ModSettingsHandler",
                "PrepareSettingsHandles",
                allowToolReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAndroids,
                "Kebab Style Androids",
                AndroidsPackageId,
                AndroidsVersion,
                "Androids.Integration.Androids",
                "DoSettingsWindowContents",
                androidsReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAnimalTab,
                "Kebab Style Animal Tab",
                AnimalTabPackageId,
                AnimalTabVersion,
                "AnimalTab.Controller",
                "DoSettingsWindowContents",
                animalTabReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAnimalControls,
                "Kebab Style Animal Controls",
                AnimalControlsPackageId,
                AnimalControlsVersion,
                "AnimalControls.Settings",
                "DoSettingsWindowContents",
                animalControlsReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAnimalsAreFun,
                "Kebab Style Animals Are fun",
                AnimalsAreFunPackageId,
                AnimalsAreFunVersion,
                "AnimalsAreFunContinued.AnimalsAreFunContinued",
                "DoSettingsWindowContents",
                animalsAreFunReady);
            NoteTarget(
                FeatureAvailability.KebabStyleAnimalsLogic,
                "Kebab Style AnimalsLogic",
                AnimalsLogicPackageId,
                AnimalsLogicVersion,
                "AnimalsLogic.Settings",
                "DoSettingsWindowContents",
                animalsLogicReady);
            NoteTarget(
                FeatureAvailability.KebabStyleEnergyTab,
                "Kebab Style Energy Tab",
                EnergyTabPackageId,
                EnergyTabVersion,
                "EnergyTab.EnergyTab_Mod",
                "DoSettingsWindowContents",
                energyTabReady);
            NoteTarget(
                FeatureAvailability.KebabStyleModDiff,
                "Kebab Style Mod Diff",
                ModDiffPackageId,
                ModDiffVersion,
                "ModDiff.ModDiff",
                "DoSettingsWindowContents",
                modDiffReady);
            NoteTarget(
                FeatureAvailability.KebabStyleMending,
                "Kebab Style Mending",
                MendingPackageId,
                MendingVersion,
                "Mending.Mending_Mod",
                "DoSettingsWindowContents",
                mendingReady);
            NoteTarget(
                FeatureAvailability.KebabStylePrepareLanding,
                "Kebab Style Prepare Landing",
                PrepareLandingPackageId,
                PrepareLandingVersion,
                "PrepareLanding.PrepareLanding",
                "DoSettingsWindowContents",
                prepareLandingReady);
            NoteTarget(
                FeatureAvailability.KebabStyleCommunicableDiseases,
                "Kebab Style Communicable Diseases",
                CommunicableDiseasesPackageId,
                CommunicableDiseasesVersion,
                "CommunicableDiseases.CommunicableDiseases",
                "DoSettingsWindowContents",
                communicableDiseasesReady);
            NoteTarget(
                FeatureAvailability.KebabStyleNicePlants,
                "Kebab Style Nice Plants Menu",
                NicePlantsPackageId,
                NicePlantsVersion,
                "NicePlantsMenu.NicePlantsMenuMod",
                "DoSettingsWindowContents",
                nicePlantsReady);
            NoteTarget(
                FeatureAvailability.KebabStyleNonUnoPinata,
                "Kebab Style Non Uno Pinata",
                NonUnoPinataPackageId,
                NonUnoPinataVersion,
                "NonUnoPinata.NonUnoPinata",
                "DoSettingsWindowContents",
                nonUnoPinataReady);
            NoteTarget(
                FeatureAvailability.KebabStyleResearchTree,
                "Kebab Style Research Tree SK",
                ResearchTreePackageId,
                ResearchTreeVersion,
                "ResearchTreeSK.ResearchTreeMod",
                "DoSettingsWindowContents",
                researchTreeReady);
            NoteTarget(
                FeatureAvailability.KebabStyleRWLayout,
                "Kebab Style RWLayout",
                RWLayoutPackageId,
                RWLayoutVersion,
                "RWLayoutMod.RWLayoutMod",
                "DoSettingsWindowContents",
                rwLayoutReady);
            NoteTarget(
                FeatureAvailability.KebabStyleSnapOut,
                "Kebab Style Snap Out",
                SnapOutPackageId,
                SnapOutVersion,
                "SnapOut.SOMod",
                "DoSettingsWindowContents",
                snapOutReady);
            NoteTarget(
                FeatureAvailability.KebabStyleZiTools,
                "Kebab Style ZiTools",
                ZiToolsPackageId,
                ZiToolsVersion,
                "ZiTools.ZiToolsMod",
                "DoSettingsWindowContents",
                ziToolsReady);
        }

        /// <summary>
        /// Installs a settings-draw prefix for each target whose package id, version, and
        /// members still match. A mismatch leaves that mod's own window unchanged.
        ///
        /// Ставит prefix отрисовки настроек для каждой цели, у которой совпали package id,
        /// версия и члены. Несовпадение оставляет собственное окно этого мода без изменений.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            workTabReady = TryPrepareWorkTab();
            locksReady = TryPrepareLocks();
            numbersReady = TryPrepareNumbers();
            whatsMissingReady = TryPrepareWhatsMissing();
            usefulMarksReady = TryPrepareUsefulMarks();
            adaptiveStorageReady = TryPrepareAdaptiveStorage();
            alienRaceReady = TryPrepareAlienRace();
            allowToolReady = TryPrepareAllowTool();
            androidsReady = TryPrepareAndroids();
            animalTabReady = TryPrepareAnimalTab();
            animalControlsReady = TryPrepareAnimalControls();
            animalsAreFunReady = TryPrepareAnimalsAreFun();
            animalsLogicReady = TryPrepareAnimalsLogic();
            energyTabReady = TryPrepareEnergyTab();
            modDiffReady = TryPrepareModDiff();
            mendingReady = TryPrepareMending();
            prepareLandingReady = TryPreparePrepareLanding();
            communicableDiseasesReady = TryPrepareCommunicableDiseases();
            nicePlantsReady = TryPrepareNicePlants();
            nonUnoPinataReady = TryPrepareNonUnoPinata();
            researchTreeReady = TryPrepareResearchTree();
            rwLayoutReady = TryPrepareRWLayout();
            snapOutReady = TryPrepareSnapOut();
            ziToolsReady = TryPrepareZiTools();
            NoteIfMissing();

            PatchIfReady(harmony, workTabReady, workTabSettingsType, "DoWindowContents",
                nameof(WorkTab_DoWindowContents));
            PatchIfReady(harmony, locksReady, AccessTools.TypeByName("Locks.Options.LocksMod"),
                "DoSettingsWindowContents", nameof(Locks_DoSettingsWindowContents));
            PatchIfReady(harmony, numbersReady, numbersModType, "DoSettingsWindowContents",
                nameof(Numbers_DoSettingsWindowContents));
            PatchIfReady(harmony, whatsMissingReady, whatsMissingSettingsType,
                "DoSettingsWindowContents", nameof(WhatsMissing_DoSettingsWindowContents));
            PatchIfReady(harmony, usefulMarksReady, usefulMarksSettingsType, "DoWindowContents",
                nameof(UsefulMarks_DoWindowContents));
            PatchIfReady(harmony, adaptiveStorageReady, adaptiveStorageSettingsType,
                "DoSettingsWindowContents", nameof(AdaptiveStorage_DoSettingsWindowContents));
            PatchIfReady(harmony, alienRaceReady, alienRaceModType, "DoSettingsWindowContents",
                nameof(AlienRace_DoSettingsWindowContents));
            PatchIfReady(harmony, allowToolReady, allowToolDialogType, "DoWindowContents",
                nameof(AllowTool_DoWindowContents));
            PatchIfReady(harmony, androidsReady, androidsModType, "DoSettingsWindowContents",
                nameof(Androids_DoSettingsWindowContents));
            PatchIfReady(harmony, animalTabReady, animalTabControllerType, "DoSettingsWindowContents",
                nameof(AnimalTab_DoSettingsWindowContents));
            PatchIfReady(harmony, animalControlsReady, AccessTools.TypeByName("AnimalControls.AnimalControls"),
                "DoSettingsWindowContents", nameof(AnimalControls_DoSettingsWindowContents));
            PatchIfReady(harmony, animalsAreFunReady, animalsAreFunModType, "DoSettingsWindowContents",
                nameof(AnimalsAreFun_DoSettingsWindowContents));
            PatchIfReady(harmony, animalsLogicReady, AccessTools.TypeByName("AnimalsLogic.AnimalsLogic"),
                "DoSettingsWindowContents", nameof(AnimalsLogic_DoSettingsWindowContents));
            PatchIfReady(harmony, energyTabReady, energyTabModType, "DoSettingsWindowContents",
                nameof(EnergyTab_DoSettingsWindowContents));
            PatchIfReady(harmony, modDiffReady, modDiffDrawType, "DoSettingsWindowContents",
                nameof(ModDiff_DoSettingsWindowContents));
            PatchIfReady(harmony, mendingReady, mendingModType, "DoSettingsWindowContents",
                nameof(Mending_DoSettingsWindowContents));
            PatchIfReady(harmony, prepareLandingReady, prepareLandingModType, "DoSettingsWindowContents",
                nameof(PrepareLanding_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                communicableDiseasesReady,
                AccessTools.TypeByName("CommunicableDiseases.CommunicableDiseases"),
                "DoSettingsWindowContents",
                nameof(CommunicableDiseases_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                nicePlantsReady,
                AccessTools.TypeByName("NicePlantsMenu.NicePlantsMenuMod"),
                "DoSettingsWindowContents",
                nameof(NicePlants_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                nonUnoPinataReady,
                AccessTools.TypeByName("NonUnoPinata.NonUnoPinata"),
                "DoSettingsWindowContents",
                nameof(NonUnoPinata_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                researchTreeReady,
                AccessTools.TypeByName("ResearchTreeSK.ResearchTreeMod"),
                "DoSettingsWindowContents",
                nameof(ResearchTree_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                rwLayoutReady,
                AccessTools.TypeByName("RWLayout.alpha2.CMod"),
                "DoSettingsWindowContents",
                nameof(RWLayout_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                snapOutReady,
                AccessTools.TypeByName("SnapOut.SOMod"),
                "DoSettingsWindowContents",
                nameof(SnapOut_DoSettingsWindowContents));
            PatchIfReady(
                harmony,
                ziToolsReady,
                AccessTools.TypeByName("ZiTools.ZiToolsMod"),
                "DoSettingsWindowContents",
                nameof(ZiTools_DoSettingsWindowContents));
        }

        public static bool WorkTabAvailable()
        {
            return workTabReady && !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleWorkTab);
        }

        public static bool LocksAvailable()
        {
            return locksReady && !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleLocks);
        }

        public static bool NumbersAvailable()
        {
            return numbersReady && !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleNumbers);
        }

        public static bool WhatsMissingAvailable()
        {
            return whatsMissingReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleWhatsMissing);
        }

        public static bool UsefulMarksAvailable()
        {
            return usefulMarksReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleUsefulMarks);
        }

        public static bool AdaptiveStorageAvailable()
        {
            return adaptiveStorageReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAdaptiveStorage);
        }

        public static bool AlienRaceAvailable()
        {
            return alienRaceReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAlienRace);
        }

        public static bool AllowToolAvailable()
        {
            return allowToolReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAllowTool);
        }

        public static bool AndroidsAvailable()
        {
            return androidsReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAndroids);
        }

        public static bool AnimalTabAvailable()
        {
            return animalTabReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAnimalTab);
        }

        public static bool AnimalControlsAvailable()
        {
            return animalControlsReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAnimalControls);
        }

        public static bool AnimalsAreFunAvailable()
        {
            return animalsAreFunReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAnimalsAreFun);
        }

        public static bool AnimalsLogicAvailable()
        {
            return animalsLogicReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleAnimalsLogic);
        }

        public static bool EnergyTabAvailable()
        {
            return energyTabReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleEnergyTab);
        }

        public static bool ModDiffAvailable()
        {
            return modDiffReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleModDiff);
        }

        public static bool MendingAvailable()
        {
            return mendingReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleMending);
        }

        public static bool PrepareLandingAvailable()
        {
            return prepareLandingReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStylePrepareLanding);
        }

        public static bool CommunicableDiseasesAvailable()
        {
            return communicableDiseasesReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleCommunicableDiseases);
        }

        public static bool NicePlantsAvailable()
        {
            return nicePlantsReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleNicePlants);
        }

        public static bool NonUnoPinataAvailable()
        {
            return nonUnoPinataReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleNonUnoPinata);
        }

        public static bool ResearchTreeAvailable()
        {
            return researchTreeReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleResearchTree);
        }

        public static bool RWLayoutAvailable()
        {
            return rwLayoutReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleRWLayout);
        }

        public static bool SnapOutAvailable()
        {
            return snapOutReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleSnapOut);
        }

        public static bool ZiToolsAvailable()
        {
            return ziToolsReady &&
                !FeatureAvailability.IsBlocked(FeatureAvailability.KebabStyleZiTools);
        }

        /// <summary>
        /// Skips the original Work Tab settings draw. A postfix cannot add separators or
        /// resize fields after those controls are already on screen.
        ///
        /// Пропускает исходную отрисовку настроек Work Tab. Postfix не может добавить
        /// разделители или изменить размер полей после того, как элементы уже на экране.
        /// </summary>
        public static bool WorkTab_DoWindowContents(Rect rect)
        {
            if (!KebabTweaksSettings.IsKebabStyleWorkTabEnabled() || workTabDrawFailed)
            {
                return true;
            }

            try
            {
                DrawWorkTab(rect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Work Tab", ex, ref workTabDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Locks settings draw so the child-age slider can sit on a
        /// kebab limits row. A postfix cannot resize a slider that was already drawn.
        ///
        /// Пропускает исходную отрисовку настроек Locks, чтобы ползунок возраста детей
        /// встал в строку kebab limits. Postfix не может изменить размер уже нарисованного ползунка.
        /// </summary>
        public static bool Locks_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleLocksEnabled() || locksDrawFailed)
            {
                return true;
            }

            try
            {
                DrawLocks(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Locks", ex, ref locksDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Numbers settings draw, then calls the original reset button
        /// and stored-table list. Those two stay outside the restyled rows.
        ///
        /// Пропускает исходную отрисовку настроек Numbers, затем зовёт исходные кнопку
        /// сброса и список сохранённых таблиц. Эти две части остаются вне новых строк.
        /// </summary>
        public static bool Numbers_DoSettingsWindowContents(object __instance, Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleNumbersEnabled() || numbersDrawFailed)
            {
                return true;
            }

            try
            {
                DrawNumbers(__instance, inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Numbers", ex, ref numbersDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original What's Missing settings draw so the width field uses the
        /// kebab tweaks numeric field size.
        ///
        /// Пропускает исходную отрисовку настроек What's Missing, чтобы поле ширины
        /// получило размер числового поля kebab tweaks.
        /// </summary>
        public static bool WhatsMissing_DoSettingsWindowContents(object __instance, Rect rect)
        {
            if (!KebabTweaksSettings.IsKebabStyleWhatsMissingEnabled() || whatsMissingDrawFailed)
            {
                return true;
            }

            try
            {
                DrawWhatsMissing(__instance, rect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("What's Missing", ex, ref whatsMissingDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Useful Marks settings draw. The gray note about text under
        /// a pawn name stays its own row: it points at the bio nickname menu, not at the
        /// colonist-bar text checkbox.
        ///
        /// Пропускает исходную отрисовку настроек Useful Marks. Серая заметка про текст
        /// под именем пешки остаётся своей строкой: она указывает на меню псевдонима во
        /// вкладке био, а не на галочку текста на панели колонистов.
        /// </summary>
        public static bool UsefulMarks_DoWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleUsefulMarksEnabled() || usefulMarksDrawFailed)
            {
                return true;
            }

            try
            {
                DrawUsefulMarks(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Useful Marks", ex, ref usefulMarksDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Adaptive Storage Framework settings draw so the radio rows,
        /// checkboxes, and zoom slider use kebab limits rows.
        ///
        /// Пропускает исходную отрисовку настроек Adaptive Storage Framework, чтобы строки
        /// выбора, галочки и ползунок масштаба встали в строки kebab limits.
        /// </summary>
        public static bool AdaptiveStorage_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAdaptiveStorageEnabled() || adaptiveStorageDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAdaptiveStorage(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Adaptive Storage Framework", ex, ref adaptiveStorageDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Alien Race settings draw. A postfix cannot add separators after
        /// the two checkboxes are already on screen.
        ///
        /// Пропускает исходную отрисовку настроек Alien Race. Postfix не может добавить
        /// разделители после того, как две галочки уже на экране.
        /// </summary>
        public static bool AlienRace_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAlienRaceEnabled() || alienRaceDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAlienRace(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Alien Race", ex, ref alienRaceDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the HugsLib settings window only when it is showing Allow Tool. Other HugsLib
        /// mods keep their own window. HugsLib stores the pack id as AllowTool, the
        /// ModIdentifier, not the package id. The info and menu buttons still appear only
        /// while the row is hovered. A postfix cannot move those buttons after the original
        /// row is drawn.
        ///
        /// Пропускает окно настроек HugsLib только когда оно показывает Allow Tool. Другие
        /// моды HugsLib оставляют своё окно. HugsLib хранит id пакета как AllowTool, это
        /// ModIdentifier, а не package id. Кнопки сведений и меню по-прежнему видны только
        /// при наведении на пункт. Postfix не может сдвинуть эти кнопки после исходной строки.
        /// </summary>
        public static bool AllowTool_DoWindowContents(object __instance, Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAllowToolEnabled() || allowToolDrawFailed ||
                !IsAllowToolPack(__instance))
            {
                return true;
            }

            try
            {
                DrawAllowTool(__instance, inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Allow Tool", ex, ref allowToolDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Androids settings draw so the explosion radius field uses the
        /// kebab tweaks numeric field size.
        ///
        /// Пропускает исходную отрисовку настроек Androids, чтобы поле радиуса взрыва
        /// получило размер числового поля kebab tweaks.
        /// </summary>
        public static bool Androids_DoSettingsWindowContents(object __instance, Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAndroidsEnabled() || androidsDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAndroids(__instance, inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Androids", ex, ref androidsDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Animal Tab settings draw. A postfix cannot add a separator after
        /// the checkbox is already on screen.
        ///
        /// Пропускает исходную отрисовку настроек Animal Tab. Postfix не может добавить
        /// разделитель после того, как галочка уже на экране.
        /// </summary>
        public static bool AnimalTab_DoSettingsWindowContents(Rect canvas)
        {
            if (!KebabTweaksSettings.IsKebabStyleAnimalTabEnabled() || animalTabDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAnimalTab(canvas);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Animal Tab", ex, ref animalTabDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Animal Controls settings draw so the nutrition slider sits on a
        /// kebab limits row. The defaults menu stays below those rows when the game component
        /// is present. Game has two GetComponent methods, so Type.GetMethod by name throws
        /// AmbiguousMatchException and the original window returns. The generic method on Game
        /// is the one this menu calls.
        ///
        /// Пропускает исходную отрисовку настроек Animal Controls, чтобы ползунок питательности
        /// встал в строку kebab limits. Меню значений по умолчанию остаётся ниже этих строк,
        /// когда компонент игры есть. У Game два метода GetComponent, поэтому Type.GetMethod по
        /// имени бросает AmbiguousMatchException и возвращается исходное окно. Это меню вызывает
        /// обобщённый метод на Game.
        /// </summary>
        public static bool AnimalControls_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAnimalControlsEnabled() || animalControlsDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAnimalControls(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Animal Controls", ex, ref animalControlsDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Animals Are fun settings draw so the sliders use kebab limits
        /// rows. The preference labels stay under that slider, and the cute-animals checkbox
        /// is its own full row.
        ///
        /// Пропускает исходную отрисовку настроек Animals Are fun, чтобы ползунки встали в
        /// строки kebab limits. Подписи предпочтения остаются под этим ползунком, а галочка
        /// про милых животных занимает свою полную строку.
        /// </summary>
        public static bool AnimalsAreFun_DoSettingsWindowContents(object __instance, Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAnimalsAreFunEnabled() || animalsAreFunDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAnimalsAreFun(__instance, inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Animals Are fun", ex, ref animalsAreFunDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original AnimalsLogic settings draw so every slider sits on a kebab
        /// limits row.
        ///
        /// Пропускает исходную отрисовку настроек AnimalsLogic, чтобы каждый ползунок встал
        /// в строку kebab limits.
        /// </summary>
        public static bool AnimalsLogic_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleAnimalsLogicEnabled() || animalsLogicDrawFailed)
            {
                return true;
            }

            try
            {
                DrawAnimalsLogic(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("AnimalsLogic", ex, ref animalsLogicDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Energy Tab settings draw. The reset button stays the original
        /// quarter-width button after the five setting rows.
        ///
        /// Пропускает исходную отрисовку настроек Energy Tab. Кнопка сброса остаётся исходной
        /// кнопкой шириной в четверть после пяти строк настроек.
        /// </summary>
        public static bool EnergyTab_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleEnergyTabEnabled() || energyTabDrawFailed)
            {
                return true;
            }

            try
            {
                DrawEnergyTab(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Energy Tab", ex, ref energyTabDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the RWLayout settings draw only for Mod Diff. Other CMod windows share that
        /// method, so a different instance returns true and keeps its own window.
        ///
        /// Пропускает отрисовку настроек RWLayout только для Mod Diff. Другие окна CMod
        /// делят этот метод, поэтому другой экземпляр возвращает true и оставляет своё окно.
        /// </summary>
        public static bool ModDiff_DoSettingsWindowContents(object __instance, Rect inRect)
        {
            if (__instance == null || modDiffModType == null ||
                !modDiffModType.IsInstanceOfType(__instance) ||
                !KebabTweaksSettings.IsKebabStyleModDiffEnabled() || modDiffDrawFailed)
            {
                return true;
            }

            try
            {
                DrawModDiff(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Mod Diff", ex, ref modDiffDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Mending settings draw. The reset button stays the original
        /// quarter-width button after the four setting rows.
        ///
        /// Пропускает исходную отрисовку настроек Mending. Кнопка сброса остаётся исходной
        /// кнопкой шириной в четверть после четырёх строк настроек.
        /// </summary>
        public static bool Mending_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleMendingEnabled() || mendingDrawFailed)
            {
                return true;
            }

            try
            {
                DrawMending(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Mending", ex, ref mendingDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Prepare Landing settings draw so both checkboxes sit on kebab
        /// limits rows.
        ///
        /// Пропускает исходную отрисовку настроек Prepare Landing, чтобы обе галочки встали
        /// в строки kebab limits.
        /// </summary>
        public static bool PrepareLanding_DoSettingsWindowContents(object __instance, Rect rect)
        {
            if (!KebabTweaksSettings.IsKebabStylePrepareLandingEnabled() || prepareLandingDrawFailed)
            {
                return true;
            }

            try
            {
                DrawPrepareLanding(__instance, rect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Prepare Landing", ex, ref prepareLandingDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the original Communicable Diseases settings draw. That draw places the spread
        /// slider on the bottom half of the window, leaving the gap under the immunity checkbox,
        /// and writes the settings file on every frame. This draw puts the slider on the next
        /// row and leaves saving to the settings window close.
        ///
        /// Пропускает исходную отрисовку настроек Communicable Diseases. Она ставит ползунок
        /// распространения на нижнюю половину окна, оставляя отступ под галочкой иммунитета, и
        /// пишет файл настроек каждый кадр. Эта отрисовка ставит ползунок на следующую строку, а
        /// сохранение оставляет закрытию окна настроек.
        /// </summary>
        public static bool CommunicableDiseases_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleCommunicableDiseasesEnabled() ||
                communicableDiseasesDrawFailed)
            {
                return true;
            }

            try
            {
                DrawCommunicableDiseases(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Communicable Diseases", ex, ref communicableDiseasesDrawFailed);
                return true;
            }
        }

        public static bool NicePlants_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleNicePlantsEnabled() || nicePlantsDrawFailed)
            {
                return true;
            }

            try
            {
                DrawNicePlants(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Nice Plants Menu", ex, ref nicePlantsDrawFailed);
                return true;
            }
        }

        public static bool NonUnoPinata_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleNonUnoPinataEnabled() || nonUnoPinataDrawFailed)
            {
                return true;
            }

            try
            {
                DrawNonUnoPinata(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Non Uno Pinata", ex, ref nonUnoPinataDrawFailed);
                return true;
            }
        }

        public static bool ResearchTree_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleResearchTreeEnabled() || researchTreeDrawFailed)
            {
                return true;
            }

            try
            {
                DrawResearchTree(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Research Tree SK", ex, ref researchTreeDrawFailed);
                return true;
            }
        }

        /// <summary>
        /// Skips the shared CMod settings draw only for RWLayout. Mod Diff and any other CMod
        /// keep their own prefix result.
        ///
        /// Пропускает общую отрисовку настроек CMod только для RWLayout. Mod Diff и любой другой
        /// CMod оставляют свой результат prefix.
        /// </summary>
        public static bool RWLayout_DoSettingsWindowContents(object __instance, Rect inRect)
        {
            if (__instance == null || rwLayoutModType == null ||
                !rwLayoutModType.IsInstanceOfType(__instance) ||
                !KebabTweaksSettings.IsKebabStyleRWLayoutEnabled() || rwLayoutDrawFailed)
            {
                return true;
            }

            try
            {
                DrawRWLayout(__instance, inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("RWLayout", ex, ref rwLayoutDrawFailed);
                return true;
            }
        }

        public static bool SnapOut_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleSnapOutEnabled() || snapOutDrawFailed)
            {
                return true;
            }

            try
            {
                DrawSnapOut(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("Snap Out!", ex, ref snapOutDrawFailed);
                return true;
            }
        }

        public static bool ZiTools_DoSettingsWindowContents(Rect inRect)
        {
            if (!KebabTweaksSettings.IsKebabStyleZiToolsEnabled() || ziToolsDrawFailed)
            {
                return true;
            }

            try
            {
                DrawZiTools(inRect);
                return false;
            }
            catch (Exception ex)
            {
                FailDraw("ZiTools", ex, ref ziToolsDrawFailed);
                return true;
            }
        }

        static bool AnyDesignReady()
        {
            return workTabReady || locksReady || numbersReady || whatsMissingReady
                || usefulMarksReady || adaptiveStorageReady || alienRaceReady || allowToolReady
                || androidsReady || animalTabReady || animalControlsReady || animalsAreFunReady
                || animalsLogicReady || energyTabReady || modDiffReady || mendingReady
                || prepareLandingReady || communicableDiseasesReady || nicePlantsReady
                || nonUnoPinataReady || researchTreeReady || rwLayoutReady || snapOutReady
                || ziToolsReady;
        }

        static void NoteTarget(
            string featureId,
            string featureName,
            string packageId,
            string version,
            string typeName,
            string methodName,
            bool ready)
        {
            if (ready)
            {
                return;
            }

            if (!ModsConfig.IsActive(packageId))
            {
                FeatureAvailability.SkipMissingMods(featureId, featureName, packageId);
                return;
            }

            string actual = ReadLoadedVersion(packageId, typeName);
            if (!string.Equals(actual, version, StringComparison.OrdinalIgnoreCase))
            {
                FeatureAvailability.SkipHandled(
                    featureId,
                    featureName,
                    packageId + " version " + (actual.NullOrEmpty() ? "unknown" : actual) +
                    " is not " + version + ".");
                return;
            }

            Type type = AccessTools.TypeByName(typeName);
            if (type == null || AccessTools.Method(type, methodName) == null)
            {
                FeatureAvailability.SkipHandled(
                    featureId,
                    featureName,
                    typeName + "." + methodName + " is missing.");
                return;
            }

            FeatureAvailability.SkipHandled(
                featureId,
                featureName,
                typeName + " settings members for this version are missing.");
        }

        static void PatchIfReady(
            Harmony harmony,
            bool ready,
            Type type,
            string methodName,
            string prefixName)
        {
            if (!ready || type == null)
            {
                return;
            }

            MethodInfo method = AccessTools.Method(type, methodName);
            if (method == null)
            {
                return;
            }

            harmony.Patch(method, prefix: new HarmonyMethod(typeof(KebabStyleModSettingsFeatures), prefixName));
        }

        static bool TargetMatches(string packageId, string version, string typeName)
        {
            if (!ModsConfig.IsActive(packageId))
            {
                return false;
            }

            string actual = ReadLoadedVersion(packageId, typeName);
            return string.Equals(actual, version, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Reads the version this patch compares. About modVersion wins, then Manifest.xml,
        /// then the settings assembly file version. Useful Marks has none of those, so the
        /// token is the first 12 hex characters of that assembly SHA-256.
        ///
        /// Читает версию, которую сравнивает патч. Сначала modVersion из About, затем
        /// Manifest.xml, затем версия файла сборки настроек. У Useful Marks этого нет,
        /// поэтому метка - первые 12 hex-символов SHA-256 этой сборки.
        /// </summary>
        static string ReadLoadedVersion(string packageId, string typeName)
        {
            ModMetaData meta = ModLister.GetActiveModWithIdentifier(packageId);
            if (meta == null)
            {
                return string.Empty;
            }

            string aboutVersion = ReadAboutModVersion(meta.RootDir.FullName);
            if (!aboutVersion.NullOrEmpty())
            {
                return aboutVersion;
            }

            string manifest = ReadManifestVersion(meta.RootDir.FullName);
            if (!manifest.NullOrEmpty())
            {
                return manifest;
            }

            Type type = AccessTools.TypeByName(typeName);
            string path = AssemblyPath(type, meta.RootDir.FullName);
            if (path.NullOrEmpty() || !File.Exists(path))
            {
                return string.Empty;
            }

            string fileVersion = FileVersionInfo.GetVersionInfo(path).FileVersion;
            if (!fileVersion.NullOrEmpty() && fileVersion != "0.0.0.0")
            {
                return fileVersion.Trim();
            }

            return HashPrefix(path);
        }

        static string AssemblyPath(Type type, string root)
        {
            if (type == null)
            {
                return null;
            }

            string location = type.Assembly.Location;
            if (!location.NullOrEmpty() && File.Exists(location))
            {
                return location;
            }

            if (root.NullOrEmpty() || !Directory.Exists(root))
            {
                return null;
            }

            string[] files = Directory.GetFiles(
                root,
                type.Assembly.GetName().Name + ".dll",
                SearchOption.AllDirectories);
            return files.Length == 0 ? null : files[0];
        }

        static string ReadAboutModVersion(string root)
        {
            string path = Path.Combine(root, "About", "About.xml");
            if (!File.Exists(path))
            {
                return string.Empty;
            }

            string text = File.ReadAllText(path);
            int start = text.IndexOf("<modVersion", StringComparison.OrdinalIgnoreCase);
            if (start < 0)
            {
                return string.Empty;
            }

            int openEnd = text.IndexOf('>', start);
            int end = text.IndexOf("</modVersion>", StringComparison.OrdinalIgnoreCase);
            if (openEnd < 0 || end <= openEnd)
            {
                return string.Empty;
            }

            return text.Substring(openEnd + 1, end - openEnd - 1).Trim();
        }

        static string ReadManifestVersion(string root)
        {
            string[] paths =
            {
                Path.Combine(root, "About", "Manifest.xml"),
                Path.Combine(root, "Manifest.xml"),
            };
            for (int i = 0; i < paths.Length; i++)
            {
                if (!File.Exists(paths[i]))
                {
                    continue;
                }

                string text = File.ReadAllText(paths[i]);
                int start = text.IndexOf("<version>", StringComparison.OrdinalIgnoreCase);
                int end = text.IndexOf("</version>", StringComparison.OrdinalIgnoreCase);
                if (start < 0 || end <= start)
                {
                    continue;
                }

                start += "<version>".Length;
                return text.Substring(start, end - start).Trim();
            }

            return string.Empty;
        }

        static string HashPrefix(string path)
        {
            using (SHA256 sha = SHA256.Create())
            using (FileStream stream = File.OpenRead(path))
            {
                byte[] hash = sha.ComputeHash(stream);
                StringBuilder text = new StringBuilder(12);
                for (int i = 0; i < 6; i++)
                {
                    text.Append(hash[i].ToString("x2"));
                }

                return text.ToString();
            }
        }

        static bool TryPrepareWorkTab()
        {
            if (!TargetMatches(WorkTabPackageId, WorkTabVersion, "WorkTab.Settings"))
            {
                return false;
            }

            workTabSettingsType = AccessTools.TypeByName("WorkTab.Settings");
            headerOrientationType = AccessTools.TypeByName("WorkTab.HeaderOrientation");
            Type previewType = AccessTools.TypeByName("WorkTab.HeaderPreview");
            if (workTabSettingsType == null || headerOrientationType == null || previewType == null)
            {
                return false;
            }

            workTabMaxPriority = AccessTools.Field(workTabSettingsType, "maxPriority");
            workTabDefaultPriority = AccessTools.Field(workTabSettingsType, "defaultPriority");
            workTabTwentyFour = AccessTools.Field(workTabSettingsType, "TwentyFourHourMode");
            workTabDisableScroll = AccessTools.Field(workTabSettingsType, "disableScrollwheel");
            workTabHighlight = AccessTools.Field(workTabSettingsType, "highlightActiveWorkCells");
            workTabMaxBuffer = AccessTools.Field(workTabSettingsType, "maxPriorityBuffer");
            workTabDefaultBuffer = AccessTools.Field(workTabSettingsType, "defaultPriorityBuffer");
            workTabHeaderOrientation = AccessTools.Field(workTabSettingsType, "headerOrientation");
            workTabRadio = AccessTools.Method(workTabSettingsType, "DoRadioButtonAndPreview");
            workTabInclinedSlider = AccessTools.Method(workTabSettingsType, "DoInclinedAngleSlider");
            headerPreviewSize = AccessTools.Field(previewType, "Size");
            return workTabMaxPriority != null && workTabDefaultPriority != null &&
                workTabTwentyFour != null && workTabDisableScroll != null &&
                workTabHighlight != null && workTabMaxBuffer != null &&
                workTabDefaultBuffer != null && workTabHeaderOrientation != null &&
                workTabRadio != null && workTabInclinedSlider != null &&
                headerPreviewSize != null &&
                AccessTools.Method(workTabSettingsType, "DoWindowContents") != null;
        }

        static bool TryPrepareLocks()
        {
            if (!TargetMatches(LocksPackageId, LocksVersion, "Locks.Options.LocksSettings"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("Locks.Options.LocksMod");
            locksSettingsType = AccessTools.TypeByName("Locks.Options.LocksSettings");
            if (modType == null || locksSettingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            locksChildAge = AccessTools.Field(locksSettingsType, "childLockAge");
            locksPrisonBreak = AccessTools.Field(locksSettingsType, "prisonerBreakRespectsLock");
            locksSlaveRebel = AccessTools.Field(locksSettingsType, "revoltRespectsLocks");
            locksAlwaysPens = AccessTools.Field(locksSettingsType, "alwaysPensDoor");
            locksAnomalies = AccessTools.Field(locksSettingsType, "anomaliesIgnoreLocks");
            locksDebug = AccessTools.Field(locksSettingsType, "debugButton");
            return locksChildAge != null && locksPrisonBreak != null && locksSlaveRebel != null &&
                locksAlwaysPens != null && locksAnomalies != null && locksDebug != null;
        }

        static bool TryPrepareNumbers()
        {
            if (!TargetMatches(NumbersPackageId, NumbersVersion, "Numbers.Numbers"))
            {
                return false;
            }

            numbersModType = AccessTools.TypeByName("Numbers.Numbers");
            Type settingsType = AccessTools.TypeByName("Numbers.Numbers_Settings");
            if (numbersModType == null || settingsType == null ||
                AccessTools.Method(numbersModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            numbersShowMore = AccessTools.Field(settingsType, "showMoreInfoThanVanilla");
            numbersHideWildlife = AccessTools.Field(settingsType, "coolerThanTheWildlifeTab");
            numbersHideAnimals = AccessTools.Field(settingsType, "coolerThanTheAnimalTab");
            numbersClickSelect = AccessTools.Field(settingsType, "pawnTableClickSelect");
            numbersHighlight = AccessTools.Field(settingsType, "pawnTableHighlightSelected");
            numbersTinyFont = AccessTools.Field(settingsType, "useTinyFont");
            numbersWildMen = AccessTools.Field(settingsType, "showWildMenTable");
            numbersMaxHeight = AccessTools.Field(settingsType, "maxHeight");
            numbersDrawReset = AccessTools.Method(numbersModType, "DrawResetButton");
            numbersDrawStored = AccessTools.Method(numbersModType, "DrawStoredTables");
            return numbersShowMore != null && numbersHideWildlife != null &&
                numbersHideAnimals != null && numbersClickSelect != null &&
                numbersHighlight != null && numbersTinyFont != null &&
                numbersWildMen != null && numbersMaxHeight != null &&
                numbersDrawReset != null && numbersDrawStored != null;
        }

        static bool TryPrepareWhatsMissing()
        {
            if (!TargetMatches(WhatsMissingPackageId, WhatsMissingVersion, "Revolus.WhatsMissing.Settings"))
            {
                return false;
            }

            whatsMissingSettingsType = AccessTools.TypeByName("Revolus.WhatsMissing.Settings");
            if (whatsMissingSettingsType == null ||
                AccessTools.Method(whatsMissingSettingsType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            whatsMissingHideZero = AccessTools.Field(whatsMissingSettingsType, "HideZeroCountIngredients");
            whatsMissingMaxWidth = AccessTools.Field(whatsMissingSettingsType, "MaxTooltipsWidth");
            whatsMissingWidthBuffer = AccessTools.Field(whatsMissingSettingsType, "_maxTooltipsWidthBuffer");
            return whatsMissingHideZero != null && whatsMissingMaxWidth != null &&
                whatsMissingWidthBuffer != null;
        }

        static bool TryPrepareUsefulMarks()
        {
            if (!TargetMatches(UsefulMarksPackageId, UsefulMarksVersion, "UsefulMarks.Settings"))
            {
                return false;
            }

            usefulMarksSettingsType = AccessTools.TypeByName("UsefulMarks.Settings");
            Type assetsType = AccessTools.TypeByName("UsefulMarks.Assets");
            if (usefulMarksSettingsType == null ||
                AccessTools.Method(usefulMarksSettingsType, "DoWindowContents") == null)
            {
                return false;
            }

            usefulDrawBar = AccessTools.Field(usefulMarksSettingsType, "DrawMarksOnColonistBar");
            usefulDrawWorld = AccessTools.Field(usefulMarksSettingsType, "DrawMarksInWorld");
            usefulDrawTitles = AccessTools.Field(usefulMarksSettingsType, "DrawTitlesOnColonistBar");
            usefulAllowNonHumans = AccessTools.Field(usefulMarksSettingsType, "AllowTagNonHumans");
            usefulAlwaysShowName = AccessTools.Field(usefulMarksSettingsType, "AlwaysShowPawnNameIfMarked");
            usefulShadow = AccessTools.Field(usefulMarksSettingsType, "IconShadowOffset");
            usefulIconSize = AccessTools.Field(usefulMarksSettingsType, "IconSizeMultiplier");
            usefulUpdateRate = AccessTools.Field(usefulMarksSettingsType, "ConditionUpdateRateMultiplier");
            usefulBottomMarks = AccessTools.Field(usefulMarksSettingsType, "BottomMarksUnderWeaponOnPortrait");
            usefulWeaponOffset = AccessTools.Field(usefulMarksSettingsType, "WeaponUnderPortraitOffset");
            usefulHideGenes = AccessTools.Field(usefulMarksSettingsType, "HideCosmeticGenes");
            usefulAssetsReload = assetsType == null ? null : AccessTools.Method(assetsType, "Reload");
            return usefulDrawBar != null && usefulDrawWorld != null && usefulDrawTitles != null &&
                usefulAllowNonHumans != null && usefulAlwaysShowName != null &&
                usefulShadow != null && usefulIconSize != null && usefulUpdateRate != null &&
                usefulBottomMarks != null && usefulWeaponOffset != null &&
                usefulHideGenes != null && usefulAssetsReload != null;
        }

        static bool TryPrepareAdaptiveStorage()
        {
            if (!TargetMatches(
                    AdaptiveStoragePackageId,
                    AdaptiveStorageVersion,
                    "AdaptiveStorage.AdaptiveStorageFrameworkSettings"))
            {
                return false;
            }

            adaptiveStorageSettingsType =
                AccessTools.TypeByName("AdaptiveStorage.AdaptiveStorageFrameworkSettings");
            asfLabelStyleDefType = AccessTools.TypeByName("AdaptiveStorage.ContentLabelStyleDef");
            if (adaptiveStorageSettingsType == null || asfLabelStyleDefType == null ||
                AccessTools.Method(adaptiveStorageSettingsType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            asfContentsTabTypeName = AccessTools.Field(adaptiveStorageSettingsType, "_contentsTabTypeName");
            asfContentLabelStyleName = AccessTools.Field(adaptiveStorageSettingsType, "_contentLabelStyleName");
            asfAutomaticallyOpen = AccessTools.Field(adaptiveStorageSettingsType, "_automaticallyOpenContentsTab");
            asfHideZoomed = AccessTools.Field(adaptiveStorageSettingsType, "_hideLabelsWhenZoomedOut");
            asfHideMouseOver = AccessTools.Field(adaptiveStorageSettingsType, "_hideLabelsUntilMouseOver");
            asfZoomLevel = AccessTools.Field(adaptiveStorageSettingsType, "_labelHidingMaxZoomLevel");
            asfZoomSteps = AccessTools.Field(adaptiveStorageSettingsType, "_cameraZoomRangeSteps");
            asfKnownTabs = AccessTools.Property(adaptiveStorageSettingsType, "KnownLoadedContentsTabs");
            asfContentsTabType = AccessTools.Property(adaptiveStorageSettingsType, "ContentsTabType");
            asfContentLabelStyle = AccessTools.Property(adaptiveStorageSettingsType, "ContentLabelStyle");
            asfSetLabelStyle = AccessTools.Method(adaptiveStorageSettingsType, "SetDefaultLabelStyle");
            asfZoomValue = AccessTools.Method(
                adaptiveStorageSettingsType,
                "GetZoomLevelValue",
                new[] { typeof(int) });
            return asfContentsTabTypeName != null && asfContentLabelStyleName != null &&
                asfAutomaticallyOpen != null && asfHideZoomed != null && asfHideMouseOver != null &&
                asfZoomLevel != null && asfZoomSteps != null && asfKnownTabs != null &&
                asfContentsTabType != null && asfContentLabelStyle != null &&
                asfSetLabelStyle != null && asfZoomValue != null;
        }

        static bool TryPrepareAlienRace()
        {
            if (!TargetMatches(AlienRacePackageId, AlienRaceVersion, "AlienRace.AlienRaceMod"))
            {
                return false;
            }

            alienRaceModType = AccessTools.TypeByName("AlienRace.AlienRaceMod");
            Type settingsType = AccessTools.TypeByName("AlienRace.AlienRaceSettings");
            if (alienRaceModType == null || settingsType == null ||
                AccessTools.Method(alienRaceModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            alienRaceSettingsField = AccessTools.Field(alienRaceModType, "settings");
            alienRaceTextureLogs = AccessTools.Field(settingsType, "textureLogs");
            alienRaceRandomize = AccessTools.Field(settingsType, "randomizeStartingPawnsOnReroll");
            return alienRaceSettingsField != null && alienRaceTextureLogs != null &&
                alienRaceRandomize != null;
        }

        static bool TryPrepareAllowTool()
        {
            if (!TargetMatches(AllowToolPackageId, AllowToolVersion, "AllowTool.ModSettingsHandler"))
            {
                return false;
            }

            allowToolDialogType = AccessTools.TypeByName("HugsLib.Settings.Dialog_ModSettings");
            Type packType = AccessTools.TypeByName("HugsLib.Settings.ModSettingsPack");
            Type handleType = AccessTools.TypeByName("HugsLib.Settings.SettingHandle");
            Type widgetsType = AccessTools.TypeByName("HugsLib.Settings.ModSettingsWidgets");
            Type handlerType = AccessTools.TypeByName("AllowTool.ModSettingsHandler");
            if (allowToolDialogType == null || packType == null || handleType == null ||
                widgetsType == null || handlerType == null ||
                AccessTools.Method(allowToolDialogType, "DoWindowContents") == null ||
                AccessTools.Method(handlerType, "PrepareSettingsHandles") == null)
            {
                return false;
            }

            allowToolPackField = AccessTools.Field(allowToolDialogType, "currentPack");
            allowToolHandlesField = AccessTools.Field(allowToolDialogType, "handles");
            allowToolScrollField = AccessTools.Field(allowToolDialogType, "scrollPosition");
            allowToolHeightField = AccessTools.Field(allowToolDialogType, "totalContentHeight");
            allowToolClosingField = AccessTools.Field(allowToolDialogType, "closingScheduled");
            allowToolPackId = AccessTools.Property(packType, "ModId");
            allowToolPackName = AccessTools.Property(packType, "EntryName");
            allowToolPackMenu = AccessTools.Property(packType, "ContextMenuEntries");
            allowToolHandleTitle = AccessTools.Property(handleType, "Title");
            allowToolHandleDescription = AccessTools.Property(handleType, "Description");
            allowToolHandleString = AccessTools.Property(handleType, "StringValue");
            allowToolHandleValueType = AccessTools.Property(handleType, "ValueType");
            allowToolHandleVisible = AccessTools.Property(handleType, "VisibilityPredicate");
            allowToolHandleCustom = AccessTools.Property(handleType, "CustomDrawer");
            allowToolHandleCustomFull = AccessTools.Property(handleType, "CustomDrawerFullWidth");
            allowToolHandleNeverVisible = AccessTools.Property(handleType, "NeverVisible");
            allowToolHandleCanReset = AccessTools.Property(handleType, "CanBeReset");
            allowToolHandleUnsaved = AccessTools.Property(handleType, "Unsaved");
            allowToolHandleSpinner = AccessTools.Property(handleType, "SpinnerIncrement");
            allowToolHandleValidator = AccessTools.Property(handleType, "Validator");
            allowToolHandleMenu = AccessTools.Property(handleType, "ContextMenuEntries");
            allowToolHandleOrder = AccessTools.Property(handleType, "DisplayOrder");
            allowToolHandleReset = AccessTools.Method(handleType, "ResetToDefault");
            allowToolHandleHasDefault = AccessTools.Method(handleType, "HasDefaultValue");
            allowToolHoverMenu = AccessTools.Method(widgetsType, "DrawHandleHoverMenu");
            allowToolHoverButton = AccessTools.Method(widgetsType, "DrawHoverMenuButton");
            allowToolContextMenu = AccessTools.Method(widgetsType, "OpenExtensibleContextMenu");
            return allowToolPackField != null && allowToolHandlesField != null &&
                allowToolScrollField != null && allowToolHeightField != null &&
                allowToolClosingField != null && allowToolPackId != null &&
                allowToolPackName != null && allowToolPackMenu != null &&
                allowToolHandleTitle != null && allowToolHandleDescription != null &&
                allowToolHandleString != null && allowToolHandleValueType != null &&
                allowToolHandleVisible != null && allowToolHandleCustom != null &&
                allowToolHandleCustomFull != null && allowToolHandleNeverVisible != null &&
                allowToolHandleCanReset != null && allowToolHandleUnsaved != null &&
                allowToolHandleSpinner != null && allowToolHandleValidator != null &&
                allowToolHandleMenu != null && allowToolHandleOrder != null &&
                allowToolHandleReset != null && allowToolHandleHasDefault != null &&
                allowToolHoverMenu != null && allowToolHoverButton != null &&
                allowToolContextMenu != null;
        }

        static bool TryPrepareAndroids()
        {
            if (!TargetMatches(AndroidsPackageId, AndroidsVersion, "Androids.Integration.Androids"))
            {
                return false;
            }

            androidsModType = AccessTools.TypeByName("Androids.Integration.Androids");
            androidsSettingsType = AccessTools.TypeByName("Androids.Integration.AndroidsModSettings");
            if (androidsModType == null || androidsSettingsType == null ||
                AccessTools.Method(androidsModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            androidsRadiusBuffer = AccessTools.Field(androidsModType, "explosionRadiusBuffer");
            androidsEyeGlow = AccessTools.Field(androidsSettingsType, "androidEyeGlow");
            androidsExplode = AccessTools.Field(androidsSettingsType, "androidExplodesOnDeath");
            androidsRadius = AccessTools.Field(androidsSettingsType, "androidExplosionRadius");
            androidsCompat = AccessTools.Field(androidsSettingsType, "droidCompatibilityMode");
            androidsDetonate = AccessTools.Field(androidsSettingsType, "droidDetonationConfirmation");
            androidsWear = AccessTools.Field(androidsSettingsType, "droidWearDown");
            androidsWearQuadrum = AccessTools.Field(androidsSettingsType, "droidWearDownQuadrum");
            return androidsRadiusBuffer != null && androidsEyeGlow != null && androidsExplode != null &&
                androidsRadius != null && androidsCompat != null && androidsDetonate != null &&
                androidsWear != null && androidsWearQuadrum != null &&
                AccessTools.Field(androidsSettingsType, "Instance") != null;
        }

        static bool TryPrepareAnimalTab()
        {
            if (!TargetMatches(AnimalTabPackageId, AnimalTabVersion, "AnimalTab.Controller"))
            {
                return false;
            }

            animalTabControllerType = AccessTools.TypeByName("AnimalTab.Controller");
            Type settingsType = AccessTools.TypeByName("AnimalTab.Settings");
            if (animalTabControllerType == null || settingsType == null ||
                AccessTools.Method(animalTabControllerType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            animalTabSettingsProperty = AccessTools.Property(animalTabControllerType, "Settings");
            animalTabHighContrast = AccessTools.Field(settingsType, "HighContrast");
            return animalTabSettingsProperty != null && animalTabHighContrast != null;
        }

        static bool TryPrepareAnimalControls()
        {
            if (!TargetMatches(
                    AnimalControlsPackageId,
                    AnimalControlsVersion,
                    "AnimalControls.Settings"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("AnimalControls.AnimalControls");
            animalControlsSettingsType = AccessTools.TypeByName("AnimalControls.Settings");
            animalControlsRestrictionsType = AccessTools.TypeByName("AnimalControls.AnimalControlsRestrictions");
            Type defaultsType = AccessTools.TypeByName(
                "AnimalControls.Patch.Dialog_ManageFoodRestrictions_DoWindowContents_AnimalControlsPatch");
            if (modType == null || animalControlsSettingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null ||
                AccessTools.Method(animalControlsSettingsType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            animalControlsFeedPlants = AccessTools.Field(animalControlsSettingsType, "allow_feeding_with_plants");
            animalControlsPreferCorpses = AccessTools.Field(animalControlsSettingsType, "animals_prefer_corpses");
            animalControlsPayAttention = AccessTools.Field(animalControlsSettingsType, "animals_pay_attention");
            animalControlsNutrition = AccessTools.Field(modType, "TrainAnimalNutritionLimit");
            animalControlsDefaultsMenu = defaultsType == null
                ? null
                : AccessTools.Method(defaultsType, "DefaultsMenu");
            return animalControlsFeedPlants != null && animalControlsPreferCorpses != null &&
                animalControlsPayAttention != null && animalControlsNutrition != null;
        }

        static bool TryPrepareAnimalsAreFun()
        {
            if (!TargetMatches(
                    AnimalsAreFunPackageId,
                    AnimalsAreFunVersion,
                    "AnimalsAreFunContinued.AnimalsAreFunContinued"))
            {
                return false;
            }

            animalsAreFunModType = AccessTools.TypeByName("AnimalsAreFunContinued.AnimalsAreFunContinued");
            animalsAreFunSettingsType = AccessTools.TypeByName("AnimalsAreFunContinued.Settings");
            if (animalsAreFunModType == null || animalsAreFunSettingsType == null ||
                AccessTools.Method(animalsAreFunModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            animalsAreFunScroll = AccessTools.Field(animalsAreFunModType, "_scrollPosition");
            animalsAreFunScrollRegion = AccessTools.Field(animalsAreFunModType, "_scrollRegion");
            aafMustBeCute = AccessTools.Field(animalsAreFunSettingsType, "MustBeCute");
            aafAllowExotic = AccessTools.Field(animalsAreFunSettingsType, "AllowExoticPets");
            aafAllowCross = AccessTools.Field(animalsAreFunSettingsType, "AllowCrossFaction");
            aafAllowNonColonist = AccessTools.Field(animalsAreFunSettingsType, "AllowNonColonist");
            aafMinConsciousness = AccessTools.Field(animalsAreFunSettingsType, "MinConsciousness");
            aafMinMoving = AccessTools.Field(animalsAreFunSettingsType, "MinMoving");
            aafMaxBodySize = AccessTools.Field(animalsAreFunSettingsType, "MaxBodySize");
            aafMaxBodySizeRange = AccessTools.Field(animalsAreFunSettingsType, "MaxBodySizeRange");
            aafMaxWildness = AccessTools.Field(animalsAreFunSettingsType, "MaxWildness");
            aafBondedPreference = AccessTools.Field(animalsAreFunSettingsType, "BondedAnimalsPreference");
            aafBondedMustBeCute = AccessTools.Field(animalsAreFunSettingsType, "BondedAnimalsMustBeCute");
            aafAllowHumanLike = AccessTools.Field(animalsAreFunSettingsType, "AllowHumanLike");
            aafShowDebug = AccessTools.Field(animalsAreFunSettingsType, "ShowDebugMessages");
            aafCacheTimeout = AccessTools.Field(animalsAreFunSettingsType, "CacheExpirationTimeout");
            aafCacheTimeoutMin = AccessTools.Field(animalsAreFunSettingsType, "CacheExpirationTimeoutMinRange");
            aafCacheTimeoutMax = AccessTools.Field(animalsAreFunSettingsType, "CacheExpirationTimeoutMaxRange");
            aafMaxDistance = AccessTools.Field(animalsAreFunSettingsType, "MaximumAnimalDistance");
            aafMaxDistanceMin = AccessTools.Field(animalsAreFunSettingsType, "MaximumAnimalDistanceMinRange");
            aafMaxDistanceMax = AccessTools.Field(animalsAreFunSettingsType, "MaximumAnimalDistanceMaxRange");
            aafReset = AccessTools.Method(animalsAreFunSettingsType, "ResetToDefaults");
            return animalsAreFunScroll != null && animalsAreFunScrollRegion != null &&
                aafMustBeCute != null && aafAllowExotic != null && aafAllowCross != null &&
                aafAllowNonColonist != null && aafMinConsciousness != null && aafMinMoving != null &&
                aafMaxBodySize != null && aafMaxBodySizeRange != null && aafMaxWildness != null &&
                aafBondedPreference != null && aafBondedMustBeCute != null &&
                aafAllowHumanLike != null && aafShowDebug != null && aafCacheTimeout != null &&
                aafCacheTimeoutMin != null && aafCacheTimeoutMax != null &&
                aafMaxDistance != null && aafMaxDistanceMin != null && aafMaxDistanceMax != null &&
                aafReset != null;
        }

        static bool TryPrepareAnimalsLogic()
        {
            if (!TargetMatches(AnimalsLogicPackageId, AnimalsLogicVersion, "AnimalsLogic.Settings"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("AnimalsLogic.AnimalsLogic");
            animalsLogicSettingsType = AccessTools.TypeByName("AnimalsLogic.Settings");
            if (modType == null || animalsLogicSettingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null ||
                AccessTools.Method(animalsLogicSettingsType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            alPreventEating = AccessTools.Field(animalsLogicSettingsType, "prevent_eating_stuff");
            alHostilePredators = AccessTools.Field(animalsLogicSettingsType, "hostile_predators");
            alTastesLikeChicken = AccessTools.Field(animalsLogicSettingsType, "tastes_like_chicken");
            alShearCorpses = AccessTools.Field(animalsLogicSettingsType, "shear_corpses");
            alMedicalAlerts = AccessTools.Field(animalsLogicSettingsType, "medical_alerts");
            alTradeTags = AccessTools.Field(animalsLogicSettingsType, "trade_tags");
            alUseDispenser = AccessTools.Field(animalsLogicSettingsType, "use_dispenser");
            alAlwaysShowRelations = AccessTools.Field(animalsLogicSettingsType, "always_show_relations");
            alTamingAge = AccessTools.Field(animalsLogicSettingsType, "taming_age_factor");
            alComeWhenCalled = AccessTools.Field(animalsLogicSettingsType, "come_when_called");
            alPlayWithAnimals = AccessTools.Field(animalsLogicSettingsType, "play_with_animals");
            alExtraStats = AccessTools.Field(animalsLogicSettingsType, "extra_display_stats");
            alHuntingSpree = AccessTools.Field(animalsLogicSettingsType, "hunting_spree");
            alHuntingFrequency = AccessTools.Field(animalsLogicSettingsType, "hunting_spree_frequency");
            alWildnessThreshold = AccessTools.Field(animalsLogicSettingsType, "wildness_threshold_for_tameness_decay");
            alTrainingDecay = AccessTools.Field(animalsLogicSettingsType, "training_decay_factor");
            alHaulMtb = AccessTools.Field(animalsLogicSettingsType, "haul_mtb");
            alToxicRot = AccessTools.Field(animalsLogicSettingsType, "toxic_buildup_rot");
            return alPreventEating != null && alHostilePredators != null &&
                alTastesLikeChicken != null && alShearCorpses != null && alMedicalAlerts != null &&
                alTradeTags != null && alUseDispenser != null && alAlwaysShowRelations != null &&
                alTamingAge != null && alComeWhenCalled != null && alPlayWithAnimals != null &&
                alExtraStats != null && alHuntingSpree != null && alHuntingFrequency != null &&
                alWildnessThreshold != null && alTrainingDecay != null && alHaulMtb != null &&
                alToxicRot != null;
        }

        static bool TryPrepareEnergyTab()
        {
            if (!TargetMatches(EnergyTabPackageId, EnergyTabVersion, "EnergyTab.EnergyTab_Mod"))
            {
                return false;
            }

            energyTabModType = AccessTools.TypeByName("EnergyTab.EnergyTab_Mod");
            energyTabSettingsType = AccessTools.TypeByName("EnergyTab.EnergyTab_Settings");
            if (energyTabModType == null || energyTabSettingsType == null ||
                AccessTools.Method(energyTabModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            energyTabEnableUpdates = AccessTools.Field(energyTabSettingsType, "enableUpdates");
            energyTabCombineMaxes = AccessTools.Field(energyTabSettingsType, "combineOverallMaxes");
            energyTabChartsRate = AccessTools.Field(energyTabSettingsType, "chartsUpdateRatePerTicks");
            energyTabDefsRate = AccessTools.Field(energyTabSettingsType, "defsUpdateRatePerTicks");
            energyTabBrightness = AccessTools.Field(energyTabSettingsType, "panelBrightness");
            return energyTabEnableUpdates != null && energyTabCombineMaxes != null &&
                energyTabChartsRate != null && energyTabDefsRate != null &&
                energyTabBrightness != null;
        }

        static bool TryPrepareModDiff()
        {
            if (!TargetMatches(ModDiffPackageId, ModDiffVersion, "ModDiff.ModDiff"))
            {
                return false;
            }

            modDiffModType = AccessTools.TypeByName("ModDiff.ModDiff");
            modDiffDrawType = AccessTools.TypeByName("RWLayout.alpha2.CMod");
            modDiffSettingsType = AccessTools.TypeByName("ModDiff.Settings");
            if (modDiffModType == null || modDiffDrawType == null || modDiffSettingsType == null ||
                AccessTools.Method(modDiffDrawType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            modDiffSettingsProperty = AccessTools.Property(modDiffModType, "Settings");
            modDiffCommitInfo = AccessTools.Property(modDiffModType, "CommitInfo");
            modDiffIgnoreSelf = AccessTools.Field(modDiffSettingsType, "ignoreSelf");
            modDiffSteamSame = AccessTools.Field(modDiffSettingsType, "steamSameAsLocal");
            modDiffSelfPreservation = AccessTools.Field(modDiffSettingsType, "selfPreservation");
            modDiffUse14Style = AccessTools.Field(modDiffSettingsType, "use_1_4_style");
            modDiffAltPalette = AccessTools.Field(modDiffSettingsType, "alternativePallete");
            return modDiffSettingsProperty != null && modDiffCommitInfo != null &&
                modDiffIgnoreSelf != null && modDiffSteamSame != null &&
                modDiffSelfPreservation != null && modDiffUse14Style != null &&
                modDiffAltPalette != null;
        }

        static bool TryPrepareMending()
        {
            if (!TargetMatches(MendingPackageId, MendingVersion, "Mending.Mending_Mod"))
            {
                return false;
            }

            mendingModType = AccessTools.TypeByName("Mending.Mending_Mod");
            mendingSettingsType = AccessTools.TypeByName("Mending.Mending_Settings");
            if (mendingModType == null || mendingSettingsType == null ||
                AccessTools.Method(mendingModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            mendingProgressive = AccessTools.Field(mendingSettingsType, "progressiveMending");
            mendingSkillBonus = AccessTools.Field(mendingSettingsType, "pawnFreeSkillBonus");
            mendingDecreaseQuality = AccessTools.Field(mendingSettingsType, "decreaseQualityOnFail");
            mendingRemoveDebuff = AccessTools.Field(mendingSettingsType, "allowToRemoveDebuff");
            return mendingProgressive != null && mendingSkillBonus != null &&
                mendingDecreaseQuality != null && mendingRemoveDebuff != null;
        }

        static bool TryPreparePrepareLanding()
        {
            if (!TargetMatches(
                    PrepareLandingPackageId,
                    PrepareLandingVersion,
                    "PrepareLanding.PrepareLanding"))
            {
                return false;
            }

            prepareLandingModType = AccessTools.TypeByName("PrepareLanding.PrepareLanding");
            prepareLandingOptionsType = AccessTools.TypeByName("PrepareLanding.GameOptions");
            if (prepareLandingModType == null || prepareLandingOptionsType == null ||
                AccessTools.Method(prepareLandingModType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            prepareLandingOptions = AccessTools.Property(prepareLandingModType, "GameOptions");
            prepareLandingDisableWorld = AccessTools.Field(prepareLandingOptionsType, "DisableWorldData");
            prepareLandingDisablePercent =
                AccessTools.Field(prepareLandingOptionsType, "DisablePreciseWorldGenPercentage");
            return prepareLandingOptions != null && prepareLandingDisableWorld != null &&
                prepareLandingDisablePercent != null;
        }

        static bool TryPrepareCommunicableDiseases()
        {
            if (!TargetMatches(
                    CommunicableDiseasesPackageId,
                    CommunicableDiseasesVersion,
                    "CommunicableDiseases.CommunicableDiseases"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("CommunicableDiseases.CommunicableDiseases");
            Type settingsType = AccessTools.TypeByName("CommunicableDiseases.CommunicableDiseasesSettings");
            if (modType == null || settingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            communicableSettings = AccessTools.Field(modType, "settings");
            communicableImmune = AccessTools.Field(settingsType, "immunePawnsDropGerms");
            communicableRate = AccessTools.Field(settingsType, "germDropRateFactor");
            return communicableSettings != null && communicableSettings.IsStatic &&
                communicableImmune != null && communicableRate != null;
        }

        static bool TryPrepareNicePlants()
        {
            if (!TargetMatches(NicePlantsPackageId, NicePlantsVersion, "NicePlantsMenu.NicePlantsMenuMod"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("NicePlantsMenu.NicePlantsMenuMod");
            Type settingsType = AccessTools.TypeByName("NicePlantsMenu.Settings");
            if (modType == null || settingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            nicePlantsCount = AccessTools.Field(settingsType, "CountInRow");
            nicePlantsSplit = AccessTools.Field(settingsType, "SplitByCategories");
            nicePlantsIcons = AccessTools.Field(settingsType, "ShowCategoryIcons");
            nicePlantsAllInfo = AccessTools.Field(settingsType, "AlwaysShowAllInfo");
            nicePlantsResize = AccessTools.Field(settingsType, "WindowIsResizeable");
            nicePlantsWindowSize = AccessTools.Field(settingsType, "WindowSize");
            nicePlantsEnableMod = AccessTools.Field(settingsType, "EnableMod");
            Type utils = AccessTools.TypeByName("NicePlantsMenu.Utils");
            nicePlantsInDev = utils == null ? null : AccessTools.PropertyGetter(utils, "InDevMode");
            return nicePlantsCount != null && nicePlantsCount.IsStatic &&
                nicePlantsSplit != null && nicePlantsIcons != null && nicePlantsAllInfo != null &&
                nicePlantsResize != null && nicePlantsWindowSize != null && nicePlantsEnableMod != null;
        }

        static bool TryPrepareNonUnoPinata()
        {
            if (!TargetMatches(NonUnoPinataPackageId, NonUnoPinataVersion, "NonUnoPinata.NonUnoPinata"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("NonUnoPinata.NonUnoPinata");
            Type settingsType = AccessTools.TypeByName("NonUnoPinata.Settings");
            if (modType == null || settingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            pinataCorpseEquipment = AccessTools.Field(settingsType, "corpse_display_equipment");
            pinataCremateNonburnable = AccessTools.Field(settingsType, "allow_cremate_nonburnable");
            pinataApparel = AccessTools.Field(settingsType, "strip_apparel");
            pinataUntainted = AccessTools.Field(settingsType, "strip_untainted");
            pinataEquipment = AccessTools.Field(settingsType, "strip_equipment");
            pinataSmeltable = AccessTools.Field(settingsType, "strip_smeltable");
            pinataInventory = AccessTools.Field(settingsType, "strip_inventory");
            pinataButcher = AccessTools.Field(settingsType, "strip_despite_autoStripCorpses");
            pinataCremateNonburnableButcher = AccessTools.Field(settingsType, "allow_cremate_nonburnable_b");
            pinataApparelButcher = AccessTools.Field(settingsType, "strip_apparel_b");
            pinataUntaintedButcher = AccessTools.Field(settingsType, "strip_untainted_b");
            pinataEquipmentButcher = AccessTools.Field(settingsType, "strip_equipment_b");
            pinataSmeltableButcher = AccessTools.Field(settingsType, "strip_smeltable_b");
            pinataInventoryButcher = AccessTools.Field(settingsType, "strip_inventory_b");
            pinataPlayerDownedEquipment = AccessTools.Field(settingsType, "player_downed_drop_equipment");
            pinataPlayerDownedInventory = AccessTools.Field(settingsType, "player_downed_drop_inventory");
            pinataOtherDownedEquipment = AccessTools.Field(settingsType, "nonplayer_downed_drop_equipment");
            pinataOtherDownedInventory = AccessTools.Field(settingsType, "nonplayer_downed_drop_inventory");
            pinataPlayerKilledEquipment = AccessTools.Field(settingsType, "player_killed_drop_equipment");
            pinataPlayerKilledInventory = AccessTools.Field(settingsType, "player_killed_drop_inventory");
            pinataOtherKilledEquipment = AccessTools.Field(settingsType, "nonplayer_killed_drop_equipment");
            pinataOtherKilledInventory = AccessTools.Field(settingsType, "nonplayer_killed_drop_inventory");
            return pinataCorpseEquipment != null && pinataCremateNonburnable != null &&
                pinataApparel != null && pinataUntainted != null && pinataEquipment != null &&
                pinataSmeltable != null && pinataInventory != null && pinataButcher != null &&
                pinataCremateNonburnableButcher != null && pinataApparelButcher != null &&
                pinataUntaintedButcher != null && pinataEquipmentButcher != null &&
                pinataSmeltableButcher != null && pinataInventoryButcher != null &&
                pinataPlayerDownedEquipment != null && pinataPlayerDownedInventory != null &&
                pinataOtherDownedEquipment != null && pinataOtherDownedInventory != null &&
                pinataPlayerKilledEquipment != null && pinataPlayerKilledInventory != null &&
                pinataOtherKilledEquipment != null && pinataOtherKilledInventory != null;
        }

        static bool TryPrepareResearchTree()
        {
            if (!TargetMatches(ResearchTreePackageId, ResearchTreeVersion, "ResearchTreeSK.ResearchTreeMod"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("ResearchTreeSK.ResearchTreeMod");
            Type settingsType = AccessTools.TypeByName("ResearchTreeSK.Settings");
            if (modType == null || settingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            researchSettings = AccessTools.Property(modType, "Settings");
            researchScrollbars = AccessTools.Field(settingsType, "ShowScrollbars");
            researchCheckmark = AccessTools.Field(settingsType, "ShowCompletedCheckmark");
            researchSparks = AccessTools.Field(settingsType, "ShowSparks");
            researchFlash = AccessTools.Field(settingsType, "FlashSparkNodes");
            researchDim = AccessTools.Field(settingsType, "DimUnrelated");
            researchCombine = AccessTools.Field(settingsType, "CombineViews");
            researchClassic = AccessTools.Field(settingsType, "ClassicBackgrounds");
            researchDebug = AccessTools.Field(settingsType, "DebugMode");
            researchMerge = AccessTools.Field(settingsType, "MergeVanillaResearch");
            researchAutoresolve = AccessTools.Field(settingsType, "Autoresolve");
            researchDisplacement = AccessTools.Field(settingsType, "MaxVerticalDisplacement");
            return researchSettings != null && researchSettings.GetGetMethod() != null &&
                researchScrollbars != null && researchCheckmark != null && researchSparks != null &&
                researchFlash != null && researchDim != null && researchCombine != null &&
                researchClassic != null && researchDebug != null && researchMerge != null &&
                researchAutoresolve != null && researchDisplacement != null;
        }

        static bool TryPrepareRWLayout()
        {
            if (!TargetMatches(RWLayoutPackageId, RWLayoutVersion, "RWLayoutMod.RWLayoutMod"))
            {
                return false;
            }

            rwLayoutModType = AccessTools.TypeByName("RWLayoutMod.RWLayoutMod");
            Type settingsType = AccessTools.TypeByName("RWLayoutMod.Settings");
            Type infoType = AccessTools.TypeByName("RWLayout.alpha2.RWLayoutInfo");
            Type drawType = AccessTools.TypeByName("RWLayout.alpha2.CMod");
            if (rwLayoutModType == null || settingsType == null || infoType == null || drawType == null ||
                AccessTools.Method(drawType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            rwLayoutSettings = AccessTools.Property(rwLayoutModType, "settings");
            rwLayoutDebugChanged = AccessTools.Method(rwLayoutModType, "DoLayoutDebugChanged");
            rwLayoutDebug = AccessTools.Field(settingsType, "layoutDebug");
            rwLayoutPatchLog = AccessTools.Field(settingsType, "patchLog");
            rwLayoutPatchResize = AccessTools.Field(settingsType, "patchWindowResize");
            rwLayoutPatchXml = AccessTools.Field(settingsType, "patchLoadPatches");
            rwLayoutDock = AccessTools.Field(settingsType, "dockLogWindow");
            rwLayoutVerbose = AccessTools.Property(infoType, "VerboseLogging");
            rwLayoutPatchAssemblies = AccessTools.Property(infoType, "PatchAllActiveAssemblies");
            return rwLayoutSettings != null && rwLayoutDebugChanged != null &&
                rwLayoutDebug != null && rwLayoutPatchLog != null && rwLayoutPatchResize != null &&
                rwLayoutPatchXml != null && rwLayoutDock != null &&
                rwLayoutVerbose != null && rwLayoutVerbose.GetGetMethod(true) != null &&
                rwLayoutVerbose.GetSetMethod(true) != null &&
                rwLayoutPatchAssemblies != null && rwLayoutPatchAssemblies.GetGetMethod(true) != null &&
                rwLayoutPatchAssemblies.GetSetMethod(true) != null;
        }

        static bool TryPrepareSnapOut()
        {
            if (!TargetMatches(SnapOutPackageId, SnapOutVersion, "SnapOut.SOMod"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("SnapOut.SOMod");
            Type settingsType = AccessTools.TypeByName("SnapOut.SOSettings");
            if (modType == null || settingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            snapSettings = AccessTools.Field(modType, "Settings");
            snapMessages = AccessTools.Field(settingsType, "MessagesEnabled");
            snapCatharsis = AccessTools.Field(settingsType, "DisableCath");
            snapAggro = AccessTools.Field(settingsType, "AggroCalmEnabled");
            snapPrisoners = AccessTools.Field(settingsType, "NonFaction");
            snapTraders = AccessTools.Field(settingsType, "TraderCalm");
            snapAdvanced = AccessTools.Field(settingsType, "AdvancedMenu");
            snapNegMult = AccessTools.Field(settingsType, "NegMult");
            snapOpnMult = AccessTools.Field(settingsType, "OpnMult");
            snapCap = AccessTools.Field(settingsType, "NegotiationCap");
            snapStun = AccessTools.Field(settingsType, "StunWeight");
            snapCalm = AccessTools.Field(settingsType, "CalmDuration");
            snapCooldown = AccessTools.Field(settingsType, "Cooldown");
            snapDebug = AccessTools.Field(settingsType, "Debug");
            snapAlways = AccessTools.Field(settingsType, "AlwaysSucceed");
            return snapSettings != null && snapSettings.IsStatic &&
                snapMessages != null && snapCatharsis != null && snapAggro != null &&
                snapPrisoners != null && snapTraders != null && snapAdvanced != null &&
                snapNegMult != null && snapOpnMult != null && snapCap != null && snapStun != null &&
                snapCalm != null && snapCooldown != null && snapDebug != null && snapAlways != null;
        }

        static bool TryPrepareZiTools()
        {
            if (!TargetMatches(ZiToolsPackageId, ZiToolsVersion, "ZiTools.ZiToolsMod"))
            {
                return false;
            }

            Type modType = AccessTools.TypeByName("ZiTools.ZiToolsMod");
            Type settingsType = AccessTools.TypeByName("ZiTools.ZiToolsSettings");
            if (modType == null || settingsType == null ||
                AccessTools.Method(modType, "DoSettingsWindowContents") == null)
            {
                return false;
            }

            ziToolsSettings = AccessTools.Property(modType, "Settings");
            ziToolsReplace = AccessTools.Field(settingsType, "replaceVanillaSearch");
            ziToolsArrows = AccessTools.Field(settingsType, "showArrowsToSelectedObject");
            ziToolsOffscreen = AccessTools.Field(settingsType, "arrowsOffscreenOnly");
            ziToolsMaxArrows = AccessTools.Field(settingsType, "maxArrowsInScreen");
            return ziToolsSettings != null && ziToolsSettings.GetGetMethod() != null &&
                ziToolsReplace != null && ziToolsArrows != null &&
                ziToolsOffscreen != null && ziToolsMaxArrows != null;
        }

        static void DrawWorkTab(Rect rect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(rect);
            float width = listing.ColumnWidth;
            DrawSeparator(listing, width);

            int maxPriority = (int)workTabMaxPriority.GetValue(null);
            string maxBuffer = (string)workTabMaxBuffer.GetValue(null);
            DrawIntRow(
                listing,
                width,
                "WorkTab.MaxPriority".Translate(),
                ref maxPriority,
                ref maxBuffer,
                4,
                9,
                "WorkTab.MaxPriorityTip".Translate());
            workTabMaxPriority.SetValue(null, maxPriority);
            workTabMaxBuffer.SetValue(null, maxBuffer);
            DrawSeparator(listing, width);

            int defaultPriority = (int)workTabDefaultPriority.GetValue(null);
            string defaultBuffer = (string)workTabDefaultBuffer.GetValue(null);
            DrawIntRow(
                listing,
                width,
                "WorkTab.DefaultPriority".Translate(),
                ref defaultPriority,
                ref defaultBuffer,
                1,
                maxPriority,
                "WorkTab.DefaultPriorityTip".Translate());
            if (defaultPriority < 1)
            {
                defaultPriority = 1;
            }
            else if (defaultPriority > maxPriority)
            {
                defaultPriority = maxPriority;
            }

            workTabDefaultPriority.SetValue(null, defaultPriority);
            workTabDefaultBuffer.SetValue(null, defaultBuffer);
            DrawSeparator(listing, width);

            DrawStaticCheck(listing, width, workTabTwentyFour, "WorkTab.24HourMode", "WorkTab.24HourModeTip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, workTabDisableScroll, "WorkTab.DisableScrollwheel",
                "WorkTab.DisableScrollwheelTip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, workTabHighlight, "WorkTab.HighlightActiveWorkCells",
                "WorkTab.HighlightActiveWorkCellsTip");
            DrawSeparator(listing, width);

            DrawWorkTabHeaderSection(listing);
            listing.End();
        }

        /// <summary>
        /// Draws the Work Tab header orientation block with the original radio, preview,
        /// and inclined-angle calls. Those controls are outside the five restyled rows.
        ///
        /// Рисует блок ориентации заголовков Work Tab исходными вызовами радиокнопки,
        /// превью и угла наклона. Эти элементы вне пяти перерисованных строк.
        /// </summary>
        static void DrawWorkTabHeaderSection(Listing_Standard listing)
        {
            listing.Gap(12f);
            Rect radioRow = listing.GetRect(28f);
            Vector2 previewSize = (Vector2)headerPreviewSize.GetValue(null);
            Rect previewRow = listing.GetRect(previewSize.y + 34f);
            string[] names = { "Inclined", "Vertical", "VerticalRotated", "Horizontal" };
            string[] keys =
            {
                "WorkTab.Header.Inclined",
                "WorkTab.Header.Vertical",
                "WorkTab.Header.VerticalRotated",
                "WorkTab.Header.Horizontal",
            };
            float columnWidth = radioRow.width / names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                object orientation = Enum.Parse(headerOrientationType, names[i]);
                string label = keys[i].Translate();
                Rect column = new Rect(
                    radioRow.x + columnWidth * i,
                    radioRow.y,
                    columnWidth,
                    previewRow.yMax - radioRow.y);
                workTabRadio.Invoke(null, new object[] { column, radioRow, previewRow, label, orientation });
                TooltipHandler.TipRegion(column, (keys[i] + "TT").Translate());
            }

            object current = workTabHeaderOrientation.GetValue(null);
            if (current != null && current.ToString() == "Inclined")
            {
                workTabInclinedSlider.Invoke(null, new object[] { listing });
            }
        }

        static void DrawLocks(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            DrawSeparator(listing, width);

            int age = (int)locksChildAge.GetValue(null);
            float ageValue = age;
            DrawSliderRow(
                listing,
                width,
                "Locks_ChildrenLock".Translate(age),
                ref ageValue,
                0f,
                18f,
                1f,
                "Lock_ChildrenLock_Description".Translate());
            locksChildAge.SetValue(null, (int)ageValue);
            DrawSeparator(listing, width);

            DrawStaticCheck(listing, width, locksPrisonBreak, "Locks_PrisonBreak", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, locksSlaveRebel, "Locks_SlaveRebel", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, locksAlwaysPens, "Locks_AlwaysPensDoor",
                "Locks_AlwaysPensDoor_Description");
            DrawSeparator(listing, width);
            if (ModsConfig.AnomalyActive)
            {
                DrawStaticCheck(listing, width, locksAnomalies, "Locks_AnomaliesIgnoreLocks",
                    "Locks_AnomaliesIgnoreLocks_Description");
                DrawSeparator(listing, width);
            }

            DrawStaticCheck(listing, width, locksDebug, "Locks_DebugWidget", "Locks_DebugWidget_Description");
            DrawSeparator(listing, width);
            listing.End();
        }

        static void DrawNumbers(object instance, Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersShowMore, "Numbers_showMoreInfoThanVanilla", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersHideWildlife, "Numbers_coolerThanTheWildlifeTab", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersHideAnimals, "Numbers_coolerThanTheAnimalTab", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersClickSelect, "Numbers_pawnTableClickSelect",
                "Numbers_pawnTableClickSelect_Desc");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersHighlight, "Numbers_pawnTableHighSelected",
                "Numbers_pawnTableHighSelected_Desc");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersTinyFont, "Numbers_useSmolFont", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, numbersWildMen, "Numbers_showWildMenTable", null);
            DrawSeparator(listing, width);

            float maxHeight = (float)numbersMaxHeight.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "Numbers_maxTableHeight".Translate() + " " + maxHeight.ToStringPercent(),
                ref maxHeight,
                0.3f,
                1f,
                -1f,
                null);
            numbersMaxHeight.SetValue(null, maxHeight);
            DrawSeparator(listing, width);
            listing.End();

            if (Current.ProgramState == ProgramState.Playing)
            {
                numbersDrawReset.Invoke(null, new object[] { inRect });
            }

            numbersDrawStored.Invoke(instance, new object[] { inRect });
        }

        static void DrawWhatsMissing(object instance, Rect rect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(rect);
            float width = listing.ColumnWidth;
            DrawSeparator(listing, width);

            bool hideZero = (bool)whatsMissingHideZero.GetValue(instance);
            DrawCheckRow(
                listing,
                width,
                "WhatsMissing.Settings.HideZeroCountIngredients".Translate(),
                ref hideZero,
                null);
            whatsMissingHideZero.SetValue(instance, hideZero);
            DrawSeparator(listing, width);

            int maxWidth = (int)whatsMissingMaxWidth.GetValue(instance);
            string buffer = (string)whatsMissingWidthBuffer.GetValue(instance);
            DrawIntRow(
                listing,
                width,
                "WhatsMissing.Settings.MaxTooltipsWidth".Translate(),
                ref maxWidth,
                ref buffer,
                0,
                1000000000,
                null);
            whatsMissingMaxWidth.SetValue(instance, maxWidth);
            whatsMissingWidthBuffer.SetValue(instance, buffer);
            DrawSeparator(listing, width);
            listing.End();
        }

        static void DrawUsefulMarks(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, usefulDrawBar, "DrawMarksOnColonistBar", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, usefulDrawWorld, "DrawMarksInWorld", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, usefulDrawTitles, "DrawTitlesOnColonistBar", null);
            DrawSeparator(listing, width);

            Rect note = listing.GetRect(RowHeight);
            Color previous = GUI.color;
            GUI.color = Color.gray;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(note, "WhereToEnableTitlesUnderPawnName".Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = previous;
            listing.Gap(RowGap);
            DrawSeparator(listing, width);

            DrawStaticCheck(listing, width, usefulAllowNonHumans, "AllowTagNonHumans", null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, usefulAlwaysShowName, "AlwaysShowPawnNameIfMarked", null);
            DrawSeparator(listing, width);

            float shadow = (float)usefulShadow.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "IconShadowOffset".Translate(Mathf.RoundToInt(shadow)),
                ref shadow,
                0f,
                3f,
                1f,
                null);
            usefulShadow.SetValue(null, Mathf.Clamp(Mathf.Round(shadow), 0f, 3f));
            DrawSeparator(listing, width);

            float iconSize = (float)usefulIconSize.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "IconSizeMultiplier".Translate(iconSize.ToString("F1")),
                ref iconSize,
                1f,
                3f,
                -1f,
                null);
            usefulIconSize.SetValue(null, Mathf.Clamp(iconSize, 1f, 3f));
            DrawSeparator(listing, width);

            float updateRate = (float)usefulUpdateRate.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "ConditionUpdateRate".Translate(updateRate.ToString("F1")),
                ref updateRate,
                0.1f,
                2f,
                0.1f,
                null);
            usefulUpdateRate.SetValue(null, Mathf.Clamp(Mathf.Round(updateRate / 0.1f) * 0.1f, 0.1f, 2f));
            DrawSeparator(listing, width);

            DrawStaticCheck(listing, width, usefulBottomMarks, "BottomMarksUnderWeaponOnPortrait", null);
            DrawSeparator(listing, width);

            float weaponOffset = (float)usefulWeaponOffset.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "WeaponUnderPortraitOffset".Translate(weaponOffset),
                ref weaponOffset,
                0f,
                50f,
                -1f,
                null);
            usefulWeaponOffset.SetValue(null, weaponOffset);
            DrawSeparator(listing, width);

            if (ModsConfig.BiotechActive)
            {
                bool hideGenes = (bool)usefulHideGenes.GetValue(null);
                bool shown = hideGenes;
                DrawCheckRow(listing, width, "HideCosmeticGenes".Translate(), ref shown, null);
                if (hideGenes != shown)
                {
                    if (Current.ProgramState == ProgramState.Playing)
                    {
                        Messages.Message("ChangeFromMainMenu".Translate(), MessageTypeDefOf.RejectInput, false);
                        SoundStarter.PlayOneShotOnCamera(SoundDefOf.Click, null);
                    }
                    else
                    {
                        usefulHideGenes.SetValue(null, shown);
                        usefulAssetsReload.Invoke(null, null);
                    }
                }

                DrawSeparator(listing, width);
            }

            listing.End();
        }

        static void DrawAdaptiveStorage(Rect inRect)
        {
            Rect view = inRect;
            bool scroll = adaptiveStorageScrollHeight > inRect.height;
            if (scroll)
            {
                view.width -= 16f;
            }

            Widgets.BeginScrollView(
                inRect,
                ref adaptiveStorageScroll,
                new Rect(0f, 0f, view.width, Mathf.Max(adaptiveStorageScrollHeight, inRect.height)));
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(new Rect(0f, 0f, view.width, 10000f));
            float width = listing.ColumnWidth;

            DrawSectionHeader(
                listing,
                width,
                "ASF_SettingContentsTabSelection".Translate(),
                "ASF_SettingContentsTabDescription".Translate(),
                false);

            Type currentTab = asfContentsTabType.GetValue(null, null) as Type;
            IEnumerable tabs = asfKnownTabs.GetValue(null, null) as IEnumerable;
            if (tabs != null)
            {
                foreach (object tab in tabs)
                {
                    if (tab == null)
                    {
                        continue;
                    }

                    Type tabType = tab.GetType();
                    string label = ContentsTabLabel(tabType);
                    bool selected = currentTab == tabType;
                    if (DrawRadioRow(listing, width, label, selected, null))
                    {
                        asfContentsTabType.SetValue(null, tabType, null);
                    }

                    DrawSeparator(listing, width);
                }
            }

            if (DrawRadioRow(
                    listing,
                    width,
                    "None".Translate(),
                    currentTab == typeof(Building_Storage),
                    null))
            {
                asfContentsTabType.SetValue(null, typeof(Building_Storage), null);
            }

            DrawSeparator(listing, width);

            DrawStaticCheck(
                listing,
                width,
                asfAutomaticallyOpen,
                "ASF_AutomaticallyOpenContentsTab",
                "ASF_AutomaticallyOpenContentsTabDescription");
            DrawSeparator(listing, width);

            DrawSectionHeader(
                listing,
                width,
                "ASF_DefaultLabelStyleSetting".Translate(),
                "ASF_DefaultLabelStyleDescription".Translate(),
                true);

            object currentStyle = asfContentLabelStyle.GetValue(null, null);
            string styleName = asfContentLabelStyleName.GetValue(null) as string;
            foreach (Def def in LabelStyleDefs())
            {
                bool selected = currentStyle == def ||
                    (styleName.NullOrEmpty() && def.defName == "Automatic");
                if (DrawRadioRow(listing, width, def.LabelCap, selected, def.description))
                {
                    asfSetLabelStyle.Invoke(null, new object[] { def });
                }

                DrawSeparator(listing, width);
            }

            bool hideZoomed = (bool)asfHideZoomed.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                "ASF_HideLabelsZoomSetting".Translate(),
                ref hideZoomed,
                "ASF_HideLabelsZoomDescription".Translate());
            asfHideZoomed.SetValue(null, hideZoomed);
            DrawSeparator(listing, width);

            if (hideZoomed)
            {
                int[] steps = asfZoomSteps.GetValue(null) as int[];
                int zoom = (int)asfZoomLevel.GetValue(null);
                int index = steps == null ? 0 : Array.IndexOf(steps, zoom);
                if (index < 0)
                {
                    index = 0;
                }

                float slider = index;
                string zoomText = string.Empty;
                if (steps != null && index < steps.Length)
                {
                    zoomText = ((float)asfZoomValue.Invoke(null, new object[] { steps[index] })).ToString();
                }

                DrawSliderRow(
                    listing,
                    width,
                    "ASF_MaxZoomLevelSetting".Translate() + " " + zoomText,
                    ref slider,
                    0f,
                    steps == null ? 9f : steps.Length - 1,
                    1f,
                    "ASF_MaxZoomLevelDescription".Translate());
                int next = Mathf.Clamp(Mathf.RoundToInt(slider), 0, steps == null ? 0 : steps.Length - 1);
                if (steps != null && steps.Length > 0)
                {
                    asfZoomLevel.SetValue(null, steps[next]);
                }

                DrawSeparator(listing, width);
            }

            DrawStaticCheck(
                listing,
                width,
                asfHideMouseOver,
                "ASF_HideLabelsMouseOverSetting",
                "ASF_HideLabelsMouseOverDescription");
            DrawSeparator(listing, width);

            adaptiveStorageScrollHeight = listing.CurHeight + 8f;
            listing.End();
            Widgets.EndScrollView();
        }

        static string ContentsTabLabel(Type tabType)
        {
            foreach (ModContentPack pack in LoadedModManager.RunningModsListForReading)
            {
                if (pack.assemblies.loadedAssemblies.Contains(tabType.Assembly))
                {
                    return pack.Name;
                }
            }

            return tabType.Name;
        }

        static void DrawAlienRace(Rect inRect)
        {
            object settings = alienRaceSettingsField.GetValue(null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            bool textureLogs = (bool)alienRaceTextureLogs.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "HAR.Options.TextureLoadingLogs_Label".Translate(),
                ref textureLogs,
                "HAR.Options.TextureLoadingLogs_Tooltip".Translate());
            alienRaceTextureLogs.SetValue(settings, textureLogs);
            DrawSeparator(listing, width);

            bool randomize = (bool)alienRaceRandomize.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "HAR.Options.RandomizeStartingPawns_Label".Translate(),
                ref randomize,
                "HAR.Options.RandomizeStartingPawns_Tooltip".Translate());
            alienRaceRandomize.SetValue(settings, randomize);
            DrawSeparator(listing, width);
            listing.End();
        }

        static bool IsAllowToolPack(object dialog)
        {
            if (dialog == null || allowToolPackField == null)
            {
                return false;
            }

            object pack = allowToolPackField.GetValue(dialog);
            if (pack == null)
            {
                return false;
            }

            string id = allowToolPackId.GetValue(pack, null) as string;
            return string.Equals(id, AllowToolModId, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Redraws the Allow Tool HugsLib window. Hover-only info and menu buttons stay on
        /// the hovered row, immediately left of that row's control.
        ///
        /// Перерисовывает окно HugsLib для Allow Tool. Кнопки сведений и меню остаются на
        /// пункте под курсором, сразу слева от элемента этого пункта.
        /// </summary>
        static void DrawAllowTool(object dialog, Rect inRect)
        {
            object pack = allowToolPackField.GetValue(dialog);
            Vector2 closeButSize = Window.CloseButSize;
            Rect outer = GenUI.ContractedBy(
                new Rect(0f, 0f, inRect.width, inRect.height - (closeButSize.y + 10f)),
                10f);
            GUI.BeginGroup(outer);

            Rect title = new Rect(0f, 0f, outer.width, 40f);
            Text.Font = GameFont.Medium;
            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(title, "HugsLib_settings_windowTitle".Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            Text.Font = GameFont.Small;

            float contentHeight = (float)allowToolHeightField.GetValue(dialog);
            Rect scrollOut = new Rect(0f, 40f, outer.width, outer.height - 40f);
            bool scroll = contentHeight > scrollOut.height;
            Vector2 scrollPosition = (Vector2)allowToolScrollField.GetValue(dialog);
            Rect view = new Rect(0f, 0f, scrollOut.width - (scroll ? 18f : 0f), contentHeight);
            Widgets.BeginScrollView(scrollOut, ref scrollPosition, view, true);

            float curY = 0f;
            DrawAllowToolHeader(pack, view.width, ref curY);

            IList handles = allowToolHandlesField.GetValue(dialog) as IList;
            if (handles != null)
            {
                for (int i = 0; i < handles.Count; i++)
                {
                    object handle = handles[i];
                    if (handle == null || (bool)allowToolHandleNeverVisible.GetValue(handle, null))
                    {
                        continue;
                    }

                    if (!AllowToolHandleVisible(handle))
                    {
                        continue;
                    }

                    DrawAllowToolHandle(handle, view.width, ref curY);
                }
            }

            Widgets.EndScrollView();
            allowToolScrollField.SetValue(dialog, scrollPosition);
            allowToolHeightField.SetValue(dialog, curY);
            GUI.EndGroup();

            Text.Font = GameFont.Small;
            Rect reset = new Rect(0f, inRect.height - closeButSize.y, closeButSize.x, closeButSize.y);
            if (Widgets.ButtonText(reset, "HugsLib_settings_resetAll".Translate()))
            {
                string packName = AllowToolPackName(pack);
                Find.WindowStack.Add(new Dialog_Confirm(
                    "HugsLib_settings_resetMod_prompt".Translate(packName),
                    () => ResetAllowToolHandles(pack)));
            }

            Rect close = new Rect(
                inRect.width - closeButSize.x,
                inRect.height - closeButSize.y,
                closeButSize.x,
                closeButSize.y);
            bool closing = (bool)allowToolClosingField.GetValue(dialog);
            if (closing)
            {
                allowToolClosingField.SetValue(dialog, false);
                Window window = dialog as Window;
                if (window != null)
                {
                    window.Close(true);
                }
            }

            if (Widgets.ButtonText(close, "CloseButton".Translate()))
            {
                GUI.FocusControl(null);
                allowToolClosingField.SetValue(dialog, true);
            }
        }

        static void DrawAllowToolHeader(object pack, float width, ref float curY)
        {
            Rect row = new Rect(0f, curY, width, 40f);
            if (Mouse.IsOver(row))
            {
                Widgets.DrawHighlight(row);
            }

            Rect label = row.ContractedBy(4f);
            Text.Font = GameFont.Medium;
            string name = AllowToolPackName(pack);
            Widgets.Label(label, name);
            Text.Font = GameFont.Small;

            IEnumerable menu = allowToolPackMenu.GetValue(pack, null) as IEnumerable;
            if (menu != null)
            {
                Vector2 topRight = new Vector2(width - 4f, curY + 4f);
                object clicked = allowToolHoverButton.Invoke(null, new object[] { topRight, true, true });
                if (clicked is bool && (bool)clicked)
                {
                    allowToolContextMenu.Invoke(
                        null,
                        new object[] { null, (Action)(() => { }), (Action)(() => { }), menu });
                }
            }

            curY += 40f;
            Color previous = GUI.color;
            GUI.color = new Color(0.3f, 0.3f, 0.3f);
            Widgets.DrawLineHorizontal(0f, curY, width);
            GUI.color = previous;
            curY += 4f;
        }

        static string AllowToolPackName(object pack)
        {
            string name = allowToolPackName.GetValue(pack, null) as string;
            return name.NullOrEmpty() ? "HugsLib_setting_unnamed_mod".Translate().ToString() : name;
        }

        static bool AllowToolHandleVisible(object handle)
        {
            Delegate predicate = allowToolHandleVisible.GetValue(handle, null) as Delegate;
            if (predicate == null)
            {
                return true;
            }

            try
            {
                return (bool)predicate.DynamicInvoke();
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks] Allow Tool visibility check failed: " + ex);
                return false;
            }
        }

        static void DrawAllowToolHandle(object handle, float width, ref float curY)
        {
            Rect row = new Rect(0f, curY, width, RowHeight);
            bool hovered = Mouse.IsOver(row);
            if (hovered)
            {
                Widgets.DrawHighlight(row);
            }

            Delegate fullDrawer = allowToolHandleCustomFull.GetValue(handle, null) as Delegate;
            float controlLeft = row.xMax;
            if (fullDrawer != null)
            {
                try
                {
                    fullDrawer.DynamicInvoke(row.ContractedBy(3f));
                }
                catch (Exception ex)
                {
                    Log.Error("[HSK kebab tweaks] Allow Tool full drawer failed: " + ex);
                }
            }
            else
            {
                controlLeft = DrawAllowToolDefaultHandle(handle, row);
            }

            if (hovered)
            {
                DrawAllowToolHoverMenu(handle, row, controlLeft);
            }

            curY += RowHeight;
            DrawAllowToolSeparator(width, curY);
            curY += 1f + RowGap;
        }

        static float DrawAllowToolDefaultHandle(object handle, Rect row)
        {
            string title = allowToolHandleTitle.GetValue(handle, null) as string ?? string.Empty;
            Delegate custom = allowToolHandleCustom.GetValue(handle, null) as Delegate;
            Type valueType = allowToolHandleValueType.GetValue(handle, null) as Type;
            float controlWidth = custom == null && valueType == typeof(bool) ? 24f : AllowToolWideControlWidth;
            if (controlWidth > row.width * 0.5f)
            {
                controlWidth = row.width * 0.5f;
            }

            float controlLeft = row.xMax - controlWidth;
            Rect label = new Rect(row.x, row.y, Mathf.Max(0f, controlLeft - row.x - 6f), row.height);
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(label, title);
            Text.Anchor = TextAnchor.UpperLeft;

            if (custom != null)
            {
                Rect button = new Rect(
                    controlLeft,
                    row.y + (row.height - NumericFieldHeight) / 2f,
                    controlWidth,
                    NumericFieldHeight);
                try
                {
                    custom.DynamicInvoke(button);
                }
                catch (Exception ex)
                {
                    Log.Error("[HSK kebab tweaks] Allow Tool custom drawer failed: " + ex);
                }

                return button.x;
            }

            if (valueType == typeof(bool))
            {
                bool value = bool.Parse((string)allowToolHandleString.GetValue(handle, null));
                bool shown = value;
                Widgets.Checkbox(controlLeft, row.y + (row.height - 24f) / 2f, ref shown);
                if (shown != value)
                {
                    allowToolHandleString.SetValue(handle, shown.ToString(), null);
                }

                return controlLeft;
            }

            if (valueType == typeof(int))
            {
                Rect spinner = new Rect(
                    controlLeft,
                    row.y + (row.height - NumericFieldHeight) / 2f,
                    controlWidth,
                    NumericFieldHeight);
                DrawAllowToolSpinner(handle, spinner);
                return spinner.x;
            }

            Rect field = new Rect(
                controlLeft,
                row.y + (row.height - NumericFieldHeight) / 2f,
                controlWidth,
                NumericFieldHeight);
            DrawAllowToolText(handle, field);
            return field.x;
        }

        static void DrawAllowToolSpinner(object handle, Rect rect)
        {
            AllowToolInput input = AllowToolInputFor(handle);
            float height = rect.height;
            Rect minus = new Rect(rect.x, rect.y, height, height);
            Rect plus = new Rect(rect.xMax - height, rect.y, height, height);
            int increment = (int)allowToolHandleSpinner.GetValue(handle, null);
            if (Widgets.ButtonText(minus, "-"))
            {
                int parsed;
                if (int.TryParse(input.InputValue, out parsed))
                {
                    input.InputValue = (parsed - increment).ToString();
                }

                input.ValidationScheduled = true;
            }

            if (Widgets.ButtonText(plus, "+"))
            {
                int parsed;
                if (int.TryParse(input.InputValue, out parsed))
                {
                    input.InputValue = (parsed + increment).ToString();
                }

                input.ValidationScheduled = true;
            }

            Rect field = new Rect(rect.x + height + 1f, rect.y, rect.width - height * 2f - 2f, rect.height);
            DrawAllowToolText(handle, field);
        }

        static void DrawAllowToolText(object handle, Rect rect)
        {
            AllowToolInput input = AllowToolInputFor(handle);
            string current = (string)allowToolHandleString.GetValue(handle, null);
            if (GUI.GetNameOfFocusedControl() != input.ControlName &&
                !input.ValidationScheduled &&
                input.InputValue != current)
            {
                input.InputValue = current;
                input.BadInput = false;
            }

            GUI.SetNextControlName(input.ControlName);
            input.InputValue = Widgets.TextField(rect, input.InputValue);
            bool focused = GUI.GetNameOfFocusedControl() == input.ControlName;
            if (focused)
            {
                input.ValidationScheduled = true;
                if (Event.current.type == EventType.KeyDown &&
                    (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter))
                {
                    focused = false;
                }
            }

            if (input.ValidationScheduled && !focused)
            {
                try
                {
                    Delegate validator = allowToolHandleValidator.GetValue(handle, null) as Delegate;
                    if (validator != null && !(bool)validator.DynamicInvoke(input.InputValue))
                    {
                        input.BadInput = true;
                    }
                    else
                    {
                        input.BadInput = false;
                        allowToolHandleString.SetValue(handle, input.InputValue, null);
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("[HSK kebab tweaks] Allow Tool value check failed: " + ex);
                }

                input.ValidationScheduled = false;
            }

            if (input.BadInput)
            {
                Color previous = GUI.color;
                GUI.color = new Color(0.9f, 0.1f, 0.1f, 1f);
                Widgets.DrawBox(rect, 1);
                GUI.color = previous;
            }
        }

        static AllowToolInput AllowToolInputFor(object handle)
        {
            AllowToolInput input;
            if (!allowToolInputs.TryGetValue(handle, out input))
            {
                input = new AllowToolInput();
                input.ControlName = "kebabAllowTool" + handle.GetHashCode();
                input.InputValue = (string)allowToolHandleString.GetValue(handle, null);
                allowToolInputs[handle] = input;
            }

            return input;
        }

        static void DrawAllowToolHoverMenu(object handle, Rect row, float controlLeft)
        {
            string description = allowToolHandleDescription.GetValue(handle, null) as string;
            bool canReset = (bool)allowToolHandleCanReset.GetValue(handle, null) &&
                !(bool)allowToolHandleUnsaved.GetValue(handle, null);
            IEnumerable extra = allowToolHandleMenu.GetValue(handle, null) as IEnumerable;
            bool menuEnabled = canReset || extra != null;
            Vector2 topRight = new Vector2(
                controlLeft - 3f,
                row.y + (row.height - 32f) / 2f);
            object clicked = allowToolHoverMenu.Invoke(
                null,
                new object[] { topRight, description, menuEnabled, extra != null });
            if (!(clicked is bool) || !(bool)clicked)
            {
                return;
            }

            string resetLabel = canReset ? "HugsLib_settings_resetValue".Translate().ToString() : null;
            allowToolContextMenu.Invoke(
                null,
                new object[]
                {
                    resetLabel,
                    (Action)(() => ResetAllowToolHandle(handle)),
                    (Action)(() => { }),
                    extra,
                });
        }

        static void ResetAllowToolHandle(object handle)
        {
            if (handle == null ||
                !(bool)allowToolHandleCanReset.GetValue(handle, null) ||
                (bool)allowToolHandleHasDefault.Invoke(handle, null))
            {
                return;
            }

            allowToolHandleReset.Invoke(handle, null);
            allowToolInputs.Remove(handle);
            Messages.Message(
                "HugsLib_settings_resetSuccessMessage".Translate(1),
                MessageTypeDefOf.TaskCompletion,
                true);
        }

        static void ResetAllowToolHandles(object pack)
        {
            int count = 0;
            IEnumerable handles = AccessTools.Property(pack.GetType(), "Handles").GetValue(pack, null) as IEnumerable;
            if (handles == null)
            {
                return;
            }

            foreach (object handle in handles)
            {
                if (handle == null ||
                    !(bool)allowToolHandleCanReset.GetValue(handle, null) ||
                    (bool)allowToolHandleHasDefault.Invoke(handle, null))
                {
                    continue;
                }

                allowToolHandleReset.Invoke(handle, null);
                allowToolInputs.Remove(handle);
                count++;
            }

            if (count > 0)
            {
                Messages.Message(
                    "HugsLib_settings_resetSuccessMessage".Translate(count),
                    MessageTypeDefOf.TaskCompletion,
                    true);
            }
        }

        static void DrawAllowToolSeparator(float width, float y)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            Color previous = GUI.color;
            GUI.color = SeparatorColor;
            GUI.DrawTexture(new Rect(0f, y, width, 1f), BaseContent.WhiteTex);
            GUI.color = previous;
        }

        static void DrawAndroids(object mod, Rect inRect)
        {
            object settings = AccessTools.Field(androidsSettingsType, "Instance").GetValue(null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            bool eyeGlow = (bool)androidsEyeGlow.GetValue(settings);
            DrawCheckRow(listing, width, "AndroidSettingsEyeGlow".Translate(), ref eyeGlow, null);
            androidsEyeGlow.SetValue(settings, eyeGlow);
            DrawSeparator(listing, width);

            bool explode = (bool)androidsExplode.GetValue(settings);
            DrawCheckRow(listing, width, "AndroidSettingsExplodeOnDeath".Translate(), ref explode, null);
            androidsExplode.SetValue(settings, explode);
            DrawSeparator(listing, width);

            float radius = (float)androidsRadius.GetValue(settings);
            string buffer = androidsRadiusBuffer.GetValue(mod) as string;
            if (buffer.NullOrEmpty())
            {
                buffer = radius.ToString();
            }

            DrawFloatRow(
                listing,
                width,
                "AndroidSettingsExplosionRadius".Translate(),
                ref radius,
                ref buffer,
                1.25f,
                GenRadial.MaxRadialPatternRadius,
                null);
            androidsRadius.SetValue(settings, radius);
            androidsRadiusBuffer.SetValue(mod, buffer);
            DrawSeparator(listing, width);

            bool compat = (bool)androidsCompat.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "AndroidSettingsDroidCompatibilityMode".Translate(),
                ref compat,
                "AndroidSettingsDroidCompatibilityModeTooltip".Translate());
            androidsCompat.SetValue(settings, compat);
            DrawSeparator(listing, width);

            bool detonate = (bool)androidsDetonate.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "AndroidSettingsDroidDetonationDialog".Translate(),
                ref detonate,
                "AndroidSettingsDroidDetonationDialogTooltip".Translate());
            androidsDetonate.SetValue(settings, detonate);
            DrawSeparator(listing, width);

            bool wear = (bool)androidsWear.GetValue(settings);
            DrawCheckRow(listing, width, "AndroidSettingsDroidWearDown".Translate(), ref wear, null);
            androidsWear.SetValue(settings, wear);
            DrawSeparator(listing, width);

            bool quadrum = (bool)androidsWearQuadrum.GetValue(settings);
            DrawCheckRow(listing, width, "AndroidSettingsDroidWearDownQuadrum".Translate(), ref quadrum, null);
            androidsWearQuadrum.SetValue(settings, quadrum);
            DrawSeparator(listing, width);
            listing.End();
        }

        static void DrawAnimalTab(Rect canvas)
        {
            object settings = animalTabSettingsProperty.GetValue(null, null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(canvas);
            float width = listing.ColumnWidth;
            bool contrast = (bool)animalTabHighContrast.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "Fluffy.AnimalTab.HighContrast".Translate(),
                ref contrast,
                "Fluffy.AnimalTab.HighContrast.Tooltip".Translate());
            animalTabHighContrast.SetValue(settings, contrast);
            DrawSeparator(listing, width);
            listing.End();
        }

        static MethodInfo AnimalControlsGetComponent()
        {
            MethodInfo[] methods = typeof(Game).GetMethods(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < methods.Length; i++)
            {
                MethodInfo candidate = methods[i];
                if (candidate.Name == "GetComponent" &&
                    candidate.DeclaringType == typeof(Game) &&
                    candidate.IsGenericMethodDefinition &&
                    candidate.GetParameters().Length == 0)
                {
                    return candidate;
                }
            }

            return null;
        }

        static void DrawAnimalControls(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            DrawStaticCheck(
                listing,
                width,
                animalControlsFeedPlants,
                "ac_allow_feeding_with_plants_label",
                "ac_allow_feeding_with_plants_note");
            DrawSeparator(listing, width);
            DrawStaticCheck(
                listing,
                width,
                animalControlsPreferCorpses,
                "ac_animals_prefer_corpses",
                "ac_animals_prefer_corpses_note");
            DrawSeparator(listing, width);
            DrawStaticCheck(
                listing,
                width,
                animalControlsPayAttention,
                "ac_animals_pay_attention_label",
                "ac_animals_pay_attention_note");
            DrawSeparator(listing, width);

            float nutrition = (float)animalControlsNutrition.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "ac_nutrition_limit_per_piece".Translate(Math.Round(nutrition, 2).ToString()),
                ref nutrition,
                0f,
                10f,
                -1f,
                null);
            animalControlsNutrition.SetValue(null, nutrition);
            DrawSeparator(listing, width);

            Game game = Current.Game;
            object component = null;
            MethodInfo getComponent = AnimalControlsGetComponent();
            if (game != null && getComponent != null && animalControlsRestrictionsType != null &&
                animalControlsDefaultsMenu != null)
            {
                component = getComponent.MakeGenericMethod(animalControlsRestrictionsType).Invoke(game, null);
            }

            float defaultsY = listing.CurHeight;
            if (component != null)
            {
                DrawLabelRow(listing, width, "AnimalControlsDefaultsLabel".Translate(), null);
            }

            listing.End();
            if (component != null)
            {
                animalControlsDefaultsMenu.Invoke(
                    null,
                    new object[]
                    {
                        new Rect(0f, defaultsY + RowHeight, inRect.width, inRect.height),
                        true,
                    });
            }
        }

        static void DrawAnimalsAreFun(object mod, Rect inRect)
        {
            Vector2 scroll = (Vector2)animalsAreFunScroll.GetValue(mod);
            Rect region = (Rect)animalsAreFunScrollRegion.GetValue(mod);
            Widgets.BeginScrollView(inRect, ref scroll, region, true);
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(region);
            float width = listing.ColumnWidth;

            DrawSectionHeader(listing, width, "RequirementsCategory".Translate(), null, false);
            DrawStaticCheck(listing, width, aafMustBeCute, "MustBeCute", "MustBeCuteTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, aafAllowExotic, "AllowExoticPets", "AllowExoticPetsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, aafAllowCross, "AllowCrossFaction", "AllowCrossFactionTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, aafAllowNonColonist, "AllowNonColonist", "AllowNonColonistTooltip");
            DrawSeparator(listing, width);

            DrawAnimalsAreFunPercentSlider(listing, width, aafMinConsciousness, "MinConsciousness", 0.1f, 1f, null);
            DrawSeparator(listing, width);
            DrawAnimalsAreFunPercentSlider(listing, width, aafMinMoving, "MinMoving", 0.1f, 1f, null);
            DrawSeparator(listing, width);
            DrawAnimalsAreFunPercentSlider(
                listing,
                width,
                aafMaxBodySize,
                "MaxBodySize",
                0.1f,
                (float)aafMaxBodySizeRange.GetValue(null),
                null);
            DrawSeparator(listing, width);
            DrawAnimalsAreFunPercentSlider(listing, width, aafMaxWildness, "MaxWildness", 0.1f, 1f, null);
            DrawSeparator(listing, width);

            float preference = (float)aafBondedPreference.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "BondedAnimalsPreference".Translate(FormatAnimalsAreFunPercent(preference)),
                ref preference,
                0f,
                1f,
                -1f,
                "BondedAnimalsPreferenceTooltip".Translate());
            aafBondedPreference.SetValue(null, Mathf.Clamp(preference, 0f, 1f));
            DrawAnimalsAreFunPreferenceLabels(listing, width);
            DrawSeparator(listing, width);

            DrawStaticCheck(
                listing,
                width,
                aafBondedMustBeCute,
                "BondedAnimalsMustBeCute",
                "BondedAnimalsMustBeCuteTooltip");
            DrawSeparator(listing, width);

            DrawSectionHeader(listing, width, "ExperimentalCategory".Translate(), null, true);
            DrawStaticCheck(listing, width, aafAllowHumanLike, "AllowHumanLike", "AllowHumanLikeTooltip");
            DrawSeparator(listing, width);

            DrawLabelRow(listing, width, "DebuggingCategory".Translate(), null);
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, aafShowDebug, "ShowDebugMessages", null);
            DrawSeparator(listing, width);

            int cache = (int)aafCacheTimeout.GetValue(null);
            float cacheSlider = cache;
            DrawSliderRow(
                listing,
                width,
                "CacheExpirationTimeout".Translate(cache),
                ref cacheSlider,
                (int)aafCacheTimeoutMin.GetValue(null),
                (int)aafCacheTimeoutMax.GetValue(null),
                1f,
                "CacheExpirationTimeoutTooltip".Translate());
            aafCacheTimeout.SetValue(
                null,
                Mathf.Clamp(
                    Mathf.RoundToInt(cacheSlider),
                    (int)aafCacheTimeoutMin.GetValue(null),
                    (int)aafCacheTimeoutMax.GetValue(null)));
            DrawSeparator(listing, width);

            float distance = (float)aafMaxDistance.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "MaximumAnimalDistance".Translate(distance),
                ref distance,
                (float)aafMaxDistanceMin.GetValue(null),
                (float)aafMaxDistanceMax.GetValue(null),
                -1f,
                "MaximumAnimalDistanceTooltip".Translate());
            aafMaxDistance.SetValue(
                null,
                Mathf.Clamp(
                    distance,
                    (float)aafMaxDistanceMin.GetValue(null),
                    (float)aafMaxDistanceMax.GetValue(null)));
            DrawSeparator(listing, width);

            Rect resetRow = listing.GetRect(RowHeight);
            if (Widgets.ButtonText(resetRow.RightHalf(), "Reset".Translate()))
            {
                aafReset.Invoke(null, null);
            }

            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(resetRow.LeftHalf(), "ResetToDefaults".Translate());
            Text.Anchor = TextAnchor.UpperLeft;

            listing.End();
            Widgets.EndScrollView();
            animalsAreFunScroll.SetValue(mod, scroll);
            region.height = listing.CurHeight + 50f;
            region.width = inRect.width - GUI.skin.verticalScrollbar.fixedWidth - 10f;
            animalsAreFunScrollRegion.SetValue(mod, region);
        }

        static void DrawAnimalsAreFunPercentSlider(
            Listing_Standard listing,
            float width,
            FieldInfo field,
            string labelKey,
            float min,
            float max,
            string tipKey)
        {
            float value = (float)field.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                labelKey.Translate(FormatAnimalsAreFunPercent(value)),
                ref value,
                min,
                max,
                -1f,
                tipKey.NullOrEmpty() ? null : tipKey.Translate());
            field.SetValue(null, Mathf.Clamp(value, min, max));
        }

        static string FormatAnimalsAreFunPercent(float value)
        {
            return string.Format("{0:0.00}", value * 100f);
        }

        /// <summary>
        /// Keeps the preference labels under the slider. That pair is taller than one
        /// standard row because the two labels stay on their own line.
        ///
        /// Оставляет подписи предпочтения под ползунком. Эта пара выше одной обычной
        /// строки, потому что две подписи остаются на своей линии.
        /// </summary>
        static void DrawAnimalsAreFunPreferenceLabels(Listing_Standard listing, float width)
        {
            Rect row = listing.GetRect(RowHeight);
            Rect slider = row.RightHalf();
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(new Rect(slider.x, row.y, slider.width / 2f, row.height), "DontCare".Translate());
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(
                new Rect(slider.x + slider.width / 2f, row.y, slider.width / 2f, row.height),
                "OnlyBonded".Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            listing.Gap(RowGap);
        }

        static void DrawAnimalsLogic(Rect inRect)
        {
            Rect view = inRect;
            bool scroll = animalsLogicScrollHeight > inRect.height;
            if (scroll)
            {
                view.width -= 16f;
            }

            Widgets.BeginScrollView(
                inRect,
                ref animalsLogicScroll,
                new Rect(0f, 0f, view.width, Mathf.Max(animalsLogicScrollHeight, inRect.height)));
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(new Rect(0f, 0f, view.width, 10000f));
            float width = listing.ColumnWidth;

            DrawStaticCheck(listing, width, alPreventEating, "ALConfigCuriosityEatingLabel", "ALConfigCuriosityEatingTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alHostilePredators, "ALConfigHostilePredatorsLabel", "ALConfigHostilePredatorsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alTastesLikeChicken, "ALConfigMeatConversionLabel", "ALConfigMeatConversionTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alShearCorpses, "ALConfigShearCorpsesLabel", "ALConfigShearCorpsesTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alMedicalAlerts, "ALConfigMedicalAlertsLabel", "ALConfigMedicalAlertsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alTradeTags, "ALConfigTradeHintsLabel", "ALConfigTradeHintsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alUseDispenser, "ALConfigAnimalsCanUseFoodDispenserLabel", "ALConfigAnimalsCanUseFoodDispenserTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alAlwaysShowRelations, "ALConfigAlwaysShowRelationsLabel", "ALConfigAlwaysShowRelationsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alTamingAge, "ALConfigTamingAgeFactorLabel", "ALConfigTamingAgeFactorTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alComeWhenCalled, "ALConfigComeWhenCalledLabel", "ALConfigComeWhenCalledTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alPlayWithAnimals, "ALConfigPlayWithAnimalsLabel", "ALConfigPlayWithAnimalsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alExtraStats, "ALConfigShowExtraDisplayStatsLabel", "ALConfigShowExtraDisplayStatsTooltip");
            DrawSeparator(listing, width);
            DrawStaticCheck(listing, width, alHuntingSpree, "ALConfigHuntingSpreeLabel", "ALConfigHuntingSpreeTooltip");
            DrawSeparator(listing, width);

            if ((bool)alHuntingSpree.GetValue(null))
            {
                float frequency = (float)alHuntingFrequency.GetValue(null);
                DrawSliderRow(
                    listing,
                    width,
                    "ALConfigHuntingSpreeFrequencyLabel".Translate(
                        GenText.ToStringPercent((float)Math.Round(frequency, 2))),
                    ref frequency,
                    0.1f,
                    3f,
                    -1f,
                    "ALConfigHuntingSpreeFrequencyTooltip".Translate());
                alHuntingFrequency.SetValue(null, frequency);
                DrawSeparator(listing, width);
            }

            float wildness = (float)alWildnessThreshold.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "ALConfigTamenessDecayThresholdLabel".Translate(
                    ((float)Math.Round(wildness, 3) * 100f).ToString()),
                ref wildness,
                0f,
                1f,
                -1f,
                "ALConfigTamenessDecayThresholdTooltip".Translate());
            alWildnessThreshold.SetValue(null, wildness);
            DrawSeparator(listing, width);

            float training = (float)alTrainingDecay.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "ALConfigTrainingDecaySpeedFactorLabel".Translate(
                    GenText.ToStringPercent((float)Math.Round(training, 3))),
                ref training,
                0.01f,
                2f,
                -1f,
                "ALConfigTrainingDecaySpeedFactorTooltip".Translate());
            alTrainingDecay.SetValue(null, training);
            DrawSeparator(listing, width);

            float haul = (float)alHaulMtb.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "ALConfigHaulingMTBLabel".Translate(
                    (float)Math.Round(Math.Round(haul * 40f) / 40.0, 2)),
                ref haul,
                0f,
                3f,
                -1f,
                "ALConfigHaulingMTBTooltip".Translate());
            alHaulMtb.SetValue(null, haul);
            DrawSeparator(listing, width);

            float toxic = (float)alToxicRot.GetValue(null);
            DrawSliderRow(
                listing,
                width,
                "ALConfigToxicBuildupRotLabel".Translate(
                    GenText.ToStringPercent((float)Math.Round(toxic, 3))),
                ref toxic,
                0f,
                1f,
                -1f,
                "ALConfigToxicBuildupRotTooltip".Translate());
            alToxicRot.SetValue(null, toxic);
            DrawSeparator(listing, width);

            animalsLogicScrollHeight = listing.CurHeight + 8f;
            listing.End();
            Widgets.EndScrollView();
        }

        static void DrawEnergyTab(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            bool updates = (bool)energyTabEnableUpdates.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                "EnergyTab_enableUpdates".Translate(),
                ref updates,
                "EnergyTab_enableUpdates_ToolTip".Translate());
            energyTabEnableUpdates.SetValue(null, updates);
            DrawSeparator(listing, width);

            bool combine = (bool)energyTabCombineMaxes.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                "EnergyTab_combineOverallMaxes".Translate(),
                ref combine,
                "EnergyTab_combineOverallMaxes_ToolTip".Translate());
            energyTabCombineMaxes.SetValue(null, combine);
            DrawSeparator(listing, width);

            int charts = (int)energyTabChartsRate.GetValue(null);
            float chartsSlider = charts;
            DrawSliderRow(
                listing,
                width,
                "EnergyTab_chartsUpdateRatePerTicks_Label".Translate(charts),
                ref chartsSlider,
                100f,
                4000f,
                100f,
                "EnergyTab_chartsUpdateRatePerTicks_ToolTip".Translate());
            energyTabChartsRate.SetValue(null, Mathf.RoundToInt(chartsSlider));
            DrawSeparator(listing, width);

            int defs = (int)energyTabDefsRate.GetValue(null);
            float defsSlider = defs;
            DrawSliderRow(
                listing,
                width,
                "EnergyTab_defsUpdateRatePerTicks_Label".Translate(defs),
                ref defsSlider,
                500f,
                10000f,
                500f,
                "EnergyTab_defsUpdateRatePerTicks_Tooltip".Translate());
            energyTabDefsRate.SetValue(null, Mathf.RoundToInt(defsSlider));
            DrawSeparator(listing, width);

            int brightness = (int)energyTabBrightness.GetValue(null);
            float brightnessSlider = brightness;
            DrawSliderRow(
                listing,
                width,
                "EnergyTab_panelBrightness_Label".Translate(brightness),
                ref brightnessSlider,
                50f,
                100f,
                5f,
                "EnergyTab_panelBrightness_Tooltip".Translate());
            energyTabBrightness.SetValue(null, Mathf.RoundToInt(brightnessSlider));

            DrawOriginalResetButton(
                listing,
                width,
                "EnergyTab_ResetButton".Translate(),
                ResetEnergyTab);
            listing.End();
        }

        static void ResetEnergyTab()
        {
            energyTabEnableUpdates.SetValue(null, true);
            energyTabCombineMaxes.SetValue(null, false);
            energyTabChartsRate.SetValue(null, 200);
            energyTabDefsRate.SetValue(null, 2000);
            energyTabBrightness.SetValue(null, 75);
        }

        /// <summary>
        /// Draws the five Mod Diff checkboxes in the same order as ConstructGui. The version
        /// line stays under those rows and is not one of the five settings.
        ///
        /// Рисует пять галочек Mod Diff в том же порядке, что ConstructGui. Строка версии
        /// остаётся под этими строками и не входит в пять настроек.
        /// </summary>
        static void DrawModDiff(Rect inRect)
        {
            object settings = modDiffSettingsProperty.GetValue(null, null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            bool ignoreSelf = (bool)modDiffIgnoreSelf.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "IgnoreSelfTitle".Translate(),
                ref ignoreSelf,
                "IgnoreSelfHint".Translate());
            modDiffIgnoreSelf.SetValue(settings, ignoreSelf);
            DrawSeparator(listing, width);

            bool steamSame = (bool)modDiffSteamSame.GetValue(settings);
            DrawCheckRow(listing, width, "SteamSameAsLocal".Translate(), ref steamSame, null);
            modDiffSteamSame.SetValue(settings, steamSame);
            DrawSeparator(listing, width);

            bool keepSelf = (bool)modDiffSelfPreservation.GetValue(settings);
            DrawCheckRow(listing, width, "KeepSelfLoaded".Translate(), ref keepSelf, null);
            modDiffSelfPreservation.SetValue(settings, keepSelf);
            DrawSeparator(listing, width);

            bool use14 = (bool)modDiffUse14Style.GetValue(settings);
            DrawCheckRow(listing, width, "Use_1_4_Style".Translate(), ref use14, null);
            modDiffUse14Style.SetValue(settings, use14);
            DrawSeparator(listing, width);

            bool altPalette = (bool)modDiffAltPalette.GetValue(settings);
            DrawCheckRow(listing, width, "AlternativePalette".Translate(), ref altPalette, null);
            modDiffAltPalette.SetValue(settings, altPalette);
            DrawSeparator(listing, width);

            string commit = modDiffCommitInfo.GetValue(null, null) as string;
            Rect version = listing.GetRect(RowHeight);
            GameFont previousFont = Text.Font;
            Color previousColor = GUI.color;
            Text.Font = GameFont.Tiny;
            GUI.color = new Color(1f, 1f, 1f, 0.5f);
            Text.Anchor = TextAnchor.MiddleRight;
            Widgets.Label(version, "Version: " + commit);
            Text.Anchor = TextAnchor.UpperLeft;
            GUI.color = previousColor;
            Text.Font = previousFont;
            listing.End();
        }

        static void DrawMending(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            bool progressive = (bool)mendingProgressive.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                "Mending_progressiveMending".Translate(),
                ref progressive,
                "Mending_progressiveMending_Tooltip".Translate());
            mendingProgressive.SetValue(null, progressive);
            DrawSeparator(listing, width);

            int bonus = (int)mendingSkillBonus.GetValue(null);
            float bonusSlider = bonus;
            DrawSliderRow(
                listing,
                width,
                "Mending_pawnFreeSkillBonus_Label".Translate(bonus),
                ref bonusSlider,
                0f,
                10f,
                1f,
                "Mending_pawnFreeSkillBonus_ToolTip".Translate(),
                "0",
                "10");
            mendingSkillBonus.SetValue(null, Mathf.RoundToInt(bonusSlider));
            DrawSeparator(listing, width);

            bool decrease = (bool)mendingDecreaseQuality.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                "Mending_decreaseQualityOnFail".Translate(),
                ref decrease,
                "Mending_decreaseQualityOnFail_Tooltip".Translate());
            mendingDecreaseQuality.SetValue(null, decrease);
            DrawSeparator(listing, width);

            bool removeDebuff = (bool)mendingRemoveDebuff.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                "Mending_allowToRemoveDebuff".Translate(),
                ref removeDebuff,
                "Mending_allowToRemoveDebuff_Tooltip".Translate());
            mendingRemoveDebuff.SetValue(null, removeDebuff);

            DrawOriginalResetButton(
                listing,
                width,
                "Mending_ResetButton".Translate(),
                ResetMending);
            listing.End();
        }

        static void ResetMending()
        {
            mendingProgressive.SetValue(null, true);
            mendingSkillBonus.SetValue(null, 5);
            mendingDecreaseQuality.SetValue(null, true);
            mendingRemoveDebuff.SetValue(null, false);
        }

        static void DrawPrepareLanding(object mod, Rect inRect)
        {
            object settings = prepareLandingOptions.GetValue(mod, null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            bool disableWorld = (bool)prepareLandingDisableWorld.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "PLGOPT_DisableWorldDataTitle".Translate(),
                ref disableWorld,
                "PLGOPT_DisableWorldDataDescription".Translate());
            prepareLandingDisableWorld.SetValue(settings, disableWorld);
            DrawSeparator(listing, width);

            bool disablePercent = (bool)prepareLandingDisablePercent.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "Disable Precise World Gen. %",
                ref disablePercent,
                "Disable Precise World Generation Percentage on the Create World parameter page.");
            prepareLandingDisablePercent.SetValue(settings, disablePercent);
            DrawSeparator(listing, width);
            listing.End();
        }

        static void DrawCommunicableDiseases(Rect inRect)
        {
            object settings = communicableSettings.GetValue(null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;

            bool immune = (bool)communicableImmune.GetValue(settings);
            DrawCheckRow(
                listing,
                width,
                "CD.ImmunePawnsDropGerms".Translate() + ": ",
                ref immune,
                "CD.ImmunePawnsDropGermsDesc".Translate());
            communicableImmune.SetValue(settings, immune);
            DrawSeparator(listing, width);

            float rate = (float)communicableRate.GetValue(settings);
            DrawSliderRow(
                listing,
                width,
                "CD_GermDropRate".Translate() + ": " + rate.ToString("0.##"),
                ref rate,
                0f,
                10f,
                0.1f,
                "CD_GermDropRateDesc".Translate(),
                "0x",
                "10x");
            communicableRate.SetValue(settings, rate);
            DrawSeparator(listing, width);
            listing.End();
        }

        /// <summary>
        /// Reads ContentLabelStyleDef from its own database. DefDatabase of Def does not
        /// contain those defs, so a scan of that list draws no label-style rows.
        ///
        /// Читает ContentLabelStyleDef из своей базы. В DefDatabase для Def этих дефов нет,
        /// поэтому обход того списка не рисует строки стиля подписи.
        /// </summary>
        static IEnumerable<Def> LabelStyleDefs()
        {
            foreach (Def def in GenDefDatabase.GetAllDefsInDatabaseForDef(asfLabelStyleDefType))
            {
                yield return def;
            }
        }

        static void DrawNicePlants(Rect inRect)
        {
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            bool dev = false;
            if (nicePlantsInDev != null)
            {
                try
                {
                    dev = (bool)nicePlantsInDev.Invoke(null, null);
                }
                catch (Exception ex)
                {
                    Log.Error("[HSK kebab tweaks] Nice Plants Menu dev check failed: " + ex);
                }
            }

            if (dev)
            {
                DrawStaticBool(listing, width, nicePlantsEnableMod, "DEV: Enable mod");
                DrawSeparator(listing, width);
            }

            int count = (int)nicePlantsCount.GetValue(null);
            float slider = count;
            DrawSliderRow(
                listing,
                width,
                "NPM_Settings_CountInRow".Translate() + ": " + count,
                ref slider,
                3f,
                7f,
                1f,
                null);
            nicePlantsCount.SetValue(null, Mathf.RoundToInt(slider));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, nicePlantsSplit, "NPM_Settings_SplitByCategories".Translate());
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, nicePlantsIcons, "NPM_Settings_ShowCategoryIcons".Translate());
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, nicePlantsAllInfo, "NPM_Settings_AlwaysShowAllInfo".Translate());
            DrawSeparator(listing, width);
            bool resize = (bool)nicePlantsResize.GetValue(null);
            bool shown = resize;
            DrawCheckRow(listing, width, "NPM_Settings_AllowResizeWindow".Translate(), ref shown, null);
            nicePlantsResize.SetValue(null, shown);
            DrawSeparator(listing, width);
            if (resize && !shown)
            {
                nicePlantsWindowSize.SetValue(null, new Vector2(780f, 490f));
                Messages.Message(
                    "NPM_Settings_ReopenWindow".Translate(),
                    MessageTypeDefOf.NeutralEvent);
            }

            listing.End();
        }

        static void DrawNonUnoPinata(Rect inRect)
        {
            Rect view = inRect;
            bool scroll = pinataScrollHeight > inRect.height;
            if (scroll)
            {
                view.width -= 16f;
            }

            Widgets.BeginScrollView(
                inRect,
                ref pinataScroll,
                new Rect(0f, 0f, view.width, Mathf.Max(pinataScrollHeight, inRect.height)));
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(new Rect(0f, 0f, view.width, 10000f));
            float width = listing.ColumnWidth;
            DrawStaticBool(listing, width, pinataCorpseEquipment, PinataItem("corpse_display_equipment"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataButcher, "butchered".Translate());
            DrawSeparator(listing, width);
            if ((bool)pinataButcher.GetValue(null))
            {
                DrawLabelRow(listing, width, PinataItem("strip_designated"), null);
                DrawSeparator(listing, width);
                DrawPinataStripBlock(
                    listing,
                    width,
                    pinataCremateNonburnableButcher,
                    pinataApparelButcher,
                    pinataUntaintedButcher,
                    pinataEquipmentButcher,
                    pinataSmeltableButcher,
                    pinataInventoryButcher);
            }

            DrawSectionHeader(listing, width, "cremated".Translate(), null, true);
            DrawLabelRow(listing, width, PinataItem("strip_designated"), null);
            DrawSeparator(listing, width);
            DrawPinataStripBlock(
                listing,
                width,
                pinataCremateNonburnable,
                pinataApparel,
                pinataUntainted,
                pinataEquipment,
                pinataSmeltable,
                pinataInventory);
            DrawSectionHeader(listing, width, "downed".Translate(), null, true);
            DrawStaticBool(listing, width, pinataPlayerDownedEquipment, PinataItem("player_downed_drop_equipment"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataPlayerDownedInventory, PinataItem("player_downed_drop_inventory"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataOtherDownedEquipment, PinataItem("nonplayer_downed_drop_equipment"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataOtherDownedInventory, PinataItem("nonplayer_downed_drop_inventory"));
            DrawSeparator(listing, width);
            DrawSectionHeader(listing, width, "killed".Translate(), null, true);
            DrawStaticBool(listing, width, pinataPlayerKilledEquipment, PinataItem("player_killed_drop_equipment"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataPlayerKilledInventory, PinataItem("player_killed_drop_inventory"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataOtherKilledEquipment, PinataItem("nonplayer_killed_drop_equipment"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, pinataOtherKilledInventory, PinataItem("nonplayer_killed_drop_inventory"));
            DrawSeparator(listing, width);
            pinataScrollHeight = listing.CurHeight + 8f;
            listing.End();
            Widgets.EndScrollView();
        }

        static void DrawPinataStripBlock(
            Listing_Standard listing,
            float width,
            FieldInfo cremate,
            FieldInfo apparel,
            FieldInfo untainted,
            FieldInfo equipment,
            FieldInfo smeltable,
            FieldInfo inventory)
        {
            DrawStaticBool(listing, width, cremate, PinataItem("allow_cremate_nonburnable"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, apparel, PinataItem("strip_apparel"));
            if ((bool)apparel.GetValue(null))
            {
                DrawSeparator(listing, width);
                DrawStaticBool(listing, width, untainted, PinataItem("strip_untainted"));
            }

            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, equipment, PinataItem("strip_equipment"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, smeltable, PinataItem("strip_smeltable"));
            DrawSeparator(listing, width);
            DrawStaticBool(listing, width, inventory, PinataItem("strip_inventory"));
            DrawSeparator(listing, width);
        }

        static string PinataItem(string key)
        {
            string text = key.Translate().ToString().Trim();
            if (text.StartsWith("-"))
            {
                text = text.Substring(1).TrimStart();
            }

            if (text.Length == 0 || !char.IsLower(text[0]))
            {
                return text;
            }

            return char.ToUpperInvariant(text[0]) + text.Substring(1);
        }

        static void DrawResearchTree(Rect inRect)
        {
            object settings = researchSettings.GetValue(null, null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            DrawInstanceBool(listing, width, settings, researchScrollbars, "ResearchTreeSK.ShowScrollbars".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, researchCheckmark, "ResearchTreeSK.ShowCompletedCheckmark".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, researchSparks, "ResearchTreeSK.ShowSparks".Translate(), null, false);
            DrawSeparator(listing, width);
            bool sparks = (bool)researchSparks.GetValue(settings);
            DrawInstanceBool(
                listing,
                width,
                settings,
                researchFlash,
                "ResearchTreeSK.FlashSparkNodes".Translate(),
                null,
                !sparks);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, researchDim, "ResearchTreeSK.DimUnrelated".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                researchCombine,
                "ResearchTreeSK.CombineViews".Translate(),
                "ResearchTreeSK.CombineViewsTip".Translate(),
                false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, researchClassic, "ResearchTreeSK.ClassicBackgrounds".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, researchDebug, "ResearchTreeSK.DebugMode".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                researchMerge,
                "ResearchTreeSK.MergeVanillaResearch".Translate(),
                "ResearchTreeSK.MergeVanillaResearchTooltip".Translate(),
                false);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                researchAutoresolve,
                "ResearchTreeSK.Autoresolve".Translate(),
                "ResearchTreeSK.AutoresolveTooltip".Translate(),
                false);
            DrawSeparator(listing, width);
            if ((bool)researchAutoresolve.GetValue(settings))
            {
                int displacement = (int)researchDisplacement.GetValue(settings);
                float slider = displacement;
                DrawSliderRow(
                    listing,
                    width,
                    "ResearchTreeSK.MaxVerticalDisplacement".Translate() + ": " + displacement,
                    ref slider,
                    0f,
                    20f,
                    1f,
                    "ResearchTreeSK.AutoresolveTooltip".Translate());
                researchDisplacement.SetValue(settings, Mathf.Clamp(Mathf.RoundToInt(slider), 0, 20));
                DrawSeparator(listing, width);
            }

            listing.End();
        }

        static void DrawRWLayout(object mod, Rect inRect)
        {
            object settings = rwLayoutSettings.GetValue(mod, null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            bool layoutDebug = (bool)rwLayoutDebug.GetValue(settings);
            bool shown = layoutDebug;
            DrawCheckRow(listing, width, "Layout debug", ref shown, null);
            if (shown != layoutDebug)
            {
                rwLayoutDebug.SetValue(settings, shown);
                // The callback is (CCheckboxLabeled, bool) and only reads the bool.
                rwLayoutDebugChanged.Invoke(mod, new object[] { null, shown });
            }

            DrawSeparator(listing, width);
            bool verbose = (bool)rwLayoutVerbose.GetValue(null, null);
            DrawCheckRow(listing, width, "Verbose logging", ref verbose, null);
            rwLayoutVerbose.SetValue(null, verbose, null);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                rwLayoutPatchLog,
                "Patch missing Log null check (requires restart)",
                "Fixes Log.Message, Log.Warning, and Log.Error breaking LogWindow if called with null argument",
                false);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                rwLayoutPatchResize,
                "Patch sticky window resizing bug (requires restart)",
                "Fixes windows missing mouse up event during resizing if mouse was outside the window at the moment of event",
                false);
            DrawSeparator(listing, width);
            bool assemblies = (bool)rwLayoutPatchAssemblies.GetValue(null, null);
            DrawCheckRow(
                listing,
                width,
                "Patch GenTypes.AllActiveAssemblies (requires restart)",
                ref assemblies,
                "Excludes duplicated entities reported by this method. Without this fix log will contain red messages \"already has short hash.\" about each RWLayout Def");
            rwLayoutPatchAssemblies.SetValue(null, assemblies, null);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                rwLayoutPatchXml,
                "Patch handling of malformed xml patches (requires restart)",
                "Prevents crash with cunsiquent mod list reset if xml patch containing malformed xml in encountered. Mods will be loaded, invalid patch will be ignored instead",
                false);
            DrawSeparator(listing, width);
            DrawInstanceBool(
                listing,
                width,
                settings,
                rwLayoutDock,
                "Dock log window (requires restart)",
                "Docks the log window as a full-height panel taking a quarter of screen width and hides its close button",
                false);
            DrawSeparator(listing, width);
            listing.Gap(RowHeight);
            DrawLabelRow(listing, width, "Examples was moved to separate mod", null);
            listing.End();
        }

        static void DrawSnapOut(Rect inRect)
        {
            object settings = snapSettings.GetValue(null);
            if (settings == null)
            {
                return;
            }

            Rect view = inRect;
            bool scroll = snapScrollHeight > inRect.height;
            if (scroll)
            {
                view.width -= 16f;
            }

            Widgets.BeginScrollView(
                inRect,
                ref snapScroll,
                new Rect(0f, 0f, view.width, Mathf.Max(snapScrollHeight, inRect.height)));
            Listing_Standard listing = new Listing_Standard();
            listing.Begin(new Rect(0f, 0f, view.width, 10000f));
            float width = listing.ColumnWidth;
            DrawInstanceBool(listing, width, settings, snapMessages, "MessagesEnabledLabel".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, snapCatharsis, "NoCathEnabledLabel".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, snapAggro, "AggroCalmEnabledLabel".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, snapPrisoners, "NonFactionEnabledLabel".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, snapTraders, "TraderCalmEnabledLabel".Translate(), null, false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, snapAdvanced, "AdvancedMenu".Translate(), null, false);
            DrawSeparator(listing, width);
            if ((bool)snapAdvanced.GetValue(settings))
            {
                DrawSnapSlider(listing, width, settings, snapNegMult, "SMultLabel", 0f, 100f, 1f, true, false);
                DrawSeparator(listing, width);
                DrawSnapSlider(listing, width, settings, snapOpnMult, "OMultLabel", 0f, 100f, 1f, true, false);
                DrawSeparator(listing, width);
                DrawSnapSlider(listing, width, settings, snapCap, "CapLabel", 40f, 190f, 1f, false, false);
                DrawSeparator(listing, width);
                DrawSnapSlider(listing, width, settings, snapStun, "StunWeight", 0f, 1f, 0.01f, true, false);
                DrawSeparator(listing, width);
                DrawSnapSlider(listing, width, settings, snapCalm, "CalmDuration", 500f, 15000f, 1f, false, true);
                DrawSeparator(listing, width);
                DrawSnapSlider(listing, width, settings, snapCooldown, "SOCooldown", 2500f, 60000f, 1f, false, true);
                DrawSeparator(listing, width);
                DrawInstanceBool(listing, width, settings, snapDebug, "DebugChanceSetting".Translate(), null, false);
                DrawSeparator(listing, width);
                DrawInstanceBool(listing, width, settings, snapAlways, "AlwaysSucceedSetting".Translate(), null, false);
                DrawSeparator(listing, width);
                Rect button = listing.GetRect(Text.LineHeight);
                button.width = width / 4f;
                if (Widgets.ButtonText(button, "DefaultButton".Translate()))
                {
                    snapNegMult.SetValue(settings, 50f);
                    snapOpnMult.SetValue(settings, 30f);
                    snapCap.SetValue(settings, 165f);
                    snapStun.SetValue(settings, 0.55f);
                    snapCalm.SetValue(settings, 1250);
                    snapDebug.SetValue(settings, false);
                    snapCooldown.SetValue(settings, 15000);
                }

                DrawSeparator(listing, width);
            }

            snapScrollHeight = listing.CurHeight + 8f;
            listing.End();
            Widgets.EndScrollView();
        }

        static void DrawSnapSlider(
            Listing_Standard listing,
            float width,
            object settings,
            FieldInfo field,
            string labelKey,
            float min,
            float max,
            float roundTo,
            bool percent,
            bool hours)
        {
            float value = field.FieldType == typeof(int)
                ? (int)field.GetValue(settings)
                : (float)field.GetValue(settings);
            string shown;
            if (hours)
            {
                shown = (value / 2500f).ToString("0.0");
                shown = labelKey.Translate() + ": " + shown + "h";
            }
            else if (percent)
            {
                float percentValue = field.FieldType == typeof(int) ? value : Mathf.Round(value * (max <= 1f ? 100f : 1f));
                if (max > 1f)
                {
                    percentValue = Mathf.Round(value);
                }

                shown = labelKey.Translate() + ": " + percentValue.ToString("0") + "%";
            }
            else
            {
                shown = labelKey.Translate() + ": " + Mathf.Round(value).ToString("0");
            }

            DrawSliderRow(listing, width, shown, ref value, min, max, roundTo, null);
            if (field.FieldType == typeof(int))
            {
                field.SetValue(settings, Mathf.RoundToInt(value));
            }
            else
            {
                field.SetValue(settings, value);
            }
        }

        static void DrawZiTools(Rect inRect)
        {
            object settings = ziToolsSettings.GetValue(null, null);
            if (settings == null)
            {
                return;
            }

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);
            float width = listing.ColumnWidth;
            DrawInstanceBool(
                listing,
                width,
                settings,
                ziToolsReplace,
                "ZiT_ReplaceVanillaSearch".Translate(),
                "ZiT_ReplaceVanillaSearchTip".Translate(),
                false);
            DrawSeparator(listing, width);
            DrawInstanceBool(listing, width, settings, ziToolsArrows, "ZiT_ShowArrows".Translate(), null, false);
            if ((bool)ziToolsArrows.GetValue(settings))
            {
                DrawSeparator(listing, width);
                DrawInstanceBool(listing, width, settings, ziToolsOffscreen, "ZiT_ArrowsOffscreenOnly".Translate(), null, false);
            }

            DrawSeparator(listing, width);
            int arrows = (int)ziToolsMaxArrows.GetValue(settings);
            float slider = arrows;
            DrawSliderRow(
                listing,
                width,
                "ZiT_MaxArrows".Translate(arrows),
                ref slider,
                1f,
                500f,
                1f,
                "ZiT_MaxArrowsTip".Translate());
            ziToolsMaxArrows.SetValue(settings, Mathf.Clamp(Mathf.RoundToInt(slider), 1, 500));
            DrawSeparator(listing, width);
            listing.End();
        }

        static void DrawStaticBool(Listing_Standard listing, float width, FieldInfo field, string label)
        {
            bool value = (bool)field.GetValue(null);
            DrawCheckRow(listing, width, label, ref value, null);
            field.SetValue(null, value);
        }

        static void DrawInstanceBool(
            Listing_Standard listing,
            float width,
            object target,
            FieldInfo field,
            string label,
            string tooltip,
            bool disabled)
        {
            bool value = (bool)field.GetValue(target);
            bool shown = value;
            DrawCheckRow(listing, width, label, ref shown, tooltip, disabled);
            if (!disabled)
            {
                field.SetValue(target, shown);
            }
        }

        static void DrawOriginalResetButton(
            Listing_Standard listing,
            float width,
            string label,
            Action reset)
        {
            DrawSeparator(listing, width);
            Rect row = listing.GetRect(Text.LineHeight);
            row.width = width / 4f;
            if (Widgets.ButtonText(row, label))
            {
                reset();
            }
        }

        static void DrawStaticCheck(
            Listing_Standard listing,
            float width,
            FieldInfo field,
            string labelKey,
            string tipKey)
        {
            bool value = (bool)field.GetValue(null);
            DrawCheckRow(
                listing,
                width,
                labelKey.Translate(),
                ref value,
                tipKey.NullOrEmpty() ? null : tipKey.Translate());
            field.SetValue(null, value);
        }

        static void DrawCheckRow(
            Listing_Standard listing,
            float width,
            string label,
            ref bool value,
            string tooltip,
            bool disabled = false)
        {
            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            Widgets.CheckboxLabeled(row, label, ref value, disabled);
            listing.Gap(RowGap);
        }

        static bool DrawRadioRow(
            Listing_Standard listing,
            float width,
            string label,
            bool active,
            string tooltip)
        {
            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            bool clicked = Widgets.RadioButtonLabeled(row, label, active);
            listing.Gap(RowGap);
            return clicked;
        }

        static void DrawLabelRow(
            Listing_Standard listing,
            float width,
            string label,
            string tooltip)
        {
            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(row, label);
            Text.Anchor = TextAnchor.UpperLeft;
            listing.Gap(RowGap);
        }

        /// <summary>
        /// Draws a centered section title with no gray line under it. A later title gets a
        /// gap of one row above it.
        ///
        /// Рисует заголовок раздела по центру, без серой линии под ним. У следующего
        /// заголовка сверху отступ в одну строку.
        /// </summary>
        static void DrawSectionHeader(
            Listing_Standard listing,
            float width,
            string label,
            string tooltip,
            bool gapBefore)
        {
            if (gapBefore)
            {
                listing.Gap(RowHeight);
            }

            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            Text.Anchor = TextAnchor.MiddleCenter;
            Widgets.Label(row, label);
            Text.Anchor = TextAnchor.UpperLeft;
            listing.Gap(RowGap);
        }

        static void DrawFloatRow(
            Listing_Standard listing,
            float width,
            string label,
            ref float value,
            ref string buffer,
            float min,
            float max,
            string tooltip)
        {
            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            Rect left = row.LeftHalf();
            Rect field = NumericFieldRect(row);
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(left, label);
            Text.Anchor = TextAnchor.UpperLeft;
            Widgets.TextFieldNumeric(field, ref value, ref buffer, min, max);
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            listing.Gap(RowGap);
        }

        static void DrawIntRow(
            Listing_Standard listing,
            float width,
            string label,
            ref int value,
            ref string buffer,
            int min,
            int max,
            string tooltip)
        {
            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            Rect left = row.LeftHalf();
            Rect field = NumericFieldRect(row);
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(left, label);
            Text.Anchor = TextAnchor.UpperLeft;
            Widgets.TextFieldNumeric(field, ref value, ref buffer, min, max);
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            listing.Gap(RowGap);
        }

        static void DrawSliderRow(
            Listing_Standard listing,
            float width,
            string label,
            ref float value,
            float min,
            float max,
            float roundTo,
            string tooltip,
            string leftLabel = null,
            string rightLabel = null)
        {
            Rect row = listing.GetRect(RowHeight);
            if (!tooltip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tooltip);
            }

            Rect left = row.LeftHalf();
            Rect slider = row.RightHalf();
            slider.y += (row.height - SliderHeight) / 2f;
            slider.height = SliderHeight;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(left, label);
            Text.Anchor = TextAnchor.UpperLeft;
            value = Widgets.HorizontalSlider(
                slider,
                value,
                min,
                max,
                true,
                null,
                leftLabel,
                rightLabel,
                roundTo);
            listing.Gap(RowGap);
        }

        static Rect NumericFieldRect(Rect row)
        {
            Rect right = row.RightHalf();
            float fieldWidth = right.width * NumericFieldWidthFraction;
            return new Rect(
                right.xMax - fieldWidth,
                row.y + (row.height - NumericFieldHeight) / 2f,
                fieldWidth,
                NumericFieldHeight);
        }

        static void DrawSeparator(Listing_Standard listing, float fullWidth)
        {
            Rect line = listing.GetRect(1f);
            line.x = 0f;
            line.width = fullWidth;
            if (Event.current.type == EventType.Repaint)
            {
                Color previous = GUI.color;
                GUI.color = SeparatorColor;
                GUI.DrawTexture(line, BaseContent.WhiteTex);
                GUI.color = previous;
            }
        }

        static void FailDraw(string name, Exception ex, ref bool failed)
        {
            if (failed)
            {
                return;
            }

            failed = true;
            Log.Error("[HSK kebab tweaks] Kebab Style Mod Settings draw failed for " + name + ": " + ex);
        }

        class AllowToolInput
        {
            public string ControlName;
            public string InputValue;
            public bool BadInput;
            public bool ValidationScheduled;
        }
    }
}
