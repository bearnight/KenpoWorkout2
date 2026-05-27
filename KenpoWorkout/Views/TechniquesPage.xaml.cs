using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;
using KenpoWorkout.Models;
using KenpoWorkout.ViewModels;

namespace KenpoWorkout.Views;

public partial class TechniquesPage : ContentPage
{
    public TechniquesPage(TechniquesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    private async void OnTechniqueSelected(object sender, SelectionChangedEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(e);
        if (e.CurrentSelection.FirstOrDefault() is not Technique technique)
            return;

        // Deselect
        ((CollectionView)sender).SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(TechniqueDetailPage),
            new Dictionary<string, object> { ["Technique"] = technique });
    }
}
