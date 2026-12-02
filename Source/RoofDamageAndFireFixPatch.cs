using System;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: Roof hit points are subtracted from a raw amount, so DebugSettings.enableDamage
    /// never reaches them. Shots, Combat Extended, and roof explosions ignite through
    /// TryIgniteRoofAt, which does not read enableRoofFires. A roof fire that is already
    /// burning only consults that setting when it spreads, so it keeps burning. WouldSurviveDamage
    /// is a separate question and stays active, so a skyfaller still bounces off a roof that
    /// has hit points.
    ///
    /// Fix: A prefix returns false before TakeDamageInternal and SpawnRoofFire while Enable
    /// damage is off, and before TryIgniteRoofAt while Enable roof fires is off. The roof-fire
    /// tick destroys a spawned fire and returns false while either toggle is off. A postfix
    /// cannot put back hit points already subtracted, unspawn a fire that already spread, or
    /// undo a tick that already ran. The hooks are not installed when the grid, the fire, the
    /// utility, or the roof-fire setting is absent. No Stratum type is named in a signature.
    /// WouldSurviveDamage is not patched. Leftover when any one of those sites already has
    /// its check. One site turns the whole fix off. Stratum absent stays current.
    ///
    /// Проблема: прочность крыши списывается из сырого числа, поэтому DebugSettings.enableDamage
    /// до неё не доходит. Выстрелы, Combat Extended и взрывы крыши поджигают через
    /// TryIgniteRoofAt, и этот метод не читает enableRoofFires. Уже горящая крыша смотрит на
    /// эту настройку только при распространении, поэтому продолжает гореть. WouldSurviveDamage
    /// - отдельный вопрос и остаётся активным, поэтому падающий объект по-прежнему отскакивает
    /// от крыши, у которой есть прочность.
    ///
    /// Исправление: префикс возвращает false до TakeDamageInternal и SpawnRoofFire, пока
    /// Enable damage выключен, и до TryIgniteRoofAt, пока Enable roof fires выключен. Тик
    /// пожара крыши уничтожает уже стоящий огонь и возвращает false, пока выключена любая из
    /// двух галок. Постфикс не вернёт уже списанную прочность, не уберёт огонь, который уже
    /// распространился, и не отменит уже прошедший тик. Хуки не ставятся, если нет сетки,
    /// пожара, утилиты или настройки пожара крыши. Тип Stratum не назван в сигнатуре.
    /// WouldSurviveDamage не патчится. Leftover, если хотя бы одно из этих мест уже содержит
    /// свою проверку. Одно место выключает фикс целиком. Без Stratum фикс остаётся актуальным.
    /// </summary>
    public static class RoofDamageAndFireFixFeatures
    {
        const string StratumPackageId = "SolarWeb.Stratum";
        const string StratumTypeName = "SolarWeb.Stratum.Stratum";
        const string GridTypeName = "SolarWeb.Stratum.MapComponents.RoofIntegrityGrid";
        const string FireTypeName = "SolarWeb.Stratum.Things.RoofFire";
        const string UtilityTypeName = "SolarWeb.Stratum.Utilities.RoofFireUtility";

        static PropertyInfo settingsProperty;
        static FieldInfo enableRoofFiresField;
        static MethodInfo takeDamage;
        static MethodInfo tick;
        static MethodInfo spawn;
        static MethodInfo ignite;
        static bool? ready;
        static bool loggedFailure;

        /// <summary>
        /// Veils the row when Stratum is not loaded, and when the roof methods are not the shape this fix calls.
        ///
        /// Вешает вуаль, если Stratum не загружен и если методы крыши - не той формы, которую зовёт этот фикс.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(StratumPackageId) || AccessTools.TypeByName(StratumTypeName) == null)
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.RoofDamageAndFire,
                    "Roof Damage And Fire Fix",
                    "Stratum (SolarWeb.Stratum)");
                return;
            }

            if (!Resolve())
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.RoofDamageAndFire,
                    "Roof Damage And Fire Fix",
                    "Stratum roof damage methods are not the shape this fix calls.");
            }
        }

        /// <summary>
        /// Installs the four early returns. Skips the install when a required member is absent.
        ///
        /// Ставит четыре ранних выхода. Не ставит их, если нужного члена нет.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                if (!Resolve())
                {
                    NoteIfMissing();
                    return;
                }

                harmony.Patch(takeDamage, prefix: Skip(nameof(SkipWhenDamageOff)));
                harmony.Patch(spawn, prefix: Skip(nameof(SkipWhenDamageOff)));
                harmony.Patch(ignite, prefix: Skip(nameof(SkipWhenRoofFiresOff)));
                harmony.Patch(tick, prefix: Skip(nameof(ExtinguishWhenDisallowed)));
                Log.Message("[RoofDamageAndFireFix] Patches applied.");
            }
            catch (Exception e)
            {
                Log.Error("[RoofDamageAndFireFix] Failed to apply patches: " + e);
            }
        }

        /// <summary>
        /// Skips hit-point subtraction and roof-fire spawn while Enable damage is off.
        ///
        /// Пропускает списание прочности и появление пожара крыши, пока Enable damage выключен.
        /// </summary>
        public static bool SkipWhenDamageOff()
        {
            try
            {
                if (!KebabTweaksSettings.IsRoofDamageAndFireFixEnabled())
                {
                    return true;
                }

                return DebugSettings.enableDamage;
            }
            catch (Exception e)
            {
                LogFailure(e);
                return true;
            }
        }

        /// <summary>
        /// Skips projectile, Combat Extended, and explosion ignition while Enable roof fires is off.
        ///
        /// Пропускает поджог от снаряда, Combat Extended и взрыва, пока Enable roof fires выключен.
        /// </summary>
        public static bool SkipWhenRoofFiresOff()
        {
            try
            {
                if (!KebabTweaksSettings.IsRoofDamageAndFireFixEnabled())
                {
                    return true;
                }

                return RoofFiresAllowed();
            }
            catch (Exception e)
            {
                LogFailure(e);
                return true;
            }
        }

        /// <summary>
        /// Puts out a roof fire that is already burning when either toggle disallows it, and skips the rest of that tick.
        ///
        /// Тушит уже горящую крышу, когда любая из галок это запрещает, и пропускает остаток этого тика.
        /// </summary>
        public static bool ExtinguishWhenDisallowed(Thing __instance)
        {
            try
            {
                if (!KebabTweaksSettings.IsRoofDamageAndFireFixEnabled())
                {
                    return true;
                }

                if (DebugSettings.enableDamage && RoofFiresAllowed())
                {
                    return true;
                }

                if (__instance != null && __instance.Spawned)
                {
                    __instance.Destroy();
                }

                return false;
            }
            catch (Exception e)
            {
                LogFailure(e);
                return true;
            }
        }

        /// <summary>
        /// Reads the roof-fire setting. An unreadable setting stays allowed, so a missing field does not put fires out.
        ///
        /// Читает настройку пожара крыши. Нечитаемая настройка остаётся разрешённой, поэтому отсутствующее поле не тушит огонь.
        /// </summary>
        static bool RoofFiresAllowed()
        {
            if (settingsProperty == null || enableRoofFiresField == null)
            {
                return true;
            }

            object settings = settingsProperty.GetValue(null, null);
            if (settings == null)
            {
                return true;
            }

            return (bool)enableRoofFiresField.GetValue(settings);
        }

        static bool Resolve()
        {
            if (ready.HasValue)
            {
                return ready.Value;
            }

            ready = false;
            Type stratum = AccessTools.TypeByName(StratumTypeName);
            Type grid = AccessTools.TypeByName(GridTypeName);
            Type fire = AccessTools.TypeByName(FireTypeName);
            Type utility = AccessTools.TypeByName(UtilityTypeName);
            if (stratum == null || grid == null || fire == null || utility == null)
            {
                return false;
            }

            settingsProperty = AccessTools.Property(stratum, "Settings");
            if (settingsProperty == null)
            {
                return false;
            }

            enableRoofFiresField = AccessTools.Field(settingsProperty.PropertyType, "enableRoofFires");
            takeDamage = OnlyDeclared(grid, "TakeDamageInternal");
            tick = OnlyDeclared(fire, "TickInterval");
            spawn = OnlyDeclared(utility, "SpawnRoofFire");
            ignite = OnlyDeclared(utility, "TryIgniteRoofAt");
            if (enableRoofFiresField == null || enableRoofFiresField.FieldType != typeof(bool) ||
                takeDamage == null || tick == null || spawn == null || ignite == null)
            {
                return false;
            }

            ready = true;
            return true;
        }

        static MethodInfo OnlyDeclared(Type type, string name)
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

        static HarmonyMethod Skip(string name)
        {
            return new HarmonyMethod(typeof(RoofDamageAndFireFixFeatures), name)
            {
                priority = Priority.First
            };
        }

        static void LogFailure(Exception e)
        {
            if (loggedFailure)
            {
                return;
            }

            loggedFailure = true;
            Log.Error("[RoofDamageAndFireFix] " + e);
        }
    }
}
