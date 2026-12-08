using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SuzerainSaveEditor;

public sealed class ExhaustiveListGroup : ObservableObject
{
    public ExhaustiveListGroup(string name, string? subtext, IEnumerable<ExhaustiveListVariable> variables)
    {
        Name = name;
        Subtext = subtext;
        AllVariables = variables.ToList();
        VisibleVariables = new ObservableCollection<ExhaustiveListVariable>(AllVariables);
    }

    public string Name { get; }
    public string? Subtext { get; }
    public List<ExhaustiveListVariable> AllVariables { get; }
    public ObservableCollection<ExhaustiveListVariable> VisibleVariables { get; }
    public bool HasSubtext => !string.IsNullOrWhiteSpace(Subtext);
    private bool _isVisible = true;
    public bool IsVisible { get => _isVisible; private set => SetProperty(ref _isVisible, value); }

    public bool ApplyFilter(string searchText)
    {
        var matches = string.IsNullOrWhiteSpace(searchText)
            ? AllVariables
            : AllVariables.Where(variable => variable.Key.Contains(searchText, StringComparison.OrdinalIgnoreCase)).ToList();

        VisibleVariables.Clear();
        foreach (var variable in matches) VisibleVariables.Add(variable);
        IsVisible = VisibleVariables.Count > 0;
        return IsVisible;
    }
}

public sealed class ExhaustiveListVariable : ObservableObject
{
    private readonly Action<ExhaustiveListVariable, object> _onValueChanged;
    private bool _loading;
    private string _valueText = string.Empty;
    private bool _booleanValue;
    private bool _isBoolean;
    private bool _isArray;
    private bool _isAvailable;
    private bool _isValid = true;

    public ExhaustiveListVariable(string key, string? subtext, string type, Action<ExhaustiveListVariable, object> onValueChanged)
    {
        Key = key;
        Subtext = subtext;
        _isBoolean = type == "boolean";
        _isArray = type == "array";
        _onValueChanged = onValueChanged;
    }

    public string Key { get; }
    public string? Subtext { get; }
    public bool HasSubtext => !string.IsNullOrWhiteSpace(Subtext);
    public bool IsUnavailable => !IsAvailable;
    public string AvailabilityText => IsAvailable ? string.Empty : "Not present in this save";

    public bool IsAvailable
    {
        get => _isAvailable;
        private set
        {
            if (SetProperty(ref _isAvailable, value))
            {
                OnPropertyChanged(nameof(AvailabilityText));
                OnPropertyChanged(nameof(IsUnavailable));
            }
        }
    }

    public bool IsValid
    {
        get => _isValid;
        private set => SetProperty(ref _isValid, value);
    }

    public void SetValid(bool isValid) => IsValid = isValid;

    public bool IsBoolean
    {
        get => _isBoolean;
        private set => SetProperty(ref _isBoolean, value);
    }

    public bool IsArray
    {
        get => _isArray;
        private set => SetProperty(ref _isArray, value);
    }

    public string ValueText
    {
        get => _valueText;
        set
        {
            if (!SetProperty(ref _valueText, value)) return;
            if (!_loading && !IsBoolean && IsAvailable) _onValueChanged(this, value);
        }
    }

    public bool BooleanValue
    {
        get => _booleanValue;
        set
        {
            if (!SetProperty(ref _booleanValue, value)) return;
            if (!_loading && IsBoolean && IsAvailable) _onValueChanged(this, value);
        }
    }

    public void Load(object? value)
    {
        _loading = true;
        try
        {
            IsValid = true;
            IsAvailable = value != null;
            if (value == null)
            {
                ValueText = string.Empty;
                BooleanValue = false;
                return;
            }

            IsBoolean = value is bool;
            IsArray = value is string;
            if (value is bool boolean)
                BooleanValue = boolean;
            else
                ValueText = value is IFormattable formattable
                    ? formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty
                    : value.ToString() ?? string.Empty;
        }
        finally
        {
            _loading = false;
        }
    }
}

internal sealed class ExhaustiveListGroupDefinition
{
    public ExhaustiveListGroupDefinition() { }

    public string Name { get; set; } = string.Empty;
    public string? Subtext { get; set; }
    public List<ExhaustiveListVariableDefinition> Variables { get; set; } = new();
}

internal sealed class ExhaustiveListVariableDefinition
{
    public ExhaustiveListVariableDefinition() { }

    public string Key { get; set; } = string.Empty;
    public string? Subtext { get; set; }
    public string Type { get; set; } = "value";
}

internal static class ExhaustiveListCatalog
{
    public static IReadOnlyList<ExhaustiveListGroupDefinition> Load(string resourceName)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Missing embedded catalog resource: {resourceName}");
        return JsonSerializer.Deserialize<List<ExhaustiveListGroupDefinition>>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("The exhaustive variable catalog is empty.");
    }
}
