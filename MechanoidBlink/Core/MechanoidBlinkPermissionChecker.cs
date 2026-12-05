using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Core permission checker for mechanoid AutoBlink capability.
/// Follows SOLID principles: open to extension, highly testable via injected dependencies.
/// </summary>
public class MechanoidBlinkPermissionChecker : IMechanoidBlinkPermissionChecker
{
    private readonly ISettingsProvider settingsProvider;
    private readonly IFactionHostilityChecker hostilityChecker;

    public MechanoidBlinkPermissionChecker(
        ISettingsProvider settingsProvider,
        IFactionHostilityChecker? hostilityChecker = null)
    {
        this.settingsProvider = settingsProvider ?? throw new System.ArgumentNullException(nameof(settingsProvider));
        this.hostilityChecker = hostilityChecker ?? RimWorldFactionHostilityChecker.Instance;
    }

    /// <summary>
    /// Determines whether the specified pawn is permitted to blink based on settings and faction state.
    /// Mechanoid corpses or dead mechanoids are strictly disallowed from blinking.
    /// </summary>
    public bool IsBlinkAllowed(Pawn pawn)
    {
        if (pawn == null)
        {
            return false;
        }

        bool hasDef = pawn.def != null;
        bool isDestroyedOrDead = pawn.Destroyed || (pawn.health != null && pawn.Dead);
        bool hasRaceProps = hasDef && pawn.RaceProps != null;
        bool isMechanoid = hasRaceProps && pawn.RaceProps!.IsMechanoid;
        bool isValidMechanoidDef = hasDef && isMechanoid && MechanoidRegistry.IsMechanoidDef(pawn.def);

        return MechanoidBlinkPermissionPolicy.Evaluate(
            hasDef: hasDef,
            isDestroyedOrDead: isDestroyedOrDead,
            hasRaceProps: hasRaceProps,
            isMechanoid: isMechanoid,
            isValidMechanoidDef: isValidMechanoidDef,
            defName: pawn.def?.defName,
            settings: settingsProvider,
            state: (hostilityChecker, pawn),
            isHostileToPlayer: static s => s.hostilityChecker.IsHostileToPlayer(s.pawn));
    }
}

