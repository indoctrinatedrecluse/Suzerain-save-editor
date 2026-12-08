using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SuzerainSaveEditor;

public sealed class SaveFileEntry
{
    public SaveFileEntry(string fullPath)
    {
        FullPath = fullPath;
        FileName = Path.GetFileName(fullPath);
        LastModifiedAt = File.GetLastWriteTime(fullPath);
        LastModified = LastModifiedAt.ToString("g");
    }

    public string FullPath { get; }
    public string FileName { get; }
    public DateTime LastModifiedAt { get; }
    public string LastModified { get; }
}

public partial class SaveBrowserViewModel : ObservableObject
{
    private readonly SaveGameState _saveGameState;
    private readonly SaveDirectoryService _saveDirectoryService;

    public SaveBrowserViewModel(SaveGameState saveGameState, SaveDirectoryService saveDirectoryService)
    {
        _saveGameState = saveGameState;
        _saveDirectoryService = saveDirectoryService;
        RefreshSaves();
    }

    public ObservableCollection<SaveFileEntry> Saves { get; } = new();

    [ObservableProperty]
    private string _directoryText = string.Empty;

    [ObservableProperty]
    private string _statusText = string.Empty;

    [ObservableProperty]
    private string _selectedSortOption = "Date modified (newest first)";

    public IReadOnlyList<string> SortOptions { get; } = new[]
    {
        "Date modified (newest first)",
        "Date modified (oldest first)",
        "Name (A to Z)",
        "Name (Z to A)"
    };

    partial void OnSelectedSortOptionChanged(string value) => SortSaves();

    [RelayCommand]
    public void RefreshSaves()
    {
        Saves.Clear();
        foreach (var path in _saveDirectoryService.FindSaves())
            Saves.Add(new SaveFileEntry(path));
        SortSaves();

        DirectoryText = _saveDirectoryService.EffectiveDirectory ??
                        $"Default folder not found: {_saveDirectoryService.DefaultDirectory}";
        StatusText = Saves.Count == 0 ? "No matching save files found." : $"Found {Saves.Count} save file(s).";
    }

    private void SortSaves()
    {
        IOrderedEnumerable<SaveFileEntry> ordered = SelectedSortOption switch
        {
            "Date modified (oldest first)" => Saves.OrderBy(save => save.LastModifiedAt),
            "Name (A to Z)" => Saves.OrderBy(save => save.FileName, StringComparer.OrdinalIgnoreCase),
            "Name (Z to A)" => Saves.OrderByDescending(save => save.FileName, StringComparer.OrdinalIgnoreCase),
            _ => Saves.OrderByDescending(save => save.LastModifiedAt)
        };

        var sorted = ordered.ToArray();
        Saves.Clear();
        foreach (var save in sorted) Saves.Add(save);
    }

    [RelayCommand]
    private void UseDefaultDirectory()
    {
        _saveDirectoryService.UseDefaultDirectory();
        RefreshSaves();
        StatusText = "Using the default Suzerain save folder.";
    }

    [RelayCommand]
    private async Task SetDirectoryAsync()
    {
        try
        {
            var result = await FolderPicker.Default.PickAsync();
            if (!result.IsSuccessful || result.Folder == null) return;
            _saveDirectoryService.SetDirectory(result.Folder.Path);
            RefreshSaves();
            StatusText = $"Save folder set to: {result.Folder.Path}";
        }
        catch (Exception ex)
        {
            StatusText = $"Could not select folder: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task LoadSaveAsync(SaveFileEntry? entry)
    {
        if (entry == null || !File.Exists(entry.FullPath))
        {
            StatusText = "That save file is no longer available.";
            RefreshSaves();
            return;
        }

        try
        {
            await _saveGameState.LoadDocumentAsync(entry.FullPath);
            StatusText = $"Loaded {entry.FileName} into all editor tabs.";
        }
        catch (Exception ex)
        {
            StatusText = $"Could not load save: {ex.Message}";
        }
    }
}
