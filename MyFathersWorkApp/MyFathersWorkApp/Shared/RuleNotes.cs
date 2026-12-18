namespace MyFathersWorkApp;

// Rules clarifications from play tests (UI tags Rule_<Id>_Title = the question, Rule_<Id> = the answer; sources in
// docs/COMMUNITY_SOURCES.md). The general ones are Help > Rules FAQ (no scenario spoilers); a round page shows an ⓘ on
// the sections whose rule they explain (Pages/Gameplay.razor), which opens them over the page.
public static class RuleNotes
{
    public static readonly string[] Faq = ["Resources", "OccupiedLocation", "StoredExperiments", "ExperimentDraws", "PlotCost", "EstatePieces", "OncePerAction", "MobFirstSpace"];

    // Keyed by the hub section's title tag (GameplayHubSection.TitleTag)
    private static readonly Dictionary<string, string[]> _BySection = new()
    {
        // The Cost of Disease
        ["Prosperity_AngryMob_Title"]         = ["MobFirstSpace"],

        // A Time of War
        ["TakingSides_MilitaryDemands_Title"] = ["OccupiedLocation"],
        ["Martial_MilitaryDemands_Title"]     = ["OccupiedLocation"],
        ["TimeTravel_MilitaryDemands_Title"]  = ["OccupiedLocation"],
        ["Warning_Stressful_Title"]           = ["EstatePieces"],
        ["Gen3_Technician_Title"]             = ["OncePerAction"],
        ["Gen3_Utopian_Title"]                = ["ExperimentDraws"],
        ["Warning_UtopianWorld_Title"]        = ["ExperimentDraws"],
        ["Paradox_AngryMobReturn_Title"]      = ["MobFirstSpace"]
    };

    public static string[] ForSection(string titleTag) => _BySection.TryGetValue(titleTag, out string[]? ids) ? ids : [];
}
