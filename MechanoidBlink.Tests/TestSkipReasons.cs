namespace MechanoidBlink.Tests;

/// <summary>
/// Standardized, human-readable skip messages reported when optional runtime prerequisites
/// (RimWorld runtime assemblies and/or the proprietary AutoBlink mod) are not installed.
/// </summary>
internal static class TestSkipReasons
{
    public const string RimWorldRuntimeMissing =
        "SKIPPED: RimWorld runtime assemblies (Assembly-CSharp.dll) are not installed. " +
        "Install RimWorld or specify -p:RimWorldDir=<path> (or RIMWORLD_DIR) to execute RimWorld runtime tests.";

    public static string AutoBlinkIntegrationMissing
    {
        get
        {
#if !HAS_RIMWORLD_RUNTIME && !HAS_AUTOBLINK
            return "SKIPPED: Neither RimWorld runtime assemblies (Assembly-CSharp.dll) nor AutoBlink mod (AutoBlink.dll) are installed. " +
                   "Install both or specify -p:RimWorldDir=<path> and -p:AutoBlinkDllPath=<path> to execute AutoBlink integration tests.";
#elif !HAS_RIMWORLD_RUNTIME
            return "SKIPPED: RimWorld runtime assemblies (Assembly-CSharp.dll) are not installed (AutoBlink.dll was detected, but RimWorld runtime is also required). " +
                   "Install RimWorld or specify -p:RimWorldDir=<path> to execute AutoBlink integration tests.";
#elif !HAS_AUTOBLINK
            return "SKIPPED: AutoBlink mod (AutoBlink.dll) is not installed. " +
                   "Install AutoBlink or specify -p:AutoBlinkDllPath=<path> (or AUTOBLINK_DLL) to execute AutoBlink integration tests.";
#else
            return string.Empty;
#endif
        }
    }
}
