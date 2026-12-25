using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: CommunicableDiseases.DoSettingsWindowContents draws the Communicable Diseases
    /// settings and then calls ModSettings.Write on every frame the window is open.
    /// WriteModSettings opens SaveData\Config\Mod_Core_SK_CommunicableDiseases.xml with
    /// FileShare.None. When that file is already open, ScribeSaver.InitSaving logs IOException
    /// and throws, and Dialog_ModSettings stops filling the window. The same pair of errors
    /// repeats until the window closes. Dialog_ModSettings.PreClose already calls
    /// Mod.WriteSettings, so the per-frame write is not what saves the settings.
    ///
    /// Fix: a prefix on DoSettingsWindowContents marks that draw, and a finalizer clears the
    /// mark. While the mark is set, a prefix on LoadedModManager.WriteModSettings returns false
    /// only for CommunicableDiseasesSettings, so that frame does not open the xml. A postfix
    /// cannot stop InitSaving from logging and throwing, and a finalizer on the draw would still
    /// leave the InitSaving error in the log. Closing the window still writes the settings.
    /// Another mod's settings write is left alone. The hook is installed only when
    /// DoSettingsWindowContents is an instance method with one Rect, the static settings field
    /// is CommunicableDiseasesSettings, that method still calls ModSettings.Write or
    /// LoadedModManager.WriteModSettings, and WriteModSettings is the three-argument method.
    /// A missing type, a missing call, or a
    /// throw while reading the method skips the hook and veils the row. No Communicable
    /// Diseases type is named in a signature. The check reads the method body and does not
    /// call Write.
    ///
    /// Проблема: CommunicableDiseases.DoSettingsWindowContents рисует настройки Communicable
    /// Diseases и затем на каждом кадре открытого окна зовёт ModSettings.Write. WriteModSettings
    /// открывает SaveData\Config\Mod_Core_SK_CommunicableDiseases.xml с FileShare.None. Если файл
    /// уже открыт, ScribeSaver.InitSaving пишет IOException и бросает исключение, и
    /// Dialog_ModSettings перестаёт заполнять окно. Та же пара ошибок повторяется, пока окно не
    /// закроют. Dialog_ModSettings.PreClose уже зовёт Mod.WriteSettings, поэтому запись на каждом
    /// кадре настройки не сохраняет.
    ///
    /// Исправление: prefix на DoSettingsWindowContents помечает эту отрисовку, finalizer снимает
    /// пометку. Пока пометка стоит, prefix на LoadedModManager.WriteModSettings возвращает false
    /// только для CommunicableDiseasesSettings, и этот кадр xml не открывает. Postfix не может
    /// остановить запись ошибки и исключение в InitSaving, а finalizer отрисовки всё равно
    /// оставил бы ошибку InitSaving в логе. Закрытие окна по-прежнему пишет настройки. Запись
    /// настроек другого мода не трогается. Хук ставится, только когда DoSettingsWindowContents -
    /// метод экземпляра с одним Rect, статическое поле settings имеет тип
    /// CommunicableDiseasesSettings, этот метод всё ещё зовёт ModSettings.Write или
    /// LoadedModManager.WriteModSettings, а WriteModSettings - метод с тремя аргументами.
    /// Пропавший тип, пропавший вызов или
    /// исключение при чтении метода пропускают хук и затемняют строку. Тип Communicable Diseases
    /// в сигнатуре не назван. Проверка читает тело метода и не вызывает Write.
    /// </summary>
    public static class CommunicableDiseasesSettingsSaveFeatures
    {
        const string ModTypeName = "CommunicableDiseases.CommunicableDiseases";
        const string SettingsTypeName = "CommunicableDiseases.CommunicableDiseasesSettings";
        const string FeatureName = "Communicable Diseases Settings Save";

        static Type settingsType;
        static bool drawingSettings;

        /// <summary>
        /// Veils the row when Communicable Diseases is not loaded, or when the settings draw
        /// no longer calls ModSettings.Write or LoadedModManager.WriteModSettings, or when the
        /// settings field or the settings write
        /// is not the member this fix hooks.
        ///
        /// Вешает вуаль, если Communicable Diseases не загружен, или отрисовка настроек больше
        /// не зовёт ModSettings.Write или LoadedModManager.WriteModSettings, или поле настроек
        /// либо запись настроек - не тот член,
        /// который ставит этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            try
            {
                string missing = MissingRequirement();
                if (missing == null)
                {
                    return;
                }

                if (AccessTools.TypeByName(ModTypeName) == null && !CoreSkActive())
                {
                    FeatureAvailability.SkipMissingMods(
                        FeatureAvailability.CommunicableDiseasesSettingsSave,
                        FeatureName,
                        FeatureAvailability.CoreSk);
                    return;
                }

                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CommunicableDiseasesSettingsSave,
                    FeatureName,
                    missing);
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CommunicableDiseasesSettingsSave,
                    FeatureName,
                    "the Communicable Diseases settings draw could not be read (" + e.GetType().Name + ").");
            }
        }

        /// <summary>
        /// Installs the draw mark and the settings-write skip when the per-frame write is still
        /// in the draw. A failed read skips the hook and does not leave startup.
        ///
        /// Ставит пометку отрисовки и пропуск записи настроек, когда запись на каждом кадре всё
        /// ещё в отрисовке. Неудачное чтение пропускает хук и не выходит из запуска.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                string missing = MissingRequirement();
                MethodInfo draw = DrawMethod();
                MethodInfo write = WriteMethod();
                settingsType = SettingsType();
                if (missing != null || draw == null || write == null || settingsType == null)
                {
                    NoteIfMissing();
                    return;
                }

                harmony.Patch(
                    draw,
                    prefix: new HarmonyMethod(
                        typeof(CommunicableDiseasesSettingsSaveFeatures),
                        nameof(DoSettingsWindowContentsPrefix)),
                    finalizer: new HarmonyMethod(
                        typeof(CommunicableDiseasesSettingsSaveFeatures),
                        nameof(DoSettingsWindowContentsFinalizer)));
                harmony.Patch(
                    write,
                    prefix: new HarmonyMethod(
                        typeof(CommunicableDiseasesSettingsSaveFeatures),
                        nameof(WriteModSettingsPrefix)));
                Log.Message("[HSK kebab tweaks] Communicable Diseases Settings Save loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CommunicableDiseasesSettingsSave,
                    FeatureName,
                    "the settings write hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Communicable Diseases Settings Save failed to apply: " + e);
            }
        }

        /// <summary>
        /// Marks the Communicable Diseases settings draw so the write that follows it can be
        /// skipped.
        ///
        /// Помечает отрисовку настроек Communicable Diseases, чтобы следующую за ней запись
        /// можно было пропустить.
        /// </summary>
        public static void DoSettingsWindowContentsPrefix()
        {
            if (KebabTweaksSettings.IsCommunicableDiseasesSettingsSaveEnabled())
            {
                drawingSettings = true;
            }
        }

        /// <summary>
        /// Clears the draw mark even when the original draw throws.
        ///
        /// Снимает пометку отрисовки, даже если исходная отрисовка бросает исключение.
        /// </summary>
        public static void DoSettingsWindowContentsFinalizer()
        {
            drawingSettings = false;
        }

        /// <summary>
        /// Skips the per-frame Communicable Diseases settings write. A postfix cannot run before
        /// InitSaving logs and throws, so the original write must not start. Closing the
        /// settings window still writes, because that call is outside this draw.
        ///
        /// Пропускает запись настроек Communicable Diseases на каждом кадре. Postfix не успевает
        /// выполниться до того, как InitSaving пишет ошибку и бросает исключение, поэтому
        /// исходная запись не должна начинаться. Закрытие окна настроек по-прежнему пишет,
        /// потому что этот вызов идёт вне этой отрисовки.
        /// </summary>
        public static bool WriteModSettingsPrefix(ModSettings settings)
        {
            if (!drawingSettings ||
                !KebabTweaksSettings.IsCommunicableDiseasesSettingsSaveEnabled() ||
                settingsType == null ||
                settings == null ||
                !settingsType.IsInstanceOfType(settings))
            {
                return true;
            }

            return false;
        }

        static string MissingRequirement()
        {
            try
            {
                if (AccessTools.TypeByName(ModTypeName) == null)
                {
                    return "Communicable Diseases is not loaded.";
                }

                Type settings = SettingsType();
                if (settings == null || !typeof(ModSettings).IsAssignableFrom(settings) ||
                    settings == typeof(ModSettings))
                {
                    return "CommunicableDiseasesSettings was not found, or it is no longer a ModSettings type.";
                }

                Type modType = AccessTools.TypeByName(ModTypeName);
                FieldInfo field = modType == null ? null : AccessTools.Field(modType, "settings");
                if (field == null || !field.IsStatic || field.FieldType != settings)
                {
                    return "CommunicableDiseases.settings was not found, or it is no longer the static CommunicableDiseasesSettings field.";
                }

                MethodInfo draw = DrawMethod();
                if (draw == null || draw.IsStatic || draw.ReturnType != typeof(void) ||
                    draw.GetParameters().Length != 1 ||
                    draw.GetParameters()[0].ParameterType != typeof(UnityEngine.Rect))
                {
                    return "CommunicableDiseases.DoSettingsWindowContents was not found, or it is no longer an instance method with one Rect.";
                }

                if (WriteMethod() == null)
                {
                    return "LoadedModManager.WriteModSettings was not found, or it no longer takes a mod id, a handle name, and ModSettings.";
                }

                if (!CallsPerFrameWrite(draw))
                {
                    return "CommunicableDiseases.DoSettingsWindowContents no longer calls ModSettings.Write or LoadedModManager.WriteModSettings.";
                }

                return null;
            }
            catch (Exception e)
            {
                return "the Communicable Diseases settings draw could not be read (" + e.GetType().Name + ").";
            }
        }

        static bool CoreSkActive()
        {
            return ModLister.GetActiveModWithIdentifier("skyarkhangel.HSK") != null;
        }

        static Type SettingsType()
        {
            return AccessTools.TypeByName(SettingsTypeName);
        }

        static MethodInfo DrawMethod()
        {
            Type type = AccessTools.TypeByName(ModTypeName);
            if (type == null)
            {
                return null;
            }

            return AccessTools.Method(type, "DoSettingsWindowContents", new[] { typeof(UnityEngine.Rect) });
        }

        static MethodInfo WriteMethod()
        {
            return AccessTools.Method(
                typeof(LoadedModManager),
                nameof(LoadedModManager.WriteModSettings),
                new[] { typeof(string), typeof(string), typeof(ModSettings) });
        }

        /// <summary>
        /// True when the draw still calls ModSettings.Write or LoadedModManager.WriteModSettings.
        /// Reading the body does not run the method. A token that no longer resolves is ignored,
        /// and no matching call means the per-frame write is gone.
        ///
        /// Истина, когда отрисовка всё ещё зовёт ModSettings.Write или
        /// LoadedModManager.WriteModSettings. Чтение тела метод не запускает. Токен, который
        /// больше не резолвится, пропускается, а отсутствие такого вызова значит, что записи на
        /// каждом кадре уже нет.
        /// </summary>
        static bool CallsPerFrameWrite(MethodInfo method)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null)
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
                    if (resolved == null || resolved.DeclaringType == null)
                    {
                        continue;
                    }

                    if (resolved.Name == "Write" &&
                        resolved.GetParameters().Length == 0 &&
                        typeof(ModSettings).IsAssignableFrom(resolved.DeclaringType))
                    {
                        return true;
                    }

                    if (resolved.Name == "WriteModSettings" &&
                        resolved.GetParameters().Length == 3 &&
                        resolved.DeclaringType == typeof(LoadedModManager))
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
