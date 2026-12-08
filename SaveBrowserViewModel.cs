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
        LastModified = File.GetLastWriteTime(fullPath).ToString("g");
    }

    public string FullPath { get; }
    public string FileName { get; }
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

    [RelayCommand]
    public void RefreshSaves()
    {
        Saves.Clear();
        foreach (var path in _saveDirectoryService.FindSaves())
            Saves.Add(new SaveFileEntry(path));

        DirectoryText = _saveDirectoryService.EffectiveDirectory ??
                        $"Default folder not found: {_saveDirectoryService.DefaultDirectory}";
        StatusText = Saves.Count == 0 ? "No matching save files found." : $"Found {Saves.Count} save file(s).";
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
