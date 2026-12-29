using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Il2CppFishNet;
using Il2CppScheduleOne.DevUtilities;
using Il2CppScheduleOne.Economy;
using Il2CppScheduleOne.Quests;
using S1API.Input;
using DeliveryLocation = S1API.Map.DeliveryLocation;

namespace ChooseDealLocationsContinued
{
    internal static class Deal
    {
        // The location picked for the deal being accepted. Null: the customer chooses.
        private static Customer? _customer;
        private static DeliveryLocation? _location;
        private static bool _picked;

        internal static DeliveryLocation? LocationFor(Customer customer) =>
            _customer != null && _customer == customer ? _location : null;

        internal static void Clear()
        {
            _customer = null;
            _location = null;
        }

        /// <summary>Remembers the choice and lets the game carry on to its own time selector.</summary>
        internal static void Continue(Customer customer, DeliveryLocation? location)
        {
            _customer = customer;
            _location = location;
            _picked = true;
            try { customer.AcceptContractClicked(); }
            finally { _picked = false; }
        }

        internal static void Apply(ContractInfo? contract, DeliveryLocation location)
        {
            if (contract == null)
                return;
            contract.DeliveryLocationGUID = location.GUID;
            contract.DeliveryLocation = location.ToS1();
        }

        [HarmonyPatch(typeof(Customer), nameof(Customer.AcceptContractClicked))]
        private static class AcceptClicked
        {
            private static bool Prefix(Customer __instance)
            {
                if (_picked)
                    return true;
                Clear();

                // shortcut: the list is mouse only, so controllers get the normal game; upgrade by adding the game's UISelectable to each row
                if (!Mod.Enabled.Value || __instance.OfferedContractInfo == null || GameManager.IS_TUTORIAL
                    || Controls.GetCurrentInputDeviceIsGamepad() || !Coop.CanChoose())
                    return true;

                try
                {
                    LocationPicker.Open(__instance);
                    return false;
                }
                catch (Exception ex)
                {
                    Mod.Log.Error($"Couldn't open the location list, the customer chooses instead: {ex}");
                    LocationPicker.Close();
                    return true;
                }
            }
        }

        [HarmonyPatch(typeof(Customer), nameof(Customer.PlayerAcceptedContract))]
        private static class Accepted
        {
            private static void Prefix(Customer __instance)
            {
                if (LocationFor(__instance) is { } location)
                    Apply(__instance.OfferedContractInfo, location);
            }

            private static void Postfix() => Clear();
        }

        // Joining player: send the choice along. SendContractAccepted itself is inlined by the game's
        // compiler, so a patch there would never run; the writer below it is still a real call.
        [HarmonyPatch]
        private static class SendToHost
        {
            private static MethodBase TargetMethod() => AccessTools.GetDeclaredMethods(typeof(Customer))
                .First(m => m.Name.StartsWith("RpcWriter___Server_SendContractAccepted", StringComparison.Ordinal));

            private static void Prefix(Customer __instance, ref EDealWindow __0)
            {
                if (!InstanceFinder.IsServer && LocationFor(__instance) is { } location)
                    __0 = (EDealWindow)DealCode.Pack((int)__0, location.GUID);
            }
        }

        // Host: unpack a joining player's choice before the game creates the deal.
        [HarmonyPatch(typeof(Customer), nameof(Customer.ContractAccepted))]
        private static class ReceivedByHost
        {
            private static void Prefix(Customer __instance, ref EDealWindow window)
            {
                if (!DealCode.TryUnpack((int)window, out int realWindow, out int hash))
                    return;
                window = (EDealWindow)realWindow;

                var location = DeliveryLocation.GetAll().FirstOrDefault(l => DealCode.Hash(l.GUID) == hash);
                if (location != null)
                    Apply(__instance.OfferedContractInfo, location);
                else
                    Mod.Log.Warning("A player chose a location this game doesn't have, so the customer chooses.");
            }
        }
    }
}
