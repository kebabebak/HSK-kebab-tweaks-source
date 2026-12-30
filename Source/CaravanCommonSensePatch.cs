using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: After a colony caravan is cancelled, cargo already on a pack animal stays in that animal's inventory. The gear tab drops one stack, and JobDriver_UnloadInventory carries one stack in the hands, so the animal is emptied one trip at a time.
    ///
    /// Fix: One patch with two settings. The drop setting adds one Drop items command on the selected colony pack animals. The unload setting lets a player colonist fill carry weight and bulk, move one stack into the hands, fill again, and visit another colony pack animal within 36 cells before walking to storage. Combat Extended capacity is read by name. If a call that half uses is missing, or Core SK already has that half, that half is not installed.
    ///
    /// Проблема: После отмены каравана поселения груз, уже лежащий на вьючном животном, остаётся в его инвентаре. Вкладка снаряжения сбрасывает один стак, а JobDriver_UnloadInventory несёт один стак в руках, поэтому животное опустошается по одной ходке.
    ///
    /// Исправление: Один патч с двумя пунктами. Пункт сброса добавляет одну команду «Сбросить вещи» на выбранных вьючных животных поселения. Пункт разгрузки даёт колонисту заполнить вес и объём, переложить один стак в руки, заполнить инвентарь снова и зайти к другому вьючному животному поселения в пределах 36 клеток до похода на склад. Вместимость Combat Extended читается по имени. Если вызов, который использует эта половина, отсутствует, или эта половина уже есть в Core SK, она не ставится.
    /// </summary>
    public static class CaravanCommonSenseFeatures
    {
        const int NearbyAnimalCells = 36;

        const string DropTypeName = "SK.Patch_Pawn_PackAnimalDropInventory";

        const string UnloadTypeName = "SK.Patch_UnloadInventory_HaulerInventory";

        const string CeInventoryTypeName = "CombatExtended.CompInventory";

        static StatDef bulkStat;

        static Type ceInventoryType;

        static MethodInfo ceUpdateInventory;

        static MethodInfo ceAvailableWeight;

        static MethodInfo ceAvailableBulk;

        static readonly object[] CeFalse = { false };

        static bool ceInvokeFailed;

        /// <summary>
        /// Blocks a half whose call is missing or already present in Core SK, and blocks the row when both halves fail.
        ///
        /// Блокирует половину, чей вызов отсутствует или уже есть в Core SK, и блокирует строку, когда не работают обе половины.
        /// </summary>
        public static void NoteIfMissing()
        {
            string drop = RequirementOrFault(DropRequirement);
            string unload = RequirementOrFault(UnloadRequirement);
            if (drop != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CaravanCommonSenseDrop,
                    "Caravan Common Sense drop",
                    drop);
            }

            if (unload != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CaravanCommonSenseUnload,
                    "Caravan Common Sense unload",
                    unload);
            }

            if (drop != null && unload != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.CaravanCommonSense,
                    "Caravan Common Sense",
                    "neither half can be installed");
            }
        }

        /// <summary>
        /// Installs only the halves whose calls were found. The settings are read when the hook runs.
        ///
        /// Ставит только те половины, чьи вызовы нашлись. Настройки читаются, когда хук срабатывает.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            bool drop = DropRequirement() == null;
            bool unload = UnloadRequirement() == null;
            if (drop)
            {
                harmony.Patch(
                    AccessTools.Method(typeof(Pawn), nameof(Pawn.GetGizmos)),
                    postfix: new HarmonyMethod(typeof(CaravanCommonSenseFeatures), nameof(GetGizmos_Postfix)));
            }

            if (unload)
            {
                harmony.Patch(
                    AccessTools.Method(typeof(JobDriver_UnloadInventory), "MakeNewToils"),
                    postfix: new HarmonyMethod(typeof(CaravanCommonSenseFeatures), nameof(MakeNewToils_Postfix)));
            }

            if (drop || unload)
            {
                Log.Message("[HSK kebab tweaks] Caravan Common Sense loaded.");
            }
        }

        public static void GetGizmos_Postfix(Pawn __instance, ref IEnumerable<Gizmo> __result)
        {
            if (!KebabTweaksSettings.IsCaravanCommonSenseDropEnabled())
            {
                return;
            }

            IEnumerable<Gizmo> original = __result;
            __result = AppendDrop(__instance, original);
        }

        public static void MakeNewToils_Postfix(JobDriver_UnloadInventory __instance, ref IEnumerable<Toil> __result)
        {
            if (!KebabTweaksSettings.IsCaravanCommonSenseUnloadEnabled() || !Applies(__instance))
            {
                return;
            }

            __result = HaulerToils(__instance);
        }

        static IEnumerable<Gizmo> AppendDrop(Pawn pawn, IEnumerable<Gizmo> original)
        {
            if (original != null)
            {
                foreach (Gizmo gizmo in original)
                {
                    yield return gizmo;
                }
            }

            if (!TrySelection(out Pawn anchor, out bool anyCargo) || anchor != pawn)
            {
                yield break;
            }

            Command_Action command = new Command_Action
            {
                defaultLabel = "KebabTweaks.CaravanDropItems".Translate(),
                defaultDesc = "KebabTweaks.CaravanDropItems.Desc".Translate(),
                icon = TexButton.Drop,
                action = DropSelected
            };
            if (!anyCargo)
            {
                command.Disable("KebabTweaks.CaravanDropItems.Disabled".Translate());
            }

            yield return command;
        }

        /// <summary>
        /// Reads one requirement and turns a throw into a skip reason. AccessTools.Method throws AmbiguousMatchException when a name has several overloads, and that throw leaves ApplyAllFeatures before the later features run.
        ///
        /// Читает одну проверку и превращает выброс в причину пропуска. AccessTools.Method бросает AmbiguousMatchException, когда у имени несколько перегрузок, и этот выброс обрывает ApplyAllFeatures до поздних фич.
        /// </summary>
        static string RequirementOrFault(Func<string> read)
        {
            try
            {
                return read();
            }
            catch (Exception ex)
            {
                return ex.GetType().Name;
            }
        }

        /// <summary>
        /// True when a method of this name exists. Several overloads still count as present.
        ///
        /// Истина, если метод с таким именем есть. Несколько перегрузок тоже считаются наличием.
        /// </summary>
        static bool HasMethod(Type type, string name)
        {
            return MethodByName(type, name, null) != null;
        }

        static MethodInfo MethodByName(Type type, string name, Type[] parameters)
        {
            if (type == null || name.NullOrEmpty())
            {
                return null;
            }

            BindingFlags flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            foreach (MethodInfo method in type.GetMethods(flags))
            {
                if (method.Name != name)
                {
                    continue;
                }

                if (parameters == null)
                {
                    return method;
                }

                ParameterInfo[] actual = method.GetParameters();
                if (actual.Length != parameters.Length)
                {
                    continue;
                }

                bool same = true;
                for (int i = 0; i < actual.Length; i++)
                {
                    if (actual[i].ParameterType != parameters[i])
                    {
                        same = false;
                        break;
                    }
                }

                if (same)
                {
                    return method;
                }
            }

            return null;
        }

        static string DropRequirement()
        {
            if (AccessTools.TypeByName(DropTypeName) != null)
            {
                return "Core SK already adds the pack animal drop command";
            }

            if (!HasMethod(typeof(Pawn), nameof(Pawn.GetGizmos)))
            {
                return "Pawn.GetGizmos was not found";
            }

            if (AccessTools.Field(typeof(TexButton), nameof(TexButton.Drop)) == null)
            {
                return "TexButton.Drop was not found";
            }

            if (AccessTools.Field(typeof(RaceProperties), nameof(RaceProperties.packAnimal)) == null
                || AccessTools.Property(typeof(RaceProperties), nameof(RaceProperties.Animal)) == null)
            {
                return "RaceProperties.packAnimal was not found";
            }

            if (AccessTools.Field(typeof(ThingDef), nameof(ThingDef.destroyOnDrop)) == null)
            {
                return "ThingDef.destroyOnDrop was not found";
            }

            if (!HasMethod(typeof(ThingOwner), "TryDrop"))
            {
                return "ThingOwner.TryDrop was not found";
            }

            if (AccessTools.Property(typeof(Pawn), nameof(Pawn.Drawer)) == null
                || !HasMethod(typeof(PawnRenderer), nameof(PawnRenderer.SetAllGraphicsDirty)))
            {
                return "PawnRenderer.SetAllGraphicsDirty was not found";
            }

            if (!HasMethod(typeof(Command), nameof(Command.Disable)))
            {
                return "Command.Disable was not found";
            }

            return null;
        }

        static string UnloadRequirement()
        {
            if (AccessTools.TypeByName(UnloadTypeName) != null)
            {
                return "Core SK already unloads pack animal cargo into colonist inventory";
            }

            if (!HasMethod(typeof(JobDriver_UnloadInventory), "MakeNewToils"))
            {
                return "JobDriver_UnloadInventory.MakeNewToils was not found";
            }

            if (!HasMethod(typeof(JobDriver), nameof(JobDriver.JumpToToil))
                || !HasMethod(typeof(JobDriver), nameof(JobDriver.EndJobWith)))
            {
                return "JobDriver.JumpToToil was not found";
            }

            Type reservation = AccessTools.TypeByName("Verse.AI.ReservationUtility");
            if (reservation == null
                || !HasMethod(reservation, "Reserve")
                || !HasMethod(reservation, "CanReserveAndReach"))
            {
                return "Pawn.Reserve was not found";
            }

            if (AccessTools.Property(typeof(Pawn_InventoryTracker), "UnloadEverything") == null
                || AccessTools.Property(typeof(Pawn_InventoryTracker), nameof(Pawn_InventoryTracker.FirstUnloadableThing)) == null
                || AccessTools.Field(typeof(Pawn_InventoryTracker), nameof(Pawn_InventoryTracker.innerContainer)) == null)
            {
                return "Pawn_InventoryTracker.UnloadEverything was not found";
            }

            if (!HasMethod(typeof(ThingOwner), "TryTransferToContainer")
                || !HasMethod(typeof(ThingOwner), "TryDrop"))
            {
                return "ThingOwner.TryTransferToContainer was not found";
            }

            if (!HasMethod(typeof(Toils_Goto), nameof(Toils_Goto.GotoThing))
                || !HasMethod(typeof(Toils_General), nameof(Toils_General.Wait))
                || !HasMethod(typeof(Toils_Reserve), nameof(Toils_Reserve.Reserve))
                || !HasMethod(typeof(Toils_Haul), nameof(Toils_Haul.CarryHauledThingToCell))
                || !HasMethod(typeof(Toils_Haul), nameof(Toils_Haul.PlaceHauledThingInCell))
                || !HasMethod(typeof(Toils_Jump), nameof(Toils_Jump.Jump)))
            {
                return "a haul toil this patch builds was not found";
            }

            if (!HasMethod(typeof(StoreUtility), nameof(StoreUtility.TryFindStoreCellNearColonyDesperate)))
            {
                return "StoreUtility.TryFindStoreCellNearColonyDesperate was not found";
            }

            if (!HasMethod(typeof(MassUtility), nameof(MassUtility.Capacity))
                || !HasMethod(typeof(MassUtility), nameof(MassUtility.GearAndInventoryMass)))
            {
                return "MassUtility.Capacity was not found";
            }

            if (!ResolveCeCapacity())
            {
                return "CombatExtended.CompInventory capacity calls were not found";
            }

            return null;
        }

        /// <summary>
        /// Reads Combat Extended capacity by name when that component is loaded. A missing component keeps the mass fallback. A loaded component with a different call shape fails this half.
        ///
        /// Читает вместимость Combat Extended по имени, если этот компонент загружен. Нет компонента - остаётся запасной путь по массе. Загруженный компонент с другой формой вызова роняет эту половину.
        /// </summary>
        static bool ResolveCeCapacity()
        {
            Type type = AccessTools.TypeByName(CeInventoryTypeName);
            if (type == null)
            {
                ceInventoryType = null;
                ceUpdateInventory = null;
                ceAvailableWeight = null;
                ceAvailableBulk = null;
                return true;
            }

            MethodInfo update = MethodByName(type, "UpdateInventory", Type.EmptyTypes);
            MethodInfo weight = MethodByName(type, "GetAvailableWeight", new[] { typeof(bool) });
            MethodInfo bulk = MethodByName(type, "GetAvailableBulk", new[] { typeof(bool) });
            if (update == null || weight == null || bulk == null
                || weight.ReturnType != typeof(float) || bulk.ReturnType != typeof(float))
            {
                ceInventoryType = null;
                ceUpdateInventory = null;
                ceAvailableWeight = null;
                ceAvailableBulk = null;
                return false;
            }

            ceInventoryType = type;
            ceUpdateInventory = update;
            ceAvailableWeight = weight;
            ceAvailableBulk = bulk;
            return true;
        }

        static bool Applies(JobDriver_UnloadInventory driver)
        {
            Pawn hauler = driver.pawn;
            Job job = driver.job;
            if (hauler == null || job == null)
            {
                return false;
            }

            Pawn carrier = job.GetTarget(TargetIndex.A).Pawn;
            return carrier != null && hauler != carrier
                && hauler.IsColonistPlayerControlled && hauler.Faction == Faction.OfPlayer
                && carrier.RaceProps.packAnimal && carrier.inventory != null
                && carrier.inventory.UnloadEverything;
        }

        static IEnumerable<Toil> HaulerToils(JobDriver_UnloadInventory driver)
        {
            HashSet<Pawn> visited = new HashSet<Pawn>();
            Toil gotoAnimal = Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch).FailOnDespawnedOrNull(TargetIndex.A);
            Toil done = ToilMaker.MakeToil("Done");
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            done.initAction = () => driver.EndJobWith(JobCondition.Succeeded);
            Toil choose = ToilMaker.MakeToil("Choose");
            Toil reserve = Toils_Reserve.Reserve(TargetIndex.C);
            Toil carry = Toils_Haul.CarryHauledThingToCell(TargetIndex.C);
            Toil place = Toils_Haul.PlaceHauledThingInCell(TargetIndex.C, carry, true);
            Toil gather = ToilMaker.MakeToil("Gather");
            gather.defaultCompleteMode = ToilCompleteMode.Instant;
            gather.initAction = () => Gather(driver, reserve, done, gotoAnimal, visited);
            choose.defaultCompleteMode = ToilCompleteMode.Instant;
            choose.initAction = () => ChooseNext(driver, done, gotoAnimal);
            yield return gotoAnimal;
            yield return Toils_General.Wait(10);
            yield return gather;
            yield return choose;
            yield return reserve;
            yield return carry;
            yield return place;
            yield return Toils_Jump.Jump(choose);
            yield return done;
        }

        static void Gather(JobDriver_UnloadInventory driver, Toil reserve, Toil done, Toil gotoAnimal, HashSet<Pawn> visited)
        {
            Job job = driver.job;
            Pawn hauler = driver.pawn;
            if (job.targetQueueA == null)
            {
                job.targetQueueA = new List<LocalTargetInfo>();
            }

            Pawn carrier = job.GetTarget(TargetIndex.A).Pawn;
            if (carrier?.inventory == null || !carrier.Spawned)
            {
                driver.JumpToToil(done);
                return;
            }

            visited.Add(carrier);
            TakeFitting(hauler, carrier, job);
            if (hauler.carryTracker?.CarriedThing == null && job.targetQueueA.Count > 0)
            {
                Thing first = job.targetQueueA[0].Thing;
                job.targetQueueA.RemoveAt(0);
                if (first != null && PrepareCarry(hauler, first, first.stackCount))
                {
                    TakeFitting(hauler, carrier, job);
                }
                else if (first != null)
                {
                    job.targetQueueA.Insert(0, first);
                }
            }

            RefreshPackGraphic(carrier);
            if (HasRoom(hauler))
            {
                Pawn nextCarrier = FindNextCarrier(hauler, visited);
                while (nextCarrier != null && !hauler.Reserve(nextCarrier, job, 1, -1, null, false))
                {
                    visited.Add(nextCarrier);
                    nextCarrier = FindNextCarrier(hauler, visited);
                }

                if (nextCarrier != null)
                {
                    visited.Add(nextCarrier);
                    job.SetTarget(TargetIndex.A, nextCarrier);
                    driver.JumpToToil(gotoAnimal);
                    return;
                }
            }

            if (hauler.carryTracker?.CarriedThing != null || job.targetQueueA.Count > 0)
            {
                return;
            }

            ThingCount one = carrier.inventory.FirstUnloadableThing;
            if (one.Thing == null)
            {
                driver.JumpToToil(done);
                return;
            }

            if (!one.Thing.def.EverStorable(false)
                || !hauler.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)
                || !StoreUtility.TryFindStoreCellNearColonyDesperate(one.Thing, hauler, out IntVec3 cell))
            {
                DropFromCarrier(carrier, one.Thing, one.Count);
                driver.JumpToToil(done);
                return;
            }

            int carriedCount = carrier.inventory.innerContainer.TryTransferToContainer(
                one.Thing, hauler.carryTracker.innerContainer, one.Count, out Thing carried, canMergeWithExistingStacks: false);
            RefreshPackGraphic(carrier);
            if (carriedCount <= 0 || carried == null)
            {
                driver.JumpToToil(done);
                return;
            }

            carried.SetForbidden(false, false);
            job.SetTarget(TargetIndex.B, carried);
            job.SetTarget(TargetIndex.C, cell);
            job.count = carried.stackCount;
            driver.JumpToToil(reserve);
        }

        static void ChooseNext(JobDriver_UnloadInventory driver, Toil done, Toil gotoAnimal)
        {
            Job job = driver.job;
            Pawn hauler = driver.pawn;
            if (hauler.carryTracker?.CarriedThing != null)
            {
                return;
            }

            List<LocalTargetInfo> queue = job.targetQueueA;
            while (queue != null && queue.Count > 0)
            {
                Thing thing = queue[0].Thing;
                queue.RemoveAt(0);
                if (thing == null || thing.Destroyed || !hauler.inventory.innerContainer.Contains(thing))
                {
                    continue;
                }

                if (!PrepareCarry(hauler, thing, thing.stackCount))
                {
                    DropNearHauler(hauler, thing);
                    continue;
                }

                Pawn carrier = job.GetTarget(TargetIndex.A).Pawn;
                if (HasRoom(hauler) && carrier != null && carrier.Spawned && carrier.inventory != null
                    && carrier.inventory.UnloadEverything)
                {
                    driver.JumpToToil(gotoAnimal);
                }

                return;
            }

            driver.JumpToToil(done);
        }

        static void TakeFitting(Pawn hauler, Pawn carrier, Job job)
        {
            ThingOwner<Thing> dest = hauler.inventory.innerContainer;
            HashSet<Thing> skipped = new HashSet<Thing>();
            int guard = 0;
            while (carrier.inventory.UnloadEverything && guard++ < 200)
            {
                ThingCount next = NextUnloadable(carrier, skipped);
                if (next.Thing == null)
                {
                    break;
                }

                int fit = FitCount(hauler, next.Thing, next.Count);
                if (fit <= 0)
                {
                    skipped.Add(next.Thing);
                    continue;
                }

                int moved = carrier.inventory.innerContainer.TryTransferToContainer(
                    next.Thing, dest, fit, out Thing result, canMergeWithExistingStacks: false);
                if (moved <= 0 || result == null)
                {
                    skipped.Add(next.Thing);
                    continue;
                }

                result.SetForbidden(false, false);
                job.targetQueueA.Add(result);
            }
        }

        static ThingCount NextUnloadable(Pawn carrier, HashSet<Thing> skip)
        {
            ThingCount first = carrier.inventory.FirstUnloadableThing;
            if (first.Thing != null && !skip.Contains(first.Thing))
            {
                return first;
            }

            foreach (Thing thing in carrier.inventory.innerContainer)
            {
                if (thing == null || skip.Contains(thing))
                {
                    continue;
                }

                if (first.Thing == null || thing == first.Thing)
                {
                    continue;
                }

                return new ThingCount(thing, thing.stackCount);
            }

            return default(ThingCount);
        }

        static bool PrepareCarry(Pawn hauler, Thing thing, int count)
        {
            if (thing == null || count <= 0 || !hauler.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)
                || !thing.def.EverStorable(false)
                || !StoreUtility.TryFindStoreCellNearColonyDesperate(thing, hauler, out IntVec3 cell))
            {
                return false;
            }

            if (hauler.carryTracker.CarriedThing == thing)
            {
                hauler.jobs.curJob.SetTarget(TargetIndex.B, thing);
                hauler.jobs.curJob.SetTarget(TargetIndex.C, cell);
                hauler.jobs.curJob.count = thing.stackCount;
                thing.SetForbidden(false, false);
                return true;
            }

            if (hauler.carryTracker.CarriedThing != null || !hauler.inventory.innerContainer.Contains(thing))
            {
                return false;
            }

            int moved = hauler.inventory.innerContainer.TryTransferToContainer(
                thing, hauler.carryTracker.innerContainer, count, out Thing carried, canMergeWithExistingStacks: false);
            if (moved <= 0 || carried == null)
            {
                return false;
            }

            carried.SetForbidden(false, false);
            hauler.jobs.curJob.SetTarget(TargetIndex.B, carried);
            hauler.jobs.curJob.SetTarget(TargetIndex.C, cell);
            hauler.jobs.curJob.count = carried.stackCount;
            return true;
        }

        /// <summary>
        /// Counts how many of this stack fit. A thing stat that is already the whole stack is divided back to one item, otherwise the free room floors to zero.
        ///
        /// Считает, сколько предметов этого стака влезает. Стат предмета, который уже считается на весь стак, возвращается к одному предмету, иначе свободное место округляется до нуля.
        /// </summary>
        static int FitCount(Pawn pawn, Thing thing, int want)
        {
            if (want <= 0 || thing == null)
            {
                return 0;
            }

            want = Math.Min(want, thing.stackCount);
            if (ceInventoryType != null && ceInvokeFailed)
            {
                return 0;
            }

            if (TryCeRoom(pawn, out float roomMass, out float roomBulk))
            {
                return CountByRoom(want, PerItemStat(thing, StatDefOf.Mass), PerItemStat(thing, BulkDef()), roomMass, roomBulk);
            }

            return CountByRoom(want, PerItemStat(thing, StatDefOf.Mass), 0f,
                MassUtility.Capacity(pawn) - MassUtility.GearAndInventoryMass(pawn), float.MaxValue);
        }

        static float PerItemStat(Thing thing, StatDef stat)
        {
            if (stat == null || thing?.def == null)
            {
                return 0f;
            }

            float one = thing.def.GetStatValueAbstract(stat, thing.Stuff);
            float onThing = thing.GetStatValue(stat);
            if (float.IsNaN(onThing) || onThing < 0f)
            {
                onThing = 0f;
            }

            if (float.IsNaN(one) || one < 0f)
            {
                one = 0f;
            }

            if (thing.stackCount > 1 && one > 0.0001f && onThing > one * thing.stackCount * 0.5f)
            {
                return one;
            }

            if (onThing > 0.0001f)
            {
                return onThing;
            }

            return one;
        }

        static int CountByRoom(int want, float mass, float bulk, float roomMass, float roomBulk)
        {
            if (want <= 0 || float.IsNaN(roomMass) || float.IsNaN(roomBulk))
            {
                return 0;
            }

            int byMass = mass <= 0.0001f ? want : Mathf.FloorToInt(roomMass / mass);
            int byBulk = bulk <= 0.0001f ? want : Mathf.FloorToInt(roomBulk / bulk);
            int count = Math.Min(want, Math.Min(byMass, byBulk));
            return count > 0 ? count : 0;
        }

        static bool HasRoom(Pawn pawn)
        {
            if (ceInventoryType != null && ceInvokeFailed)
            {
                return false;
            }

            if (TryCeRoom(pawn, out float weight, out float bulk))
            {
                return weight > 0.05f && bulk > 0.05f;
            }

            return MassUtility.Capacity(pawn) - MassUtility.GearAndInventoryMass(pawn) > 0.05f;
        }

        static bool TryCeRoom(Pawn pawn, out float weight, out float bulk)
        {
            weight = 0f;
            bulk = 0f;
            object inventory = CeInventory(pawn);
            if (inventory == null)
            {
                return false;
            }

            if (ceInvokeFailed)
            {
                return false;
            }

            try
            {
                ceUpdateInventory.Invoke(inventory, null);
                weight = (float)ceAvailableWeight.Invoke(inventory, CeFalse);
                bulk = (float)ceAvailableBulk.Invoke(inventory, CeFalse);
                if (float.IsNaN(weight) || float.IsNaN(bulk))
                {
                    weight = 0f;
                    bulk = 0f;
                    return false;
                }

                return true;
            }
            catch (Exception)
            {
                ceInvokeFailed = true;
                FeatureAvailability.WarnOnce(
                    "CaravanCommonSenseCe",
                    "[HSK kebab tweaks] Caravan Common Sense stopped reading Combat Extended capacity after a failed call.");
                return false;
            }
        }

        static object CeInventory(Pawn pawn)
        {
            if (ceInventoryType == null || pawn == null)
            {
                return null;
            }

            List<ThingComp> comps = pawn.AllComps;
            for (int i = 0; i < comps.Count; i++)
            {
                ThingComp comp = comps[i];
                if (comp != null && ceInventoryType.IsInstanceOfType(comp))
                {
                    return comp;
                }
            }

            return null;
        }

        static StatDef BulkDef()
        {
            if (bulkStat == null)
            {
                bulkStat = DefDatabase<StatDef>.GetNamedSilentFail("Bulk");
            }

            return bulkStat;
        }

        static Pawn FindNextCarrier(Pawn hauler, HashSet<Pawn> visited)
        {
            Map map = hauler.Map;
            if (map == null)
            {
                return null;
            }

            float limit = NearbyAnimalCells * NearbyAnimalCells;
            Pawn best = null;
            float bestDist = limit;
            List<Pawn> pawns = map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer);
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn candidate = pawns[i];
                if (candidate == hauler || visited.Contains(candidate))
                {
                    continue;
                }

                if (!candidate.RaceProps.packAnimal || candidate.inventory == null || !candidate.inventory.UnloadEverything)
                {
                    continue;
                }

                if (!hauler.CanReserveAndReach(candidate, PathEndMode.Touch, Danger.Deadly))
                {
                    continue;
                }

                float dist = (candidate.Position - hauler.Position).LengthHorizontalSquared;
                if (dist > bestDist)
                {
                    continue;
                }

                best = candidate;
                bestDist = dist;
            }

            return best;
        }

        static void DropFromCarrier(Pawn carrier, Thing thing, int count)
        {
            if (thing == null || !carrier.inventory.innerContainer.Contains(thing))
            {
                return;
            }

            carrier.inventory.innerContainer.TryDrop(
                thing, carrier.Position, carrier.Map, ThingPlaceMode.Near, count, out Thing dropped);
            if (dropped != null)
            {
                dropped.SetForbidden(false, false);
            }

            RefreshPackGraphic(carrier);
        }

        static void DropNearHauler(Pawn hauler, Thing thing)
        {
            if (thing == null || !hauler.inventory.innerContainer.Contains(thing))
            {
                return;
            }

            hauler.inventory.innerContainer.TryDrop(thing, hauler.Position, hauler.Map, ThingPlaceMode.Near, out Thing dropped);
            if (dropped != null)
            {
                dropped.SetForbidden(false, false);
            }
        }

        static void RefreshPackGraphic(Pawn carrier)
        {
            if (carrier.RaceProps.packAnimal && carrier.inventory.innerContainer.Count == 0)
            {
                carrier.Drawer?.renderer?.SetAllGraphicsDirty();
            }
        }

        static bool TrySelection(out Pawn anchor, out bool anyCargo)
        {
            anchor = null;
            anyCargo = false;
            List<object> selected = Find.Selector.SelectedObjects;
            for (int i = 0; i < selected.Count; i++)
            {
                if (!(selected[i] is Pawn pawn) || !IsColonyPackAnimal(pawn) || pawn.MapHeld == null)
                {
                    continue;
                }

                if (anchor == null)
                {
                    anchor = pawn;
                }

                if (HasDroppableCargo(pawn))
                {
                    anyCargo = true;
                }
            }

            return anchor != null;
        }

        static bool IsColonyPackAnimal(Pawn pawn)
        {
            return pawn.RaceProps.Animal && pawn.RaceProps.packAnimal && pawn.Faction == Faction.OfPlayer;
        }

        static bool HasDroppableCargo(Pawn pawn)
        {
            ThingOwner<Thing> container = pawn.inventory?.innerContainer;
            if (container == null)
            {
                return false;
            }

            for (int i = 0; i < container.Count; i++)
            {
                if (!container[i].def.destroyOnDrop)
                {
                    return true;
                }
            }

            return false;
        }

        static void DropSelected()
        {
            List<object> selected = Find.Selector.SelectedObjects;
            List<Pawn> targets = new List<Pawn>();
            for (int i = 0; i < selected.Count; i++)
            {
                if (selected[i] is Pawn pawn && IsColonyPackAnimal(pawn) && pawn.MapHeld != null && HasDroppableCargo(pawn))
                {
                    targets.Add(pawn);
                }
            }

            for (int i = 0; i < targets.Count; i++)
            {
                DropCargo(targets[i]);
            }
        }

        static void DropCargo(Pawn pawn)
        {
            ThingOwner<Thing> container = pawn.inventory.innerContainer;
            Map map = pawn.MapHeld;
            IntVec3 pos = pawn.PositionHeld;
            List<Thing> things = new List<Thing>(container);
            for (int i = 0; i < things.Count; i++)
            {
                Thing thing = things[i];
                if (thing.def.destroyOnDrop || !container.Contains(thing))
                {
                    continue;
                }

                container.TryDrop(thing, pos, map, ThingPlaceMode.Near, out _);
            }

            if (container.Count == 0)
            {
                pawn.Drawer?.renderer?.SetAllGraphicsDirty();
            }
        }
    }
}
