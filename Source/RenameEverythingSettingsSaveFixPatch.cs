using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: RenameEverythingSettings.DoWindowContents draws the Rename Everything settings
    /// and then calls ModSettings.Write on every frame the window is open. WriteModSettings
    /// opens SaveData\Config\Mod_Rename Everything__RenameEverything.xml with FileShare.None.
    /// When that file is already open, ScribeSaver.InitSaving logs IOException and throws, and
    /// Dialog_ModSettings stops filling the window. The same pair of errors repeats until the
    /// window closes. Dialog_ModSettings.PreClose already calls Mod.WriteSettings, so the
    /// per-frame write is not what saves the settings.
    ///
    /// Fix: a prefix on DoWindowContents marks that draw, and a finalizer clears the mark.
    /// While the mark is set, a prefix on LoadedModManager.WriteModSettings returns false only
    /// for RenameEverythingSettings, so that frame does not open the xml. A postfix cannot
    /// stop InitSaving from logging and throwing, and a finalizer on the draw would still leave
    /// the InitSaving error in the log. Closing the window still writes the settings. Another
    /// mod's settings write is left alone. The hook is installed only when
    /// RenameEverythingSettings.DoWindowContents takes one Rect and WriteModSettings is the
    /// three-argument method. Rename Everything absent skips the hook and veils the row. No
    /// Rename Everything type is named in a signature.
    ///
    /// Проблема: RenameEverythingSettings.DoWindowContents рисует настройки Rename Everything
    /// и затем на каждом кадре открытого окна зовёт ModSettings.Write. WriteModSettings
    /// открывает SaveData\Config\Mod_Rename Everything__RenameEverything.xml с FileShare.None.
    /// Если файл уже открыт, ScribeSaver.InitSaving пишет IOException и бросает исключение, и
    /// Dialog_ModSettings перестаёт заполнять окно. Та же пара ошибок повторяется, пока окно
    /// не закроют. Dialog_ModSettings.PreClose уже зовёт Mod.WriteSettings, поэтому запись на
    /// каждом кадре настройки не сохраняет.
    ///
    /// Исправление: prefix на DoWindowContents помечает эту отрисовку, finalizer снимает
    /// пометку. Пока пометка стоит, prefix на LoadedModManager.WriteModSettings возвращает
    /// false только для RenameEverythingSettings, и этот кадр xml не открывает. Postfix не
    /// может остановить запись ошибки и исключение в InitSaving, а finalizer отрисовки всё
    /// равно оставил бы ошибку InitSaving в логе. Закрытие окна по-прежнему пишет настройки.
    /// Запись настроек другого мода не трогается. Хук ставится, только когда
    /// RenameEverythingSettings.DoWindowContents принимает один Rect, а WriteModSettings -
    /// метод с тремя аргументами. Без Rename Everything хук пропускается, строка затемняется.
    /// Тип Rename Everything в сигнатуре не назван.
    /// </summary>
    public static class RenameEverythingSettingsSaveFixFeatures
    {
        const string PackageId = "Mlie.XNDRenameEverything";
        const string SettingsTypeName = "RenameEverything.RenameEverythingSettings";
        const string FeatureName = "Rename Everything Settings Save Fix";

        static Type settingsType;
        static bool drawingSettings;

        /// <summary>
        /// Veils the row when Rename Everything is not loaded, or when the settings draw or
        /// the settings write is not the method this fix hooks.
        ///
        /// Вешает вуаль, если Rename Everything не загружен или отрисовка настроек либо запись
        /// настроек - не тот метод, который ставит этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (AccessTools.TypeByName(SettingsTypeName) == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.RenameEverythingSettingsSave,
                    FeatureName,
                    "Rename Everything! (" + PackageId + ")");
                return;
            }

            if (!TargetsReady())
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.RenameEverythingSettingsSave,
                    FeatureName,
                    "Rename Everything settings draw or settings write was not found.");
            }
        }

        /// <summary>
        /// Installs the draw mark and the settings-write skip when both methods are present.
        ///
        /// Ставит пометку отрисовки и пропуск записи настроек, когда оба метода на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                settingsType = AccessTools.TypeByName(SettingsTypeName);
                MethodInfo draw = DrawMethod();
                MethodInfo write = WriteMethod();
                if (settingsType == null || draw == null || write == null)
                {
                    NoteIfMissing();
                    return;
                }

                harmony.Patch(
                    draw,
                    prefix: new HarmonyMethod(
                        typeof(RenameEverythingSettingsSaveFixFeatures),
                        nameof(DoWindowContentsPrefix)),
                    finalizer: new HarmonyMethod(
                        typeof(RenameEverythingSettingsSaveFixFeatures),
                        nameof(DoWindowContentsFinalizer)));
                harmony.Patch(
                    write,
                    prefix: new HarmonyMethod(
                        typeof(RenameEverythingSettingsSaveFixFeatures),
                        nameof(WriteModSettingsPrefix)));
                Log.Message("[RenameEverythingSettingsSaveFix] Patches applied.");
            }
            catch (Exception e)
            {
                Log.Error("[RenameEverythingSettingsSaveFix] Failed to apply patches: " + e);
            }
        }

        /// <summary>
        /// Marks the Rename Everything settings draw so the write that follows it can be skipped.
        ///
        /// Помечает отрисовку настроек Rename Everything, чтобы следующую за ней запись можно
        /// было пропустить.
        /// </summary>
        public static void DoWindowContentsPrefix()
        {
            if (KebabTweaksSettings.IsRenameEverythingSettingsSaveFixEnabled())
            {
                drawingSettings = true;
            }
        }

        /// <summary>
        /// Clears the draw mark even when the original draw throws.
        ///
        /// Снимает пометку отрисовки, даже если исходная отрисовка бросает исключение.
        /// </summary>
        public static void DoWindowContentsFinalizer()
        {
            drawingSettings = false;
        }

        /// <summary>
        /// Skips the per-frame Rename Everything settings write. A postfix cannot run before
        /// InitSaving logs and throws, so the original write must not start. Closing the
        /// settings window still writes, because that call is outside this draw.
        ///
        /// Пропускает запись настроек Rename Everything на каждом кадре. Postfix не успевает
        /// выполниться до того, как InitSaving пишет ошибку и бросает исключение, поэтому
        /// исходная запись не должна начинаться. Закрытие окна настроек по-прежнему пишет,
        /// потому что этот вызов идёт вне этой отрисовки.
        /// </summary>
        public static bool WriteModSettingsPrefix(ModSettings settings)
        {
            if (!drawingSettings ||
                !KebabTweaksSettings.IsRenameEverythingSettingsSaveFixEnabled() ||
                settingsType == null ||
                settings == null ||
                !settingsType.IsInstanceOfType(settings))
            {
                return true;
            }

            return false;
        }

        static bool TargetsReady()
        {
            return DrawMethod() != null && WriteMethod() != null;
        }

        static MethodInfo DrawMethod()
        {
            Type type = settingsType ?? AccessTools.TypeByName(SettingsTypeName);
            if (type == null)
            {
                return null;
            }

            return AccessTools.Method(type, "DoWindowContents", new[] { typeof(UnityEngine.Rect) });
        }

        static MethodInfo WriteMethod()
        {
            return AccessTools.Method(
                typeof(LoadedModManager),
                nameof(LoadedModManager.WriteModSettings),
                new[] { typeof(string), typeof(string), typeof(ModSettings) });
        }
    }
}
