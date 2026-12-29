// Choose Deal Locations - Continued
// A rewrite of "Choose Deal Location On Accept" by meiscool125 and JumbleBumble:
// https://github.com/Meiscool125/ScheduleOneChooseDealLocationOnAccept

using ChooseDealLocationsContinued;
using MelonLoader;

[assembly: MelonInfo(typeof(Mod), Mod.Name, "3.0.0", "J1gno (original by meiscool125 & JumbleBumble)")]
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
            Enabled = category.CreateEntry("Enabled", true, "Choose deal locations",
                "Ask where to meet when you accept a deal. Off: the customer decides, as in the normal game.");
            HideLockedRegions = category.CreateEntry("HideLockedRegions", false, "Hide locked regions",
                "Only list locations in regions you have unlocked.");
        }

        public override void OnSceneWasInitialized(int buildIndex, string sceneName) => Coop.Announce();

        public override void OnUpdate() => LocationPicker.CloseIfStale();
    }
}
