using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI.Group;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: Locks returns true from its door check before the animal rules when the pawn's
    /// lord CanOpenAnyDoor is true. LordJob_FormAndSendCaravan returns true unless the pawn is
    /// FenceBlocked. An animal without that flag therefore opens a door while the caravan is
    /// forming, including a door that does not allow animals.
    ///
    /// Fix: A postfix on LordJob_FormAndSendCaravan.CanOpenAnyDoor clears a true result only for
    /// an animal. The hook is installed only when Locks is active, that method still returns bool
    /// for one Pawn named p, still reads FenceBlocked, and does not already read Animal, and a
    /// Locks open method still calls CanOpenAnyDoor before its animal rules. Any miss skips the
    /// hook. No Locks type is named in a signature. A colonist of this lord stays true. A roamer
    /// that already returns false stays false. Off or a throw leaves the original result.
    ///
    /// Проблема: Locks возвращает true из проверки двери до правил для животных, когда
    /// CanOpenAnyDoor лорда пешки истинен. LordJob_FormAndSendCaravan возвращает true, если пешка
    /// не FenceBlocked. Животное без этого флага поэтому открывает дверь, пока собирается караван,
    /// в том числе дверь, которая животных не пускает.
    ///
    /// Исправление: postfix на LordJob_FormAndSendCaravan.CanOpenAnyDoor снимает истинный результат
    /// только у животного. Хук ставится, только когда Locks активен, этот метод всё ещё возвращает
    /// bool для одной Pawn с именем p, всё ещё читает FenceBlocked и ещё не читает Animal, а метод
    /// открытия Locks всё ещё зовёт CanOpenAnyDoor до своих правил для животных. Любой промах
    /// пропускает хук. Тип Locks в сигнатуре не назван. Колонист этого лорда остаётся допущен.
    /// Бродяга, который уже вернул false, остаётся false. Выключенный фикс или исключение оставляют
    /// исходный результат.
    /// </summary>
    public static class FormingCaravanDoorFixFeatures
    {
        const string PackageId = "avius.locks";
        const string UtilityTypeName = "Locks.LockUtility";
        const string LockStateTypeName = "Locks.LockState";
        const string FeatureName = "Forming Caravan Door Fix";

        static bool postfixFailed;

        /// <summary>
        /// Veils the row when Locks is absent or a call this hook depends on is missing.
        ///
        /// Вешает вуаль, если нет Locks или пропал вызов, от которого зависит этот хук.
        /// </summary>
        public static void NoteIfMissing()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                FeatureAvailability.SkipMissingMods(
                    FeatureAvailability.FormingCaravanDoor,
                    FeatureName,
                    "Locks (avius.locks)");
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.FormingCaravanDoor,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the caravan postfix when every dependent call is present.
        ///
        /// Ставит postfix каравана, когда все зависимые вызовы на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                string missing = MissingRequirement();
                if (missing != null)
                {
                    NoteIfMissing();
                    return;
                }

                harmony.Patch(
                    FindCaravanDoor(),
                    postfix: new HarmonyMethod(
                        typeof(FormingCaravanDoorFixFeatures),
                        nameof(CanOpenAnyDoor_Postfix))
                    {
                        priority = Priority.Last
                    });
                Log.Message("[HSK kebab tweaks] Forming Caravan Door Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.FormingCaravanDoor,
                    FeatureName,
                    "the forming caravan door hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Forming Caravan Door Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Sends an animal back to the door's animal rules while a caravan is forming.
        /// Returns the original result while the fix is off.
        ///
        /// Возвращает животное к правилам двери для животных, пока собирается караван.
        /// Пока фикс выключен, оставляет исходный результат.
        /// </summary>
        [HarmonyPriority(Priority.Last)]
        public static void CanOpenAnyDoor_Postfix(Pawn p, ref bool __result)
        {
            if (!KebabTweaksSettings.IsFormingCaravanDoorFixEnabled() || !__result || p?.RaceProps == null)
            {
                return;
            }

            try
            {
                if (p.RaceProps.Animal)
                {
                    __result = false;
                }
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Error("[HSK kebab tweaks] Forming Caravan Door Fix failed, leaving the original door result: " + e);
                }
            }
        }

        static string MissingRequirement()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                return "Locks (avius.locks) is not active.";
            }

            if (FindCaravanDoor() == null)
            {
                return "LordJob_FormAndSendCaravan.CanOpenAnyDoor was not found, or it no longer returns bool for one Pawn named p after reading FenceBlocked and before any animal check.";
            }

            if (FindLocksOpen() == null)
            {
                return "the Locks open method no longer calls CanOpenAnyDoor before its animal rules.";
            }

            return null;
        }

        static MethodInfo FindCaravanDoor()
        {
            MethodInfo method = AccessTools.Method(
                typeof(LordJob_FormAndSendCaravan),
                nameof(LordJob_FormAndSendCaravan.CanOpenAnyDoor));
            if (method == null || method.IsStatic || method.ReturnType != typeof(bool))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 1 || parameters[0].ParameterType != typeof(Pawn) || parameters[0].Name != "p")
            {
                return null;
            }

            if (FirstCall(method, typeof(Pawn).FullName, "get_FenceBlocked") < 0 &&
                FirstCall(method, typeof(RaceProperties).FullName, "get_FenceBlocked") < 0)
            {
                return null;
            }

            if (FirstCall(method, typeof(RaceProperties).FullName, "get_Animal") >= 0)
            {
                return null;
            }

            return method;
        }

        /// <summary>
        /// Finds the Locks method that still allows the lord door before it reads an animal rule.
        ///
        /// Ищет метод Locks, который всё ещё пускает по двери лорда до правила для животных.
        /// </summary>
        static MethodInfo FindLocksOpen()
        {
            Type utility = AccessTools.TypeByName(UtilityTypeName);
            if (utility == null)
            {
                return null;
            }

            foreach (MethodInfo method in utility.GetMethods(
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            {
                if (method == null || !method.IsStatic || method.ReturnType != typeof(bool) || method.GetMethodBody() == null)
                {
                    continue;
                }

                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length < 2 ||
                    parameters[0].ParameterType != typeof(ThingWithComps) ||
                    parameters[1].ParameterType != typeof(Pawn))
                {
                    continue;
                }

                int door = FirstCall(method, typeof(LordJob).FullName, "CanOpenAnyDoor");
                if (door < 0)
                {
                    door = FirstCall(method, typeof(LordJob_FormAndSendCaravan).FullName, "CanOpenAnyDoor");
                }

                if (door < 0)
                {
                    continue;
                }

                int animalRule = Earliest(
                    FirstCall(method, UtilityTypeName, "HandleAnimals"),
                    FirstCall(method, typeof(RaceProperties).FullName, "get_Animal"),
                    FirstLoad(method, LockStateTypeName, "allowAnimals"));
                if (animalRule >= 0 && door < animalRule)
                {
                    return method;
                }
            }

            return null;
        }

        static int Earliest(int first, int second, int third)
        {
            int best = -1;
            if (first >= 0)
            {
                best = first;
            }

            if (second >= 0 && (best < 0 || second < best))
            {
                best = second;
            }

            if (third >= 0 && (best < 0 || third < best))
            {
                best = third;
            }

            return best;
        }

        static int FirstCall(MethodInfo method, string typeFullName, string memberName)
        {
            return FirstReference(method, typeFullName, memberName, field: false);
        }

        static int FirstLoad(MethodInfo method, string typeFullName, string memberName)
        {
            return FirstReference(method, typeFullName, memberName, field: true);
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
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return i;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return i;
                        }
                    }
                }
                catch
                {
                }
            }

            return -1;
        }
    }
}
