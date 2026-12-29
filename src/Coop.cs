using System;
using Il2CppFishNet;
using Il2CppScheduleOne.DevUtilities;
using Il2CppScheduleOne.Networking;

namespace ChooseDealLocationsContinued
{
    /// <summary>Tells joining players, through the Steam lobby, that the host understands packed locations.</summary>
    internal static class Coop
    {
        private const string Key = "ChooseDealLocationsContinued";
        private const string Protocol = "1";

        private static bool _listening;

        // Lobby.LobbyID is always 0 in 0.4.9, so ask the Steam service behind it. Null when Steam isn't running.
        private static SteamLobbyService? Steam => PersistentSingleton<Lobby>.Instance._lobbyService?.TryCast<SteamLobbyService>();

        internal static void Announce()
        {
            try
            {
                if (!PersistentSingleton<Lobby>.InstanceExists)
                    return;

                var lobby = PersistentSingleton<Lobby>.Instance;
                if (!_listening)
                {
                    lobby.add_OnLobbyChange((Action)Announce);
                    _listening = true;
                }

                if (lobby.IsInLobby && lobby.IsHost)
                    Steam?.SetLobbyData(Key, Protocol);
            }
            catch (Exception ex)
            {
                Mod.Log.Warning($"Joining players won't be able to choose locations: {ex.Message}");
            }
        }

        /// <summary>True for solo players and hosts, and for joining players whose host has this mod.</summary>
        internal static bool CanChoose()
        {
            if (InstanceFinder.IsServer)
                return true;

            try
            {
                if (Steam?.GetLobbyData(Key) == Protocol)
                    return true;
                Mod.Log.Msg("The host doesn't have this mod, so the customer chooses the location.");
            }
            catch (Exception ex)
            {
                Mod.Log.Warning($"Couldn't check whether the host has this mod: {ex.Message}");
            }
            return false;
        }
    }
}
