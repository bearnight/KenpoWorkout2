using CommunityToolkit.Mvvm.ComponentModel;
using KenpoWorkout.Models;

namespace KenpoWorkout.ViewModels;

[QueryProperty(nameof(Technique), "Technique")]
public partial class TechniqueDetailViewModel : BaseViewModel
{
    [ObservableProperty]
    private Technique? technique;

    partial void OnTechniqueChanged(Technique? value)
    {
        Title = value?.Name ?? string.Empty;
    }
}
