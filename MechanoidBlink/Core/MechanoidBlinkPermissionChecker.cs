using System;
using Verse;

namespace MechanoidBlink.Core;

/// <summary>
/// Core permission checker for mechanoid AutoBlink capability.
/// Evaluates pawn attributes via <see cref="MechanoidBlinkPermissionPolicy"/> using injected dependencies.
/// </summary>
public class MechanoidBlinkPermissionChecker : IMechanoidBlinkPermissionChecker
{
    private readonly ISettingsProvider settingsProvider;
    private readonly IFactionHostilityChecker hostilityChecker;
    private readonly Func<IMechanoidRegistry> registryProvider;

    /// <summary>
    /// Initializes a new instance of <see cref="MechanoidBlinkPermissionChecker"/>.
    /// </summary>
    /// <param name="settingsProvider">Provider for active mod settings.</param>
    /// <param name="hostilityChecker">
    /// Optional hostility checker. Defaults to <see cref="RimWorldFactionHostilityChecker.Instance"/>.
    /// </param>
    /// <param name="mechanoidRegistry">
    /// Optional mechanoid registry. When <see langword="null"/>, queries <see cref="MechanoidRegistry.Instance"/> dynamically.
    /// </param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="settingsProvider"/> is <see langword="null"/>.</exception>
    public MechanoidBlinkPermissionChecker(
        ISettingsProvider settingsProvider,
        IFactionHostilityChecker? hostilityChecker = null,
        IMechanoidRegistry? mechanoidRegistry = null)
    {
        ArgumentNullException.ThrowIfNull(settingsProvider);

        this.settingsProvider = settingsProvider;
        this.hostilityChecker = hostilityChecker ?? RimWorldFactionHostilityChecker.Instance;
        this.registryProvider = mechanoidRegistry != null
            ? () => mechanoidRegistry
            : static () => MechanoidRegistry.Instance;
    }

    /// <summary>
    /// Determines whether the specified <paramref name="pawn"/> is permitted to blink based on settings and faction state.
    /// Mechanoid corpses and dead or destroyed mechanoids are strictly disallowed from blinking.
    /// </summary>
    /// <param name="pawn">The pawn to evaluate.</param>
    /// <returns><see langword="true"/> if permitted to blink; otherwise <see langword="false"/>.</returns>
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
        bool isValidMechanoidDef = hasDef && isMechanoid && registryProvider().IsMechanoidDef(pawn.def);

        MechanoidPermissionContext context = new(
            HasDef: hasDef,
            IsDestroyedOrDead: isDestroyedOrDead,
            HasRaceProps: hasRaceProps,
            IsMechanoid: isMechanoid,
            IsValidMechanoidDef: isValidMechanoidDef,
            DefName: pawn.def?.defName);

        return MechanoidBlinkPermissionPolicy.Evaluate(
            in context,
            settings: settingsProvider,
            state: (hostilityChecker, pawn),
            isHostileToPlayer: static s => s.hostilityChecker.IsHostileToPlayer(s.pawn));
    }
}
