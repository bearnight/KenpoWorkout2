namespace KenpoWorkout;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute(nameof(Views.TechniqueDetailPage), typeof(Views.TechniqueDetailPage));
    }
}
