using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SuzerainSaveEditor;

public sealed class NeutralLensGroup
{
    public NeutralLensGroup(string name, IEnumerable<NeutralLensVariable> variables)
    {
        Name = name;
        Variables = new ObservableCollection<NeutralLensVariable>(variables);
    }

    public string Name { get; }
    public ObservableCollection<NeutralLensVariable> Variables { get; }
}

public sealed class NeutralLensVariable : INotifyPropertyChanged
{
    private string _valueText = string.Empty;
    private bool _booleanValue;
    private bool _isBoolean;

    public NeutralLensVariable(string key, string label, string? subtext = null, string subtextColor = "Black")
    {
        Key = key;
        Label = label;
        Subtext = subtext;
        SubtextColor = subtextColor;
    }

    public string Key { get; }
    public string Label { get; }
    public string? Subtext { get; }
    public string SubtextColor { get; }
    public bool HasSubtext => !string.IsNullOrWhiteSpace(Subtext);
    public bool IsBoolean
    {
        get => _isBoolean;
        private set { if (_isBoolean == value) return; _isBoolean = value; OnPropertyChanged(nameof(IsBoolean)); }
    }
    public string ValueText
    {
        get => _valueText;
        set
        {
            if (_valueText == value) return;
            _valueText = value;
            OnPropertyChanged(nameof(ValueText));
            if (!IsBoolean) ValueChanged?.Invoke(this, value);
        }
    }
    public bool BooleanValue
    {
        get => _booleanValue;
        set
        {
            if (_booleanValue == value) return;
            _booleanValue = value;
            OnPropertyChanged(nameof(BooleanValue));
            if (IsBoolean) ValueChanged?.Invoke(this, value);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action<NeutralLensVariable, object>? ValueChanged;

    public void Load(object value)
    {
        IsBoolean = value is bool;
        if (value is bool boolean)
        {
            _booleanValue = boolean;
            OnPropertyChanged(nameof(BooleanValue));
        }
        else
        {
            _valueText = value is IFormattable formattable
                ? formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty
                : value.ToString() ?? string.Empty;
            OnPropertyChanged(nameof(ValueText));
        }
    }

    private void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public partial class NeutralLensStoryViewModel : BaseViewModel
{
    public NeutralLensStoryViewModel(SaveGameState saveGameState, SaveDirectoryService saveDirectoryService) : base(saveGameState, saveDirectoryService)
    {
        Groups = new ObservableCollection<NeutralLensGroup>
        {
            CreateGroup("Core",
                V("Ilias_PersonalWealth", "Wealth", "min: 0, max: 15", "DarkGoldenrod"),
                V("TV_Budget", "Budget", "min: 0, max: 15", "DarkGoldenrod"),
                V("Ilias_Stress", "Stress", "min: 0, max: 36", "DarkGoldenrod")),
            CreateGroup("Values",
                V("Ilias_Edge", "Edge"), V("Ilias_Humanism", "Humanism"), V("Ilias_Humor", "Humor"),
                V("Ilias_Indecisiveness", "Indecisiveness"), V("Ilias_Integrity", "Integrity"),
                V("Ilias_Pressure", "Pressure"), V("Ilias_Truth", "Truth")),
            CreateGroup("Relations",
                V("Renata_Relations", "Renata Relation", "Modify carefully, cap and impact unknown", "Red"),
                V("Renata_Flirt", "Renata Flirt", "Modify carefully", "Red"),
                V("RenataToPlayer_Romance", "Renata Romance", "May need additional variables to work", "Red"),
                V("Tuomas_MakeUpCounter", "Tuomas Favourability", "Modify carefully", "Red"),
                V("Father_Debt", "Father's Debt", "Set to 0 to eliminate debt", "Green"),
                V("Arvos_Relations", "Arvos"), V("Katia_Relations", "Katia"), V("Maro_Relations", "Maro"),
                V("Relation_Bruna_Morella", "Bruna of Morella"), V("Relation_Casian_Sordland", "Casian of Sordland"),
                V("Relation_Cordelia_Rumburg", "Cordelia of Rumburg"), V("Relation_Dario_Rizia", "Dario of Rizia"),
                V("Relation_Elias_FreeCities", "Elias of Free Cities"), V("Relation_Femke_Agnolia", "Femke of Agnolia"),
                V("Relation_Gaspar_Zanza", "Gaspar of Zanza"), V("Relation_Ioannadis_Wehlen", "Ioannadis of Wehlen"),
                V("Relation_Isabeau_ATO", "Isabeau of ATO"), V("Relation_Larise_Pales", "Larise of Pales"),
                V("Relation_Nico_Lespia", "Nico of Lespia"), V("Relation_Ralen_Derdia", "Ralen of Derdia"),
                V("Relation_Sunaya_Nibiya", "Sunaya of Nibiya"), V("Relation_Tarin_Qinal", "Tarin of Qinal"),
                V("Relation_Ulrik_Zaerland", "Ulrik of Zaerland"), V("Relation_Wendal_Valgsland", "Wendal of Valgsland"),
                V("Relation_Ylva_Galmland", "Ylva of Galmland"), V("Relation_Zinayetuan_CSP", "Zinayetuan of CSP")),
            CreateGroup("Correspondents",
                V("Active_Correspondents", "Active"), V("Correspondents_Insured", "Insured", "Cannot exceed active", "Red"),
                V("Correspondent_Agnolia", "Agnolia"), V("Correspondent_Derdia", "Derdia"), V("Correspondent_FreeCities", "Free Cities"),
                V("Correspondent_Galmland", "Galmland"), V("Correspondent_Lespia", "Lespia"), V("Correspondent_Morella", "Morella"),
                V("Correspondent_Nibiya", "Nibiya"), V("Correspondent_Pales", "Pales"), V("Correspondent_Qinal", "Qinal"),
                V("Correspondent_Rizia", "Rizia"), V("Correspondent_Rumburg", "Rumburg"), V("Correspondent_Sordland", "Sordland"),
                V("Correspondent_Valgsland", "Valgsland"), V("Correspondent_Wehlen", "Wehlen"), V("Correspondent_Zaerland", "Zaerland"), V("Correspondent_Zanza", "Zanza")),
            CreateGroup("Sponsorships",
                V("Sponsorship_AdriumCanning", "Adrium Canning"), V("Sponsorship_GreenAppleTobacco", "Green Apple Tobacco"),
                V("Sponsorship_LesFruitUnited", "Les Fruit United"), V("Sponsorship_Lokami", "Lokami"),
                V("Sponsorship_Verinel", "Verinel"), V("Sponsorship_Seeking", "Seeking"),
                V("TV_Ads", "TV Ads", "Modify only if needed", "DarkGoldenrod"),
                V("Sponsorship_Fines", "Sponsorship Fines", "Modify only if needed", "DarkGoldenrod"),
                V("Sponsorship_DealCount", "Sponsorship Deal Count", "Modify only if needed", "DarkGoldenrod"),
                V("Sponsor_Opinion", "Sponsor Opinion"))
        };

        foreach (var variable in Groups.SelectMany(group => group.Variables))
            variable.ValueChanged += OnVariableValueChanged;

        ExhaustiveGroups = new ObservableCollection<ExhaustiveListGroup>(ExhaustiveListCatalog.Load("SuzerainSaveEditor.Data.NeutralLensExhaustiveCatalog.json").Select(group =>
            new ExhaustiveListGroup(group.Name, group.Subtext,
                group.Variables.Select(variable => new ExhaustiveListVariable(variable.Key, variable.Subtext, variable.Type, OnExhaustiveValueChanged)))));

        LoadCurrentDocument();
    }

    public ObservableCollection<NeutralLensGroup> Groups { get; }
    public ObservableCollection<ExhaustiveListGroup> ExhaustiveGroups { get; }
    public string ExhaustiveDisclaimer => "Based on save files from version 4.0.0.1.215. Although the variables are present in the game files, not all have been tested. Their functionality, limitations and recommended values will be updated as further testing is conducted.";

    [ObservableProperty] private string _exhaustiveSearchText = string.Empty;
    [ObservableProperty] private bool _isExhaustiveExpanded;
    [ObservableProperty] private string _exhaustiveSaveStatus = "Load a save file to edit available variables.";

    partial void OnExhaustiveSearchTextChanged(string value) => ApplyExhaustiveFilter();

    [RelayCommand]
    private void ToggleExhaustiveList() => IsExhaustiveExpanded = !IsExhaustiveExpanded;

    protected override void LoadDataToProperties()
    {
        if (_saveData != null)
        {
            foreach (var variable in Groups.SelectMany(group => group.Variables))
                if (_saveData.TryGetValue(variable.Key, out var value)) variable.Load(value);
        }

        LoadExhaustiveValues();
    }

    protected override void SavePropertiesToData() { }

    private void OnVariableValueChanged(NeutralLensVariable variable, object value)
    {
        if (_saveData == null || !_saveData.ContainsKey(variable.Key)) return;
        if (value is bool boolean)
        {
            _saveData[variable.Key] = boolean;
        }
        else if (_saveGameService.TryParsePrimitiveValue((string)value, out var parsed))
        {
            _saveData[variable.Key] = parsed;
        }
        else return;

        _saveGameState.NotifyDataChanged();
    }

    private void LoadExhaustiveValues()
    {
        var availableCount = 0;
        foreach (var variable in ExhaustiveGroups.SelectMany(group => group.AllVariables))
        {
            object? value = null;
            if (_saveData != null && _saveData.TryGetValue(variable.Key, out var found)) value = found;
            variable.Load(value);
            if (variable.IsAvailable) availableCount++;
        }

        ExhaustiveSaveStatus = _saveData == null
            ? "Load a save file to edit available variables."
            : availableCount == 0
                ? "This save does not contain the listed Neutral Lens variables."
                : $"{availableCount} listed variables are available in this save.";
    }

    private void ApplyExhaustiveFilter()
    {
        foreach (var group in ExhaustiveGroups) group.ApplyFilter(ExhaustiveSearchText);
    }

    private void OnExhaustiveValueChanged(ExhaustiveListVariable variable, object value)
    {
        if (_saveData == null || !_saveData.ContainsKey(variable.Key)) return;
        if (value is bool boolean)
        {
            _saveData[variable.Key] = boolean;
            variable.SetValid(true);
        }
        else if (_saveGameService.TryParsePrimitiveValue((string)value, out var parsed))
        {
            _saveData[variable.Key] = parsed;
            variable.SetValid(true);
        }
        else
        {
            variable.SetValid(false);
            return;
        }

        _saveGameState.NotifyDataChanged();
    }

    private static NeutralLensVariable V(string suffix, string label, string? subtext = null, string color = "Black") =>
        new($"MediaStory.{suffix}", label, subtext, color);

    private static NeutralLensGroup CreateGroup(string name, params NeutralLensVariable[] variables) => new(name, variables);
}
