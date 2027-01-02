// Choose Deal Locations - Continued
// A rewrite of "Choose Deal Location On Accept" by meiscool125 and JumbleBumble:
// https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept

using System;
using ChooseDealLocationsContinued;
using MelonLoader;
using UnityEngine.Localization.Settings;

[assembly: MelonInfo(typeof(Mod), Mod.Name, "3.0.2", "J1gno (original by meiscool125 & JumbleBumble)")]
[assembly: MelonGame("TVGS", "Schedule I")]
[assembly: MelonAdditionalDependencies("S1API")]

namespace ChooseDealLocationsContinued
{
    public sealed class Mod : MelonMod
    {
        internal const string Name = "Choose Deal Locations - Continued";

        internal static MelonLogger.Instance Log = null!;
        internal static MelonPreferences_Entry<bool> Enabled = null!;
        internal static MelonPreferences_Entry<bool> HideLockedRegions = null!;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;

            // Mod Manager & Phone App only lists categories whose id starts with the mod name, spaces removed.
            var category = MelonPreferences.CreateCategory("ChooseDealLocations-Continued", Name);
            var text = Strings.For(null);
            Enabled = category.CreateEntry("Enabled", true, text.Enabled, text.EnabledHint);
            HideLockedRegions = category.CreateEntry("HideLockedRegions", false, text.HideLocked, text.HideLockedHint);
        }

        /// <summary>Code of the language the game is set to, such as "de". Null if it can't be read.</summary>
        internal static string? Language
        {
            get
            {
                try { return LocalizationSettings.SelectedLocale?.Identifier.Code; }
                catch (Exception ex)
                {
                    Log.Warning($"Couldn't read the game's language, using English: {ex.Message}");
                    return null;
                }
            }
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName)
        {
            Coop.Announce();

            // Mod managers show these names; the game's language isn't known yet when the mod starts.
            var text = Strings.For(Language);
            Enabled.DisplayName = text.Enabled;
            Enabled.Description = text.EnabledHint;
            HideLockedRegions.DisplayName = text.HideLocked;
            HideLockedRegions.Description = text.HideLockedHint;
        }

        public override void OnUpdate() => LocationPicker.CloseIfStale();
    }
}
