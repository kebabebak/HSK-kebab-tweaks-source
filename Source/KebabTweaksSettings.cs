using System;
using System.Collections.Generic;
using HSK.KebabTweaks.KebabSwitches;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Combined mod settings: kebab switches (no master enable) plus per-patch enable headers
    /// and each patch's own options / logging.
    ///
    /// Общие настройки мода: kebab switches (без master enable) и заголовки-enable патчей
    /// плюс собственные опции / логирование каждого патча.
    /// </summary>
    [StaticConstructorOnStartup]
    public class KebabTweaksSettings : ModSettings
    {
        public const float DefaultLowTpsThreshold = 100f;
        public const float DefaultLowTpsLogCooldownSeconds = 1f;
        public const int DefaultIdleWorkSearchCooldownTicks = 6000;
        public const int MaxIdleWorkSearchCooldownTicks = 100000;
        public const int DefaultCombatExtendedLeaveGunTicks = 600;
        public const int MinCombatExtendedLeaveGunTicks = 0;
        public const int MaxCombatExtendedLeaveGunTicks = 3600;

#if RIMWORLD_1_6
        public static bool EnableCatCrazyTime;
#else
        public static bool EnableCatCrazyTime = true;
#endif
        public static bool EnableCatFloorSleep = true;
        public static bool EnableCeRunForCoverDestFix = true;
        public static bool EnableCeProjectileNullSoundFix = true;
        public static bool EnableCeExtendedLoadoutMedicineLabelFix = true;
        public static bool EnableArmorRacksAssignFix = true;
        public static bool EnableStorageSettingsAllowedToAcceptFix = true;
        public static bool EnableFishTableTypeListFix = true;
        public static bool EnableGetActiveRitualsFix = true;
        public static bool EnableGrowerCutTrees = true;
        public static bool EnableIdleErrorWanderFix = true;
        public static bool EnableHospitalityGuestApparelOptimizeFix = true;
        public static bool EnableLowTpsPawnDump;
        public static bool EnableIdleWorkSearchCooldown = true;
        public static bool EnableAllowedAreaLock;
        public static bool EnableAllowedAreaLockFleeAttack = true;
        public static bool EnableAllowedAreaLockAchtung = true;
        public static bool EnableParanoidPerfectionist;
        public static bool ParanoidCatchCritical = true;
        public static bool ParanoidCatchAnyError;
        public static bool EnableDrillLimitPatch = true;
        public static bool EnableDrillLimitValueField = true;
        public static bool EnableDrillLimitAnyResource = true;
        public static bool EnableStartingCorpsesNoHaul = true;
        public static int StartingCorpseMarkMode;
        public static bool EnablePtgMedicalCare = true;
        public static bool EnableSeedsPleaseSowFix = true;
        public static bool EnableTakeFromMending = true;
        public static bool EnableTradeCaravanLordFix = true;
        public static bool EnableTraderCaravanStayFix = true;
        public static bool EnableRatkinMercenaryAgeFix = true;
        public static bool EnableCompressibleOverlapFix = true;
        public static bool EnableApparelPolicyLoadFix = true;
        public static bool EnableBillRenamePrefill = true;
        public static bool EnableNumbersLoadDefaultFallback = true;
        public static bool EnableAllowToolHaulUrgentlyNreFix = true;
        public static bool EnableDubsAnalyzerBeginUpdateFix = true;
        public static bool EnableDebugLogSplitterDragFix = true;
        public static bool EnableNeanderthalChiefLeaderFix = true;
        public static bool EnableDominantIngredientStuffFix = true;
        public static bool EnableStartingPawnChildAgeFix = true;
        public static bool EnableStartingPawnNameFix = true;
        public static bool EnableAndroidEnlightenFix = true;
        public static bool EnableArchitectSearchResearchPatch = true;
        public static bool EnableMonumentMaterialOnMapPatch = true;
        public static bool EnableOverlayMaskFlammability = true;
        public static bool EnableDevCompleteBill = true;
        public static bool EnablePetsSleepWithColonists = true;
        public static bool EnableCaravanCommonSense = true;
        public static bool EnableCaravanCommonSenseDrop = true;
        public static bool EnableCaravanCommonSenseUnload = true;
        public static bool EnableWorkTabSearch = true;
        public static bool EnableWorkTabSearchClearHotkey = true;
        public static bool EnableWorkTabSearchScrollHotkey = true;
        public static bool EnableWorkTabSearchHideColumn = true;
        public static bool EnableWorkTabSearchAlignTop = true;
        public static bool EnableWorkTabSearchTightColumns = true;
        public static bool EnableKebabStyleModSettings = true;
        public static bool EnableKebabStyleWorkTab = true;
        public static bool EnableKebabStyleLocks = true;
        public static bool EnableKebabStyleNumbers = true;
        public static bool EnableKebabStyleWhatsMissing = true;
        public static bool EnableKebabStyleUsefulMarks = true;
        public static bool EnableKebabStyleAdaptiveStorage = true;
        public static bool EnableKebabStyleAlienRace = true;
        public static bool EnableKebabStyleAllowTool = true;
        public static bool EnableKebabStyleAndroids = true;
        public static bool EnableKebabStyleAnimalTab = true;
        public static bool EnableKebabStyleAnimalControls = true;
        public static bool EnableKebabStyleAnimalsAreFun = true;
        public static bool EnableKebabStyleAnimalsLogic = true;
        public static bool EnableKebabStyleEnergyTab = true;
        public static bool EnableKebabStyleModDiff = true;
        public static bool EnableKebabStyleMending = true;
        public static bool EnableKebabStylePrepareLanding = true;
        public static bool EnableKebabStyleCommunicableDiseases = true;
        public static bool EnableKebabStyleNicePlants = true;
        public static bool EnableKebabStyleNonUnoPinata = true;
        public static bool EnableKebabStyleResearchTree = true;
        public static bool EnableKebabStyleRWLayout = true;
        public static bool EnableKebabStyleSnapOut = true;
        public static bool EnableKebabStyleZiTools = true;
        public const int DefaultWorkTabExtraPages = 0;
        public const int MinWorkTabExtraPages = 0;
        public const int MaxWorkTabExtraPages = 30;
        public static int WorkTabExtraPages = DefaultWorkTabExtraPages;
        public static string WorkTabExtraPages_Buffer;
        public const int DefaultWorkTabExtraPagesAtStart = 1;
        public static int WorkTabExtraPagesAtStart = DefaultWorkTabExtraPagesAtStart;
        public static string WorkTabExtraPagesAtStart_Buffer;
        public static List<WorkTabSaveRecord> WorkTabSaves = new List<WorkTabSaveRecord>();
        public static bool EnableObsoletePatches;
        public static bool DoNotResetObsoletePatchesOnReload;
        public static bool EnableWikiRimCompat = true;
        public static bool EnableWikiRimMultilingualSearch = true;
        public static bool EnableCombatExtendedCompat = true;
        public static int CombatExtendedLeaveGunTicks = DefaultCombatExtendedLeaveGunTicks;
        public static string CombatExtendedLeaveGunTicks_Buffer;
        public static bool CombatExtendedLeaveGunIgnoreHoldFire;
        public static bool EnableSaveSettingsLoadFix = true;
        public static bool EnableObsoleteFixes;
        public static bool DoNotResetObsoleteFixesOnReload;
        public static bool SymptomBucketDefaultsApplied;
        public static bool EnableMapPreviewRngBaselineFix = true;
        public static bool EnableUnifiedXmlPathFix = true;
        public static bool EnableMainMenuBgFitFix = true;
        public static bool EnableToggleableReadoutsGuiFix = true;
        public static bool EnableRimatomicsGuidancePanelFix = true;
        public static bool EnableUfFillExtraIngredientsFix = true;
        public static bool EnableBurnWeaponBillFix;
        public static bool EnableBreachAxeWorkAmountFix;
        public static bool EnableRawFungusBillFix = true;
        public static bool EnableAnomalyEspFleeFix = true;
        public static bool EnableStratumSolarRoofEnergyTabFix = true;
        public static bool EnableArchitectInfoBoxFpsFix = true;
        public static bool EnableRimatomicsHelFpsFix = true;
        public static bool EnableDiseaseComplicationFix = true;
        public static bool EnableTraitGainFix = true;
        public static bool EnableSoldPawnExitGoodwillFix = true;
        public static bool EnableFactionBombardmentOneSideFix = true;
        public static bool EnableTurretUndraftLastShotFix = true;
        public static bool EnableHugsLibLogPathFix = true;
        public static bool EnableWikiRimRecipeCountFix = true;
        public static bool EnableTerrainUnderBuildingsFix = true;
        public static bool EnableHandlerFoodDropFix = true;
        public static bool EnableRoofDamageAndFireFix = true;
        public static bool EnableCraftableArmorsResearchFix = true;
        public static bool EnableSkyfallerOpenLandingRoofFix = true;
        public static bool EnableLoggingWoodLeaveFix = true;
        public static bool EnableThickRoofRepairFix = true;
        public static bool EnablePrisonerCaravanWeaponFix = true;
        public static bool EnableFishingBaitPickupFix = true;
        public static bool EnableLocksPetDoorFix = true;
        public static bool EnableFormingCaravanDoorFix = true;
        public static bool EnableCellDoorFix = true;
        public static bool EnableDevToolbarIconFix = true;
        public static bool EnableRenameEverythingSettingsSaveFix = true;
        public static bool EnableCommunicableDiseasesSettingsSave = true;

#if RIMWORLD_1_6
        public static bool AppliedCatCrazyTime;
#else
        public static bool AppliedCatCrazyTime = true;
#endif
        public static bool AppliedCatFloorSleep = true;
        public static bool AppliedCeRunForCoverDestFix = true;
        public static bool AppliedCeProjectileNullSoundFix = true;
        public static bool AppliedCeExtendedLoadoutMedicineLabelFix = true;
        public static bool AppliedArmorRacksAssignFix = true;
        public static bool AppliedStorageSettingsAllowedToAcceptFix = true;
        public static bool AppliedFishTableTypeListFix = true;
        public static bool AppliedGetActiveRitualsFix = true;
        public static bool AppliedGrowerCutTrees = true;
        public static bool AppliedIdleErrorWanderFix = true;
        public static bool AppliedHospitalityGuestApparelOptimizeFix = true;
        public static bool AppliedLowTpsPawnDump;
        public static bool AppliedIdleWorkSearchCooldown = true;
        public static bool AppliedAllowedAreaLock;
        public static bool AppliedParanoidPerfectionist;
        public static bool AppliedDrillLimitPatch = true;
        public static bool AppliedStartingCorpsesNoHaul = true;
        public static bool AppliedPtgMedicalCare = true;
        public static bool AppliedSeedsPleaseSowFix = true;
        public static bool AppliedTakeFromMending = true;
        public static bool AppliedTradeCaravanLordFix = true;
        public static bool AppliedTraderCaravanStayFix = true;
        public static bool AppliedRatkinMercenaryAgeFix = true;
        public static bool AppliedCompressibleOverlapFix = true;
        public static bool AppliedApparelPolicyLoadFix = true;
        public static bool AppliedBillRenamePrefill = true;
        public static bool AppliedNumbersLoadDefaultFallback = true;
        public static bool AppliedAllowToolHaulUrgentlyNreFix = true;
        public static bool AppliedDubsAnalyzerBeginUpdateFix = true;
        public static bool AppliedDebugLogSplitterDragFix = true;
        public static bool AppliedNeanderthalChiefLeaderFix = true;
        public static bool AppliedDominantIngredientStuffFix = true;
        public static bool AppliedStartingPawnChildAgeFix = true;
        public static bool AppliedStartingPawnNameFix = true;
        public static bool AppliedAndroidEnlightenFix = true;
        public static bool AppliedArchitectSearchResearchPatch = true;
        public static bool AppliedMonumentMaterialOnMapPatch = true;
        public static bool AppliedOverlayMaskFlammability = true;
        public static bool AppliedDevCompleteBill = true;
        public static bool AppliedPetsSleepWithColonists = true;
        public static bool AppliedCaravanCommonSense = true;
        public static bool AppliedWorkTabSearch = true;
        public static bool AppliedKebabStyleModSettings = true;
        public static bool AppliedWikiRimCompat = true;
        public static bool AppliedCombatExtendedCompat = true;
        public static bool AppliedSaveSettingsLoadFix = true;
        public static bool AppliedMapPreviewRngBaselineFix = true;
        public static bool AppliedUnifiedXmlPathFix = true;
        public static bool AppliedMainMenuBgFitFix = true;
        public static bool AppliedToggleableReadoutsGuiFix = true;
        public static bool AppliedRimatomicsGuidancePanelFix = true;
        public static bool AppliedUfFillExtraIngredientsFix = true;
        public static bool AppliedBurnWeaponBillFix;
        public static bool AppliedBreachAxeWorkAmountFix;
        public static bool AppliedRawFungusBillFix;
        public static bool AppliedAnomalyEspFleeFix = true;
        public static bool AppliedStratumSolarRoofEnergyTabFix = true;
        public static bool AppliedArchitectInfoBoxFpsFix = true;
        public static bool AppliedRimatomicsHelFpsFix = true;
        public static bool AppliedDiseaseComplicationFix = true;
        public static bool AppliedTraitGainFix = true;
        public static bool AppliedSoldPawnExitGoodwillFix = true;
        public static bool AppliedFactionBombardmentOneSideFix = true;
        public static bool AppliedTurretUndraftLastShotFix = true;
        public static bool AppliedHugsLibLogPathFix = true;
        public static bool AppliedWikiRimRecipeCountFix = true;
        public static bool AppliedTerrainUnderBuildingsFix = true;
        public static bool AppliedHandlerFoodDropFix = true;
        public static bool AppliedRoofDamageAndFireFix = true;
        public static bool AppliedCraftableArmorsResearchFix = true;
        public static bool AppliedSkyfallerOpenLandingRoofFix = true;
        public static bool AppliedLoggingWoodLeaveFix = true;
        public static bool AppliedThickRoofRepairFix = true;
        public static bool AppliedPrisonerCaravanWeaponFix = true;
        public static bool AppliedFishingBaitPickupFix = true;
        public static bool AppliedLocksPetDoorFix = true;
        public static bool AppliedFormingCaravanDoorFix = true;
        public static bool AppliedCellDoorFix = true;
        public static bool AppliedDevToolbarIconFix = true;
        public static bool AppliedRenameEverythingSettingsSaveFix = true;
        public static bool AppliedCommunicableDiseasesSettingsSave = true;

        public static bool LowTpsEnableLogging;
        public static bool LowTpsColonistsOnly;
        public static bool LowTpsSkipWhenPaused;
        public static float LowTpsThreshold = DefaultLowTpsThreshold;
        public static float LowTpsLogCooldownSeconds = DefaultLowTpsLogCooldownSeconds;
        public static string LowTpsThreshold_Buffer;
        public static string LowTpsLogCooldownSeconds_Buffer;

        public static bool IdleWorkSearchCooldownEnableLogging;
        public static int IdleWorkSearchCooldownTicks = DefaultIdleWorkSearchCooldownTicks;
        public static string IdleWorkSearchCooldownTicks_Buffer;

        public const int DefaultDrillLimitMax = 5000;
        public const int MaxDrillLimitMax = 10000000;
        public static int DrillLimitMax = DefaultDrillLimitMax;
        public static string DrillLimitMax_Buffer;

        public const int DefaultStartingCorpseMarkMode = 0;

        public static bool KebabSwitchesEnableLogging;
        public static bool AddWildPredatorsNearbyMessage = true;
        public static bool SuppressFilledMapMessage;
        public static bool SuppressGaveBirthMessage;
        public static bool SuppressAnimalIsPregnantMessage;
        public static bool SuppressMiscarriedStarvationMessage;
        public static bool SuppressMiscarriedPoorHealthMessage;
        public static bool SuppressSeasonBegunMessage;
        public static bool SuppressBillCompleteMessage;
        public static bool SuppressFullyHealedMessage;
        public static bool SuppressSocialFightMessage;
        public static bool SuppressShipChunkDropMessage;
        public static bool SuppressStruckMineableMessage;
        public static bool SuppressBedLostAssignmentMessage;
        public static bool SuppressBedDestroyedMessage;
        public static bool SuppressSleepingPawnsWokenUpMessage;
        public static bool SuppressNoLongerSocialFightingMessage;
        public static bool SuppressNoLongerTargetedInsultMessage;
        public static bool SuppressInsultingSpreeEndedMessage;
        public static bool SuppressTargetedInsultStreamEndedMessage;
        public static bool SuppressFoodBingeEndedMessage;
        public static bool SuppressNoLongerBingingOnDrugMessage;
        public static bool SuppressBerserkEndedMessage;
        public static bool SuppressFireStartingEndedMessage;
        public static bool SuppressJailbreakerEndedMessage;
        public static bool SuppressSlaughtererEndedMessage;
        public static bool SuppressMurderousRageEndedMessage;
        public static bool SuppressGiveUpReturnedMessage;
        public static bool SuppressTantrumEndedMessage;
        public static bool SuppressRedirectedAngerMessage;
        public static bool SuppressSadisticRageEndedMessage;
        public static bool SuppressCorpseObsessionEndedMessage;
        public static bool SuppressWanderSadEndedMessage;
        public static bool SuppressHideInRoomEndedMessage;
        public static bool SuppressPsychoticWanderEndedMessage;
        public static bool SuppressConfusedEndedMessage;
        public static bool SuppressPanicFleeEndedMessage;
        public static bool SuppressManhunterEndedMessage;
        public static bool SuppressNewBondRelationMessage;
        public static bool SuppressNewBondRelationNewNameMessage;
        public static bool SuppressFoodPoisoningMessage;
        public static bool SuppressRoamerLeavingMessage;
        public static bool SuppressHiveReproducedMessage;
        public static bool SuppressTraderCaravanLeavingMessage;
        public static bool SuppressTraderCaravanDismissedMessage;
        public static bool SuppressCompSpawnerSpawnedItemMessage;
        public static bool SuppressFishCaughtInTrap;
        public static bool SuppressPlantDiedOfCold;
        public static bool SuppressPlantDiedOfRotUnharvested;
        public static bool SuppressPlantDiedOfRotLight;
        public static bool SuppressPlantDiedOfRot;
        public static bool SuppressPlantDiedOfPoison;
        public static bool SuppressPlantDiedOfBlight;
        public static bool SuppressPlantDiedOfPollution;
        public static bool SuppressPlantDiedOfNoPollution;
        public static bool SuppressPlantDiedOfRotPollutedTerrain;
#if RIMWORLD_1_6
        public static bool SuppressPlantDiedOfVacuum;
        public static bool SuppressEspInjuredMessage;
#endif
        public static bool SuppressMinifiedTreeDied;
        public static bool SuppressRottedAwayInStorage;
        public static bool SuppressDeterioratedAway;
        public static bool SuppressWornApparelDeterioratedAway;
        public static HashSet<string> SuppressLetterIds = new HashSet<string>(StringComparer.Ordinal);
        public static HashSet<string> SuppressAlertIds = new HashSet<string>(StringComparer.Ordinal);

        private static void EnsureSuppressLetterIds()
        {
            if (SuppressLetterIds == null)
            {
                SuppressLetterIds = new HashSet<string>(StringComparer.Ordinal);
            }
        }

        public static bool IsLetterSuppressed(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            EnsureSuppressLetterIds();
            return SuppressLetterIds.Contains(id);
        }

        public static void SetLetterSuppressed(string id, bool suppress)
        {
            if (string.IsNullOrEmpty(id))
            {
                return;
            }

            EnsureSuppressLetterIds();
            if (suppress)
            {
                SuppressLetterIds.Add(id);
            }
            else
            {
                SuppressLetterIds.Remove(id);
            }
        }

        public static int SuppressedLetterCount
        {
            get
            {
                EnsureSuppressLetterIds();
                return SuppressLetterIds.Count;
            }
        }

        private static void EnsureSuppressAlertIds()
        {
            if (SuppressAlertIds == null)
            {
                SuppressAlertIds = new HashSet<string>(StringComparer.Ordinal);
            }

            SuppressAlertIds.Remove(ToolNeedIgnore.RetiredWholeAlertId);
        }

        public static bool IsAlertSuppressed(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return false;
            }

            EnsureSuppressAlertIds();
            return SuppressAlertIds.Contains(id);
        }

        public static void SetAlertSuppressed(string id, bool suppress)
        {
            if (string.IsNullOrEmpty(id))
            {
                return;
            }

            EnsureSuppressAlertIds();
            if (suppress)
            {
                SuppressAlertIds.Add(id);
            }
            else
            {
                SuppressAlertIds.Remove(id);
            }
        }

        public static int SuppressedAlertCount
        {
            get
            {
                EnsureSuppressAlertIds();
                return SuppressAlertIds.Count;
            }
        }

        public static bool IsObsoleteFixEnabled(bool enableFlag)
        {
            return EnableObsoleteFixes && enableFlag;
        }

        /// <summary>
        /// True when the fix may change the game. A missing dependency blocks it even when
        /// the Obsolete section is on and the leftover checkbox is on. The row stays under
        /// Obsolete.
        ///
        /// True, когда фикс может менять игру. Недостающая зависимость блокирует его, даже
        /// если раздел «Устаревшие» включён и leftover-чекбокс тоже. Строка остаётся в
        /// «Устаревших».
        /// </summary>
        static bool IsFixRunning(bool enableFlag, bool leftover, string availabilityId)
        {
            if (FeatureAvailability.IsBlocked(availabilityId))
            {
                return false;
            }

            if (leftover)
            {
                return IsObsoleteFixEnabled(enableFlag);
            }

            return enableFlag;
        }

        /// <summary>
        /// True when a Patches-tab hook should run. Leftover patches use the Patches obsolete
        /// section, separate from the Fixes section.
        ///
        /// True, когда хук вкладки «Патчи» должен работать. Leftover-патчи используют раздел
        /// «Устаревшие» на вкладке патчей, отдельно от раздела фиксов.
        /// </summary>
        static bool IsPatchRunning(bool enableFlag, bool leftover, string availabilityId)
        {
            if (FeatureAvailability.IsBlocked(availabilityId))
            {
                return false;
            }

            if (leftover)
            {
                return EnableObsoletePatches && enableFlag;
            }

            return enableFlag;
        }

        /// <summary>
        /// True when architect search should ignore projects the player cannot see.
        ///
        /// True, когда поиск архитектора должен пропускать проекты, которых игрок не видит.
        /// </summary>
        public static bool IsArchitectSearchResearchPatchEnabled()
        {
            return IsPatchRunning(
                EnableArchitectSearchResearchPatch,
                FixSymptomProbe.IsArchitectSearchResearchPatchLeftover(),
                FeatureAvailability.ArchitectSearch);
        }

        /// <summary>
        /// True when growing-zone cuts should run as farmer sub-work before sowing.
        ///
        /// True, когда рубка зоны выращивания должна идти подработой фермера до посева.
        /// </summary>
        public static bool IsGrowerCutTreesPatchEnabled()
        {
            return IsPatchRunning(
                EnableGrowerCutTrees,
                FixSymptomProbe.IsGrowerCutTreesPatchLeftover(),
                FeatureAvailability.Grower);
        }

        /// <summary>
        /// True when the flammability overlay may draw and add its map toggle.
        ///
        /// True, когда оверлей воспламеняемости может рисоваться и добавлять свой переключатель карты.
        /// </summary>
        public static bool IsOverlayMaskFlammabilityEnabled()
        {
            return IsPatchRunning(
                EnableOverlayMaskFlammability,
                FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover(),
                FeatureAvailability.OverlayMaskFlammability);
        }

        /// <summary>
        /// True when the developer-mode bill row may draw the complete-once button.
        ///
        /// True, когда строка задания в режиме разработчика может рисовать кнопку завершения один раз.
        /// </summary>
        public static bool IsDevCompleteBillEnabled()
        {
            return IsPatchRunning(EnableDevCompleteBill, false, FeatureAvailability.DevCompleteBill);
        }

        /// <summary>
        /// True when listed pets may sleep on a colonist's bed or beside an already sleeping animal of the same race.
        ///
        /// True, когда перечисленные питомцы могут спать на кровати колониста или рядом с уже спящим животным своей расы.
        /// </summary>
        public static bool IsPetsSleepWithColonistsEnabled()
        {
            return IsPatchRunning(EnablePetsSleepWithColonists, false, FeatureAvailability.PetsSleepWithColonists);
        }

        /// <summary>
        /// True when either caravan pack-animal setting may run.
        ///
        /// True, когда может работать любой из пунктов вьючных животных каравана.
        /// </summary>
        public static bool IsCaravanCommonSenseEnabled()
        {
            return IsPatchRunning(EnableCaravanCommonSense, false, FeatureAvailability.CaravanCommonSense);
        }

        /// <summary>
        /// True when selected colony pack animals should show the drop command.
        ///
        /// True, когда у выбранных вьючных животных поселения должна быть команда сброса.
        /// </summary>
        public static bool IsCaravanCommonSenseDropEnabled()
        {
            return IsCaravanCommonSenseEnabled()
                && EnableCaravanCommonSenseDrop
                && !FeatureAvailability.IsBlocked(FeatureAvailability.CaravanCommonSenseDrop);
        }

        /// <summary>
        /// True when a colonist unloading a pack animal should fill inventory before the storage trip.
        ///
        /// True, когда колонист при разгрузке вьючного животного должен заполнить инвентарь до похода на склад.
        /// </summary>
        public static bool IsCaravanCommonSenseUnloadEnabled()
        {
            return IsCaravanCommonSenseEnabled()
                && EnableCaravanCommonSenseUnload
                && !FeatureAvailability.IsBlocked(FeatureAvailability.CaravanCommonSenseUnload);
        }

        /// <summary>
        /// True when a free colonist should stay inside the painted pocket they can walk.
        ///
        /// True, когда свободный колонист должен оставаться в закрашенном кармане, куда он дойдёт.
        /// </summary>
        public static bool IsAllowedAreaLockEnabled()
        {
            return IsPatchRunning(EnableAllowedAreaLock, false, FeatureAvailability.AllowedAreaLock);
        }

        /// <summary>
        /// True when fleeing and fighting back stay inside the pocket too.
        ///
        /// True, когда бегство и ответная атака тоже остаются в кармане.
        /// </summary>
        public static bool IsAllowedAreaLockFleeAttackEnabled()
        {
            return IsAllowedAreaLockEnabled() && EnableAllowedAreaLockFleeAttack;
        }

        /// <summary>
        /// True when a forced Achtung order may leave the pocket until that order ends.
        /// A missing Achtung call keeps this false.
        ///
        /// True, когда принудительный приказ Achtung может выйти из кармана до конца приказа.
        /// Пропавший вызов Achtung оставляет это ложным.
        /// </summary>
        public static bool IsAllowedAreaLockAchtungEnabled()
        {
            return IsAllowedAreaLockEnabled()
                && EnableAllowedAreaLockAchtung
                && !FeatureAvailability.IsBlocked(FeatureAvailability.AllowedAreaLockAchtung);
        }

        /// <summary>
        /// True when monument material choices should hide options with nothing on the map.
        ///
        /// True, когда выбор материалов монумента должен скрывать варианты, которых нет на карте.
        /// </summary>
        public static bool IsMonumentMaterialOnMapPatchEnabled()
        {
            return IsFixRunning(EnableMonumentMaterialOnMapPatch, false, FeatureAvailability.MonumentMaterials);
        }

        /// <summary>
        /// True when the Work tab should hide work columns that do not match the typed text.
        ///
        /// True, когда вкладка Работа должна скрывать столбцы работ, которые не совпали с набранным текстом.
        /// </summary>
        public static bool IsWorkTabSearchEnabled()
        {
            return IsPatchRunning(EnableWorkTabSearch, false, FeatureAvailability.WorkTabSearch);
        }

        /// <summary>
        /// True when Ctrl+right-click on the Work tab should clear the hovered colonist or work.
        ///
        /// True, когда Ctrl+ПКМ на вкладке Работа должен обнулять колониста или работу под курсором.
        /// </summary>
        public static bool IsWorkTabSearchClearHotkeyEnabled()
        {
            return IsWorkTabSearchEnabled() && EnableWorkTabSearchClearHotkey;
        }

        /// <summary>
        /// True when Shift+scroll on a colonist or a work header should change priorities, and
        /// a plain wheel on the Work tab bar should scroll sideways.
        ///
        /// True, когда Shift+прокрутка по колонисту или заголовку работы должна менять приоритеты,
        /// а обычное колесо на полосе вкладки Работа - двигать таблицу вбок.
        /// </summary>
        public static bool IsWorkTabSearchScrollHotkeyEnabled()
        {
            return IsWorkTabSearchEnabled() && EnableWorkTabSearchScrollHotkey;
        }

        /// <summary>
        /// True when Alt+left-click on a work header hides or restores that column.
        ///
        /// True, когда Alt+ЛКМ по заголовку работы скрывает или возвращает этот столбец.
        /// </summary>
        public static bool IsWorkTabSearchHideColumnEnabled()
        {
            return IsWorkTabSearchEnabled() && EnableWorkTabSearchHideColumn;
        }

        /// <summary>
        /// True when the Work tab search field sits on the top edge of the window.
        ///
        /// True, когда поле поиска вкладки Работа стоит на верхнем крае окна.
        /// </summary>
        public static bool IsWorkTabSearchAlignTopEnabled()
        {
            return IsWorkTabSearchEnabled() && EnableWorkTabSearchAlignTop;
        }

        public static bool IsWorkTabSearchTightColumnsEnabled()
        {
            return IsWorkTabSearchEnabled() && EnableWorkTabSearchTightColumns;
        }

        public static bool IsKebabStyleModSettingsEnabled()
        {
            return IsPatchRunning(EnableKebabStyleModSettings, false, FeatureAvailability.KebabStyleModSettings);
        }

        public static bool IsKebabStyleWorkTabEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleWorkTab &&
                KebabStyleModSettingsFeatures.WorkTabAvailable();
        }

        public static bool IsKebabStyleLocksEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleLocks &&
                KebabStyleModSettingsFeatures.LocksAvailable();
        }

        public static bool IsKebabStyleNumbersEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleNumbers &&
                KebabStyleModSettingsFeatures.NumbersAvailable();
        }

        public static bool IsKebabStyleWhatsMissingEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleWhatsMissing &&
                KebabStyleModSettingsFeatures.WhatsMissingAvailable();
        }

        public static bool IsKebabStyleUsefulMarksEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleUsefulMarks &&
                KebabStyleModSettingsFeatures.UsefulMarksAvailable();
        }

        public static bool IsKebabStyleAdaptiveStorageEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAdaptiveStorage &&
                KebabStyleModSettingsFeatures.AdaptiveStorageAvailable();
        }

        public static bool IsKebabStyleAlienRaceEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAlienRace &&
                KebabStyleModSettingsFeatures.AlienRaceAvailable();
        }

        public static bool IsKebabStyleAllowToolEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAllowTool &&
                KebabStyleModSettingsFeatures.AllowToolAvailable();
        }

        public static bool IsKebabStyleAndroidsEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAndroids &&
                KebabStyleModSettingsFeatures.AndroidsAvailable();
        }

        public static bool IsKebabStyleAnimalTabEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAnimalTab &&
                KebabStyleModSettingsFeatures.AnimalTabAvailable();
        }

        public static bool IsKebabStyleAnimalControlsEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAnimalControls &&
                KebabStyleModSettingsFeatures.AnimalControlsAvailable();
        }

        public static bool IsKebabStyleAnimalsAreFunEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAnimalsAreFun &&
                KebabStyleModSettingsFeatures.AnimalsAreFunAvailable();
        }

        public static bool IsKebabStyleAnimalsLogicEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleAnimalsLogic &&
                KebabStyleModSettingsFeatures.AnimalsLogicAvailable();
        }

        public static bool IsKebabStyleEnergyTabEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleEnergyTab &&
                KebabStyleModSettingsFeatures.EnergyTabAvailable();
        }

        public static bool IsKebabStyleModDiffEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleModDiff &&
                KebabStyleModSettingsFeatures.ModDiffAvailable();
        }

        public static bool IsKebabStyleMendingEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleMending &&
                KebabStyleModSettingsFeatures.MendingAvailable();
        }

        public static bool IsKebabStylePrepareLandingEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStylePrepareLanding &&
                KebabStyleModSettingsFeatures.PrepareLandingAvailable();
        }

        public static bool IsKebabStyleCommunicableDiseasesEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleCommunicableDiseases &&
                KebabStyleModSettingsFeatures.CommunicableDiseasesAvailable();
        }

        public static bool IsKebabStyleNicePlantsEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleNicePlants &&
                KebabStyleModSettingsFeatures.NicePlantsAvailable();
        }

        public static bool IsKebabStyleNonUnoPinataEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleNonUnoPinata &&
                KebabStyleModSettingsFeatures.NonUnoPinataAvailable();
        }

        public static bool IsKebabStyleResearchTreeEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleResearchTree &&
                KebabStyleModSettingsFeatures.ResearchTreeAvailable();
        }

        public static bool IsKebabStyleRWLayoutEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleRWLayout &&
                KebabStyleModSettingsFeatures.RWLayoutAvailable();
        }

        public static bool IsKebabStyleSnapOutEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleSnapOut &&
                KebabStyleModSettingsFeatures.SnapOutAvailable();
        }

        public static bool IsKebabStyleZiToolsEnabled()
        {
            return IsKebabStyleModSettingsEnabled() && EnableKebabStyleZiTools &&
                KebabStyleModSettingsFeatures.ZiToolsAvailable();
        }

        /// <summary>
        /// True when Cat Crazy Time hooks should run: current enable when the load-reroll
        /// symptom is still present; Obsolete section plus leftover enable when SK already
        /// keeps saved num.
        ///
        /// True, когда хуки Cat Crazy Time должны работать: обычный enable, если реролл при
        /// load ещё есть; раздел «Устаревшие» плюс leftover enable, если SK уже хранит num.
        /// </summary>
        public static bool IsCatCrazyTimeEnabled()
        {
            return IsFixRunning(
                EnableCatCrazyTime,
                FixSymptomProbe.IsCatCrazyTimeLeftover(),
                FeatureAvailability.CatCrazyTime);
        }

        /// <summary>
        /// True when SeedsPlease Sow hooks should run: current enable while hop or TargetB NRE
        /// is still present; Obsolete section plus leftover enable when Seeds.dll already
        /// closed both.
        ///
        /// True, когда хуки SeedsPlease Sow должны работать: обычный enable, пока hop или
        /// TargetB NRE ещё есть; раздел «Устаревшие» плюс leftover enable, если Seeds.dll уже
        /// закрыл оба.
        /// </summary>
        public static bool IsSeedsPleaseSowFixEnabled()
        {
            return IsFixRunning(
                EnableSeedsPleaseSowFix,
                FixSymptomProbe.IsSeedsPleaseSowFixLeftover(),
                FeatureAvailability.SeedsPlease);
        }

        /// <summary>
        /// True when Craft Stuff hooks should run: current enable while SK still lacks a full
        /// CanMake max-stack pick; Obsolete section plus leftover enable when SK already closed
        /// that remainder.
        ///
        /// True, когда хуки Craft Stuff должны работать: обычный enable, пока SK ещё не берёт
        /// CanMake по max stack; раздел «Устаревшие» плюс leftover enable, если SK уже закрыл
        /// этот остаток.
        /// </summary>
        public static bool IsDominantIngredientStuffFixEnabled()
        {
            return IsFixRunning(
                EnableDominantIngredientStuffFix,
                FixSymptomProbe.IsCraftStuffFixLeftover(),
                FeatureAvailability.CraftStuff);
        }

        /// <summary>
        /// True when Starting Pawn Name hooks should run: current enable while
        /// NamerPersonCorunanEN still has a single-token r_name/name rule; Obsolete section
        /// plus leftover enable when every such rule already has a space or quotes.
        ///
        /// True, когда хуки Starting Pawn Name должны работать: обычный enable, пока у
        /// NamerPersonCorunanEN ещё есть однословное r_name/name; раздел «Устаревшие» плюс
        /// leftover enable, если у всех таких правил уже есть пробел или кавычки.
        /// </summary>
        public static bool IsStartingPawnNameFixEnabled()
        {
            return IsFixRunning(
                EnableStartingPawnNameFix,
                FixSymptomProbe.IsStartingPawnNameFixLeftover(),
                FeatureAvailability.StartingPawnName);
        }

        /// <summary>
        /// True when Starting Pawn Child Age hooks should run: current enable while
        /// SK.PawnGeneratorPatches does not yet store FixedBiologicalAge; Obsolete section
        /// plus leftover enable when that prefix already does.
        ///
        /// True, когда хуки Starting Pawn Child Age должны работать: обычный enable, пока
        /// SK.PawnGeneratorPatches ещё не пишет FixedBiologicalAge; раздел «Устаревшие» плюс
        /// leftover enable, если этот prefix уже пишет.
        /// </summary>
        public static bool IsStartingPawnChildAgeFixEnabled()
        {
            return IsFixRunning(
                EnableStartingPawnChildAgeFix,
                FixSymptomProbe.IsStartingPawnChildAgeFixLeftover(),
                FeatureAvailability.StartingPawnChildAge);
        }

        /// <summary>
        /// True when Tribal Leader hooks should run: current enable while
        /// SK.FactionLeaderGenerationPatches is absent; Obsolete section plus leftover
        /// enable when that Core_SK guard is loaded. XML patches are not this flag.
        ///
        /// True, когда хуки Tribal Leader должны работать: обычный enable, пока нет
        /// SK.FactionLeaderGenerationPatches; раздел «Устаревшие» плюс leftover enable,
        /// если этот guard Core_SK загружен. XML-патчи этим флагом не управляются.
        /// </summary>
        public static bool IsNeanderthalChiefLeaderFixEnabled()
        {
            return IsFixRunning(
                EnableNeanderthalChiefLeaderFix,
                FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover(),
                FeatureAvailability.TribalLeader);
        }

        /// <summary>
        /// True when Architect Info Box hooks should run: current enable while
        /// SK.Patch_ArchitectCategoryTab_DoInfoBox is absent; Obsolete section plus leftover
        /// enable when that Core_SK cache is loaded.
        ///
        /// True, когда хуки Architect Info Box должны работать: обычный enable, пока нет
        /// SK.Patch_ArchitectCategoryTab_DoInfoBox; раздел «Устаревшие» плюс leftover enable,
        /// если этот кеш Core_SK загружен.
        /// </summary>
        public static bool IsArchitectInfoBoxFpsFixEnabled()
        {
            return IsFixRunning(
                EnableArchitectInfoBoxFpsFix,
                FixSymptomProbe.IsArchitectInfoBoxFpsFixLeftover(),
                FeatureAvailability.ArchitectInfoBox);
        }

        /// <summary>
        /// True when the high-energy laser hooks should run: current enable while the HSK scan
        /// still walks every map thing or its shape is not the ThingsOfDef pair; Obsolete
        /// section plus leftover enable when that method already loads MeteorIncoming and
        /// RazorRainIncoming through ThingsOfDef and does not call get_AllThings.
        ///
        /// True, когда хуки высокоэнергетического лазера должны работать: обычный enable, пока
        /// обход HSK ещё идёт по всем вещам карты или его форма не пара ThingsOfDef; раздел
        /// «Устаревшие» плюс leftover enable, если метод уже грузит MeteorIncoming и
        /// RazorRainIncoming через ThingsOfDef и не вызывает get_AllThings.
        /// </summary>
        public static bool IsRimatomicsHelFpsFixEnabled()
        {
            return IsFixRunning(
                EnableRimatomicsHelFpsFix,
                FixSymptomProbe.IsRimatomicsHelFpsFixLeftover(),
                FeatureAvailability.RimatomicsHel);
        }

        /// <summary>
        /// True when the disease complication hook should run: current enable while IsReady still
        /// passes the per-tick argument; Obsolete section plus leftover enable when it already
        /// passes the current severity.
        ///
        /// True, когда хук осложнений болезни должен работать: обычный enable, пока IsReady ещё
        /// передаёт аргумент за тик; раздел «Устаревшие» плюс leftover enable, если уже передаётся
        /// текущая тяжесть.
        /// </summary>
        public static bool IsDiseaseComplicationFixEnabled()
        {
            return IsFixRunning(
                EnableDiseaseComplicationFix,
                FixSymptomProbe.IsDiseaseComplicationFixLeftover(),
                FeatureAvailability.DiseaseComplication);
        }

        /// <summary>
        /// True when trait gain should run: current enable while both upstream counters are
        /// absent; Obsolete section plus leftover enable when SK.TraitChangerMapComponent or
        /// HSK.TraitGrowth.TraitGrowthMapComponent already counts cannibalism every 1200 ticks
        /// to 2200. The tick still does nothing while either counter is loaded.
        ///
        /// True, когда выдача черт должна работать: обычный enable, пока нет обоих счётчиков;
        /// раздел «Устаревшие» плюс leftover enable, если SK.TraitChangerMapComponent или
        /// HSK.TraitGrowth.TraitGrowthMapComponent уже считает каннибализм каждые 1200 тиков
        /// до 2200. Тик всё равно ничего не делает, пока загружен любой из них.
        /// </summary>
        public static bool IsTraitGainFixEnabled()
        {
            return IsFixRunning(
                EnableTraitGainFix,
                FixSymptomProbe.IsTraitGainFixLeftover(),
                FeatureAvailability.TraitGain);
        }

        /// <summary>
        /// True when the sold-pawn relations hook should run: current enable while
        /// SK.Patch_SoldPawnExitGoodwill does not yet clear the tend count; Obsolete section
        /// plus leftover enable when that Core_SK postfix already does.
        ///
        /// True, когда хук отношений за проданную пешку должен работать: обычный enable, пока
        /// SK.Patch_SoldPawnExitGoodwill ещё не обнуляет счётчик лечений; раздел «Устаревшие»
        /// плюс leftover enable, если этот postfix Core_SK уже обнуляет.
        /// </summary>
        public static bool IsSoldPawnExitGoodwillFixEnabled()
        {
            return IsFixRunning(
                EnableSoldPawnExitGoodwillFix,
                FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover(),
                FeatureAvailability.SoldPawn);
        }

        /// <summary>
        /// True when the log-copy postfix should run: current enable while HugsLib still
        /// returns a different file than the one the game is writing. Obsolete section plus
        /// leftover enable when that method already returns the game file. HugsLib absent
        /// blocks the hook.
        ///
        /// True, когда постфикс копирования лога должен работать: обычный enable, пока HugsLib
        /// ещё возвращает другой файл, чем тот, который пишет игра. Раздел «Устаревшие» плюс
        /// leftover enable, если этот метод уже возвращает файл игры. Без HugsLib хук не
        /// работает.
        /// </summary>
        public static bool IsHugsLibLogPathFixEnabled()
        {
            return IsFixRunning(
                EnableHugsLibLogPathFix,
                FixSymptomProbe.IsHugsLibLogPathFixLeftover(),
                FeatureAvailability.HugsLibLogPath);
        }

        /// <summary>
        /// True when the recipe-page product count should gain a space: current enable while
        /// the glued "x" is still written. Obsolete section plus leftover enable when that
        /// line already has a space. WikiRim absent blocks the hook.
        ///
        /// True, когда на странице рецепта перед числом продукта нужен пробел: обычный enable,
        /// пока всё ещё пишется склеенный "x". Раздел «Устаревшие» плюс leftover enable, если
        /// в этой строке уже есть пробел. Без WikiRim хук не работает.
        /// </summary>
        public static bool IsWikiRimRecipeCountFixEnabled()
        {
            return IsFixRunning(
                EnableWikiRimRecipeCountFix,
                FixSymptomProbe.IsWikiRimRecipeCountFixLeftover(),
                FeatureAvailability.WikiRimRecipeCount);
        }

        /// <summary>
        /// True when a terrain brush should refuse ground a building already on the cell cannot
        /// stand on. Obsolete section plus leftover enable when either the brush spawn or the
        /// placement preview already refuses that result. One site turns the whole fix off.
        /// Fertile Fields absent blocks the hooks.
        ///
        /// True, когда кисть ландшафта должна отказывать в земле, на которой уже стоящая
        /// постройка не может стоять. Раздел «Устаревшие» плюс leftover enable, если появление
        /// кисти или предпросмотр установки уже отказывает в таком итоге. Одно место выключает
        /// фикс целиком. Без Fertile Fields хуки не работают.
        /// </summary>
        public static bool IsTerrainUnderBuildingsFixEnabled()
        {
            return IsFixRunning(
                EnableTerrainUnderBuildingsFix,
                FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover(),
                FeatureAvailability.TerrainUnderBuildings);
        }

        /// <summary>
        /// True when a handler's extra animal food should stay in inventory. Obsolete section
        /// plus leftover enable when the hold count is already refreshed. Combat Extended
        /// absent blocks the hook.
        ///
        /// True, когда лишний корм у дрессировщика должен оставаться в инвентаре. Раздел
        /// «Устаревшие» плюс leftover enable, если число запаса уже обновляется. Без Combat
        /// Extended хук не работает.
        /// </summary>
        public static bool IsHandlerFoodDropFixEnabled()
        {
            return IsFixRunning(
                EnableHandlerFoodDropFix,
                FixSymptomProbe.IsHandlerFoodDropFixLeftover(),
                FeatureAvailability.HandlerFoodDrop);
        }

        /// <summary>
        /// True when roof hit points and roof fires should follow Enable damage and Enable roof
        /// fires. Obsolete section plus leftover enable when any one Stratum site already
        /// follows either toggle. One site turns the whole fix off. Stratum absent blocks the hooks.
        ///
        /// True, когда прочность крыши и пожар крыши должны слушаться Enable damage и Enable
        /// roof fires. Раздел «Устаревшие» плюс leftover enable, если хотя бы одно место Stratum
        /// уже слушается любой из этих галок. Одно место выключает фикс целиком. Без Stratum
        /// хуки не работают.
        /// </summary>
        public static bool IsRoofDamageAndFireFixEnabled()
        {
            return IsFixRunning(
                EnableRoofDamageAndFireFix,
                FixSymptomProbe.IsRoofDamageAndFireFixLeftover(),
                FeatureAvailability.RoofDamageAndFire);
        }

        /// <summary>
        /// True when clothes and armor that cannot be made should drop off the research tab.
        /// Obsolete section plus leftover enable when no apparel still has research without a bench.
        /// Research Tree SK absent blocks the hook.
        ///
        /// True, когда одежда и броня, которые нельзя изготовить, должны исчезнуть из вкладки технологий.
        /// Раздел «Устаревшие» плюс leftover enable, если ни у одной одежды нет исследования без станка.
        /// Без Research Tree SK хук не работает.
        /// </summary>
        public static bool IsCraftableArmorsResearchFixEnabled()
        {
            return IsFixRunning(
                EnableCraftableArmorsResearchFix,
                FixSymptomProbe.IsCraftableArmorsResearchFixLeftover(),
                FeatureAvailability.CraftableArmorsResearch);
        }

        /// <summary>
        /// True when an open skyfaller landing should leave the neighboring roof alone.
        /// Obsolete section plus leftover enable when HitRoof_Prefix already returns before
        /// the expanded rect. Stratum absent blocks the hook.
        ///
        /// True, когда открытая посадка скайфоллера должна оставить соседнюю крышу.
        /// Раздел «Устаревшие» плюс leftover enable, если HitRoof_Prefix уже выходит до
        /// расширенного прямоугольника. Без Stratum хук не работает.
        /// </summary>
        public static bool IsSkyfallerOpenLandingRoofFixEnabled()
        {
            return IsFixRunning(
                EnableSkyfallerOpenLandingRoofFix,
                FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover(),
                FeatureAvailability.SkyfallerOpenLanding);
        }

        /// <summary>
        /// True when logging raiders should pick up the logs they chopped. Current enable
        /// while Core SK does not already haul Wooden and WoodLogs. Obsolete section plus
        /// leftover enable when that Core SK hook is present. Raid Extension absent blocks the hook.
        ///
        /// True, когда лесорубы должны забирать нарубленные брёвна. Обычный enable, пока Core SK
        /// ещё не уносит Wooden и WoodLogs. Раздел «Устаревшие» плюс leftover enable, если этот
        /// хук Core SK уже есть. Без Raid Extension хук не работает.
        /// </summary>
        public static bool IsLoggingWoodLeaveFixEnabled()
        {
            return IsFixRunning(
                EnableLoggingWoodLeaveFix,
                FixSymptomProbe.IsLoggingWoodLeaveFixLeftover(),
                FeatureAvailability.LoggingWoodLeave);
        }

        /// <summary>
        /// True when a roof cell that is already fully repaired should leave the repair job.
        /// Obsolete section plus leftover enable when any one Stratum site already refuses or
        /// drops that cell. One site turns the whole fix off. Stratum absent, or repair members
        /// of the wrong shape, block the hooks.
        ///
        /// True, когда клетка крыши, которая уже полностью починена, не должна получать работу починки.
        /// Раздел «Устаревшие» плюс leftover enable, если хотя бы одно место Stratum уже не берёт
        /// такую клетку или снимает её с очереди. Одно место выключает фикс целиком. Без Stratum
        /// или при другой форме членов починки хуки не работают.
        /// </summary>
        public static bool IsThickRoofRepairFixEnabled()
        {
            return IsFixRunning(
                EnableThickRoofRepairFix,
                FixSymptomProbe.IsThickRoofRepairFixLeftover(),
                FeatureAvailability.ThickRoofRepair);
        }

        /// <summary>
        /// True when a prisoner should not take a weapon from this Combat Extended giver.
        /// Combat Extended absent, or a giver call this hook depends on, blocks the hook.
        ///
        /// True, когда пленник не должен брать оружие у этого giver Combat Extended.
        /// Без Combat Extended или без вызова, от которого зависит хук, хук не работает.
        /// </summary>
        public static bool IsPrisonerCaravanWeaponFixEnabled()
        {
            return IsFixRunning(
                EnablePrisonerCaravanWeaponFix,
                false,
                FeatureAvailability.PrisonerCaravanWeapon);
        }

        /// <summary>
        /// True when a fishing TakeInventory should record a hold for the bait stack.
        /// Core SK or Combat Extended absent, or a call this hook depends on, blocks the hook.
        ///
        /// True, когда TakeInventory рыбалки должен записать запас для стопки наживки.
        /// Без Core SK или Combat Extended, или без вызова, от которого зависит хук, хук не работает.
        /// </summary>
        public static bool IsFishingBaitPickupFixEnabled()
        {
            return IsFixRunning(
                EnableFishingBaitPickupFix,
                false,
                FeatureAvailability.FishingBaitPickup);
        }

        /// <summary>
        /// True when a door set to pets should refuse a colony animal that missed the small-pet allow.
        /// Locks absent, or a call this hook depends on, blocks the hook.
        ///
        /// True, когда дверь в режиме питомцев должна не пустить животное поселения, не прошедшее
        /// допуск мелкого питомца. Без Locks, или без вызова, от которого зависит хук, хук не работает.
        /// </summary>
        public static bool IsLocksPetDoorFixEnabled()
        {
            return IsFixRunning(
                EnableLocksPetDoorFix,
                false,
                FeatureAvailability.LocksPetDoor);
        }

        /// <summary>
        /// True when an animal in a forming caravan should stay on the door's animal rules.
        /// Locks absent, or a call this hook depends on, blocks the hook.
        ///
        /// True, когда животное в собирающемся караване должно остаться на правилах двери для
        /// животных. Без Locks, или без вызова, от которого зависит хук, хук не работает.
        /// </summary>
        public static bool IsFormingCaravanDoorFixEnabled()
        {
            return IsFixRunning(
                EnableFormingCaravanDoorFix,
                false,
                FeatureAvailability.FormingCaravanDoor);
        }

        /// <summary>
        /// True when a cell door should refuse an animal that cannot pass a fence unless someone
        /// this door allows is leading it. Core SK absent, or a call this hook depends on, blocks
        /// the hook.
        ///
        /// True, когда дверь камеры должна не пустить животное, которое не проходит через ограду,
        /// если его не ведёт тот, кого эта дверь пускает. Без Core SK, или без вызова, от которого
        /// зависит хук, хук не работает.
        /// </summary>
        public static bool IsCellDoorFixEnabled()
        {
            return IsFixRunning(
                EnableCellDoorFix,
                false,
                FeatureAvailability.CellDoor);
        }

        /// <summary>
        /// True when a dev toolbar icon drawn after the toolbar's own buttons should stay inside
        /// the toolbar. A changed toolbar method, or Core SK already updating that width, blocks
        /// the hook.
        ///
        /// True, когда значок панели разработчика, нарисованный после её собственных кнопок, должен
        /// оставаться внутри панели. Изменённый метод панели, или Core SK, который уже обновляет
        /// эту ширину, хук не пускает.
        /// </summary>
        public static bool IsDevToolbarIconFixEnabled()
        {
            return IsFixRunning(
                EnableDevToolbarIconFix,
                false,
                FeatureAvailability.DevToolbar);
        }

        /// <summary>
        /// True when the Rename Everything settings window should skip the per-frame settings
        /// write. Rename Everything absent blocks the hook.
        ///
        /// True, когда окно настроек Rename Everything должно пропускать запись настроек на
        /// каждом кадре. Без Rename Everything хук не работает.
        /// </summary>
        public static bool IsRenameEverythingSettingsSaveFixEnabled()
        {
            return IsFixRunning(
                EnableRenameEverythingSettingsSaveFix,
                false,
                FeatureAvailability.RenameEverythingSettingsSave);
        }

        /// <summary>
        /// True when the Communicable Diseases settings window should skip the per-frame
        /// settings write. The hook stays off when that draw no longer calls the write, or
        /// when Communicable Diseases is absent.
        ///
        /// True, когда окно настроек Communicable Diseases должно пропускать запись настроек на
        /// каждом кадре. Хук не работает, когда эта отрисовка больше не зовёт запись или когда
        /// Communicable Diseases нет.
        /// </summary>
        public static bool IsCommunicableDiseasesSettingsSaveEnabled()
        {
            return IsFixRunning(
                EnableCommunicableDiseasesSettingsSave,
                false,
                FeatureAvailability.CommunicableDiseasesSettingsSave);
        }

        /// <summary>
        /// True when the faction-bombardment hooks should run. Obsolete section plus leftover
        /// enable when SK.FactionalWarPawnGroupPatches already fills an empty group or removes
        /// a one-sided pair. One site turns the whole fix off. Factional War absent blocks the hooks.
        ///
        /// True, когда хуки фракционной бомбардировки должны работать. Раздел «Устаревшие» плюс
        /// leftover enable, если SK.FactionalWarPawnGroupPatches уже заполняет пустую группу или
        /// снимает одностороннюю пару. Одно место выключает фикс целиком. Без Factional War
        /// хуки не работают.
        /// </summary>
        public static bool IsFactionBombardmentOneSideFixEnabled()
        {
            return IsFixRunning(
                EnableFactionBombardmentOneSideFix,
                FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover(),
                FeatureAvailability.FactionBombardment);
        }

        /// <summary>
        /// True when the manned-turret last-shot prefix should run: current enable while
        /// SK.TurretGunCEPatches does not yet refuse BeginBurst. Obsolete section plus leftover
        /// enable when that Core_SK prefix already refuses the shot, waits one frame, and queues
        /// the detour. Combat Extended absent blocks the hook.
        ///
        /// True, когда prefix дострела обитаемого орудия должен работать: обычный enable, пока
        /// SK.TurretGunCEPatches ещё не отказывает BeginBurst. Раздел «Устаревшие» плюс leftover
        /// enable, если этот prefix Core_SK уже отказывает в выстреле, ждёт один кадр и ставит
        /// детур в очередь. Без Combat Extended хук не работает.
        /// </summary>
        public static bool IsTurretUndraftLastShotFixEnabled()
        {
            return IsFixRunning(
                EnableTurretUndraftLastShotFix,
                FixSymptomProbe.IsTurretUndraftLastShotFixLeftover(),
                FeatureAvailability.TurretUndraftLastShot);
        }

        public static bool IsBurnWeaponBillFixEnabled()
        {
            return IsFixRunning(
                EnableBurnWeaponBillFix,
                FixSymptomProbe.IsBurnWeaponBillFixLeftover(),
                FeatureAvailability.BurnWeapon);
        }

        public static bool IsBreachAxeWorkAmountFixEnabled()
        {
            return IsFixRunning(
                EnableBreachAxeWorkAmountFix,
                FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover(),
                FeatureAvailability.BreachAxe);
        }

        public static bool IsRawFungusBillFixEnabled()
        {
            return IsFixRunning(
                EnableRawFungusBillFix,
                FixSymptomProbe.IsRawFungusBillFixLeftover(),
                FeatureAvailability.RawFungus);
        }

        /// <summary>
        /// True when Anomaly Injured Fleeing hooks should run: current enable while ESP still
        /// starts SelfPreservation on mutants that prevent mental breaks; Obsolete section plus
        /// leftover enable when Core_SK or ESP already skip those pawns.
        ///
        /// True, когда хуки Anomaly Injured Fleeing должны работать: обычный enable, пока ESP ещё
        /// стартует SelfPreservation на мутантах без mental breaks; раздел «Устаревшие» плюс
        /// leftover enable, если Core_SK или ESP уже пропускают этих пешек.
        /// </summary>
        public static bool IsAnomalyEspFleeFixEnabled()
        {
            return IsFixRunning(
                EnableAnomalyEspFleeFix,
                FixSymptomProbe.IsAnomalyEspFleeFixLeftover(),
                FeatureAvailability.AnomalyEsp);
        }

        /// <summary>
        /// True when the main-menu background fit transpiler should run: current enable while
        /// RimThemesLite Prefix still calls Screen width or height, or that Prefix is absent.
        /// Obsolete section plus leftover enable when the Prefix exists and no longer calls them.
        ///
        /// True, когда транспайлер фона главного меню должен ставиться: обычный enable, пока
        /// Prefix RimThemesLite ещё вызывает ширину или высоту Screen, или этого Prefix нет.
        /// Раздел «Устаревшие» плюс leftover enable, если Prefix есть и этого больше не делает.
        /// </summary>
        public static bool IsMainMenuBgFitFixEnabled()
        {
            return IsFixRunning(
                EnableMainMenuBgFitFix,
                FixSymptomProbe.IsMainMenuBgFitFixLeftover(),
                FeatureAvailability.MainMenuBg);
        }

        /// <summary>
        /// True when the resource-list copies should run: current enable while GUIContent has no
        /// m_Text field. Obsolete section plus leftover enable when that field is present.
        ///
        /// True, когда копии списка ресурсов должны ставиться: обычный enable, пока у GUIContent
        /// нет поля m_Text. Раздел «Устаревшие» плюс leftover enable, если это поле есть.
        /// </summary>
        public static bool IsToggleableReadoutsGuiFixEnabled()
        {
            return IsFixRunning(
                EnableToggleableReadoutsGuiFix,
                FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover(),
                FeatureAvailability.ToggleableReadouts);
        }

        /// <summary>
        /// True when Fermenter Fill hooks should run: current enable while CommitIngredients still
        /// aborts extra stacks; Obsolete section plus leftover enable when that abort is gone.
        ///
        /// True, когда хуки Fermenter Fill должны работать: обычный enable, пока CommitIngredients
        /// ещё рвёт лишние стаки; раздел «Устаревшие» плюс leftover enable, если этого abort уже нет.
        /// </summary>
        public static bool IsUfFillExtraIngredientsFixEnabled()
        {
            return IsFixRunning(
                EnableUfFillExtraIngredientsFix,
                FixSymptomProbe.IsUfFillFixLeftover(),
                FeatureAvailability.UfFill);
        }

        public static bool HasAnyObsoleteLeftover()
        {
            return FixSymptomProbe.HasAnyLeftover();
        }

        private const float SettingsCheckboxRowHeight = 32f;
        private const float FeatureHeaderLeadingSpacerHeight = SettingsCheckboxRowHeight * 0.5f;
        private const float ObsoleteHeaderLeadingSpacerHeight = FeatureHeaderLeadingSpacerHeight * 3f;
        private const float SettingsCheckboxRowGap = 2f;
        private const float SettingsSectionHeaderHeight = 28f;
        private const float SettingsScrollBarWidth = 16f;
        private const float CheckboxControlSize = 24f;
        private const float FeatureResetButtonWidth = 80f;
        private const float FeatureResetButtonGap = 4f;
        private const float FullResetButtonHeight = 30f;
        private const float FullResetButtonWidth = 280f;
        private const float FeatureBodyContentInset = 4f;
        private const float HeaderControlsRightInset = 4f;
        private const float UnwrappedLabelWidthPad = 2f;
        private const float SettingsTabsHeight = 32f;
        private const float NonDefaultUnderlineThickness = 1f;

        private enum SettingsTabKind
        {
            Notifications,
            Patches,
            Fixes,
        }

        private static readonly Color SettingsRowSeparatorColor = new Color(0.55f, 0.55f, 0.55f, 0.8f);
        private static readonly Color FeatureBodyPanelFillColor = new Color(0f, 0f, 0f, 0.22f);
        private static readonly Color SettingsTabFillColor = new Color(0f, 0f, 0f, 0.8f);
        private static readonly Color SettingsTabSelectedFillColor = new Color(0.32f, 0.32f, 0.36f, 0.88f);
        private static readonly Color SettingsTabSelectedGlowColor = new Color(0.85f, 0.88f, 1f, 0.95f);
        private static readonly Color RestartPendingOutlineColor = new Color(0.95f, 0.85f, 0.15f);
        private static readonly Color ModeDigitActiveColor = new Color(0.25f, 0.9f, 0.25f);
        private static readonly Color ModeDigitInactiveColor = Color.white;
        private static readonly Color ModeDigitDisabledColor = Color.white;
        private static readonly Color SupersededHeaderColor = new Color(0.95f, 0.25f, 0.25f);
        private static readonly Color NonDefaultUnderlineColor = new Color(0.45f, 0.78f, 1f);
        private static readonly Color SettingsDisabledVeilColor = new Color(0f, 0f, 0f, 0.45f);
        private static readonly Color RelevancePercentPositiveColor = new Color(1f, 0.85f, 0.15f);
        private static readonly Color RelevancePercentZeroColor = new Color(0.95f, 0.22f, 0.22f);

        private const int CatCrazyTimeFixRelevancePercent = 0;
        private const int ObsoleteFixRelevancePercent = 0;

        private static Texture2D featureHeaderAlphaGradientTex;

        private readonly List<float> featureBodyPanelHeightCachesNotifications = new List<float>();
        private readonly List<float> featureBodyPanelHeightCachesPatches = new List<float>();
        private readonly List<float> featureBodyPanelHeightCachesFixes = new List<float>();
        private List<float> featureBodyPanelHeightCaches;
        private int featureBodyPanelDrawIndex;
        private static float bodyContentInset;
        private static bool bodyContentInteractive = true;

        private SettingsTabKind selectedSettingsTab = SettingsTabKind.Notifications;
        private Vector2 settingsScrollPositionNotifications;
        private Vector2 settingsScrollPositionPatches;
        private Vector2 settingsScrollPositionFixes;
        private static readonly QuickSearchWidget NotificationsSearchWidget = new QuickSearchWidget();
        static bool drawingObsoleteSection;
        static bool featureSearchCollecting;
        static int featureSearchHitsWhileCollecting;
        static int featureSearchDrawn;
        private const float SettingsListingCanvasHeightMin = 8000f;

        private float scrollContentHeightNotifications;
        private float scrollContentHeightPatches = 500f;
        private float scrollContentHeightFixes = 1100f;

        /// <summary>
        /// Same preset gradient as kebab limits modified-limit highlight colors.
        ///
        /// Тот же градиент, что у kebab limits для цвета изменённых лимитов.
        /// </summary>
        private static readonly Color[] BlockSeparatorGradientColors =
        {
            new Color(1f, 1f, 0.2f),
            new Color(1f, 0.55f, 0.1f),
            new Color(0.35f, 1f, 0.45f),
            new Color(0.45f, 0.75f, 1f),
            new Color(1f, 0.45f, 0.75f),
            new Color(0.9f, 0.9f, 0.9f),
        };

        public void DrawSettings(Rect inRect)
        {
            ClearAlwaysInteractiveRects();
            FixErrorTraceUi.BeginHoverFrame();
            FixErrorTraceUi.SetDrawBounds(inRect);
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;

            Rect resetRow = new Rect(inRect.x, inRect.y, inRect.width, FullResetButtonHeight);
            DrawFullResetButton(resetRow, inRect.width);
            DrawTabResetButton(resetRow);

            Rect tabBarRect = new Rect(
                inRect.x,
                inRect.y + FullResetButtonHeight + SettingsCheckboxRowGap,
                inRect.width,
                SettingsTabsHeight);
            DrawSettingsTabBar(tabBarRect);

            Rect rainbowRect = new Rect(inRect.x, tabBarRect.yMax, inRect.width, 1f);
            DrawGradientLine(rainbowRect);

            Rect searchRow = new Rect(inRect.x, rainbowRect.yMax, inRect.width, SettingsCheckboxRowHeight);
            DrawSettingsSearchRow(searchRow);
            DrawSearchRowFrame(searchRow);

            float contentTop = searchRow.yMax + SettingsCheckboxRowGap;
            Rect tabContentRect = new Rect(
                inRect.x,
                contentTop,
                inRect.width,
                Mathf.Max(0f, inRect.yMax - contentTop));

            switch (selectedSettingsTab)
            {
                case SettingsTabKind.Patches:
                    DrawTabScrollContent(
                        tabContentRect,
                        ref settingsScrollPositionPatches,
                        ref scrollContentHeightPatches,
                        featureBodyPanelHeightCachesPatches,
                        DrawPatchesTabContents);
                    break;
                case SettingsTabKind.Fixes:
                    DrawTabScrollContent(
                        tabContentRect,
                        ref settingsScrollPositionFixes,
                        ref scrollContentHeightFixes,
                        featureBodyPanelHeightCachesFixes,
                        DrawFixesTabContents);
                    break;
                default:
                    DrawTabScrollContent(
                        tabContentRect,
                        ref settingsScrollPositionNotifications,
                        ref scrollContentHeightNotifications,
                        featureBodyPanelHeightCachesNotifications,
                        DrawNotificationsTabContents,
                        EstimateNotificationsListingCanvasHeight());
                    break;
            }

            FixErrorTraceUi.DrawHoverPanelIfNeeded();
        }

        /// <summary>
        /// Draws the three settings tabs.
        ///
        /// Рисует три вкладки настроек.
        /// </summary>
        private void DrawSettingsTabBar(Rect tabBarRect)
        {
            float tabWidth = tabBarRect.width / 3f;
            DrawOneSettingsTab(
                new Rect(tabBarRect.x, tabBarRect.y, tabWidth, tabBarRect.height),
                "KebabTweaks.Tab.Notifications".Translate(),
                SettingsTabKind.Notifications);
            DrawOneSettingsTab(
                new Rect(tabBarRect.x + tabWidth, tabBarRect.y, tabWidth, tabBarRect.height),
                "KebabTweaks.Tab.Patches".Translate(),
                SettingsTabKind.Patches);
            DrawOneSettingsTab(
                new Rect(tabBarRect.x + tabWidth * 2f, tabBarRect.y, tabWidth, tabBarRect.height),
                "KebabTweaks.Tab.Fixes".Translate(),
                SettingsTabKind.Fixes);
        }

        private void DrawOneSettingsTab(Rect tabRect, string label, SettingsTabKind kind)
        {
            bool selected = selectedSettingsTab == kind;
            if (Event.current.type == EventType.Repaint)
            {
                Color previous = GUI.color;
                GUI.color = selected ? SettingsTabSelectedFillColor : SettingsTabFillColor;
                GUI.DrawTexture(tabRect, BaseContent.WhiteTex);
                if (selected)
                {
                    DrawInnerBoxBorder(tabRect, 2f, SettingsTabSelectedGlowColor);
                    GUI.color = SettingsTabSelectedGlowColor;
                    GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 2f, tabRect.width, 2f), BaseContent.WhiteTex);
                }
                else
                {
                    GUI.color = SettingsRowSeparatorColor;
                    GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 1f, tabRect.width, 1f), BaseContent.WhiteTex);
                    GUI.DrawTexture(new Rect(tabRect.xMax - 1f, tabRect.y, 1f, tabRect.height), BaseContent.WhiteTex);
                }

                GUI.color = previous;
            }

            if (Widgets.ButtonInvisible(tabRect))
            {
                selectedSettingsTab = kind;
            }

            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleCenter;
            DrawUnwrappedLabel(tabRect, label);
            Text.Anchor = previousAnchor;
        }

        private static float EstimateNotificationsListingCanvasHeight()
        {
            int checkboxRows =
                SuppressibleScreenMessages.All.Length
                + SuppressibleLetters.All.Length
                + SuppressibleAlerts.All.Length;
            const float overhead = 480f;
            float rowSlot = SettingsCheckboxRowHeight + SettingsCheckboxRowGap + 2f;
            return Mathf.Max(
                SettingsListingCanvasHeightMin,
                overhead + checkboxRows * rowSlot * 1.35f);
        }

        private void DrawTabScrollContent(
            Rect tabContentRect,
            ref Vector2 scrollPosition,
            ref float contentHeight,
            List<float> panelHeightCaches,
            Action<Listing_Standard, float> drawContents,
            float listingCanvasMin = SettingsListingCanvasHeightMin)
        {
            featureBodyPanelHeightCaches = panelHeightCaches;
            featureBodyPanelDrawIndex = 0;

            float viewWidth = tabContentRect.width - SettingsScrollBarWidth;
            float scrollHeight = Mathf.Max(contentHeight, tabContentRect.height);
            Rect viewRect = new Rect(0f, 0f, viewWidth, scrollHeight);
            Widgets.BeginScrollView(tabContentRect, ref scrollPosition, viewRect);
            FixErrorTraceUi.SetScrollContext(tabContentRect, scrollPosition);

            Listing_Standard listing = new Listing_Standard();
            listing.ColumnWidth = viewWidth;
            // Listing_Standard stops advancing CurHeight past the Begin() height - size canvas to catalog.
            float canvasHeight = Mathf.Max(listingCanvasMin, scrollHeight);
            listing.Begin(new Rect(0f, 0f, viewWidth, canvasHeight));
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.UpperLeft;
            drawContents(listing, viewWidth);
            float measured = listing.CurHeight + SettingsCheckboxRowGap;
            listing.End();
            Widgets.EndScrollView();

            if (measured > 1f)
            {
                contentHeight = Mathf.Max(measured, tabContentRect.height);
            }
        }

        private void DrawNotificationsTabContents(Listing_Standard listing, float fullWidth)
        {
            DrawKebabSwitchesBlock(listing, fullWidth);
        }

        private void DrawPatchesTabContents(Listing_Standard listing, float fullWidth)
        {
            featureSearchDrawn = 0;
            DrawKebabStyleModSettingsPatchBlock(listing, fullWidth);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.LowTpsPawnDump",
                "KebabTweaks.Patch.LowTpsPawnDump".Translate(),
                "KebabTweaks.Patch.LowTpsPawnDump.Tooltip".Translate(),
                SupersededStandaloneMods.LowTpsPawnDump,
                ref EnableLowTpsPawnDump, AppliedLowTpsPawnDump, false, false, ResetLowTpsPawnDump,
                () =>
                {
                    DrawSettingsEnableLoggingCheckboxRow(listing, "LowTpsPawnDump.EnableLogging".Translate(),
                        () => LowTpsEnableLogging, v => LowTpsEnableLogging = v,
                        "LowTpsPawnDump.EnableLoggingTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(listing, "LowTpsPawnDump.ColonistsOnly".Translate(),
                        ref LowTpsColonistsOnly, false,
                        "LowTpsPawnDump.ColonistsOnlyTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(listing, "LowTpsPawnDump.SkipWhenPaused".Translate(),
                        ref LowTpsSkipWhenPaused, false,
                        "LowTpsPawnDump.SkipWhenPausedTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawBodyContentNumericFloatRow(
                        listing,
                        fullWidth,
                        "LowTpsPawnDump.TpsThreshold".Translate(),
                        ref LowTpsThreshold,
                        ref LowTpsThreshold_Buffer,
                        10f,
                        900f,
                        DefaultLowTpsThreshold);
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawBodyContentNumericFloatRow(
                        listing,
                        fullWidth,
                        "LowTpsPawnDump.LogCooldownSeconds".Translate(),
                        ref LowTpsLogCooldownSeconds,
                        ref LowTpsLogCooldownSeconds_Buffer,
                        0.25f,
                        10f,
                        DefaultLowTpsLogCooldownSeconds);
                    listing.Gap(SettingsCheckboxRowGap);
                },
                leadingSpacer: false,
                availabilityId: FeatureAvailability.LowTps,
                extraSearchKeys: new[]
                {
                    "LowTpsPawnDump.EnableLogging",
                    "LowTpsPawnDump.EnableLoggingTooltip",
                    "LowTpsPawnDump.ColonistsOnly",
                    "LowTpsPawnDump.ColonistsOnlyTooltip",
                    "LowTpsPawnDump.SkipWhenPaused",
                    "LowTpsPawnDump.SkipWhenPausedTooltip",
                    "LowTpsPawnDump.TpsThreshold",
                    "LowTpsPawnDump.LogCooldownSeconds",
                });

            DrawWorkTabSearchPatchBlock(listing, fullWidth);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.DrillLimit",
                "KebabTweaks.Patch.DrillLimit".Translate(),
                DrillLimitText.PatchTooltip(),
                null,
                ref EnableDrillLimitPatch, AppliedDrillLimitPatch, true, false,
                ResetDrillLimitPatch,
                () =>
                {
                    DrawSettingsCheckboxRow(
                        listing,
                        "DrillLimit.ValueField".Translate(),
                        ref EnableDrillLimitValueField,
                        true,
                        "DrillLimit.ValueFieldTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    bool anyResourceBefore = EnableDrillLimitAnyResource;
                    DrawSettingsCheckboxRow(
                        listing,
                        "DrillLimit.AnyResource".Translate(),
                        ref EnableDrillLimitAnyResource,
                        true,
                        "DrillLimit.AnyResourceTooltip".Translate());
                    if (anyResourceBefore && !EnableDrillLimitAnyResource)
                    {
                        DrillLimitState.ClearPins();
                    }

                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawBodyContentNumericIntRow(
                        listing,
                        fullWidth,
                        "DrillLimit.Max".Translate(),
                        ref DrillLimitMax,
                        ref DrillLimitMax_Buffer,
                        0,
                        MaxDrillLimitMax,
                        DefaultDrillLimitMax);

                    listing.Gap(SettingsCheckboxRowGap);
                },
                availabilityId: FeatureAvailability.DrillLimit,
                extraSearchKeys: new[]
                {
                    "DrillLimit.ValueField",
                    "DrillLimit.ValueFieldTooltip",
                    "DrillLimit.AnyResource",
                    "DrillLimit.AnyResourceTooltip",
                    "DrillLimit.Max",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.IdleWorkSearchCooldown",
                "KebabTweaks.Patch.IdleWorkSearchCooldown".Translate(),
                "KebabTweaks.Patch.IdleWorkSearchCooldown.Tooltip".Translate(),
                null,
                ref EnableIdleWorkSearchCooldown, AppliedIdleWorkSearchCooldown, true, false,
                ResetIdleWorkSearchCooldown,
                () =>
                {
                    DrawSettingsEnableLoggingCheckboxRow(listing,
                        "IdleWorkSearchCooldown.EnableLogging".Translate(),
                        () => IdleWorkSearchCooldownEnableLogging,
                        v => IdleWorkSearchCooldownEnableLogging = v,
                        "IdleWorkSearchCooldown.EnableLoggingTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawBodyContentNumericIntRow(
                        listing,
                        fullWidth,
                        "IdleWorkSearchCooldown.CooldownTicks".Translate(),
                        ref IdleWorkSearchCooldownTicks,
                        ref IdleWorkSearchCooldownTicks_Buffer,
                        0,
                        MaxIdleWorkSearchCooldownTicks,
                        DefaultIdleWorkSearchCooldownTicks);
                    listing.Gap(SettingsCheckboxRowGap);
                },
                availabilityId: FeatureAvailability.IdleWorkSearch,
                extraSearchKeys: new[]
                {
                    "IdleWorkSearchCooldown.EnableLogging",
                    "IdleWorkSearchCooldown.EnableLoggingTooltip",
                    "IdleWorkSearchCooldown.CooldownTicks",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.AllowedAreaLock",
                "KebabTweaks.Patch.AllowedAreaLock".Translate(),
                "KebabTweaks.Patch.AllowedAreaLock.Tooltip".Translate(),
                null,
                ref EnableAllowedAreaLock, AppliedAllowedAreaLock, false, false,
                ResetAllowedAreaLock,
                () =>
                {
                    DrawSettingsCheckboxRow(
                        listing,
                        "AllowedAreaLock.FleeAttack".Translate(),
                        ref EnableAllowedAreaLockFleeAttack,
                        true,
                        "AllowedAreaLock.FleeAttackTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(
                        listing,
                        "AllowedAreaLock.Achtung".Translate(),
                        ref EnableAllowedAreaLockAchtung,
                        true,
                        "AllowedAreaLock.AchtungTooltip".Translate(),
                        dependencyAvailable: !FeatureAvailability.IsBlocked(FeatureAvailability.AllowedAreaLockAchtung));
                    listing.Gap(SettingsCheckboxRowGap);
                },
                availabilityId: FeatureAvailability.AllowedAreaLock,
                extraSearchKeys: new[]
                {
                    "AllowedAreaLock.FleeAttack",
                    "AllowedAreaLock.FleeAttackTooltip",
                    "AllowedAreaLock.Achtung",
                    "AllowedAreaLock.AchtungTooltip",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ParanoidPerfectionist",
                "KebabTweaks.Patch.ParanoidPerfectionist".Translate(),
                "KebabTweaks.Patch.ParanoidPerfectionist.Tooltip".Translate(),
                null,
                ref EnableParanoidPerfectionist, AppliedParanoidPerfectionist, false, false,
                ResetParanoidPerfectionist,
                () =>
                {
                    DrawSettingsCheckboxRow(listing,
                        "ParanoidPerfectionist.CatchCritical".Translate(),
                        ref ParanoidCatchCritical,
                        true,
                        "ParanoidPerfectionist.CatchCriticalTooltip".Translate());
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(listing,
                        "ParanoidPerfectionist.CatchAny".Translate(),
                        ref ParanoidCatchAnyError,
                        false,
                        "ParanoidPerfectionist.CatchAnyTooltip".Translate());
                },
                availabilityId: FeatureAvailability.Paranoid,
                extraSearchKeys: new[]
                {
                    "ParanoidPerfectionist.CatchCritical",
                    "ParanoidPerfectionist.CatchCriticalTooltip",
                    "ParanoidPerfectionist.CatchAny",
                    "ParanoidPerfectionist.CatchAnyTooltip",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CombatExtended",
                "KebabTweaks.Patch.CombatExtended".Translate(),
                "KebabTweaks.Patch.CombatExtended.Tooltip".Translate(),
                null,
                ref EnableCombatExtendedCompat, AppliedCombatExtendedCompat, true, false,
                ResetCombatExtendedCompat,
                () =>
                {
                    DrawBodyContentNumericIntRow(
                        listing,
                        fullWidth,
                        "KebabTweaks.CombatExtended.LeaveGun".Translate(),
                        ref CombatExtendedLeaveGunTicks,
                        ref CombatExtendedLeaveGunTicks_Buffer,
                        MinCombatExtendedLeaveGunTicks,
                        MaxCombatExtendedLeaveGunTicks,
                        DefaultCombatExtendedLeaveGunTicks);
                    listing.Gap(SettingsCheckboxRowGap);
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(listing,
                        "KebabTweaks.CombatExtended.IgnoreHoldFire".Translate(),
                        ref CombatExtendedLeaveGunIgnoreHoldFire,
                        false,
                        "KebabTweaks.CombatExtended.IgnoreHoldFire.Tooltip".Translate());
                },
                availabilityId: FeatureAvailability.CombatExtendedLeaveGun,
                extraSearchKeys: new[]
                {
                    "KebabTweaks.CombatExtended.LeaveGun",
                    "KebabTweaks.CombatExtended.IgnoreHoldFire",
                    "KebabTweaks.CombatExtended.IgnoreHoldFire.Tooltip",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CaravanCommonSense",
                "KebabTweaks.Patch.CaravanCommonSense".Translate(),
                null,
                null,
                ref EnableCaravanCommonSense, AppliedCaravanCommonSense, true, false,
                ResetCaravanCommonSense,
                () =>
                {
                    DrawSettingsCheckboxRow(listing,
                        "KebabTweaks.CaravanCommonSense.Drop".Translate(),
                        ref EnableCaravanCommonSenseDrop,
                        true,
                        "KebabTweaks.CaravanCommonSense.Drop.Tooltip".Translate(),
                        !FeatureAvailability.IsBlocked(FeatureAvailability.CaravanCommonSenseDrop));
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(listing,
                        "KebabTweaks.CaravanCommonSense.Unload".Translate(),
                        ref EnableCaravanCommonSenseUnload,
                        true,
                        "KebabTweaks.CaravanCommonSense.Unload.Tooltip".Translate(),
                        !FeatureAvailability.IsBlocked(FeatureAvailability.CaravanCommonSenseUnload));
                },
                availabilityId: FeatureAvailability.CaravanCommonSense,
                extraSearchKeys: new[]
                {
                    "KebabTweaks.CaravanCommonSense.Drop",
                    "KebabTweaks.CaravanCommonSense.Drop.Tooltip",
                    "KebabTweaks.CaravanCommonSense.Unload",
                    "KebabTweaks.CaravanCommonSense.Unload.Tooltip",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.StartingCorpsesNoHaul",
                "KebabTweaks.Patch.StartingCorpsesNoHaul".Translate(),
                "KebabTweaks.Patch.StartingCorpsesNoHaul.Tooltip".Translate(),
                null,
                ref EnableStartingCorpsesNoHaul, AppliedStartingCorpsesNoHaul, true, false,
                ResetStartingCorpsesNoHaul,
                () =>
                {
                    DrawStartingCorpseMarkModeRow(listing);
                },
                researchLink: FeatureResearchLinkCatalog.StartingCorpsesNoHaul,
                availabilityId: FeatureAvailability.StartingCorpses,
                extraSearchKeys: new[]
                {
                    "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode",
                    "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode1.Tooltip",
                    "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode2.Tooltip",
                    "KebabTweaks.Patch.StartingCorpsesNoHaul.ModeX.Tooltip",
                });

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.WikiRim",
                "KebabTweaks.Patch.WikiRim".Translate(),
                null,
                null,
                ref EnableWikiRimCompat, AppliedWikiRimCompat, true, false, ResetWikiRimCompat,
                () =>
                {
                    DrawSettingsCheckboxRow(
                        listing,
                        "KebabTweaks.WikiRim.MultilingualSearch".Translate(),
                        ref EnableWikiRimMultilingualSearch,
                        true,
                        "KebabTweaks.WikiRim.MultilingualSearch.Tooltip".Translate());
                },
                availabilityId: FeatureAvailability.WikiRim,
                extraSearchKeys: new[]
                {
                    "KebabTweaks.WikiRim.MultilingualSearch",
                    "KebabTweaks.WikiRim.MultilingualSearch.Tooltip",
                });

            if (!FixSymptomProbe.IsGrowerCutTreesPatchLeftover())
            {
                DrawGrowerCutTreesPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ApparelPolicyLoad",
                "KebabTweaks.Patch.ApparelPolicyLoad".Translate(),
                "KebabTweaks.Patch.ApparelPolicyLoad.Tooltip".Translate(),
                null,
                ref EnableApparelPolicyLoadFix, AppliedApparelPolicyLoadFix, true, false, ResetApparelPolicyLoadFix,
                null,
                researchLink: FeatureResearchLinkCatalog.ApparelPolicyLoadFix,
                availabilityId: FeatureAvailability.ApparelPolicy);

            if (!FixSymptomProbe.IsBillRenamePrefillLeftover())
            {
                DrawBillRenamePrefillPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.NumbersLoadDefaultFallback",
                "KebabTweaks.Patch.NumbersLoadDefaultFallback".Translate(),
                "KebabTweaks.Patch.NumbersLoadDefaultFallback.Tooltip".Translate(),
                null,
                ref EnableNumbersLoadDefaultFallback, AppliedNumbersLoadDefaultFallback, true, false,
                ResetNumbersLoadDefaultFallback,
                null,
                researchLink: FeatureResearchLinkCatalog.NumbersLoadDefaultFallback,
                availabilityId: FeatureAvailability.Numbers);

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.AndroidEnlightenFix",
                "KebabTweaks.Patch.AndroidEnlightenFix".Translate(),
                "KebabTweaks.Patch.AndroidEnlightenFix.Tooltip".Translate(),
                null,
                ref EnableAndroidEnlightenFix, AppliedAndroidEnlightenFix,
                true, false, ResetAndroidEnlightenFix,
                null,
                researchLink: FeatureResearchLinkCatalog.AndroidEnlightenFix,
                availabilityId: FeatureAvailability.AndroidEnlighten);
            AndroidEnlightenFixFeatures.SyncGivers();
            if (!FixSymptomProbe.IsArchitectSearchResearchPatchLeftover())
            {
                DrawArchitectSearchResearchPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawMonumentMaterialOnMapPatchBlock(listing, fullWidth);
            if (!FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover())
            {
                DrawOverlayMaskFlammabilityPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.DevCompleteBill",
                "KebabTweaks.Patch.DevCompleteBill".Translate(),
                "KebabTweaks.Patch.DevCompleteBill.Tooltip".Translate(),
                null,
                ref EnableDevCompleteBill, AppliedDevCompleteBill, true, false, ResetDevCompleteBill,
                null,
                availabilityId: FeatureAvailability.DevCompleteBill);

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.PetsSleepWithColonists",
                "KebabTweaks.Patch.PetsSleepWithColonists".Translate(),
                "KebabTweaks.Patch.PetsSleepWithColonists.Tooltip".Translate(),
                null,
                ref EnablePetsSleepWithColonists, AppliedPetsSleepWithColonists, true, false,
                ResetPetsSleepWithColonists,
                null,
                availabilityId: FeatureAvailability.PetsSleepWithColonists);

            if (HasAnyObsoletePatchLeftover())
            {
                DrawObsoletePatchesSection(listing, fullWidth);
            }

            if (FeatureListSearchActive() && featureSearchDrawn == 0)
            {
                DrawNotificationsSearchNoMatchesRow(listing);
            }
        }

        static bool HasAnyObsoletePatchLeftover()
        {
            return FixSymptomProbe.IsArchitectSearchResearchPatchLeftover()
                || FixSymptomProbe.IsGrowerCutTreesPatchLeftover()
                || FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover()
                || FixSymptomProbe.IsBillRenamePrefillLeftover();
        }

        void DrawBillRenamePrefillPatchBlock(Listing_Standard listing, float fullWidth, bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.BillRenamePrefill",
                "KebabTweaks.Patch.BillRenamePrefill".Translate(),
                "KebabTweaks.Patch.BillRenamePrefill.Tooltip".Translate(),
                null,
                ref EnableBillRenamePrefill, AppliedBillRenamePrefill,
                !leftover, false, ResetBillRenamePrefill,
                null,
                interactive: leftover ? EnableObsoletePatches : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.BillRename);
        }

        void DrawGrowerCutTreesPatchBlock(Listing_Standard listing, float fullWidth, bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.GrowerCutTrees",
                "KebabTweaks.Patch.GrowerCutTrees".Translate(),
                "KebabTweaks.Patch.GrowerCutTrees.Tooltip".Translate(),
                SupersededStandaloneMods.GrowerCutTrees,
                ref EnableGrowerCutTrees, AppliedGrowerCutTrees,
                !leftover, false, ResetGrowerCutTrees,
                null,
                leadingSpacer: true,
                interactive: leftover ? EnableObsoletePatches : true,
                relevancePercent: leftover ? 0 : (int?)null,
                availabilityId: FeatureAvailability.Grower);
        }

        void DrawArchitectSearchResearchPatchBlock(Listing_Standard listing, float fullWidth, bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ArchitectSearchResearch",
                "KebabTweaks.Patch.ArchitectSearchResearch".Translate(),
                "KebabTweaks.Patch.ArchitectSearchResearch.Tooltip".Translate(),
                null,
                ref EnableArchitectSearchResearchPatch, AppliedArchitectSearchResearchPatch,
                !leftover, false, ResetArchitectSearchResearchPatch,
                null,
                leadingSpacer: true,
                interactive: leftover ? EnableObsoletePatches : true,
                relevancePercent: leftover ? 0 : (int?)null,
                availabilityId: FeatureAvailability.ArchitectSearch);
        }

        void DrawMonumentMaterialOnMapPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.MonumentMaterialOnMap",
                "KebabTweaks.Patch.MonumentMaterialOnMap".Translate(),
                "KebabTweaks.Patch.MonumentMaterialOnMap.Tooltip".Translate(),
                null,
                ref EnableMonumentMaterialOnMapPatch, AppliedMonumentMaterialOnMapPatch,
                true, false, ResetMonumentMaterialOnMapPatch,
                null,
                availabilityId: FeatureAvailability.MonumentMaterials);
        }

        void DrawOverlayMaskFlammabilityPatchBlock(Listing_Standard listing, float fullWidth, bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.OverlayMaskFlammability",
                "KebabTweaks.Patch.OverlayMaskFlammability".Translate(),
                "KebabTweaks.Patch.OverlayMaskFlammability.Tooltip".Translate(),
                null,
                ref EnableOverlayMaskFlammability, AppliedOverlayMaskFlammability,
                !leftover, false, ResetOverlayMaskFlammability,
                null,
                interactive: leftover ? EnableObsoletePatches : true,
                relevancePercent: leftover ? 0 : (int?)null,
                availabilityId: FeatureAvailability.OverlayMaskFlammability);
        }

        void DrawWorkTabSearchPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.WorkTabSearch",
                "KebabTweaks.Patch.WorkTabSearch".Translate(),
                "KebabTweaks.Patch.WorkTabSearch.Tooltip".Translate(),
                null,
                ref EnableWorkTabSearch, AppliedWorkTabSearch,
                true, false, ResetWorkTabSearch,
                () =>
                {
                    DrawSettingsCheckboxRow(
                        listing,
                        "KebabTweaks.WorkTabSearch.ClearHotkey".Translate(),
                        ref EnableWorkTabSearchClearHotkey,
                        true,
                        "KebabTweaks.WorkTabSearch.ClearHotkey.Tooltip".Translate(),
                        dependencyAvailable: WorkTabSearchFeatures.ClearHotkeyInstalled);
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(
                        listing,
                        "KebabTweaks.WorkTabSearch.ScrollHotkey".Translate(),
                        ref EnableWorkTabSearchScrollHotkey,
                        true,
                        "KebabTweaks.WorkTabSearch.ScrollHotkey.Tooltip".Translate(),
                        dependencyAvailable: WorkTabSearchFeatures.ScrollHotkeyInstalled);
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(
                        listing,
                        "KebabTweaks.WorkTabSearch.HideColumn".Translate(),
                        ref EnableWorkTabSearchHideColumn,
                        true,
                        "KebabTweaks.WorkTabSearch.HideColumn.Tooltip".Translate(),
                        dependencyAvailable: WorkTabSearchFeatures.HideColumnInstalled);
                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawSettingsCheckboxRow(
                        listing,
                        "KebabTweaks.WorkTabSearch.AlignTop".Translate(),
                        ref EnableWorkTabSearchAlignTop,
                        true,
                        dependencyAvailable: WorkTabSearchFeatures.AlignTopInstalled);
                    DrawSettingsRowSeparator(listing, fullWidth);
                    bool tightColumnsBefore = EnableWorkTabSearchTightColumns;
                    DrawSettingsCheckboxRow(
                        listing,
                        "KebabTweaks.WorkTabSearch.TightColumns".Translate(),
                        ref EnableWorkTabSearchTightColumns,
                        true,
                        dependencyAvailable: WorkTabSearchFeatures.TightColumnsInstalled);
                    if (tightColumnsBefore != EnableWorkTabSearchTightColumns)
                    {
                        WorkTabSearchFeatures.MarkWorkTableDirty();
                    }

                    DrawSettingsRowSeparator(listing, fullWidth);
                    bool colonyLoaded = WorkTabSearchFeatures.IsColonyLoaded();
                    int extraPages = colonyLoaded ? WorkTabExtraPages : 0;
                    string extraPagesBuffer = colonyLoaded ? WorkTabExtraPages_Buffer : "0";
                    DrawBodyContentNumericIntRow(
                        listing,
                        fullWidth,
                        "KebabTweaks.WorkTabSearch.ExtraPages".Translate(),
                        ref extraPages,
                        ref extraPagesBuffer,
                        MinWorkTabExtraPages,
                        MaxWorkTabExtraPages,
                        DefaultWorkTabExtraPages,
                        "KebabTweaks.WorkTabSearch.ExtraPages.Tooltip".Translate(),
                        WorkTabSearchFeatures.ExtraPagesInstalled,
                        !colonyLoaded);
                    if (colonyLoaded)
                    {
                        WorkTabExtraPages = extraPages;
                        WorkTabExtraPages_Buffer = extraPagesBuffer;
                        WorkTabSearchFeatures.CommitExtraPages();
                    }

                    DrawSettingsRowSeparator(listing, fullWidth);
                    DrawBodyContentNumericIntRow(
                        listing,
                        fullWidth,
                        "KebabTweaks.WorkTabSearch.ExtraPagesAtStart".Translate(),
                        ref WorkTabExtraPagesAtStart,
                        ref WorkTabExtraPagesAtStart_Buffer,
                        MinWorkTabExtraPages,
                        MaxWorkTabExtraPages,
                        DefaultWorkTabExtraPagesAtStart,
                        "KebabTweaks.WorkTabSearch.ExtraPagesAtStart.Tooltip".Translate(),
                        WorkTabSearchFeatures.ExtraPagesInstalled);
                },
                availabilityId: FeatureAvailability.WorkTabSearch,
                extraSearchKeys: new[]
                {
                    "KebabTweaks.WorkTabSearch.ClearHotkey",
                    "KebabTweaks.WorkTabSearch.ClearHotkey.Tooltip",
                    "KebabTweaks.WorkTabSearch.ScrollHotkey",
                    "KebabTweaks.WorkTabSearch.ScrollHotkey.Tooltip",
                    "KebabTweaks.WorkTabSearch.HideColumn",
                    "KebabTweaks.WorkTabSearch.HideColumn.Tooltip",
                    "KebabTweaks.WorkTabSearch.AlignTop",
                    "KebabTweaks.WorkTabSearch.TightColumns",
                    "KebabTweaks.WorkTabSearch.ExtraPages",
                    "KebabTweaks.WorkTabSearch.ExtraPages.Tooltip",
                    "KebabTweaks.WorkTabSearch.ExtraPagesAtStart",
                    "KebabTweaks.WorkTabSearch.ExtraPagesAtStart.Tooltip",
                });
        }

        void DrawKebabStyleModSettingsPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.KebabStyleModSettings",
                "KebabTweaks.Patch.KebabStyleModSettings".Translate(),
                "KebabTweaks.Patch.KebabStyleModSettings.Tooltip".Translate(),
                null,
                ref EnableKebabStyleModSettings, AppliedKebabStyleModSettings,
                true, false, ResetKebabStyleModSettings,
                () =>
                {
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.WorkTab",
                        ref EnableKebabStyleWorkTab,
                        KebabStyleModSettingsFeatures.WorkTabAvailable(),
                        "KebabTweaks.KebabStyle.Locks",
                        ref EnableKebabStyleLocks,
                        KebabStyleModSettingsFeatures.LocksAvailable(),
                        "KebabTweaks.KebabStyle.Numbers",
                        ref EnableKebabStyleNumbers,
                        KebabStyleModSettingsFeatures.NumbersAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.WhatsMissing",
                        ref EnableKebabStyleWhatsMissing,
                        KebabStyleModSettingsFeatures.WhatsMissingAvailable(),
                        "KebabTweaks.KebabStyle.UsefulMarks",
                        ref EnableKebabStyleUsefulMarks,
                        KebabStyleModSettingsFeatures.UsefulMarksAvailable(),
                        "KebabTweaks.KebabStyle.AdaptiveStorage",
                        ref EnableKebabStyleAdaptiveStorage,
                        KebabStyleModSettingsFeatures.AdaptiveStorageAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.AlienRace",
                        ref EnableKebabStyleAlienRace,
                        KebabStyleModSettingsFeatures.AlienRaceAvailable(),
                        "KebabTweaks.KebabStyle.AllowTool",
                        ref EnableKebabStyleAllowTool,
                        KebabStyleModSettingsFeatures.AllowToolAvailable(),
                        "KebabTweaks.KebabStyle.Androids",
                        ref EnableKebabStyleAndroids,
                        KebabStyleModSettingsFeatures.AndroidsAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.AnimalTab",
                        ref EnableKebabStyleAnimalTab,
                        KebabStyleModSettingsFeatures.AnimalTabAvailable(),
                        "KebabTweaks.KebabStyle.AnimalControls",
                        ref EnableKebabStyleAnimalControls,
                        KebabStyleModSettingsFeatures.AnimalControlsAvailable(),
                        "KebabTweaks.KebabStyle.AnimalsAreFun",
                        ref EnableKebabStyleAnimalsAreFun,
                        KebabStyleModSettingsFeatures.AnimalsAreFunAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.AnimalsLogic",
                        ref EnableKebabStyleAnimalsLogic,
                        KebabStyleModSettingsFeatures.AnimalsLogicAvailable(),
                        "KebabTweaks.KebabStyle.EnergyTab",
                        ref EnableKebabStyleEnergyTab,
                        KebabStyleModSettingsFeatures.EnergyTabAvailable(),
                        "KebabTweaks.KebabStyle.ModDiff",
                        ref EnableKebabStyleModDiff,
                        KebabStyleModSettingsFeatures.ModDiffAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.Mending",
                        ref EnableKebabStyleMending,
                        KebabStyleModSettingsFeatures.MendingAvailable(),
                        "KebabTweaks.KebabStyle.PrepareLanding",
                        ref EnableKebabStylePrepareLanding,
                        KebabStyleModSettingsFeatures.PrepareLandingAvailable(),
                        "KebabTweaks.KebabStyle.CommunicableDiseases",
                        ref EnableKebabStyleCommunicableDiseases,
                        KebabStyleModSettingsFeatures.CommunicableDiseasesAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.NicePlants",
                        ref EnableKebabStyleNicePlants,
                        KebabStyleModSettingsFeatures.NicePlantsAvailable(),
                        "KebabTweaks.KebabStyle.NonUnoPinata",
                        ref EnableKebabStyleNonUnoPinata,
                        KebabStyleModSettingsFeatures.NonUnoPinataAvailable(),
                        "KebabTweaks.KebabStyle.ResearchTree",
                        ref EnableKebabStyleResearchTree,
                        KebabStyleModSettingsFeatures.ResearchTreeAvailable());
                    DrawKebabStyleItemTriple(
                        listing, fullWidth,
                        "KebabTweaks.KebabStyle.RWLayout",
                        ref EnableKebabStyleRWLayout,
                        KebabStyleModSettingsFeatures.RWLayoutAvailable(),
                        "KebabTweaks.KebabStyle.SnapOut",
                        ref EnableKebabStyleSnapOut,
                        KebabStyleModSettingsFeatures.SnapOutAvailable(),
                        "KebabTweaks.KebabStyle.ZiTools",
                        ref EnableKebabStyleZiTools,
                        KebabStyleModSettingsFeatures.ZiToolsAvailable(),
                        separatorAfter: false);
                },
                extraSearchKeys: new[]
                {
                    "KebabTweaks.KebabStyle.WorkTab",
                    "KebabTweaks.KebabStyle.WorkTab.Tooltip",
                    "KebabTweaks.KebabStyle.Locks",
                    "KebabTweaks.KebabStyle.Locks.Tooltip",
                    "KebabTweaks.KebabStyle.Numbers",
                    "KebabTweaks.KebabStyle.Numbers.Tooltip",
                    "KebabTweaks.KebabStyle.WhatsMissing",
                    "KebabTweaks.KebabStyle.WhatsMissing.Tooltip",
                    "KebabTweaks.KebabStyle.UsefulMarks",
                    "KebabTweaks.KebabStyle.UsefulMarks.Tooltip",
                    "KebabTweaks.KebabStyle.AdaptiveStorage",
                    "KebabTweaks.KebabStyle.AdaptiveStorage.Tooltip",
                    "KebabTweaks.KebabStyle.AlienRace",
                    "KebabTweaks.KebabStyle.AlienRace.Tooltip",
                    "KebabTweaks.KebabStyle.AllowTool",
                    "KebabTweaks.KebabStyle.AllowTool.Tooltip",
                    "KebabTweaks.KebabStyle.Androids",
                    "KebabTweaks.KebabStyle.Androids.Tooltip",
                    "KebabTweaks.KebabStyle.AnimalTab",
                    "KebabTweaks.KebabStyle.AnimalTab.Tooltip",
                    "KebabTweaks.KebabStyle.AnimalControls",
                    "KebabTweaks.KebabStyle.AnimalControls.Tooltip",
                    "KebabTweaks.KebabStyle.AnimalsAreFun",
                    "KebabTweaks.KebabStyle.AnimalsAreFun.Tooltip",
                    "KebabTweaks.KebabStyle.AnimalsLogic",
                    "KebabTweaks.KebabStyle.AnimalsLogic.Tooltip",
                    "KebabTweaks.KebabStyle.EnergyTab",
                    "KebabTweaks.KebabStyle.EnergyTab.Tooltip",
                    "KebabTweaks.KebabStyle.ModDiff",
                    "KebabTweaks.KebabStyle.ModDiff.Tooltip",
                    "KebabTweaks.KebabStyle.Mending",
                    "KebabTweaks.KebabStyle.Mending.Tooltip",
                    "KebabTweaks.KebabStyle.PrepareLanding",
                    "KebabTweaks.KebabStyle.PrepareLanding.Tooltip",
                    "KebabTweaks.KebabStyle.CommunicableDiseases",
                    "KebabTweaks.KebabStyle.CommunicableDiseases.Tooltip",
                    "KebabTweaks.KebabStyle.NicePlants",
                    "KebabTweaks.KebabStyle.NicePlants.Tooltip",
                    "KebabTweaks.KebabStyle.NonUnoPinata",
                    "KebabTweaks.KebabStyle.NonUnoPinata.Tooltip",
                    "KebabTweaks.KebabStyle.ResearchTree",
                    "KebabTweaks.KebabStyle.ResearchTree.Tooltip",
                    "KebabTweaks.KebabStyle.RWLayout",
                    "KebabTweaks.KebabStyle.RWLayout.Tooltip",
                    "KebabTweaks.KebabStyle.SnapOut",
                    "KebabTweaks.KebabStyle.SnapOut.Tooltip",
                    "KebabTweaks.KebabStyle.ZiTools",
                    "KebabTweaks.KebabStyle.ZiTools.Tooltip",
                },
                availabilityId: FeatureAvailability.KebabStyleModSettings);
        }

        /// <summary>
        /// Draws three kebab-style checkboxes on one row. Each item is one third of a normal row,
        /// with the same checkbox inset from the gray separator on its right.
        ///
        /// Рисует три чекбокса kebab-style в одной строке. Каждый пункт - треть обычной строки,
        /// с тем же отступом чекбокса от серого разделителя справа.
        /// </summary>
        void DrawKebabStyleItemTriple(
            Listing_Standard listing,
            float fullWidth,
            string leftKey,
            ref bool leftValue,
            bool leftAvailable,
            string middleKey,
            ref bool middleValue,
            bool middleAvailable,
            string rightKey,
            ref bool rightValue,
            bool rightAvailable,
            bool separatorAfter = true)
        {
            DrawKebabStyleItemCells(
                listing,
                fullWidth,
                leftKey,
                ref leftValue,
                leftAvailable,
                middleKey,
                ref middleValue,
                middleAvailable,
                rightKey,
                ref rightValue,
                rightAvailable,
                hasRight: true,
                separatorAfter);
        }

        /// <summary>
        /// Places the shortened kebab-style items left to right. A gray vertical line separates
        /// them, and each checkbox keeps the same inset a full-width checkbox has from the right
        /// end of its gray line. Each item veils on its own rect.
        ///
        /// Ставит сокращённые пункты kebab-style слева направо. Серая вертикальная линия
        /// разделяет их, и каждый чекбокс сохраняет тот же отступ, что у чекбокса на всю ширину
        /// от правого конца его серой линии. Каждый пункт затемняется своим прямоугольником.
        /// </summary>
        void DrawKebabStyleItemCells(
            Listing_Standard listing,
            float fullWidth,
            string leftKey,
            ref bool leftValue,
            bool leftAvailable,
            string middleKey,
            ref bool middleValue,
            bool middleAvailable,
            string rightKey,
            ref bool rightValue,
            bool rightAvailable,
            bool hasRight,
            bool separatorAfter)
        {
            string leftLabel = leftKey.Translate();
            string middleLabel = middleKey.Translate();
            string rightLabel = hasRight ? rightKey.Translate() : string.Empty;
            float third = fullWidth / 3f;
            float cellWidth = Mathf.Max(10f, third - bodyContentInset * 2f);
            float rowHeight = Mathf.Max(
                CalcKebabStyleItemHeight(leftLabel, cellWidth),
                CalcKebabStyleItemHeight(middleLabel, cellWidth));
            if (hasRight)
            {
                rowHeight = Mathf.Max(rowHeight, CalcKebabStyleItemHeight(rightLabel, cellWidth));
            }

            Rect row = listing.GetRect(rowHeight);
            float lineHeight = rowHeight + SettingsCheckboxRowGap;
            DrawKebabStyleItemCell(
                KebabStyleItemRect(0f, third, row.y, rowHeight),
                leftLabel,
                (leftKey + ".Tooltip").Translate(),
                ref leftValue,
                leftAvailable);
            DrawKebabStyleColumnSeparator(third, row.y, lineHeight);
            DrawKebabStyleItemCell(
                KebabStyleItemRect(third, third * 2f, row.y, rowHeight),
                middleLabel,
                (middleKey + ".Tooltip").Translate(),
                ref middleValue,
                middleAvailable);
            DrawKebabStyleColumnSeparator(third * 2f, row.y, lineHeight);
            if (hasRight)
            {
                DrawKebabStyleItemCell(
                    KebabStyleItemRect(third * 2f, fullWidth, row.y, rowHeight),
                    rightLabel,
                    (rightKey + ".Tooltip").Translate(),
                    ref rightValue,
                    rightAvailable);
            }

            listing.Gap(SettingsCheckboxRowGap);
            if (separatorAfter)
            {
                DrawSettingsRowSeparator(listing, fullWidth);
            }
        }

        /// <summary>
        /// One shortened item: the same left and right inset a normal settings row uses inside its third.
        ///
        /// Один сокращённый пункт: тот же левый и правый отступ, что у обычной строки настроек, внутри своей трети.
        /// </summary>
        private static Rect KebabStyleItemRect(float segmentLeft, float segmentRight, float y, float height)
        {
            float inset = bodyContentInset;
            return new Rect(segmentLeft + inset, y, Mathf.Max(10f, segmentRight - segmentLeft - inset * 2f), height);
        }

        /// <summary>
        /// Gray vertical line whose right edge is the right edge of one shortened item.
        ///
        /// Серая вертикальная линия, правый край которой совпадает с правым краем одного сокращённого пункта.
        /// </summary>
        private static void DrawKebabStyleColumnSeparator(float rightEdge, float y, float height)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            Color previousColor = GUI.color;
            GUI.color = SettingsRowSeparatorColor;
            GUI.DrawTexture(new Rect(rightEdge - 1f, y, 1f, height), BaseContent.WhiteTex);
            GUI.color = previousColor;
        }

        private static float CalcKebabStyleItemHeight(string label, float cellWidth)
        {
            float labelWidth = Mathf.Max(10f, cellWidth - CheckboxControlSize - 6f);
            return Mathf.Max(SettingsCheckboxRowHeight, Text.CalcHeight(label, labelWidth));
        }

        /// <summary>
        /// Draws one shortened kebab-style checkbox. The checkbox is placed on the right edge of this item.
        ///
        /// Рисует один сокращённый чекбокс kebab-style. Чекбокс стоит у правого края этого пункта.
        /// </summary>
        private static void DrawKebabStyleItemCell(
            Rect row,
            string label,
            string tooltip,
            ref bool value,
            bool available)
        {
            bool interactive = bodyContentInteractive && available;
            BlockDisabledSettingsRowInput(row, !interactive);
            string tip = tooltip ?? string.Empty;
            if (!available && bodyContentInteractive)
            {
                string missingNote = "KebabTweaks.MissingDependenciesTooltip".Translate();
                tip = tip.NullOrEmpty() ? missingNote : missingNote + "\n\n" + tip;
            }

            if (!tip.NullOrEmpty())
            {
                if (interactive && Mouse.IsOver(row))
                {
                    Widgets.DrawHighlight(row);
                }

                TooltipHandler.TipRegion(row, tip);
            }

            bool shown = value;
            Widgets.CheckboxLabeled(row, label, ref shown, disabled: !interactive);
            if (interactive)
            {
                value = shown;
            }

            if (value != true)
            {
                DrawKebabStyleItemUnderline(row, label);
            }

            DrawDisabledSettingsRowVeil(row, !interactive);
        }

        /// <summary>
        /// Underlines a shortened kebab-style label without running the line under the checkbox.
        ///
        /// Подчёркивает сокращённый лейбл kebab-style, не заводя линию под чекбокс.
        /// </summary>
        private static void DrawKebabStyleItemUnderline(Rect row, string text)
        {
            if (Event.current.type != EventType.Repaint || text.NullOrEmpty())
            {
                return;
            }

            Vector2 size = CalcUnwrappedLabelSize(text);
            float maxWidth = Mathf.Max(0f, row.width - CheckboxControlSize - 6f);
            float y = row.yMax - NonDefaultUnderlineThickness - 3f;
            Color previous = GUI.color;
            GUI.color = NonDefaultUnderlineColor;
            GUI.DrawTexture(
                new Rect(row.x, y, Mathf.Min(size.x, maxWidth), NonDefaultUnderlineThickness),
                BaseContent.WhiteTex);
            GUI.color = previous;
        }

        void DrawObsoletePatchesSection(Listing_Standard listing, float fullWidth)
        {
            void DrawRows()
            {
                if (FixSymptomProbe.IsArchitectSearchResearchPatchLeftover())
                {
                    DrawArchitectSearchResearchPatchBlock(listing, fullWidth, leftover: true);
                }

                if (FixSymptomProbe.IsGrowerCutTreesPatchLeftover())
                {
                    DrawGrowerCutTreesPatchBlock(listing, fullWidth, leftover: true);
                }

                if (FixSymptomProbe.IsBillRenamePrefillLeftover())
                {
                    DrawBillRenamePrefillPatchBlock(listing, fullWidth, leftover: true);
                }

                if (FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover())
                {
                    DrawOverlayMaskFlammabilityPatchBlock(listing, fullWidth, leftover: true);
                }
            }

            if (!DrawObsoleteSectionIfSearched(DrawRows))
            {
                return;
            }

            DrawSettingsCheckboxHeightSpacer(listing);
            DrawObsoletePatchesEnableHeaderRow(listing);
            DrawSectionRainbowLine(listing, fullWidth);
            drawingObsoleteSection = true;
            DrawRows();
            drawingObsoleteSection = false;
        }

        void DrawObsoletePatchesEnableHeaderRow(Listing_Standard listing)
        {
            Rect row = DrawPatchEnableHeaderRow(
                listing,
                "KebabTweaks.ObsoleteFixes".Translate(),
                null,
                null,
                ref EnableObsoletePatches,
                EnableObsoletePatches,
                false,
                false,
                ResetObsoletePatches,
                confirmEnable: true,
                confirmEnableAction: () => EnableObsoletePatches = true);
            DrawObsoleteDoNotResetOnHeader(row, ref DoNotResetObsoletePatchesOnReload);
        }

        private void DrawFixesTabContents(Listing_Standard listing, float fullWidth)
        {
            FixSymptomProbe.Ensure();
            featureSearchDrawn = 0;
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.AllowToolHaulUrgentlyNreFix",
                "KebabTweaks.Patch.AllowToolHaulUrgentlyNreFix".Translate(),
                "KebabTweaks.Patch.AllowToolHaulUrgentlyNreFix.Tooltip".Translate(),
                null,
                ref EnableAllowToolHaulUrgentlyNreFix, AppliedAllowToolHaulUrgentlyNreFix,
                true, false, ResetAllowToolHaulUrgentlyNreFix,
                null,
                FixErrorTraceCatalog.AllowToolHaulUrgentlyNreFix,
                FixErrorTraceCatalog.AllowToolHaulUrgentlyNreFixTipId,
                leadingSpacer: false,
                availabilityId: FeatureAvailability.AllowTool);
            if (!FixSymptomProbe.IsArmorRacksAssignFixLeftover())
            {
                DrawArmorRacksAssignFixPatchBlock(listing, fullWidth, leftover: false);
            }
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CeExtendedLoadoutMedicineLabelFix",
                "KebabTweaks.Patch.CeExtendedLoadoutMedicineLabelFix".Translate(),
                "KebabTweaks.Patch.CeExtendedLoadoutMedicineLabelFix.Tooltip".Translate(),
                null,
                ref EnableCeExtendedLoadoutMedicineLabelFix, AppliedCeExtendedLoadoutMedicineLabelFix,
                true, true, ResetCeExtendedLoadoutMedicineLabelFix,
                null,
                FixErrorTraceCatalog.CeExtendedLoadoutMedicineLabelFix,
                FixErrorTraceCatalog.CeExtendedLoadoutMedicineLabelFixTipId,
                researchLink: FeatureResearchLinkCatalog.CeExtendedLoadoutMedicineLabelFix,
                availabilityId: FeatureAvailability.CeExtendedLoadout);
            DrawPrisonerCaravanWeaponFixPatchBlock(listing, fullWidth);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CeProjectileNullSoundFix",
                "KebabTweaks.Patch.CeProjectileNullSoundFix".Translate(),
                "KebabTweaks.Patch.CeProjectileNullSoundFix.Tooltip".Translate(),
                null,
                ref EnableCeProjectileNullSoundFix, AppliedCeProjectileNullSoundFix, true, false,
                ResetCeProjectileNullSoundFix,
                null,
                FixErrorTraceCatalog.CeProjectileNullSoundFix,
                FixErrorTraceCatalog.CeProjectileNullSoundFixTipId,
                availabilityId: FeatureAvailability.CeProjectile);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CeRunForCoverDestFix",
                "KebabTweaks.Patch.CeRunForCoverDestFix".Translate(),
                "KebabTweaks.Patch.CeRunForCoverDestFix.Tooltip".Translate(),
                SupersededStandaloneMods.CeRunForCoverDestFix,
                ref EnableCeRunForCoverDestFix, AppliedCeRunForCoverDestFix, true, false, ResetCeRunForCoverDestFix,
                null,
                FixErrorTraceCatalog.CeRunForCoverDestFix, FixErrorTraceCatalog.CeRunForCoverDestFixTipId,
                leadingSpacer: false,
                availabilityId: FeatureAvailability.CeRunForCover);
            if (!FixSymptomProbe.IsTurretUndraftLastShotFixLeftover())
            {
                DrawTurretUndraftLastShotFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsDiseaseComplicationFixLeftover())
            {
                DrawDiseaseComplicationFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsDubsAnalyzerBeginUpdateFixLeftover())
            {
                DrawDubsAnalyzerBeginUpdateFixPatchBlock(listing, fullWidth, leftover: false);
            }
            if (!FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover())
            {
                DrawFactionBombardmentOneSideFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.HospitalityGuestApparelOptimizeFix",
                "KebabTweaks.Patch.HospitalityGuestApparelOptimizeFix".Translate(),
                "KebabTweaks.Patch.HospitalityGuestApparelOptimizeFix.Tooltip".Translate(),
                null,
                ref EnableHospitalityGuestApparelOptimizeFix, AppliedHospitalityGuestApparelOptimizeFix,
                true, false, ResetHospitalityGuestApparelOptimizeFix,
                null,
                FixErrorTraceCatalog.HospitalityGuestApparelOptimizeFix,
                FixErrorTraceCatalog.HospitalityGuestApparelOptimizeFixTipId,
                availabilityId: FeatureAvailability.Hospitality);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CatFloorSleep",
                "KebabTweaks.Patch.CatFloorSleep".Translate(),
                "KebabTweaks.Patch.CatFloorSleep.Tooltip".Translate(),
                SupersededStandaloneMods.CatFloorSleep,
                ref EnableCatFloorSleep, AppliedCatFloorSleep, true, false, ResetCatFloorSleep,
                null,
                FixErrorTraceCatalog.CatFloorSleep, FixErrorTraceCatalog.CatFloorSleepTipId,
                availabilityId: FeatureAvailability.CatFloorSleep);
            DrawCellDoorFixPatchBlock(listing, fullWidth);
            if (!FixSymptomProbe.IsRawFungusBillFixLeftover())
            {
                DrawRawFungusBillFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsTraitGainFixLeftover())
            {
                DrawTraitGainFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsHugsLibLogPathFixLeftover())
            {
                DrawHugsLibLogPathFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawLocksPetDoorFixPatchBlock(listing, fullWidth);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.MapPreviewRngBaselineFix",
                "KebabTweaks.Patch.MapPreviewRngBaselineFix".Translate(),
                "KebabTweaks.Patch.MapPreviewRngBaselineFix.Tooltip".Translate(),
                SupersededStandaloneMods.MapPreviewRngBaselineFix,
                ref EnableMapPreviewRngBaselineFix, AppliedMapPreviewRngBaselineFix,
                true, true, ResetMapPreviewRngBaselineFix,
                null,
                FixErrorTraceCatalog.MapPreviewRngBaselineFix,
                FixErrorTraceCatalog.MapPreviewRngBaselineFixTipId,
                availabilityId: FeatureAvailability.MapPreview);
            if (!FixSymptomProbe.IsFishTableTypeListFixLeftover())
            {
                DrawFishTableTypeListFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsPtgMedicalCareLeftover())
            {
                DrawPtgMedicalCarePatchBlock(listing, fullWidth, leftover: false);
            }
            if (!FixSymptomProbe.IsLoggingWoodLeaveFixLeftover())
            {
                DrawLoggingWoodLeaveFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsRatkinMercenaryAgeFixLeftover())
            {
                DrawRatkinMercenaryAgeFixPatchBlock(listing, fullWidth, leftover: false);
            }
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.RimatomicsGuidancePanelFix",
                "KebabTweaks.Patch.RimatomicsGuidancePanelFix".Translate(),
                "KebabTweaks.Patch.RimatomicsGuidancePanelFix.Tooltip".Translate(),
                SupersededStandaloneMods.RimatomicsGuidancePanelFix,
                ref EnableRimatomicsGuidancePanelFix, AppliedRimatomicsGuidancePanelFix,
                true, true, ResetRimatomicsGuidancePanelFix,
                null,
                FixErrorTraceCatalog.RimatomicsGuidancePanelFix,
                FixErrorTraceCatalog.RimatomicsGuidancePanelFixTipId,
                availabilityId: FeatureAvailability.Rimatomics);
            if (!FixSymptomProbe.IsMainMenuBgFitFixLeftover())
            {
                DrawMainMenuBgFitFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsAnomalyEspFleeFixLeftover())
            {
                DrawAnomalyEspFleeFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsRoofDamageAndFireFixLeftover())
            {
                DrawRoofDamageAndFireFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover())
            {
                DrawSkyfallerOpenLandingRoofFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsThickRoofRepairFixLeftover())
            {
                DrawThickRoofRepairFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover())
            {
                DrawToggleableReadoutsGuiFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.UnifiedXmlPathFix",
                "KebabTweaks.Patch.UnifiedXmlPathFix".Translate(),
                "KebabTweaks.Patch.UnifiedXmlPathFix.Tooltip".Translate(),
                SupersededStandaloneMods.UnifiedXmlPathFix,
                ref EnableUnifiedXmlPathFix, AppliedUnifiedXmlPathFix,
                true, true, ResetUnifiedXmlPathFix,
                null,
                FixErrorTraceCatalog.UnifiedXmlPathFix,
                FixErrorTraceCatalog.UnifiedXmlPathFixTipId,
                availabilityId: FeatureAvailability.UnifiedXml);
            if (!FixSymptomProbe.IsWikiRimRecipeCountFixLeftover())
            {
                DrawWikiRimRecipeCountFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsArchitectInfoBoxFpsFixLeftover())
            {
                DrawArchitectInfoBoxFpsFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover())
            {
                DrawBreachAxeWorkAmountFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsBurnWeaponBillFixLeftover())
            {
                DrawBurnWeaponBillFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsCatCrazyTimeLeftover())
            {
                DrawCatCrazyTimePatchBlock(listing, fullWidth, leftover: false, leadingSpacer: false);
            }

            if (!FixSymptomProbe.IsCraftStuffFixLeftover())
            {
                DrawCraftStuffFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsCraftableArmorsResearchFixLeftover())
            {
                DrawCraftableArmorsResearchFixPatchBlock(listing, fullWidth, leftover: false);
            }
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.DebugLogSplitterDragFix",
                "KebabTweaks.Patch.DebugLogSplitterDragFix".Translate(),
                "KebabTweaks.Patch.DebugLogSplitterDragFix.Tooltip".Translate(),
                null,
                ref EnableDebugLogSplitterDragFix, AppliedDebugLogSplitterDragFix,
                true, false, ResetDebugLogSplitterDragFix,
                null,
                FixErrorTraceCatalog.DebugLogSplitterDragFix,
                FixErrorTraceCatalog.DebugLogSplitterDragFixTipId,
                availabilityId: FeatureAvailability.DebugLog);
            DrawDevToolbarIconFixPatchBlock(listing, fullWidth);
            if (!FixSymptomProbe.IsUfFillFixLeftover())
            {
                DrawUfFillExtraIngredientsFixPatchBlock(listing, fullWidth, leftover: false, leadingSpacer: false);
            }

            DrawFishingBaitPickupFixPatchBlock(listing, fullWidth);
            DrawFormingCaravanDoorFixPatchBlock(listing, fullWidth);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.GetActiveRitualsFix",
                "KebabTweaks.Patch.GetActiveRitualsFix".Translate(),
                "KebabTweaks.Patch.GetActiveRitualsFix.Tooltip".Translate(),
                SupersededStandaloneMods.GetActiveRitualsFix,
                ref EnableGetActiveRitualsFix, AppliedGetActiveRitualsFix, true, false, ResetGetActiveRitualsFix,
                null,
                FixErrorTraceCatalog.GetActiveRitualsFix, FixErrorTraceCatalog.GetActiveRitualsFixTipId,
                availabilityId: FeatureAvailability.GetActiveRituals);
            if (!FixSymptomProbe.IsHandlerFoodDropFixLeftover())
            {
                DrawHandlerFoodDropFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsRimatomicsHelFpsFixLeftover())
            {
                DrawRimatomicsHelFpsFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.IdleErrorWanderFix",
                "KebabTweaks.Patch.IdleErrorWanderFix".Translate(),
                "KebabTweaks.Patch.IdleErrorWanderFix.Tooltip".Translate(),
                SupersededStandaloneMods.IdleErrorWanderFix,
                ref EnableIdleErrorWanderFix, AppliedIdleErrorWanderFix, true, false, ResetIdleErrorWanderFix,
                null,
                FixErrorTraceCatalog.IdleErrorWanderFix, FixErrorTraceCatalog.IdleErrorWanderFixTipId,
                availabilityId: FeatureAvailability.IdleErrorWander);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CompressibleOverlapFix",
                "KebabTweaks.Patch.CompressibleOverlapFix".Translate(),
                "KebabTweaks.Patch.CompressibleOverlapFix.Tooltip".Translate(),
                null,
                ref EnableCompressibleOverlapFix, AppliedCompressibleOverlapFix, true, false,
                ResetCompressibleOverlapFix,
                null,
                FixErrorTraceCatalog.CompressibleOverlapFix, FixErrorTraceCatalog.CompressibleOverlapFixTipId,
                researchLink: FeatureResearchLinkCatalog.CompressibleOverlapFix,
                availabilityId: FeatureAvailability.Compressible);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.SaveSettingsLoadFix",
                "KebabTweaks.Patch.SaveSettingsLoadFix".Translate(),
                "KebabTweaks.Patch.SaveSettingsLoadFix.Tooltip".Translate(),
                null,
                ref EnableSaveSettingsLoadFix, AppliedSaveSettingsLoadFix,
                true, false, ResetSaveSettingsLoadFix,
                null,
                FixErrorTraceCatalog.SaveSettingsLoadFix,
                FixErrorTraceCatalog.SaveSettingsLoadFixTipId,
                researchLink: FeatureResearchLinkCatalog.SaveSettingsLoadFix,
                availabilityId: FeatureAvailability.SaveSettings);
            if (!FixSymptomProbe.IsSeedsPleaseSowFixLeftover())
            {
                DrawSeedsPleaseSowFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover())
            {
                DrawSoldPawnExitGoodwillFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsStartingPawnChildAgeFixLeftover())
            {
                DrawStartingPawnChildAgeFixPatchBlock(listing, fullWidth, leftover: false);
            }

            if (!FixSymptomProbe.IsStartingPawnNameFixLeftover())
            {
                DrawStartingPawnNameFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.StorageSettingsAllowedToAcceptFix",
                "KebabTweaks.Patch.StorageSettingsAllowedToAcceptFix".Translate(),
                "KebabTweaks.Patch.StorageSettingsAllowedToAcceptFix.Tooltip".Translate(),
                null,
                ref EnableStorageSettingsAllowedToAcceptFix, AppliedStorageSettingsAllowedToAcceptFix,
                true, false, ResetStorageSettingsAllowedToAcceptFix,
                null,
                FixErrorTraceCatalog.StorageSettingsAllowedToAcceptFix,
                FixErrorTraceCatalog.StorageSettingsAllowedToAcceptFixTipId,
                availabilityId: FeatureAvailability.StorageSettings);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.StratumSolarRoofEnergyTabFix",
                "KebabTweaks.Patch.StratumSolarRoofEnergyTabFix".Translate(),
                "KebabTweaks.Patch.StratumSolarRoofEnergyTabFix.Tooltip".Translate(),
                null,
                ref EnableStratumSolarRoofEnergyTabFix, AppliedStratumSolarRoofEnergyTabFix,
                true, false, ResetStratumSolarRoofEnergyTabFix,
                null,
                researchLink: FeatureResearchLinkCatalog.StratumSolarRoofEnergyTabFix,
                availabilityId: FeatureAvailability.StratumSolar);
            if (!FixSymptomProbe.IsTakeFromMendingLeftover())
            {
                DrawTakeFromMendingPatchBlock(listing, fullWidth, leftover: false);
            }
            if (!FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover())
            {
                DrawTerrainUnderBuildingsFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TradeCaravanLordFix",
                "KebabTweaks.Patch.TradeCaravanLordFix".Translate(),
                "KebabTweaks.Patch.TradeCaravanLordFix.Tooltip".Translate(),
                SupersededStandaloneMods.TradeCaravanLordFix,
                ref EnableTradeCaravanLordFix, AppliedTradeCaravanLordFix, true, false, ResetTradeCaravanLordFix,
                null,
                FixErrorTraceCatalog.TradeCaravanLordFix, FixErrorTraceCatalog.TradeCaravanLordFixTipId,
                availabilityId: FeatureAvailability.TradeCaravan);
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TraderCaravanStayFix",
                "KebabTweaks.Patch.TraderCaravanStayFix".Translate(),
                "KebabTweaks.Patch.TraderCaravanStayFix.Tooltip".Translate(),
                null,
                ref EnableTraderCaravanStayFix, AppliedTraderCaravanStayFix, true, false,
                ResetTraderCaravanStayFix,
                null,
                availabilityId: FeatureAvailability.TraderStay);
            if (!FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover())
            {
                DrawNeanderthalChiefLeaderFixPatchBlock(listing, fullWidth, leftover: false);
            }

            DrawRenameEverythingSettingsSaveFixPatchBlock(listing, fullWidth);
            DrawCommunicableDiseasesSettingsSavePatchBlock(listing, fullWidth);

            if (HasAnyObsoleteLeftover())
            {
                DrawObsoleteFixesSection(listing, fullWidth);
            }

            if (FeatureListSearchActive() && featureSearchDrawn == 0)
            {
                DrawNotificationsSearchNoMatchesRow(listing);
            }
        }

        private void DrawFullResetButton(Rect row, float fullWidth)
        {
            Rect buttonRect = new Rect(
                row.x + (fullWidth - FullResetButtonWidth) / 2f,
                row.y,
                FullResetButtonWidth,
                FullResetButtonHeight);
            if (Widgets.ButtonText(buttonRect, "KebabTweaks.ResetAll".Translate()))
            {
                Find.WindowStack.Add(new Dialog_MessageBox(
                    "KebabTweaks.ResetAllConfirm".Translate(),
                    "Confirm".Translate(),
                    ResetAllToDefaults,
                    "Cancel".Translate(),
                    null,
                    "KebabTweaks.ResetAll".Translate(),
                    buttonADestructive: true));
            }
        }

        private void DrawKebabSwitchesBlock(Listing_Standard listing, float fullWidth)
        {
            bool notificationsBlocked = FeatureAvailability.IsBlocked(FeatureAvailability.KebabSwitches);
            DrawFeatureBodyPanel(listing, fullWidth, () =>
            {
                bool searchActive = NotificationsSearchQueryActive();
                bool additionalHeaderMatch = searchActive && NotificationsSearchKeyedMatches("KebabSwitches.AdditionalHeader");
                bool screenHeaderMatch = searchActive && NotificationsSearchKeyedMatches("KebabSwitches.ScreenMessagesHeader");
                bool letterHeaderMatch = searchActive && NotificationsSearchKeyedMatches("KebabSwitches.LettersHeader");
                bool alertHeaderMatch = searchActive && NotificationsSearchKeyedMatches("KebabSwitches.AlertsHeader");
                bool showAdditional = !searchActive || additionalHeaderMatch || AdditionalNoticeSearchMatches();
                bool showScreen = !searchActive || screenHeaderMatch || CountMatchingScreenMessages() > 0;
                bool showLetters = !searchActive || letterHeaderMatch || CountMatchingLetters() > 0;
                bool showAlerts = !searchActive || alertHeaderMatch || CountMatchingAlerts() > 0;

                DrawSettingsEnableLoggingCheckboxRow(listing, "KebabSwitches.EnableLogging".Translate(),
                    () => KebabSwitchesEnableLogging, v => KebabSwitchesEnableLogging = v);
                DrawSettingsRowSeparator(listing, fullWidth);
                bool ignoreAll = AllNotificationIgnoresEnabled();
                bool ignoreAllBefore = ignoreAll;
                DrawSettingsCheckboxRow(
                    listing,
                    "KebabSwitches.IgnoreAll".Translate(),
                    ref ignoreAll,
                    false,
                    dependencyAvailable: NotificationDependency.AnyIgnoreRow());
                if (ignoreAll != ignoreAllBefore)
                {
                    bool turnOn = ignoreAll;
                    Find.WindowStack.Add(new Dialog_MessageBox(
                        (turnOn
                            ? "KebabSwitches.IgnoreAll.ConfirmOn"
                            : "KebabSwitches.IgnoreAll.ConfirmOff").Translate(),
                        "Confirm".Translate(),
                        () => SetAllNotificationIgnores(turnOn),
                        "Cancel".Translate(),
                        null,
                        "KebabSwitches.IgnoreAll".Translate(),
                        buttonADestructive: true));
                }

                DrawSettingsRowSeparator(listing, fullWidth);

                bool drewCatalogSection = false;
                if (showAdditional)
                {
                    DrawSettingsCheckboxHeightSpacer(listing);
                    DrawNotificationSection(
                        listing,
                        fullWidth,
                        "KebabSwitches.AdditionalHeader".Translate(),
                        AddWildPredatorsNearbyMessage,
                        value => AddWildPredatorsNearbyMessage = value,
                        true,
                        () =>
                        {
                            DrawSettingsCheckboxRow(
                                listing,
                                "KebabSwitches.AddWildPredatorsNearby".Translate(),
                                ref AddWildPredatorsNearbyMessage,
                                true,
                                "KebabSwitches.AddWildPredatorsNearby.Tooltip".Translate());
                            DrawSettingsRowSeparator(listing, fullWidth);
                        });
                    drewCatalogSection = true;
                }

                if (showScreen)
                {
                    DrawSettingsCheckboxHeightSpacer(listing);
                    DrawNotificationSection(
                        listing,
                        fullWidth,
                        "KebabSwitches.ScreenMessagesHeader".Translate(),
                        AllScreenMessagesSuppressed(),
                        SetAllScreenMessages,
                        NotificationDependency.AnyScreenRow(),
                        () =>
                        {
                            foreach (SuppressibleScreenMessageEntry entry in SuppressibleScreenMessages.All)
                            {
                                if (!screenHeaderMatch && !NotificationsSearchMatches(entry))
                                {
                                    continue;
                                }

                                bool value = entry.IsSuppressEnabled();
                                bool rowAvailable = NotificationDependency.IsScreenRowAvailable(entry);
                                DrawSettingsCheckboxRow(
                                    listing, entry.CheckboxLabel, ref value, false, entry.SourceTooltip, rowAvailable);
                                if (rowAvailable)
                                {
                                    entry.SetSuppressEnabled(value);
                                }

                                DrawSettingsRowSeparator(listing, fullWidth);
                            }
                        });
                    drewCatalogSection = true;
                }

                if (showLetters)
                {
                    if (drewCatalogSection)
                    {
                        DrawSettingsCheckboxHeightSpacer(listing);
                    }

                    DrawNotificationSection(
                        listing,
                        fullWidth,
                        "KebabSwitches.LettersHeader".Translate(),
                        AllLettersSuppressed(),
                        SetAllLetters,
                        NotificationDependency.AnyLetterRow(),
                        () =>
                        {
                            foreach (SuppressibleLetterEntry entry in SuppressibleLetters.All)
                            {
                                if (!letterHeaderMatch && !NotificationsSearchMatches(entry))
                                {
                                    continue;
                                }

                                bool value = entry.IsSuppressEnabled;
                                bool rowAvailable = NotificationDependency.IsLetterRowAvailable(entry);
                                DrawSettingsCheckboxRow(
                                    listing, entry.CheckboxLabel, ref value, false, entry.SourceTooltip, rowAvailable);
                                if (rowAvailable)
                                {
                                    entry.SetSuppressEnabled(value);
                                }

                                DrawSettingsRowSeparator(listing, fullWidth);
                            }
                        });
                    drewCatalogSection = true;
                }

                if (showAlerts)
                {
                    if (drewCatalogSection)
                    {
                        DrawSettingsCheckboxHeightSpacer(listing);
                    }

                    DrawNotificationSection(
                        listing,
                        fullWidth,
                        "KebabSwitches.AlertsHeader".Translate(),
                        AllAlertsSuppressed(),
                        SetAllAlerts,
                        NotificationDependency.AnyAlertIgnore(),
                        () =>
                        {
                            DrawToolNeedRows(listing, fullWidth, alertHeaderMatch);
                            foreach (SuppressibleAlertEntry entry in SuppressibleAlerts.All)
                            {
                                if (alertHeaderMatch || NotificationsSearchMatches(entry))
                                {
                                    bool value = entry.IsSuppressEnabled;
                                    bool rowAvailable = NotificationDependency.IsAlertRowAvailable(entry);
                                    DrawSettingsCheckboxRow(
                                        listing, entry.CheckboxLabel, ref value, false, entry.SourceTooltip, rowAvailable);
                                    if (rowAvailable)
                                    {
                                        entry.SetSuppressEnabled(value);
                                    }

                                    DrawSettingsRowSeparator(listing, fullWidth);
                                }
                            }
                        });
                }

                bool anyHit = showAdditional || showScreen || showLetters || showAlerts;
                NotificationsSearchWidget.noResultsMatched = searchActive && !anyHit;
                if (searchActive && !anyHit)
                {
                    DrawNotificationsSearchNoMatchesRow(listing);
                }
            }, interactive: !notificationsBlocked, drawRainbowTop: false);
        }

        /// <summary>
        /// One feed header and its ignore rows. The header checkbox sets every row in this feed.
        ///
        /// Заголовок одной ленты и её строки игнора. Чекбокс заголовка ставит каждую строку этой ленты.
        /// </summary>
        private void DrawNotificationSection(
            Listing_Standard listing,
            float fullWidth,
            string headerLabel,
            bool allOn,
            Action<bool> setAll,
            bool feedAvailable,
            Action drawRows)
        {
            bool master = allOn;
            DrawSettingsSectionHeader(
                listing,
                headerLabel,
                ref master,
                "KebabSwitches.SectionMaster.Tooltip".Translate(),
                feedAvailable);
            if (master != allOn)
            {
                setAll(master);
            }

            DrawSettingsRowSeparator(listing, fullWidth);
            drawRows();
        }

        static bool AllScreenMessagesSuppressed()
        {
            bool any = false;
            for (int i = 0; i < SuppressibleScreenMessages.All.Length; i++)
            {
                SuppressibleScreenMessageEntry entry = SuppressibleScreenMessages.All[i];
                if (!NotificationDependency.IsScreenRowAvailable(entry))
                {
                    continue;
                }

                any = true;
                if (!entry.IsSuppressEnabled())
                {
                    return false;
                }
            }

            return any;
        }

        static void SetAllScreenMessages(bool value)
        {
            for (int i = 0; i < SuppressibleScreenMessages.All.Length; i++)
            {
                if (NotificationDependency.IsScreenRowAvailable(SuppressibleScreenMessages.All[i]))
                {
                    SuppressibleScreenMessages.All[i].SetSuppressEnabled(value);
                }
            }
        }

        static bool AllLettersSuppressed()
        {
            bool any = false;
            for (int i = 0; i < SuppressibleLetters.All.Length; i++)
            {
                SuppressibleLetterEntry entry = SuppressibleLetters.All[i];
                if (!NotificationDependency.IsLetterRowAvailable(entry))
                {
                    continue;
                }

                any = true;
                if (!entry.IsSuppressEnabled)
                {
                    return false;
                }
            }

            return any;
        }

        static void SetAllLetters(bool value)
        {
            for (int i = 0; i < SuppressibleLetters.All.Length; i++)
            {
                if (NotificationDependency.IsLetterRowAvailable(SuppressibleLetters.All[i]))
                {
                    SuppressibleLetters.All[i].SetSuppressEnabled(value);
                }
            }
        }

        static bool AllAlertsSuppressed()
        {
            bool any = false;
            for (int i = 0; i < SuppressibleAlerts.All.Length; i++)
            {
                SuppressibleAlertEntry entry = SuppressibleAlerts.All[i];
                if (!NotificationDependency.IsAlertRowAvailable(entry))
                {
                    continue;
                }

                any = true;
                if (!entry.IsSuppressEnabled)
                {
                    return false;
                }
            }

            for (int i = 0; i < ToolNeedIgnore.All.Length; i++)
            {
                ToolNeedEntry entry = ToolNeedIgnore.All[i];
                if (!NotificationDependency.IsToolRowAvailable(entry))
                {
                    continue;
                }

                any = true;
                if (!entry.IsSuppressEnabled)
                {
                    return false;
                }
            }

            return any;
        }

        static void SetAllAlerts(bool value)
        {
            for (int i = 0; i < SuppressibleAlerts.All.Length; i++)
            {
                if (NotificationDependency.IsAlertRowAvailable(SuppressibleAlerts.All[i]))
                {
                    SuppressibleAlerts.All[i].SetSuppressEnabled(value);
                }
            }

            for (int i = 0; i < ToolNeedIgnore.All.Length; i++)
            {
                if (NotificationDependency.IsToolRowAvailable(ToolNeedIgnore.All[i]))
                {
                    ToolNeedIgnore.All[i].SetSuppressEnabled(value);
                }
            }
        }

        static bool AllNotificationIgnoresEnabled()
        {
            bool any = false;
            if (NotificationDependency.AnyScreenRow())
            {
                any = true;
                if (!AllScreenMessagesSuppressed())
                {
                    return false;
                }
            }

            if (NotificationDependency.AnyLetterRow())
            {
                any = true;
                if (!AllLettersSuppressed())
                {
                    return false;
                }
            }

            if (NotificationDependency.AnyAlertIgnore())
            {
                any = true;
                if (!AllAlertsSuppressed())
                {
                    return false;
                }
            }

            return any;
        }

        static void SetAllNotificationIgnores(bool value)
        {
            SetAllScreenMessages(value);
            SetAllLetters(value);
            SetAllAlerts(value);
        }

        static bool NotificationsSearchKeyedMatches(string key)
        {
            return NotificationsSearchHaystackMatches(NotificationSearchTexts.ForKeyed(key));
        }

        static bool AdditionalNoticeSearchMatches()
        {
            return NotificationsSearchKeyedMatches("KebabSwitches.AddWildPredatorsNearby")
                || NotificationsSearchKeyedMatches("KebabSwitches.AddWildPredatorsNearby.Tooltip")
                || NotificationsSearchKeyedMatches("KebabSwitches.WildPredatorsNearby");
        }

        /// <summary>
        /// Obsolete leftover fixes for this launch. Hidden when the probe found none.
        ///
        /// Устаревшие leftover-фиксы этого запуска. Скрыт, если зонд ничего не нашёл.
        /// </summary>
        private void DrawObsoleteFixesSection(Listing_Standard listing, float fullWidth)
        {
            void DrawRows()
            {
            if (FixSymptomProbe.IsTurretUndraftLastShotFixLeftover())
            {
                DrawTurretUndraftLastShotFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsArmorRacksAssignFixLeftover())
            {
                DrawArmorRacksAssignFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsDiseaseComplicationFixLeftover())
            {
                DrawDiseaseComplicationFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsDubsAnalyzerBeginUpdateFixLeftover())
            {
                DrawDubsAnalyzerBeginUpdateFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsFishTableTypeListFixLeftover())
            {
                DrawFishTableTypeListFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsPtgMedicalCareLeftover())
            {
                DrawPtgMedicalCarePatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsRatkinMercenaryAgeFixLeftover())
            {
                DrawRatkinMercenaryAgeFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover())
            {
                DrawFactionBombardmentOneSideFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsRawFungusBillFixLeftover())
            {
                DrawRawFungusBillFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsTraitGainFixLeftover())
            {
                DrawTraitGainFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsHugsLibLogPathFixLeftover())
            {
                DrawHugsLibLogPathFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsLoggingWoodLeaveFixLeftover())
            {
                DrawLoggingWoodLeaveFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsMainMenuBgFitFixLeftover())
            {
                DrawMainMenuBgFitFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsAnomalyEspFleeFixLeftover())
            {
                DrawAnomalyEspFleeFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsRoofDamageAndFireFixLeftover())
            {
                DrawRoofDamageAndFireFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover())
            {
                DrawSkyfallerOpenLandingRoofFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsThickRoofRepairFixLeftover())
            {
                DrawThickRoofRepairFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover())
            {
                DrawToggleableReadoutsGuiFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsWikiRimRecipeCountFixLeftover())
            {
                DrawWikiRimRecipeCountFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsArchitectInfoBoxFpsFixLeftover())
            {
                DrawArchitectInfoBoxFpsFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover())
            {
                DrawBreachAxeWorkAmountFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsBurnWeaponBillFixLeftover())
            {
                DrawBurnWeaponBillFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsCatCrazyTimeLeftover())
            {
                DrawCatCrazyTimePatchBlock(listing, fullWidth, leftover: true, leadingSpacer: true);
            }

            if (FixSymptomProbe.IsCraftStuffFixLeftover())
            {
                DrawCraftStuffFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsCraftableArmorsResearchFixLeftover())
            {
                DrawCraftableArmorsResearchFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsUfFillFixLeftover())
            {
                DrawUfFillExtraIngredientsFixPatchBlock(listing, fullWidth, leftover: true,
                    leadingSpacer: true);
            }

            if (FixSymptomProbe.IsHandlerFoodDropFixLeftover())
            {
                DrawHandlerFoodDropFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsRimatomicsHelFpsFixLeftover())
            {
                DrawRimatomicsHelFpsFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsSeedsPleaseSowFixLeftover())
            {
                DrawSeedsPleaseSowFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover())
            {
                DrawSoldPawnExitGoodwillFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsStartingPawnChildAgeFixLeftover())
            {
                DrawStartingPawnChildAgeFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsStartingPawnNameFixLeftover())
            {
                DrawStartingPawnNameFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsTakeFromMendingLeftover())
            {
                DrawTakeFromMendingPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover())
            {
                DrawTerrainUnderBuildingsFixPatchBlock(listing, fullWidth, leftover: true);
            }

            if (FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover())
            {
                DrawNeanderthalChiefLeaderFixPatchBlock(listing, fullWidth, leftover: true);
            }
            }

            if (!DrawObsoleteSectionIfSearched(DrawRows))
            {
                return;
            }

            DrawSettingsCheckboxHeightSpacer(listing);
            DrawObsoleteFixesEnableHeaderRow(listing);
            DrawSectionRainbowLine(listing, fullWidth);
            drawingObsoleteSection = true;
            DrawRows();
            drawingObsoleteSection = false;
        }

        private void DrawObsoleteFixesEnableHeaderRow(Listing_Standard listing)
        {
            Rect row = DrawPatchEnableHeaderRow(
                listing,
                "KebabTweaks.ObsoleteFixes".Translate(),
                null,
                null,
                ref EnableObsoleteFixes,
                EnableObsoleteFixes,
                false,
                false,
                ResetObsoleteFixes,
                confirmEnable: true);
            DrawObsoleteDoNotResetOnHeader(row, ref DoNotResetObsoleteFixesOnReload);
        }

        /// <summary>
        /// Draws the rainbow line under an Obsolete section title.
        ///
        /// Рисует радужную линию под заголовком раздела Устаревшие.
        /// </summary>
        private static void DrawSectionRainbowLine(Listing_Standard listing, float fullWidth)
        {
            Rect lineRect = listing.GetRect(1f);
            lineRect.x = 0f;
            lineRect.width = fullWidth;
            DrawGradientLine(lineRect);
        }

        /// <summary>
        /// Draws Do not reset on reload on the left of the Obsolete header. The section enable
        /// and its reset stay on the right.
        ///
        /// Рисует «Не сбрасывать при перезагрузке» слева в заголовке Устаревшие. Включение раздела
        /// и его сброс остаются справа.
        /// </summary>
        private static void DrawObsoleteDoNotResetOnHeader(Rect row, ref bool persist)
        {
            string label = "KebabTweaks.DoNotResetObsoleteFixesOnReload".Translate();
            string tip = "KebabTweaks.DoNotResetObsoleteFixesOnReload.Tooltip".Translate();
            Vector2 labelSize = CalcUnwrappedLabelSize(label);
            float width = labelSize.x + CheckboxControlSize + 8f;
            float limit = row.width * 0.46f;
            if (width > limit)
            {
                width = limit;
            }

            Rect box = new Rect(row.x + 4f, row.y, width, row.height);
            if (!tip.NullOrEmpty())
            {
                if (Mouse.IsOver(box))
                {
                    Widgets.DrawHighlight(box);
                }

                TooltipHandler.TipRegion(box, tip);
            }

            bool shown = persist;
            Widgets.CheckboxLabeled(box, label, ref shown);
            persist = shown;
            if (shown)
            {
                DrawNonDefaultTextUnderline(box, label, TextAnchor.MiddleLeft);
            }
        }

        private void DrawCatCrazyTimePatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover,
            bool leadingSpacer)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CatCrazyTime",
                "KebabTweaks.Patch.CatCrazyTime".Translate(),
                "KebabTweaks.Patch.CatCrazyTime.Tooltip".Translate(),
                SupersededStandaloneMods.CatCrazyTime,
                ref EnableCatCrazyTime, AppliedCatCrazyTime,
                !leftover, false, ResetCatCrazyTime,
                null,
                FixErrorTraceCatalog.CatCrazyTime, FixErrorTraceCatalog.CatCrazyTimeTipId,
                leadingSpacer: leadingSpacer,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? CatCrazyTimeFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.CatCrazyTime);
        }

        private void DrawCraftStuffFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CraftStuffFix",
                "KebabTweaks.Patch.CraftStuffFix".Translate(),
                "KebabTweaks.Patch.CraftStuffFix.Tooltip".Translate(),
                null,
                ref EnableDominantIngredientStuffFix, AppliedDominantIngredientStuffFix,
                !leftover, false, ResetDominantIngredientStuffFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: FixSymptomProbe.GetCraftStuffRelevancePercent(),
                researchLink: FeatureResearchLinkCatalog.DominantIngredientStuffFix,
                availabilityId: FeatureAvailability.CraftStuff);
        }

        private void DrawNeanderthalChiefLeaderFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TribalLeaderFix",
                "KebabTweaks.Patch.TribalLeaderFix".Translate(),
                "KebabTweaks.Patch.TribalLeaderFix.Tooltip".Translate(),
                SupersededStandaloneMods.NeanderthalChiefLeaderFix,
                ref EnableNeanderthalChiefLeaderFix, AppliedNeanderthalChiefLeaderFix,
                !leftover, false, ResetNeanderthalChiefLeaderFix,
                null,
                FixErrorTraceCatalog.NeanderthalChiefLeaderFix,
                FixErrorTraceCatalog.NeanderthalChiefLeaderFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? 0 : (int?)null,
                researchLink: FeatureResearchLinkCatalog.NeanderthalChiefLeaderFix,
                availabilityId: FeatureAvailability.TribalLeader);
        }

        private void DrawStartingPawnChildAgeFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.StartingPawnChildAgeFix",
                "KebabTweaks.Patch.StartingPawnChildAgeFix".Translate(),
                "KebabTweaks.Patch.StartingPawnChildAgeFix.Tooltip".Translate(),
                null,
                ref EnableStartingPawnChildAgeFix, AppliedStartingPawnChildAgeFix,
                !leftover, false, ResetStartingPawnChildAgeFix,
                null,
                FixErrorTraceCatalog.StartingPawnChildAgeFix,
                FixErrorTraceCatalog.StartingPawnChildAgeFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? 0 : (int?)null,
                researchLink: FeatureResearchLinkCatalog.StartingPawnChildAgeFix,
                availabilityId: FeatureAvailability.StartingPawnChildAge);
        }

        private void DrawStartingPawnNameFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.StartingPawnNameFix",
                "KebabTweaks.Patch.StartingPawnNameFix".Translate(),
                "KebabTweaks.Patch.StartingPawnNameFix.Tooltip".Translate(),
                null,
                ref EnableStartingPawnNameFix, AppliedStartingPawnNameFix,
                !leftover, false, ResetStartingPawnNameFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? 0 : (int?)null,
                researchLink: FeatureResearchLinkCatalog.StartingPawnNameFix,
                availabilityId: FeatureAvailability.StartingPawnName);
        }

        private void DrawSeedsPleaseSowFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.SeedsPleaseSowFix",
                "KebabTweaks.Patch.SeedsPleaseSowFix".Translate(),
                "KebabTweaks.Patch.SeedsPleaseSowFix.Tooltip".Translate(),
                SupersededStandaloneMods.SeedsPleaseSowFix,
                ref EnableSeedsPleaseSowFix, AppliedSeedsPleaseSowFix,
                !leftover, true, ResetSeedsPleaseSowFix,
                null,
                FixErrorTraceCatalog.SeedsPleaseSowFix, FixErrorTraceCatalog.SeedsPleaseSowFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: FixSymptomProbe.GetSeedsPleaseSowRelevancePercent(),
                researchLink: FeatureResearchLinkCatalog.SeedsPleaseSowFix,
                availabilityId: FeatureAvailability.SeedsPlease);
        }

        private void DrawUfFillExtraIngredientsFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover,
            bool leadingSpacer)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.UfFillExtraIngredientsFix",
                "KebabTweaks.Patch.UfFillExtraIngredientsFix".Translate(),
                "KebabTweaks.Patch.UfFillExtraIngredientsFix.Tooltip".Translate(),
                null,
                ref EnableUfFillExtraIngredientsFix, AppliedUfFillExtraIngredientsFix,
                !leftover, false, ResetUfFillExtraIngredientsFix,
                null,
                FixErrorTraceCatalog.UfFillExtraIngredientsFix,
                FixErrorTraceCatalog.UfFillExtraIngredientsFixTipId,
                leadingSpacer: leadingSpacer,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: FixSymptomProbe.GetUfFillRelevancePercent(),
                researchLink: FeatureResearchLinkCatalog.UfFillExtraIngredientsFix,
                availabilityId: FeatureAvailability.UfFill);
        }

        private void DrawMainMenuBgFitFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.MainMenuBgFitFix",
                "KebabTweaks.Patch.MainMenuBgFitFix".Translate(),
                "KebabTweaks.Patch.MainMenuBgFitFix.Tooltip".Translate(),
                SupersededStandaloneMods.MainMenuBgFitFix,
                ref EnableMainMenuBgFitFix, AppliedMainMenuBgFitFix,
                !leftover, true, ResetMainMenuBgFitFix,
                null,
                FixErrorTraceCatalog.MainMenuBgFitFix,
                FixErrorTraceCatalog.MainMenuBgFitFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? 0 : (int?)null,
                availabilityId: FeatureAvailability.MainMenuBg);
        }

        private void DrawToggleableReadoutsGuiFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ToggleableReadoutsGuiFix",
                "KebabTweaks.Patch.ToggleableReadoutsGuiFix".Translate(),
                "KebabTweaks.Patch.ToggleableReadoutsGuiFix.Tooltip".Translate(),
                null,
                ref EnableToggleableReadoutsGuiFix, AppliedToggleableReadoutsGuiFix,
                !leftover, true, ResetToggleableReadoutsGuiFix,
                null,
                FixErrorTraceCatalog.ToggleableReadoutsGuiFix,
                FixErrorTraceCatalog.ToggleableReadoutsGuiFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? 0 : (int?)null,
                availabilityId: FeatureAvailability.ToggleableReadouts);
        }

        private void DrawHugsLibLogPathFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.HugsLibLogPathFix",
                "KebabTweaks.Patch.HugsLibLogPathFix".Translate(),
                "KebabTweaks.Patch.HugsLibLogPathFix.Tooltip".Translate(),
                null,
                ref EnableHugsLibLogPathFix, AppliedHugsLibLogPathFix,
                !leftover, true, ResetHugsLibLogPathFix,
                null,
                FixErrorTraceCatalog.HugsLibLogPathFix,
                FixErrorTraceCatalog.HugsLibLogPathFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? 0 : (int?)null,
                availabilityId: FeatureAvailability.HugsLibLogPath);
        }

        private void DrawWikiRimRecipeCountFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.WikiRimRecipeCountFix",
                "KebabTweaks.Patch.WikiRimRecipeCountFix".Translate(),
                "KebabTweaks.Patch.WikiRimRecipeCountFix.Tooltip".Translate(),
                null,
                ref EnableWikiRimRecipeCountFix, AppliedWikiRimRecipeCountFix,
                !leftover, false, ResetWikiRimRecipeCountFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.WikiRimRecipeCount);
        }

        private void DrawTerrainUnderBuildingsFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TerrainUnderBuildingsFix",
                "KebabTweaks.Patch.TerrainUnderBuildingsFix".Translate(),
                "KebabTweaks.Patch.TerrainUnderBuildingsFix.Tooltip".Translate(),
                null,
                ref EnableTerrainUnderBuildingsFix, AppliedTerrainUnderBuildingsFix,
                !leftover, false, ResetTerrainUnderBuildingsFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.TerrainUnderBuildings);
        }

        private void DrawHandlerFoodDropFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.HandlerFoodDropFix",
                "KebabTweaks.Patch.HandlerFoodDropFix".Translate(),
                "KebabTweaks.Patch.HandlerFoodDropFix.Tooltip".Translate(),
                null,
                ref EnableHandlerFoodDropFix, AppliedHandlerFoodDropFix,
                !leftover, false, ResetHandlerFoodDropFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                researchLink: FeatureResearchLinkCatalog.HandlerFoodDropFix,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.HandlerFoodDrop);
        }

        private void DrawRoofDamageAndFireFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.RoofDamageAndFireFix",
                "KebabTweaks.Patch.RoofDamageAndFireFix".Translate(),
                "KebabTweaks.Patch.RoofDamageAndFireFix.Tooltip".Translate(),
                null,
                ref EnableRoofDamageAndFireFix, AppliedRoofDamageAndFireFix,
                !leftover, false, ResetRoofDamageAndFireFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.RoofDamageAndFire);
        }

        private void DrawSkyfallerOpenLandingRoofFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.SkyfallerOpenLandingRoofFix",
                "KebabTweaks.Patch.SkyfallerOpenLandingRoofFix".Translate(),
                "KebabTweaks.Patch.SkyfallerOpenLandingRoofFix.Tooltip".Translate(),
                null,
                ref EnableSkyfallerOpenLandingRoofFix, AppliedSkyfallerOpenLandingRoofFix,
                !leftover, false, ResetSkyfallerOpenLandingRoofFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.SkyfallerOpenLanding);
        }

        private void DrawLoggingWoodLeaveFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.LoggingWoodLeaveFix",
                "KebabTweaks.Patch.LoggingWoodLeaveFix".Translate(),
                "KebabTweaks.Patch.LoggingWoodLeaveFix.Tooltip".Translate(),
                null,
                ref EnableLoggingWoodLeaveFix, AppliedLoggingWoodLeaveFix,
                !leftover, false, ResetLoggingWoodLeaveFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.LoggingWoodLeave);
        }

        private void DrawThickRoofRepairFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ThickRoofRepairFix",
                "KebabTweaks.Patch.ThickRoofRepairFix".Translate(),
                "KebabTweaks.Patch.ThickRoofRepairFix.Tooltip".Translate(),
                null,
                ref EnableThickRoofRepairFix, AppliedThickRoofRepairFix,
                !leftover, false, ResetThickRoofRepairFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.ThickRoofRepair);
        }

        private void DrawPrisonerCaravanWeaponFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.PrisonerCaravanWeaponFix",
                "KebabTweaks.Patch.PrisonerCaravanWeaponFix".Translate(),
                "KebabTweaks.Patch.PrisonerCaravanWeaponFix.Tooltip".Translate(),
                null,
                ref EnablePrisonerCaravanWeaponFix, AppliedPrisonerCaravanWeaponFix,
                true, false, ResetPrisonerCaravanWeaponFix,
                null,
                researchLink: FeatureResearchLinkCatalog.PrisonerCaravanWeaponFix,
                availabilityId: FeatureAvailability.PrisonerCaravanWeapon);
        }

        private void DrawFishingBaitPickupFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.FishingBaitPickupFix",
                "KebabTweaks.Patch.FishingBaitPickupFix".Translate(),
                "KebabTweaks.Patch.FishingBaitPickupFix.Tooltip".Translate(),
                null,
                ref EnableFishingBaitPickupFix, AppliedFishingBaitPickupFix,
                true, false, ResetFishingBaitPickupFix,
                null,
                researchLink: FeatureResearchLinkCatalog.FishingBaitPickupFix,
                availabilityId: FeatureAvailability.FishingBaitPickup);
        }

        private void DrawLocksPetDoorFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.LocksPetDoorFix",
                "KebabTweaks.Patch.LocksPetDoorFix".Translate(),
                "KebabTweaks.Patch.LocksPetDoorFix.Tooltip".Translate(),
                null,
                ref EnableLocksPetDoorFix, AppliedLocksPetDoorFix,
                true, false, ResetLocksPetDoorFix,
                null,
                availabilityId: FeatureAvailability.LocksPetDoor);
        }

        private void DrawFormingCaravanDoorFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.FormingCaravanDoorFix",
                "KebabTweaks.Patch.FormingCaravanDoorFix".Translate(),
                "KebabTweaks.Patch.FormingCaravanDoorFix.Tooltip".Translate(),
                null,
                ref EnableFormingCaravanDoorFix, AppliedFormingCaravanDoorFix,
                true, false, ResetFormingCaravanDoorFix,
                null,
                availabilityId: FeatureAvailability.FormingCaravanDoor);
        }

        private void DrawCellDoorFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CellDoorFix",
                "KebabTweaks.Patch.CellDoorFix".Translate(),
                "KebabTweaks.Patch.CellDoorFix.Tooltip".Translate(),
                null,
                ref EnableCellDoorFix, AppliedCellDoorFix,
                true, false, ResetCellDoorFix,
                null,
                availabilityId: FeatureAvailability.CellDoor);
        }

        private void DrawDevToolbarIconFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.DevToolbarIconFix",
                "KebabTweaks.Patch.DevToolbarIconFix".Translate(),
                "KebabTweaks.Patch.DevToolbarIconFix.Tooltip".Translate(),
                null,
                ref EnableDevToolbarIconFix, AppliedDevToolbarIconFix,
                true, false, ResetDevToolbarIconFix,
                null,
                availabilityId: FeatureAvailability.DevToolbar);
        }

        private void DrawRenameEverythingSettingsSaveFixPatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.RenameEverythingSettingsSaveFix",
                "KebabTweaks.Patch.RenameEverythingSettingsSaveFix".Translate(),
                "KebabTweaks.Patch.RenameEverythingSettingsSaveFix.Tooltip".Translate(),
                null,
                ref EnableRenameEverythingSettingsSaveFix, AppliedRenameEverythingSettingsSaveFix,
                true, false, ResetRenameEverythingSettingsSaveFix,
                null,
                FixErrorTraceCatalog.RenameEverythingSettingsSaveFix,
                FixErrorTraceCatalog.RenameEverythingSettingsSaveFixTipId,
                availabilityId: FeatureAvailability.RenameEverythingSettingsSave);
        }

        private void DrawCommunicableDiseasesSettingsSavePatchBlock(Listing_Standard listing, float fullWidth)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CommunicableDiseasesSettingsSave",
                "KebabTweaks.Patch.CommunicableDiseasesSettingsSave".Translate(),
                "KebabTweaks.Patch.CommunicableDiseasesSettingsSave.Tooltip".Translate(),
                null,
                ref EnableCommunicableDiseasesSettingsSave, AppliedCommunicableDiseasesSettingsSave,
                true, false, ResetCommunicableDiseasesSettingsSave,
                null,
                FixErrorTraceCatalog.CommunicableDiseasesSettingsSave,
                FixErrorTraceCatalog.CommunicableDiseasesSettingsSaveTipId,
                availabilityId: FeatureAvailability.CommunicableDiseasesSettingsSave);
        }

        private void DrawCraftableArmorsResearchFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.CraftableArmorsResearchFix",
                "KebabTweaks.Patch.CraftableArmorsResearchFix".Translate(),
                "KebabTweaks.Patch.CraftableArmorsResearchFix.Tooltip".Translate(),
                null,
                ref EnableCraftableArmorsResearchFix, AppliedCraftableArmorsResearchFix,
                !leftover, true, ResetCraftableArmorsResearchFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.CraftableArmorsResearch);
        }

        private void DrawBurnWeaponBillFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.BurnWeaponBillFix",
                "KebabTweaks.Patch.BurnWeaponBillFix".Translate(),
                "KebabTweaks.Patch.BurnWeaponBillFix.Tooltip".Translate(),
                null,
                ref EnableBurnWeaponBillFix, AppliedBurnWeaponBillFix,
                !leftover, false, ResetBurnWeaponBillFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                researchLink: FeatureResearchLinkCatalog.BurnWeaponBillFix,
                availabilityId: FeatureAvailability.BurnWeapon);
            BurnWeaponBillFixFeatures.SyncRecipeWorkTypes();
        }

        private void DrawBreachAxeWorkAmountFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.BreachAxeWorkAmountFix",
                "KebabTweaks.Patch.BreachAxeWorkAmountFix".Translate(),
                "KebabTweaks.Patch.BreachAxeWorkAmountFix.Tooltip".Translate(),
                null,
                ref EnableBreachAxeWorkAmountFix, AppliedBreachAxeWorkAmountFix,
                !leftover, false, ResetBreachAxeWorkAmountFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                researchLink: FeatureResearchLinkCatalog.BreachAxeWorkAmountFix,
                availabilityId: FeatureAvailability.BreachAxe);
            BreachAxeWorkAmountFixFeatures.SyncWorkAmount();
        }

        private void DrawRawFungusBillFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.RawFungusBillFix",
                "KebabTweaks.Patch.RawFungusBillFix".Translate(),
                "KebabTweaks.Patch.RawFungusBillFix.Tooltip".Translate(),
                null,
                ref EnableRawFungusBillFix, AppliedRawFungusBillFix,
                !leftover, false, ResetRawFungusBillFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                researchLink: FeatureResearchLinkCatalog.RawFungusBillFix,
                availabilityId: FeatureAvailability.RawFungus);
            RawFungusBillFixFeatures.SyncCategory();
        }

        private void DrawArchitectInfoBoxFpsFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ArchitectInfoBoxFpsFix",
                "KebabTweaks.Patch.ArchitectInfoBoxFpsFix".Translate(),
                "KebabTweaks.Patch.ArchitectInfoBoxFpsFix.Tooltip".Translate(),
                null,
                ref EnableArchitectInfoBoxFpsFix, AppliedArchitectInfoBoxFpsFix,
                !leftover, false, ResetArchitectInfoBoxFpsFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.ArchitectInfoBox);
        }

        private void DrawRimatomicsHelFpsFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.RimatomicsHelFpsFix",
                "KebabTweaks.Patch.RimatomicsHelFpsFix".Translate(),
                "KebabTweaks.Patch.RimatomicsHelFpsFix.Tooltip".Translate(),
                null,
                ref EnableRimatomicsHelFpsFix, AppliedRimatomicsHelFpsFix,
                !leftover, false, ResetRimatomicsHelFpsFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.RimatomicsHel);
        }

        private void DrawArmorRacksAssignFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.ArmorRacksAssignFix",
                "KebabTweaks.Patch.ArmorRacksAssignFix".Translate(),
                "KebabTweaks.Patch.ArmorRacksAssignFix.Tooltip".Translate(),
                SupersededStandaloneMods.ArmorRacksAssignFix,
                ref EnableArmorRacksAssignFix, AppliedArmorRacksAssignFix,
                !leftover, false, ResetArmorRacksAssignFix,
                null,
                FixErrorTraceCatalog.ArmorRacksAssignFix, FixErrorTraceCatalog.ArmorRacksAssignFixTipId,
                researchLink: FeatureResearchLinkCatalog.ArmorRacksAssignFix,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.ArmorRacks);
        }

        private void DrawDubsAnalyzerBeginUpdateFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.DubsAnalyzerBeginUpdateFix",
                "KebabTweaks.Patch.DubsAnalyzerBeginUpdateFix".Translate(),
                "KebabTweaks.Patch.DubsAnalyzerBeginUpdateFix.Tooltip".Translate(),
                null,
                ref EnableDubsAnalyzerBeginUpdateFix, AppliedDubsAnalyzerBeginUpdateFix,
                !leftover, false, ResetDubsAnalyzerBeginUpdateFix,
                null,
                FixErrorTraceCatalog.DubsAnalyzerBeginUpdateFix,
                FixErrorTraceCatalog.DubsAnalyzerBeginUpdateFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.DubsAnalyzer);
        }

        private void DrawTakeFromMendingPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TakeFromMending",
                "KebabTweaks.Patch.TakeFromMending".Translate(),
                "KebabTweaks.Patch.TakeFromMending.Tooltip".Translate(),
                SupersededStandaloneMods.TakeFromMending,
                ref EnableTakeFromMending, AppliedTakeFromMending,
                !leftover, false, ResetTakeFromMending,
                null,
                FixErrorTraceCatalog.TakeFromMending, FixErrorTraceCatalog.TakeFromMendingTipId,
                leadingSpacer: false,
                researchLink: FeatureResearchLinkCatalog.TakeFromMending,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.TakeFromMending);
        }

        private void DrawFishTableTypeListFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.FishTableTypeListFix",
                "KebabTweaks.Patch.FishTableTypeListFix".Translate(),
                "KebabTweaks.Patch.FishTableTypeListFix.Tooltip".Translate(),
                SupersededStandaloneMods.FishTableTypeListFix,
                ref EnableFishTableTypeListFix, AppliedFishTableTypeListFix,
                !leftover, false, ResetFishTableTypeListFix,
                null,
                FixErrorTraceCatalog.FishTableTypeListFix, FixErrorTraceCatalog.FishTableTypeListFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.FishTable);
        }

        private void DrawPtgMedicalCarePatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.PtgMedicalCare",
                "KebabTweaks.Patch.PtgMedicalCare".Translate(),
                "KebabTweaks.Patch.PtgMedicalCare.Tooltip".Translate(),
                SupersededStandaloneMods.PtgMedicalCare,
                ref EnablePtgMedicalCare, AppliedPtgMedicalCare,
                !leftover, true, ResetPtgMedicalCare,
                null,
                FixErrorTraceCatalog.PtgMedicalCare, FixErrorTraceCatalog.PtgMedicalCareTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.PtgMedical);
        }

        private void DrawRatkinMercenaryAgeFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.RatkinMercenaryAgeFix",
                "KebabTweaks.Patch.RatkinMercenaryAgeFix".Translate(),
                "KebabTweaks.Patch.RatkinMercenaryAgeFix.Tooltip".Translate(),
                null,
                ref EnableRatkinMercenaryAgeFix, AppliedRatkinMercenaryAgeFix,
                !leftover, false, ResetRatkinMercenaryAgeFix,
                null,
                FixErrorTraceCatalog.RatkinMercenaryAgeFix,
                FixErrorTraceCatalog.RatkinMercenaryAgeFixTipId,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.Ratkin);
        }

        private void DrawDiseaseComplicationFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.DiseaseComplicationFix",
                "KebabTweaks.Patch.DiseaseComplicationFix".Translate(),
                "KebabTweaks.Patch.DiseaseComplicationFix.Tooltip".Translate(),
                null,
                ref EnableDiseaseComplicationFix, AppliedDiseaseComplicationFix,
                !leftover, true, ResetDiseaseComplicationFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.DiseaseComplication);
        }

        private void DrawTraitGainFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TraitGainFix",
                "KebabTweaks.Patch.TraitGainFix".Translate(),
                "KebabTweaks.Patch.TraitGainFix.Tooltip".Translate(),
                null,
                ref EnableTraitGainFix, AppliedTraitGainFix,
                !leftover, false, ResetTraitGainFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.TraitGain);
        }

        private void DrawSoldPawnExitGoodwillFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.SoldPawnExitGoodwillFix",
                "KebabTweaks.Patch.SoldPawnExitGoodwillFix".Translate(),
                "KebabTweaks.Patch.SoldPawnExitGoodwillFix.Tooltip".Translate(),
                null,
                ref EnableSoldPawnExitGoodwillFix, AppliedSoldPawnExitGoodwillFix,
                !leftover, false, ResetSoldPawnExitGoodwillFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.SoldPawn);
        }

        private void DrawFactionBombardmentOneSideFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.FactionBombardmentOneSideFix",
                "KebabTweaks.Patch.FactionBombardmentOneSideFix".Translate(),
                "KebabTweaks.Patch.FactionBombardmentOneSideFix.Tooltip".Translate(),
                null,
                ref EnableFactionBombardmentOneSideFix, AppliedFactionBombardmentOneSideFix,
                !leftover, false, ResetFactionBombardmentOneSideFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.FactionBombardment);
        }

        private void DrawTurretUndraftLastShotFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.TurretUndraftLastShotFix",
                "KebabTweaks.Patch.TurretUndraftLastShotFix".Translate(),
                "KebabTweaks.Patch.TurretUndraftLastShotFix.Tooltip".Translate(),
                null,
                ref EnableTurretUndraftLastShotFix, AppliedTurretUndraftLastShotFix,
                !leftover, false, ResetTurretUndraftLastShotFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                availabilityId: FeatureAvailability.TurretUndraftLastShot);
        }

        private void DrawAnomalyEspFleeFixPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            bool leftover)
        {
            DrawPatchBlock(listing, fullWidth,
                "KebabTweaks.Patch.AnomalyEspFleeFix",
                "KebabTweaks.Patch.AnomalyEspFleeFix".Translate(),
                "KebabTweaks.Patch.AnomalyEspFleeFix.Tooltip".Translate(),
                null,
                ref EnableAnomalyEspFleeFix, AppliedAnomalyEspFleeFix,
                !leftover, false, ResetAnomalyEspFleeFix,
                null,
                interactive: leftover ? EnableObsoleteFixes : true,
                relevancePercent: leftover ? ObsoleteFixRelevancePercent : (int?)null,
                researchLink: FeatureResearchLinkCatalog.AnomalyEspFleeFix,
                availabilityId: FeatureAvailability.AnomalyEsp);
        }

        private void DrawPatchBlock(
            Listing_Standard listing,
            float fullWidth,
            string titleKey,
            string headerLabel,
            string headerTooltip,
            string supersededPackageId,
            ref bool enabled,
            bool appliedAtLoad,
            bool defaultEnabled,
            bool requiresRestart,
            Action resetAction,
            Action drawBody,
            string errorTrace = null,
            int errorTraceTipId = 0,
            bool leadingSpacer = true,
            bool interactive = true,
            int? relevancePercent = null,
            string researchLink = null,
            string headerSuffix = null,
            string headerSuffixTooltip = null,
            string availabilityId = null,
            string trailingSuffix = null,
            string[] extraSearchKeys = null)
        {
            if (!FeatureListSearchAllows(titleKey, headerTooltip, extraSearchKeys))
            {
                return;
            }

            featureSearchDrawn++;
            bool dependencyBlocked = FeatureAvailability.IsBlocked(availabilityId);
            if (dependencyBlocked)
            {
                interactive = false;
            }

            bool listRow = selectedSettingsTab == SettingsTabKind.Fixes
                || selectedSettingsTab == SettingsTabKind.Patches;
            if (leadingSpacer && !listRow)
            {
                Rect spacer = listing.GetRect(FeatureHeaderLeadingSpacerHeight);
                spacer.x = 0f;
                spacer.width = fullWidth;
                BlockDisabledSettingsRowInput(spacer, !interactive);
                DrawDisabledSettingsRowVeil(spacer, !interactive);
            }

            DrawPatchEnableHeaderRow(
                listing,
                headerLabel,
                headerTooltip,
                supersededPackageId,
                ref enabled,
                appliedAtLoad,
                defaultEnabled,
                requiresRestart,
                resetAction,
                errorTrace,
                errorTraceTipId,
                interactive,
                confirmEnable: false,
                relevancePercent,
                researchLink,
                showCopyButton: selectedSettingsTab == SettingsTabKind.Fixes,
                showSearchButton: selectedSettingsTab == SettingsTabKind.Patches
                    || selectedSettingsTab == SettingsTabKind.Fixes,
                headerSuffix,
                headerSuffixTooltip,
                dependencyBlocked,
                trailingSuffix,
                alignLeft: listRow);
            if (drawBody != null)
            {
                if (listRow)
                {
                    DrawSettingsRowSeparator(listing, fullWidth);
                }

                DrawFeatureBodyPanel(
                    listing, fullWidth, drawBody, interactive && enabled, drawRainbowTop: !listRow);
            }
            else if (listRow)
            {
                DrawSettingsRowSeparator(listing, fullWidth);
            }
            else
            {
                DrawFeatureBlockRainbowTop(listing, fullWidth);
            }
        }

        /// <summary>
        /// Draws feature options on the body panel. A non-interactive body veils each control
        /// on its own rect.
        ///
        /// Рисует опции фичи на панели body. Неинтерактивный body затемняет каждый элемент
        /// своим прямоугольником.
        /// </summary>
        private void DrawFeatureBodyPanel(Listing_Standard listing, float fullWidth, Action drawBody,
            bool interactive = true, bool drawRainbowTop = true)
        {
            int index = featureBodyPanelDrawIndex++;
            while (featureBodyPanelHeightCaches.Count <= index)
            {
                featureBodyPanelHeightCaches.Add(0f);
            }

            float startY = listing.CurHeight;
            float cachedHeight = featureBodyPanelHeightCaches[index];
            Rect cachedRect = new Rect(0f, startY, fullWidth, cachedHeight);
            if (Event.current.type == EventType.Repaint && cachedHeight > 0.5f)
            {
                DrawFeatureBodyPanelFill(cachedRect);
            }

            float previousInset = bodyContentInset;
            bool previousInteractive = bodyContentInteractive;
            bodyContentInset = FeatureBodyContentInset;
            bodyContentInteractive = interactive;
            try
            {
                drawBody();
            }
            finally
            {
                bodyContentInset = previousInset;
                bodyContentInteractive = previousInteractive;
            }

            float height = listing.CurHeight - startY;
            featureBodyPanelHeightCaches[index] = height;
            Rect panelRect = new Rect(0f, startY, fullWidth, height);
            if (Event.current.type == EventType.Repaint && height > 0.5f)
            {
                DrawFeatureBodyPanelChrome(panelRect, drawRainbowTop);
            }
        }

        private static void DrawFeatureBodyPanelFill(Rect rect)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            Color previousColor = GUI.color;
            GUI.color = FeatureBodyPanelFillColor;
            GUI.DrawTexture(rect, BaseContent.WhiteTex);
            GUI.color = previousColor;
        }

        private static void DrawFeatureBodyPanelChrome(Rect panel, bool drawRainbowTop = true)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            const float thickness = 1f;
            Color previousColor = GUI.color;
            GUI.color = SettingsRowSeparatorColor;
            Texture2D tex = BaseContent.WhiteTex;
            GUI.DrawTexture(new Rect(panel.x, panel.yMax - thickness, panel.width, thickness), tex);
            float topSkip = drawRainbowTop ? thickness : 0f;
            float sideHeight = Mathf.Max(0f, panel.height - thickness - topSkip);
            GUI.DrawTexture(new Rect(panel.x, panel.y + topSkip, thickness, sideHeight), tex);
            GUI.DrawTexture(new Rect(panel.xMax - thickness, panel.y + topSkip, thickness, sideHeight), tex);
            GUI.color = previousColor;

            if (drawRainbowTop)
            {
                DrawGradientLine(new Rect(panel.x, panel.y, panel.width, thickness));
            }
        }

        /// <summary>
        /// Draws the rainbow line under a feature header.
        ///
        /// Рисует радужную линию под заголовком фичи.
        /// </summary>
        private static void DrawFeatureBlockRainbowTop(Listing_Standard listing, float fullWidth)
        {
            Rect lineRect = listing.GetRect(1f);
            lineRect.x = 0f;
            lineRect.width = fullWidth;
            DrawGradientLine(lineRect);
            listing.Gap(SettingsCheckboxRowGap);
        }

        private static void ApplyBodyContentInset(ref Rect row, float fullWidth)
        {
            if (bodyContentInset <= 0f)
            {
                return;
            }

            row.x = bodyContentInset;
            row.width = fullWidth - bodyContentInset * 2f;
        }

        private const float BodyNumericFieldWidthFraction = 0.25f;

        private static Rect CalcBodyNumericFieldRect(Rect row, Rect rightHalf, float fieldHeight)
        {
            float fieldWidth = rightHalf.width * BodyNumericFieldWidthFraction;
            return new Rect(
                rightHalf.xMax - fieldWidth,
                row.y + (row.height - fieldHeight) / 2f,
                fieldWidth,
                fieldHeight);
        }

        /// <summary>
        /// Body-row numeric float field (label left, TextFieldNumeric right) like idle work-search cooldown ticks.
        ///
        /// Числовое поле float в body: лейбл слева, TextFieldNumeric справа - как задержка idle work search.
        /// </summary>
        private static void DrawBodyContentNumericFloatRow(
            Listing_Standard listing,
            float fullWidth,
            string label,
            ref float value,
            ref string buffer,
            float min,
            float max,
            float defaultValue)
        {
            Rect row = listing.GetRect(SettingsCheckboxRowHeight);
            ApplyBodyContentInset(ref row, fullWidth);
            BlockDisabledSettingsRowInput(row, !bodyContentInteractive);
            Rect left = row.LeftHalf();
            Rect right = row.RightHalf();
            const float numericFieldHeight = 24f;
            Rect fieldRect = CalcBodyNumericFieldRect(row, right, numericFieldHeight);
            Text.Anchor = TextAnchor.MiddleLeft;
            DrawUnwrappedLabel(left, label);
            Text.Anchor = TextAnchor.UpperLeft;
            bool previousGuiEnabled = GUI.enabled;
            GUI.enabled = previousGuiEnabled && bodyContentInteractive;
            Widgets.TextFieldNumeric(fieldRect, ref value, ref buffer, min, max);
            GUI.enabled = previousGuiEnabled;
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            if (!Mathf.Approximately(value, defaultValue))
            {
                DrawNonDefaultTextUnderline(row.LeftHalf(), label, TextAnchor.MiddleLeft);
            }

            DrawDisabledSettingsRowVeil(row, !bodyContentInteractive);
        }

        /// <summary>
        /// Body-row numeric int field (label left, TextFieldNumeric right) like kebab limits slider max.
        ///
        /// Числовое поле в body: лейбл слева, TextFieldNumeric справа - как max ползунка в kebab limits.
        /// </summary>
        private static void DrawBodyContentNumericIntRow(
            Listing_Standard listing,
            float fullWidth,
            string label,
            ref int value,
            ref string buffer,
            int min,
            int max,
            int defaultValue,
            string tooltip = null,
            bool dependencyAvailable = true,
            bool forceVeil = false)
        {
            bool interactive = bodyContentInteractive && dependencyAvailable && !forceVeil;
            Rect row = listing.GetRect(SettingsCheckboxRowHeight);
            ApplyBodyContentInset(ref row, fullWidth);
            BlockDisabledSettingsRowInput(row, !interactive);
            Rect left = row.LeftHalf();
            Rect right = row.RightHalf();
            const float numericFieldHeight = 24f;
            Rect fieldRect = CalcBodyNumericFieldRect(row, right, numericFieldHeight);
            Text.Anchor = TextAnchor.MiddleLeft;
            DrawUnwrappedLabel(left, label);
            Text.Anchor = TextAnchor.UpperLeft;
            string tip = tooltip ?? string.Empty;
            if (!dependencyAvailable && bodyContentInteractive && !forceVeil)
            {
                string missingNote = "KebabTweaks.MissingDependenciesTooltip".Translate();
                tip = tip.NullOrEmpty() ? missingNote : missingNote + "\n\n" + tip;
            }

            if (!tip.NullOrEmpty())
            {
                TooltipHandler.TipRegion(row, tip);
            }

            bool previousGuiEnabled = GUI.enabled;
            GUI.enabled = previousGuiEnabled && interactive;
            Widgets.TextFieldNumeric(fieldRect, ref value, ref buffer, min, max);
            GUI.enabled = previousGuiEnabled;
            if (value < min)
            {
                value = min;
            }
            else if (value > max)
            {
                value = max;
            }

            if (value != defaultValue)
            {
                DrawNonDefaultTextUnderline(row.LeftHalf(), label, TextAnchor.MiddleLeft);
            }

            DrawDisabledSettingsRowVeil(row, !interactive);
        }

        /// <summary>
        /// Centered patch title with reset, enable, optional magnifier, and optional copy.
        /// A Fixes row aligns the title to the left. Yellow outline when a restart-required
        /// toggle is pending. The row is veiled once when it is not interactive.
        ///
        /// Центрированный заголовок патча со сбросом, enable, необязательной лупой и копированием.
        /// Строка на вкладке Фиксы выравнивает название влево. Жёлтая обводка, пока
        /// рестарт-переключатель не применён. Строка затемняется один раз, когда она неинтерактивна.
        /// </summary>
        private Rect DrawPatchEnableHeaderRow(
            Listing_Standard listing,
            string label,
            string tooltip,
            string supersededPackageId,
            ref bool value,
            bool appliedAtLoad,
            bool defaultEnabled,
            bool requiresRestart,
            Action resetAction,
            string errorTrace = null,
            int errorTraceTipId = 0,
            bool interactive = true,
            bool confirmEnable = false,
            int? relevancePercent = null,
            string researchLink = null,
            bool showCopyButton = false,
            bool showSearchButton = false,
            string headerSuffix = null,
            string headerSuffixTooltip = null,
            bool dependencyVeil = false,
            string trailingSuffix = null,
            Action confirmEnableAction = null,
            bool alignLeft = false)
        {
            Rect row = listing.GetRect(SettingsCheckboxRowHeight);
            DrawFeatureHeaderBackground(row);
            float controlY = row.y + (row.height - CheckboxControlSize) / 2f;
            Rect checkRect = new Rect(
                row.xMax - HeaderControlsRightInset - CheckboxControlSize,
                controlY,
                CheckboxControlSize,
                CheckboxControlSize);
            Rect resetRect = default(Rect);
            if (resetAction != null)
            {
                resetRect = new Rect(
                    checkRect.x - FeatureResetButtonGap - FeatureResetButtonWidth,
                    controlY,
                    FeatureResetButtonWidth,
                    CheckboxControlSize);
            }

            bool hasErrorTrace = !errorTrace.NullOrEmpty();
            int headerIconCount = 0;
            if (showCopyButton)
            {
                headerIconCount++;
            }

            if (showSearchButton)
            {
                headerIconCount++;
            }

            float iconCursorX = resetAction != null ? resetRect.x : checkRect.x;
            if (showCopyButton)
            {
                Rect copyRect = new Rect(
                    iconCursorX - FixErrorTraceUi.CopyButtonGap - FixErrorTraceUi.CopyButtonSize,
                    controlY,
                    FixErrorTraceUi.CopyButtonSize,
                    FixErrorTraceUi.CopyButtonSize);
                if (hasErrorTrace)
                {
                    NoteAlwaysInteractiveRect(copyRect);
                }

                FixErrorTraceUi.DrawHeaderIconButton(
                    copyRect,
                    TexButton.Copy,
                    errorTrace,
                    clickDisabled: !hasErrorTrace);
                iconCursorX = copyRect.x;
            }

            if (showSearchButton)
            {
                Rect searchRect = new Rect(
                    iconCursorX - FixErrorTraceUi.CopyButtonGap - FixErrorTraceUi.CopyButtonSize,
                    controlY,
                    FixErrorTraceUi.CopyButtonSize,
                    FixErrorTraceUi.CopyButtonSize);
                if (!researchLink.NullOrEmpty())
                {
                    NoteAlwaysInteractiveRect(searchRect);
                }

                FixErrorTraceUi.DrawHeaderIconButton(
                    searchRect,
                    FixErrorTraceUi.SearchIcon,
                    researchLink,
                    clickDisabled: researchLink.NullOrEmpty());
            }

            BlockDisabledSettingsRowInput(row, !interactive);

            bool supersededActive = SupersededStandaloneMods.IsActive(supersededPackageId);

            string tip = tooltip ?? string.Empty;
            if (dependencyVeil)
            {
                string missingNote = "KebabTweaks.MissingDependenciesTooltip".Translate();
                tip = tip.NullOrEmpty() ? missingNote : missingNote + "\n\n" + tip;
            }

            if (supersededActive)
            {
                if (!tip.NullOrEmpty())
                {
                    tip += "\n\n";
                }

                tip += "KebabTweaks.SupersededStandaloneTooltip".Translate();
            }
            else if (requiresRestart)
            {
                if (!tip.NullOrEmpty())
                {
                    tip += "\n\n";
                }

                tip += "KebabTweaks.RequiresRestartTooltip".Translate();
            }

            Rect labelRect;
            Rect suffixRect;
            DrawFeatureHeaderLabel(row, label, supersededActive, differsFromDefault: false,
                relevancePercent, out labelRect, out suffixRect, headerSuffix, trailingSuffix, alignLeft);
            bool overSuffix = suffixRect.width > 0.5f && Mouse.IsOver(suffixRect);

            Rect headerTipRect = row;
            float rightControlsWidth = HeaderControlsRightInset + CheckboxControlSize;
            if (resetAction != null)
            {
                rightControlsWidth += FeatureResetButtonGap + FeatureResetButtonWidth;
            }

            if (headerIconCount > 0)
            {
                rightControlsWidth += FixErrorTraceUi.HeaderIconsReservedWidth(headerIconCount);
            }

            headerTipRect.width -= rightControlsWidth;

            if (overSuffix)
            {
                Widgets.DrawHighlight(suffixRect);
                string suffixTip = headerSuffixTooltip.NullOrEmpty()
                    ? "KebabTweaks.RelevancePercentTooltip".Translate()
                    : headerSuffixTooltip;
                TooltipHandler.TipRegion(suffixRect, suffixTip);
            }
            else if (!tip.NullOrEmpty())
            {
                if (interactive && Mouse.IsOver(headerTipRect))
                {
                    Widgets.DrawHighlight(headerTipRect);
                }

                TooltipHandler.TipRegion(headerTipRect, tip);
            }

            DrawFeatureResetButton(resetRect, label, resetAction, interactive);

            bool displayed = value;
            Widgets.Checkbox(new Vector2(checkRect.x, checkRect.y), ref displayed, CheckboxControlSize,
                disabled: !interactive);
            if (interactive && displayed != value)
            {
                if (displayed && confirmEnable)
                {
                    Find.WindowStack.Add(new Dialog_MessageBox(
                        "KebabTweaks.EnableObsoleteFixesConfirm".Translate(),
                        "Confirm".Translate(),
                        () =>
                        {
                            if (confirmEnableAction != null)
                            {
                                confirmEnableAction();
                            }
                            else
                            {
                                EnableObsoleteFixes = true;
                            }

                            Write();
                        },
                        "Cancel".Translate(),
                        null,
                        "KebabTweaks.EnableObsoleteFixesConfirmTitle".Translate(),
                        buttonADestructive: true));
                }
                else
                {
                    value = displayed;
                    if (confirmEnable)
                    {
                        Write();
                    }
                }
            }

            if (value != defaultEnabled)
            {
                DrawNonDefaultTextUnderline(labelRect, label, TextAnchor.MiddleLeft);
            }

            // After restart Applied* matches Enable* - outline stays off until the player toggles again.
            // A superseded skip keeps Applied* aligned with Enable*, so no yellow outline then.
            if (!supersededActive && requiresRestart && value != appliedAtLoad)
            {
                DrawInnerBoxBorder(checkRect, 2f, RestartPendingOutlineColor);
            }

            DrawDisabledSettingsRowVeil(row, !interactive);
            listing.Gap(SettingsCheckboxRowGap);
            return row;
        }

        private static void DrawFeatureHeaderLabel(
            Rect row,
            string label,
            bool supersededActive,
            bool differsFromDefault)
        {
            Rect unusedLabel;
            Rect unusedSuffix;
            DrawFeatureHeaderLabel(row, label, supersededActive, differsFromDefault, null,
                out unusedLabel, out unusedSuffix);
        }

        /// <summary>
        /// Draws the patch title, then the relevance or package suffix, then an optional
        /// trailing suffix such as the 1.5-only mark. The title is centered unless alignLeft.
        /// The trailing piece has no suffix tooltip.
        ///
        /// Рисует заголовок, затем суффикс актуальности или package id, затем необязательный
        /// хвостовой суффикс, например метку «только 1.5». Заголовок по центру, если не alignLeft.
        /// У хвоста нет своего тултипа.
        /// </summary>
        private static void DrawFeatureHeaderLabel(
            Rect row,
            string label,
            bool supersededActive,
            bool differsFromDefault,
            int? relevancePercent,
            out Rect labelRect,
            out Rect suffixRect,
            string headerSuffix = null,
            string trailingSuffix = null,
            bool alignLeft = false)
        {
            string suffix = !headerSuffix.NullOrEmpty()
                ? headerSuffix
                : relevancePercent.HasValue
                    ? " (" + relevancePercent.Value.ToString() + "%)"
                    : string.Empty;
            bool tintRelevance = headerSuffix.NullOrEmpty() && relevancePercent.HasValue;
            string trailing = trailingSuffix ?? string.Empty;

            TextAnchor previousAnchor = Text.Anchor;
            Color previousColor = GUI.color;
            FontStyle previousStyle = Text.CurFontStyle.fontStyle;
            bool previousWrap = Text.WordWrap;
            Text.WordWrap = false;
            Text.Anchor = TextAnchor.MiddleLeft;
            if (supersededActive)
            {
                GUI.color = SupersededHeaderColor;
                Text.CurFontStyle.fontStyle = FontStyle.Bold;
            }

            Vector2 labelSize = CalcUnwrappedLabelSize(label);
            Vector2 suffixSize = suffix.NullOrEmpty() ? Vector2.zero : CalcUnwrappedLabelSize(suffix);
            Vector2 trailingSize = trailing.NullOrEmpty() ? Vector2.zero : CalcUnwrappedLabelSize(trailing);
            float cluster = labelSize.x + suffixSize.x + trailingSize.x;
            float startX = alignLeft
                ? row.x + 4f
                : row.x + (row.width - cluster) / 2f;
            labelRect = new Rect(startX, row.y, labelSize.x, row.height);
            suffixRect = suffix.NullOrEmpty()
                ? new Rect(startX + labelSize.x, row.y, 0f, row.height)
                : new Rect(startX + labelSize.x, row.y, suffixSize.x, row.height);
            Rect trailingRect = new Rect(startX + labelSize.x + suffixSize.x, row.y, trailingSize.x, row.height);

            Widgets.Label(labelRect, label);
            Text.CurFontStyle.fontStyle = previousStyle;
            GUI.color = previousColor;

            if (!suffix.NullOrEmpty())
            {
                if (tintRelevance)
                {
                    GUI.color = relevancePercent.GetValueOrDefault() > 0
                        ? RelevancePercentPositiveColor
                        : RelevancePercentZeroColor;
                }

                Widgets.Label(suffixRect, suffix);
                GUI.color = previousColor;
            }

            if (!trailing.NullOrEmpty())
            {
                Widgets.Label(trailingRect, trailing);
            }

            Text.WordWrap = previousWrap;
            Text.Anchor = previousAnchor;

            if (differsFromDefault)
            {
                DrawNonDefaultTextUnderline(labelRect, label, TextAnchor.MiddleLeft);
            }
        }

        /// <summary>
        /// Label size with word wrap off.
        ///
        /// Размер лейбла без переноса слов.
        /// </summary>
        private static Vector2 CalcUnwrappedLabelSize(string text)
        {
            bool previousWrap = Text.WordWrap;
            Text.WordWrap = false;
            Vector2 size = Text.CalcSize(text ?? string.Empty);
            Text.WordWrap = previousWrap;
            size.x = Mathf.Ceil(size.x) + UnwrappedLabelWidthPad;
            return size;
        }

        private static void DrawUnwrappedLabel(Rect rect, string text)
        {
            bool previousWrap = Text.WordWrap;
            Text.WordWrap = false;
            Widgets.Label(rect, text);
            Text.WordWrap = previousWrap;
        }

        private void DrawFeatureResetButton(Rect rect, string featureLabel, Action resetAction, bool interactive)
        {
            if (resetAction == null)
            {
                return;
            }

            bool previousGuiEnabled = GUI.enabled;
            GUI.enabled = previousGuiEnabled && interactive;
            bool clicked = Widgets.ButtonText(rect, "KebabTweaks.ResetFeature".Translate());
            GUI.enabled = previousGuiEnabled;
            if (!interactive || !clicked)
            {
                return;
            }

            Find.WindowStack.Add(new Dialog_MessageBox(
                "KebabTweaks.ResetFeatureConfirm".Translate(featureLabel.Named("FEATURE")),
                "Confirm".Translate(),
                () =>
                {
                    resetAction();
                    Write();
                },
                "Cancel".Translate(),
                null,
                "KebabTweaks.ResetFeature".Translate(),
                buttonADestructive: true));
        }

        private static void DrawSettingsCheckboxHeightSpacer(Listing_Standard listing)
        {
            listing.GetRect(SettingsCheckboxRowHeight);
        }

        /// <summary>
        /// Draws the shared search box under the three tabs. The rainbow line above is its top
        /// edge. It filters whichever tab is open.
        ///
        /// Рисует общее поле поиска под тремя вкладками. Радужная линия над ним - его верхний
        /// край. Оно фильтрует ту вкладку, которая открыта.
        /// </summary>
        private void DrawSettingsSearchRow(Rect row)
        {
            const float widgetHeight = 24f;
            const float pad = 4f;
            Rect widgetRect = new Rect(
                row.x + pad,
                row.y + (row.height - widgetHeight) / 2f,
                Mathf.Max(widgetHeight, row.width - pad * 2f),
                widgetHeight);
            string previous = NotificationsSearchWidget.filter.Text ?? string.Empty;
            NotificationsSearchWidget.OnGUI(widgetRect);
            string current = NotificationsSearchWidget.filter.Text ?? string.Empty;
            if (string.Equals(previous, current, StringComparison.Ordinal))
            {
                return;
            }

            settingsScrollPositionNotifications = Vector2.zero;
            settingsScrollPositionPatches = Vector2.zero;
            settingsScrollPositionFixes = Vector2.zero;
        }

        /// <summary>
        /// Gray left, right, and bottom edges of the search row. The rainbow line under the
        /// tabs is the top edge.
        ///
        /// Серые левый, правый и нижний края строки поиска. Радужная линия под вкладками -
        /// верхний край.
        /// </summary>
        static void DrawSearchRowFrame(Rect row)
        {
            if (Event.current.type != EventType.Repaint || row.width <= 1f || row.height <= 1f)
            {
                return;
            }

            const float thickness = 1f;
            Color previous = GUI.color;
            GUI.color = SettingsRowSeparatorColor;
            Texture2D tex = BaseContent.WhiteTex;
            GUI.DrawTexture(new Rect(row.x, row.y, thickness, row.height), tex);
            GUI.DrawTexture(new Rect(row.xMax - thickness, row.y, thickness, row.height), tex);
            GUI.DrawTexture(new Rect(row.x, row.yMax - thickness, row.width, thickness), tex);
            GUI.color = previous;
        }

        /// <summary>
        /// Resets every setting on the tab that is open.
        ///
        /// Сбрасывает все настройки вкладки, которая сейчас открыта.
        /// </summary>
        void ResetSelectedTab()
        {
            switch (selectedSettingsTab)
            {
                case SettingsTabKind.Patches:
                    ResetPatchesTab();
                    break;
                case SettingsTabKind.Fixes:
                    ResetFixesTab();
                    break;
                default:
                    ResetKebabSwitches();
                    break;
            }
        }

        void DrawTabResetButton(Rect row)
        {
            string label = selectedSettingsTab == SettingsTabKind.Patches
                ? "KebabTweaks.Tab.Patches".Translate()
                : selectedSettingsTab == SettingsTabKind.Fixes
                    ? "KebabTweaks.Tab.Fixes".Translate()
                    : "KebabTweaks.Tab.Notifications".Translate();
            Rect button = new Rect(
                row.xMax - HeaderControlsRightInset - FeatureResetButtonWidth + 6f,
                row.y + (row.height - CheckboxControlSize) / 2f,
                FeatureResetButtonWidth,
                CheckboxControlSize);
            DrawFeatureResetButton(button, label, ResetSelectedTab, true);
        }

        private static void DrawNotificationsSearchNoMatchesRow(Listing_Standard listing)
        {
            Rect row = listing.GetRect(SettingsCheckboxRowHeight);
            ApplyBodyContentInset(ref row, listing.ColumnWidth);
            BlockDisabledSettingsRowInput(row, !bodyContentInteractive);
            Text.Anchor = TextAnchor.MiddleLeft;
            DrawUnwrappedLabel(row, "KebabSwitches.Search.NoMatches".Translate());
            Text.Anchor = TextAnchor.UpperLeft;
            DrawDisabledSettingsRowVeil(row, !bodyContentInteractive);
            listing.Gap(SettingsCheckboxRowGap);
        }

        private static bool NotificationsSearchMatches(SuppressibleScreenMessageEntry entry)
        {
            if (!NotificationsSearchQueryActive())
            {
                return true;
            }

            return NotificationSearchTexts.Matches(entry, NotificationsSearchWidget.filter.Text);
        }

        private static bool NotificationsSearchMatches(SuppressibleLetterEntry entry)
        {
            if (!NotificationsSearchQueryActive())
            {
                return true;
            }

            return NotificationSearchTexts.Matches(entry, NotificationsSearchWidget.filter.Text);
        }

        private static bool NotificationsSearchMatches(SuppressibleAlertEntry entry)
        {
            if (!NotificationsSearchQueryActive())
            {
                return true;
            }

            return NotificationSearchTexts.Matches(entry, NotificationsSearchWidget.filter.Text);
        }

        private static bool NotificationsSearchMatches(ToolNeedEntry entry)
        {
            if (!NotificationsSearchQueryActive())
            {
                return true;
            }

            return NotificationSearchTexts.Matches(entry, NotificationsSearchWidget.filter.Text);
        }

        private void DrawToolNeedRows(Listing_Standard listing, float fullWidth, bool headerMatch)
        {
            for (int i = 0; i < ToolNeedIgnore.All.Length; i++)
            {
                ToolNeedEntry entry = ToolNeedIgnore.All[i];
                if (!headerMatch && !NotificationsSearchMatches(entry))
                {
                    continue;
                }

                bool value = entry.IsSuppressEnabled;
                bool rowAvailable = NotificationDependency.IsToolRowAvailable(entry);
                DrawSettingsCheckboxRow(
                    listing,
                    entry.CheckboxLabel,
                    ref value,
                    false,
                    "KebabSwitches.ToolNeed.Tooltip".Translate(),
                    rowAvailable);
                if (rowAvailable)
                {
                    entry.SetSuppressEnabled(value);
                }
                DrawSettingsRowSeparator(listing, fullWidth);
            }
        }

        private static bool NotificationsSearchQueryActive()
        {
            QuickSearchFilter filter = NotificationsSearchWidget.filter;
            return filter != null && filter.Active;
        }

        /// <summary>
        /// True while Patches or Fixes is open and the shared search box has text.
        ///
        /// Истина, пока открыты Патчи или Фиксы и в общем поле поиска есть текст.
        /// </summary>
        bool FeatureListSearchActive()
        {
            return NotificationsSearchQueryActive()
                && (selectedSettingsTab == SettingsTabKind.Patches
                    || selectedSettingsTab == SettingsTabKind.Fixes);
        }

        /// <summary>
        /// A patch or fix row stays when the query is empty, or when the query is inside its
        /// title, tooltip, or any of its setting labels, in English or Russian. One hit shows
        /// the whole row. While measuring the Obsolete section, a hit is counted and nothing is drawn.
        ///
        /// Строка патча или фикса остаётся, если запрос пуст, или если он входит в название,
        /// тултип или подпись любой его настройки, по-английски или по-русски. Одно попадание
        /// показывает всю строку. При замере раздела Устаревшие попадание считается, ничего не рисуется.
        /// </summary>
        bool FeatureListSearchAllows(string titleKey, string liveTooltip, string[] extraSearchKeys)
        {
            if (!FeatureListSearchActive())
            {
                return true;
            }

            bool allow = drawingObsoleteSection && ObsoleteSectionWordMatch();
            if (!allow)
            {
                allow = FeatureSearchHits(titleKey, liveTooltip, extraSearchKeys);
            }

            if (featureSearchCollecting)
            {
                if (allow)
                {
                    featureSearchHitsWhileCollecting++;
                }

                return false;
            }

            return allow;
        }

        static bool ObsoleteSectionWordMatch()
        {
            return NotificationsSearchHaystackMatches(
                NotificationSearchTexts.ForKeyed("KebabTweaks.ObsoleteFixes"));
        }

        static bool FeatureSearchHits(string titleKey, string liveTooltip, string[] extraSearchKeys)
        {
            if (!titleKey.NullOrEmpty()
                && NotificationsSearchHaystackMatches(NotificationSearchTexts.ForKeyed(titleKey)))
            {
                return true;
            }

            if (!liveTooltip.NullOrEmpty()
                && (NotificationsSearchHaystackMatches(liveTooltip)
                    || NotificationsSearchHaystackMatches(
                        NotificationSearchTexts.ForKeyed(titleKey + ".Tooltip"))))
            {
                return true;
            }

            if (extraSearchKeys == null)
            {
                return false;
            }

            for (int i = 0; i < extraSearchKeys.Length; i++)
            {
                if (NotificationsSearchHaystackMatches(NotificationSearchTexts.ForKeyed(extraSearchKeys[i])))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Draws the Obsolete header only when the section word matches or some leftover row matches.
        ///
        /// Рисует заголовок Устаревшие, только если совпало слово раздела или какая-то строка под ним.
        /// </summary>
        bool DrawObsoleteSectionIfSearched(Action drawChildren)
        {
            bool search = FeatureListSearchActive();
            if (search && !ObsoleteSectionWordMatch())
            {
                featureSearchCollecting = true;
                featureSearchHitsWhileCollecting = 0;
                drawingObsoleteSection = true;
                drawChildren();
                drawingObsoleteSection = false;
                featureSearchCollecting = false;
                if (featureSearchHitsWhileCollecting == 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool NotificationsSearchHaystackMatches(string haystack)
        {
            return !haystack.NullOrEmpty() && NotificationsSearchWidget.filter.Matches(haystack);
        }

        private static int CountMatchingScreenMessages()
        {
            int count = 0;
            for (int i = 0; i < SuppressibleScreenMessages.All.Length; i++)
            {
                if (NotificationsSearchMatches(SuppressibleScreenMessages.All[i]))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountMatchingLetters()
        {
            int count = 0;
            for (int i = 0; i < SuppressibleLetters.All.Length; i++)
            {
                if (NotificationsSearchMatches(SuppressibleLetters.All[i]))
                {
                    count++;
                }
            }

            return count;
        }

        private static int CountMatchingAlerts()
        {
            int count = 0;
            for (int i = 0; i < SuppressibleAlerts.All.Length; i++)
            {
                if (NotificationsSearchMatches(SuppressibleAlerts.All[i]))
                {
                    count++;
                }
            }

            for (int i = 0; i < ToolNeedIgnore.All.Length; i++)
            {
                if (NotificationsSearchMatches(ToolNeedIgnore.All[i]))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// Centered feed title with a checkbox on the right. The checkbox does not move the title.
        /// Tooltip stays active when the row cannot be toggled.
        ///
        /// Центрированный заголовок ленты с чекбоксом справа. Чекбокс не сдвигает заголовок.
        /// Тултип работает, когда строку нельзя переключить.
        /// </summary>
        private static void DrawSettingsSectionHeader(
            Listing_Standard listing,
            string label,
            ref bool value,
            string tooltip,
            bool dependencyAvailable = true)
        {
            bool interactive = bodyContentInteractive && dependencyAvailable;
            Rect row = listing.GetRect(SettingsSectionHeaderHeight);
            float controlY = row.y + (row.height - CheckboxControlSize) / 2f;
            Rect checkRect = new Rect(
                row.xMax - HeaderControlsRightInset - CheckboxControlSize,
                controlY,
                CheckboxControlSize,
                CheckboxControlSize);
            Text.Anchor = TextAnchor.MiddleCenter;
            DrawUnwrappedLabel(row, label);
            Text.Anchor = TextAnchor.UpperLeft;
            string tip = tooltip ?? string.Empty;
            if (!dependencyAvailable && bodyContentInteractive)
            {
                string missingNote = "KebabTweaks.MissingDependenciesTooltip".Translate();
                tip = tip.NullOrEmpty() ? missingNote : missingNote + "\n\n" + tip;
            }

            if (!tip.NullOrEmpty())
            {
                if (interactive && Mouse.IsOver(row))
                {
                    Widgets.DrawHighlight(row);
                }

                TooltipHandler.TipRegion(row, tip);
            }

            BlockDisabledSettingsRowInput(row, !interactive);
            bool displayed = value;
            Widgets.Checkbox(new Vector2(checkRect.x, checkRect.y), ref displayed, CheckboxControlSize,
                disabled: !interactive);
            if (interactive && displayed != value)
            {
                value = displayed;
            }

            DrawDisabledSettingsRowVeil(row, !interactive);
            listing.Gap(SettingsCheckboxRowGap);
        }

        /// <summary>
        /// Draws the feature header background.
        ///
        /// Рисует фон заголовка фичи.
        /// </summary>
        private static void DrawFeatureHeaderBackground(Rect row)
        {
            if (Event.current.type != EventType.Repaint || row.height <= 0.5f)
            {
                return;
            }

            Color previous = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(row, GetFeatureHeaderAlphaGradientTex());
            GUI.color = previous;
        }

        private static Texture2D GetFeatureHeaderAlphaGradientTex()
        {
            if (featureHeaderAlphaGradientTex != null)
            {
                return featureHeaderAlphaGradientTex;
            }

            const int height = 128;
            Texture2D tex = new Texture2D(1, height, TextureFormat.ARGB32, mipChain: false)
            {
                name = "KebabTweaks.FeatureHeaderAlphaGradient",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
            };

            // Unity Texture2D (0,0) is bottom-left; GUI.DrawTexture maps that to the bottom of the rect.
            Color bottom = SettingsTabFillColor;
            Color[] pixels = new Color[height];
            for (int y = 0; y < height; y++)
            {
                float tFromBottom = height <= 1 ? 0f : (float)y / (height - 1);
                float alpha = Mathf.Lerp(bottom.a, 0f, tFromBottom);
                pixels[y] = new Color(bottom.r, bottom.g, bottom.b, alpha);
            }

            tex.SetPixels(pixels);
            tex.Apply(updateMipmaps: false, makeNoLongerReadable: true);
            featureHeaderAlphaGradientTex = tex;
            return featureHeaderAlphaGradientTex;
        }

        private static void DrawSettingsRowSeparator(Listing_Standard listing, float fullWidth)
        {
            Rect lineRect = listing.GetRect(1f);
            lineRect.x = 0f;
            lineRect.width = fullWidth;
            if (Event.current.type == EventType.Repaint)
            {
                Color previousColor = GUI.color;
                GUI.color = SettingsRowSeparatorColor;
                GUI.DrawTexture(lineRect, BaseContent.WhiteTex);
                GUI.color = previousColor;
            }
        }

        private static void DrawGradientLine(Rect rect)
        {
            if (Event.current.type != EventType.Repaint || BlockSeparatorGradientColors.Length == 0)
            {
                return;
            }

            const float step = 2f;
            Color previous = GUI.color;
            for (float x = rect.xMin; x < rect.xMax; x += step)
            {
                float t = Mathf.InverseLerp(rect.xMin, rect.xMax, x);
                GUI.color = SampleGradientColor(t);
                GUI.DrawTexture(new Rect(x, rect.yMin, Mathf.Min(step, rect.xMax - x), rect.height),
                    BaseContent.WhiteTex);
            }

            GUI.color = previous;
        }

        private static Color SampleGradientColor(float position)
        {
            position = Mathf.Clamp01(position);
            if (BlockSeparatorGradientColors.Length <= 1)
            {
                return BlockSeparatorGradientColors[0];
            }

            float scaled = position * (BlockSeparatorGradientColors.Length - 1);
            int left = Mathf.FloorToInt(scaled);
            int right = Mathf.Min(left + 1, BlockSeparatorGradientColors.Length - 1);
            return Color.Lerp(BlockSeparatorGradientColors[left], BlockSeparatorGradientColors[right], scaled - left);
        }

        private static float CalcCheckboxRowHeight(Listing_Standard listing, string label)
        {
            float rowWidth = listing.ColumnWidth;
            if (bodyContentInset > 0f)
            {
                rowWidth -= bodyContentInset * 2f;
            }

            float labelWidth = Mathf.Max(10f, rowWidth - CheckboxControlSize - 6f);
            return Mathf.Max(SettingsCheckboxRowHeight, Text.CalcHeight(label, labelWidth));
        }

        private static void DrawSettingsCheckboxRow(
            Listing_Standard listing,
            string label,
            ref bool value,
            bool defaultValue,
            string tooltip = null,
            bool dependencyAvailable = true)
        {
            bool interactive = bodyContentInteractive && dependencyAvailable;
            Rect row = listing.GetRect(CalcCheckboxRowHeight(listing, label));
            ApplyBodyContentInset(ref row, listing.ColumnWidth);
            BlockDisabledSettingsRowInput(row, !interactive);
            string tip = tooltip ?? string.Empty;
            if (!dependencyAvailable && bodyContentInteractive)
            {
                string missingNote = "KebabTweaks.MissingDependenciesTooltip".Translate();
                tip = tip.NullOrEmpty() ? missingNote : missingNote + "\n\n" + tip;
            }

            if (!tip.NullOrEmpty())
            {
                if (interactive && Mouse.IsOver(row))
                {
                    Widgets.DrawHighlight(row);
                }

                TooltipHandler.TipRegion(row, tip);
            }

            bool shown = value;
            Widgets.CheckboxLabeled(row, label, ref shown, disabled: !interactive);
            if (interactive)
            {
                value = shown;
            }

            if (value != defaultValue)
            {
                DrawNonDefaultTextUnderline(row, label, TextAnchor.MiddleLeft);
            }

            DrawDisabledSettingsRowVeil(row, !interactive);
            listing.Gap(SettingsCheckboxRowGap);
        }

        private void DrawStartingCorpseMarkModeRow(Listing_Standard listing)
        {
            const float controlSize = 24f;
            const float digitGap = 4f;
            const int controlCount = 3;
            float controlsWidth = controlCount * controlSize + (controlCount - 1) * digitGap;
            bool interactive = bodyContentInteractive;

            Rect row = listing.GetRect(SettingsCheckboxRowHeight);
            ApplyBodyContentInset(ref row, listing.ColumnWidth);
            BlockDisabledSettingsRowInput(row, !interactive);

            Rect labelRect = row;
            labelRect.width = Mathf.Max(0f, row.width - controlsWidth);
            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.MiddleLeft;
            Widgets.Label(labelRect, "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode".Translate());
            Text.Anchor = previousAnchor;
            if (StartingCorpseMarkMode != DefaultStartingCorpseMarkMode)
            {
                DrawNonDefaultTextUnderline(labelRect,
                    "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode".Translate(),
                    TextAnchor.MiddleLeft);
            }

            float controlY = row.y + (row.height - controlSize) / 2f;
            float x = row.xMax - controlSize;
            Rect crossRect = new Rect(x, controlY, controlSize, controlSize);
            TooltipHandler.TipRegion(crossRect,
                "KebabTweaks.Patch.StartingCorpsesNoHaul.ModeX.Tooltip".Translate());
            if (interactive && Widgets.ButtonImage(crossRect, Widgets.CheckboxOffTex))
            {
                StartingCorpseMarkMode = 0;
            }
            else if (!interactive)
            {
                GUI.DrawTexture(crossRect, Widgets.CheckboxOffTex);
            }

            x -= digitGap + controlSize;
            DrawStartingCorpseMarkModeDigit(new Rect(x, controlY, controlSize, controlSize), 2, interactive);
            x -= digitGap + controlSize;
            DrawStartingCorpseMarkModeDigit(new Rect(x, controlY, controlSize, controlSize), 1, interactive);

            DrawDisabledSettingsRowVeil(row, !interactive);
            listing.Gap(SettingsCheckboxRowGap);
        }

        private static void DrawStartingCorpseMarkModeDigit(Rect rect, int mode, bool interactive)
        {
            string tooltipKey = mode == 1
                ? "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode1.Tooltip"
                : "KebabTweaks.Patch.StartingCorpsesNoHaul.Mode2.Tooltip";
            TooltipHandler.TipRegion(rect, tooltipKey.Translate());
            if (interactive && Mouse.IsOver(rect))
            {
                Widgets.DrawHighlight(rect);
            }

            if (interactive && Widgets.ButtonInvisible(rect))
            {
                StartingCorpseMarkMode = mode;
            }

            bool active = StartingCorpseMarkMode == mode;
            if (active)
            {
                DrawInnerBoxBorder(rect, 2f, ModeDigitActiveColor);
            }

            Color digitColor = StartingCorpseMarkMode == 0
                ? ModeDigitDisabledColor
                : active ? ModeDigitActiveColor : ModeDigitInactiveColor;

            GameFont previousFont = Text.Font;
            TextAnchor previousAnchor = Text.Anchor;
            Color previousColor = GUI.color;
            Text.Font = GameFont.Medium;
            GUIStyle labelStyle = new GUIStyle(Text.CurFontStyle)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold
            };
            GUI.color = digitColor;
            GUI.Label(rect, mode.ToString(), labelStyle);
            GUI.color = previousColor;
            Text.Anchor = previousAnchor;
            Text.Font = previousFont;
        }

        /// <summary>
        /// Enable-logging checkbox: turning ON opens a confirm dialog (like feature reset); OFF is immediate.
        ///
        /// Чекбокс «Включить логирование»: включение - через confirm; выключение - без диалога.
        /// </summary>
        private void DrawSettingsEnableLoggingCheckboxRow(
            Listing_Standard listing,
            string label,
            Func<bool> getValue,
            Action<bool> setValue,
            string featureTooltip = null)
        {
            Rect row = listing.GetRect(CalcCheckboxRowHeight(listing, label));
            ApplyBodyContentInset(ref row, listing.ColumnWidth);
            BlockDisabledSettingsRowInput(row, !bodyContentInteractive);
            if (!featureTooltip.NullOrEmpty())
            {
                if (bodyContentInteractive && Mouse.IsOver(row))
                {
                    Widgets.DrawHighlight(row);
                }

                TooltipHandler.TipRegion(row, featureTooltip);
            }

            bool value = getValue();
            bool previous = value;
            Widgets.CheckboxLabeled(row, label, ref value, disabled: !bodyContentInteractive);
            if (!bodyContentInteractive)
            {
                if (getValue())
                {
                    DrawNonDefaultTextUnderline(row, label, TextAnchor.MiddleLeft);
                }

                DrawDisabledSettingsRowVeil(row, true);
                listing.Gap(SettingsCheckboxRowGap);
                return;
            }

            if (!previous && value)
            {
                value = false;
                string body = "KebabTweaks.EnableLoggingConfirm".Translate();
                if (!featureTooltip.NullOrEmpty())
                {
                    body += "\n\n" + featureTooltip;
                }

                Find.WindowStack.Add(new Dialog_MessageBox(
                    body,
                    "Confirm".Translate(),
                    () =>
                    {
                        setValue(true);
                        Write();
                    },
                    "Cancel".Translate(),
                    null,
                    "KebabTweaks.EnableLoggingConfirmTitle".Translate()));
            }
            else if (value != previous)
            {
                setValue(value);
            }

            if (getValue())
            {
                DrawNonDefaultTextUnderline(row, label, TextAnchor.MiddleLeft);
            }

            listing.Gap(SettingsCheckboxRowGap);
        }

        static readonly List<Rect> alwaysInteractiveRects = new List<Rect>();

        /// <summary>
        /// Drops magnifier and copy rects from the previous Repaint before this one records new ones.
        ///
        /// Сбрасывает прямоугольники лупы и копирования с прошлого Repaint перед записью новых.
        /// </summary>
        private static void ClearAlwaysInteractiveRects()
        {
            if (Event.current.type == EventType.Repaint)
            {
                alwaysInteractiveRects.Clear();
            }
        }

        /// <summary>
        /// Remembers a magnifier or copy rect. Those buttons stay clickable under a veil.
        ///
        /// Запоминает прямоугольник лупы или копирования. Эти кнопки остаются кликабельными под пеленой.
        /// </summary>
        private static void NoteAlwaysInteractiveRect(Rect rect)
        {
            if (Event.current.type != EventType.Repaint || rect.width <= 0.5f || rect.height <= 0.5f)
            {
                return;
            }

            alwaysInteractiveRects.Add(rect);
        }

        static bool MouseOverAlwaysInteractiveRect()
        {
            for (int i = 0; i < alwaysInteractiveRects.Count; i++)
            {
                if (Mouse.IsOver(alwaysInteractiveRects[i]))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Veil and input block are one contract: a veiled rect does not take clicks, and a
        /// non-interactive rect is veiled. Only MouseDown, MouseUp, and MouseDrag are consumed,
        /// so TipRegion tooltips still work. Magnifier and copy rects noted on Repaint stay clickable.
        /// CheckboxLabeled still toggles after the event is used, so a veiled checkbox is also drawn disabled.
        ///
        /// Затемнение и блок ввода - одна связка: затемнённый прямоугольник не принимает клики,
        /// а невосприимчивый прямоугольник затемнён. Поглощаются только MouseDown, MouseUp и
        /// MouseDrag, поэтому тултипы TipRegion работают. Прямоугольники лупы и копирования,
        /// отмеченные на Repaint, остаются кликабельными.
        /// CheckboxLabeled после поглощения события всё равно переключается, поэтому затемнённый чекбокс рисуется недоступным.
        /// </summary>
        private static void BlockDisabledSettingsRowInput(Rect row, bool disabled)
        {
            if (!disabled || !Mouse.IsOver(row) || MouseOverAlwaysInteractiveRect())
            {
                return;
            }

            Event current = Event.current;
            if (current.type == EventType.MouseDown || current.type == EventType.MouseUp ||
                current.type == EventType.MouseDrag)
            {
                current.Use();
            }
        }

        /// <summary>
        /// Visual half of the veil and input-block contract. Does not consume mouse events.
        ///
        /// Визуальная половина связки затемнения и блока ввода. События мыши не поглощает.
        /// </summary>
        private static void DrawDisabledSettingsRowVeil(Rect row, bool disabled)
        {
            if (!disabled || Event.current.type != EventType.Repaint)
            {
                return;
            }

            Color previous = GUI.color;
            GUI.color = SettingsDisabledVeilColor;
            GUI.DrawTexture(row, BaseContent.WhiteTex);
            GUI.color = previous;
        }

        /// <summary>
        /// Light-blue underline under a setting label when the value differs from default.
        ///
        /// Голубая линия под текстом настройки, если значение отличается от дефолта.
        /// </summary>
        private static void DrawNonDefaultTextUnderline(Rect row, string text, TextAnchor anchor)
        {
            if (Event.current.type != EventType.Repaint || text.NullOrEmpty())
            {
                return;
            }

            Vector2 size = CalcUnwrappedLabelSize(text);
            float x;
            if (anchor == TextAnchor.MiddleCenter || anchor == TextAnchor.UpperCenter ||
                anchor == TextAnchor.LowerCenter)
            {
                x = row.x + (row.width - size.x) / 2f;
            }
            else
            {
                x = row.x;
            }

            float y = row.yMax - NonDefaultUnderlineThickness - 3f;
            Color previous = GUI.color;
            GUI.color = NonDefaultUnderlineColor;
            GUI.DrawTexture(new Rect(x, y, size.x, NonDefaultUnderlineThickness), BaseContent.WhiteTex);
            GUI.color = previous;
        }

        private static void DrawInnerBoxBorder(Rect rect, float thickness, Color color)
        {
            if (Event.current.type != EventType.Repaint)
            {
                return;
            }

            Color previousColor = GUI.color;
            GUI.color = color;
            Texture2D tex = BaseContent.WhiteTex;
            GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, thickness), tex);
            GUI.DrawTexture(new Rect(rect.x, rect.yMax - thickness, rect.width, thickness), tex);
            float innerHeight = rect.height - thickness * 2f;
            GUI.DrawTexture(new Rect(rect.x, rect.y + thickness, thickness, innerHeight), tex);
            GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.y + thickness, thickness, innerHeight), tex);
            GUI.color = previousColor;
        }

        public void ResetAllToDefaults()
        {
            ResetKebabSwitches();
            ResetPatchesTab();
            ResetFixesTab();
            WorkTabSearchFeatures.ResetExtraPagesForEverySave();
            Write();
        }

        /// <summary>
        /// Restores every Patches-tab setting to its default.
        ///
        /// Возвращает все настройки вкладки Патчи к значениям по умолчанию.
        /// </summary>
        static void ResetPatchesTab()
        {
            ResetGrowerCutTrees();
            ResetLowTpsPawnDump();
            ResetIdleWorkSearchCooldown();
            ResetAllowedAreaLock();
            ResetParanoidPerfectionist();
            ResetDrillLimitPatch();
            ResetStartingCorpsesNoHaul();
            ResetApparelPolicyLoadFix();
            ResetBillRenamePrefill();
            ResetNumbersLoadDefaultFallback();
            ResetAndroidEnlightenFix();
            ResetArchitectSearchResearchPatch();
            ResetMonumentMaterialOnMapPatch();
            ResetOverlayMaskFlammability();
            ResetDevCompleteBill();
            ResetPetsSleepWithColonists();
            ResetCaravanCommonSense();
            ResetWorkTabSearch();
            ResetKebabStyleModSettings();
            ResetObsoletePatches();
            ResetWikiRimCompat();
            ResetCombatExtendedCompat();
        }

        /// <summary>
        /// Restores every Fixes-tab setting to its default.
        ///
        /// Возвращает все настройки вкладки Фиксы к значениям по умолчанию.
        /// </summary>
        static void ResetFixesTab()
        {
            ResetCatCrazyTime();
            ResetCatFloorSleep();
            ResetCeRunForCoverDestFix();
            ResetCeProjectileNullSoundFix();
            ResetCeExtendedLoadoutMedicineLabelFix();
            ResetArmorRacksAssignFix();
            ResetStorageSettingsAllowedToAcceptFix();
            ResetSaveSettingsLoadFix();
            ResetFishTableTypeListFix();
            ResetGetActiveRitualsFix();
            ResetIdleErrorWanderFix();
            ResetHospitalityGuestApparelOptimizeFix();
            ResetPtgMedicalCare();
            ResetSeedsPleaseSowFix();
            ResetTakeFromMending();
            ResetTradeCaravanLordFix();
            ResetTraderCaravanStayFix();
            ResetRatkinMercenaryAgeFix();
            ResetCompressibleOverlapFix();
            ResetAllowToolHaulUrgentlyNreFix();
            ResetDubsAnalyzerBeginUpdateFix();
            ResetDebugLogSplitterDragFix();
            ResetNeanderthalChiefLeaderFix();
            ResetDominantIngredientStuffFix();
            ResetStartingPawnChildAgeFix();
            ResetStartingPawnNameFix();
            ResetObsoleteFixes();
            ResetMapPreviewRngBaselineFix();
            ResetUnifiedXmlPathFix();
            ResetMainMenuBgFitFix();
            ResetToggleableReadoutsGuiFix();
            ResetRimatomicsGuidancePanelFix();
            ResetUfFillExtraIngredientsFix();
            ResetBurnWeaponBillFix();
            ResetBreachAxeWorkAmountFix();
            ResetRawFungusBillFix();
            ResetAnomalyEspFleeFix();
            ResetStratumSolarRoofEnergyTabFix();
            ResetArchitectInfoBoxFpsFix();
            ResetRimatomicsHelFpsFix();
            ResetDiseaseComplicationFix();
            ResetTraitGainFix();
            ResetSoldPawnExitGoodwillFix();
            ResetFactionBombardmentOneSideFix();
            ResetTurretUndraftLastShotFix();
            ResetHugsLibLogPathFix();
            ResetWikiRimRecipeCountFix();
            ResetTerrainUnderBuildingsFix();
            ResetHandlerFoodDropFix();
            ResetRoofDamageAndFireFix();
            ResetCraftableArmorsResearchFix();
            ResetSkyfallerOpenLandingRoofFix();
            ResetLoggingWoodLeaveFix();
            ResetThickRoofRepairFix();
            ResetPrisonerCaravanWeaponFix();
            ResetFishingBaitPickupFix();
            ResetLocksPetDoorFix();
            ResetFormingCaravanDoorFix();
            ResetCellDoorFix();
            ResetDevToolbarIconFix();
            ResetRenameEverythingSettingsSaveFix();
            ResetCommunicableDiseasesSettingsSave();
        }

        private static void ResetKebabSwitches()
        {
            KebabSwitchesEnableLogging = false;
            AddWildPredatorsNearbyMessage = true;
            NotificationsSearchWidget.Reset();
            SuppressFilledMapMessage = false;
            SuppressGaveBirthMessage = false;
            SuppressAnimalIsPregnantMessage = false;
            SuppressMiscarriedStarvationMessage = false;
            SuppressMiscarriedPoorHealthMessage = false;
            SuppressSeasonBegunMessage = false;
            SuppressBillCompleteMessage = false;
            SuppressFullyHealedMessage = false;
            SuppressSocialFightMessage = false;
            SuppressShipChunkDropMessage = false;
            SuppressStruckMineableMessage = false;
            SuppressBedLostAssignmentMessage = false;
            SuppressBedDestroyedMessage = false;
            SuppressSleepingPawnsWokenUpMessage = false;
            SuppressNoLongerSocialFightingMessage = false;
            SuppressNoLongerTargetedInsultMessage = false;
            SuppressInsultingSpreeEndedMessage = false;
            SuppressTargetedInsultStreamEndedMessage = false;
            SuppressFoodBingeEndedMessage = false;
            SuppressNoLongerBingingOnDrugMessage = false;
            SuppressBerserkEndedMessage = false;
            SuppressFireStartingEndedMessage = false;
            SuppressJailbreakerEndedMessage = false;
            SuppressSlaughtererEndedMessage = false;
            SuppressMurderousRageEndedMessage = false;
            SuppressGiveUpReturnedMessage = false;
            SuppressTantrumEndedMessage = false;
            SuppressRedirectedAngerMessage = false;
            SuppressSadisticRageEndedMessage = false;
            SuppressCorpseObsessionEndedMessage = false;
            SuppressWanderSadEndedMessage = false;
            SuppressHideInRoomEndedMessage = false;
            SuppressPsychoticWanderEndedMessage = false;
            SuppressConfusedEndedMessage = false;
            SuppressPanicFleeEndedMessage = false;
            SuppressManhunterEndedMessage = false;
            SuppressNewBondRelationMessage = false;
            SuppressNewBondRelationNewNameMessage = false;
            SuppressFoodPoisoningMessage = false;
            SuppressRoamerLeavingMessage = false;
            SuppressHiveReproducedMessage = false;
            SuppressTraderCaravanLeavingMessage = false;
            SuppressTraderCaravanDismissedMessage = false;
            SuppressCompSpawnerSpawnedItemMessage = false;
            SuppressFishCaughtInTrap = false;
            SuppressPlantDiedOfCold = false;
            SuppressPlantDiedOfRotUnharvested = false;
            SuppressPlantDiedOfRotLight = false;
            SuppressPlantDiedOfRot = false;
            SuppressPlantDiedOfPoison = false;
            SuppressPlantDiedOfBlight = false;
            SuppressPlantDiedOfPollution = false;
            SuppressPlantDiedOfNoPollution = false;
            SuppressPlantDiedOfRotPollutedTerrain = false;
#if RIMWORLD_1_6
            SuppressPlantDiedOfVacuum = false;
            SuppressEspInjuredMessage = false;
#endif
            SuppressMinifiedTreeDied = false;
            SuppressRottedAwayInStorage = false;
            SuppressDeterioratedAway = false;
            SuppressWornApparelDeterioratedAway = false;
            EnsureSuppressLetterIds();
            SuppressLetterIds.Clear();
            EnsureSuppressAlertIds();
            SuppressAlertIds.Clear();
        }

        private static void ResetCatCrazyTime()
        {
            EnableCatCrazyTime = !FixSymptomProbe.IsCatCrazyTimeLeftover();
        }

        private static void ResetCatFloorSleep()
        {
            EnableCatFloorSleep = true;
        }

        private static void ResetCeRunForCoverDestFix()
        {
            EnableCeRunForCoverDestFix = true;
        }

        private static void ResetCeProjectileNullSoundFix()
        {
            EnableCeProjectileNullSoundFix = true;
        }

        private static void ResetCeExtendedLoadoutMedicineLabelFix()
        {
            EnableCeExtendedLoadoutMedicineLabelFix = true;
        }

        private static void ResetArmorRacksAssignFix()
        {
            EnableArmorRacksAssignFix = !FixSymptomProbe.IsArmorRacksAssignFixLeftover();
        }

        private static void ResetStorageSettingsAllowedToAcceptFix()
        {
            EnableStorageSettingsAllowedToAcceptFix = true;
        }

        private static void ResetFishTableTypeListFix()
        {
            EnableFishTableTypeListFix = !FixSymptomProbe.IsFishTableTypeListFixLeftover();
        }

        private static void ResetGetActiveRitualsFix()
        {
            EnableGetActiveRitualsFix = true;
        }

        private static void ResetGrowerCutTrees()
        {
            EnableGrowerCutTrees = !FixSymptomProbe.IsGrowerCutTreesPatchLeftover();
        }

        private static void ResetIdleErrorWanderFix()
        {
            EnableIdleErrorWanderFix = true;
        }

        private static void ResetHospitalityGuestApparelOptimizeFix()
        {
            EnableHospitalityGuestApparelOptimizeFix = true;
        }

        private static void ResetLowTpsPawnDump()
        {
            EnableLowTpsPawnDump = false;
            LowTpsEnableLogging = false;
            LowTpsColonistsOnly = false;
            LowTpsSkipWhenPaused = false;
            LowTpsThreshold = DefaultLowTpsThreshold;
            LowTpsLogCooldownSeconds = DefaultLowTpsLogCooldownSeconds;
            LowTpsThreshold_Buffer = null;
            LowTpsLogCooldownSeconds_Buffer = null;
        }

        private static void ResetParanoidPerfectionist()
        {
            EnableParanoidPerfectionist = false;
            ParanoidCatchCritical = true;
            ParanoidCatchAnyError = false;
        }

        private static void ResetIdleWorkSearchCooldown()
        {
            EnableIdleWorkSearchCooldown = true;
            IdleWorkSearchCooldownEnableLogging = false;
            IdleWorkSearchCooldownTicks = DefaultIdleWorkSearchCooldownTicks;
            IdleWorkSearchCooldownTicks_Buffer = null;
        }

        private static void ResetAllowedAreaLock()
        {
            EnableAllowedAreaLock = false;
            EnableAllowedAreaLockFleeAttack = true;
            EnableAllowedAreaLockAchtung = true;
        }

        private static void ResetDrillLimitPatch()
        {
            EnableDrillLimitPatch = true;
            EnableDrillLimitValueField = true;
            EnableDrillLimitAnyResource = true;
            DrillLimitMax = DefaultDrillLimitMax;
            DrillLimitMax_Buffer = null;
        }

        private static void ResetStartingCorpsesNoHaul()
        {
            EnableStartingCorpsesNoHaul = true;
            StartingCorpseMarkMode = DefaultStartingCorpseMarkMode;
        }

        private static void ResetPtgMedicalCare()
        {
            EnablePtgMedicalCare = !FixSymptomProbe.IsPtgMedicalCareLeftover();
        }

        private static void ResetSeedsPleaseSowFix()
        {
            EnableSeedsPleaseSowFix = !FixSymptomProbe.IsSeedsPleaseSowFixLeftover();
        }

        private static void ResetTakeFromMending()
        {
            EnableTakeFromMending = !FixSymptomProbe.IsTakeFromMendingLeftover();
        }

        private static void ResetTradeCaravanLordFix()
        {
            EnableTradeCaravanLordFix = true;
        }

        private static void ResetTraderCaravanStayFix()
        {
            EnableTraderCaravanStayFix = true;
        }

        private static void ResetRatkinMercenaryAgeFix()
        {
            EnableRatkinMercenaryAgeFix = !FixSymptomProbe.IsRatkinMercenaryAgeFixLeftover();
        }

        private static void ResetCompressibleOverlapFix()
        {
            EnableCompressibleOverlapFix = true;
        }

        private static void ResetApparelPolicyLoadFix()
        {
            EnableApparelPolicyLoadFix = true;
        }

        private static void ResetBillRenamePrefill()
        {
            EnableBillRenamePrefill = !FixSymptomProbe.IsBillRenamePrefillLeftover();
        }

        private static void ResetNumbersLoadDefaultFallback()
        {
            EnableNumbersLoadDefaultFallback = true;
        }

        private static void ResetAllowToolHaulUrgentlyNreFix()
        {
            EnableAllowToolHaulUrgentlyNreFix = true;
        }

        private static void ResetDubsAnalyzerBeginUpdateFix()
        {
            EnableDubsAnalyzerBeginUpdateFix = !FixSymptomProbe.IsDubsAnalyzerBeginUpdateFixLeftover();
        }

        private static void ResetDebugLogSplitterDragFix()
        {
            EnableDebugLogSplitterDragFix = true;
        }

        private static void ResetNeanderthalChiefLeaderFix()
        {
            EnableNeanderthalChiefLeaderFix = !FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover();
        }

        private static void ResetDominantIngredientStuffFix()
        {
            EnableDominantIngredientStuffFix = !FixSymptomProbe.IsCraftStuffFixLeftover();
        }

        private static void ResetStartingPawnChildAgeFix()
        {
            EnableStartingPawnChildAgeFix = !FixSymptomProbe.IsStartingPawnChildAgeFixLeftover();
        }

        private static void ResetStartingPawnNameFix()
        {
            EnableStartingPawnNameFix = !FixSymptomProbe.IsStartingPawnNameFixLeftover();
        }

        private static void ResetAndroidEnlightenFix()
        {
            EnableAndroidEnlightenFix = true;
            AndroidEnlightenFixFeatures.SyncGivers(force: true);
        }

        private static void ResetArchitectSearchResearchPatch()
        {
            EnableArchitectSearchResearchPatch = !FixSymptomProbe.IsArchitectSearchResearchPatchLeftover();
        }

        private static void ResetMonumentMaterialOnMapPatch()
        {
            EnableMonumentMaterialOnMapPatch = true;
        }

        private static void ResetOverlayMaskFlammability()
        {
            EnableOverlayMaskFlammability = !FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover();
        }

        private static void ResetDevCompleteBill()
        {
            EnableDevCompleteBill = true;
        }

        static void ResetPetsSleepWithColonists()
        {
            EnablePetsSleepWithColonists = true;
        }

        static void ResetCaravanCommonSense()
        {
            EnableCaravanCommonSense = true;
            EnableCaravanCommonSenseDrop = true;
            EnableCaravanCommonSenseUnload = true;
        }

        private static void ResetWorkTabSearch()
        {
            EnableWorkTabSearch = true;
            EnableWorkTabSearchClearHotkey = true;
            EnableWorkTabSearchScrollHotkey = true;
            EnableWorkTabSearchHideColumn = true;
            EnableWorkTabSearchAlignTop = true;
            EnableWorkTabSearchTightColumns = true;
            WorkTabSearchFeatures.MarkWorkTableDirty();
            WorkTabSearchFeatures.ResetExtraPagesForCurrentSave();
            WorkTabExtraPagesAtStart = DefaultWorkTabExtraPagesAtStart;
            WorkTabExtraPagesAtStart_Buffer = null;
        }

        private static void ResetKebabStyleModSettings()
        {
            EnableKebabStyleModSettings = true;
            EnableKebabStyleWorkTab = true;
            EnableKebabStyleLocks = true;
            EnableKebabStyleNumbers = true;
            EnableKebabStyleWhatsMissing = true;
            EnableKebabStyleUsefulMarks = true;
            EnableKebabStyleAdaptiveStorage = true;
            EnableKebabStyleAlienRace = true;
            EnableKebabStyleAllowTool = true;
            EnableKebabStyleAndroids = true;
            EnableKebabStyleAnimalTab = true;
            EnableKebabStyleAnimalControls = true;
            EnableKebabStyleAnimalsAreFun = true;
            EnableKebabStyleAnimalsLogic = true;
            EnableKebabStyleEnergyTab = true;
            EnableKebabStyleModDiff = true;
            EnableKebabStyleMending = true;
            EnableKebabStylePrepareLanding = true;
            EnableKebabStyleCommunicableDiseases = true;
            EnableKebabStyleNicePlants = true;
            EnableKebabStyleNonUnoPinata = true;
            EnableKebabStyleResearchTree = true;
            EnableKebabStyleRWLayout = true;
            EnableKebabStyleSnapOut = true;
            EnableKebabStyleZiTools = true;
        }

        /// <summary>
        /// Restores the Patches obsolete section, its leftover children, and Do not reset on reload.
        ///
        /// Возвращает раздел «Устаревшие» на вкладке патчей, патчи под ним и «не сбрасывать».
        /// </summary>
        private static void ResetObsoletePatches()
        {
            DoNotResetObsoletePatchesOnReload = false;
            EnableObsoletePatches = false;
            if (FixSymptomProbe.IsArchitectSearchResearchPatchLeftover())
            {
                EnableArchitectSearchResearchPatch = false;
            }

            if (FixSymptomProbe.IsGrowerCutTreesPatchLeftover())
            {
                EnableGrowerCutTrees = false;
            }

            if (FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover())
            {
                EnableOverlayMaskFlammability = false;
            }

            if (FixSymptomProbe.IsBillRenamePrefillLeftover())
            {
                EnableBillRenamePrefill = false;
            }
        }

        /// <summary>
        /// Turns the Patches obsolete section and this launch's leftover patches off when
        /// Do not reset on reload is off.
        ///
        /// Выключает раздел «Устаревшие» на вкладке патчей и leftover-патчи этого запуска,
        /// если «не сбрасывать» выключен.
        /// </summary>
        public static void ApplyObsoletePatchesResetOnGameStart()
        {
            if (DoNotResetObsoletePatchesOnReload)
            {
                return;
            }

            FixSymptomProbe.Ensure();
            EnableObsoletePatches = false;
            if (FixSymptomProbe.IsArchitectSearchResearchPatchLeftover())
            {
                EnableArchitectSearchResearchPatch = false;
            }

            if (FixSymptomProbe.IsGrowerCutTreesPatchLeftover())
            {
                EnableGrowerCutTrees = false;
            }

            if (FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover())
            {
                EnableOverlayMaskFlammability = false;
            }

            if (FixSymptomProbe.IsBillRenamePrefillLeftover())
            {
                EnableBillRenamePrefill = false;
            }
        }

        private static void ResetWikiRimCompat()
        {
            EnableWikiRimCompat = true;
            EnableWikiRimMultilingualSearch = true;
        }

        private static void ResetCombatExtendedCompat()
        {
            EnableCombatExtendedCompat = true;
            CombatExtendedLeaveGunTicks = DefaultCombatExtendedLeaveGunTicks;
            CombatExtendedLeaveGunTicks_Buffer = null;
            CombatExtendedLeaveGunIgnoreHoldFire = false;
        }

        private static void ResetSaveSettingsLoadFix()
        {
            EnableSaveSettingsLoadFix = true;
        }

        /// <summary>
        /// Defaults the Obsolete section enable, leftover children, and the Do not reset on reload checkbox.
        ///
        /// Возвращает включение раздела «Устаревшие», фиксы под ним и чекбокс «не сбрасывать» к умолчанию.
        /// </summary>
        private static void ResetObsoleteFixes()
        {
            DoNotResetObsoleteFixesOnReload = false;
            ResetObsoleteFixToggles();
            if (FixSymptomProbe.IsCraftStuffFixLeftover())
            {
                ResetDominantIngredientStuffFix();
            }

            if (FixSymptomProbe.IsStartingPawnChildAgeFixLeftover())
            {
                ResetStartingPawnChildAgeFix();
            }

            if (FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover())
            {
                ResetNeanderthalChiefLeaderFix();
            }

            if (FixSymptomProbe.IsStartingPawnNameFixLeftover())
            {
                ResetStartingPawnNameFix();
            }

            if (FixSymptomProbe.IsSeedsPleaseSowFixLeftover())
            {
                ResetSeedsPleaseSowFix();
            }

            if (FixSymptomProbe.IsUfFillFixLeftover())
            {
                ResetUfFillExtraIngredientsFix();
            }

            if (FixSymptomProbe.IsBurnWeaponBillFixLeftover())
            {
                ResetBurnWeaponBillFix();
            }

            if (FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover())
            {
                ResetBreachAxeWorkAmountFix();
            }

            if (FixSymptomProbe.IsRawFungusBillFixLeftover())
            {
                ResetRawFungusBillFix();
            }

            if (FixSymptomProbe.IsAnomalyEspFleeFixLeftover())
            {
                ResetAnomalyEspFleeFix();
            }

            if (FixSymptomProbe.IsMainMenuBgFitFixLeftover())
            {
                ResetMainMenuBgFitFix();
            }

            if (FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover())
            {
                ResetToggleableReadoutsGuiFix();
            }

            if (FixSymptomProbe.IsArchitectInfoBoxFpsFixLeftover())
            {
                ResetArchitectInfoBoxFpsFix();
            }

            if (FixSymptomProbe.IsRimatomicsHelFpsFixLeftover())
            {
                ResetRimatomicsHelFpsFix();
            }

            if (FixSymptomProbe.IsDiseaseComplicationFixLeftover())
            {
                ResetDiseaseComplicationFix();
            }

            if (FixSymptomProbe.IsTraitGainFixLeftover())
            {
                ResetTraitGainFix();
            }

            if (FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover())
            {
                ResetSoldPawnExitGoodwillFix();
            }

            if (FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover())
            {
                ResetFactionBombardmentOneSideFix();
            }

            if (FixSymptomProbe.IsTurretUndraftLastShotFixLeftover())
            {
                ResetTurretUndraftLastShotFix();
            }

            if (FixSymptomProbe.IsHugsLibLogPathFixLeftover())
            {
                ResetHugsLibLogPathFix();
            }

            if (FixSymptomProbe.IsWikiRimRecipeCountFixLeftover())
            {
                ResetWikiRimRecipeCountFix();
            }

            if (FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover())
            {
                ResetTerrainUnderBuildingsFix();
            }

            if (FixSymptomProbe.IsHandlerFoodDropFixLeftover())
            {
                ResetHandlerFoodDropFix();
            }

            if (FixSymptomProbe.IsRoofDamageAndFireFixLeftover())
            {
                ResetRoofDamageAndFireFix();
            }
        }

        /// <summary>
        /// Turns Obsolete and leftover children off after settings load when Do not reset on reload is off.
        ///
        /// После загрузки настроек выключает «Устаревшие» и фиксы под ним, если «не сбрасывать» выключен.
        /// </summary>
        public static void ApplyObsoleteFixesResetOnGameStart()
        {
            if (DoNotResetObsoleteFixesOnReload)
            {
                return;
            }

            FixSymptomProbe.Ensure();
            ResetObsoleteFixToggles();
        }

        /// <summary>
        /// Once per settings file, turn still-needed candidates on if they were left off.
        /// Waits until def-backed probes have run.
        ///
        /// Один раз на файл настроек включает ещё нужные фиксы, если они остались выкл.
        /// Ждёт зонды по дефам.
        /// </summary>
        public static void ApplySymptomBucketCurrentDefaultsOnce()
        {
            if (SymptomBucketDefaultsApplied)
            {
                return;
            }

            FixSymptomProbe.Ensure();
            if (!FixSymptomProbe.DefBackedProbesReady)
            {
                return;
            }

            SymptomBucketDefaultsApplied = true;
            if (!FixSymptomProbe.IsCatCrazyTimeLeftover())
            {
                EnableCatCrazyTime = true;
            }

            if (!FixSymptomProbe.IsCraftStuffFixLeftover())
            {
                EnableDominantIngredientStuffFix = true;
            }

            if (!FixSymptomProbe.IsStartingPawnChildAgeFixLeftover())
            {
                EnableStartingPawnChildAgeFix = true;
            }

            if (!FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover())
            {
                EnableNeanderthalChiefLeaderFix = true;
            }

            if (!FixSymptomProbe.IsStartingPawnNameFixLeftover())
            {
                EnableStartingPawnNameFix = true;
            }

            if (!FixSymptomProbe.IsSeedsPleaseSowFixLeftover())
            {
                EnableSeedsPleaseSowFix = true;
            }

            if (!FixSymptomProbe.IsUfFillFixLeftover())
            {
                EnableUfFillExtraIngredientsFix = true;
            }

            if (!FixSymptomProbe.IsBurnWeaponBillFixLeftover())
            {
                EnableBurnWeaponBillFix = true;
            }

            if (!FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover())
            {
                EnableBreachAxeWorkAmountFix = true;
            }

            if (!FixSymptomProbe.IsRawFungusBillFixLeftover())
            {
                EnableRawFungusBillFix = true;
            }

            if (!FixSymptomProbe.IsAnomalyEspFleeFixLeftover())
            {
                EnableAnomalyEspFleeFix = true;
            }

            if (!FixSymptomProbe.IsMainMenuBgFitFixLeftover())
            {
                EnableMainMenuBgFitFix = true;
            }

            if (!FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover())
            {
                EnableToggleableReadoutsGuiFix = true;
            }

            if (!FixSymptomProbe.IsDiseaseComplicationFixLeftover())
            {
                EnableDiseaseComplicationFix = true;
            }

            if (!FixSymptomProbe.IsTraitGainFixLeftover())
            {
                EnableTraitGainFix = true;
            }

            if (!FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover())
            {
                EnableSoldPawnExitGoodwillFix = true;
            }

            if (!FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover())
            {
                EnableFactionBombardmentOneSideFix = true;
            }

            if (!FixSymptomProbe.IsTurretUndraftLastShotFixLeftover())
            {
                EnableTurretUndraftLastShotFix = true;
            }

            if (!FixSymptomProbe.IsHugsLibLogPathFixLeftover())
            {
                EnableHugsLibLogPathFix = true;
            }

            if (!FixSymptomProbe.IsWikiRimRecipeCountFixLeftover())
            {
                EnableWikiRimRecipeCountFix = true;
            }

            if (!FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover())
            {
                EnableTerrainUnderBuildingsFix = true;
            }

            if (!FixSymptomProbe.IsHandlerFoodDropFixLeftover())
            {
                EnableHandlerFoodDropFix = true;
            }

            if (!FixSymptomProbe.IsRoofDamageAndFireFixLeftover())
            {
                EnableRoofDamageAndFireFix = true;
            }

            if (!FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover())
            {
                EnableSkyfallerOpenLandingRoofFix = true;
            }

            if (!FixSymptomProbe.IsLoggingWoodLeaveFixLeftover())
            {
                EnableLoggingWoodLeaveFix = true;
            }

            if (!FixSymptomProbe.IsThickRoofRepairFixLeftover())
            {
                EnableThickRoofRepairFix = true;
            }

            if (!FixSymptomProbe.IsCraftableArmorsResearchFixLeftover())
            {
                EnableCraftableArmorsResearchFix = true;
            }

            if (!FixSymptomProbe.IsArchitectSearchResearchPatchLeftover())
            {
                EnableArchitectSearchResearchPatch = true;
            }

            if (!FixSymptomProbe.IsOverlayMaskFlammabilityPatchLeftover())
            {
                EnableOverlayMaskFlammability = true;
            }

            Mod mod = LoadedModManager.GetMod<KebabTweaksMod>();
            if (mod != null)
            {
                mod.WriteSettings();
            }
        }

        private static void ResetObsoleteFixToggles()
        {
            EnableObsoleteFixes = false;
            if (FixSymptomProbe.IsCatCrazyTimeLeftover())
            {
                EnableCatCrazyTime = false;
            }

            if (FixSymptomProbe.IsCraftStuffFixLeftover())
            {
                EnableDominantIngredientStuffFix = false;
            }

            if (FixSymptomProbe.IsStartingPawnChildAgeFixLeftover())
            {
                EnableStartingPawnChildAgeFix = false;
            }

            if (FixSymptomProbe.IsNeanderthalChiefLeaderFixLeftover())
            {
                EnableNeanderthalChiefLeaderFix = false;
            }

            if (FixSymptomProbe.IsStartingPawnNameFixLeftover())
            {
                EnableStartingPawnNameFix = false;
            }

            if (FixSymptomProbe.IsSeedsPleaseSowFixLeftover())
            {
                EnableSeedsPleaseSowFix = false;
            }

            if (FixSymptomProbe.IsUfFillFixLeftover())
            {
                EnableUfFillExtraIngredientsFix = false;
            }

            if (FixSymptomProbe.IsBurnWeaponBillFixLeftover())
            {
                EnableBurnWeaponBillFix = false;
            }

            if (FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover())
            {
                EnableBreachAxeWorkAmountFix = false;
            }

            if (FixSymptomProbe.IsRawFungusBillFixLeftover())
            {
                EnableRawFungusBillFix = false;
            }

            if (FixSymptomProbe.IsAnomalyEspFleeFixLeftover())
            {
                EnableAnomalyEspFleeFix = false;
            }

            if (FixSymptomProbe.IsMainMenuBgFitFixLeftover())
            {
                EnableMainMenuBgFitFix = false;
            }

            if (FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover())
            {
                EnableToggleableReadoutsGuiFix = false;
            }

            if (FixSymptomProbe.IsArchitectInfoBoxFpsFixLeftover())
            {
                EnableArchitectInfoBoxFpsFix = false;
            }

            if (FixSymptomProbe.IsRimatomicsHelFpsFixLeftover())
            {
                EnableRimatomicsHelFpsFix = false;
            }

            if (FixSymptomProbe.IsDiseaseComplicationFixLeftover())
            {
                EnableDiseaseComplicationFix = false;
            }

            if (FixSymptomProbe.IsArmorRacksAssignFixLeftover())
            {
                EnableArmorRacksAssignFix = false;
            }

            if (FixSymptomProbe.IsDubsAnalyzerBeginUpdateFixLeftover())
            {
                EnableDubsAnalyzerBeginUpdateFix = false;
            }

            if (FixSymptomProbe.IsTakeFromMendingLeftover())
            {
                EnableTakeFromMending = false;
            }

            if (FixSymptomProbe.IsFishTableTypeListFixLeftover())
            {
                EnableFishTableTypeListFix = false;
            }

            if (FixSymptomProbe.IsPtgMedicalCareLeftover())
            {
                EnablePtgMedicalCare = false;
            }

            if (FixSymptomProbe.IsRatkinMercenaryAgeFixLeftover())
            {
                EnableRatkinMercenaryAgeFix = false;
            }

            if (FixSymptomProbe.IsTraitGainFixLeftover())
            {
                EnableTraitGainFix = false;
            }

            if (FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover())
            {
                EnableSoldPawnExitGoodwillFix = false;
            }

            if (FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover())
            {
                EnableFactionBombardmentOneSideFix = false;
            }

            if (FixSymptomProbe.IsTurretUndraftLastShotFixLeftover())
            {
                EnableTurretUndraftLastShotFix = false;
            }

            if (FixSymptomProbe.IsHugsLibLogPathFixLeftover())
            {
                EnableHugsLibLogPathFix = false;
            }

            if (FixSymptomProbe.IsWikiRimRecipeCountFixLeftover())
            {
                EnableWikiRimRecipeCountFix = false;
            }

            if (FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover())
            {
                EnableTerrainUnderBuildingsFix = false;
            }

            if (FixSymptomProbe.IsHandlerFoodDropFixLeftover())
            {
                EnableHandlerFoodDropFix = false;
            }

            if (FixSymptomProbe.IsRoofDamageAndFireFixLeftover())
            {
                EnableRoofDamageAndFireFix = false;
            }

            if (FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover())
            {
                EnableSkyfallerOpenLandingRoofFix = false;
            }

            if (FixSymptomProbe.IsLoggingWoodLeaveFixLeftover())
            {
                EnableLoggingWoodLeaveFix = false;
            }

            if (FixSymptomProbe.IsThickRoofRepairFixLeftover())
            {
                EnableThickRoofRepairFix = false;
            }

            if (FixSymptomProbe.IsCraftableArmorsResearchFixLeftover())
            {
                EnableCraftableArmorsResearchFix = false;
            }
        }

        private static void ResetMapPreviewRngBaselineFix()
        {
            EnableMapPreviewRngBaselineFix = true;
        }

        private static void ResetUnifiedXmlPathFix()
        {
            EnableUnifiedXmlPathFix = true;
        }

        private static void ResetMainMenuBgFitFix()
        {
            EnableMainMenuBgFitFix = !FixSymptomProbe.IsMainMenuBgFitFixLeftover();
        }

        private static void ResetToggleableReadoutsGuiFix()
        {
            EnableToggleableReadoutsGuiFix = !FixSymptomProbe.IsToggleableReadoutsGuiFixLeftover();
        }

        private static void ResetRimatomicsGuidancePanelFix()
        {
            EnableRimatomicsGuidancePanelFix = true;
        }

        private static void ResetUfFillExtraIngredientsFix()
        {
            EnableUfFillExtraIngredientsFix = !FixSymptomProbe.IsUfFillFixLeftover();
        }

        private static void ResetBurnWeaponBillFix()
        {
            EnableBurnWeaponBillFix = !FixSymptomProbe.IsBurnWeaponBillFixLeftover();
            BurnWeaponBillFixFeatures.SyncRecipeWorkTypes(force: true);
        }

        private static void ResetBreachAxeWorkAmountFix()
        {
            EnableBreachAxeWorkAmountFix = !FixSymptomProbe.IsBreachAxeWorkAmountFixLeftover();
            BreachAxeWorkAmountFixFeatures.SyncWorkAmount(force: true);
        }

        private static void ResetRawFungusBillFix()
        {
            EnableRawFungusBillFix = !FixSymptomProbe.IsRawFungusBillFixLeftover();
            RawFungusBillFixFeatures.SyncCategory(force: true);
        }

        private static void ResetAnomalyEspFleeFix()
        {
            EnableAnomalyEspFleeFix = !FixSymptomProbe.IsAnomalyEspFleeFixLeftover();
        }

        private static void ResetStratumSolarRoofEnergyTabFix()
        {
            EnableStratumSolarRoofEnergyTabFix = true;
        }

        private static void ResetArchitectInfoBoxFpsFix()
        {
            EnableArchitectInfoBoxFpsFix = !FixSymptomProbe.IsArchitectInfoBoxFpsFixLeftover();
        }

        private static void ResetRimatomicsHelFpsFix()
        {
            EnableRimatomicsHelFpsFix = !FixSymptomProbe.IsRimatomicsHelFpsFixLeftover();
        }

        private static void ResetDiseaseComplicationFix()
        {
            EnableDiseaseComplicationFix = !FixSymptomProbe.IsDiseaseComplicationFixLeftover();
        }

        private static void ResetTraitGainFix()
        {
            EnableTraitGainFix = !FixSymptomProbe.IsTraitGainFixLeftover();
        }

        private static void ResetSoldPawnExitGoodwillFix()
        {
            EnableSoldPawnExitGoodwillFix = !FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover();
        }

        private static void ResetFactionBombardmentOneSideFix()
        {
            EnableFactionBombardmentOneSideFix = !FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover();
        }

        private static void ResetTurretUndraftLastShotFix()
        {
            EnableTurretUndraftLastShotFix = !FixSymptomProbe.IsTurretUndraftLastShotFixLeftover();
        }

        private static void ResetHugsLibLogPathFix()
        {
            EnableHugsLibLogPathFix = !FixSymptomProbe.IsHugsLibLogPathFixLeftover();
        }

        private static void ResetWikiRimRecipeCountFix()
        {
            EnableWikiRimRecipeCountFix = !FixSymptomProbe.IsWikiRimRecipeCountFixLeftover();
        }

        private static void ResetTerrainUnderBuildingsFix()
        {
            EnableTerrainUnderBuildingsFix = !FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover();
        }

        private static void ResetHandlerFoodDropFix()
        {
            EnableHandlerFoodDropFix = !FixSymptomProbe.IsHandlerFoodDropFixLeftover();
        }

        private static void ResetRoofDamageAndFireFix()
        {
            EnableRoofDamageAndFireFix = !FixSymptomProbe.IsRoofDamageAndFireFixLeftover();
        }

        private static void ResetCraftableArmorsResearchFix()
        {
            EnableCraftableArmorsResearchFix = !FixSymptomProbe.IsCraftableArmorsResearchFixLeftover();
        }

        private static void ResetSkyfallerOpenLandingRoofFix()
        {
            EnableSkyfallerOpenLandingRoofFix = !FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover();
        }

        private static void ResetLoggingWoodLeaveFix()
        {
            EnableLoggingWoodLeaveFix = !FixSymptomProbe.IsLoggingWoodLeaveFixLeftover();
        }

        private static void ResetThickRoofRepairFix()
        {
            EnableThickRoofRepairFix = !FixSymptomProbe.IsThickRoofRepairFixLeftover();
        }

        private static void ResetPrisonerCaravanWeaponFix()
        {
            EnablePrisonerCaravanWeaponFix = true;
        }

        private static void ResetFishingBaitPickupFix()
        {
            EnableFishingBaitPickupFix = true;
        }

        private static void ResetLocksPetDoorFix()
        {
            EnableLocksPetDoorFix = true;
        }

        private static void ResetFormingCaravanDoorFix()
        {
            EnableFormingCaravanDoorFix = true;
        }

        private static void ResetCellDoorFix()
        {
            EnableCellDoorFix = true;
        }

        private static void ResetDevToolbarIconFix()
        {
            EnableDevToolbarIconFix = true;
        }

        private static void ResetRenameEverythingSettingsSaveFix()
        {
            EnableRenameEverythingSettingsSaveFix = true;
        }

        private static void ResetCommunicableDiseasesSettingsSave()
        {
            EnableCommunicableDiseasesSettingsSave = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();

#if RIMWORLD_1_6
            Scribe_Values.Look(ref EnableCatCrazyTime, "EnableCatCrazyTime", defaultValue: false);
#else
            Scribe_Values.Look(ref EnableCatCrazyTime, "EnableCatCrazyTime", defaultValue: true);
#endif
            Scribe_Values.Look(ref EnableCatFloorSleep, "EnableCatFloorSleep", defaultValue: true);
            Scribe_Values.Look(ref EnableCeRunForCoverDestFix, "EnableCeRunForCoverDestFix", defaultValue: true);
            Scribe_Values.Look(ref EnableCeProjectileNullSoundFix, "EnableCeProjectileNullSoundFix", defaultValue: true);
            Scribe_Values.Look(ref EnableCeExtendedLoadoutMedicineLabelFix,
                "EnableCeExtendedLoadoutMedicineLabelFix", defaultValue: true);
            Scribe_Values.Look(ref EnableArmorRacksAssignFix, "EnableArmorRacksAssignFix", defaultValue: true);
            Scribe_Values.Look(ref EnableStorageSettingsAllowedToAcceptFix,
                "EnableStorageSettingsAllowedToAcceptFix", defaultValue: true);
            Scribe_Values.Look(ref EnableFishTableTypeListFix, "EnableFishTableTypeListFix", defaultValue: true);
            Scribe_Values.Look(ref EnableGetActiveRitualsFix, "EnableGetActiveRitualsFix", defaultValue: true);
            Scribe_Values.Look(ref EnableGrowerCutTrees, "EnableGrowerCutTrees", defaultValue: true);
            Scribe_Values.Look(ref EnableIdleErrorWanderFix, "EnableIdleErrorWanderFix", defaultValue: true);
            Scribe_Values.Look(ref EnableHospitalityGuestApparelOptimizeFix,
                "EnableHospitalityGuestApparelOptimizeFix", defaultValue: true);
            Scribe_Values.Look(ref EnableLowTpsPawnDump, "EnableLowTpsPawnDump", defaultValue: false);
            Scribe_Values.Look(ref EnableIdleWorkSearchCooldown, "EnableIdleWorkSearchCooldown",
                defaultValue: true);
            Scribe_Values.Look(ref EnableAllowedAreaLock, "EnableAllowedAreaLock", defaultValue: false);
            Scribe_Values.Look(ref EnableAllowedAreaLockFleeAttack, "EnableAllowedAreaLockFleeAttack",
                defaultValue: true);
            Scribe_Values.Look(ref EnableAllowedAreaLockAchtung, "EnableAllowedAreaLockAchtung",
                defaultValue: true);
            Scribe_Values.Look(ref EnableParanoidPerfectionist, "EnableParanoidPerfectionist", defaultValue: false);
            Scribe_Values.Look(ref ParanoidCatchCritical, "ParanoidCatchCritical", defaultValue: true);
            Scribe_Values.Look(ref ParanoidCatchAnyError, "ParanoidCatchAnyError", defaultValue: false);
            Scribe_Values.Look(ref EnableDrillLimitPatch, "EnableDrillLimitPatch", defaultValue: true);
            Scribe_Values.Look(ref EnableDrillLimitValueField, "EnableDrillLimitValueField", defaultValue: true);
            Scribe_Values.Look(ref EnableDrillLimitAnyResource, "EnableDrillLimitAnyResource", defaultValue: true);
            Scribe_Values.Look(ref DrillLimitMax, "DrillLimitMax", DefaultDrillLimitMax);
            if (DrillLimitMax < 0)
            {
                DrillLimitMax = 0;
            }
            else if (DrillLimitMax > MaxDrillLimitMax)
            {
                DrillLimitMax = MaxDrillLimitMax;
            }
            Scribe_Values.Look(ref EnableStartingCorpsesNoHaul, "EnableStartingCorpsesNoHaul", defaultValue: true);
            Scribe_Values.Look(ref StartingCorpseMarkMode, "StartingCorpseMarkMode",
                defaultValue: DefaultStartingCorpseMarkMode);
            if (StartingCorpseMarkMode < 0 || StartingCorpseMarkMode > 2)
            {
                StartingCorpseMarkMode = DefaultStartingCorpseMarkMode;
            }
            Scribe_Values.Look(ref EnablePtgMedicalCare, "EnablePtgMedicalCare", defaultValue: true);
            Scribe_Values.Look(ref EnableSeedsPleaseSowFix, "EnableSeedsPleaseSowFix", defaultValue: true);
            Scribe_Values.Look(ref EnableTakeFromMending, "EnableTakeFromMending", defaultValue: true);
            Scribe_Values.Look(ref EnableTradeCaravanLordFix, "EnableTradeCaravanLordFix", defaultValue: true);
            Scribe_Values.Look(ref EnableTraderCaravanStayFix, "EnableTraderCaravanStayFix", defaultValue: true);
            Scribe_Values.Look(ref EnableRatkinMercenaryAgeFix, "EnableRatkinMercenaryAgeFix", defaultValue: true);
            Scribe_Values.Look(ref EnableCompressibleOverlapFix, "EnableCompressibleOverlapFix", defaultValue: true);
            Scribe_Values.Look(ref EnableApparelPolicyLoadFix, "EnableApparelPolicyLoadFix", defaultValue: true);
            Scribe_Values.Look(ref EnableBillRenamePrefill, "EnableBillRenamePrefill", defaultValue: true);
            Scribe_Values.Look(ref EnableNumbersLoadDefaultFallback, "EnableNumbersLoadDefaultFallback",
                defaultValue: true);
            Scribe_Values.Look(ref EnableAllowToolHaulUrgentlyNreFix, "EnableAllowToolHaulUrgentlyNreFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableDubsAnalyzerBeginUpdateFix, "EnableDubsAnalyzerBeginUpdateFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableDebugLogSplitterDragFix, "EnableDebugLogSplitterDragFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableNeanderthalChiefLeaderFix, "EnableNeanderthalChiefLeaderFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableDominantIngredientStuffFix, "EnableDominantIngredientStuffFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableStartingPawnChildAgeFix, "EnableStartingPawnChildAgeFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableStartingPawnNameFix, "EnableStartingPawnNameFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableAndroidEnlightenFix, "EnableAndroidEnlightenFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableArchitectSearchResearchPatch, "EnableArchitectSearchResearchPatch",
                defaultValue: true);
            Scribe_Values.Look(ref EnableMonumentMaterialOnMapPatch, "EnableMonumentMaterialOnMapPatch",
                defaultValue: true);
            Scribe_Values.Look(ref EnableOverlayMaskFlammability, "EnableOverlayMaskFlammability",
                defaultValue: true);
            Scribe_Values.Look(ref EnableDevCompleteBill, "EnableDevCompleteBill",
                defaultValue: true);
            Scribe_Values.Look(ref EnablePetsSleepWithColonists, "EnablePetsSleepWithColonists",
                defaultValue: true);
            Scribe_Values.Look(ref EnableCaravanCommonSense, "EnableCaravanCommonSense",
                defaultValue: true);
            Scribe_Values.Look(ref EnableCaravanCommonSenseDrop, "EnableCaravanCommonSenseDrop",
                defaultValue: true);
            Scribe_Values.Look(ref EnableCaravanCommonSenseUnload, "EnableCaravanCommonSenseUnload",
                defaultValue: true);
            Scribe_Values.Look(ref EnableWorkTabSearch, "EnableWorkTabSearch",
                defaultValue: true);
            Scribe_Values.Look(ref EnableWorkTabSearchClearHotkey, "EnableWorkTabSearchClearHotkey",
                defaultValue: true);
            Scribe_Values.Look(ref EnableWorkTabSearchScrollHotkey, "EnableWorkTabSearchScrollHotkey",
                defaultValue: true);
            Scribe_Values.Look(ref EnableWorkTabSearchHideColumn, "EnableWorkTabSearchHideColumn",
                defaultValue: true);
            Scribe_Values.Look(ref EnableWorkTabSearchAlignTop, "EnableWorkTabSearchAlignTop",
                defaultValue: true);
            Scribe_Values.Look(ref EnableWorkTabSearchTightColumns, "EnableWorkTabSearchTightColumns",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleModSettings, "EnableKebabStyleModSettings",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleWorkTab, "EnableKebabStyleWorkTab",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleLocks, "EnableKebabStyleLocks",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleNumbers, "EnableKebabStyleNumbers",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleWhatsMissing, "EnableKebabStyleWhatsMissing",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleUsefulMarks, "EnableKebabStyleUsefulMarks",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAdaptiveStorage, "EnableKebabStyleAdaptiveStorage",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAlienRace, "EnableKebabStyleAlienRace",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAllowTool, "EnableKebabStyleAllowTool",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAndroids, "EnableKebabStyleAndroids",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAnimalTab, "EnableKebabStyleAnimalTab",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAnimalControls, "EnableKebabStyleAnimalControls",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAnimalsAreFun, "EnableKebabStyleAnimalsAreFun",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleAnimalsLogic, "EnableKebabStyleAnimalsLogic",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleEnergyTab, "EnableKebabStyleEnergyTab",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleModDiff, "EnableKebabStyleModDiff",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleMending, "EnableKebabStyleMending",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStylePrepareLanding, "EnableKebabStylePrepareLanding",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleCommunicableDiseases, "EnableKebabStyleCommunicableDiseases",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleNicePlants, "EnableKebabStyleNicePlants",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleNonUnoPinata, "EnableKebabStyleNonUnoPinata",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleResearchTree, "EnableKebabStyleResearchTree",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleRWLayout, "EnableKebabStyleRWLayout",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleSnapOut, "EnableKebabStyleSnapOut",
                defaultValue: true);
            Scribe_Values.Look(ref EnableKebabStyleZiTools, "EnableKebabStyleZiTools",
                defaultValue: true);
            Scribe_Values.Look(ref WorkTabExtraPagesAtStart, "WorkTabExtraPagesAtStart",
                DefaultWorkTabExtraPagesAtStart);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                // Pages now live in the Work Tab file. This read only accepts a copy left in this file.
                Scribe_Collections.Look(ref WorkTabSaves, "WorkTabSaves", LookMode.Deep);
                WorkTabExtraPagesAtStart = Mathf.Clamp(
                    WorkTabExtraPagesAtStart,
                    MinWorkTabExtraPages,
                    MaxWorkTabExtraPages);
                WorkTabSearchFeatures.SanitizeWorkTabSaves();
            }

            if (WorkTabSaves == null)
            {
                WorkTabSaves = new List<WorkTabSaveRecord>();
            }
            Scribe_Values.Look(ref EnableObsoletePatches, "EnableObsoletePatches", defaultValue: false);
            Scribe_Values.Look(ref DoNotResetObsoletePatchesOnReload, "DoNotResetObsoletePatchesOnReload",
                defaultValue: false);
            Scribe_Values.Look(ref EnableWikiRimCompat, "EnableWikiRimCompat", defaultValue: true);
            Scribe_Values.Look(ref EnableWikiRimMultilingualSearch, "EnableWikiRimMultilingualSearch",
                defaultValue: true);
            Scribe_Values.Look(ref EnableCombatExtendedCompat, "EnableCombatExtendedCompat", defaultValue: true);
            Scribe_Values.Look(ref CombatExtendedLeaveGunTicks, "CombatExtendedLeaveGunTicks",
                defaultValue: DefaultCombatExtendedLeaveGunTicks);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                CombatExtendedLeaveGunTicks = Mathf.Clamp(
                    CombatExtendedLeaveGunTicks,
                    MinCombatExtendedLeaveGunTicks,
                    MaxCombatExtendedLeaveGunTicks);
            }
            Scribe_Values.Look(ref CombatExtendedLeaveGunIgnoreHoldFire, "CombatExtendedLeaveGunIgnoreHoldFire",
                defaultValue: false);
            Scribe_Values.Look(ref EnableSaveSettingsLoadFix, "EnableSaveSettingsLoadFix", defaultValue: true);
            Scribe_Values.Look(ref EnableObsoleteFixes, "EnableObsoleteFixes", defaultValue: false);
            Scribe_Values.Look(ref DoNotResetObsoleteFixesOnReload, "DoNotResetObsoleteFixesOnReload",
                defaultValue: false);
            Scribe_Values.Look(ref SymptomBucketDefaultsApplied, "SymptomBucketDefaultsApplied",
                defaultValue: false);
            Scribe_Values.Look(ref EnableMapPreviewRngBaselineFix, "EnableMapPreviewRngBaselineFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableUnifiedXmlPathFix, "EnableUnifiedXmlPathFix", defaultValue: true);
            Scribe_Values.Look(ref EnableMainMenuBgFitFix, "EnableMainMenuBgFitFix", defaultValue: true);
            Scribe_Values.Look(ref EnableToggleableReadoutsGuiFix, "EnableToggleableReadoutsGuiFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableRimatomicsGuidancePanelFix, "EnableRimatomicsGuidancePanelFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableUfFillExtraIngredientsFix, "EnableUfFillExtraIngredientsFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableBurnWeaponBillFix, "EnableBurnWeaponBillFix",
                defaultValue: false);
            Scribe_Values.Look(ref EnableBreachAxeWorkAmountFix, "EnableBreachAxeWorkAmountFix",
                defaultValue: false);
            Scribe_Values.Look(ref EnableRawFungusBillFix, "EnableRawFungusBillFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableAnomalyEspFleeFix, "EnableAnomalyEspFleeFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableStratumSolarRoofEnergyTabFix, "EnableStratumSolarRoofEnergyTabFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableArchitectInfoBoxFpsFix, "EnableArchitectInfoBoxFpsFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableRimatomicsHelFpsFix, "EnableRimatomicsHelFpsFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableDiseaseComplicationFix, "EnableDiseaseComplicationFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableTraitGainFix, "EnableTraitGainFix",
                !FixSymptomProbe.IsTraitGainFixLeftover());
            Scribe_Values.Look(ref EnableSoldPawnExitGoodwillFix, "EnableSoldPawnExitGoodwillFix",
                !FixSymptomProbe.IsSoldPawnExitGoodwillFixLeftover());
            Scribe_Values.Look(ref EnableFactionBombardmentOneSideFix, "EnableFactionBombardmentOneSideFix",
                !FixSymptomProbe.IsFactionBombardmentOneSideFixLeftover());
            Scribe_Values.Look(ref EnableTurretUndraftLastShotFix, "EnableTurretUndraftLastShotFix",
                !FixSymptomProbe.IsTurretUndraftLastShotFixLeftover());
            Scribe_Values.Look(ref EnableHugsLibLogPathFix, "EnableHugsLibLogPathFix",
                !FixSymptomProbe.IsHugsLibLogPathFixLeftover());
            Scribe_Values.Look(ref EnableWikiRimRecipeCountFix, "EnableWikiRimRecipeCountFix",
                !FixSymptomProbe.IsWikiRimRecipeCountFixLeftover());
            Scribe_Values.Look(ref EnableTerrainUnderBuildingsFix, "EnableTerrainUnderBuildingsFix",
                !FixSymptomProbe.IsTerrainUnderBuildingsFixLeftover());
            Scribe_Values.Look(ref EnableHandlerFoodDropFix, "EnableHandlerFoodDropFix",
                !FixSymptomProbe.IsHandlerFoodDropFixLeftover());
            Scribe_Values.Look(ref EnableRoofDamageAndFireFix, "EnableRoofDamageAndFireFix",
                !FixSymptomProbe.IsRoofDamageAndFireFixLeftover());
            Scribe_Values.Look(ref EnableCraftableArmorsResearchFix, "EnableCraftableArmorsResearchFix",
                !FixSymptomProbe.IsCraftableArmorsResearchFixLeftover());
            Scribe_Values.Look(ref EnableSkyfallerOpenLandingRoofFix, "EnableSkyfallerOpenLandingRoofFix",
                !FixSymptomProbe.IsSkyfallerOpenLandingRoofFixLeftover());
            Scribe_Values.Look(ref EnableLoggingWoodLeaveFix, "EnableLoggingWoodLeaveFix",
                !FixSymptomProbe.IsLoggingWoodLeaveFixLeftover());
            Scribe_Values.Look(ref EnableThickRoofRepairFix, "EnableThickRoofRepairFix",
                !FixSymptomProbe.IsThickRoofRepairFixLeftover());
            Scribe_Values.Look(ref EnablePrisonerCaravanWeaponFix, "EnablePrisonerCaravanWeaponFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableFishingBaitPickupFix, "EnableFishingBaitPickupFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableLocksPetDoorFix, "EnableLocksPetDoorFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableFormingCaravanDoorFix, "EnableFormingCaravanDoorFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableCellDoorFix, "EnableCellDoorFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableDevToolbarIconFix, "EnableDevToolbarIconFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableRenameEverythingSettingsSaveFix, "EnableRenameEverythingSettingsSaveFix",
                defaultValue: true);
            Scribe_Values.Look(ref EnableCommunicableDiseasesSettingsSave, "EnableCommunicableDiseasesSettingsSave",
                defaultValue: true);


            Scribe_Values.Look(ref LowTpsEnableLogging, "LowTpsEnableLogging", defaultValue: false);
            Scribe_Values.Look(ref LowTpsColonistsOnly, "LowTpsColonistsOnly", defaultValue: false);
            Scribe_Values.Look(ref LowTpsSkipWhenPaused, "LowTpsSkipWhenPaused", defaultValue: false);
            Scribe_Values.Look(ref LowTpsThreshold, "LowTpsThreshold", defaultValue: DefaultLowTpsThreshold);
            Scribe_Values.Look(ref LowTpsLogCooldownSeconds, "LowTpsLogCooldownSeconds",
                defaultValue: DefaultLowTpsLogCooldownSeconds);

            Scribe_Values.Look(ref IdleWorkSearchCooldownEnableLogging,
                "IdleWorkSearchCooldownEnableLogging", defaultValue: false);
            Scribe_Values.Look(ref IdleWorkSearchCooldownTicks, "IdleWorkSearchCooldownTicks",
                defaultValue: DefaultIdleWorkSearchCooldownTicks);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                IdleWorkSearchCooldownTicks = Mathf.Clamp(
                    IdleWorkSearchCooldownTicks, 0, MaxIdleWorkSearchCooldownTicks);
            }

            Scribe_Values.Look(ref KebabSwitchesEnableLogging, "KebabSwitchesEnableLogging", defaultValue: false);
            Scribe_Values.Look(ref AddWildPredatorsNearbyMessage, "AddWildPredatorsNearbyMessage", defaultValue: true);
            Scribe_Values.Look(ref SuppressFilledMapMessage, "SuppressFilledMapMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressGaveBirthMessage, "SuppressGaveBirthMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressAnimalIsPregnantMessage, "SuppressAnimalIsPregnantMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressMiscarriedStarvationMessage, "SuppressMiscarriedStarvationMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressMiscarriedPoorHealthMessage, "SuppressMiscarriedPoorHealthMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressSeasonBegunMessage, "SuppressSeasonBegunMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressBillCompleteMessage, "SuppressBillCompleteMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressFullyHealedMessage, "SuppressFullyHealedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressSocialFightMessage, "SuppressSocialFightMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressShipChunkDropMessage, "SuppressShipChunkDropMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressStruckMineableMessage, "SuppressStruckMineableMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressBedLostAssignmentMessage, "SuppressBedLostAssignmentMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressBedDestroyedMessage, "SuppressBedDestroyedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressSleepingPawnsWokenUpMessage, "SuppressSleepingPawnsWokenUpMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressNoLongerSocialFightingMessage, "SuppressNoLongerSocialFightingMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressNoLongerTargetedInsultMessage, "SuppressNoLongerTargetedInsultMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressInsultingSpreeEndedMessage, "SuppressInsultingSpreeEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressTargetedInsultStreamEndedMessage, "SuppressTargetedInsultStreamEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressFoodBingeEndedMessage, "SuppressFoodBingeEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressNoLongerBingingOnDrugMessage, "SuppressNoLongerBingingOnDrugMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressBerserkEndedMessage, "SuppressBerserkEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressFireStartingEndedMessage, "SuppressFireStartingEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressJailbreakerEndedMessage, "SuppressJailbreakerEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressSlaughtererEndedMessage, "SuppressSlaughtererEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressMurderousRageEndedMessage, "SuppressMurderousRageEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressGiveUpReturnedMessage, "SuppressGiveUpReturnedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressTantrumEndedMessage, "SuppressTantrumEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressRedirectedAngerMessage, "SuppressRedirectedAngerMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressSadisticRageEndedMessage, "SuppressSadisticRageEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressCorpseObsessionEndedMessage, "SuppressCorpseObsessionEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressWanderSadEndedMessage, "SuppressWanderSadEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressHideInRoomEndedMessage, "SuppressHideInRoomEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressPsychoticWanderEndedMessage, "SuppressPsychoticWanderEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressConfusedEndedMessage, "SuppressConfusedEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressPanicFleeEndedMessage, "SuppressPanicFleeEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressManhunterEndedMessage, "SuppressManhunterEndedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressNewBondRelationMessage, "SuppressNewBondRelationMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressNewBondRelationNewNameMessage, "SuppressNewBondRelationNewNameMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressFoodPoisoningMessage, "SuppressFoodPoisoningMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressRoamerLeavingMessage, "SuppressRoamerLeavingMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressHiveReproducedMessage, "SuppressHiveReproducedMessage", defaultValue: false);
            Scribe_Values.Look(ref SuppressTraderCaravanLeavingMessage, "SuppressTraderCaravanLeavingMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressTraderCaravanDismissedMessage, "SuppressTraderCaravanDismissedMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressCompSpawnerSpawnedItemMessage, "SuppressCompSpawnerSpawnedItemMessage",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressFishCaughtInTrap, "SuppressFishCaughtInTrap", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfCold, "SuppressPlantDiedOfCold", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfRotUnharvested, "SuppressPlantDiedOfRotUnharvested",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfRotLight, "SuppressPlantDiedOfRotLight", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfRot, "SuppressPlantDiedOfRot", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfPoison, "SuppressPlantDiedOfPoison", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfBlight, "SuppressPlantDiedOfBlight", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfPollution, "SuppressPlantDiedOfPollution", defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfNoPollution, "SuppressPlantDiedOfNoPollution",
                defaultValue: false);
            Scribe_Values.Look(ref SuppressPlantDiedOfRotPollutedTerrain, "SuppressPlantDiedOfRotPollutedTerrain",
                defaultValue: false);
#if RIMWORLD_1_6
            Scribe_Values.Look(ref SuppressPlantDiedOfVacuum, "SuppressPlantDiedOfVacuum", defaultValue: false);
            Scribe_Values.Look(ref SuppressEspInjuredMessage, "SuppressEspInjuredMessage", defaultValue: false);
#endif
            Scribe_Values.Look(ref SuppressMinifiedTreeDied, "SuppressMinifiedTreeDied", defaultValue: false);
            Scribe_Values.Look(ref SuppressRottedAwayInStorage, "SuppressRottedAwayInStorage", defaultValue: false);
            Scribe_Values.Look(ref SuppressDeterioratedAway, "SuppressDeterioratedAway", defaultValue: false);
            Scribe_Values.Look(ref SuppressWornApparelDeterioratedAway, "SuppressWornApparelDeterioratedAway",
                defaultValue: false);
            Scribe_Collections.Look(ref SuppressLetterIds, "SuppressLetterIds", LookMode.Value);
            EnsureSuppressLetterIds();
            bool legacySurgeryFailedLetter = false;
            Scribe_Values.Look(ref legacySurgeryFailedLetter, "SuppressSurgeryFailedLetter", defaultValue: false);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && legacySurgeryFailedLetter)
            {
                SuppressLetterIds.Add("SurgeryFailed");
            }

            Scribe_Collections.Look(ref SuppressAlertIds, "SuppressAlertIds", LookMode.Value);
            EnsureSuppressAlertIds();

            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                ApplyObsoleteFixesResetOnGameStart();
                ApplyObsoletePatchesResetOnGameStart();
            }
        }
    }
}
