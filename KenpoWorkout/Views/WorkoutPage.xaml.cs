using Microsoft.Maui.Controls;
using KenpoWorkout.ViewModels;

namespace KenpoWorkout.Views;

public partial class WorkoutPage : ContentPage
{
    public WorkoutPage(WorkoutViewModel viewModel)
    {
        InitializeComponent();
        this.BindingContext = viewModel;
    }
}
