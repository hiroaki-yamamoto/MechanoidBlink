namespace MechanoidBlink.Core;

/// <summary>
/// Immutable value snapshot of pawn attributes required to evaluate mechanoid blink permissions
/// without referencing RimWorld runtime types.
/// </summary>
/// <param name="HasDef">Whether the pawn has a non-null definition.</param>
/// <param name="IsDestroyedOrDead">Whether the pawn is destroyed or dead.</param>
/// <param name="HasRaceProps">Whether the pawn exposes non-null race properties.</param>
/// <param name="IsMechanoid">Whether the pawn's race is classified as a mechanoid.</param>
/// <param name="IsValidMechanoidDef">Whether the pawn's definition represents a living mechanoid pawn.</param>
/// <param name="DefName">The pawn definition's <c>defName</c>, if present.</param>
public readonly record struct MechanoidPermissionContext(
    bool HasDef,
    bool IsDestroyedOrDead,
    bool HasRaceProps,
    bool IsMechanoid,
    bool IsValidMechanoidDef,
    string? DefName);
