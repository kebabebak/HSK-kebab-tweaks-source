using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Runtime leftover vs current for probe-capable Obsolete candidates, plus partial
    /// relevance for Craft Stuff / Fermenter Fill / SeedsPlease Sow. Reads known defs or
    /// original method IL once per launch. Closed → Obsolete default off. Partial → current
    /// with a suffix. Alive or Unknown → current, no suffix, do not force-disable.
    ///
    /// Рантайм leftover / current для фиксов, которые могут устареть, плюс частичная
    /// актуальность Craft Stuff / Fermenter Fill / SeedsPlease Sow. Читает известные дефы
    /// или IL оригинала один раз за запуск. Closed → Устаревшие, default off. Partial →
    /// актуальные с суффиксом. Alive или Unknown → актуальные без суффикса, принудительно
    /// не гасить.
    /// </summary>
    public static class FixSymptomProbe
    {
        const float BreachAxeMissingWorkToMakeMax = 1.01f;
        const int CraftStuffPartialRelevancePercent = 25;
        const int UfFillPartialRelevancePercent = 65;
        const int SeedsPleaseSowPartialRelevancePercent = 40;
        const string SeedsPleaseDriverTypeName =
            "SeedsPlease.JobDriver_PlantSowWithSeeds";
        const string SkDominantIngredientPrefixTypeName =
            "SK.Patch_Toils_Recipe_CalculateDominantIngredient";
        const string UfFillJobDriverTypeName = "UniversalFermenterSK.JobDriver_FillUF";
        const string UfFillJobDriverTypeNameAlt = "UniversalFermenter.JobDriver_FillUF";
        const string UfFillAbortWithoutConsumingMarker =
            "Aborting job without consuming them";
        const string SkEnemySelfPreservationPatchTypeName =
            "SK.EnemySelfPreservationPatch";
        const string EspPawnPostApplyDamageTypeName =
            "MUR_ESP.Pawn_PostApplyDamage";
        const string CorunanPersonNamerDefName = "NamerPersonCorunanEN";
        const string SkPawnGeneratorPatchesTypeName = "SK.PawnGeneratorPatches";
        const string SkPawnGeneratorChildAgeMethodName = "PawnGenerator_GenerateRandomAge";
        const string SkFactionLeaderGenerationTypeName = "SK.FactionLeaderGenerationPatches";
        const string GrowerClearZoneDefName = "GrowerClearZone";
        const string GrowerClearZoneTypeName = "SeedsPlease.WorkGiver_GrowerClearZone";
        const string GrowerSowWithSeedsTypeName = "SeedsPlease.WorkGiver_GrowerSowWithSeeds";
        const string SkFlammabilityOverlayTypeName = "SK.FlammabilityOverlay";
        const string SkFlammabilityOverlayComponentTypeName = "SK.FlammabilityOverlayComponent";
        const string SkFlammabilityOverlayMapComponentTypeName = "SK.FlammabilityOverlayMapComponent";
        const int GrowerClearZoneMinPriority = 110;
        const string LoggingWoodSkTypeName = "SK.RaidExtensionLoggingWoodPatches";
        const string LoggingWoodGiverTypeName = "SR.ModRimWorld.RaidExtension.JobGiverTakeWoodExit";
        const string LoggingWoodPackageId = "SR.ModRimworld.RaidExtension";
        const string RimThemesBackgroundPatchTypeName = "RimThemesLite.UI_BackgroundMain_Patch";
        const string ArchitectInfoBoxPatchTypeName = "SK.Patch_ArchitectCategoryTab_DoInfoBox";
        const string ArchitectInfoBoxCacheFieldName = "_cache";
        const string ArchitectInfoBoxTargetMethodName = "TargetMethod";
        const string RimatomicsHelTypeName = "Rimatomics.Building_HEL";
        const string RimatomicsBetterHelTypeName = "SK.Rimatomic_BetterHEL";
        const string RimatomicsBetterHelMethodName = "TryFindNewTarget";
        const string SkSoldPawnExitGoodwillTypeName = "SK.Patch_SoldPawnExitGoodwill";
        const string SkSoldPawnExitGoodwillMethodName = "Pawn_PreTraded";
        const string SoldPawnTendFieldName = "timesGuestTendedToByPlayer";
        const string FactionBombardmentUtilityTypeName =
            "SR.ModRimWorld.FactionalWar.PawnGroupMakerUtility";
        const string FactionBombardmentSkTypeName = "SK.FactionalWarPawnGroupPatches";
        const string FactionBombardmentFillMethodName = "FillEmptyGroup";
        const string FactionBombardmentParmsName = "pawnGroupMakerParms";
        const string TurretGunCeTypeName = "CombatExtended.Building_TurretGunCE";
        const string TurretGunCePatchesTypeName = "SK.TurretGunCEPatches";
        const string TurretGunCeBeginBurstMethodName = "Building_TurretGunCE_BeginBurst";
        const string TurretUndraftCePackageId = "CETeam.CombatExtended";

        static bool catCrazyTimeProbed;
        static bool catCrazyTimeLeftover;
        static bool startingPawnNameProbed;
        static bool startingPawnNameLeftover;
        static bool startingPawnChildAgeProbed;
        static bool startingPawnChildAgeLeftover;
        static bool tribalLeaderProbed;
        static bool tribalLeaderLeftover;
        static bool craftStuffProbed;
        static bool craftStuffLeftover;
        static bool craftStuffPartial;
        static bool seedsPleaseSowProbed;
        static bool seedsPleaseSowLeftover;
        static bool seedsPleaseSowPartial;
        static bool defsProbed;
        static bool burnWeaponLeftover;
        static bool breachAxeLeftover;
        static bool rawFungusLeftover;
        static bool ufFillProbed;
        static bool ufFillLeftover;
        static bool ufFillPartial;
        static bool anomalyEspProbed;
        static bool anomalyEspLeftover;
        static bool mainMenuBgFitProbed;
        static bool mainMenuBgFitLeftover;
        static bool readoutGuiProbed;
        static bool readoutGuiLeftover;
        static bool architectInfoBoxProbed;
        static bool architectInfoBoxLeftover;
        static bool rimatomicsHelProbed;
        static bool rimatomicsHelLeftover;
        static bool rimatomicsHelWalksAllThings;
        static bool rimatomicsHelScanUnrecognized;
        static MethodInfo rimatomicsHelScanMethod;
        static bool diseaseComplicationProbed;
        static bool diseaseComplicationLeftover;
        static bool billRenamePrefillProbed;
        static bool billRenamePrefillLeftover;
        static bool armorRacksAssignProbed;
        static bool armorRacksAssignLeftover;
        static bool dubsAnalyzerBeginUpdateProbed;
        static bool dubsAnalyzerBeginUpdateLeftover;
        static bool takeFromMendingProbed;
        static bool takeFromMendingLeftover;
        static bool fishTableTypeListProbed;
        static bool fishTableTypeListLeftover;
        static bool ptgMedicalCareProbed;
        static bool ptgMedicalCareLeftover;
        static bool ratkinMercenaryAgeProbed;
        static bool ratkinMercenaryAgeLeftover;
        static bool traitGainProbed;
        static bool traitGainLeftover;
        static bool soldPawnExitProbed;
        static bool soldPawnExitLeftover;
        static bool factionBombardmentProbed;
        static bool factionBombardmentLeftover;
        static bool architectSearchResearchProbed;
        static bool architectSearchResearchLeftover;
        static bool growerCutTreesProbed;
        static bool growerCutTreesLeftover;
        static bool overlayMaskFlammabilityProbed;
        static bool overlayMaskFlammabilityLeftover;
        static bool turretUndraftProbed;
        static bool turretUndraftLeftover;
        static bool hugsLibLogPathProbed;
        static bool hugsLibLogPathLeftover;
        static bool wikiRimRecipeCountProbed;
        static bool wikiRimRecipeCountLeftover;
        static bool terrainUnderBuildingsProbed;
        static bool terrainUnderBuildingsLeftover;
        static bool handlerFoodDropProbed;
        static bool handlerFoodDropLeftover;
        static bool roofDamageProbed;
        static bool roofDamageLeftover;
        static bool skyfallerOpenLandingProbed;
        static bool skyfallerOpenLandingLeftover;
        static bool loggingWoodLeaveProbed;
        static bool loggingWoodLeaveLeftover;
        static bool thickRoofRepairProbed;
        static bool thickRoofRepairLeftover;
        static bool craftableArmorsLeftover;
        static bool logged;

        /// <summary>
        /// Refreshes leftover flags when defs exist. Idempotent per launch.
        ///
        /// Обновляет leftover-флаги, когда дефы есть. Повторные вызовы за запуск безвредны.
        /// </summary>
        public static void Ensure()
        {
            ProbeCatCrazyTimeIfNeeded();
            ProbeCraftStuffIfNeeded();
            ProbeSeedsPleaseSowIfNeeded();
            ProbeStartingPawnNameIfNeeded();
            ProbeStartingPawnChildAgeIfNeeded();
            ProbeTribalLeaderIfNeeded();
            ProbeArchitectInfoBoxIfNeeded();
            ProbeRimatomicsHelIfNeeded();
            ProbeDiseaseComplicationIfNeeded();
            ProbeBillRenamePrefillIfNeeded();
            ProbeArmorRacksAssignIfNeeded();
            ProbeDubsAnalyzerBeginUpdateIfNeeded();
            ProbeTakeFromMendingIfNeeded();
            ProbeFishTableTypeListIfNeeded();
            ProbePtgMedicalCareIfNeeded();
            ProbeRatkinMercenaryAgeIfNeeded();
            ProbeTraitGainIfNeeded();
            ProbeSoldPawnExitGoodwillIfNeeded();
            ProbeFactionBombardmentOneSideIfNeeded();
            ProbeTurretUndraftLastShotIfNeeded();
            ProbeArchitectSearchResearchIfNeeded();
            ProbeGrowerCutTreesIfNeeded();
            ProbeOverlayMaskFlammabilityIfNeeded();
            ProbeUfFillIfNeeded();
            ProbeAnomalyEspFleeIfNeeded();
            ProbeMainMenuBgFitIfNeeded();
            ProbeReadoutGuiIfNeeded();
            ProbeHugsLibLogPathIfNeeded();
            ProbeWikiRimRecipeCountIfNeeded();
            ProbeTerrainUnderBuildingsIfNeeded();
            ProbeHandlerFoodDropIfNeeded();
            ProbeRoofDamageAndFireIfNeeded();
            ProbeSkyfallerOpenLandingIfNeeded();
            ProbeLoggingWoodLeaveIfNeeded();
            ProbeThickRoofRepairIfNeeded();
            ProbeDefBackedFixesIfNeeded();
            LogOnce();
        }

        public static bool IsCatCrazyTimeLeftover()
        {
            Ensure();
            return catCrazyTimeLeftover;
        }

        public static bool IsCraftStuffFixLeftover()
        {
            Ensure();
            return craftStuffLeftover;
        }

        /// <summary>
        /// Header suffix for Craft Stuff: 0 leftover, 25 when SK already filters CanMake but
        /// still picks random or ingredients[0], null when the SK Prefix is absent or has no
        /// CanMake (omit = 100%).
        ///
        /// Суффикс Craft Stuff: 0 leftover, 25 если SK уже фильтрует CanMake, но ещё берёт
        /// random или ingredients[0], null если Prefix SK нет или в нём нет CanMake (без
        /// суффикса = 100%).
        /// </summary>
        public static int? GetCraftStuffRelevancePercent()
        {
            Ensure();
            if (craftStuffLeftover)
            {
                return 0;
            }

            if (craftStuffPartial)
            {
                return CraftStuffPartialRelevancePercent;
            }

            return null;
        }

        public static bool IsSeedsPleaseSowFixLeftover()
        {
            Ensure();
            return seedsPleaseSowLeftover;
        }

        public static bool IsStartingPawnNameFixLeftover()
        {
            Ensure();
            return startingPawnNameLeftover;
        }

        public static bool IsStartingPawnChildAgeFixLeftover()
        {
            Ensure();
            return startingPawnChildAgeLeftover;
        }

        public static bool IsNeanderthalChiefLeaderFixLeftover()
        {
            Ensure();
            return tribalLeaderLeftover;
        }

        public static bool IsArchitectInfoBoxFpsFixLeftover()
        {
            Ensure();
            return architectInfoBoxLeftover;
        }

        public static bool IsArchitectSearchResearchPatchLeftover()
        {
            Ensure();
            return architectSearchResearchLeftover;
        }

        public static bool IsGrowerCutTreesPatchLeftover()
        {
            Ensure();
            return growerCutTreesLeftover;
        }

        public static bool IsOverlayMaskFlammabilityPatchLeftover()
        {
            Ensure();
            return overlayMaskFlammabilityLeftover;
        }

        public static bool IsRimatomicsHelFpsFixLeftover()
        {
            Ensure();
            return rimatomicsHelLeftover;
        }

        /// <summary>
        /// The loaded SK.Rimatomic_BetterHEL.TryFindNewTarget that still calls ListerThings.get_AllThings.
        /// Null when that call is gone, the method is missing, or the body could not be read.
        ///
        /// Загруженный SK.Rimatomic_BetterHEL.TryFindNewTarget, который ещё вызывает ListerThings.get_AllThings.
        /// Null, если этого вызова нет, метод пропал или тело не прочиталось.
        /// </summary>
        public static MethodInfo RimatomicsHelAllThingsMethod()
        {
            Ensure();
            return rimatomicsHelWalksAllThings ? rimatomicsHelScanMethod : null;
        }

        /// <summary>
        /// True when Rimatomics is loaded and the HSK scan is neither the AllThings walk nor the
        /// MeteorIncoming / RazorRainIncoming ThingsOfDef pair. The skip prefix must not be installed.
        ///
        /// Истина, когда Rimatomics загружен, а обход HSK - не AllThings и не пара ThingsOfDef для
        /// MeteorIncoming / RazorRainIncoming. Prefix, который пропускает метод, ставить нельзя.
        /// </summary>
        public static bool RimatomicsHelScanUnrecognized()
        {
            Ensure();
            return rimatomicsHelScanUnrecognized;
        }

        public static bool IsDiseaseComplicationFixLeftover()
        {
            Ensure();
            return diseaseComplicationLeftover;
        }

        public static bool IsBillRenamePrefillLeftover()
        {
            Ensure();
            return billRenamePrefillLeftover;
        }

        public static bool IsArmorRacksAssignFixLeftover()
        {
            Ensure();
            return armorRacksAssignLeftover;
        }

        public static bool IsDubsAnalyzerBeginUpdateFixLeftover()
        {
            Ensure();
            return dubsAnalyzerBeginUpdateLeftover;
        }

        public static bool IsTakeFromMendingLeftover()
        {
            Ensure();
            return takeFromMendingLeftover;
        }

        public static bool IsFishTableTypeListFixLeftover()
        {
            Ensure();
            return fishTableTypeListLeftover;
        }

        public static bool IsPtgMedicalCareLeftover()
        {
            Ensure();
            return ptgMedicalCareLeftover;
        }

        public static bool IsRatkinMercenaryAgeFixLeftover()
        {
            Ensure();
            return ratkinMercenaryAgeLeftover;
        }

        public static bool IsSoldPawnExitGoodwillFixLeftover()
        {
            Ensure();
            return soldPawnExitLeftover;
        }

        public static bool IsFactionBombardmentOneSideFixLeftover()
        {
            Ensure();
            return factionBombardmentLeftover;
        }

        public static bool IsTurretUndraftLastShotFixLeftover()
        {
            Ensure();
            return turretUndraftLeftover;
        }

        public static bool IsTraitGainFixLeftover()
        {
            Ensure();
            return traitGainLeftover;
        }

        /// <summary>
        /// True when SeedsPlease IsCellOpenForSowingPlantOfType already loads Zone_Growing.allowSow
        /// (hop Closed or leftover). allowSow postfix should no-op; TargetB transpilers still run
        /// while leftover is false.
        ///
        /// True, если IsCellOpenForSowingPlantOfType уже грузит Zone_Growing.allowSow (hop Closed
        /// или leftover). Postfix allowSow должен молчать; транспайлеры TargetB ещё работают,
        /// пока leftover false.
        /// </summary>
        public static bool IsSeedsPleaseSowHopClosed()
        {
            Ensure();
            return seedsPleaseSowLeftover || seedsPleaseSowPartial;
        }

        /// <summary>
        /// Header suffix for SeedsPlease Sow: 0 leftover, 40 when hop already reads allowSow but
        /// MakeNewToils still loads Job.targetB, null when hop is still open (omit = 100%).
        ///
        /// Суффикс SeedsPlease Sow: 0 leftover, 40 если hop уже читает allowSow, но MakeNewToils
        /// ещё грузит Job.targetB, null если hop ещё открыт (без суффикса = 100%).
        /// </summary>
        public static int? GetSeedsPleaseSowRelevancePercent()
        {
            Ensure();
            if (seedsPleaseSowLeftover)
            {
                return 0;
            }

            if (seedsPleaseSowPartial)
            {
                return SeedsPleaseSowPartialRelevancePercent;
            }

            return null;
        }

        public static bool IsBurnWeaponBillFixLeftover()
        {
            Ensure();
            return burnWeaponLeftover;
        }

        public static bool IsBreachAxeWorkAmountFixLeftover()
        {
            Ensure();
            return breachAxeLeftover;
        }

        public static bool IsRawFungusBillFixLeftover()
        {
            Ensure();
            return rawFungusLeftover;
        }

        public static bool IsUfFillFixLeftover()
        {
            Ensure();
            return ufFillLeftover;
        }

        public static bool IsAnomalyEspFleeFixLeftover()
        {
            Ensure();
            return anomalyEspLeftover;
        }

        public static bool IsMainMenuBgFitFixLeftover()
        {
            Ensure();
            return mainMenuBgFitLeftover;
        }

        public static bool IsToggleableReadoutsGuiFixLeftover()
        {
            Ensure();
            return readoutGuiLeftover;
        }

        public static bool IsHugsLibLogPathFixLeftover()
        {
            Ensure();
            return hugsLibLogPathLeftover;
        }

        public static bool IsWikiRimRecipeCountFixLeftover()
        {
            Ensure();
            return wikiRimRecipeCountLeftover;
        }

        public static bool IsTerrainUnderBuildingsFixLeftover()
        {
            Ensure();
            return terrainUnderBuildingsLeftover;
        }

        public static bool IsHandlerFoodDropFixLeftover()
        {
            Ensure();
            return handlerFoodDropLeftover;
        }

        public static bool IsRoofDamageAndFireFixLeftover()
        {
            Ensure();
            return roofDamageLeftover;
        }

        public static bool IsSkyfallerOpenLandingRoofFixLeftover()
        {
            Ensure();
            return skyfallerOpenLandingLeftover;
        }

        public static bool IsLoggingWoodLeaveFixLeftover()
        {
            Ensure();
            return loggingWoodLeaveLeftover;
        }

        public static bool IsThickRoofRepairFixLeftover()
        {
            Ensure();
            return thickRoofRepairLeftover;
        }

        public static bool IsCraftableArmorsResearchFixLeftover()
        {
            Ensure();
            return craftableArmorsLeftover;
        }

        /// <summary>
        /// Header suffix for Fermenter Fill: 0 leftover, 65 when CommitIngredients still aborts
        /// extra stacks after IngredientPortion RemainingCount or get_RemainingCount, null when
        /// that abort exists without that call (omit = 100%) or commit/driver is missing.
        ///
        /// Суффикс Fermenter Fill: 0 leftover, 65 если CommitIngredients всё ещё рвёт лишние
        /// стаки после RemainingCount или get_RemainingCount у IngredientPortion, null если abort
        /// есть без этого вызова (без суффикса = 100%) или нет commit/драйвера.
        /// </summary>
        public static int? GetUfFillRelevancePercent()
        {
            Ensure();
            if (ufFillLeftover)
            {
                return 0;
            }

            if (ufFillPartial)
            {
                return UfFillPartialRelevancePercent;
            }

            return null;
        }

        public static bool DefBackedProbesReady
        {
            get
            {
                return defsProbed;
            }
        }

        public static bool HasAnyLeftover()
        {
            if (IsCatCrazyTimeLeftover() || IsCraftStuffFixLeftover() ||
                IsSeedsPleaseSowFixLeftover() || IsStartingPawnNameFixLeftover() ||
                IsStartingPawnChildAgeFixLeftover() || IsNeanderthalChiefLeaderFixLeftover())
            {
                return true;
            }

            if (IsUfFillFixLeftover() || IsBurnWeaponBillFixLeftover() ||
                IsBreachAxeWorkAmountFixLeftover() || IsRawFungusBillFixLeftover() ||
                IsAnomalyEspFleeFixLeftover() || IsMainMenuBgFitFixLeftover() ||
                IsToggleableReadoutsGuiFixLeftover() || IsArchitectInfoBoxFpsFixLeftover() ||
                IsRimatomicsHelFpsFixLeftover() || IsDiseaseComplicationFixLeftover() ||
                IsArmorRacksAssignFixLeftover() || IsDubsAnalyzerBeginUpdateFixLeftover() ||
                IsTakeFromMendingLeftover() ||
                IsFishTableTypeListFixLeftover() || IsPtgMedicalCareLeftover() ||
                IsRatkinMercenaryAgeFixLeftover() ||
                IsTraitGainFixLeftover() ||
                IsSoldPawnExitGoodwillFixLeftover() ||
                IsFactionBombardmentOneSideFixLeftover() ||
                IsTurretUndraftLastShotFixLeftover() ||
                IsHugsLibLogPathFixLeftover() ||
                IsWikiRimRecipeCountFixLeftover() ||
                IsTerrainUnderBuildingsFixLeftover() ||
                IsHandlerFoodDropFixLeftover() ||
                IsRoofDamageAndFireFixLeftover() ||
                IsSkyfallerOpenLandingRoofFixLeftover() ||
                IsLoggingWoodLeaveFixLeftover() ||
                IsThickRoofRepairFixLeftover() ||
                IsCraftableArmorsResearchFixLeftover())
            {
                return true;
            }

            return false;
        }

        static void ProbeCatCrazyTimeIfNeeded()
        {
            if (catCrazyTimeProbed)
            {
                return;
            }

            catCrazyTimeProbed = true;
            // A typeof token for JobDriver_CrazyTime JIT-fails the caller when that type is absent.
            if (AccessTools.TypeByName("SK.JobDriver_CrazyTime") == null)
            {
                catCrazyTimeLeftover = false;
                return;
            }

            catCrazyTimeLeftover = ProbeCatCrazyTimeClosed();
        }

        static void ProbeCraftStuffIfNeeded()
        {
            if (craftStuffProbed)
            {
                return;
            }

            craftStuffProbed = true;
            craftStuffLeftover = false;
            craftStuffPartial = false;
            ProbeCraftStuffBucket();
        }

        static void ProbeSeedsPleaseSowIfNeeded()
        {
            if (seedsPleaseSowProbed)
            {
                return;
            }

            seedsPleaseSowProbed = true;
            seedsPleaseSowLeftover = false;
            seedsPleaseSowPartial = false;
            ProbeSeedsPleaseSowBucket();
        }

        static void ProbeStartingPawnNameIfNeeded()
        {
            if (startingPawnNameProbed)
            {
                return;
            }

            if (DefDatabase<RulePackDef>.DefCount == 0)
            {
                return;
            }

            startingPawnNameProbed = true;
            startingPawnNameLeftover = ProbeStartingPawnNameClosed();
        }

        static void ProbeStartingPawnChildAgeIfNeeded()
        {
            if (startingPawnChildAgeProbed)
            {
                return;
            }

            startingPawnChildAgeProbed = true;
            startingPawnChildAgeLeftover = ProbeStartingPawnChildAgeClosed();
        }

        static void ProbeTribalLeaderIfNeeded()
        {
            if (tribalLeaderProbed)
            {
                return;
            }

            tribalLeaderProbed = true;
            tribalLeaderLeftover = ProbeTribalLeaderClosed();
        }

        static void ProbeArchitectInfoBoxIfNeeded()
        {
            if (architectInfoBoxProbed)
            {
                return;
            }

            architectInfoBoxProbed = true;
            architectInfoBoxLeftover = ProbeArchitectInfoBoxClosed();
        }

        static void ProbeRimatomicsHelIfNeeded()
        {
            if (rimatomicsHelProbed)
            {
                return;
            }

            rimatomicsHelProbed = true;
            rimatomicsHelLeftover = false;
            rimatomicsHelWalksAllThings = false;
            rimatomicsHelScanUnrecognized = false;
            rimatomicsHelScanMethod = null;
            try
            {
                ReadRimatomicsHelScan();
            }
            catch (Exception ex)
            {
                rimatomicsHelLeftover = false;
                rimatomicsHelWalksAllThings = false;
                rimatomicsHelScanMethod = null;
                rimatomicsHelScanUnrecognized = AccessTools.TypeByName(RimatomicsHelTypeName) != null;
                Log.Warning("[HSK kebab tweaks] High-energy laser frame rate probe failed: " + ex.GetType().Name);
            }
        }

        static void ProbeArchitectSearchResearchIfNeeded()
        {
            if (architectSearchResearchProbed)
            {
                return;
            }

            architectSearchResearchProbed = true;
            architectSearchResearchLeftover = ProbeArchitectSearchResearchClosed();
        }

        /// <summary>
        /// Closed when GrowerClearZone is a Growing giver at priority 110 or higher and
        /// WorkGiver_GrowerSowWithSeeds.JobOnCell calls TakesZoneCut on that class.
        /// SeedsPlease absent, or the def or the call missing, stays current.
        ///
        /// Closed, если GrowerClearZone - giver выращивания с приоритетом 110 или выше и
        /// WorkGiver_GrowerSowWithSeeds.JobOnCell вызывает TakesZoneCut этого класса.
        /// Без SeedsPlease, без дефа или без вызова строка остаётся актуальной.
        /// </summary>
        static void ProbeGrowerCutTreesIfNeeded()
        {
            if (growerCutTreesProbed)
            {
                return;
            }

            if (DefDatabase<WorkGiverDef>.DefCount == 0)
            {
                return;
            }

            growerCutTreesProbed = true;
            growerCutTreesLeftover = ProbeGrowerCutTreesClosed();
        }

        /// <summary>
        /// Closed when loaded Core SK already has any one of SK.FlammabilityOverlay,
        /// SK.FlammabilityOverlayComponent, or SK.FlammabilityOverlayMapComponent.
        /// Those types are the overlay from the Hardcore SK flammability mask. Core SK
        /// absent, or none of the types present, stays current.
        ///
        /// Closed, когда в загруженном Core SK уже есть любой из SK.FlammabilityOverlay,
        /// SK.FlammabilityOverlayComponent или SK.FlammabilityOverlayMapComponent.
        /// Эти типы - оверлей маски воспламеняемости Hardcore SK. Без Core SK или без
        /// этих типов строка остаётся актуальной.
        /// </summary>
        static void ProbeOverlayMaskFlammabilityIfNeeded()
        {
            if (overlayMaskFlammabilityProbed)
            {
                return;
            }

            overlayMaskFlammabilityProbed = true;
            overlayMaskFlammabilityLeftover = ProbeOverlayMaskFlammabilityClosed();
        }

        static bool ProbeOverlayMaskFlammabilityClosed()
        {
            try
            {
                return AccessTools.TypeByName(SkFlammabilityOverlayTypeName) != null
                    || AccessTools.TypeByName(SkFlammabilityOverlayComponentTypeName) != null
                    || AccessTools.TypeByName(SkFlammabilityOverlayMapComponentTypeName) != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        static bool ProbeGrowerCutTreesClosed()
        {
            WorkGiverDef clearDef = DefDatabase<WorkGiverDef>.GetNamedSilentFail(GrowerClearZoneDefName);
            if (clearDef == null || clearDef.priorityInType < GrowerClearZoneMinPriority)
            {
                return false;
            }

            if (clearDef.workType == null || clearDef.workType.defName != "Growing")
            {
                return false;
            }

            if (clearDef.giverClass == null || clearDef.giverClass.FullName != GrowerClearZoneTypeName)
            {
                return false;
            }

            Type sow = AccessTools.TypeByName(GrowerSowWithSeedsTypeName);
            MethodInfo jobOnCell = sow == null ? null : AccessTools.Method(sow, "JobOnCell");
            return MethodCalls(jobOnCell, clearDef.giverClass, "TakesZoneCut");
        }

        /// <summary>
        /// Closed when the loaded Architect Sense search prefix calls Prefs.get_DevMode and get_Visible.
        /// That is the visibility cut: hidden projects stay out of search, and developer mode still
        /// searches them. Architect Sense absent stays current, because vanilla Matches still ignores Visible.
        ///
        /// Closed, когда загруженный префикс поиска Architect Sense вызывает Prefs.get_DevMode и get_Visible.
        /// Это отсечение по видимости: скрытые проекты не ищутся, а режим разработчика их всё ещё ищет.
        /// Без Architect Sense строка остаётся актуальной: ванильный Matches по-прежнему не смотрит Visible.
        /// </summary>
        static bool ProbeArchitectSearchResearchClosed()
        {
            Type patch = AccessTools.TypeByName(
                "ArchitectSense.HarmonyPatches+ArchitectCategoryTab_Matches_Patch");
            if (patch == null)
            {
                return false;
            }

            bool callsDevMode = false;
            bool callsVisible = false;
            MethodInfo[] methods = patch.GetMethods(
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            for (int i = 0; i < methods.Length; i++)
            {
                if (MethodCalls(methods[i], typeof(Prefs), "get_DevMode"))
                {
                    callsDevMode = true;
                }

                if (MethodCallsName(methods[i], "get_Visible"))
                {
                    callsVisible = true;
                }
            }

            return callsDevMode && callsVisible;
        }

        /// <summary>
        /// Closed when Diseases+ IsReady already passes get_Severity, and that compare runs only
        /// while the mod type is loaded. Core SK is read only after DependentModMissing. A player
        /// who enabled Diseases+ stays on the severity result. Absent mod without Core SK stays
        /// current and veiled.
        ///
        /// Closed, если IsReady в Diseases+ уже передаёт get_Severity, и это сравнение только
        /// пока тип мода загружен. Core SK читается только после DependentModMissing. Игрок,
        /// включивший Diseases+, остаётся на результате тяжести. Без мода и без Core SK строка
        /// остаётся актуальной и затемняется.
        /// </summary>
        static void ProbeDiseaseComplicationIfNeeded()
        {
            if (diseaseComplicationProbed)
            {
                return;
            }

            diseaseComplicationProbed = true;
            if (DiseaseComplicationFixFeatures.DependentModMissing())
            {
                diseaseComplicationLeftover = CoreSkActive();
                return;
            }

            diseaseComplicationLeftover =
                DiseaseComplicationFixFeatures.ReadOriginalCompare() ==
                DiseaseSeverityCompare.CurrentSeverity;
        }

        /// <summary>
        /// Core SK is read only after Bill Rename's own dependency check says Better Workbench
        /// Management is absent. A loaded dialog stays current.
        ///
        /// Core SK читается только после своей проверки зависимости Bill Rename, если Better
        /// Workbench Management нет. Загруженный диалог остаётся актуальным.
        /// </summary>
        static void ProbeBillRenamePrefillIfNeeded()
        {
            if (billRenamePrefillProbed)
            {
                return;
            }

            billRenamePrefillProbed = true;
            billRenamePrefillLeftover = BillRenamePrefillFeatures.DependentModMissing() && CoreSkActive();
        }

        /// <summary>
        /// Core SK is read only after Armor Racks' own dependency check says the assignable comp
        /// is absent. A loaded comp stays current, including when later members are missing.
        ///
        /// Core SK читается только после своей проверки зависимости Armor Racks, если компонента
        /// назначения нет. Загруженный компонент остаётся актуальным, даже если дальше не хватает членов.
        /// </summary>
        static void ProbeArmorRacksAssignIfNeeded()
        {
            if (armorRacksAssignProbed)
            {
                return;
            }

            armorRacksAssignProbed = true;
            armorRacksAssignLeftover = ArmorRacksAssignFixFeatures.DependentModMissing() && CoreSkActive();
        }

        /// <summary>
        /// Core SK is read only after Dubs Analyzer's own dependency check says ProfileController
        /// is absent. A loaded controller stays current, including when later members are missing.
        ///
        /// Core SK читается только после своей проверки зависимости Dubs Analyzer, если
        /// ProfileController нет. Загруженный контроллер остаётся актуальным, даже если дальше
        /// не хватает членов.
        /// </summary>
        static void ProbeDubsAnalyzerBeginUpdateIfNeeded()
        {
            if (dubsAnalyzerBeginUpdateProbed)
            {
                return;
            }

            dubsAnalyzerBeginUpdateProbed = true;
            dubsAnalyzerBeginUpdateLeftover =
                DubsAnalyzerBeginUpdateFixFeatures.DependentModMissing() && CoreSkActive();
        }

        /// <summary>
        /// Core SK is read only after Take From Mending's own dependency check says Take It To
        /// Storage! is absent. Loaded extra-bill types stay current.
        ///
        /// Core SK читается только после своей проверки зависимости Take From Mending, если
        /// Take It To Storage! нет. Загруженные типы extra-bill остаются актуальными.
        /// </summary>
        static void ProbeTakeFromMendingIfNeeded()
        {
            if (takeFromMendingProbed)
            {
                return;
            }

            takeFromMendingProbed = true;
            takeFromMendingLeftover = TakeFromMendingFeatures.DependentModMissing() && CoreSkActive();
        }

        /// <summary>
        /// Core SK is read only after Table Type List's own dependency check says Performance Fish
        /// is absent. A resolved type-list stays current.
        ///
        /// Core SK читается только после своей проверки зависимости Table Type List, если
        /// Performance Fish нет. Найденный type-list остаётся актуальным.
        /// </summary>
        static void ProbeFishTableTypeListIfNeeded()
        {
            if (fishTableTypeListProbed)
            {
                return;
            }

            fishTableTypeListProbed = true;
            fishTableTypeListLeftover = FishTableTypeListFixFeatures.DependentModMissing() && CoreSkActive();
        }

        /// <summary>
        /// Core SK is read only after Medical Care's own dependency check says Grouped Pawns Lists
        /// is absent. A loaded medical column stays current, including when later members are missing.
        ///
        /// Core SK читается только после своей проверки зависимости Medical Care, если Grouped
        /// Pawns Lists нет. Загруженная колонка остаётся актуальной, даже если дальше не хватает членов.
        /// </summary>
        static void ProbePtgMedicalCareIfNeeded()
        {
            if (ptgMedicalCareProbed)
            {
                return;
            }

            ptgMedicalCareProbed = true;
            ptgMedicalCareLeftover = PtgMedicalCareFeatures.DependentModMissing() && CoreSkActive();
        }

        /// <summary>
        /// Core SK is read only after Mercenary Age's own dependency check says RatkinMercenary
        /// is absent. Waits until pawn kinds exist. A loaded kind stays current.
        ///
        /// Core SK читается только после своей проверки зависимости Mercenary Age, если
        /// RatkinMercenary нет. Ждёт, пока виды пешек загружены. Загруженный вид остаётся актуальным.
        /// </summary>
        static void ProbeRatkinMercenaryAgeIfNeeded()
        {
            if (ratkinMercenaryAgeProbed)
            {
                return;
            }

            if (DefDatabase<PawnKindDef>.DefCount == 0)
            {
                return;
            }

            ratkinMercenaryAgeProbed = true;
            ratkinMercenaryAgeLeftover =
                RatkinMercenaryAgeFixFeatures.DependentModMissing() && CoreSkActive();
        }

        static bool CoreSkActive()
        {
            return ModsConfig.IsActive("skyarkhangel.HSK");
        }

        /// <summary>
        /// Closed when either loaded counter is present. SK.TraitChangerMapComponent must subclass
        /// MapComponent, tick, store checkColonistCannibal, and contain 1200 and 2200 in that tick.
        /// HSK.TraitGrowth.TraitGrowthMapComponent must subclass MapComponent and tick, its Tick
        /// IL must contain 1200 and 2200, and PawnGrowthState must store cannibalExposure.
        /// Absent both stays current.
        ///
        /// Closed, если загружен любой из счётчиков. SK.TraitChangerMapComponent должен наследовать
        /// MapComponent, тикать, хранить checkColonistCannibal и содержать 1200 и 2200 в этом тике.
        /// HSK.TraitGrowth.TraitGrowthMapComponent должен наследовать MapComponent и тикать, IL его
        /// Tick должен содержать 1200 и 2200, а PawnGrowthState должен хранить cannibalExposure.
        /// Нет обоих - строка актуальна.
        /// </summary>
        static void ProbeTraitGainIfNeeded()
        {
            if (traitGainProbed)
            {
                return;
            }

            traitGainProbed = true;
            traitGainLeftover = TraitGainFixFeatures.UpstreamTraitChangerPresent();
        }

        /// <summary>
        /// Closed only when Building_HEL is loaded and one SK.Rimatomic_BetterHEL.TryFindNewTarget
        /// passes a ref LocalTargetInfo, its body reads, it loads SK.ThingDefOfLocal.MeteorIncoming
        /// and RazorRainIncoming, it calls ListerThings.ThingsOfDef, and it does not call
        /// ListerThings.get_AllThings. Any other shape stays current. A missing method is not Closed.
        ///
        /// Closed только когда Building_HEL загружен и один SK.Rimatomic_BetterHEL.TryFindNewTarget
        /// принимает ref LocalTargetInfo, тело читается, грузит SK.ThingDefOfLocal.MeteorIncoming
        /// и RazorRainIncoming, вызывает ListerThings.ThingsOfDef и не вызывает
        /// ListerThings.get_AllThings. Любая другая форма остаётся актуальной. Пропавший метод не Closed.
        /// </summary>
        static void ReadRimatomicsHelScan()
        {
            if (AccessTools.TypeByName(RimatomicsHelTypeName) == null)
            {
                return;
            }

            Type better = AccessTools.TypeByName(RimatomicsBetterHelTypeName);
            if (better == null)
            {
                return;
            }

            MethodInfo method = DeclaredMethod(better, RimatomicsBetterHelMethodName);
            if (method == null || !HasRefLocalTarget(method))
            {
                rimatomicsHelScanUnrecognized = true;
                return;
            }

            byte[] il = method.GetMethodBody()?.GetILAsByteArray();
            if (il == null)
            {
                rimatomicsHelScanUnrecognized = true;
                return;
            }

            bool walksAllThings = false;
            bool callsThingsOfDef = false;
            bool loadsMeteor = false;
            bool loadsRazor = false;
            if (!TryReadHelScanCalls(method, il, ref walksAllThings, ref callsThingsOfDef, ref loadsMeteor, ref loadsRazor))
            {
                rimatomicsHelScanUnrecognized = true;
                return;
            }

            if (walksAllThings)
            {
                rimatomicsHelWalksAllThings = true;
                rimatomicsHelScanMethod = method;
                return;
            }

            if (callsThingsOfDef && loadsMeteor && loadsRazor)
            {
                rimatomicsHelLeftover = true;
                return;
            }

            rimatomicsHelScanUnrecognized = true;
        }

        /// <summary>
        /// Reads call and static-field tokens. False when an instruction length is not known,
        /// so a later rewrite is not treated as the ThingsOfDef pair.
        ///
        /// Читает токены вызовов и статических полей. Ложь, если длина инструкции неизвестна,
        /// чтобы поздняя перепись не сошла за пару ThingsOfDef.
        /// </summary>
        static bool TryReadHelScanCalls(
            MethodInfo method,
            byte[] il,
            ref bool walksAllThings,
            ref bool callsThingsOfDef,
            ref bool loadsMeteor,
            ref bool loadsRazor)
        {
            int index = 0;
            while (index < il.Length)
            {
                if (!TryInstructionLength(il, index, out int length))
                {
                    return false;
                }

                byte op = il[index];
                if ((op == 0x28 || op == 0x6F) && length >= 5)
                {
                    NoteHelCall(method.Module, il, index, ref walksAllThings, ref callsThingsOfDef);
                }
                else if (op == 0x7E && length >= 5)
                {
                    NoteHelField(method.Module, il, index, ref loadsMeteor, ref loadsRazor);
                }

                index += length;
            }

            return true;
        }

        static void NoteHelCall(
            Module module,
            byte[] il,
            int index,
            ref bool walksAllThings,
            ref bool callsThingsOfDef)
        {
            try
            {
                MethodBase resolved = module.ResolveMethod(BitConverter.ToInt32(il, index + 1));
                if (resolved == null || !IsListerThings(resolved.DeclaringType))
                {
                    return;
                }

                if (resolved.Name == "get_AllThings")
                {
                    walksAllThings = true;
                }
                else if (resolved.Name == nameof(ListerThings.ThingsOfDef))
                {
                    callsThingsOfDef = true;
                }
            }
            catch (Exception)
            {
            }
        }

        static void NoteHelField(Module module, byte[] il, int index, ref bool loadsMeteor, ref bool loadsRazor)
        {
            try
            {
                FieldInfo resolved = module.ResolveField(BitConverter.ToInt32(il, index + 1));
                if (resolved == null || resolved.DeclaringType == null ||
                    resolved.DeclaringType.FullName != "SK.ThingDefOfLocal")
                {
                    return;
                }

                if (resolved.Name == "MeteorIncoming")
                {
                    loadsMeteor = true;
                }
                else if (resolved.Name == "RazorRainIncoming")
                {
                    loadsRazor = true;
                }
            }
            catch (Exception)
            {
            }
        }

        static bool IsListerThings(Type type)
        {
            return type == typeof(ListerThings) || (type != null && type.FullName == "Verse.ListerThings");
        }

        static bool HasRefLocalTarget(MethodInfo method)
        {
            ParameterInfo[] parameters = method.GetParameters();
            Type byRef = typeof(LocalTargetInfo).MakeByRefType();
            for (int i = 0; i < parameters.Length; i++)
            {
                if (parameters[i].ParameterType == byRef)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Closed when SK.Patch_ArchitectCategoryTab_DoInfoBox has _cache and TargetMethod.
        /// Alive when that type or either member is absent (the loaded Core_SK still calls
        /// TruncateHeight without a dictionary).
        ///
        /// Closed, если у SK.Patch_ArchitectCategoryTab_DoInfoBox есть _cache и TargetMethod.
        /// Alive, если типа или любого из членов нет (загруженный Core_SK всё ещё зовёт
        /// TruncateHeight без словаря).
        /// </summary>
        static bool ProbeArchitectInfoBoxClosed()
        {
            Type sk = AccessTools.TypeByName(ArchitectInfoBoxPatchTypeName);
            if (sk == null)
            {
                return false;
            }

            return AccessTools.Field(sk, ArchitectInfoBoxCacheFieldName) != null
                && AccessTools.Method(sk, ArchitectInfoBoxTargetMethodName) != null;
        }

        /// <summary>
        /// Closed when a method on SK.FactionLeaderGenerationPatches calls
        /// set_MustBeCapableOfViolence and PawnGenerator.GeneratePawn. Alive when that type
        /// is absent or no method does both (the loaded Core_SK still leaves the leader
        /// request incapable of filtering Violent-disabled pawns before the skill check).
        ///
        /// Closed, если метод SK.FactionLeaderGenerationPatches вызывает
        /// set_MustBeCapableOfViolence и PawnGenerator.GeneratePawn. Alive, если типа нет
        /// или ни один метод не делает оба вызова (загруженный Core_SK всё ещё не отсекает
        /// пешек с выключенным Violent до проверки навыка).
        /// </summary>
        static bool ProbeTribalLeaderClosed()
        {
            Type sk = AccessTools.TypeByName(SkFactionLeaderGenerationTypeName);
            if (sk == null)
            {
                return false;
            }

            bool closed = false;
            ForEachDeclaredMethod(sk, method =>
            {
                if (closed)
                {
                    return;
                }

                if (MethodCallsNamed(method, "set_MustBeCapableOfViolence") &&
                    MethodCalls(method, typeof(PawnGenerator), nameof(PawnGenerator.GeneratePawn)))
                {
                    closed = true;
                }
            });
            return closed;
        }

        /// <summary>
        /// Closed when SK.PawnGeneratorPatches.PawnGenerator_GenerateRandomAge stores
        /// PawnGenerationRequest.FixedBiologicalAge. Alive or Unknown when that type or
        /// setter call is absent (1.5, or an Alpha that still leaves Child age to the kind floor).
        ///
        /// Closed, если SK.PawnGeneratorPatches.PawnGenerator_GenerateRandomAge пишет
        /// PawnGenerationRequest.FixedBiologicalAge. Alive или Unknown, если типа или вызова
        /// сеттера нет (1.5 или Alpha, где возраст Child всё ещё упирается в пол kind).
        /// </summary>
        static bool ProbeStartingPawnChildAgeClosed()
        {
            Type sk = AccessTools.TypeByName(SkPawnGeneratorPatchesTypeName);
            if (sk == null)
            {
                return false;
            }

            MethodInfo method = AccessTools.Method(sk, SkPawnGeneratorChildAgeMethodName);
            return MethodCallsNamed(method, "set_FixedBiologicalAge");
        }

        /// <summary>
        /// Closed when the loaded Core_SK sale hook stores 0 in the tend counter and passes
        /// false to guest.Released. Alive when that type or either write is absent.
        ///
        /// Closed, если загруженный хук продажи Core_SK пишет 0 в счётчик лечений и передаёт
        /// false в guest.Released. Alive, если этого типа или любой из записей нет.
        /// </summary>
        static void ProbeSoldPawnExitGoodwillIfNeeded()
        {
            if (soldPawnExitProbed)
            {
                return;
            }

            soldPawnExitProbed = true;
            soldPawnExitLeftover = ProbeSoldPawnExitGoodwillClosed();
        }

        static bool ProbeSoldPawnExitGoodwillClosed()
        {
            Type sk = AccessTools.TypeByName(SkSoldPawnExitGoodwillTypeName);
            if (sk == null)
            {
                return false;
            }

            MethodInfo method = AccessTools.Method(sk, SkSoldPawnExitGoodwillMethodName);
            if (method == null || method.GetMethodBody() == null)
            {
                return false;
            }

            return MethodStoresZeroToField(method, SoldPawnTendFieldName)
                && MethodPassesFalseTo(method, "set_Released");
        }

        /// <summary>
        /// Closed when Factional War is loaded and either site is already in
        /// SK.FactionalWarPawnGroupPatches. FillEmptyGroup takes pawnGroupMakerParms and calls
        /// MaxPawnCost, or a method on that type calls LordManager.RemoveLord. One site turns
        /// the whole fix off. Factional War absent, or that type absent, stays current.
        ///
        /// Closed, если Factional War загружен и хотя бы одно место уже есть в
        /// SK.FactionalWarPawnGroupPatches. FillEmptyGroup принимает pawnGroupMakerParms и зовёт
        /// MaxPawnCost, либо метод этого типа зовёт LordManager.RemoveLord. Одного места хватает,
        /// чтобы выключить фикс целиком. Без Factional War или без этого типа фикс остаётся актуальным.
        /// </summary>
        static void ProbeFactionBombardmentOneSideIfNeeded()
        {
            if (factionBombardmentProbed)
            {
                return;
            }

            factionBombardmentProbed = true;
            factionBombardmentLeftover = ProbeFactionBombardmentOneSideClosed();
        }

        static bool ProbeFactionBombardmentOneSideClosed()
        {
            if (AccessTools.TypeByName(FactionBombardmentUtilityTypeName) == null)
            {
                return false;
            }

            Type sk = AccessTools.TypeByName(FactionBombardmentSkTypeName);
            if (sk == null)
            {
                return false;
            }

            MethodInfo fill = AccessTools.Method(sk, FactionBombardmentFillMethodName);
            bool fillFixes = fill != null
                && FillTakesPawnGroupMakerParms(fill)
                && MethodCalls(fill, typeof(PawnGroupMakerUtility), "MaxPawnCost");
            bool removesLord = false;
            ForEachDeclaredMethod(sk, method =>
            {
                if (removesLord)
                {
                    return;
                }

                if (MethodCalls(method, typeof(LordManager), nameof(LordManager.RemoveLord)))
                {
                    removesLord = true;
                }
            });
            return fillFixes || removesLord;
        }

        static bool FillTakesPawnGroupMakerParms(MethodInfo fill)
        {
            ParameterInfo[] parameters = fill.GetParameters();
            for (int i = 0; i < parameters.Length; i++)
            {
                ParameterInfo parameter = parameters[i];
                if (parameter.ParameterType == typeof(PawnGroupMakerParms) &&
                    parameter.Name == FactionBombardmentParmsName)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Closed when Combat Extended is loaded and SK.TurretGunCEPatches.Building_TurretGunCE_BeginBurst
        /// calls ResetCurrentTarget and Time.get_frameCount and stores burstWarmupTicksLeft, and that
        /// type queues LongEventHandler.QueueLongEvent. That is the manned-gun refusal plus the
        /// main-thread detour. Combat Extended absent stays current so the row is veiled, not Obsolete.
        ///
        /// Closed, если Combat Extended загружен, а SK.TurretGunCEPatches.Building_TurretGunCE_BeginBurst
        /// вызывает ResetCurrentTarget и Time.get_frameCount и пишет burstWarmupTicksLeft, и этот тип
        /// ставит LongEventHandler.QueueLongEvent. Это отказ для занятого орудия плюс детур на главном
        /// потоке. Без Combat Extended строка остаётся актуальной и затемняется, а не уходит в «Устаревшие».
        /// </summary>
        static void ProbeTurretUndraftLastShotIfNeeded()
        {
            if (turretUndraftProbed)
            {
                return;
            }

            turretUndraftProbed = true;
            turretUndraftLeftover = ProbeTurretUndraftLastShotClosed();
        }

        static bool ProbeTurretUndraftLastShotClosed()
        {
            if (!ModsConfig.IsActive(TurretUndraftCePackageId))
            {
                return false;
            }

            Type ce = AccessTools.TypeByName(TurretGunCeTypeName);
            Type sk = AccessTools.TypeByName(TurretGunCePatchesTypeName);
            if (ce == null || sk == null)
            {
                return false;
            }

            MethodInfo begin = AccessTools.Method(sk, TurretGunCeBeginBurstMethodName);
            if (begin == null || !MethodCalls(begin, ce, "ResetCurrentTarget"))
            {
                return false;
            }

            Type time = AccessTools.TypeByName("UnityEngine.Time");
            if (time == null || !MethodCalls(begin, time, "get_frameCount"))
            {
                return false;
            }

            FieldInfo warmup = AccessTools.Field(ce, "burstWarmupTicksLeft");
            if (!MethodStoresField(begin, warmup))
            {
                return false;
            }

            return TypeTreeCalls(sk, typeof(LongEventHandler), "QueueLongEvent");
        }

        /// <summary>
        /// Closed when NamerPersonCorunanEN has person-name rules and none of them is a
        /// single token (space or quotes in the body). Alive when any r_name/name rule is
        /// one token. Unknown (not leftover) if the def or those rules are missing.
        ///
        /// Closed, если у NamerPersonCorunanEN есть правила имени и ни одно не однословное
        /// (в теле пробел или кавычки). Alive, если любое r_name/name - один токен. Unknown
        /// (не leftover), если дефа или этих правил нет.
        /// </summary>
        static bool ProbeStartingPawnNameClosed()
        {
            RulePackDef def = DefDatabase<RulePackDef>.GetNamedSilentFail(CorunanPersonNamerDefName);
            if (def == null)
            {
                return false;
            }

            List<string> rules = GetRulePackStrings(def);
            if (rules == null)
            {
                return false;
            }

            bool sawNameRule = false;
            for (int i = 0; i < rules.Count; i++)
            {
                string rule = rules[i];
                if (!IsPersonNameMakerRule(rule))
                {
                    continue;
                }

                sawNameRule = true;
                if (IsSingleTokenNameRuleBody(rule))
                {
                    return false;
                }
            }

            return sawNameRule;
        }

        static List<string> GetRulePackStrings(RulePackDef def)
        {
            FieldInfo packField = AccessTools.Field(typeof(RulePackDef), "rulePack");
            object pack = packField == null ? null : packField.GetValue(def);
            if (pack == null)
            {
                return null;
            }

            FieldInfo stringsField = AccessTools.Field(pack.GetType(), "rulesStrings");
            return stringsField == null ? null : stringsField.GetValue(pack) as List<string>;
        }

        static bool IsPersonNameMakerRule(string rule)
        {
            if (string.IsNullOrEmpty(rule))
            {
                return false;
            }

            int arrow = rule.IndexOf("->", StringComparison.Ordinal);
            if (arrow <= 0)
            {
                return false;
            }

            string key = rule.Substring(0, arrow);
            return key.StartsWith("r_name", StringComparison.Ordinal) ||
                string.Equals(key, "name", StringComparison.Ordinal);
        }

        static bool IsSingleTokenNameRuleBody(string rule)
        {
            int arrow = rule.IndexOf("->", StringComparison.Ordinal);
            if (arrow < 0)
            {
                return false;
            }

            string body = rule.Substring(arrow + 2).Trim();
            if (body.Length == 0)
            {
                return true;
            }

            return body.IndexOf(' ') < 0 && body.IndexOf('\'') < 0;
        }

        /// <summary>
        /// Closed when SK no longer re-rolls CrazyTime num on toil rebuild. Alive when
        /// MakeNewToils still calls Rand.RangeInclusive.
        ///
        /// Closed, если SK больше не бросает num при пересборке toils. Alive, если
        /// MakeNewToils всё ещё зовёт Rand.RangeInclusive.
        /// </summary>
        static bool ProbeCatCrazyTimeClosed()
        {
            Type driver = AccessTools.TypeByName("SK.JobDriver_CrazyTime");
            if (IteratorCallsRangeInclusive(driver))
            {
                return false;
            }

            MethodInfo tryMake = AccessTools.Method(driver, "TryMakePreToilReservations");
            if (tryMake == null)
            {
                return false;
            }

            if (!MethodCalls(tryMake, typeof(Rand), "RangeInclusive"))
            {
                return true;
            }

            FieldInfo numField = AccessTools.Field(driver, "num");
            return numField != null && MethodLoadsField(tryMake, numField);
        }

        /// <summary>
        /// Leftover when IsCellOpen already loads Zone_Growing.allowSow and MakeNewToils no
        /// longer loads Job.targetB. Partial when hop is closed but targetB is still loaded.
        /// Alive when hop is still open or SeedsPlease types are missing.
        ///
        /// Leftover, если IsCellOpen уже грузит Zone_Growing.allowSow и MakeNewToils больше
        /// не грузит Job.targetB. Partial, если hop закрыт, но targetB ещё грузится. Alive,
        /// если hop ещё открыт или типов SeedsPlease нет.
        /// </summary>
        static void ProbeSeedsPleaseSowBucket()
        {
            Type driver = AccessTools.TypeByName(SeedsPleaseDriverTypeName);
            if (driver == null)
            {
                return;
            }

            MethodInfo isCellOpen = AccessTools.Method(
                driver,
                "IsCellOpenForSowingPlantOfType",
                new[] { typeof(IntVec3), typeof(Map), typeof(ThingDef) });
            FieldInfo allowSow = AccessTools.Field(typeof(Zone_Growing), "allowSow");
            if (isCellOpen == null || allowSow == null)
            {
                return;
            }

            if (!MethodLoadsField(isCellOpen, allowSow))
            {
                return;
            }

            FieldInfo targetB = AccessTools.Field(typeof(Job), nameof(Job.targetB));
            bool sawIterator = false;
            bool nreStillAlive = targetB != null &&
                IteratorLoadsField(driver, targetB, out sawIterator);
            if (targetB == null || !sawIterator || nreStillAlive)
            {
                seedsPleaseSowPartial = true;
                return;
            }

            seedsPleaseSowLeftover = true;
        }

        static bool IteratorLoadsField(Type driver, FieldInfo field, out bool sawIterator)
        {
            sawIterator = false;
            if (driver == null || field == null)
            {
                return false;
            }

            bool loaded = false;
            foreach (Type nested in driver.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (nested == null || nested.Name == null ||
                    nested.Name.IndexOf("MakeNewToils", StringComparison.Ordinal) < 0)
                {
                    continue;
                }

                MethodInfo moveNext = AccessTools.Method(nested, "MoveNext");
                if (moveNext == null)
                {
                    continue;
                }

                sawIterator = true;
                if (MethodLoadsField(moveNext, field))
                {
                    loaded = true;
                }
            }

            return loaded;
        }

        static bool IteratorCallsRangeInclusive(Type driver)
        {
            foreach (Type nested in driver.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
            {
                if (nested == null || nested.Name == null ||
                    nested.Name.IndexOf("MakeNewToils", StringComparison.Ordinal) < 0)
                {
                    continue;
                }

                MethodInfo moveNext = AccessTools.Method(nested, "MoveNext");
                if (MethodCalls(moveNext, typeof(Rand), "RangeInclusive"))
                {
                    return true;
                }
            }

            MethodInfo makeNewToils = AccessTools.Method(driver, "MakeNewToils");
            return MethodCalls(makeNewToils, typeof(Rand), "RangeInclusive");
        }

        /// <summary>
        /// Closed when SK already keeps stuffed material to CanMake stuff without random or
        /// ingredients[0]. Partial when that Prefix exists and still uses those picks. Alive
        /// when the Prefix type is missing or has no CanMake.
        ///
        /// Closed, если SK уже оставляет stuffed-материал CanMake stuff без random и
        /// ingredients[0]. Partial, если Prefix есть и всё ещё так выбирает. Alive, если типа
        /// Prefix нет или в нём нет CanMake.
        /// </summary>
        static void ProbeCraftStuffBucket()
        {
            Type prefixType = AccessTools.TypeByName(SkDominantIngredientPrefixTypeName);
            if (prefixType == null)
            {
                return;
            }

            bool canMake = TypeTreeCalls(prefixType, typeof(StuffProperties), "CanMake");
            if (!canMake)
            {
                return;
            }

            bool randomWeight = TypeTreeCalls(prefixType, typeof(GenCollection), "RandomElementByWeight")
                || TypeTreeCallsNamed(prefixType, "RandomElementByWeight");
            bool listIndexer = TypeTreeCallsListIndexer(prefixType);
            if (randomWeight || listIndexer)
            {
                craftStuffPartial = true;
                return;
            }

            craftStuffLeftover = true;
        }

        static void ProbeUfFillIfNeeded()
        {
            if (ufFillProbed)
            {
                return;
            }

            ufFillProbed = true;
            ufFillLeftover = false;
            ufFillPartial = false;
            ProbeUfFillBucket();
        }

        /// <summary>
        /// Closed when FillUF.CommitIngredients exists and no longer aborts with the extra-stack
        /// warning. Partial when that abort remains and the type tree calls RemainingCount or
        /// get_RemainingCount (the IngredientPortion property getter). Alive when the abort is
        /// present without that accounting, or commit/driver is missing (Unknown stays current).
        ///
        /// Closed, если FillUF.CommitIngredients есть и больше не рвёт работу предупреждением
        /// про лишние стаки. Partial, если abort остался и дерево типа зовёт RemainingCount или
        /// get_RemainingCount (геттер свойства IngredientPortion). Alive, если abort есть без
        /// этого учёта, либо нет commit/драйвера (Unknown остаётся актуальным).
        /// </summary>
        static void ProbeUfFillBucket()
        {
            Type fill = AccessTools.TypeByName(UfFillJobDriverTypeName)
                ?? AccessTools.TypeByName(UfFillJobDriverTypeNameAlt);
            if (fill == null)
            {
                return;
            }

            MethodInfo commit = AccessTools.Method(fill, "CommitIngredients");
            if (commit == null)
            {
                return;
            }

            if (!MethodContainsString(commit, UfFillAbortWithoutConsumingMarker))
            {
                ufFillLeftover = true;
                return;
            }

            if (TypeTreeCallsNamed(fill, "RemainingCount") ||
                TypeTreeCallsNamed(fill, "get_RemainingCount"))
            {
                ufFillPartial = true;
            }
        }

        static void ProbeAnomalyEspFleeIfNeeded()
        {
            if (anomalyEspProbed)
            {
                return;
            }

            anomalyEspProbed = true;
            anomalyEspLeftover = ProbeAnomalyEspFleeClosed();
        }

        static void ProbeMainMenuBgFitIfNeeded()
        {
            if (mainMenuBgFitProbed)
            {
                return;
            }

            mainMenuBgFitProbed = true;
            mainMenuBgFitLeftover = ProbeMainMenuBgFitClosed();
        }

        /// <summary>
        /// Closed when RimThemesLite UI_BackgroundMain_Patch.Prefix exists and no longer calls
        /// UnityEngine.Screen width or height. Alive when that Prefix still calls them. Unknown
        /// (not leftover) when RimThemesLite or the Prefix is absent.
        ///
        /// Closed, если Prefix RimThemesLite UI_BackgroundMain_Patch есть и больше не вызывает
        /// ширину или высоту UnityEngine.Screen. Alive, если Prefix всё ещё их вызывает.
        /// Unknown (не leftover), если RimThemesLite или Prefix нет.
        /// </summary>
        static bool ProbeMainMenuBgFitClosed()
        {
            Type patchType = AccessTools.TypeByName(RimThemesBackgroundPatchTypeName);
            MethodInfo prefix = patchType == null
                ? null
                : AccessTools.Method(patchType, "Prefix");
            if (prefix == null)
            {
                return false;
            }

            return !MainMenuBgFit_RimThemesVideoBgRect_Transpiler.PrefixUsesScreenDimensions(prefix);
        }

        /// <summary>
        /// Closed when MutantDef has no preventsMentalBreaks, or when Core_SK
        /// EnemySelfPreservationPatch or the ESP PostApplyDamage postfix already loads that field.
        /// Alive when the field exists and neither body loads it.
        ///
        /// Closed, если у MutantDef нет preventsMentalBreaks, либо Core_SK
        /// EnemySelfPreservationPatch или postfix ESP PostApplyDamage уже грузит это поле.
        /// Alive, если поле есть и его нет ни в одном из этих тел.
        /// </summary>
        static bool ProbeAnomalyEspFleeClosed()
        {
            FieldInfo preventsMentalBreaks = AccessTools.Field(typeof(MutantDef), "preventsMentalBreaks");
            if (preventsMentalBreaks == null)
            {
                return true;
            }

            Type sk = AccessTools.TypeByName(SkEnemySelfPreservationPatchTypeName);
            if (sk != null && TypeTreeLoadsField(sk, preventsMentalBreaks))
            {
                return true;
            }

            Type esp = AccessTools.TypeByName(EspPawnPostApplyDamageTypeName);
            if (esp == null)
            {
                return false;
            }

            MethodInfo postfix = AccessTools.Method(esp, "Postfix");
            return MethodLoadsField(postfix, preventsMentalBreaks);
        }

        static void ProbeDefBackedFixesIfNeeded()
        {
            if (defsProbed)
            {
                return;
            }

            if (DefDatabase<ThingDef>.DefCount == 0 || DefDatabase<RecipeDef>.DefCount == 0)
            {
                return;
            }

            defsProbed = true;
            BurnWeaponBillFixFeatures.EnsureOriginalsCaptured();
            burnWeaponLeftover = ProbeBurnWeaponClosed();
            BreachAxeWorkAmountFixFeatures.EnsureOriginalsCaptured();
            breachAxeLeftover = ProbeBreachAxeClosed();
            RawFungusBillFixFeatures.EnsureOriginalsCaptured();
            rawFungusLeftover = ProbeRawFungusClosed();
            craftableArmorsLeftover = ProbeCraftableArmorsClosed();
        }

        /// <summary>
        /// Closed when Research Tree SK is loaded, apparel defs were read, and none of them
        /// still has research without a bench. One remaining orphan keeps the fix current.
        /// Research Tree SK absent, a missing recipe field, a value that is not a list, or no
        /// apparel def stays current. A missing cache method is not this signal.
        ///
        /// Closed, если Research Tree SK загружен, одежда прочитана и ни у одной нет
        /// исследования без станка. Один оставшийся сирота оставляет фикс актуальным.
        /// Без Research Tree SK, без поля рецепта, если значение не список, или без дефа одежды
        /// фикс остаётся актуальным. Пропавший метод кэша этим сигналом не является.
        /// </summary>
        static bool ProbeCraftableArmorsClosed()
        {
            if (!ModsConfig.IsActive("qwerty19106.researchtreesk"))
            {
                return false;
            }

            try
            {
                return CraftableArmorsResearchFixFeatures.DefOrphansClosed();
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Closed when each burn recipe either has no requiredGiverWorkType or a DoBill WorkGiver
        /// with that work type covers a recipe user (haulers can start the bill). Alive when a
        /// required type is set and no matching DoBill remains.
        ///
        /// Closed, если у каждого рецепта сжигания нет requiredGiverWorkType либо есть DoBill с
        /// этим work type на пользователе рецепта (грузчик может взять задание). Alive, если тип
        /// задан и подходящего DoBill нет.
        /// </summary>
        static bool ProbeBurnWeaponClosed()
        {
            string[] names =
            {
                "BurnWeapon",
                "BurnApparel",
                "BurnDrugs",
            };
            bool sawRecipe = false;
            foreach (string defName in names)
            {
                RecipeDef recipe = DefDatabase<RecipeDef>.GetNamedSilentFail(defName);
                if (recipe == null)
                {
                    continue;
                }

                sawRecipe = true;
                WorkTypeDef required = BurnWeaponBillFixFeatures.GetCapturedRequiredGiver(defName);
                if (required == null)
                {
                    continue;
                }

                if (!HasMatchingDoBill(recipe, required))
                {
                    return false;
                }
            }

            return sawRecipe;
        }

        static bool HasMatchingDoBill(RecipeDef recipe, WorkTypeDef required)
        {
            foreach (ThingDef user in recipe.AllRecipeUsers)
            {
                if (user == null)
                {
                    continue;
                }

                foreach (WorkGiverDef wg in DefDatabase<WorkGiverDef>.AllDefsListForReading)
                {
                    if (wg == null || wg.giverClass == null || wg.workType != required)
                    {
                        continue;
                    }

                    if (!typeof(WorkGiver_DoBill).IsAssignableFrom(wg.giverClass))
                    {
                        continue;
                    }

                    if (WorkGiverCoversBuilding(wg, user))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        static bool WorkGiverCoversBuilding(WorkGiverDef wg, ThingDef building)
        {
            if (wg.fixedBillGiverDefs == null || wg.fixedBillGiverDefs.Count == 0)
            {
                return false;
            }

            return wg.fixedBillGiverDefs.Contains(building);
        }

        /// <summary>
        /// Closed when captured WorkToMake is above the vanilla missing-stat default of 1.
        ///
        /// Closed, если сохранённый WorkToMake выше ванильного default 1 при отсутствии стата.
        /// </summary>
        static bool ProbeBreachAxeClosed()
        {
            float thingWork;
            if (!BreachAxeWorkAmountFixFeatures.TryGetCapturedThingWorkToMake(out thingWork))
            {
                return false;
            }

            return thingWork > BreachAxeMissingWorkToMakeMax;
        }

        /// <summary>
        /// Closed when captured RawFungus already belongs to FungusPlantRaw (HSK 1.5 overwrite
        /// or a later Unified fix). Alive when it is still only PlantFoodRaw.
        ///
        /// Closed, если сохранённый RawFungus уже в FungusPlantRaw (overwrite HSK 1.5 или
        /// поздний фикс Unified). Alive, если он всё ещё только в PlantFoodRaw.
        /// </summary>
        static bool ProbeRawFungusClosed()
        {
            return RawFungusBillFixFeatures.CapturedInFungusCategory();
        }

        /// <summary>
        /// Closed when GUIContent still has the instance field m_Text (Unity 1.5 and 1.6).
        /// Alive when that field is absent (RimWorld 1.7). The other missing readout calls
        /// are the same stub split, so this one field is the fingerprint.
        ///
        /// Closed, если у GUIContent ещё есть поле экземпляра m_Text (Unity 1.5 и 1.6).
        /// Alive, если поля нет (RimWorld 1.7). Остальные отсутствующие вызовы списка
        /// ресурсов из того же разрыва, поэтому отпечаток один.
        /// </summary>
        static void ProbeReadoutGuiIfNeeded()
        {
            if (readoutGuiProbed)
            {
                return;
            }

            readoutGuiProbed = true;
            readoutGuiLeftover = typeof(UnityEngine.GUIContent).GetField(
                "m_Text",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) != null;
        }

        /// <summary>
        /// Closed when HugsLib.Utils.HugsLibUtility.TryGetLogFilePath already returns the file
        /// the game is writing, or its IL calls Application.get_consoleLogPath. That is Unity,
        /// where Player.log is the console log, and a later HugsLib that reads consoleLogPath.
        /// Alive when the returned path is a different file. Unknown while the log file is not
        /// visible yet, or while HugsLib is listed and its type is not loaded yet, so the probe
        /// retries. HugsLib absent after load stays current and the row is veiled.
        ///
        /// Closed, если HugsLib.Utils.HugsLibUtility.TryGetLogFilePath уже возвращает файл,
        /// который пишет игра, или его IL вызывает Application.get_consoleLogPath. Это Unity,
        /// где Player.log и есть лог консоли, и поздний HugsLib, который читает consoleLogPath.
        /// Alive, если возвращённый путь - другой файл. Пока файл лога не виден, или HugsLib
        /// есть в списке, а тип ещё не загружен, результат неизвестен и зонд повторяется.
        /// После загрузки без HugsLib строка остаётся актуальной и под вуалью.
        /// </summary>
        static void ProbeHugsLibLogPathIfNeeded()
        {
            if (hugsLibLogPathProbed)
            {
                return;
            }

            bool? closed = HugsLibLogPathFixFeatures.ReadClosed();
            if (closed == null)
            {
                return;
            }

            hugsLibLogPathProbed = true;
            hugsLibLogPathLeftover = closed.Value;
        }

        static void ProbeWikiRimRecipeCountIfNeeded()
        {
            if (wikiRimRecipeCountProbed)
            {
                return;
            }

            wikiRimRecipeCountProbed = true;
            wikiRimRecipeCountLeftover = ProbeWikiRimRecipeCountClosed();
        }

        /// <summary>
        /// Closed when WikiRim is loaded and the Core_SK postfix already writes a space before the count, or the More Info generator no longer glues the count to the name. WikiRim absent stays current.
        ///
        /// Closed, если WikiRim загружен и постфикс Core_SK уже пишет пробел перед числом, или генератор More Info больше не клеит число к названию. Без WikiRim фикс остаётся актуальным.
        /// </summary>
        static bool ProbeWikiRimRecipeCountClosed()
        {
            if (AccessTools.TypeByName("HelpTab.HelpBuilder") == null)
            {
                return false;
            }

            Type sk = AccessTools.TypeByName("SK.WikiRimRecipeProductCountPatch");
            if (TypeTreeHasUserString(sk, " x"))
            {
                return true;
            }

            Type generator = AccessTools.TypeByName("MoreInfo.RecipeProductionQuantityGenerator");
            if (generator == null)
            {
                return false;
            }

            bool sawBody = false;
            bool glued = false;
            ForEachDeclaredMethod(generator, method =>
            {
                if (method.GetMethodBody()?.GetILAsByteArray() == null)
                {
                    return;
                }

                sawBody = true;
                if (BodyHasUserString(method, "x"))
                {
                    glued = true;
                }
            });
            return sawBody && !glued;
        }

        static void ProbeTerrainUnderBuildingsIfNeeded()
        {
            if (terrainUnderBuildingsProbed)
            {
                return;
            }

            terrainUnderBuildingsProbed = true;
            terrainUnderBuildingsLeftover = ProbeTerrainUnderBuildingsClosed();
        }

        /// <summary>
        /// Closed when Fertile Fields is loaded and either PlaceProduct or AllowsPlacing
        /// already calls ExistingBuildingsAcceptResult. One site turns the whole fix off.
        /// Fertile Fields absent stays current.
        ///
        /// Closed, если Fertile Fields загружен и PlaceProduct или AllowsPlacing уже зовёт
        /// ExistingBuildingsAcceptResult. Одного места хватает, чтобы выключить фикс целиком.
        /// Без Fertile Fields фикс остаётся актуальным.
        /// </summary>
        static bool ProbeTerrainUnderBuildingsClosed()
        {
            Type terraform = AccessTools.TypeByName("FertileFields.Building_Terraform");
            if (terraform == null)
            {
                return false;
            }

            bool placeGuards = MethodCallsName(
                AccessTools.Method(terraform, "PlaceProduct"),
                "ExistingBuildingsAcceptResult");
            Type worker = AccessTools.TypeByName("FertileFields.PlaceWorker_Dynamic");
            MethodInfo allowsPlacing = worker == null
                ? null
                : AccessTools.Method(worker, "AllowsPlacing");
            bool previewGuards = MethodCallsName(allowsPlacing, "ExistingBuildingsAcceptResult");
            return placeGuards || previewGuards;
        }

        static void ProbeHandlerFoodDropIfNeeded()
        {
            if (handlerFoodDropProbed)
            {
                return;
            }

            handlerFoodDropProbed = true;
            handlerFoodDropLeftover = ProbeHandlerFoodDropClosed();
        }

        /// <summary>
        /// Closed when Combat Extended is loaded and SK.Patch_InteractAnimalFoodHold stores the hold count and reads pickedUp. Combat Extended absent stays current.
        ///
        /// Closed, если Combat Extended загружен и SK.Patch_InteractAnimalFoodHold пишет число запаса и читает pickedUp. Без Combat Extended фикс остаётся актуальным.
        /// </summary>
        static bool ProbeHandlerFoodDropClosed()
        {
            if (!ModsConfig.IsActive("CETeam.CombatExtended"))
            {
                return false;
            }

            Type sk = AccessTools.TypeByName("SK.Patch_InteractAnimalFoodHold");
            Type hold = AccessTools.TypeByName("CombatExtended.HoldRecord");
            if (sk == null || hold == null)
            {
                return false;
            }

            FieldInfo count = AccessTools.Field(hold, "count");
            FieldInfo pickedUp = AccessTools.Field(hold, "pickedUp");
            if (count == null || pickedUp == null)
            {
                return false;
            }

            bool stores = false;
            bool reads = false;
            ForEachDeclaredMethod(sk, method =>
            {
                if (MethodStoresField(method, count))
                {
                    stores = true;
                }

                if (MethodLoadsField(method, pickedUp))
                {
                    reads = true;
                }
            });
            return stores && reads;
        }

        static void ProbeRoofDamageAndFireIfNeeded()
        {
            if (roofDamageProbed)
            {
                return;
            }

            roofDamageProbed = true;
            roofDamageLeftover = ProbeRoofDamageAndFireClosed();
        }

        /// <summary>
        /// Closed when any one site already follows Enable damage or Enable roof fires.
        /// TakeDamageInternal, SpawnRoofFire, or TickInterval calls get_enableDamage, or
        /// TryIgniteRoofAt loads enableRoofFires. One site turns the whole fix off.
        /// TickInterval already loads enableRoofFires when a fire spreads, so that load is
        /// not a signal. Stratum absent stays current.
        ///
        /// Closed, если хотя бы одно место уже слушается Enable damage или Enable roof fires.
        /// TakeDamageInternal, SpawnRoofFire или TickInterval зовёт get_enableDamage, или
        /// TryIgniteRoofAt читает enableRoofFires. Одного места хватает, чтобы выключить фикс
        /// целиком. TickInterval уже читает enableRoofFires при распространении, поэтому это
        /// чтение сигналом не является. Без Stratum фикс остаётся актуальным.
        /// </summary>
        static bool ProbeRoofDamageAndFireClosed()
        {
            if (!ModsConfig.IsActive("SolarWeb.Stratum"))
            {
                return false;
            }

            Type grid = AccessTools.TypeByName("SolarWeb.Stratum.MapComponents.RoofIntegrityGrid");
            Type fire = AccessTools.TypeByName("SolarWeb.Stratum.Things.RoofFire");
            Type utility = AccessTools.TypeByName("SolarWeb.Stratum.Utilities.RoofFireUtility");
            Type settings = AccessTools.TypeByName("SolarWeb.Stratum.StratumSettings");
            if (grid == null || fire == null || utility == null || settings == null)
            {
                return false;
            }

            FieldInfo roofFires = AccessTools.Field(settings, "enableRoofFires");
            bool takeGuards = MethodCalls(
                DeclaredMethod(grid, "TakeDamageInternal"), typeof(DebugSettings), "get_enableDamage");
            bool spawnGuards = MethodCalls(
                DeclaredMethod(utility, "SpawnRoofFire"), typeof(DebugSettings), "get_enableDamage");
            bool tickGuards = MethodCalls(
                DeclaredMethod(fire, "TickInterval"), typeof(DebugSettings), "get_enableDamage");
            bool igniteGuards = MethodLoadsField(
                DeclaredMethod(utility, "TryIgniteRoofAt"), roofFires);
            return takeGuards || spawnGuards || tickGuards || igniteGuards;
        }

        static void ProbeSkyfallerOpenLandingIfNeeded()
        {
            if (skyfallerOpenLandingProbed)
            {
                return;
            }

            skyfallerOpenLandingProbed = true;
            skyfallerOpenLandingLeftover = ProbeSkyfallerOpenLandingClosed();
        }

        static void ProbeLoggingWoodLeaveIfNeeded()
        {
            if (loggingWoodLeaveProbed)
            {
                return;
            }

            loggingWoodLeaveProbed = true;
            loggingWoodLeaveLeftover = ProbeLoggingWoodLeaveClosed();
        }

        static void ProbeThickRoofRepairIfNeeded()
        {
            if (thickRoofRepairProbed)
            {
                return;
            }

            thickRoofRepairProbed = true;
            thickRoofRepairLeftover = ProbeThickRoofRepairClosed();
        }

        /// <summary>
        /// Closed when any one site already treats a full roof cell as done. HasJobOnCell calls
        /// GetHitPoints and GetMaxHitPoints, InitializeNaturalRoofsStuff calls HashSet.Remove,
        /// or the ReconcileRepairSet predicate calls GetMaxHitPoints. One site turns the whole
        /// fix off. Stratum absent, or a missing or reshaped member, stays current.
        ///
        /// Closed, если хотя бы одно место уже считает полную клетку крыши готовой. HasJobOnCell
        /// зовёт GetHitPoints и GetMaxHitPoints, InitializeNaturalRoofsStuff зовёт HashSet.Remove,
        /// или предикат ReconcileRepairSet зовёт GetMaxHitPoints. Одного места хватает, чтобы
        /// выключить фикс целиком. Без Stratum или при отсутствующем или другом члене фикс
        /// остаётся актуальным.
        /// </summary>
        static bool ProbeThickRoofRepairClosed()
        {
            if (!ModsConfig.IsActive("SolarWeb.Stratum"))
            {
                return false;
            }

            Type grid = AccessTools.TypeByName("SolarWeb.Stratum.MapComponents.RoofIntegrityGrid");
            Type giver = AccessTools.TypeByName("SolarWeb.Stratum.AI.WorkGivers.RepairCustomRoof");
            if (grid == null || giver == null)
            {
                return false;
            }

            MethodInfo hasJob = DeclaredMethod(giver, "HasJobOnCell");
            MethodInfo initStuff = DeclaredMethod(grid, "InitializeNaturalRoofsStuff");
            if (hasJob == null || hasJob.IsStatic || hasJob.ReturnType != typeof(bool) ||
                initStuff == null || initStuff.IsStatic || initStuff.ReturnType != typeof(void))
            {
                return false;
            }

            ParameterInfo[] jobParameters = hasJob.GetParameters();
            ParameterInfo[] initParameters = initStuff.GetParameters();
            if (jobParameters.Length != 3 ||
                jobParameters[0].ParameterType != typeof(Pawn) ||
                jobParameters[1].ParameterType != typeof(IntVec3) ||
                jobParameters[2].ParameterType != typeof(bool) ||
                initParameters.Length != 1 ||
                initParameters[0].ParameterType != typeof(bool))
            {
                return false;
            }

            bool jobRefusesFull = MethodCalls(hasJob, grid, "GetHitPoints") &&
                MethodCalls(hasJob, grid, "GetMaxHitPoints");
            bool initDropsFull = MethodCalls(initStuff, typeof(HashSet<int>), "Remove");
            bool reconcileDropsFull = false;
            ForEachDeclaredMethod(grid, method =>
            {
                if (method.Name != null &&
                    method.Name.IndexOf("<ReconcileRepairSet>", StringComparison.Ordinal) >= 0 &&
                    MethodCalls(method, grid, "GetMaxHitPoints"))
                {
                    reconcileDropsFull = true;
                }
            });
            return jobRefusesFull || initDropsFull || reconcileDropsFull;
        }

        /// <summary>
        /// Closed when Raid Extension is loaded and SK.RaidExtensionLoggingWoodPatches contains
        /// the giver type name, Wooden, WoodLogs, and SrTakeWoodExit. Raid Extension absent stays current.
        ///
        /// Closed, если Raid Extension загружен и SK.RaidExtensionLoggingWoodPatches содержит
        /// имя giver, Wooden, WoodLogs и SrTakeWoodExit. Без Raid Extension фикс остаётся актуальным.
        /// </summary>
        static bool ProbeLoggingWoodLeaveClosed()
        {
            if (!ModsConfig.IsActive(LoggingWoodPackageId))
            {
                return false;
            }

            Type patch = AccessTools.TypeByName(LoggingWoodSkTypeName);
            if (patch == null)
            {
                return false;
            }

            return TypeDeclaresUserString(patch, LoggingWoodGiverTypeName)
                && TypeDeclaresUserString(patch, "Wooden")
                && TypeDeclaresUserString(patch, "WoodLogs")
                && TypeDeclaresUserString(patch, "SrTakeWoodExit");
        }

        /// <summary>
        /// Closed when HitRoof_Prefix calls Roofed after OccupiedRect and can return true before ExpandedBy. Stratum absent stays current.
        ///
        /// Closed, если HitRoof_Prefix после OccupiedRect зовёт Roofed и может вернуть true до ExpandedBy. Без Stratum фикс остаётся актуальным.
        /// </summary>
        static bool ProbeSkyfallerOpenLandingClosed()
        {
            if (!ModsConfig.IsActive("SolarWeb.Stratum"))
            {
                return false;
            }

            Type patchType = AccessTools.TypeByName("SolarWeb.Stratum.Patches.Skyfaller_Patch");
            MethodInfo prefix = patchType == null ? null : AccessTools.Method(patchType, "HitRoof_Prefix");
            if (prefix == null || !prefix.IsStatic || prefix.ReturnType != typeof(bool))
            {
                return false;
            }

            ParameterInfo[] parameters = prefix.GetParameters();
            if (parameters.Length != 1 || parameters[0].ParameterType != typeof(Skyfaller))
            {
                return false;
            }

            return PrefixReturnsTrueBeforeExpanded(prefix);
        }

        /// <summary>
        /// True when the prefix stores OccupiedRect, then calls Roofed, then can return true before ExpandedBy.
        ///
        /// True, если префикс записывает OccupiedRect, затем зовёт Roofed и может вернуть true до ExpandedBy.
        /// </summary>
        static bool PrefixReturnsTrueBeforeExpanded(MethodInfo method)
        {
            byte[] il = method.GetMethodBody()?.GetILAsByteArray();
            if (il == null)
            {
                return false;
            }

            Module module = method.Module;
            int occupiedAt = -1;
            int roofedAt = -1;
            int expandedAt = -1;
            int offset = 0;
            while (offset < il.Length)
            {
                int start = offset;
                int length;
                if (!TryInstructionLength(il, start, out length))
                {
                    return false;
                }

                byte op = il[start];
                if ((op == 0x28 || op == 0x6F) && start + 5 <= il.Length)
                {
                    int token = BitConverter.ToInt32(il, start + 1);
                    MethodBase resolved = null;
                    try
                    {
                        resolved = module.ResolveMethod(token);
                    }
                    catch (Exception)
                    {
                    }

                    string declaring = resolved == null ? null : resolved.DeclaringType?.Name;
                    if (resolved != null)
                    {
                        if (occupiedAt < 0 && resolved.Name == "OccupiedRect")
                        {
                            occupiedAt = start;
                        }

                        if (roofedAt < 0 && resolved.Name == "Roofed" &&
                            (declaring == "GridsUtility" || declaring == "RoofGrid"))
                        {
                            roofedAt = start;
                        }

                        if (expandedAt < 0 && resolved.Name == "ExpandedBy" && declaring == "CellRect")
                        {
                            expandedAt = start;
                        }
                    }
                }

                offset = start + length;
            }

            if (occupiedAt < 0 || roofedAt < 0 || expandedAt < 0 ||
                !(occupiedAt < roofedAt && roofedAt < expandedAt))
            {
                return false;
            }

            int previous = -1;
            offset = roofedAt;
            while (offset < expandedAt)
            {
                int start = offset;
                int length;
                if (!TryInstructionLength(il, start, out length))
                {
                    return false;
                }

                byte op = il[start];
                if (op == 0x2A && previous >= 0 && il[previous] == 0x17)
                {
                    return true;
                }

                int target;
                if (TryBranchTarget(il, start, length, out target) &&
                    target >= 0 && target < il.Length &&
                    (target < roofedAt || target >= expandedAt) &&
                    IsReturnTrueAt(il, target))
                {
                    return true;
                }

                if (op != 0x00)
                {
                    previous = start;
                }

                offset = start + length;
            }

            return false;
        }

        /// <summary>
        /// True when this offset is ldc.i4.1 followed by ret before another call.
        ///
        /// True, если с этого смещения идёт ldc.i4.1 и затем ret до следующего вызова.
        /// </summary>
        static bool IsReturnTrueAt(byte[] il, int offset)
        {
            int i = offset;
            while (i < il.Length && il[i] == 0x00)
            {
                i++;
            }

            if (i >= il.Length || il[i] != 0x17)
            {
                return false;
            }

            int next = i + 1;
            for (int guard = 0; guard < 8 && next < il.Length; guard++)
            {
                if (il[next] == 0x00)
                {
                    next++;
                    continue;
                }

                if (il[next] == 0x2A)
                {
                    return true;
                }

                int length;
                if (!TryInstructionLength(il, next, out length))
                {
                    return false;
                }

                byte op = il[next];
                if (op == 0x28 || op == 0x6F || op == 0x73)
                {
                    return false;
                }

                next += length;
            }

            return false;
        }

        static bool TryBranchTarget(byte[] il, int start, int length, out int target)
        {
            target = 0;
            byte op = il[start];
            if (op >= 0x2B && op <= 0x37)
            {
                target = start + length + (sbyte)il[start + 1];
                return true;
            }

            if (op >= 0x38 && op <= 0x44)
            {
                target = start + length + BitConverter.ToInt32(il, start + 1);
                return true;
            }

            return false;
        }

        static bool TryInstructionLength(byte[] il, int offset, out int length)
        {
            length = 0;
            if (il == null || offset < 0 || offset >= il.Length)
            {
                return false;
            }

            byte op = il[offset];
            if (op == 0xFE)
            {
                if (offset + 1 >= il.Length)
                {
                    return false;
                }

                byte op2 = il[offset + 1];
                if (op2 == 0x06 || op2 == 0x07 || op2 == 0x15 || op2 == 0x16 || op2 == 0x1C)
                {
                    length = 6;
                }
                else if (op2 >= 0x09 && op2 <= 0x0E)
                {
                    length = 4;
                }
                else if (op2 == 0x12)
                {
                    length = 3;
                }
                else if (op2 <= 0x05 || op2 == 0x0F || op2 == 0x11 || op2 == 0x13 || op2 == 0x14 ||
                    op2 == 0x17 || op2 == 0x18 || op2 == 0x19 || op2 == 0x1A || op2 == 0x1D)
                {
                    length = 2;
                }
                else
                {
                    return false;
                }

                return offset + length <= il.Length;
            }

            if (op == 0x45)
            {
                if (offset + 5 > il.Length)
                {
                    return false;
                }

                int count = BitConverter.ToInt32(il, offset + 1);
                if (count < 0 || count > 10000)
                {
                    return false;
                }

                length = 5 + (4 * count);
                return offset + length <= il.Length;
            }

            if (op == 0x20 || op == 0x22 || op == 0x28 || op == 0x29 || op == 0x6F ||
                op == 0x70 || op == 0x71 || op == 0x72 || op == 0x73 || op == 0x74 || op == 0x75 ||
                op == 0x79 || op == 0x7B || op == 0x7C || op == 0x7D || op == 0x7E || op == 0x7F ||
                op == 0x80 || op == 0x81 || op == 0x8C || op == 0x8D || op == 0x8F ||
                op == 0xA3 || op == 0xA4 || op == 0xA5 || op == 0xC2 || op == 0xC6 || op == 0xD0 ||
                op == 0xDD ||
                (op >= 0x38 && op <= 0x44))
            {
                length = 5;
            }
            else if (op == 0x21 || op == 0x23)
            {
                length = 9;
            }
            else if (op == 0x0E || op == 0x0F || op == 0x10 || op == 0x11 || op == 0x12 || op == 0x13 ||
                op == 0x1F || op == 0xDE || (op >= 0x2B && op <= 0x37))
            {
                length = 2;
            }
            else
            {
                length = 1;
            }

            return offset + length <= il.Length;
        }

        static MethodInfo DeclaredMethod(Type type, string name)
        {
            MethodInfo found = null;
            foreach (MethodInfo method in AccessTools.GetDeclaredMethods(type))
            {
                if (method.Name != name)
                {
                    continue;
                }

                if (found != null)
                {
                    return null;
                }

                found = method;
            }

            return found;
        }

        static void LogOnce()
        {
            if (logged)
            {
                return;
            }

            if (!catCrazyTimeProbed || !craftStuffProbed || !seedsPleaseSowProbed ||
                !startingPawnNameProbed || !startingPawnChildAgeProbed ||
                !tribalLeaderProbed ||
                !ufFillProbed || !defsProbed || !anomalyEspProbed || !mainMenuBgFitProbed ||
                !readoutGuiProbed || !hugsLibLogPathProbed || !architectInfoBoxProbed || !rimatomicsHelProbed ||
                !diseaseComplicationProbed || !billRenamePrefillProbed ||
                !armorRacksAssignProbed || !dubsAnalyzerBeginUpdateProbed ||
                !takeFromMendingProbed || !fishTableTypeListProbed || !ptgMedicalCareProbed ||
                !ratkinMercenaryAgeProbed || !traitGainProbed ||
                !soldPawnExitProbed || !growerCutTreesProbed || !overlayMaskFlammabilityProbed ||
                !turretUndraftProbed ||
                !wikiRimRecipeCountProbed || !terrainUnderBuildingsProbed || !handlerFoodDropProbed ||
                !roofDamageProbed || !skyfallerOpenLandingProbed || !loggingWoodLeaveProbed ||
                !thickRoofRepairProbed)
            {
                return;
            }

            logged = true;
            Log.Message(
                "[HSK kebab tweaks] Symptom leftover: CatCrazyTime=" + catCrazyTimeLeftover +
                " CraftStuff=" + craftStuffLeftover +
                " CraftStuffPartial=" + craftStuffPartial +
                " SeedsPleaseSow=" + seedsPleaseSowLeftover +
                " SeedsPleaseSowPartial=" + seedsPleaseSowPartial +
                " StartingPawnName=" + startingPawnNameLeftover +
                " StartingPawnChildAge=" + startingPawnChildAgeLeftover +
                " TribalLeader=" + tribalLeaderLeftover +
                " UfFill=" + ufFillLeftover +
                " UfFillPartial=" + ufFillPartial +
                " BurnWeapon=" + burnWeaponLeftover +
                " BreachAxe=" + breachAxeLeftover +
                " RawFungus=" + rawFungusLeftover +
                " AnomalyEspFlee=" + anomalyEspLeftover +
                " MainMenuBgFit=" + mainMenuBgFitLeftover +
                " ReadoutGui=" + readoutGuiLeftover +
                " HugsLibLog=" + hugsLibLogPathLeftover +
                " ArchitectInfoBox=" + architectInfoBoxLeftover +
                " RimatomicsHel=" + rimatomicsHelLeftover +
                " RimatomicsHelWalks=" + rimatomicsHelWalksAllThings +
                " RimatomicsHelUnrecognized=" + rimatomicsHelScanUnrecognized +
                " DiseaseComplication=" + diseaseComplicationLeftover +
                " BillRename=" + billRenamePrefillLeftover +
                " ArmorRacks=" + armorRacksAssignLeftover +
                " DubsAnalyzer=" + dubsAnalyzerBeginUpdateLeftover +
                " TakeFromMending=" + takeFromMendingLeftover +
                " FishTable=" + fishTableTypeListLeftover +
                " PtgMedical=" + ptgMedicalCareLeftover +
                " RatkinMercenary=" + ratkinMercenaryAgeLeftover +
                " TraitGain=" + traitGainLeftover +
                " SoldPawnExit=" + soldPawnExitLeftover +
                " ArchitectSearch=" + architectSearchResearchLeftover +
                " GrowerCutTrees=" + growerCutTreesLeftover +
                " OverlayMaskFlammability=" + overlayMaskFlammabilityLeftover +
                " TurretUndraftLastShot=" + turretUndraftLeftover +
                " WikiRimRecipe=" + wikiRimRecipeCountLeftover +
                " TerrainUnderBuildings=" + terrainUnderBuildingsLeftover +
                " HandlerFood=" + handlerFoodDropLeftover +
                " RoofDamage=" + roofDamageLeftover +
                " OpenLanding=" + skyfallerOpenLandingLeftover +
                " LoggingWood=" + loggingWoodLeaveLeftover +
                " ThickRoof=" + thickRoofRepairLeftover +
                " CraftableArmors=" + craftableArmorsLeftover + ".");
        }

        static bool MethodCallsName(MethodInfo method, string methodName)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || methodName == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (op != 0x28 && op != 0x6F)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    MethodBase resolved = module.ResolveMethod(token);
                    if (resolved != null && resolved.Name == methodName)
                    {
                        return true;
                    }
                }
                catch (Exception)
                {
                }
            }

            return false;
        }

        static bool MethodCalls(MethodInfo method, Type declaringType, string methodName)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || declaringType == null || methodName == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (op != 0x28 && op != 0x6F)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    MethodBase resolved = module.ResolveMethod(token);
                    if (resolved != null && resolved.Name == methodName &&
                        resolved.DeclaringType == declaringType)
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool MethodLoadsField(MethodInfo method, FieldInfo field)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || field == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (op != 0x7B && op != 0x7C)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    FieldInfo resolved = module.ResolveField(token);
                    if (FieldMatches(resolved, field))
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool TypeTreeHasUserString(Type type, string value)
        {
            if (type == null || value == null)
            {
                return false;
            }

            bool found = false;
            ForEachDeclaredMethod(type, method =>
            {
                if (!found && BodyHasUserString(method, value))
                {
                    found = true;
                }
            });
            return found;
        }

        static bool TypeDeclaresUserString(Type type, string value)
        {
            if (TypeTreeHasUserString(type, value))
            {
                return true;
            }

            return type != null && BodyHasUserString(type.TypeInitializer, value);
        }

        static bool BodyHasUserString(MethodBase method, string value)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || value == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                if (il[i] != 0x72)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    if (module.ResolveString(token) == value)
                    {
                        return true;
                    }
                }
                catch (Exception)
                {
                }
            }

            return false;
        }

        static bool MethodStoresField(MethodInfo method, FieldInfo field)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || field == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (op != 0x7D && op != 0x80)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    FieldInfo resolved = module.ResolveField(token);
                    if (FieldMatches(resolved, field))
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool FieldMatches(FieldInfo resolved, FieldInfo field)
        {
            if (resolved == null || field == null)
            {
                return false;
            }

            if (resolved == field)
            {
                return true;
            }

            return resolved.Name == field.Name && resolved.DeclaringType == field.DeclaringType;
        }

        static bool TypeTreeCalls(Type root, Type declaringType, string methodName)
        {
            bool found = false;
            ForEachDeclaredMethod(root, method =>
            {
                if (!found && MethodCalls(method, declaringType, methodName))
                {
                    found = true;
                }
            });
            return found;
        }

        static bool TypeTreeLoadsField(Type root, FieldInfo field)
        {
            bool found = false;
            ForEachDeclaredMethod(root, method =>
            {
                if (!found && MethodLoadsField(method, field))
                {
                    found = true;
                }
            });
            return found;
        }

        static bool TypeTreeCallsNamed(Type root, string methodName)
        {
            bool found = false;
            ForEachDeclaredMethod(root, method =>
            {
                if (!found && MethodCallsNamed(method, methodName))
                {
                    found = true;
                }
            });
            return found;
        }

        static bool TypeTreeCallsListIndexer(Type root)
        {
            bool found = false;
            ForEachDeclaredMethod(root, method =>
            {
                if (!found && MethodCallsListIndexer(method))
                {
                    found = true;
                }
            });
            return found;
        }

        static void ForEachDeclaredMethod(Type type, Action<MethodInfo> visit)
        {
            if (type == null || visit == null)
            {
                return;
            }

            MethodInfo[] methods = type.GetMethods(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance |
                BindingFlags.Static | BindingFlags.DeclaredOnly);
            for (int i = 0; i < methods.Length; i++)
            {
                visit(methods[i]);
            }

            Type[] nested = type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
            for (int i = 0; i < nested.Length; i++)
            {
                ForEachDeclaredMethod(nested[i], visit);
            }
        }

        static bool MethodStoresZeroToField(MethodInfo method, string fieldName)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || fieldName == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 1; i < il.Length - 4; i++)
            {
                if (il[i] != 0x7D || il[i - 1] != 0x16)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    FieldInfo field = module.ResolveField(token);
                    if (field != null && field.Name == fieldName)
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool MethodPassesFalseTo(MethodInfo method, string methodName)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || methodName == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 1; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if ((op != 0x28 && op != 0x6F) || il[i - 1] != 0x16)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    MethodBase resolved = module.ResolveMethod(token);
                    if (resolved != null && resolved.Name == methodName)
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool MethodCallsNamed(MethodInfo method, string methodName)
        {
            return MethodCallsWhere(method, resolved =>
                resolved != null && resolved.Name == methodName);
        }

        static bool MethodCallsListIndexer(MethodInfo method)
        {
            return MethodCallsWhere(method, resolved =>
            {
                if (resolved == null || resolved.Name != "get_Item")
                {
                    return false;
                }

                Type declaring = resolved.DeclaringType;
                return declaring != null && declaring.IsGenericType &&
                    declaring.GetGenericTypeDefinition() == typeof(List<>);
            });
        }

        static bool MethodCallsWhere(MethodInfo method, Func<MethodBase, bool> match)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || match == null)
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (op != 0x28 && op != 0x6F)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    MethodBase resolved = module.ResolveMethod(token);
                    if (match(resolved))
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }

        static bool MethodContainsString(MethodInfo method, string marker)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || string.IsNullOrEmpty(marker))
            {
                return false;
            }

            Module module = method.Module;
            for (int i = 0; i < il.Length - 4; i++)
            {
                if (il[i] != 0x72)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    string value = module.ResolveString(token);
                    if (value != null &&
                        value.IndexOf(marker, StringComparison.Ordinal) >= 0)
                    {
                        return true;
                    }
                }
                catch
                {
                }
            }

            return false;
        }
    }
}
