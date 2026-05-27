using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KenpoWorkout.Models;
using KenpoWorkout.Services;

namespace KenpoWorkout.ViewModels;

public partial class TechniquesViewModel : BaseViewModel
{
    private readonly ITechniqueService _service;
    private BeltLevel? _beltFilter = null;   // null = All

    [ObservableProperty] 
    private ObservableCollection<Technique> techniques = new();
    [ObservableProperty] 
    private string searchText = string.Empty;
    [ObservableProperty] 
    private bool filterAll    = true;
    [ObservableProperty] private bool filterYellow = false;
    [ObservableProperty] private bool filterOrange = false;
    [ObservableProperty] private bool filterPurple = false;

    public TechniquesViewModel(ITechniqueService service)
    {
        _service = service;
        Title = "Techniques";
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

 
    private void SetFilterChips(bool all, bool yellow, bool orange, bool purple)
    {
        FilterAll    = all;
        FilterYellow = yellow;
        FilterOrange = orange;
        FilterPurple = purple;
    }

    private void ApplyFilter()
    {
        var source = _beltFilter.HasValue
            ? _service.GetByBelt(_beltFilter.Value)
            : _service.AllTechniques;

        var query = searchText?.Trim() ?? string.Empty;
        var filtered = string.IsNullOrEmpty(query)
            ? source
            : source.Where(t =>
                t.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                t.Description.Contains(query, StringComparison.OrdinalIgnoreCase));

       // Techniques = new ObservableCollection<Technique>(filtered);
    }
}
