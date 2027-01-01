namespace CleanGeek.Core.Services;

/// <summary>Decides whether to offer "See what's new": once, the first time an updated copy is opened.</summary>
public static class VersionNotice
{
    /// <param name="usedBefore">There was a settings file. Versions before 1.1.0 did not record theirs.</param>
    public static bool JustUpdated(bool usedBefore, string? lastVersion, string current) =>
        usedBefore && lastVersion != current;
}
