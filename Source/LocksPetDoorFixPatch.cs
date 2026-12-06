using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: Locks HandleAnimals returns true for a same-faction animal at or under MaxPetSize
    /// when OnlyPets is set, then falls through to a general return true. A colony animal above
    /// that size still opens a door set to pets. A small animal of another faction does the same
    /// when allies may use the door. PensDoor is a separate choice and must keep the result
    /// HandleAnimals already returned.
    ///
    /// Fix: A postfix on HandleAnimals sets the result false only when that early allow did not
    /// match and PensDoor is clear. The hook is installed only when Locks is active and
    /// HandleAnimals, GetRespectedState, and the lock fields still have the shape this postfix
    /// reads, and those methods still call the members named below. Any miss skips the hook.
    /// No Locks type is named in a signature. A qualifying pet stays allowed. An already false
    /// result stays false. Off or a throw leaves the original result.
    ///
    /// Проблема: Locks HandleAnimals возвращает true для животного той же фракции не крупнее
    /// MaxPetSize, когда включён OnlyPets, а затем проваливается в общий return true. Животное
    /// поселения крупнее этого размера всё равно открывает дверь в режиме питомцев. Мелкое
    /// животное другой фракции делает то же, когда союзникам можно пользоваться дверью.
    /// PensDoor - отдельный выбор и должен сохранить результат, который HandleAnimals уже вернул.
    ///
    /// Исправление: postfix на HandleAnimals ставит false только когда это раннее разрешение не
    /// совпало и PensDoor выключен. Хук ставится, только когда Locks активен и HandleAnimals,
    /// GetRespectedState и поля замка всё ещё имеют форму, которую читает этот postfix, и эти
    /// методы всё ещё зовут перечисленные ниже члены. Любой промах пропускает хук. Тип Locks в
    /// сигнатуре не назван. Подходящий питомец остаётся допущен. Уже ложный результат остаётся
    /// ложным. Выключенный фикс или исключение оставляют исходный результат.
    /// </summary>
    public static class LocksPetDoorFixFeatures
    {
        const string PackageId = "avius.locks";
        const string UtilityTypeName = "Locks.LockUtility";
        const string CompTypeName = "Locks.CompLock";
        const string LockDataTypeName = "Locks.LockData";
        const string LockStateTypeName = "Locks.LockState";
        const string AnimalDoorTypeName = "Locks.AnimalDoor";
        const string FeatureName = "Pets Door Fix";

        static bool postfixFailed;
        static Type compType;
        static PropertyInfo lockDataProperty;
        static FieldInfo currentStateField;
        static FieldInfo wantedStateField;
        static FieldInfo animalDoorField;
        static FieldInfo onlyPetsField;
        static FieldInfo pensDoorField;
        static float maxPetSize;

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
                    FeatureAvailability.LocksPetDoor,
                    FeatureName,
                    "Locks (avius.locks)");
                return;
            }

            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.LocksPetDoor,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the pets postfix when every dependent call is present.
        ///
        /// Ставит postfix питомцев, когда все зависимые вызовы на месте.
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

                if (!CacheMembers())
                {
                    FeatureAvailability.SkipHandled(
                        FeatureAvailability.LocksPetDoor,
                        FeatureName,
                        "the lock fields could not be read.");
                    return;
                }

                harmony.Patch(
                    FindHandleAnimals(),
                    postfix: new HarmonyMethod(
                        typeof(LocksPetDoorFixFeatures),
                        nameof(HandleAnimals_Postfix))
                    {
                        priority = Priority.Last
                    });
                Log.Message("[HSK kebab tweaks] Pets Door Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.LocksPetDoor,
                    FeatureName,
                    "the pets door hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Pets Door Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Denies an animal that missed the small same-faction allow while pets mode is on and
        /// the pens flag is clear. Returns the original result while the fix is off.
        ///
        /// Отказывает животному, которое не прошло раннее разрешение мелкого своей фракции, пока
        /// включён режим питомцев и флаг загона выключен. Пока фикс выключен, оставляет исходный
        /// результат.
        /// </summary>
        [HarmonyPriority(Priority.Last)]
        public static void HandleAnimals_Postfix(ThingWithComps door, Pawn pawn, ref bool __result)
        {
            if (!KebabTweaksSettings.IsLocksPetDoorFixEnabled() || !__result || door == null || pawn?.RaceProps == null)
            {
                return;
            }

            try
            {
                if (!pawn.RaceProps.Animal)
                {
                    return;
                }

                if (pawn.RaceProps.baseBodySize <= maxPetSize && pawn.Faction == door.Faction)
                {
                    return;
                }

                object animalDoor = AnimalDoorOf(door, pawn);
                if (animalDoor == null)
                {
                    return;
                }

                if ((bool)pensDoorField.GetValue(animalDoor))
                {
                    return;
                }

                if ((bool)onlyPetsField.GetValue(animalDoor))
                {
                    __result = false;
                }
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Error("[HSK kebab tweaks] Pets Door Fix failed, leaving the original door result: " + e);
                }
            }
        }

        static string MissingRequirement()
        {
            if (!ModsConfig.IsActive(PackageId))
            {
                return "Locks (avius.locks) is not active.";
            }

            MethodInfo animals = FindHandleAnimals();
            if (animals == null)
            {
                return "LockUtility.HandleAnimals was not found, or it does not return bool for a door, a pawn, a lock state, and a builder.";
            }

            MethodInfo respected = FindRespectedState();
            if (respected == null)
            {
                return "LockUtility.GetRespectedState was not found, or it does not return a lock state for a door and a pawn.";
            }

            string field = MissingField();
            if (field != null)
            {
                return field;
            }

            string call = MissingCall(animals, respected);
            if (call != null)
            {
                return call + " was not found where this fix reads it.";
            }

            return null;
        }

        static string MissingField()
        {
            Type utility = AccessTools.TypeByName(UtilityTypeName);
            FieldInfo size = utility == null ? null : AccessTools.Field(utility, "MaxPetSize");
            if (size == null || !size.IsStatic || size.FieldType != typeof(float))
            {
                return "LockUtility.MaxPetSize was not found, or it is not a static float.";
            }

            Type comp = AccessTools.TypeByName(CompTypeName);
            PropertyInfo data = comp == null ? null : AccessTools.Property(comp, "LockData");
            if (data == null || data.PropertyType == null || data.PropertyType.FullName != LockDataTypeName)
            {
                return "CompLock.LockData was not found, or it is not lock data.";
            }

            Type lockData = AccessTools.TypeByName(LockDataTypeName);
            if (!StateField(lockData, "CurrentState") || !StateField(lockData, "WantedState"))
            {
                return "LockData.CurrentState or LockData.WantedState was not found, or it is not a lock state.";
            }

            Type state = AccessTools.TypeByName(LockStateTypeName);
            FieldInfo animalDoor = state == null ? null : AccessTools.Field(state, "AnimalDoor");
            if (animalDoor == null || animalDoor.FieldType == null || animalDoor.FieldType.FullName != AnimalDoorTypeName)
            {
                return "LockState.AnimalDoor was not found, or it is not an animal door.";
            }

            Type animal = AccessTools.TypeByName(AnimalDoorTypeName);
            if (!BoolField(animal, "OnlyPets") || !BoolField(animal, "PensDoor"))
            {
                return "AnimalDoor.OnlyPets or AnimalDoor.PensDoor was not found, or it is not a bool.";
            }

            return null;
        }

        static string MissingCall(MethodInfo animals, MethodInfo respected)
        {
            if (!BodyLoads(animals, AnimalDoorTypeName, "OnlyPets"))
            {
                return "AnimalDoor.OnlyPets";
            }

            if (!BodyLoads(animals, AnimalDoorTypeName, "PensDoor"))
            {
                return "AnimalDoor.PensDoor";
            }

            if (!BodyLoads(animals, UtilityTypeName, "MaxPetSize"))
            {
                return "LockUtility.MaxPetSize";
            }

            if (!BodyCalls(respected, typeof(Pawn).FullName, "get_IsPrisoner"))
            {
                return "Pawn.IsPrisoner";
            }

            if (!BodyCalls(respected, "RimWorld.FactionUtility", "HostileTo") &&
                !BodyCalls(respected, typeof(Faction).FullName, "HostileTo"))
            {
                return "Faction.HostileTo";
            }

            if (!BodyCalls(respected, typeof(Pawn).FullName, "get_InMentalState"))
            {
                return "Pawn.InMentalState";
            }

            if (!BodyLoads(respected, LockDataTypeName, "CurrentState"))
            {
                return "LockData.CurrentState";
            }

            if (!BodyLoads(respected, LockDataTypeName, "WantedState"))
            {
                return "LockData.WantedState";
            }

            return null;
        }

        static MethodInfo FindHandleAnimals()
        {
            Type utility = AccessTools.TypeByName(UtilityTypeName);
            MethodInfo method = utility == null ? null : AccessTools.Method(utility, "HandleAnimals");
            if (method == null || !method.IsStatic || method.ReturnType != typeof(bool))
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 4)
            {
                return null;
            }

            if (parameters[0].ParameterType != typeof(ThingWithComps) || parameters[0].Name != "door")
            {
                return null;
            }

            if (parameters[1].ParameterType != typeof(Pawn) || parameters[1].Name != "pawn")
            {
                return null;
            }

            if (parameters[2].ParameterType == null || parameters[2].ParameterType.FullName != LockStateTypeName)
            {
                return null;
            }

            if (parameters[3].ParameterType != typeof(StringBuilder))
            {
                return null;
            }

            return method;
        }

        static MethodInfo FindRespectedState()
        {
            Type utility = AccessTools.TypeByName(UtilityTypeName);
            MethodInfo method = utility == null ? null : AccessTools.Method(utility, "GetRespectedState");
            if (method == null || !method.IsStatic || method.ReturnType == null ||
                method.ReturnType.FullName != LockStateTypeName)
            {
                return null;
            }

            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length != 2)
            {
                return null;
            }

            if (parameters[0].ParameterType != typeof(ThingWithComps) || parameters[0].Name != "door")
            {
                return null;
            }

            if (parameters[1].ParameterType != typeof(Pawn) || parameters[1].Name != "p")
            {
                return null;
            }

            return method;
        }

        static bool CacheMembers()
        {
            Type utility = AccessTools.TypeByName(UtilityTypeName);
            compType = AccessTools.TypeByName(CompTypeName);
            Type lockData = AccessTools.TypeByName(LockDataTypeName);
            Type state = AccessTools.TypeByName(LockStateTypeName);
            Type animal = AccessTools.TypeByName(AnimalDoorTypeName);
            FieldInfo size = utility == null ? null : AccessTools.Field(utility, "MaxPetSize");
            lockDataProperty = compType == null ? null : AccessTools.Property(compType, "LockData");
            currentStateField = lockData == null ? null : AccessTools.Field(lockData, "CurrentState");
            wantedStateField = lockData == null ? null : AccessTools.Field(lockData, "WantedState");
            animalDoorField = state == null ? null : AccessTools.Field(state, "AnimalDoor");
            onlyPetsField = animal == null ? null : AccessTools.Field(animal, "OnlyPets");
            pensDoorField = animal == null ? null : AccessTools.Field(animal, "PensDoor");
            if (size == null || lockDataProperty == null || currentStateField == null || wantedStateField == null ||
                animalDoorField == null || onlyPetsField == null || pensDoorField == null)
            {
                return false;
            }

            maxPetSize = (float)size.GetValue(null);
            return true;
        }

        /// <summary>
        /// Reads the animal door from the same current or wanted state GetRespectedState uses.
        ///
        /// Читает дверь животных из того же текущего или желаемого состояния, которое берёт
        /// GetRespectedState.
        /// </summary>
        static object AnimalDoorOf(ThingWithComps door, Pawn pawn)
        {
            List<ThingComp> comps = door.AllComps;
            if (comps == null)
            {
                return null;
            }

            ThingComp comp = null;
            for (int i = 0; i < comps.Count; i++)
            {
                ThingComp candidate = comps[i];
                if (candidate != null && candidate.GetType() == compType)
                {
                    comp = candidate;
                    break;
                }
            }

            if (comp == null)
            {
                return null;
            }

            object lockData = lockDataProperty.GetValue(comp);
            if (lockData == null)
            {
                return null;
            }

            bool current = pawn.IsPrisoner ||
                (door.Faction != null && door.Faction.HostileTo(pawn.Faction)) ||
                pawn.InMentalState;
            object state = (current ? currentStateField : wantedStateField).GetValue(lockData);
            return state == null ? null : animalDoorField.GetValue(state);
        }

        static bool StateField(Type type, string name)
        {
            FieldInfo field = type == null ? null : AccessTools.Field(type, name);
            return field != null && field.FieldType != null && field.FieldType.FullName == LockStateTypeName;
        }

        static bool BoolField(Type type, string name)
        {
            FieldInfo field = type == null ? null : AccessTools.Field(type, name);
            return field != null && field.FieldType == typeof(bool);
        }

        static bool BodyCalls(MethodInfo method, string typeFullName, string memberName)
        {
            return BodyReferences(method, typeFullName, memberName, field: false);
        }

        static bool BodyLoads(MethodInfo method, string typeFullName, string memberName)
        {
            return BodyReferences(method, typeFullName, memberName, field: true);
        }

        static bool BodyReferences(MethodInfo method, string typeFullName, string memberName, bool field)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null || typeFullName == null || memberName == null)
            {
                return false;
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
                            return true;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            return true;
                        }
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
