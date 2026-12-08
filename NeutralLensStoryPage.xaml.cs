namespace SuzerainSaveEditor;

public partial class NeutralLensStoryPage : ContentPage
{
    public NeutralLensStoryPage(NeutralLensStoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
