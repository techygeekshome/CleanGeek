using System.Text.Json;
using CleanGeek.Core.Models;
using CleanGeek.Core.Services;

namespace CleanGeek.Services;

public sealed class SettingsService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public AppSettings Current { get; private set; } = new();

    /// <summary>There was a settings file, and it was read.</summary>
    public bool UsedBefore { get; private set; }

    /// <summary>A file that is there but could not be read must not be replaced with defaults at start-up.</summary>
    private bool _safeToSaveAtStart;

    public void Load()
    {
        try
        {
            var path = AppPaths.SettingsFile;
            if (!File.Exists(path)) { _safeToSaveAtStart = true; return; }
            Current = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path)) ?? new AppSettings();
            UsedBefore = _safeToSaveAtStart = true;
        }
        catch (JsonException ex)
        {
            // A corrupt settings file falls back to defaults rather than failing to start.
            Log.Write($"settings.json could not be read, using defaults: {ex.Message}");
            Current = new AppSettings();
        }
        catch (IOException) { Current = new AppSettings(); }
        catch (UnauthorizedAccessException) { Current = new AppSettings(); }
    }

    /// <summary>Notes the running version. True the first time an updated copy is opened.</summary>
    public bool NoteVersion(string version)
    {
        var updated = VersionNotice.JustUpdated(UsedBefore, Current.LastVersion, version);
        if (_safeToSaveAtStart && Current.LastVersion != version)
        {
            Current.LastVersion = version;
            Save();
        }
        return updated;
    }

    public void Save()
    {
        try
        {
            // Write to a temp file and move over the original. A truncated settings.json would
            // load as defaults, silently re-ticking targets the user turned off.
            var path = AppPaths.SettingsFile;
            var temp = path + ".tmp";

            File.WriteAllText(temp, JsonSerializer.Serialize(Current, Options));
            File.Move(temp, path, overwrite: true);
        }
        catch (IOException ex)
        {
            Log.Write($"settings.json could not be written: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex)
        {
            Log.Write($"settings.json could not be written: {ex.Message}");
        }
    }
}
