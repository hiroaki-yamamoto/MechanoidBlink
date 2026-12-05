namespace MechanoidBlink.Core;

/// <summary>
/// Pure C# classifier determining whether raw definition flags represent a valid living mechanoid pawn.
/// Executes in O(1) time and O(1) space without requiring RimWorld runtime assemblies.
/// </summary>
public static class MechanoidDefClassifier
{
    /// <summary>
    /// Evaluates whether the provided definition properties correspond to a living mechanoid pawn.
    /// Explicitly excludes non-mechanoids, non-pawn categories, and corpses.
    /// </summary>
    /// <param name="hasRace">Whether the definition specifies race properties.</param>
    /// <param name="isMechanoid">Whether the race is a mechanoid.</param>
    /// <param name="isPawnCategory">Whether the definition category is <c>ThingCategory.Pawn</c>.</param>
    /// <param name="isCorpse">Whether the definition represents a corpse.</param>
    /// <returns><see langword="true"/> if the definition is a valid living mechanoid pawn; otherwise <see langword="false"/>.</returns>
    public static bool IsLivingMechanoidDef(bool hasRace, bool isMechanoid, bool isPawnCategory, bool isCorpse)
    {
        return hasRace && isMechanoid && isPawnCategory && !isCorpse;
    }
}
