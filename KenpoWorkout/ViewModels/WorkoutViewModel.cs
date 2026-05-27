using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KenpoWorkout.Models;
using KenpoWorkout.Services;
using KenpoWorkout.ViewModels;
using Microsoft.Maui.Dispatching;

namespace global::KenpoWorkout.ViewModels;

public partial class WorkoutViewModel : BaseViewModel
{
    private readonly KenpoWorkout.Services.ITechniqueService _service;
    private readonly Microsoft.Maui.Dispatching.IDispatcher _dispatcher;
    private Microsoft.Maui.Dispatching.IDispatcherTimer? _timer;
    private int _secondsRemaining;

    // ── Belt selection ──────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private int beltIndex = 0;           // 0=Yellow 1=Orange 2=Purple
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private bool modeIsFrom = true;      // From vs Up-To

    // ── UI state ────────────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private bool isRunning = false;
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string beltBadgeLabel = "Yellow belt";
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string beltDotColor   = "#E8C300";
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string pageBackground  = "#1A1200";

    // ── Current technique ────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string techniqueBeltLabel = "YELLOW BELT";
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string techniqueName      = "Select a mode and tap Start";
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string techniqueDesc      = "Choose From or Up To a belt level, then press Start.";

    // ── Timer countdown ──────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty] private string countdownText = "0:25";

    private static readonly string[] BeltBadgeLabels = { "Yellow belt", "Orange belt", "Purple belt" };
    private static readonly string[] BeltDotColors   = { "#E8C300",    "#E07000",     "#9340D6"     };
    private static readonly string[] BeltPageBg      = { "#1A1200",    "#1A0D00",     "#130020"     };

    public WorkoutViewModel(KenpoWorkout.Services.ITechniqueService service, Microsoft.Maui.Dispatching.IDispatcher dispatcher)
    {
        _service = service;
        _dispatcher = dispatcher;
        Title = "Workout";
    }

    // ── Belt slider changed ──────────────────────────────────────────────
    partial void OnBeltIndexChanged(int value)
    {
        BeltBadgeLabel = global.KenpoWorkout.ViewModels.WorkoutViewModel.BeltBadgeLabels[value];
        BeltDotColor   = global.KenpoWorkout.ViewModels.WorkoutViewModel.BeltDotColors[value];
        PageBackground = global.KenpoWorkout.ViewModels.WorkoutViewModel.BeltPageBg[value];
    }

    // ── Mode toggle ──────────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void SelectFrom()  { ModeIsFrom = true; }

    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void SelectUpTo()  { ModeIsFrom = false; }

    // ── Start ────────────────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void Start()
    {
        IsRunning = true;
        ShowNextTechnique();
        StartCountdown();
    }

    // ── Stop ─────────────────────────────────────────────────────────────
    [CommunityToolkit.Mvvm.Input.RelayCommand]
    private void Stop()
    {
        _timer?.Stop();
        IsRunning = false;
        // Reset display
        OnBeltIndexChanged(BeltIndex);
        TechniqueBeltLabel = global.KenpoWorkout.ViewModels.WorkoutViewModel.BeltBadgeLabels[BeltIndex].ToUpperInvariant() + " BELT";
        TechniqueName = "Select a mode and tap Start";
        TechniqueDesc = "Choose From or Up To a belt level, then press Start.";
        CountdownText = "0:25";
    }

    // ── Internal helpers ─────────────────────────────────────────────────
    private void ShowNextTechnique()
    {
        var pool = ModeIsFrom
            ? _service.GetFrom((KenpoWorkout.Models.BeltLevel)BeltIndex)
            : _service.GetUpTo((KenpoWorkout.Models.BeltLevel)BeltIndex);

        var t = _service.GetRandom(pool);
        PageBackground  = t.BeltBackgroundHex;
        BeltDotColor    = t.BeltDotHex;
        TechniqueBeltLabel = t.BeltLabel;
        TechniqueName   = t.Name;
        TechniqueDesc   = t.Description;
    }

    private void StartCountdown()
    {
        _timer?.Stop();
        _secondsRemaining = 25;
        UpdateCountdownLabel();

        _timer = _dispatcher.CreateTimer();
        _timer.Interval = System.TimeSpan.FromSeconds(1);
        //timer.IsRepeating = true;
        _timer.Tick += OnTimerTick;

#pragma warning disable CA1416 // Validate platform compatibility
        _timer.Start();
#pragma warning restore CA1416 // Validate platform compatibility
    }

    private void OnTimerTick(object? sender, System.EventArgs e)
    {
        _secondsRemaining--;
        if (_secondsRemaining <= 0)
        {
            ShowNextTechnique();
            _secondsRemaining = 25;
        }
        UpdateCountdownLabel();
    }

    private void UpdateCountdownLabel()
    {
        int m = _secondsRemaining / 60;
        int s = _secondsRemaining % 60;
        CountdownText = $"{m}:{s:D2}";
    }
}
