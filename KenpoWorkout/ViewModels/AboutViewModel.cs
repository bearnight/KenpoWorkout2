using KenpoWorkout.Services;

namespace KenpoWorkout.ViewModels;

public partial class AboutViewModel : BaseViewModel
{
    public int TechniqueCount { get; }
    public int BeltCount => 3;

    public AboutViewModel(ITechniqueService service)
    {
        Title = "About";
        TechniqueCount = service.AllTechniques.Count;
    }
}
