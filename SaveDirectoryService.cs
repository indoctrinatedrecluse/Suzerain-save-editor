using Microsoft.Maui.Storage;

namespace SuzerainSaveEditor;

public sealed class SaveDirectoryService
{
    private const string PreferenceKey = "SuzerainSaveDirectory";
    private static readonly string[] SavePrefixes = { "Active_", "FinalSave_", "ManualSave_", "Autosave_", "TurnSave_" };

    public string DefaultDirectory
    {
        get
        {
            var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (OperatingSystem.IsWindows())
                return Path.GetFullPath(Path.Combine(profile, "AppData", "LocalLow", "Torpor Games", "Suzerain"));

            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Torpor Games", "Suzerain");
        }
    }

    public string? ConfiguredDirectory => Preferences.Default.Get(PreferenceKey, string.Empty) is { Length: > 0 } path ? path : null;

    public string? EffectiveDirectory
    {
        get
        {
            var configured = ConfiguredDirectory;
            if (!string.IsNullOrWhiteSpace(configured) && Directory.Exists(configured)) return configured;
            return Directory.Exists(DefaultDirectory) ? DefaultDirectory : null;
        }
    }

    public void SetDirectory(string directory) => Preferences.Default.Set(PreferenceKey, Path.GetFullPath(directory));

    public void UseDefaultDirectory() => Preferences.Default.Remove(PreferenceKey);

    public IReadOnlyList<string> FindSaves()
    {
        var directory = EffectiveDirectory;
        if (directory == null) return Array.Empty<string>();

        try
        {
            return Directory.EnumerateFiles(directory, "*.json", SearchOption.TopDirectoryOnly)
                .Where(path => SavePrefixes.Any(prefix => Path.GetFileName(path).StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(File.GetLastWriteTime)
                .ToArray();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return Array.Empty<string>();
        }
    }
}
