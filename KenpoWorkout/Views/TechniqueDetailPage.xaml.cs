using KenpoWorkout.ViewModels;

namespace KenpoWorkout.Views;

public partial class TechniqueDetailPage : ContentPage
{
    public TechniqueDetailPage(TechniqueDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
