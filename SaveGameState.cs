using System;
using System.Collections.Generic;

namespace SuzerainSaveEditor;

public sealed class SaveGameState
{
    private readonly SaveGameService _saveGameService = new();
    public string? LoadedFilePath { get; private set; }
    public string? OriginalContent { get; private set; }
    public Dictionary<string, object>? SaveData { get; private set; }

    public event EventHandler? DataChanged;

    public void SetDocument(string filePath, string content, Dictionary<string, object> data)
    {
        LoadedFilePath = filePath;
        OriginalContent = content;
        SaveData = data;
        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task LoadDocumentAsync(string filePath)
    {
        var content = await _saveGameService.LoadSaveGameAsync(filePath);
        var data = _saveGameService.ParseSaveGame(content);
        SetDocument(filePath, content, data);
    }

    public void NotifyDataChanged()
    {
        DataChanged?.Invoke(this, EventArgs.Empty);
    }
}
