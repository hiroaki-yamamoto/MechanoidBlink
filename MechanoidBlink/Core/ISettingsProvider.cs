namespace MechanoidBlink.Core;

/// <summary>
/// Read-only abstraction over mod settings used by permission evaluation so
/// core policy logic remains decoupled from RimWorld's <c>ModSettings</c>.
/// </summary>
public interface ISettingsProvider
{
    /// <summary>
    /// Gets a value indicating whether friendly mechanoids are permitted to use AutoBlink.
    /// </summary>
    bool EnableFriendly { get; }

    /// <summary>
    /// Gets a value indicating whether hostile mechanoids are permitted to use AutoBlink.
    /// </summary>
    bool EnableHostile { get; }

    /// <summary>
    /// Determines whether the specified mechanoid <paramref name="defName"/> is enabled in settings.
    /// </summary>
    /// <param name="defName">The mechanoid <c>ThingDef.defName</c> to query.</param>
    /// <returns><see langword="true"/> if the mechanoid type is allowed; otherwise <see langword="false"/>.</returns>
    bool IsMechTypeAllowed(string defName);
}
