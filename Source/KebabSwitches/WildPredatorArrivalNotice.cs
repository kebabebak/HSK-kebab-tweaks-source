using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace HSK.KebabTweaks.KebabSwitches
{
    /// <summary>
    /// Problem: a wild predator that can hunt a colonist when it is hungry walks onto the colony map with no upper-left message. The spawn and a predator herd migration do not send one. An animal that is already hostile, manhunter, or scaria already has its own notice.
    ///
    /// Fix: while WildAnimalSpawner.SpawnRandomWildAnimalAt or IncidentWorker_HerdMigration.TryExecuteWorker runs, each spawned predator with no faction is counted into one neutral message. The click target is the first arrival cell. Message history only opens that text, so the pawn is not stored. A later entry on the same map, while that message is still up, sets the text to x2, x3. Map generation, loading, births, eggs, attacks, player animals, and caravan animals are outside these calls or fail the faction check. The GenSpawn and GenPlace postfix returns immediately unless one of those calls is running. A flyer is read from the skyfaller that those calls place.
    ///
    /// Проблема: дикий хищник, который может охотиться на поселенца от голода, заходит на карту поселения без сообщения слева вверху. Спавн и миграция стада хищников его не шлют. Животное, которое уже враждебно, агриозно или со скарией, уже имеет своё уведомление.
    ///
    /// Исправление: пока идут WildAnimalSpawner.SpawnRandomWildAnimalAt или IncidentWorker_HerdMigration.TryExecuteWorker, каждый появившийся хищник без фракции попадает в одно нейтральное сообщение. Цель клика - первая клетка появления. История сообщений открывает только этот текст, поэтому пешка не хранится. Следующий заход на ту же карту, пока сообщение ещё на экране, ставит текст x2, x3. Генерация карты, загрузка, рождение, яйца, атака, животные игрока и каравана вне этих вызовов или не проходят проверку фракции. Postfix на GenSpawn и GenPlace сразу выходит, если ни один из этих вызовов не идёт. Летун читается из skyfaller, который ставят эти вызовы.
    /// </summary>
    public static class WildPredatorArrivalNotice
    {
        struct Arrival
        {
            public Pawn Pawn;
            public IntVec3 Cell;
            public Map Map;
        }

        static readonly List<Arrival> Pending = new List<Arrival>();
        static readonly Vector2 UncachedSize = new Vector2(-1f, -1f);

        static int depth;
        static bool loggedFailure;
        static Message toast;
        static Map toastMap;
        static int toastCount;
        static FieldInfo cachedSizeField;
        static FieldInfo liveMessagesField;

        /// <summary>
        /// Installs the entry hooks. The checkbox is read when an entry runs, so it applies without a restart.
        ///
        /// Ставит хуки захода. Чекбокс читается в момент захода, поэтому перезапуск не нужен.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                PatchEntries(harmony, typeof(WildAnimalSpawner), "SpawnRandomWildAnimalAt", nameof(EnterSpawner));
                PatchEntries(harmony, typeof(IncidentWorker_HerdMigration), "TryExecuteWorker", nameof(EnterHerd));
                PatchPlaces(harmony, typeof(GenSpawn), "Spawn", typeof(Thing), nameof(AfterSpawned));
                PatchPlaces(harmony, typeof(GenPlace), "TryPlaceThing", typeof(bool), nameof(AfterPlaced));
            }
            catch (Exception ex)
            {
                Log.Error("[HSK kebab tweaks][kebab switches] Wild predator notice failed to apply: " + ex);
            }
        }

        static void PatchEntries(Harmony harmony, Type type, string name, string prefixName)
        {
            HarmonyMethod prefix = new HarmonyMethod(typeof(WildPredatorArrivalNotice), prefixName);
            HarmonyMethod finalizer = new HarmonyMethod(typeof(WildPredatorArrivalNotice), nameof(Leave));
            foreach (MethodInfo method in AccessTools.GetDeclaredMethods(type))
            {
                if (method.IsStatic || !string.Equals(method.Name, name, StringComparison.Ordinal))
                {
                    continue;
                }

                try
                {
                    harmony.Patch(method, prefix, finalizer: finalizer);
                }
                catch (Exception ex)
                {
                    Log.Warning("[HSK kebab tweaks][kebab switches] Wild predator notice skipped " + type.Name + "." + name + ": " + ex.Message);
                }
            }
        }

        static void PatchPlaces(Harmony harmony, Type type, string name, Type returnType, string postfixName)
        {
            HarmonyMethod postfix = new HarmonyMethod(typeof(WildPredatorArrivalNotice), postfixName);
            foreach (MethodInfo method in AccessTools.GetDeclaredMethods(type))
            {
                if (!string.Equals(method.Name, name, StringComparison.Ordinal) || method.ReturnType != returnType || method.IsGenericMethod)
                {
                    continue;
                }

                try
                {
                    harmony.Patch(method, postfix: postfix);
                }
                catch (Exception ex)
                {
                    Log.Warning("[HSK kebab tweaks][kebab switches] Wild predator notice skipped " + type.Name + "." + name + ": " + ex.Message);
                }
            }
        }

        public static void EnterSpawner(ref bool __state)
        {
            __state = false;
            Begin(null, ref __state);
        }

        public static void EnterHerd(IncidentParms parms, ref bool __state)
        {
            __state = false;
            Begin(parms?.target as Map, ref __state);
        }

        public static void Leave(ref bool __state)
        {
            if (!__state)
            {
                return;
            }

            depth--;
            if (depth < 0)
            {
                depth = 0;
            }

            if (depth == 0)
            {
                Flush();
            }
        }

        public static void AfterSpawned(Thing __result)
        {
            if (depth <= 0 || __result == null)
            {
                return;
            }

            Note(__result);
        }

        public static void AfterPlaced(bool __result, object[] __args)
        {
            if (depth <= 0 || !__result || __args == null || __args.Length == 0)
            {
                return;
            }

            Note(__args[0] as Thing);
        }

        static void Begin(Map map, ref bool __state)
        {
            if (!KebabTweaksSettings.AddWildPredatorsNearbyMessage)
            {
                return;
            }

            if (map != null && !map.IsPlayerHome)
            {
                return;
            }

            if (MapGenerator.mapBeingGenerated != null || Scribe.mode != LoadSaveMode.Inactive)
            {
                return;
            }

            __state = true;
            depth++;
        }

        static void Note(Thing thing)
        {
            Pawn pawn = thing as Pawn;
            if (pawn != null)
            {
                Remember(pawn, pawn.Position, pawn.Map);
                return;
            }

            Skyfaller skyfaller = thing as Skyfaller;
            if (skyfaller == null)
            {
                return;
            }

            ThingOwner held = ((IThingHolder)skyfaller).GetDirectlyHeldThings();
            if (held == null)
            {
                return;
            }

            IntVec3 cell = skyfaller.Position;
            Map map = skyfaller.Map;
            for (int i = 0; i < held.Count; i++)
            {
                Remember(held[i] as Pawn, cell, map);
            }
        }

        static void Remember(Pawn pawn, IntVec3 cell, Map map)
        {
            if (pawn == null || map == null || !cell.IsValid)
            {
                return;
            }

            for (int i = 0; i < Pending.Count; i++)
            {
                if (Pending[i].Pawn == pawn)
                {
                    return;
                }
            }

            Pending.Add(new Arrival
            {
                Pawn = pawn,
                Cell = cell,
                Map = map
            });
        }

        /// <summary>
        /// Keeps a predator the colony map marks with the predator flag, and drops one that already has a threat notice or a faction.
        ///
        /// Оставляет хищника, которого карта поселения метит флагом хищника, и отбрасывает того, у кого уже есть уведомление об угрозе или есть фракция.
        /// </summary>
        static bool Qualifies(Pawn pawn, Map map)
        {
            if (pawn == null || pawn.Dead || pawn.Destroyed || map == null || !map.IsPlayerHome)
            {
                return false;
            }

            if (!WildManUtility.AnimalOrWildMan(pawn) || pawn.RaceProps == null || !pawn.RaceProps.predator || pawn.Faction != null)
            {
                return false;
            }

            Faction player = Faction.OfPlayer;
            if (player != null && pawn.HostileTo(player))
            {
                return false;
            }

            if (pawn.InMentalState)
            {
                MentalStateDef mental = pawn.MentalStateDef;
                if (mental != null && mental.category == MentalStateCategory.Aggro)
                {
                    return false;
                }
            }

            HediffSet health = pawn.health != null ? pawn.health.hediffSet : null;
            return health == null || !health.HasHediff(HediffDefOf.Scaria);
        }

        static void Flush()
        {
            try
            {
                if (!KebabTweaksSettings.AddWildPredatorsNearbyMessage)
                {
                    return;
                }

                Map map = null;
                IntVec3 firstCell = IntVec3.Invalid;
                int added = 0;
                for (int i = 0; i < Pending.Count; i++)
                {
                    Arrival arrival = Pending[i];
                    if (!Qualifies(arrival.Pawn, arrival.Map))
                    {
                        continue;
                    }

                    if (map == null)
                    {
                        map = arrival.Map;
                        firstCell = arrival.Cell;
                    }
                    else if (arrival.Map != map)
                    {
                        continue;
                    }

                    added++;
                }

                if (added > 0 && map != null && firstCell.IsValid)
                {
                    Publish(map, firstCell, added);
                }
            }
            catch (Exception ex)
            {
                if (!loggedFailure)
                {
                    loggedFailure = true;
                    Log.Error("[HSK kebab tweaks][kebab switches] Wild predator notice failed: " + ex);
                }
            }
            finally
            {
                Pending.Clear();
            }
        }

        /// <summary>
        /// Vanilla AcceptsMessage refreshes a matching line and does not append a count, and a same-frame duplicate is dropped. The count is written onto the one live message. The stored cell stays the first one.
        ///
        /// Ванильный AcceptsMessage обновляет совпавшую строку и не дописывает счётчик, а повтор в том же кадре отбрасывается. Счётчик пишется в одно живое сообщение. Сохранённая клетка остаётся первой.
        /// </summary>
        static void Publish(Map map, IntVec3 cell, int added)
        {
            string baseText = "KebabSwitches.WildPredatorsNearby".Translate();
            if (ToastIsUp(map))
            {
                toastCount += added;
                toast.text = CountText(baseText, toastCount);
                InvalidateSize(toast);
                toast.ResetTimer();
                toast.Flash();
                if (toast.def != null && toast.def.sound != null)
                {
                    toast.def.sound.PlayOneShotOnCamera();
                }

                return;
            }

            toastCount = added;
            toastMap = map;
            string text = CountText(baseText, toastCount);
            List<Message> live = LiveMessages();
            int before = live != null ? live.Count : 0;
            Messages.Message(text, new LookTargets(cell, map), MessageTypeDefOf.NeutralEvent);
            live = LiveMessages();
            toast = live != null && live.Count > before ? live[live.Count - 1] : null;
        }

        static bool ToastIsUp(Map map)
        {
            if (toast == null || toast.Expired || toastMap != map)
            {
                return false;
            }

            List<Message> live = LiveMessages();
            if (live == null)
            {
                return false;
            }
            for (int i = 0; i < live.Count; i++)
            {
                if (live[i] == toast)
                {
                    return true;
                }
            }

            return false;
        }

        static List<Message> LiveMessages()
        {
            if (liveMessagesField == null)
            {
                liveMessagesField = AccessTools.Field(typeof(Messages), "liveMessages");
            }

            return liveMessagesField != null ? liveMessagesField.GetValue(null) as List<Message> : null;
        }

        static void InvalidateSize(Message message)
        {
            if (message == null)
            {
                return;
            }

            if (cachedSizeField == null)
            {
                cachedSizeField = AccessTools.Field(typeof(Message), "cachedSize");
            }

            if (cachedSizeField != null)
            {
                cachedSizeField.SetValue(message, UncachedSize);
            }
        }

        static string CountText(string baseText, int count)
        {
            if (count <= 1)
            {
                return baseText;
            }

            return baseText + " x" + count.ToString();
        }
    }
}
