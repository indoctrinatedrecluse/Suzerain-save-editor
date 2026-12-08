namespace SuzerainSaveEditor;

public partial class SaveBrowserPage : ContentPage
{
    private readonly SaveBrowserViewModel _viewModel;

    public SaveBrowserPage(SaveBrowserViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.RefreshSaves();
    }
}
