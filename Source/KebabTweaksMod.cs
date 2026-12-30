using System;
using HarmonyLib;
using HSK.KebabTweaks.KebabSwitches;
using UnityEngine;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Combined kebab tweaks mod: kebab switches and the listed Harmony fixes in one package,
    /// one Harmony id, per-feature settings. Each feature keeps its own source file. Disabling
    /// this mod in the RimWorld mod list disables every bundled feature. If a superseded
    /// standalone package is still active, that feature's Harmony is skipped and a warning is logged.
    ///
    /// Сборный мод kebab tweaks: kebab switches и перечисленные Harmony-фиксы в одном пакете,
    /// один Harmony id, настройки по фичам. Каждый feature остаётся в своём .cs. Выключение
    /// этого мода в списке модов RimWorld отключает все встроенные фичи. Если устаревший
    /// отдельный package всё ещё активен - Harmony этой фичи пропускается и пишется предупреждение.
    /// </summary>
    public class KebabTweaksMod : Mod
    {
        public const string HarmonyId = "kebabebak.hsk.kebab.tweaks";

        /// <summary>
        /// One Harmony instance for kebabebak.hsk.kebab.tweaks. Reused for ctor early hooks
        /// (UXE path Prefix, CE Extended Loadout medicine-label transpiler) and the later
        /// feature apply pass so the same id is not constructed twice (Dubs Analyzer otherwise
        /// attributes the delayed LongEvent callback to mscorlib and warns).
        ///
        /// Один экземпляр Harmony для kebabebak.hsk.kebab.tweaks. Переиспользуется для ранних
        /// хуков в ctor (Prefix пути UXE, transpiler подписи медицины CE Extended Loadout) и
        /// позднего apply фич, чтобы не создавать тот же id дважды (иначе Dubs Analyzer
        /// приписывает отложенный LongEvent к mscorlib и выдаёт предупреждение).
        /// </summary>
        private static Harmony harmony;

        private readonly KebabTweaksSettings settings;

        public KebabTweaksMod(ModContentPack content)
            : base(content)
        {
            settings = GetSettings<KebabTweaksSettings>();
            WorkTabSearchFeatures.LoadSaveStore(content);
            harmony = new Harmony(HarmonyId);
            try
            {
                SettingsAudit.Install(harmony);
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks] Settings audit poller failed: " + ex);
            }
            if (KebabTweaksSettings.EnableUnifiedXmlPathFix
                && !SupersededStandaloneMods.IsActive(SupersededStandaloneMods.UnifiedXmlPathFix))
            {
                KebabTweaksSettings.AppliedUnifiedXmlPathFix = true;
                try
                {
                    UnifiedXmlPathFixFeatures.ApplyEarly(harmony);
                }
                catch (Exception ex)
                {
                    Log.Error("[HSK kebab tweaks] Failed to apply Unified Xml path fix early: " + ex);
                }
            }
            else
            {
                KebabTweaksSettings.AppliedUnifiedXmlPathFix = KebabTweaksSettings.EnableUnifiedXmlPathFix;
            }

            if (KebabTweaksSettings.EnableCeExtendedLoadoutMedicineLabelFix)
            {
                KebabTweaksSettings.AppliedCeExtendedLoadoutMedicineLabelFix = true;
                try
                {
                    CeExtendedLoadoutMedicineLabelFixFeatures.ApplyEarly(harmony);
                }
                catch (Exception ex)
                {
                    Log.Error(
                        "[HSK kebab tweaks] Failed to apply CE Extended Loadout medicine label fix early: " + ex);
                }
            }
            else
            {
                KebabTweaksSettings.AppliedCeExtendedLoadoutMedicineLabelFix =
                    KebabTweaksSettings.EnableCeExtendedLoadoutMedicineLabelFix;
            }

            try
            {
                ParanoidPerfectionistFeatures.Apply(harmony);
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks] Failed to apply paranoid perfectionist early: " + ex);
            }

            LongEventHandler.ExecuteWhenFinished(ApplyAllFeatures);
        }

        /// <summary>
        /// Applies kebab switches and each bundled patch, skipping any feature whose superseded
        /// standalone mod is still active.
        ///
        /// Применяет kebab switches и каждый встроенный патч, пропуская фичи с активным
        /// устаревшим отдельным модом.
        /// </summary>
        private static void ApplyAllFeatures()
        {
            try
            {
                if (harmony == null)
                {
                    Log.Error("[HSK kebab tweaks] Harmony instance missing; feature apply skipped.");
                    return;
                }

                HugsLibLogPathFixFeatures.NoteLoadFinished();
                FixSymptomProbe.Ensure();
                KebabTweaksSettings.ApplyObsoleteFixesResetOnGameStart();
                KebabTweaksSettings.ApplyObsoletePatchesResetOnGameStart();
                KebabTweaksSettings.ApplySymptomBucketCurrentDefaultsOnce();
                try
                {
                    SettingsAudit.Publish();
                }
                catch (Exception auditEx)
                {
                    Log.Error("[HSK kebab tweaks] Settings audit failed: " + auditEx);
                }

                if (SupersededStandaloneMods.IsActive(SupersededStandaloneMods.KebabSwitches))
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.KebabSwitches,
                        "Notifications",
                        "standalone mod still active: " + SupersededStandaloneMods.KebabSwitches);
                }
                else
                {
                    KebabSwitchesFeatures.Apply(harmony);
                }

                // Live-toggle (Harmony applied when not superseded; Enable* gated inside hooks).
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCatCrazyTime,
                    KebabTweaksSettings.IsCatCrazyTimeEnabled(), SupersededStandaloneMods.CatCrazyTime,
                    "CatCrazyTimeFeatures", () => CatCrazyTimeFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCatFloorSleep,
                    KebabTweaksSettings.EnableCatFloorSleep, SupersededStandaloneMods.CatFloorSleep,
                    "CatFloorSleepFeatures", () => CatFloorSleepFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedArmorRacksAssignFix,
                    KebabTweaksSettings.EnableArmorRacksAssignFix,
                    SupersededStandaloneMods.ArmorRacksAssignFix, "ArmorRacksAssignFixFeatures",
                    () => ArmorRacksAssignFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedStorageSettingsAllowedToAcceptFix,
                    KebabTweaksSettings.EnableStorageSettingsAllowedToAcceptFix, null,
                    "StorageSettingsAllowedToAcceptFixFeatures",
                    () => StorageSettingsAllowedToAcceptFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCeRunForCoverDestFix,
                    KebabTweaksSettings.EnableCeRunForCoverDestFix,
                    SupersededStandaloneMods.CeRunForCoverDestFix, "CeRunForCoverDestFixFeatures",
                    () => CeRunForCoverDestFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCeProjectileNullSoundFix,
                    KebabTweaksSettings.EnableCeProjectileNullSoundFix, null,
                    "CeProjectileNullSoundFixFeatures",
                    () => CeProjectileNullSoundFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedFishTableTypeListFix,
                    KebabTweaksSettings.EnableFishTableTypeListFix,
                    SupersededStandaloneMods.FishTableTypeListFix, "FishTableTypeListFixFeatures",
                    () => FishTableTypeListFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedGetActiveRitualsFix,
                    KebabTweaksSettings.EnableGetActiveRitualsFix,
                    SupersededStandaloneMods.GetActiveRitualsFix, "GetActiveRitualsFixFeatures",
                    () => GetActiveRitualsFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedGrowerCutTrees,
                    KebabTweaksSettings.IsGrowerCutTreesPatchEnabled(), SupersededStandaloneMods.GrowerCutTrees,
                    "GrowerCutTreesFeatures", () => GrowerCutTreesFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedIdleErrorWanderFix,
                    KebabTweaksSettings.EnableIdleErrorWanderFix,
                    SupersededStandaloneMods.IdleErrorWanderFix, "IdleErrorWanderFixFeatures",
                    () => IdleErrorWanderFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedHospitalityGuestApparelOptimizeFix,
                    KebabTweaksSettings.EnableHospitalityGuestApparelOptimizeFix, null,
                    "HospitalityGuestApparelOptimizeFixFeatures",
                    () => HospitalityGuestApparelOptimizeFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedLowTpsPawnDump,
                    KebabTweaksSettings.EnableLowTpsPawnDump, SupersededStandaloneMods.LowTpsPawnDump,
                    "LowTpsPawnDumpFeatures", () => LowTpsPawnDumpFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedIdleWorkSearchCooldown,
                    KebabTweaksSettings.EnableIdleWorkSearchCooldown, null,
                    "IdleWorkSearchCooldownFeatures",
                    () => IdleWorkSearchCooldownFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedAllowedAreaLock,
                    KebabTweaksSettings.EnableAllowedAreaLock, null,
                    "AllowedAreaLockFeatures",
                    () => AllowedAreaLockFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedParanoidPerfectionist,
                    KebabTweaksSettings.EnableParanoidPerfectionist, null,
                    "ParanoidPerfectionistFeatures",
                    () => ParanoidPerfectionistFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedDrillLimitPatch,
                    KebabTweaksSettings.EnableDrillLimitPatch, null,
                    "DrillLimitFeatures",
                    () => DrillLimitFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedStartingCorpsesNoHaul,
                    KebabTweaksSettings.EnableStartingCorpsesNoHaul, null,
                    "StartingCorpsesNoHaulFeatures",
                    () => StartingCorpsesNoHaulFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedTakeFromMending,
                    KebabTweaksSettings.EnableTakeFromMending, SupersededStandaloneMods.TakeFromMending,
                    "TakeFromMendingFeatures", () => TakeFromMendingFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedApparelPolicyLoadFix,
                    KebabTweaksSettings.EnableApparelPolicyLoadFix, null,
                    "ApparelPolicyLoadFixFeatures", () => ApparelPolicyLoadFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedBillRenamePrefill,
                    KebabTweaksSettings.EnableBillRenamePrefill, null,
                    "BillRenamePrefillFeatures", () => BillRenamePrefillFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedNumbersLoadDefaultFallback,
                    KebabTweaksSettings.EnableNumbersLoadDefaultFallback, null,
                    "NumbersLoadDefaultFallbackFeatures",
                    () => NumbersLoadDefaultFallbackFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedTradeCaravanLordFix,
                    KebabTweaksSettings.EnableTradeCaravanLordFix,
                    SupersededStandaloneMods.TradeCaravanLordFix, "TradeCaravanLordFixFeatures",
                    () => TradeCaravanLordFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedTraderCaravanStayFix,
                    KebabTweaksSettings.EnableTraderCaravanStayFix, null,
                    "TraderCaravanStayFixFeatures",
                    () => TraderCaravanStayFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedRatkinMercenaryAgeFix,
                    KebabTweaksSettings.EnableRatkinMercenaryAgeFix, null,
                    "RatkinMercenaryAgeFixFeatures",
                    () => RatkinMercenaryAgeFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCompressibleOverlapFix,
                    KebabTweaksSettings.EnableCompressibleOverlapFix, null,
                    "CompressibleOverlapFixFeatures",
                    () => CompressibleOverlapFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedAllowToolHaulUrgentlyNreFix,
                    KebabTweaksSettings.EnableAllowToolHaulUrgentlyNreFix, null,
                    "AllowToolHaulUrgentlyNreFixFeatures",
                    () => AllowToolHaulUrgentlyNreFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedDubsAnalyzerBeginUpdateFix,
                    KebabTweaksSettings.EnableDubsAnalyzerBeginUpdateFix, null,
                    "DubsAnalyzerBeginUpdateFixFeatures",
                    () => DubsAnalyzerBeginUpdateFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedDebugLogSplitterDragFix,
                    KebabTweaksSettings.EnableDebugLogSplitterDragFix, null,
                    "DebugLogSplitterDragFixFeatures",
                    () => DebugLogSplitterDragFixFeatures.Apply(harmony));

                // Restart required (transpilers): apply only when enabled at load and not superseded.
                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedPtgMedicalCare,
                    KebabTweaksSettings.EnablePtgMedicalCare, SupersededStandaloneMods.PtgMedicalCare,
                    "PtgMedicalCareFeatures", () => PtgMedicalCareFeatures.Apply(harmony));
                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedSeedsPleaseSowFix,
                    KebabTweaksSettings.IsSeedsPleaseSowFixEnabled(),
                    SupersededStandaloneMods.SeedsPleaseSowFix, "SeedsPleaseSowFixFeatures",
                    () => SeedsPleaseSowFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedNeanderthalChiefLeaderFix,
                    KebabTweaksSettings.IsNeanderthalChiefLeaderFixEnabled(),
                    SupersededStandaloneMods.NeanderthalChiefLeaderFix,
                    "NeanderthalChiefLeaderFixFeatures",
                    () => NeanderthalChiefLeaderFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedDominantIngredientStuffFix,
                    KebabTweaksSettings.IsDominantIngredientStuffFixEnabled(), null,
                    "DominantIngredientStuffFixFeatures",
                    () => DominantIngredientStuffFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedStartingPawnChildAgeFix,
                    KebabTweaksSettings.IsStartingPawnChildAgeFixEnabled(), null,
                    "StartingPawnChildAgeFixFeatures",
                    () => StartingPawnChildAgeFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedStartingPawnNameFix,
                    KebabTweaksSettings.IsStartingPawnNameFixEnabled(), null,
                    "StartingPawnNameFixFeatures",
                    () => StartingPawnNameFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedAndroidEnlightenFix,
                    KebabTweaksSettings.EnableAndroidEnlightenFix, null,
                    "AndroidEnlightenFixFeatures",
                    () => AndroidEnlightenFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedWikiRimCompat,
                    KebabTweaksSettings.EnableWikiRimCompat, null,
                    "WikiRimCompatFeatures",
                    () => WikiRimCompatFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCombatExtendedCompat,
                    KebabTweaksSettings.EnableCombatExtendedCompat, null,
                    "CombatExtendedLeaveGunFeatures",
                    () => CombatExtendedLeaveGunFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedSaveSettingsLoadFix,
                    KebabTweaksSettings.EnableSaveSettingsLoadFix, null,
                    "SaveSettingsLoadFixFeatures",
                    () => SaveSettingsLoadFixFeatures.Apply(harmony));

                // XML DefInjected + Rule_String typo safety (no settings toggle).
                OdysseyRuTradersGuildNamerFixFeatures.Apply(harmony);
                OdysseyRuRuleKeywordFixFeatures.Apply(harmony);

                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedMapPreviewRngBaselineFix,
                    KebabTweaksSettings.EnableMapPreviewRngBaselineFix,
                    SupersededStandaloneMods.MapPreviewRngBaselineFix,
                    "MapPreviewRngBaselineFixFeatures",
                    () => MapPreviewRngBaselineFixFeatures.Apply(harmony));

                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedMainMenuBgFitFix,
                    KebabTweaksSettings.IsMainMenuBgFitFixEnabled(),
                    SupersededStandaloneMods.MainMenuBgFitFix,
                    "MainMenuBgFitFixFeatures",
                    () => MainMenuBgFitFixFeatures.Apply(harmony));

                ToggleableReadoutsGuiFixFeatures.NoteIfMissing();
                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedToggleableReadoutsGuiFix,
                    KebabTweaksSettings.IsToggleableReadoutsGuiFixEnabled(),
                    null,
                    FeatureAvailability.ToggleableReadouts,
                    () => ToggleableReadoutsGuiFixFeatures.Apply(harmony));

                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedRimatomicsGuidancePanelFix,
                    KebabTweaksSettings.EnableRimatomicsGuidancePanelFix,
                    SupersededStandaloneMods.RimatomicsGuidancePanelFix,
                    "RimatomicsGuidancePanelFixFeatures",
                    () => RimatomicsGuidancePanelFixFeatures.Apply(harmony));

                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedUfFillExtraIngredientsFix,
                    KebabTweaksSettings.IsUfFillExtraIngredientsFixEnabled(), null,
                    "UfFillExtraIngredientsFixFeatures",
                    () => UfFillExtraIngredientsFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedBurnWeaponBillFix,
                    KebabTweaksSettings.IsBurnWeaponBillFixEnabled(), null,
                    "BurnWeaponBillFixFeatures",
                    () => BurnWeaponBillFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedBreachAxeWorkAmountFix,
                    KebabTweaksSettings.IsBreachAxeWorkAmountFixEnabled(), null,
                    "BreachAxeWorkAmountFixFeatures",
                    () => BreachAxeWorkAmountFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedRawFungusBillFix,
                    KebabTweaksSettings.IsRawFungusBillFixEnabled(), null,
                    "RawFungusBillFixFeatures",
                    () => RawFungusBillFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedAnomalyEspFleeFix,
                    KebabTweaksSettings.IsAnomalyEspFleeFixEnabled(), null,
                    "AnomalyEspFleeFixFeatures",
                    () => AnomalyEspFleeFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedStratumSolarRoofEnergyTabFix,
                    KebabTweaksSettings.EnableStratumSolarRoofEnergyTabFix, null,
                    "StratumSolarRoofEnergyTabFixFeatures",
                    () => StratumSolarRoofEnergyTabFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedArchitectInfoBoxFpsFix,
                    KebabTweaksSettings.IsArchitectInfoBoxFpsFixEnabled(), null,
                    "ArchitectInfoBoxFpsFixFeatures",
                    () => ArchitectInfoBoxFpsFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedRimatomicsHelFpsFix,
                    KebabTweaksSettings.IsRimatomicsHelFpsFixEnabled(), null,
                    FeatureAvailability.RimatomicsHel,
                    () => RimatomicsHelFpsFixFeatures.Apply(harmony));
                DiseaseComplicationFixFeatures.NoteIfMissing();
                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedDiseaseComplicationFix,
                    KebabTweaksSettings.IsDiseaseComplicationFixEnabled(), null,
                    FeatureAvailability.DiseaseComplication,
                    () => DiseaseComplicationFixFeatures.Apply(harmony));
                TraitGainFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedTraitGainFix,
                    KebabTweaksSettings.IsTraitGainFixEnabled(), null,
                    FeatureAvailability.TraitGain,
                    () => TraitGainFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedSoldPawnExitGoodwillFix,
                    KebabTweaksSettings.IsSoldPawnExitGoodwillFixEnabled(), null,
                    "SoldPawnExitGoodwillFixFeatures",
                    () => SoldPawnExitGoodwillFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedFactionBombardmentOneSideFix,
                    KebabTweaksSettings.IsFactionBombardmentOneSideFixEnabled(), null,
                    FeatureAvailability.FactionBombardment,
                    () => FactionBombardmentOneSideFixFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedTurretUndraftLastShotFix,
                    KebabTweaksSettings.IsTurretUndraftLastShotFixEnabled(), null,
                    FeatureAvailability.TurretUndraftLastShot,
                    () => TurretUndraftLastShotFixFeatures.Apply(harmony));

                HugsLibLogPathFixFeatures.NoteIfMissing();
                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedHugsLibLogPathFix,
                    KebabTweaksSettings.IsHugsLibLogPathFixEnabled(),
                    null,
                    FeatureAvailability.HugsLibLogPath,
                    () => HugsLibLogPathFixFeatures.Apply(harmony));
                WikiRimRecipeCountFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedWikiRimRecipeCountFix,
                    KebabTweaksSettings.IsWikiRimRecipeCountFixEnabled(), null,
                    FeatureAvailability.WikiRimRecipeCount,
                    () => WikiRimRecipeCountFixFeatures.Apply(harmony));
                TerrainUnderBuildingsFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedTerrainUnderBuildingsFix,
                    KebabTweaksSettings.IsTerrainUnderBuildingsFixEnabled(), null,
                    FeatureAvailability.TerrainUnderBuildings,
                    () => TerrainUnderBuildingsFixFeatures.Apply(harmony));
                HandlerFoodDropFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedHandlerFoodDropFix,
                    KebabTweaksSettings.IsHandlerFoodDropFixEnabled(), null,
                    FeatureAvailability.HandlerFoodDrop,
                    () => HandlerFoodDropFixFeatures.Apply(harmony));
                RoofDamageAndFireFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedRoofDamageAndFireFix,
                    KebabTweaksSettings.IsRoofDamageAndFireFixEnabled(), null,
                    FeatureAvailability.RoofDamageAndFire,
                    () => RoofDamageAndFireFixFeatures.Apply(harmony));
                CraftableArmorsResearchFixFeatures.NoteIfMissing();
                ApplyRestartUnlessSuperseded(ref KebabTweaksSettings.AppliedCraftableArmorsResearchFix,
                    KebabTweaksSettings.IsCraftableArmorsResearchFixEnabled(), null,
                    FeatureAvailability.CraftableArmorsResearch,
                    () => CraftableArmorsResearchFixFeatures.Apply(harmony));
                SkyfallerOpenLandingRoofFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedSkyfallerOpenLandingRoofFix,
                    KebabTweaksSettings.IsSkyfallerOpenLandingRoofFixEnabled(), null,
                    FeatureAvailability.SkyfallerOpenLanding,
                    () => SkyfallerOpenLandingRoofFixFeatures.Apply(harmony));
                LoggingWoodLeaveFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedLoggingWoodLeaveFix,
                    KebabTweaksSettings.IsLoggingWoodLeaveFixEnabled(), null,
                    FeatureAvailability.LoggingWoodLeave,
                    () => LoggingWoodLeaveFixFeatures.Apply(harmony));
                ThickRoofRepairFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedThickRoofRepairFix,
                    KebabTweaksSettings.IsThickRoofRepairFixEnabled(), null,
                    FeatureAvailability.ThickRoofRepair,
                    () => ThickRoofRepairFixFeatures.Apply(harmony));
                PrisonerCaravanArmLocksFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedPrisonerCaravanWeaponFix,
                    KebabTweaksSettings.IsPrisonerCaravanWeaponFixEnabled(), null,
                    FeatureAvailability.PrisonerCaravanWeapon,
                    () => PrisonerCaravanArmLocksFixFeatures.Apply(harmony));
                FishingBaitPickupFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedFishingBaitPickupFix,
                    KebabTweaksSettings.IsFishingBaitPickupFixEnabled(), null,
                    FeatureAvailability.FishingBaitPickup,
                    () => FishingBaitPickupFixFeatures.Apply(harmony));
                LocksPetDoorFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedLocksPetDoorFix,
                    KebabTweaksSettings.IsLocksPetDoorFixEnabled(), null,
                    FeatureAvailability.LocksPetDoor,
                    () => LocksPetDoorFixFeatures.Apply(harmony));
                FormingCaravanDoorFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedFormingCaravanDoorFix,
                    KebabTweaksSettings.IsFormingCaravanDoorFixEnabled(), null,
                    FeatureAvailability.FormingCaravanDoor,
                    () => FormingCaravanDoorFixFeatures.Apply(harmony));
                CellDoorFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCellDoorFix,
                    KebabTweaksSettings.IsCellDoorFixEnabled(), null,
                    FeatureAvailability.CellDoor,
                    () => CellDoorFixFeatures.Apply(harmony));
                DevToolbarIconFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedDevToolbarIconFix,
                    KebabTweaksSettings.IsDevToolbarIconFixEnabled(), null,
                    FeatureAvailability.DevToolbar,
                    () => DevToolbarIconFixFeatures.Apply(harmony));
                RenameEverythingSettingsSaveFixFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedRenameEverythingSettingsSaveFix,
                    KebabTweaksSettings.IsRenameEverythingSettingsSaveFixEnabled(), null,
                    FeatureAvailability.RenameEverythingSettingsSave,
                    () => RenameEverythingSettingsSaveFixFeatures.Apply(harmony));
                CommunicableDiseasesSettingsSaveFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCommunicableDiseasesSettingsSave,
                    KebabTweaksSettings.IsCommunicableDiseasesSettingsSaveEnabled(), null,
                    FeatureAvailability.CommunicableDiseasesSettingsSave,
                    () => CommunicableDiseasesSettingsSaveFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedArchitectSearchResearchPatch,
                    KebabTweaksSettings.IsArchitectSearchResearchPatchEnabled(), null,
                    "ArchitectSearchResearchPatchFeatures",
                    () => ArchitectSearchResearchPatchFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedMonumentMaterialOnMapPatch,
                    KebabTweaksSettings.IsMonumentMaterialOnMapPatchEnabled(), null,
                    FeatureAvailability.MonumentMaterials,
                    () => MonumentMaterialOnMapPatchFeatures.Apply(harmony));
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedOverlayMaskFlammability,
                    KebabTweaksSettings.IsOverlayMaskFlammabilityEnabled(), null,
                    FeatureAvailability.OverlayMaskFlammability,
                    () => OverlayMaskFlammabilityPatchFeatures.Apply(harmony));
                DevCompleteBillFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedDevCompleteBill,
                    KebabTweaksSettings.IsDevCompleteBillEnabled(), null,
                    FeatureAvailability.DevCompleteBill,
                    () => DevCompleteBillFeatures.Apply(harmony));
                CaravanCommonSenseFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedCaravanCommonSense,
                    KebabTweaksSettings.IsCaravanCommonSenseEnabled(), null,
                    FeatureAvailability.CaravanCommonSense,
                    () => CaravanCommonSenseFeatures.Apply(harmony));
                PetsSleepWithColonistsFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedPetsSleepWithColonists,
                    KebabTweaksSettings.IsPetsSleepWithColonistsEnabled(), null,
                    FeatureAvailability.PetsSleepWithColonists,
                    () => PetsSleepWithColonistsFeatures.Apply(harmony));
                WorkTabSearchFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedWorkTabSearch,
                    KebabTweaksSettings.IsWorkTabSearchEnabled(), null,
                    FeatureAvailability.WorkTabSearch,
                    () => WorkTabSearchFeatures.Apply(harmony));
                KebabStyleModSettingsFeatures.NoteIfMissing();
                ApplyLiveUnlessSuperseded(ref KebabTweaksSettings.AppliedKebabStyleModSettings,
                    KebabTweaksSettings.IsKebabStyleModSettingsEnabled(), null,
                    "KebabStyleModSettingsFeatures",
                    () => KebabStyleModSettingsFeatures.Apply(harmony));

                Log.Message("[HSK kebab tweaks] Feature apply pass finished.");
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks] Failed to apply features: " + ex);
            }
        }

        private static void ApplyLiveUnlessSuperseded(
            ref bool appliedAtLoad,
            bool enabled,
            string supersededPackageId,
            string name,
            Action apply)
        {
            ApplyUnlessSuperseded(supersededPackageId, name, apply, restartStyle: false,
                ref appliedAtLoad, enabled);
        }

        private static void ApplyRestartUnlessSuperseded(
            ref bool appliedAtLoad,
            bool enabled,
            string supersededPackageId,
            string name,
            Action apply)
        {
            ApplyUnlessSuperseded(supersededPackageId, name, apply, restartStyle: true,
                ref appliedAtLoad, enabled);
        }

        /// <summary>
        /// Skips Harmony when the superseded standalone package is active and logs one warning.
        /// Otherwise live patches always install hooks; restart patches install only when enabled.
        ///
        /// Пропускает Harmony, если активен устаревший отдельный package, и пишет одно
        /// предупреждение. Иначе live всегда ставит хуки; restart - только если enable на загрузке.
        /// </summary>
        private static void ApplyUnlessSuperseded(
            string supersededPackageId,
            string name,
            Action apply,
            bool restartStyle,
            ref bool appliedAtLoad,
            bool enabled)
        {
            if (SupersededStandaloneMods.IsActive(supersededPackageId))
            {
                // Keep Applied* aligned with Enable* so yellow restart outline does not fire.
                appliedAtLoad = enabled;
                FeatureAvailability.SkipHandled(
                    name,
                    name,
                    "standalone mod still active: " + supersededPackageId);
                return;
            }

            if (restartStyle)
            {
                appliedAtLoad = enabled;
                if (!enabled)
                {
                    Log.Message(
                        $"[HSK kebab tweaks] {name} skipped (disabled in settings; restart to enable).");
                    return;
                }
            }
            else
            {
                appliedAtLoad = enabled;
            }

            try
            {
                apply();
            }
            catch (TypeLoadException ex)
            {
                FeatureAvailability.SkipHandled(
                    name,
                    name,
                    "required type was not loaded (" + ex.TypeName + ")");
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks] " + name + " failed to apply: " + ex);
            }
        }

        public override string SettingsCategory()
        {
            return "KebabTweaks.SettingsCategory".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            settings.DrawSettings(inRect);
        }
    }
}
